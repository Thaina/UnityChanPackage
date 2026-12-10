# Optional Real Time with Pause and Surprise Auto-Pause

[Index](README.md) · [Core](02-Core-Architecture.md) · [Combat](06-Combat-Movement-and-Camera.md) · [Implementation](31-Phased-Implementation-Plan.md) · [Foundation review](33-Final-Foundation-Review-and-Project-Handoff.md)

**Planning revision 5 — 2026-10-26. No implementation is authorized by this document.** This is the shared contract for optional single-player real time with pause, command-menu pause and auto-pause on a surprise attack. Implement these later in the separate engine project. They extend the same real-time action simulation; they do not replace it with turns, initiative rounds or a second damage system.

## Product behavior and optionality

Players may stop gameplay, inspect information already available to the party, prepare one order for each eligible controlled actor, and resume. The ordinary action, cost, aiming, movement, AI, hit-link, combo and interruption rules still execute those orders. Time spent deciding creates no recovery, aiming improvement, mana, extra attacks or perfect-input grades.

Three independent settings are exposed in **Settings → Gameplay → Pause & Tactics**:

| Setting | Meaning | Independence |
|---|---|---|
| Manual tactical pause | A remappable toggle opens a planning pause at a coherent tick boundary | May be off while surprise auto-pause is on |
| Pause on surprise attack | A qualifying observed threat or first surprise impact requests a planning pause automatically | Off by default in all starter profiles; never enables itself after a tutorial |
| Pause while command/tool menu is open | The command screen acquires its own temporary pause reason | May be off while manual pause remains available; the same screen also supports live orders |

**Action** preset turns all three off. **Tactical** enables manual and command-menu pause, leaving surprise auto-pause off. **Careful** enables all three. Custom combinations are valid and clearly displayed. These presets change only permitted pause settings, not damage, rewards, difficulty, romantic eligibility or other assistance. Normal pause/options, focus loss, disconnect and loading holds remain separate lifecycle policies; an Action preset does not remove the ability to use an ordinary options menu.

An ordinary options/focus/loading hold alone does not authorize tactical planning or queued gameplay actions. Manual acquisition checks the manual option, menu acquisition checks the menu option and surprise acquisition checks its rule/option. The authority check is in Core, not just button visibility. This prevents the ordinary pause menu from bypassing disabled tactical settings; inspection, settings and Resume remain available.

Retain existing starter command-menu behavior while adding the independent switches:

| Profile | Manual tactical pause | Surprise auto-pause | Command/tool-menu pause | Reference commandable actors |
|---|---|---|---|---|
| Hearthbound | Off | Off | On, optional | Player and the one active companion |
| Frontier Company | On, optional | Off | On, optional | Commander and two active squadmates; no direct companion possession |
| Wildsong | Off | Off | On, optional | Player and the active companion; ground movement only unless a traversal order provider is separately supported |

All three shipping starter profiles include the providers and controls needed to enable these options at runtime. A setting that is **supported but off** is different from a capability omitted from a minimal engine build. Missing providers cannot be remedied by enabling a toggle. An explicitly smaller custom product may omit tactical support and report it unavailable; it cannot claim these complete starter profiles. Tests cover all eight combinations of the three switches, including surprise-only and fully live action play.

The options are not required to solve any critical route. Companion orders remain usable without pausing. Real-time and paused play share rewards and progression. Content and difficulty tests must exercise both; encounter authors cannot balance a mandatory fight around pausing without declaring a different product scope.

## Ownership, definitions and dependency direction

| Concern | Owner | Contract |
|---|---|---|
| Pause reasons, effective mode, boundary, resume epoch, trigger acknowledgement | Core PauseCoordinator | One authority for gameplay clock admission; no UI, AI or effect writes global time independently |
| Planning draft, order IDs, dispatch results | Core TacticalOrders service over registered command adapters | Holds intentions only; no duplicate health, pathfinding, inventory or ability owner |
| Tactical sensing and awareness snapshots | AI/Perception capability, including sensors for player-side actors | Distinct from Social's persistent learned claims and the player's camera |
| Combat participation and surprise episode | Combat | CombatEpisodeId and legitimate disengagement; not another EncounterRunId |
| Trigger evidence | Abilities/Combat plus permitted Perception/World observations | Pure registered contribution from the same committed source operation; no presentation notification dependency |
| Movement, action, spending and resulting damage | Existing Movement/Actors/Abilities/Items/Stats/Combat owners | Ordinary commands, reservations, priorities and commit rules after resume |
| Effective allowed pause overlay | Core campaign/session configuration | Validated against the selected profile; records revision in diagnostics/save metadata |
| Requested preferences, focus, layout and localization | UI/preferences | Separate storage; cannot alter a profile definition or grant authority |

Core contracts define PausePolicyDefinition, PauseReasonId, PauseEpisodeId, TacticalOrderId and control operations. Concrete integration registers perception/threat/order adapters through contracts. Core must not reference AI or Combat implementation assemblies. Combat owns its episode ledger; Core owns which trigger was consumed/acknowledged for that episode. This division does not create two combat-state services.

Manifest capability IDs are pause_control, tactical_orders, surprise_detection and perception; providers may share a package without merging ownership. Registered definition types are rpg.pause_policy and rpg.surprise_rule. Starter policy IDs are hb.pause.standard, fc.pause.standard and ws.pause.standard; each references its own permitted defaults and the shared registered order/awareness contracts. These are planned data identifiers, not installed capabilities. Authoring registers their controls and validators before a profile advertises runtime toggling.

PausePolicyDefinition references permitted reason types, player override permissions/defaults, command-menu behavior, order whitelist/capacity/deadline/failure rules, target-information policy, input rearm behavior, presentation policy and surprise rules. SurprisePauseRule references eligible party scope, registered awareness query, allowed hostile origins/outcomes, known-warning requirement, episode rearm and suppression policy. Every value is a typed runtime-editable field with provenance, bounds, help and apply policy.

## Control plane and atomic boundary

Pause/resume cannot rely on the gameplay queue that it stops. A small bounded **runtime control plane** is serviced by the application loop while simulation is frozen. It accepts authenticated pause/release, planning edits, permitted settings requests, UI navigation, async readiness/error reports, save status/cancel and orderly session shutdown. It cannot execute damage, rewards, scene choices or arbitrary gameplay commands.

Reference limits are 256 queued control requests, 32 processed per application frame and 32 ordinary active hold tokens, with one token per owner/reason scope and a reserved fail-closed error hold. Loading aggregates its requests instead of creating a token per asset. Resume/cancel/error/exit use a reserved priority path so bulk edits cannot starve them; coalesce superseded presentation/settings requests but never silently drop a required release or failure. Overflow rejects the new request with a reason; an unserviceable mandatory safety hold enters the reserved error hold. Expose bounded limits and queue diagnostics through Project/Testing forms and qualify their cost within existing UI/Core budgets.

Manual pause requests use the input timestamp mapper and are admitted before the next uncommitted simulation tick. If a tick is already executing, finish that complete tick's bounded transactions and pause before another tick begins. Auto-pause evidence committed during tick N takes effect at N's end, before N+1. The catch-up loop must check the pause fence between ticks instead of running the whole backlog first. Never freeze halfway through an impact, claim transfer, physics step or cross-owner reward.

Pause boundary is a **coherence boundary**, not a declaration that the actor is safe to save, change equipment, migrate a quest, rebuild a collider or travel. Recovery, projectiles, hostile effects and airborne state may remain active and frozen. An attack already committed in the current tick is not undone.

Each pause reason is a token with owner/generation, category, acquisition order and release policy. Releasing one token cannot release another. Manual toggle removes only the manual token; closing a command menu removes only its menu token. A surprise token needs an explicit acknowledgement/resume action. Focus loss, disconnected controls, loading, migration or a blocking error retain their own holds. The UI explains the highest-priority blocker and any other remaining reasons. Stale view disposal cannot release a newer reason with the same label.

Resume is a control-plane operation: validate the session and mandatory providers, reconcile held-input state, seal the current planning revision, release only authorized reasons, and resume only when the reason set is empty. Sealing/retrying uses a stable operation ID; the same draft cannot be dispatched twice. If another hold remains, do not dispatch orders yet. Closing a window or pressing the fire button is not implicit resume. A disconnected controller cannot be bypassed accidentally by releasing an unrelated menu token.

Pause wall time is excluded from simulation accumulation and all input-clock mappings. Resuming after minutes cannot create minutes of catch-up. Pre-pause admitted history retains its ordering; unaccepted inputs removed at a context fence are explicitly traced. A late pause input cannot rewind committed history: the mapper records the lateness and uses the next available boundary. M0 must prove this with hitches and delayed input rather than relying on frame callbacks as timestamps.

## Clock and adapter matrix

| System while gameplay is paused | Required behavior |
|---|---|
| Simulation tick and action microsecond clocks | Freeze; preserve fractions, rate mappings and accepted tokens |
| Physics/motors/projectiles/moving platforms/traversal | No simulation step, authoritative transform change or ballistic integration; retain velocity, contacts and support identities |
| Abilities/charge/channel/recovery/reload/cooldowns | Freeze progress and spending; preserve reservation and claim ownership |
| Stats regeneration, status lifetime/pulses, bleed-out, shields, primers and protection | Freeze clocks and capacities; no pulse, recharge, expiry or regeneration from wall time |
| CombatLinks and required Narrative jobs | Keep durable queued work and roll results; no dispatch until gameplay resumes |
| AI sensing/decisions/path following/cover leases/pressure | Freeze gameplay progression; async computation may finish but applying results waits and revalidates |
| Combat disengagement and surprise rearm | Freeze; a long pause cannot create another surprise episode |
| World calendar/weather/material decay/exposure, schedules, vendor restock and mission deadlines | Freeze; no offline catch-up or alternate real-time deadline in the reference tactical mode |
| Narrative/relationship scenes, commitments, timed choices and objectives | No story advancement or consequence commits; pause-safe browsing is presentation only |
| Gameplay animation/root motion, VFX simulation and telegraph playback | Hold the coherent gameplay pose/progress; no animation event advances an action |
| Voice/scene subtitles/semantic alarms | Hold narrative playback and urgency progression together; no skipped line or late completion |
| Music, ambience and cosmetic overlay transitions | May continue or duck under a named presentation policy; never change knowledge, sensing or gameplay |
| UI Toolkit, accessibility narration, focus, cursor, known-data browsing | Continue on unscaled application time; bounded refresh and working Resume/Settings controls |
| Loading/asset decoding, diagnostics and already captured save I/O | May finish off the gameplay clock; gameplay installation waits for a valid barrier; error/progress UI remains responsive |

Global tactical pause overrides local hit stop or slow motion; it does not erase their remaining state. On resume, the previous legal rates/hit-stop state continue. Hit stop alone retains plan 24's narrower clock policy. A modal cannot create an unbounded stack of slow-motion multipliers.

Unity's time scale is an adapter detail, not the pause authority. Unity documents that zero time scale stops FixedUpdate and scaled waits on subsequent frames; manual physics simulation is a separate explicit call. Therefore the proposed design also gates custom schedulers, physics stepping, animation graphs, async result application and unscaled gameplay scripts. [Unity 6.3 timeScale](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Time-timeScale.html), [Physics.Simulate](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Physics.Simulate.html).

The UI/control loop uses time unaffected by gameplay scaling, with bounded deltas after application suspension. Keep the chosen physics step positive and fixed; do not set it to zero to represent pause. Exactly one adapter advances physics. These are proposed engine contracts requiring the future project's exact-build tests. [Unity 6.3 unscaledDeltaTime](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Time-unscaledDeltaTime.html).

## Planning orders and execution

Reference capacity is one pending primary order per commandable actor, with a hard session cap of 16. Profiles can lower the cap to their roster; a higher cap needs measured qualification. Replacing a draft order visibly replaces only that uncommitted intent. Arbitrary action chains, future perfect timestamps, queued cinematic choices and a turn scheduler are outside this initial mode.

Supported order kinds are MoveToKnownPosition, AttackObservedTarget, UseAvailableAbility, UseConsumable, HoldPosition and Defend, plus Release/Cancel for an existing held action where its phase permits them. Each kind requires its registered adapter and normal actor permissions. An unlearned skill, absent companion, stolen faction actor, dead incarnation or unsupported tool operation cannot become commandable through the overlay. Downed commander permissions follow the profile; selecting a living ally does not revive the commander.

Ability styles need explicit execution parameters rather than an imaginary held hardware button:

| Ordered action style | Normal runner behavior after acceptance |
|---|---|
| Instant/ordinary attack | Execute one activation; AttackObservedTarget is one legal primary attack, not an infinite automatic attack loop |
| Charged ability | Order chooses minimum, full or a bounded authored charge fraction; runner advances real action time to that value and requests one normal release, revalidating target/cost. Zero paused time counts toward charge |
| Channel | Order includes a positive bounded channel duration from the ability's allowed policy; ordinary per-interval spending/interruptions stop it sooner where necessary. Infinite unattended channel is not the reference default |
| Sustained guard/hold | Explicit enter/leave intent; normal ongoing costs and interruption apply. Holding does not repeatedly re-enter a perfect defense window |
| Toggle | Explicit desired On or Off state with idempotency, not an ambiguous repeatable flip |
| Existing charged/armed action | Reference its actual ActivationId/readiness owner and legal Release/Cancel operation; never create another free cast |

The ability's registered adapter/runner owns accepted control-policy state and its codec where capture is supported; Core retains only pending intention and dispatch result. Direct input can take over through the normal control/interruption policy. If a style lacks a supported adapter, show it unavailable rather than queueing an action that can never release. Tactical movement similarly declares a bounded path distance/completion timeout and failure result in its normal motor/navigation order policy; it cannot retry forever. UI.22 exposes these style-specific parameters through the registered field factories.

A tactical order records stable order/revision and issuer IDs, actor EntityId/LifeId, command type, active content generation, observed target EntityId/LifeId or known position/region/support anchor, selected ability/item/source references, issue sequence, snapshot revision, execution deadline and failure policy. An item order references an actual item/custody entry; it is not a free effect. Position targeting is distinct from entity targeting and cannot silently retarget a hidden replacement actor.

Editing/previewing an order does not reserve mana, ammunition, a primer, a cover slot or an action channel. The UI displays projected requirements with a clear uncommitted label. Resource competition across actors is possible; the preview cannot promise simultaneous success. Asset preload may run, but asset readiness is rechecked before action acceptance.

When the last hold releases, admit the sealed orders on the first resumed tick through the ordinary scheduler. Already committed deliveries, life/control changes and accepted domain work retain their priority. Order starts use normal explicit-player priority over default autonomy, not immunity to hard control or an illegal cancel. Stable ordering is issued sequence, then actor identity; the same recording must resolve shared-resource contention the same way. A failure for one actor does not roll back another actor's valid action. Each order returns Accepted, Waiting or Rejected with a localized reason.

Only **BusyUntilLegalWindow** can wait in the initial reference executor: default maximum 120 simulation ticks (2 seconds at 60 Hz), configurable 0–600 ticks. Revalidate source, life, target, range, resources and claims before the eventual acceptance. Invalid target, no resource, expired deadline or unavailable provider terminates the intent and reports the reason. There is no hidden automatic chase for an out-of-range ability; move and act are separate explicit orders. Hold/Defend, once accepted, are ordinary persistent actor orders, not pending intents that expire after two seconds.

Direct gameplay input for that actor after resume replaces an unaccepted tactical order once, with normal input priority and no cost refund. It does not cancel an already accepted attack outside its legal cancellation window. Companion emergency behavior may defer/reject an order through the existing priority policy and explain why. Shared primers and ammunition still use one authoritative owner.

Player MoveToKnownPosition uses a registered navigation-to-motor adapter over the same collision and actor claims as direct locomotion. It is bounded by known reachable ground, movement mode and prepared links. It cannot teleport, cross unrevealed routes or launch a glider. Frontier does not gain companion possession; Wildsong's unsupported airborne move order is disabled with an explanation, while existing earned airborne abilities remain orderable only through their actual adapters and costs.

## Input, combos, charge and aiming

Opening a planning context establishes an input-generation fence. Consume the pause/menu action and discard unaccepted ordinary gameplay buffers under the existing context policy; preserve already accepted combo tokens and in-progress actions. A paused button press is not mapped to a perfect microsecond timestamp. Queued precision-only follow-ups are unavailable unless an explicitly selected assistance rule supplies an ordinary non-perfect follow-up. A later fresh input during running simulation may legitimately earn a perfect grade; pause does not rewrite its actual timestamp.

A held input at pause entry remains an action-state latch, not a repeat stream. Track physical button changes separately. Before resume, show how a held attack will continue: still held continues the same charge/channel; a release while paused becomes one explicit queued release at the frozen charge value, or the action's legal cancellation outcome if release is not yet valid. The resume preview permits a legal cancel choice. It cannot invent minimum/full charge, release twice, reset a parry entry window or refund an already committed cost. Automatic fire needs a fresh post-resume press when the original hold ended.

Existing aim settlement, sway phase, recoil, dispersion RNG and committed shot/projectile state freeze. Tactical camera inspection is separate from weapon aim. Bound camera orbit/zoom to the permitted local camera volume and the frozen authorized visibility snapshot; do not scout around corners or discover new enemies, fog, clues or map anchors. A selected new target is a pending intention. Apply its aim rotation/settle penalty through normal rules after resume; time spent looking at it while paused grants no accuracy.

Show the last authoritative reticle as frozen, and any proposed target/path as a distinctly labeled preview. UI projection may update for a permitted camera change, but cannot substitute a new ShotSolution. Muzzle obstruction, weak points and Dexterity-dependent settling still come from Combat/Aiming. Pause selection never consumes shot RNG.

## Surprise detection and anti-repeat policy

“Surprise” means the configured player-side observation scope was not already aware of the relevant imminent hostile threat immediately before its qualifying signal. Default scope is any living, active, commandable party member with permitted shared tactical observations; absent/distant roster members do not supply omniscience. A solo player uses the same sensing contract. Awareness is not screen visibility, a romance memory, a universal faction fact or an arbitrary check for health loss.

The reference rule uses two opportunities, in order:

1. **Observable hostile commitment:** an attack commits against an eligible party actor and a registered sensor legitimately receives its warning/hostile reveal. Classify using the pre-signal awareness snapshot, then record the now-known warning. A telegraphed attack can pause at the end of that tick before a later impact.
2. **First confirmed surprise contact:** if no earlier warning was available, the first eligible direct hostile hit/contact, including a block or immune result, supplies the signal. Pause after the complete current tick's impact batch. Already committed damage remains; lethal damage follows normal death/retry. The feature makes no promise to prevent an unseen instant or same-tick lethal attack.

Misses trigger only through a legitimately observed attack warning, not a hidden projectile crossing unloaded space. Periodic damage, old poison, fall/environment hazards, self-damage, friendly accidents, reflections and proc descendants are excluded by default. Designers may enable additional typed origins as explicit named rules, with their own information and repeat tests; that is not the surprise-only default.

Triggers carry source operation/attack identity, CombatEpisodeId, actor life, classification and a sanitized player reason. Register the trigger contribution with its source transaction so dropping a UI notification cannot lose the pause. Evaluate at most once per rule and episode, coalesce simultaneous signals, and admit at most one surprise hold for the local player context. Pending next-tick procs remain pending when the hold begins.

All reference surprise rules also share a one-pause-per-combat-episode budget, so adding multiple qualifying rules cannot create successive holds for the same ambush. Coalesced reasons consume the shared budget when the first hold is admitted; unshown reasons do not become another pause after Resume. The rule list and episode-budget policy are runtime-authored with an allowed budget of 1–4; a variant allowing more pauses must pass repeated-trigger/usability fixtures. The starter budget is one.

Combat participation creates/merges the party's hostility episode. Its identity survives streaming and normal save capture; Encounters' boss run remains a separate reference. Rearm only after genuine disengagement under the combat hysteresis policy and an additional default 3 simulation seconds (180 ticks) without a qualifying threat. Allowed author range is 0–30 simulation seconds. The episode cannot reset through menu toggles, camera changes, a new attacker, view rebuild, stat respec or repeated opening of the same saved state. A whole checkpoint rollback restores the earlier complete history; replaying the encounter is then a new attempt under that restored history, not a duplicate reward grant.

Recruitment, dismissal, active-party changes and commandable-actor loss inherit the current local party-context episode and consumed trigger state; they do not create a fresh ambush opportunity. Revalidate every planned actor/target against the new roster/life. Merging simultaneous encounter threats keeps the already consumed local rule latch until legitimate disengagement, rather than issuing one pause per encounter identifier.

If another pause is active, attach/coalesce the reason and show it when its owning context can display it; never release a safety hold to show a combat popup. Final death/all-party failure takes UI priority and does not pretend the player can still issue ordinary commands. Turning surprise auto-pause off suppresses future triggers, not already committed damage, and never resumes another hold. Re-enabling it cannot replay the same episode's warning. Do not emit an empty pause every tick while a trigger remains true.

Player text is “Surprise attack — paused” with only known details. If the attacker is unidentified, show “Unknown attacker”; do not expose identity, exact position, element, weakness, intent graph or unrevealed quest affiliation. Author diagnostics may inspect the full cause in an authorized fixture. The two views use separate query permissions.

For content promising a pause **before** impact, require a registered observable warning and at least one complete future simulation step before the first possible hit after the warning tick. Validate actual collision/projectile timing, not just clip length. Otherwise label the behavior as after-contact pause. This distinction is visible in runtime encounter/action validation.

## Runtime UI Toolkit authoring and player layout

**Combat → Pause & Tactics** edits presets, availability, order adapters/caps/deadlines, surprise rules, awareness source and suppression. **Project → Runtime → Clocks** edits permitted clock/hold policies; **AI → Perception** edits legitimate sensing; **Interface → Screens/Input** edits overlay composition, prompts, focus and bindings. Contextual links open the same definition, never copied settings.

The player overlay has a pause reason/status bar, selected actor list including the player, available actions/items, observed-target or known-position picker, one planned-order row per actor, projected costs/warnings, **Clear order**, **Resume** and **Settings**. A controller list and numeric/known-anchor picker provide alternatives to world dragging. Do not open dozens of advanced policy controls in the player overlay. A visible **Live orders — time is running** state replaces the paused styling when menu pause is disabled.

Resume acts on the current revision and shows remaining blockers. An empty plan is valid. Failed orders retain a short reason/history so a user knows why an actor did nothing. A queued intent is visibly different from an accepted running ability. Preserve actor selection by stable ID; on death/departure choose a valid fallback without changing the order's target silently. Large text collapses preview panes into tabs; reason, selected actor and Resume remain accessible.

Keyboard reference: P toggles manual tactical pause when enabled; Esc/Start opens the ordinary options menu, from which **Tactical planning** is an accessible alternative only when manual tactical pause is enabled. An existing authorized menu/surprise tactical hold can still expose its planner and Resume even if the manual toggle is off. Controller command-menu/list includes a focusable **Pause / Resume** action respecting the same permissions; existing command/tool bindings remain remappable. No combat face-button press doubles as Resume. Exact conflict-free bindings are part of each profile's input validation, not hidden new hardcoded controls.

Runtime binding connects UI Toolkit to presenter/draft objects; gameplay mutations remain commands. Pause, validation, undo/reopen and preview are custom application responsibilities, not features automatically supplied by binding. [Unity 6.3 runtime data binding](https://docs.unity3d.com/6000.3/Documentation/Manual/UIE-runtime-binding.html).

Field changes use existing apply classes. Authored policy/trigger changes are `next-activation` for a new pause/combat episode after explicit content activation; structural provider changes are `next-session`/`rebuild-required`. Current episodes retain their recorded policy and consumed triggers. Permitted player switches update the requested overlay through the control plane, affect future acquisitions, and never implicitly release active holds. The UI reports pending versus effective values. Preferring another default in a new campaign does not rewrite an existing save's content lock.

The author workbench supplies observed ambush, hidden hit, blocked attack, projectile already in flight, concurrent hits, active combo/armed spell, resource competition, nested holds and airborne fixtures. Edit every field, undo/reopen, publish, explicitly activate and compare actual pause/dispatch traces. Author-only frame stepping and arbitrary fixture grants never appear in the retail tactical mode.

## Saves, loading and failures

Pausing is not full suspend. A normal save requested during frozen recovery, an incoming projectile, harmful status or an airborne phase remains **Waiting for a safe checkpoint — resume to continue**. Do not wait silently for a clock that cannot advance. Resume is always a choice; canceling the save preserves the last complete checkpoint. A safe checkpoint can be captured while paused if every participant genuinely admits it. Background writing may complete without unpausing.

Checkpoint captures include effective configuration and required Combat/Core surprise episode/consumption state when relevant. Planning drafts are session UI/control state and are excluded from ordinary checkpoint saves; the Save Browser explicitly says unexecuted orders will not be restored. A certified full-suspend product must additionally encode holds/pending reasons, sealed/unaccepted orders, resume/input epoch, held-action resolution, all active gameplay states and the trigger ledger; restore into a load-confirm hold before any tick. No full-suspend claim follows merely from adding this feature.

On ordinary load, rebuild current platform/focus/disconnect holds; never restore stale device handles or let an old UI callback resume a new session. Missing/changed order adapters follow normal compatibility validation. For new pause-support data in older saves, migrate to the profile's documented defaults with surprise auto-pause off and explain the new options. Do not infer or execute a pending order from an old input buffer.

Asset downloads, avatar preparation and path jobs may complete while paused, but gameplay-affecting installation waits and revalidates actor/life/content/support revisions. Cosmetic rebind is allowed only when the current action's rebind contract permits it and preserves the frozen pose. A mandatory-provider failure adds a recoverable blocking reason, retains state and exposes retry/last-checkpoint/exit without a spinning paused gameplay task. Shutdown cancels/disposes controls, orders, holds and leases by generation.

Online/co-op pause is not enabled by these switches. It requires the separate host authority/voting/non-pausing policy and certification in plan 02. Unsupported topology produces an explicit capability limitation; one client's menu cannot freeze another player's session.

## Delivery and acceptance

RISK.09 proves the control plane, pause fence, provider freeze and unseen/observed surprise split in M0. ENG.29 delivers Core pause foundations at M1–M2 and input integration at M3; ENG.30 integrates real orders, perception, combat episodes and surprise triggers at M4. UI.21 supplies runtime policy/settings forms; UI.22 supplies the player planner and actual fixture visualization. Hearthbound G4 proves player behavior, G5/G6 adds real party/story/world integration, and G9 qualifies both enabled and disabled modes. Frontier/Wildsong repeat their provider-specific cases at M10. Do not delay the clock foundation until tactical UI polish.

PAUSE-01: all eight setting combinations work; both pause features are optional and Action leaves live orders usable with no tactical hold.

PAUSE-02: manual pause enters at the next coherent boundary, including catch-up frames; no half-applied impact/reward and no extra tick after the fence.

PAUSE-03: resume/control/error UI works with zero gameplay ticks; nested menu/manual/surprise/focus/disconnect/loading holds release only their own tokens.

PAUSE-04: every clock/adapter row remains frozen or progresses only as declared; long pauses create no catch-up, resource, deadline, bleed-out or material advancement.

PAUSE-05: physics, navigation, animation, async asset/UMA and path callbacks cannot mutate gameplay while held; view-only rebind preserves pose/life/contact identity.

PAUSE-06: one order per actor and session cap, replace/clear/retry, stable seal/dispatch identity and actor authorization; no paused reservations or duplicate spends.

PAUSE-07: shared ammunition/primer/target races, invalid LifeId, range/LOS, source removal and missing assets produce ordinary acceptance/rejection; failure does not undo another actor's success.

PAUSE-08: bounded busy waiting, movement completion limits, deadline expiry, charged/channel/toggle order parameters, direct-input replacement and companion emergency priority use running simulation time without silent repeated retries or a stuck synthetic hold.

PAUSE-09: planned movement follows valid known ground/motor claims; no teleport, companion possession, hidden route discovery or unsupported airborne path.

PAUSE-10: accepted combo tokens survive; paused presses cannot earn grades or erase recovery; fresh running inputs, hit stop, slow motion and boundary ±1-microsecond cases remain correct.

PAUSE-11: charge/channel/guard/burst hold, paused release, resume preview, legal cancel and reconnect never double-release, refill or reopen a defense window.

PAUSE-12: Dexterity/aim/recoil/shot RNG freeze; tactical camera and pending target do not improve accuracy, reveal information or replace authoritative muzzle obstruction.

PAUSE-13: an eligible observable hostile commitment pauses before a later hit; a zero-warning/same-tick attack pauses only after committed results without retroactive damage cancellation.

PAUSE-14: surprise uses pre-signal party awareness; solo, absent companion, shared observations, missed warnings and unknown-attacker UI are correct without camera/hidden-truth shortcuts.

PAUSE-15: concurrent attacks coalesce once per episode; DoT/reflection/proc/environment/friendly exclusions, real disengagement/rearm and repeated toggle/load/stream cases do not loop.

PAUSE-16: dropped presentation events cannot lose the trigger; queued next-tick hit links/objective jobs and saved rolls execute once after resume.

PAUSE-17: death/downed/all-party failure, existing scene claim and hard platform hold have clear priority; auto-pause never revives, grants control or skips a required scene choice.

PAUSE-18: normal paused save reports pending safety accurately, safe captures and background completion work, cancel preserves the old save and unsupported suspend remains rejected.

PAUSE-19: supported capture/migration retains episode consumption and effective settings; ordinary load restores no draft orders or stale device tokens; selected full suspend covers every added state or fails before write.

PAUSE-20: every policy/order field round-trips in standalone UI Toolkit; preview uses actual owners; missing control/provider blocks selected-scope export.

PAUSE-21: keyboard/controller, live versus paused mode, remapping, long locale, 200% text, narration and reason/focus restoration keep Resume accessible with no combat input leakage.

PAUSE-22: repeated pause/resume, long holds and session teardown obey bounded queues/leases/memory budgets; 30/60/144 fps, 100/250 ms hitches and application suspension preserve recorded semantics.

PAUSE-23: Hearthbound solo/party/guardian, Frontier cover/reload/deadline and Wildsong airborne/material fixtures pass with toggles on and off; no mandatory route requires tactical pause.

PAUSE-24: uncoached players can identify why time stopped, choose/clear an order, resume, explain a failure and disable the feature; observed readability/fun and reference hardware budgets remain release gates.
