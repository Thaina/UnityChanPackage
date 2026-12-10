# Frontier Company — Opening Slice, Content, and Validation

[Overview](README.md) · [Mission contract](04-Quests-Companions-and-Romance.md) · [Shared validation](../../18-Production-Roadmap-and-Validation.md)

## Ship and station blockout

Planning coordinates are meters, +X east, +Z north; heights are explicit. The ship hub is a separate 120×80 m prepared region. The mission spans about 350×200 m with three connected elevations; it is not a seamless kilometer-scale station simulation.

| Space | Anchor (X,Y,Z); size | Gameplay use |
|---|---|---|
| Ship command/galley | Separate hub (0, 0, 0); 32×24 m | Briefing, readable mission board, social transition |
| Ship medbay/workshop | (−30, 0, 10)/(30, 0, 10); 20×18 m each | Loadouts, treatment, Juno/Ishan scenes |
| Ship observation blister | (0, 6, 30); 18×14 m | Quiet/private scene with alternate camera angles |
| Meridian arrival dock | (0, 0, 0); 70×45 m | Safe deployment, first conduit/drone problem |
| Cargo gallery | (85, 0, 30); 80×45 m | Cover, flanking and suppression teaching |
| Service spine | (70,−6,−35); 120×14 m | Stealth/technical alternate with readable exit links |
| Civic concourse | (150, 6, 55); 80×55 m | Witnesses, optional rescue, noncombat access negotiation |
| Relay controller | (230, 0, 20); 65×55 m | Conduits, multi-role boss encounter and console solution |
| Evacuation transfer | (285, 0,−30); 60×45 m | Core decision, custody and extraction confirmation |

```mermaid
flowchart LR
    Ship[Ship briefing] --> Dock[Arrival dock]
    Dock --> Cargo[Cargo gallery]
    Dock --> Service[Service spine]
    Cargo --> Concourse[Civic concourse]
    Service --> Relay[Relay controller]
    Concourse --> Relay
    Relay --> Evac[Evacuation transfer]
    Evac --> Debrief[Ship debrief]
```

Prepared vertical links join concourse, service and main deck. Every required door has a key/console/social alternative or an explicitly signaled locked-state fallback. Main routes accommodate a three-person squad; narrow passages include waiting positions and occupancy leases. Camera tests include a 3 m-wide corridor and doorway peek. Cover heights and corner extents are part of each prefab's validated physical profile, not inferred from decorative mesh LOD.

## Opening flow and learning

First 15 minutes: meet crew, inspect starter kit, choose briefing approach and deploy. Next 20–30: stabilize dock, read the actual reticle, use cover and issue one companion order. Next 20–35: choose route, collect two meaningful logs, experience a primer/detonator interaction. Next 20–40: resolve controller and core allocation. Final 15–30: extract, debrief, hear a disagreement and choose whether to invite further personal conversation. These are playtest targets, not mandatory waiting intervals.

Introduce one new threat at a time. The first drone explains EMP/shields with an observed result; it does not require opening a textbook. A safe optional target range aboard ship compares weapon settling and recoil, preserving actual shot physics. It grants no XP or unlimited transferable ammunition. If tactical pause is enabled, teach it through a task where repositioning helps; otherwise teach live orders through the same task. Do not force-enable pause or repeatedly interrupt play with a modal.

## Required content inventory

Opening: ship hub plus station region set, four backgrounds, six attributes and derived bindings, three role tracks/18 nodes, four commander slots, two opening companion templates and their powers, four enemy roles including controller, two starting guns, two expanded weapon definitions for test fixtures, field armor/shield/medgel, prepared cover variants, a deployable emitter, at least three evidence logs, one mission with route/ending variants, two early crew scenes and one commendation.

The three-step melee chain, armed discharge and on-hit attachment exist as valid content and diagnostic fixtures; ordinary opening access follows talent/equipment grants. Expanded gear is not silently included in a normal new-game inventory. Opening story content never requires a talent purchased after L4. Full starter release adds Ro, two further missions, research recipes, both full loyalty/romance arcs and their continuing scenes.

Animation needs aim locomotion, cover approach/enter/peek/exit/vault, four weapon classes' reload/shoot/empty states, the three melee actions and handoffs, power/auxiliary gestures, downed/crawl/revive, deployable placement, civilian interactions and ship conversation poses. Prepared hit zones/rig sockets must survive LOD/rebuild. VFX distinguishes shield contact from health impact, one-use primers from reusable statuses, and friendly versus hostile hazards. Dialogue must remain intelligible under alarms and weapon audio.

## Supplies, rewards and fail-forward behavior

Starter money is 300 credits. Each opening actor receives their own allowed ammo once; commander medgel is three, companions two each. The dock cache restores reserve ammo to the stated cap once per mission run/actor and restores no medgel by default. One optional medical locker grants two medgel to explicit shared loot custody once; distribution to an actor is a normal transfer. Depleted ammo and party departure preserve conservation across every container.

The mission pays 750 XP and 240 credits for a completed branch, claimed across stages/debrief as specified. Dock safety plus route access pay 150+225=375 XP, reaching L3 before the controller. At 750 total XP, the commander is L4 with 75 toward L5; talent budget is five, allocated attributes total 66 after three level-ups. Claiming 150 boss-resolution XP and then executing the shutdown cannot pay twice. Evidence/research records persist once with their source/mission run.

All playable squad actors can be Downed for 30 simulation seconds. Revive takes 3 s, one helper medgel and valid range/life identities, restoring 40% health and no shield. If all present player-side actors are downed or no valid recovery remains, offer checkpoint retry; no offscreen unlimited revive actor is invented. AI prioritizes a reachable rescue when tactically legal and reports lack of medgel. The commander can issue limited orders while downed but cannot activate their own combat powers. Ordinary bleed-out means encounter-unavailable until checkpoint recovery; permanent crew death is an authored campaign branch, not an accidental tutorial result.

An explicit early extraction may commit a partial mission outcome with the achieved milestone rewards and stated contract consequence. It is different from retry. The confirmation shows incomplete objectives and custody. It never abandons a mandatory crew member or core silently because a region unload started.

## Persistence and performance fixtures

Checkpoints: ship before deployment, secure arrival, route secured, controller resolved, ship after debrief. Natural readiness and durable jobs follow the main save protocol. Save tests include a queued detonator, two concurrent primer claims, ammo insert commit, shield recharge delay, active cover lease and extraction load failure. A mission-run reward ledger survives debrief UI reopening.

Representative combined combat capture: player + two companions, up to 12 active hostiles, 30 nearby civilian/ambient records, four cover transitions per second in the stress fixture, 60–120 committed shots/s under a separately configured stress weapon fixture, and bounded ability/status/proc work. Normal weapons need not generate that stress load. Report actual workload and hardware; do not add new budgets on top of the shared main-thread allocation. Scene loading, first shader use and audio memory are measured separately from warmed combat.

## Profile acceptance suite

FC-01: runtime creation validates each 60-point background, default 152 HP/80 shield/96 stamina/72 focus, one-time inventory and ship identity.

FC-02: actual carbine damage is 15 against armor 20 without shield, weak point 22.5; UI comparisons state those assumptions and no random crit is introduced.

FC-03: 40 EMP against 80 shield removes 60 shield; against 20 shield removes 20 shield and 26.666667 health, conserving incoming budget. Shield recharge/disruption and save restoration preserve the same state.

FC-04: Dexterity changes actual aim settling/sway/recovery; reticle and muzzle obstruction remain correct under camera/FOV/UI changes and reduced cosmetic shake.

FC-05: complete Jab→Breach→Anchor with correctly timed inputs, independent costs and legal handoffs; total stamina cost 42, default remaining 54 with regen suppressed. Shield Brace creates Counterdrive eligibility only for its accepted frontal melee block, with insufficient-stamina, shield-empty, expired-token and controller-chord cases.

FC-06: two squadmates contend for one primer; one consumes it and the other replans. Tactical pause queues legal intents, never grants a perfect timing grade or free focus.

FC-07: interrupt reload before/after insert, swap weapons, deplete companion ammo, and revisit a cache without creating rounds or medgel.

FC-08: test prepared-cover entry, occupancy race, destruction, muzzle exposure, narrow corridor and destroyed-anchor recovery with equal AI/player rules.

FC-09: complete all three core allocations through combat/technical routes; normal completion gives 750 XP/240 credits once, with distinct knowledge/custody/debrief outcomes.

FC-10: fail deployment/extraction loading and retry a team defeat; all actors, inventories, rewards, evidence and relationships remain one coherent generation.

FC-11: complete friendship and explicit interest/rejection for both crew; expanded release proves commitments and two later scenes each without exclusive combat-power advantage.

FC-12: use controller-only tactical orders, deployment correction, long translated text and 200% scale; resource/aim/subtitle/focus feedback remains clear.

FC-13: validate all XP thresholds, 26-point cap talent budget, research costs, no-loop economy and legal loadouts through standalone profile forms.

FC-14: external designers create a shield rule, weapon binding and mission branch with Editor closed; player tests explain one tactical combination and one crew disagreement.

FC-15: pass shared standalone/AOT/performance/rig/accessibility/save gates on the recorded current Unity/UMA checkout before profile release.

## Production gates

P0 proves cover, typed shield conservation, action/aim timing and coherent deployment/extraction. The opening milestone requires all FC gates relevant to its scope; expanded content adds full crew/romance continuation and levels 1–10. The full campaign is separately costed. A new mission cannot bypass shared inventory or narrative transactions through scene scripts to make a demo appear complete.

## Complete configuration coverage

The [runtime configuration map](07-Runtime-Configuration-and-Coverage.md) completes this plan's inherited defaults, named feature/field editors, companion utility and release proof. Every enabled definition must pass the shared PARITY gates as well as this profile's suite. Character presentation and optional romance gameplay follow the current story plan; the expanded release includes its five romantic quests and two activities per candidate, while the opening retains its explicitly smaller scope.

## Pause-mode scope and acceptance

Repeat cover occupancy/destruction, reload interruption, two primer consumers, downed commander orders, hidden versus observed gunfire and a declared mission-deadline fixture. Every gameplay deadline freezes in the reference tactical mode. Complete the mission with all three tactical settings off; live orders remain available.

The opening manifest includes pause/control, perception/surprise and tactical-order providers plus their runtime configuration/player views. It does not require players to turn them on. Apply PAUSE-01 through PAUSE-24 at the profile's actual supported scope: all eight option combinations, reason ownership, hidden information, input/cost/clock conservation, coherent scene/save behavior and observed usability. A small fixture does not pass another profile's providers or expanded content. [Shared pause plan](../../32-Optional-Real-Time-Pause-and-Surprise.md) contains the exact policies; no full-suspend support is added by this plan.
