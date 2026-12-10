# Abilities, Skills, Spells, and Powers

[Index](README.md) · [Combat](06-Combat-Movement-and-Camera.md) · [Animation](07-Animation-Audio-and-Presentation.md)

## Purpose and contracts

Provide one action execution foundation for attacks, spells, technology powers, utility skills, social actions, and companion commands. Domain-specific templates and UI wording preserve their identities. The player should feel distinct actions; the implementation should not duplicate cooldown and interruption logic for every family.

Ability runtime owns activation instances, phase timing, cooldowns, charges, resource reservation requests, cancellation, and action cue issuance. It depends on Core, Rules, and appropriate capability contracts. Combat, Stats, World, and Narrative own actual effects. Presentation consumes cue requests. AI submits the same activation command as a player.

## Definition and instance model

An AbilityDefinition contains unlock conditions, activation style, target query, range/line-of-sight policy, cost schedule, phase timeline, gameplay operations, movement/rotation permissions, interrupt rules, cooldown/charge policy, presentation set, AI hints, and UI presentation.

Styles include instant, charged, channeled, sustained, toggled, passive, and triggered. Delivery includes direct, swept melee, projectile, beam, area, summon, and persistent zone. Noncombat actions reuse the lifecycle but do not require a damage module.

An activation instance stores activation ID, actor/life ID, target bindings, content generation, phase/tick, action-clock mapping, reservations, action claims, committed costs, executed cue IDs, created gameplay entity IDs, causal ancestry, and cancellation reason. Cooldowns use stable actor + ability/cooldown-group keys; UI slots are references and cannot reset cooldowns when rearranged. Item-specific charges use item-instance keys only when explicitly configured. Learned/available grants are source-owned so equipment and progression can grant the same ability safely. Removing the last grant removes availability, not its outstanding cooldown ledger.

## State machine

```mermaid
stateDiagram-v2
    [*] --> Requested
    Requested --> Rejected: Preconditions fail
    Requested --> Preparing: Reserve costs
    Preparing --> Charging: Charge style
    Preparing --> Executing: Commit point
    Charging --> Executing: Valid release
    Executing --> Channeling: Channel style
    Executing --> Recovering: Action complete
    Channeling --> Recovering: End condition
    Preparing --> Cancelled: Allowed interrupt
    Charging --> Cancelled: Allowed interrupt
    Executing --> Cancelled: Declared interrupt
    Channeling --> Cancelled: Interrupt or insufficient resource
    Recovering --> Finished
    Cancelled --> Finished: Cleanup
    Finished --> [*]
    Rejected --> [*]
```

Validate unlock, actor state, target, costs, and required assets/capabilities before reservation. Revalidate volatile facts at the commit point. Required presentation assets must be prepared before entering an action that cannot tolerate their absence; optional cues can use a fallback.

Every timeline cue has a stable ID and trigger tick. Crossing a cue fires it once even if a frame spans several ticks. Repeated animation callbacks cannot create another execution. Cancellation invalidates outstanding cue requests and releases tracked resources. Gameplay entities already created follow their declared ownership policy: a released projectile continues by default, while a caster-bound beam stops.

## Costs, cooldowns, and interruptions

Cost timing options are reserve-at-start/consume-at-commit, per-tick channel spend, on-hit cost, and explicit phase costs. On-hit spending must reserve capacity first when failure would invalidate the action. A channel validates the next interval's spend before applying its next gameplay pulse.

Cooldown starts at a declared phase; default is successful commit. Interrupted preparation releases reservation and starts no full cooldown. Post-commit interruption retains spent costs and the cooldown unless a specific refund policy says otherwise. Recovery cancellation has an explicit allowed-action mask, not a blanket cancel boolean.

Interrupt categories include stagger, death, target loss, movement, dodge, scripted scene, unequip, scene unload, and resource exhaustion. Each phase resolves them using a policy table. Simultaneous death and release are ordered by the session tick/command policy; tests lock this behavior down.

## Concrete default templates

| Field | Stormlance | Crescent Cut |
|---|---|---|
| Style | Charged targeted spell | Melee technique with follow-up |
| Cost | Reserve 20 mana; consume at release commit | Reserve 15 stamina; consume on active phase |
| Timing | Charge 0.2–1.2 s; release 0.15 s; recovery 0.35 s | Prepare 0.18 s; active 0.12 s; recovery 0.40 s |
| Damage | (30 + 1.5 × SpellPower) × chargeFactor | Weapon profile + Strength coefficient |
| Charge factor | Linear 0.5–1.0 across valid charge interval | Not applicable |
| Interaction | Wet target multiplier 1.25 | One hit per target per swing |
| Cooldown | 6 s from commit | None beyond recovery by default |
| Cancel | Before commit releases mana; after commit no refund | Dodge permitted in final 0.20 s recovery |
| Special | Target lost before release rejects commit | Follow-up input accepted during named combo window |

At SpellPower 20, full charge produces 60 raw lightning damage. Wet produces 75; 20% effective lightning resistance produces 60 before shield/health allocation. These example coefficients are editable and shared with the workflow fixture.

## Authoring workflow

Combat → Abilities → New opens a family/style template. The designer selects targeting, fills costs and timing, chooses effects, and assigns an animation set. Timeline lanes separate gameplay, animation, VFX, audio, camera, and haptics. Required phases and invalid gaps are highlighted.

Preview runs an isolated session with selectable actor/target fixtures. Controls include play, pause, step, scrub for presentation, reset for deterministic gameplay replay, and interrupt at phase. Scrubbing never mutates the real game or grants rewards. A trace shows request, reservation, phase changes, hit resolution, spending, and cleanup.

The player sees activation availability, cost, cooldown, charges, targeting feedback, and an appropriate failure reason. AI receives machine-readable reasons and utility hints, not UI text. Unlock previews use the same eligibility query.

## Persistence, live edits, and performance

Normal saves wait for naturally safe action checkpoints; requesting a save cannot finish/cancel an action, refund a reservation, skip recovery, or clear a combo obligation. Cooldowns, charges, learned grants, and persistent summons/zones save through their owners. Full suspend requires certified codecs for action phases, claims, reservations, combo tokens, clock mapping, and required pending jobs; native animation serialization is not a substitute. See [persistence](15-Content-Persistence-and-Mods.md).

Running activations pin their definition revision. Published changes affect the next activation only after that generation is explicitly activated for the session under its profile lock/migration policy. Publication alone changes no campaign. Structural changes to an equipped ability require a safe state or explicit restart. Removed required assets block package activation instead of breaking an in-progress action.

Use indexed active-action lists and pooled cue records. Idle abilities should not each own an Update callback. Proposed test load: 100 simultaneous activations and 200 projectiles with bounded per-tick rule work; final capacity is measured with the Combat/World fixtures.

## Acceptance and delivery

ABL-01 creates both default templates in a standalone authoring build. ABL-02 interrupts every phase and checks cost, cooldown, and cleanup. ABL-03 crosses several cues in one rendered frame without missing or duplicating them. ABL-04 AI and player actions resolve the same rules. ABL-05 reloads cooldown/charge state correctly. ABL-06 publishes and explicitly activates a compatible preview revision mid-cast: only the next cast changes, while a separate locked campaign remains unchanged. ABL-07 supports a noncombat utility ability without Combat installed. P0 timing spike; P2 core styles; P3 richer channels, summons, and utility families.

## Linked skills, armed releases, and timed chains

Required action integrations are specified in [CombatLinks and combos](24-Combat-Integration-Procs-and-Combos.md). They are three distinct operations: activate a new linked skill after an eligible outcome; release an existing armed activation when its configured hit occurs; or open a follow-up opportunity that still requires correctly timed input. The UI must name the distinction. A generic on-hit effect cannot silently cast for free, bypass cooldowns, release an uncharged spell, or advance a combo without input.

An armed style adds `Preparing → Armed → Executing` with `Armed → Cancelled/Expired`; it owns readiness, reservation, maximum hold duration, release target binding, and action-channel policy. Only one release can consume an `ArmedActivationId`. An explicit free auxiliary proc profile may omit costs and full-body animation, but it still has validated targeting, lifetime, loop limits, and presentation. A linked full-body skill must wait for or obtain a legal action handoff.

Abilities owns ComboState and accepted input tokens; CombatLinks owns proc jobs and internal cooldowns; Actors owns action claims. Input eligibility, hit confirmation, and legal execution windows are separate. An accepted token can wait past raw-input-buffer expiry, but never past its explicit latest handoff. Revalidate target, resource availability, actor life, and control state when executing. Failure does not erase the current recovery phase.

Crescent Cut uses the exact reference timeline in plan 24: compiled 11 prepare + 7 active + 24 recovery ticks at 60 Hz. Follow-up input is accepted in [300,550) ms; perfect input in [420,470) ms; handoff starts no earlier than 500 ms and before 600 ms, with a confirmed eligible hit. A 440 ms Heavy press selects Rising Cut and waits for the handoff; a 280 or 550 ms press does not qualify. Rising Cut has its own correctly timed edge to Storm Finish. Each action's timing is relative to its own start. Bonuses, costs, targeting, and animation transitions are data, not assumptions about button mashing.

Unlocks, equipped loadouts, cooldown groups, and currently active grants remain separate. Rank changes select a validated variant and take effect at next activation. Rebinding controls or swapping slots cannot grant or recharge abilities. Losing a source grant applies the declared cancel/continue policy to existing actions and does not delete already released projectiles. The authoring preview displays the full source-to-grant-to-action-to-hit-to-follow-up path.

Profiles distinguish universal movement/defense, weapon movesets, permanent story tools and slotted optional skills. Wildsong's required traversal tool is a protected story grant, not a talent that respec may erase; Frontier's shoot/reload remains separate from its four power slots. Each profile's action catalog supplies exact timings/costs and animation compatibility. Missing mandatory primitives or target contexts block publication under [profile validation](29-Starting-Profiles-and-Campaign-Contracts.md); a content row alone does not implement a new solver.

ABL-08 verifies armed release once, expiry, interruption, and resource shortfall. ABL-09 rearranges slots, unequips, and reloads without clearing cooldowns. ABL-10 verifies action rate affects gameplay, combo windows, and presentation through one timing map. LINK and COMBO acceptance groups are required P2 dependencies, including a visible three-step animated chain.

## Tactical intentions are not activations

Under [plan 32](32-Optional-Real-Time-Pause-and-Surprise.md), a planned action holds only an intent. It creates no activation, resource reservation, cooldown, primer claim or attack cue while gameplay is frozen. On resume, the registered adapter submits the ordinary request with actor/target life, source, generation, range, readiness and cost checks. Busy waiting is bounded and cannot bypass recovery. Committed activations retain their phases, reservations and cancellation policy.

Charge/channel/guard/burst holds use the explicit pause-entry latch and resume reconciliation; a release while paused cannot add charge time, repeat a discharge or reopen parry. Linked releases preserve their existing ArmedActivationId. UI.08 begins real phase/cost/claim editing with the M3 runner and adds timeline/combo/presentation integration at M4; tactical variants use the same forms and assets.
