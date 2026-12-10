# World, Exploration, Interactions, and Construction

[Index](README.md) · [Narrative](11-Quests-Dialogue-and-Narrative.md) · [Content](15-Content-Persistence-and-Mods.md)

## Purpose and responsibilities

Create places that invite curiosity and respond consistently to player tools. World owns region lifecycle, persistent entity records, interaction availability, environmental state, and spatial services. Unity views, physics bodies, and loaded scenes are representations of that state. Construction is an optional module owning assemblies and device networks.

World does not own quest conclusions, relationship interpretation, or item inventories. It reports facts such as a passage becoming traversable. Other domains decide what those facts mean. Dependencies are Core, Rules, Content, and optional movement/physics capabilities.

## Definitions and state

RegionDefinition includes stable region ID, asset catalog references, neighboring regions, load/unload thresholds, navigation provider, safe anchors, encounter slots, persistence policy, and simulation tiers. WorldObjectDefinition includes interaction affordances, material tags, durability/state transitions, ownership, and persistence classification.

InteractionDefinition combines discoverability, eligibility, approach/anchor, action request, result operations, and failure explanation. EncounterDefinition defines participants, goals, spawn conditions, escalation, reward source, reset policy, and narrative restrictions. EnvironmentalRule defines source, target material/state, threshold, result, propagation budget, and presentation cues.

Persistent state records entities by UUID, region membership, transform/anchor, changed state, references to Items-owned custody where relevant, and removal tombstones. World never keeps a second mutable inventory ledger. Static untouched props need only their placement definition. Save deltas rather than a full duplicate of every scene object.

## Streaming and simulation tiers

Load regions asynchronously through reference-counted asset leases. A region becomes active only after required content and state are available. Spawn persistent actors by identity and reconcile existing bindings; loading adjacent regions must not create two versions of the same companion.

Tiers are active physical simulation, nearby reduced behavior, distant abstract simulation, and dormant persistent record. Transition policies specify which timers and events advance. Narrative-significant events remain explicit; distant abstraction cannot randomly kill a critical actor without an authored rule.

Cross-region transfers reserve the destination and commit identity/location once. Unload waits for or checkpoints active transactions and interactions. If loading fails, retain the current safe region and show a recoverable error. A fallback anchor handles invalid locations after content migration.

## Exploration and traversal

Landmarks, sightlines, sounds, rumors, and NPC directions create discovery opportunities. Map reveal, compass detail, quest markers, and navigation assistance are profile choices. Reward discovery through new possibilities, information, shortcuts, stories, and resources; avoid only distributing larger piles of currency.

Traversal capabilities start with the Combat/Motor baseline. Swimming, climbing, gliding, mounts, and vehicles are optional providers with movement states, stamina/resource rules, camera modes, interruption policies, and save anchors. New ability content can use an installed traversal primitive; a new traversal solver requires code.

Wildsong explicitly requires prepared climbing, a bounded glider/lift and anchor/object manipulation; Frontier explicitly requires prepared cover and mission region-transfer support. These are optional to other profiles but block the selected profile's export until implemented and verified. [29](29-Starting-Profiles-and-Campaign-Contracts.md) defines support/airborne identity, reached recovery anchors, collision/occupancy claims and resource reachability. Mandatory routes are tested solo, at minimum stats, without expendable items and with changed/missing props. A static route graph is useful validation, not proof of physical reachability.

Material state uses declared abstract units where no physical simulation is promised. Wildsong's heat/moisture thresholds and decay are configurable rules, with StatusEffects owning actor Wet/Burning and Combat owning harm. Prepared machinery interactions can use existing affordances without requiring the optional general Construction module. Core critical routes must not silently depend on future construction, buoyancy or rope simulation.

Stealth combines perception, noise, visibility factors, cover/occlusion, and evidence. Investigation supports discoverable clues with reliability and interpretation. Neither should depend on every quest implementing its own detection logic.

## Environmental rules

Reference interactions include wood ignites above a heat threshold, water applies Wet and suppresses compatible fire, electricity gains a Wet-target damage interaction, wind pushes eligible light bodies, weight actuates pressure plates, and movable bodies can block or support a route. These are proposed rules, not promises of a physically complete chemistry simulation.

Each rule declares affected tags, spatial reach, transfer amount, cooldown, stability threshold, and chain budget. Resolve queued interactions at bounded intervals. Example caps: 32 environmental reactions per root interaction and four propagation hops, within the shared root budget of 64 follow-up triggers/depth 8, plus region work quotas. Handoffs to Combat, delayed hazards, and projectiles keep the same ancestry. Reaching a limit rejects remaining uncommitted descendants with a trace and retains committed state. Fair deferred scheduling is distinct from an exhausted causal budget.

General rules apply consistently. An authored exception carries a reason and a player-readable affordance where possible. A story-critical nonflammable object needs material logic or presentation that supports that property. “Critical” must not invisibly mean immune to every tool.

## Combat and continuity integration

Environmental damage, falls, drowning, traps, destructible objects, and construction impacts use registered Combat operations with explicit origin/attribution, damage type, source/target life, and hit-trigger policy. Wet/burning/control effects are owned by StatusEffects; World supplies persistent environmental conditions and bounded exposure queries. Object damage adapters declare valid hit zones, break state, and reward/interaction rules. Do not subtract actor health or apply spell effects from physics callbacks.

World owns entity existence, region transfers, discovered locations, map/fog state, persistent interaction records, and rest/travel orchestration. Actors owns life state; [Encounters](27-Encounters-Bosses-and-World-Continuity.md) owns encounter generations, boss phases, respawn eligibility, and retry rules. Scene unload is neither death nor an encounter reset. World coordinates rest, waiting, fast travel, time advance and associated party transfer over owner readiness and prepared operations under plan 27's protocol; Items owns fees and Encounters supplies combat restrictions. Weather/calendar changes can update exposure and schedules without replaying every absent combat frame.

All gameplay interactions declare range, line of sight, target validity, duration, cancellation, action claims, cost/reward commit point, and save policy. Lockpicking, harvesting, takedowns, dialogue, object manipulation, and mounting are reusable ability/interaction templates. Runtime prompts prioritize one eligible action and expose alternatives deliberately. Actor death or target destruction invalidates stale prompts and reservations. Traversal-specific party follow/teleport fallback must be authored; do not silently strand a quest companion across a gap.

WORLD-07 verifies environmental damage and spell reactions share deduplication/causal limits. WORLD-08 verifies rest/travel cannot bypass combat or harmful effects and failed destination loading preserves the party. WORLD-09 verifies discovery/map/codex state persists independently of loaded views. ENCOUNTER-01 through ENCOUNTER-08 supply the required continuity coverage.

## Optional construction

Construction is a separately gated investment. Define permitted pieces, attachment sockets, joint types, mass/strength limits, energy devices, control inputs, ownership, and assembly persistence. The initial scope is catalog pieces and validated joints, not arbitrary mesh welding or fully general machinery.

An assembly has a saved UUID, piece IDs, local transforms, connections, device parameters, and state checkpoint. Validate disconnected/overloaded structures before activation. The preview shows snapping, load constraints, invalid joints, and estimated simulation cost. Undo applies during authoring/build mode; undoing active gameplay destruction requires an explicit game mechanic.

P0/P5 proof fixtures test 20-piece and 100-piece assemblies, moving platforms, save/load, streaming boundaries, high forces, and player/companion traversal. Constraints and caps must emerge from measured stability. Zelda-scale freedom requires major solver, content, UX, and QA work; it is not represented as a cheap extension of inventory crafting.

## Optional life and ownership systems

Housing records property ownership, accessible spaces, placed catalog objects, storage, and resident assignments. Settlement management adds explicit resource/production schedules and responsibility rules. Family/household systems integrate Relationship agreements and Narrative milestones. Survival adds resource/environmental pressure through Stats and World. Each is independently installable, with named dependencies and save chunks; none is secretly required for core quests or romance.

## Authoring and player workflow

World workspace provides region lists/maps, catalog placement, transform tools, interaction forms, encounter templates, weather/time controls, material rule tables, and simulation overlays. Designers can place prepared assets, define encounter triggers, and connect known interactions in the standalone build. Source terrain sculpting, mesh authoring, lighting preparation, and nav baking remain explicit art/build workflows unless a verified runtime capability is delivered.

Runtime placement that affects navigation uses a supported dynamic obstacle/link provider or validated rebuild workflow. The tool warns before publishing placements the chosen navigation provider cannot represent. Prepared scene import is not mislabeled as runtime world authoring.

Player interaction prompts show intent, requirements, and consequences where known. Multiple available actions use a short context selection rather than changing a single button unpredictably. Controller build mode provides snapping and numeric adjustment alternatives to mouse precision.

## Acceptance, persistence, and scale

WORLD-01 streams a persistent actor across regions without duplication. WORLD-02 preserves changed/broken objects and tombstones. WORLD-03 recognizes an unscripted bridge solution through facts. WORLD-04 enforces environmental budgets without freezing. WORLD-05 invalidates a path after placement and provides an alternate route. WORLD-06 loads a failed region safely. BUILD-01 saves/reloads a moving assembly within an agreed error tolerance. BUILD-02 keeps a capped device network stable. P1/M2 supplies persistent identity/codecs before actor binding; P2/M3 spatial/navigation, P2/M4 interactions/material/rest, P3/M5 full Hearthbound continuity; broader traversal/streaming in P4, construction and life systems in P5 after independent gates.

## Pause, streaming and navigation handoffs

ENG.22 supplies identity in M2 and spatial/navigation integration in M3, before character binding. HBW.02 adds the M4 arena/material/rest baseline and M5 world continuity; UI.11 provides the corresponding records, placement and interaction forms at each stage.

Tactical pause freezes weather/calendar/material decay, environmental reactions, moving supports and discovery. Loading/decoding can complete, but authoritative spawn/despawn, nav/link invalidation and path result installation wait for a valid resumed boundary. Retain frozen support and entity identities; paused camera movement cannot discover regions or reset an airborne episode. World rest/travel still needs all owner readiness and cannot be used as Resume, an escape from combat or a free resource reset. Provider failure remains visible through the live control plane.
