# Combat Integration: Hits, Triggered Skills, and Timed Combos

[Index](README.md) · [Abilities](05-Abilities-Skills-and-Spells.md) · [Combat](06-Combat-Movement-and-Camera.md) · [Contracts](20-Contracts-and-Schemas.md)

**Revision 2 contract.** Action chaining, hit-triggered skills, and timing-sensitive combinations are required P2 capabilities. This document supplies the missing connection between attacks, skills, stats, equipment, status effects, animation, AI, and UI. All numeric examples are configurable presets.

## Ownership and dependency direction

Abilities owns action execution and ComboState. Combat owns impacts and damage adjudication. The `combat_links` integration capability owns trigger bindings, proc cooldowns, reaction jobs, and causal budgets. It consumes both contract assemblies; Combat never calls an Ability implementation. Actors owns the action/control arbiter, described in [26](26-Status-Control-and-Actor-Lifecycle.md). Stats owns resources and modifier outputs. StatusEffects owns persistent effect lifecycles and primer tokens.

A source grant can install a trigger binding on a weapon, skill, perk, title, status, or actor archetype. A binding has a stable grant-source identity. Losing the source disables future eligibility without erasing the cooldown ledger or changing already released projectiles. Source lifetime and delayed-job cancellation policies are explicit.

## Combat facts with distinct meanings

Raw physics callbacks are observations, not on-hit events. Combat consolidates observations using `(activation, delivery instance, pulse, target)` and validates the target before issuing an immutable ImpactRecord. Multiple colliders on one actor do not multiply hits. A multi-hit skill deliberately uses different pulse IDs and a target hit interval.

| Fact/outcome | Meaning | Default trigger behavior |
|---|---|---|
| Contact | Eligible collision/overlap candidate after deduplication | Author must explicitly select contact, including whether blocked/immune contacts count |
| HitConfirmed | Adjudicated attack connection; defense outcome recorded | Default on-hit preset requires an unblocked, non-parried, non-evaded, non-immune connection causing positive shield or health damage |
| DamageApplied | Positive committed resource reduction | Can filter shield damage, health damage, or both |
| CriticalHit | Critical flag on a qualifying hit | Does not fire separately as a second hit |
| Blocked / Parried / Evaded | Explicit defensive result | Separate offensive/defensive trigger presets |
| GuardBroken / Staggered | Transition into a new reaction/control state | Once per transition, not once per repeated observation |
| Downed / Defeated | Actor lifecycle transition | Distinct events; loot/kill XP normally use final Defeated |
| Miss | Delivery ended without qualifying contact | Emitted once by the delivery owner, not for every empty ray step |

ImpactRecord carries EventId, parent/root IDs, ActivationId, AttackGroupId, delivery/pulse IDs, actor/target LifeIds, instigator, originating owner, weapon/item source snapshot, hit point/normal/hit zone, offense snapshot, defense outcome, requested/resolved/actual damage, critical flags, content generation, and simulation time. A summon or reflected projectile preserves original attribution and declares its current responsible instigator. Death credit and social blame use explicit policies over this record.

## TriggerBinding schema and defaults

Each binding declares event selector, perspective (dealt/received/owner/party), qualifying outcomes, source/ability tags, allowed damage origins, condition, chance policy, occurrence scope, internal cooldown key, target mapping, requested operation, action-channel policy, cost policy, expiry, and revision/lifetime policy.

Defaults: direct player/AI attacks only; exclude periodic damage, reflected damage, proc-generated damage, self damage, and friendly targets unless selected. One eligible attempt per AttackGroup per binding prevents a shotgun or cleave from multiplying proc chance by pellet/collider count. Authors may select per-target, per-pulse, or once-per-root scopes explicitly. The editor shows expected attempts and worst-case fan-out.

Chance uses one saved/keyed roll for `(root event, binding source, occurrence key)` after qualification. Probability is clamped to [0,1]. Internal cooldown begins on successful child activation commit; a separate short attempt throttle can suppress repeated failed attempts. The eligibility claim/roll is retained through the job lifetime, so a retry never rerolls. Cooldown keys are stable actor + binding/group identities; unequipping/re-equipping does not reset them.

CombatLinks participates in child-commit preparation to revalidate and start the internal cooldown atomically with the Ability commit. Two pending successful rolls sharing a cooldown cannot both pass against a stale value. The later job follows its declared wait-until-deadline or reject policy; default rejects with `internal-cooldown-active`. Per-scope attempt records persist at least until every descendant/job referencing them is resolved and any supported save can restore them. Bounded retention cannot evict live deduplication evidence.

Target mapping choices include hit target, event instigator, self, impact location, current validated target, and bounded nearby selection. Each has a missing/dead/obstructed-target policy. Default cancels an invalid targeted child; an authored area blast may retain the recorded impact location. Never silently switch a skill onto an unrelated target.

## Three explicit action-link operations

1. **Activate linked skill:** request a new normal Ability activation with event context. It respects unlock/grant, resources, cooldown, targeting, action channels, windup, and interruption rules. Free cost or instant execution must come from an explicit trigger activation profile; selecting “on hit” does not waive ordinary restrictions.
2. **Release armed skill:** address a previously created ArmedActivationId. The skill has already acquired its grant, charge policy, and reservations. A qualifying hit can consume its one-shot release token if charge/readiness is valid, then commit the normal release. A second hit cannot release it again. Expiry, source removal, stun, or death uses the skill's cleanup policy.
3. **Open follow-up opportunity:** create a bounded opportunity token used by the ComboRunner. This invites a player/AI input; it does not automatically execute the next move.

Templates include instant auxiliary effects such as a weapon burst, full-body counterattacks, charged ripostes, on-kill resets, defensive retaliation, and timed follow-ups. Each template declares channels and costs. Auxiliary means allowed concurrent channels; it does not mean exempt from ability validation.

## Commit and scheduling sequence

```mermaid
sequenceDiagram
    participant C as Combat
    participant L as CombatLinks
    participant T as Transaction coordinator
    participant A as Abilities
    participant U as UI and presentation
    C->>L: Proposed resolved impact and grant snapshot
    L-->>C: Prepared reaction jobs and eligibility claims
    C->>T: Damage, lifecycle and job change sets
    T-->>U: Committed impact notifications
    T-->>L: Jobs available for next simulation tick
    L->>A: Linked activation or armed release request
    A->>T: Validate channels, costs and cooldown; commit child
    T-->>U: Child action and combo outcome
```

A registered pure transaction contributor prepares required reaction jobs with the impact. Jobs are owned state, not transient UI/event subscriptions. Damage can succeed while a child request later fails normal eligibility; that outcome is intentional and explained. Creating a job does not charge its ability cost. Transaction application never recursively executes another damage operation. Default children start no earlier than the next simulation tick, so a hit at tick 13 can release an auxiliary skill at tick 14.

Critical-hit damage, armor/block mitigation, and pre-hit prevention remain direct damage-pipeline rules; they cannot be delayed post-hit procs. A lethal-hit rescue must use the declared pre-defeat prevention operation, not heal an already defeated target by racing an event listener.

## Recursion and fan-out

Carry the root ID, visited binding/source occurrences, depth, and remaining budget through child abilities, projectiles, statuses, and deferred jobs. Delaying to another tick never creates a fresh root budget. Defaults remain depth 8 and 64 trigger firings per root, plus 32 environmental reactions/four environment hops inside that same global budget. Periodic damage is excluded from recursive proc qualification by default and has explicit origin flags.

When a cap is reached, reject remaining child jobs with a trace; committed parent damage stays committed. Do not describe this as rolling back the whole causal chain. Required pre-commit bundles must fit transaction limits or fail before commit. Fair scheduling prevents one source from consuming the whole tick's command budget. Per-source quotas and queue age limits are configurable, visible, and tested.

## ComboDefinition and runtime state

A ComboDefinition is a graph of action references and typed transition edges. Each edge declares source action/phase, input pattern, open/close times, optional perfect interval, required hit/block/parry/primer condition, target continuity, minimum/maximum start time, priority, next action, action-channel handoff, cost/grant requirements, and failure/reset policy.

ComboState stores actor, active chain/root, current action/step, consumed input IDs, hit-confirm evidence, accepted edge token, expiry, timing grade, and content generation. Combo state is not derived from Animator state names. A successful transition starts a normal new activation; presentation blends according to its action mapping.

Separate four concepts: raw input buffer; edge eligibility interval; accepted transition token; execution/cancel interval. A buffered early press is not automatically a correctly timed press. By default `allowEarlyBuffer=false` on timing-sensitive edges. A forgiving edge can opt in, but an early buffered press cannot earn the perfect grade. One input may select at most one edge. Held input does not produce repeated fresh presses unless the author deliberately enables repeat behavior.

## Timing and arbitration

Record device event time when input is captured and map it to session/action time. Callback arrival time must not replace event time: Unity's input queue can deliver events later while retaining timestamps. [Input System 1.20 queue documentation](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.20/manual/timing-input-events-queue.html). The minor-version documentation currently identifies 1.20.1; the inspected project declares 1.20.0, so implementation must verify the installed package.

Use integer microseconds for input/edge comparisons, with half-open intervals `[open, close)`. Action execution and damage still occur on simulation ticks. Do not round precision input windows to whole render frames. Capture order IDs break exact timestamp ties. The clock mapper integrates declared simulation/action-rate changes and pauses. Historical device events received in a catch-up frame are consumed before simulating their corresponding ticks. Events too late for already committed history follow a declared late-input policy; there is no hidden rollback or widened perfect window.

Hard actor control/death invalidation wins over normal action execution. For simultaneous voluntary commands, the reference priority is emergency dodge → player-selected valid combo → ordinary ability → background proc using conflicting channels. Nonconflicting auxiliary procs may coexist. Ties use edge priority then stable edge ID. Resource and channel validation happens atomically at handoff. A rejected combo leaves the source action on its defined recovery path; it cannot grant a free cancel.

Reference hit stop freezes only the specified action/movement presentation clocks; it does not globally freeze UI or cooldown time. Suppress new precision-combo grading while the owning action clock is frozen, retain existing accepted tokens, and allow an optional ordinary buffer with no perfect award. Global tactical pause follows [plan 32](32-Optional-Real-Time-Pause-and-Surprise.md): all gameplay clocks and reaction dispatch freeze, accepted tokens remain, and only planning intentions are editable. Paused presses cannot become precision timestamps; fresh running inputs are judged normally. Slow motion changes the mapped action clock consistently for inputs, windows, and animation. A different precision policy must be a named profile with its own fixtures; pausing never reopens expired windows or erases recovery.

## Canonical three-step example

Crescent Cut at 60 Hz uses 11 prepare ticks, 7 active ticks, and 24 recovery ticks. Its follow-up input interval is [300,550) ms from action start; perfect interval [420,470) ms; earliest transition 500 ms (tick 30); latest start 600 ms (tick 36, exclusive). The normal raw buffer is 120 ms, but an input accepted inside the window becomes a distinct token valid until the latest-start deadline. This allows a valid 300 ms press to wait longer than the raw buffer without converting an early press into success.

Required hit evidence is a qualifying hit by Crescent Cut before handoff. An input at 440 ms earns perfect and executes Rising Cut at tick 30 if cost/channels remain valid. A 280 ms press fails this edge even if it is still in the raw input buffer at 300 ms. A 550 ms press is too late. A 300 ms press is valid, standard grade. A 470 ms press is standard, not perfect. If no qualifying hit occurred, the edge fails; a separate explicit whiff-recovery edge may exist.

Rising Cut has its own timeline and can open a second timed Heavy input edge into Storm Finish. This is a new interval relative to Rising Cut, not the original swing. Perfect grade may apply a declared multiplier, reduce the next cost, or unlock the finisher; it never invents an undocumented global damage bonus. Each step spends its own resources exactly once. Dodge, stun, disarm, source loss, out-of-range target, and death have explicit chain reset rules. Same-target continuity is the default; retargeting is an authored edge option.

Use these complete fixture values; other games may change every field through the same schema:

| Step | Prepare / active / recovery at 60 Hz | Stamina cost | Next Heavy input / perfect interval | Next handoff / prerequisite |
|---|---|---|---|---|
| Crescent Cut | 11 / 7 / 24 ticks | 15 at active commit | [300,550) / [420,470) ms | [500,600) ms; eligible hit, same target life |
| Rising Cut | 12 / 6 / 24 ticks | 18 at active commit | [300,550) / [400,450) ms | [500,600) ms; eligible hit, same target life |
| Storm Finish | 18 / 6 / 30 ticks | 25 at active commit | None; chain ends | Normal recovery, no implicit next action |

Each interval is relative to its row's activation. Reserve the destination cost at handoff, spend at its active commit, and release only an uncommitted reservation on a legal interruption. The fixture uses physical damage action multipliers 1.25, 1.50, and 2.00 respectively; a perfect incoming edge adds an explicit ×1.10 to that destination action's offensive snapshot. This bonus is applied once, independently of crit, and does not change the canonical standalone Crescent 37/70 example. Finisher name alone does not add lightning. From 100 stamina, an uninterrupted completed chain ends at 42. A Rising input at 425 ms relative to Rising earns its perfect edge; only a configured variant may change these costs/timings.

## Elemental and squad combinations

Timed button chains and status primer/detonator combinations are separate systems that can compose. StatusEffects owns a PrimerToken containing type, source, potency snapshot, expiry, stacking, and consumption policy. A detonator requests atomic selection/consumption by stable priority then age/ID. Two allies striking on the same tick cannot both consume a single-use primer. The resulting blast records primer and detonator contributors and shared loot/credit policy. Continuous conditions such as Wet are reusable conditions, not automatically single-use primers.

Define separate damage and visual profiles for the reaction; avoid applying both a target multiplier and a bonus blast unintentionally. World chemistry uses the same reaction planner and origin/budget rules. AI can plan a primer then request a detonator using real token availability and its configured reaction delay.

## Runtime UI Toolkit workflow

Combat → Action Links offers “When this hits, activate a skill,” “Release an armed skill,” “After a timed input,” and “Detonate a status” templates. A wizard selects trigger outcome, owner, source, target, action/cost profile, timing, and effects, then generates linked definitions. IDs and capability names stay in Advanced views. Add-to-weapon/perk/title is a visible source selection.

Combo authoring uses a step list by default with timeline lanes for input, perfect, hit confirmation, execution, and cancel. Optional graph view shares the model. The preview traces `contact → hit → qualifier → roll → queued job → ability eligibility → commit` and separately `input → timing grade → hit prerequisite → handoff`. “Why did nothing happen?” opens the first failed condition, not a generic graph debugger.

Players receive distinct hit confirmation, available follow-up, perfect timing, and failed eligibility feedback with spoiler-safe text. Accessibility may widen declared input windows or offer assisted transitions; it does not falsify the timing grade in diagnostics. Controller and AI input paths use the same ComboRunner.

## Persistence and acceptance

Normal player saves wait for a safe checkpoint; they never cancel an attack/combo merely to save. Optional suspend snapshots preserve jobs, rolls, ICDs, tokens, content revisions, actor LifeIds, and remaining action time as defined in [15](15-Content-Persistence-and-Mods.md). A load cannot reroll a proc or restore an already consumed primer. Live edits pin the active combo/armed action's revision until completion or explicit authoring reset.

LINK-01: a valid sword hit releases exactly one configured auxiliary skill; a blocked/immune/duplicate collider event does not. LINK-02: hit-release of an armed skill consumes its reservation/token once. LINK-03: reflected, periodic, and proc damage obey filters and shared recursion limits across ticks. LINK-04: multi-target/pellet scope and chance rolls match configuration. LINK-05: child failure preserves valid parent damage and reports the cause. LINK-06: unequip/re-equip preserves ICD and handles queued jobs by policy.

COMBO-01: test every listed interval boundary and early-input rule. COMBO-02: three steps execute with independent costs and correct perfect grades. COMBO-03: miss, block, target loss, stun, dodge, or insufficient resource follows its declared branch without free cancellation. COMBO-04: 30/60/144 fps and delayed event delivery produce the same results for the same timestamped input history. COMBO-05: pause, hit stop, and action-speed changes follow the clock contract. COMBO-06: two detonators compete for one primer and only one consumes it. COMBO-07: save/reload or live publish does not duplicate jobs, grades, or consumption. P0 proves timing; P2 ships the integration; P3 expands encounter/narrative uses.
