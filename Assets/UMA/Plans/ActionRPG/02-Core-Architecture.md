# Core Architecture and Runtime Ownership

[Index](README.md) · [Contracts](20-Contracts-and-Schemas.md) · [SDK](17-SDK-Packaging-and-Extensions.md)

## Responsibilities and boundaries

Core owns session composition, service lifetimes, clocks, command scheduling, transaction barriers, capability discovery, diagnostic correlation, pause reasons and the runtime control plane. Its TacticalOrders service owns bounded intentions/dispatch records over registered command adapters; gameplay state remains with its existing owners. It does not own health, quest flags, inventory, relationships, or character visuals. Each domain exposes a small contract assembly that does not reference its implementation.

Use conventional C# domain services and Unity component adapters initially. Avoid adopting ECS for the entire framework before representative profiling demonstrates value. Jobs/Burst are candidates for isolated numerical or spatial work behind an adapter; they cannot call arbitrary domain services. No dependency-injection framework is required initially: explicit constructors and a composition root are sufficient.

## Dependency direction

```mermaid
flowchart TD
    Host[Game or Authoring Host] --> Composition[Composition Root]
    Composition --> Domains[Installed Domain Implementations]
    Composition --> Adapters[Unity Adapters]
    Domains --> Contracts[Capability Contracts]
    Adapters --> Contracts
    Contracts --> Core[Core Contracts and Value Types]
    Domains --> Rules[Rules and Definitions]
    Rules --> Core
    Authoring[Module Authoring Contributions] --> AuthoringAPI[Authoring Contracts]
    Authoring --> Contracts
    UI[Player UI Presenters] --> Contracts
    Save[Persistence Coordinator] --> StateAPI[State Participant Contracts]
    Domains --> StateAPI
```

Arrows denote compile-time dependencies. Runtime service relationships are resolved by the composition root. Abilities may consume Stats and Combat contracts; neither implementation references Abilities. Narrative submits domain operations through registered effect planners. Relationship and Narrative interoperability is registered by the host/integration package, not reciprocal implementation dependencies.

## Assemblies and package shape

Planned namespaces are `Rpg.Core`, `Rpg.Definitions`, `Rpg.Stats`, and equivalent feature names. Packages generally separate Contracts, Runtime, Unity, Authoring, and optional BuildTools assemblies. Examples and tests are companion packages, especially for every optional UMA plugin. Authoring is a runtime assembly; BuildTools alone may reference UnityEditor.

A module manifest contains module ID/version, minimum framework version, required and optional capabilities, registrations, state schema version, and authoring contribution IDs. Startup validates versions and detects dependency cycles before opening a save or scene. Missing required capabilities produce a readable report. Optional UI sections are absent when the relevant capability is unavailable.

Lifecycle: discover → validate → construct → register state owners → load definitions → open session → bind Unity world → begin simulation. Shutdown reverses this order, stops command admission, cancels async work, drains or cancels effects, unbinds visuals, and releases asset handles. Partial startup failures dispose only successfully created participants.

## State and identity

Definitions are immutable revisioned data. State owners hold mutable instance data. Queries return snapshots or read-only views, never writable collections. Unity scene objects carry an entity binding, not the canonical game state itself. Unloading a view cannot erase a persistent quest actor.

Core also owns CampaignId, selected profile/revision, creation operation and campaign save namespace. A profile resolves typed owner presets and actual required capabilities before constructing a candidate campaign; activation occurs only after all participants validate. Creation retries reuse stable grant-entry keys. Starting another profile cannot reinterpret an existing campaign's health, quest, relationship or custody chunks. [Profile/campaign contracts](29-Starting-Profiles-and-Campaign-Contracts.md) defines this boundary and the durable mission transition process.

Content IDs are immutable namespaced strings such as `demo.ability.stormlance`; a display-name change never changes the ID. The authoring tool generates collision-resistant IDs and allows an explicit readable suffix at creation. Persistent entities use saved UUIDs. Session handles are allocation counters plus session generation and are invalid outside that session. Subobjects such as an effect source have their own stable operation/source IDs.

Never use GetInstanceID(). Asset GUIDs are converted into catalog references during asset preparation and are not assumed resolvable by AssetDatabase in a build.

## Command, query, event model

Commands express an intent and enter one session scheduler. Every command carries its issuer, operation ID, expected revision where required, and diagnostic correlation. Validation returns success or structured reasons, such as insufficient available mana, target unavailable, or relationship stage incompatible. Queries can provide an explanation without mutating state.

Events report committed facts. Consumers may schedule later commands, but event delivery is not the mechanism that guarantees a reward, payment, title effect, quest objective, or linked skill. In-memory notifications serve presentation and diagnostics. Required follow-up work is prepared as an owner-held durable job in the same transaction as its cause, then dispatched after commit. CombatLinks owns reaction jobs; Narrative owns objective/consequence inbox entries. Each job has an idempotency key and delivery state. Saving between cause and dispatch must preserve the job. Pure registered transaction contributors may propose these jobs; arbitrary event callbacks cannot mutate a transaction.

No universal untyped message bus is required. Capability-specific event streams have explicit subscriptions disposed with their owner. Diagnostic recording can aggregate these streams into a bounded causal trace.

## Transaction protocol

Cross-owner operations use a small single-threaded transaction coordinator, not a distributed transaction framework:

1. Resolve the command against a frozen content generation and current owner revisions.
2. Ask each participant to prepare a change set without mutating live state. Include reservations and idempotency checks.
3. Validate all changes and invariants. If any fail, dispose preparations and return reasons.
4. At a simulation barrier, apply prepared in-memory changes. Apply operations must be prevalidated, bounded, allocation-controlled, and free of I/O or user callbacks.
5. Advance revisions, record the operation in relevant owner ledgers, and publish the committed notification batch.

Unexpected apply faults abort the session to the last safe checkpoint rather than continuing with half a reward. A development assertion identifies the failing participant. Do not claim arbitrary external actions are rollback-safe. Asset loads, audio, analytics, file writes, and network work happen outside the commit and have separate failure policies.

Example: a quest reward prepares quest completion, inventory currency, title acquisition, and title-granted stat effects. Those changes commit together. A missing icon can delay a toast; it cannot revoke earned currency. A full inventory uses the declared reward-overflow container or blocks with a clear explanation before completion.

## Simulation order and clocks

Initial reference tick: 60 Hz gameplay and a matching Unity fixed-step target, subject to measured cost. Rendering interpolates presentation where appropriate. Each tick follows this schedule:

1. Admit timestamped input history; process due expirations, already accepted dispels, and life/control restrictions. Build eligible intents from input, AI, and previously committed jobs.
2. Arbitrate action claims and prepare/commit starts, releases, costs, and combo handoffs. Advance action phases and sample the authoritative motion/contact poses for the impending step.
3. Coordinate motor/physics simulation; collect and deduplicate contacts and projectile impacts. The physics adapter documents its observation tick and cannot add a second autonomous simulation step.
4. Resolve ordered impact batches. Each impact atomically commits resource/status/life changes and required reaction/objective jobs. Stable ordering is simulation timestamp, activation sequence, delivery/pulse sequence, then target identity. Already committed deliveries can trade hits; a dead actor cannot start a new ordinary action. Pre-defeat prevention is part of impact preparation, never a later heal listener.
5. Process eligible narrative/social jobs and other bounded commands. A reaction caused on tick N becomes eligible no earlier than N+1; no recursive damage application inside the impact commit.
6. Publish presentation notifications, apply pending pause reasons, and offer a save/publication barrier after all current transactions finish. A coherent pause boundary does not itself meet checkpoint or migration readiness. Check the pause fence before another tick, including within a catch-up loop.

This is an ordered sequence of bounded transactions, not one giant transaction for the whole frame. [Combat links](24-Combat-Integration-Procs-and-Combos.md) specifies hit identity, input eligibility, and causal ordering; [actor lifecycle](26-Status-Control-and-Actor-Lifecycle.md) specifies simultaneous death/control behavior.

Combat, effects, and cooldowns use simulation ticks. The game calendar derives from simulation time with a profile rate. UI and authoring camera feedback use unscaled time. Wall time is for timestamps; offline progression is disabled by default. Optional tactical pause freezes all gameplay clocks and accepts only bounded planning intentions; resuming validates them through normal owners. [Plan 32](32-Optional-Real-Time-Pause-and-Surprise.md) defines the complete clock/provider matrix, independent settings, reason tokens, input fences and surprise rules. Resume/error/loading controls run outside the frozen gameplay scheduler; no paused wall time becomes catch-up work.

Combo input timestamps are a deliberate finer-grained exception: map input-event time into integer microseconds on the appropriate simulation/action clock, preserving events between ticks. Use half-open eligibility windows; execution still occurs on simulation ticks. Hit stop freezes declared action/motion clocks while cooldowns continue; the reference profile suspends new precision grading during hit stop. Clock mapping, buffered input, accepted combo tokens, and job deadlines are explicit state. Neither rendered frames nor callback arrival time judges timing success.

Random streams are named by owner and purpose, have saved seeds/state, and do not depend on UI calls. Pure-rule tests are reproducible. Physics, external animation, and platform floating-point differences are outside a bit-exact replay guarantee.

Authoring shows both requested seconds and compiled tick timing. Reference quantization rounds phase durations to the nearest tick, midpoint away from zero, with a one-tick minimum for positive gameplay phases. Zero-duration phases are explicit. Cues are clamped/validated against their compiled phase, and timing differences appear before publication. For example, 0.18 s becomes 11 ticks (183.33 ms) at 60 Hz; a 0.12 s phase becomes 7 ticks (116.67 ms). Never conceal quantization in a tooltip that promises a different effective timing.

## Optional cooperative multiplayer assessment

Co-op is outside P1–P4 scope. If selected, prefer an authoritative host/server owning world state, combat resolution, inventory, quest progression, and shared narrative facts. Clients send player intentions; they do not publish trusted damage values, grant items, or change content definitions. Content/package hashes must agree before joining. The existing command/owner model helps isolate authority but does not implement transport, replication, prediction, reconciliation, matchmaking, or security.

The first proposed co-op scope is two to four players in one shared world with host-owned campaign saves. Movement/aim may need client prediction and server reconciliation; consequential ability/resource operations remain authoritative. Physics assemblies require an ownership and replication strategy and cannot assume cross-machine deterministic simulation. Shared construction therefore needs a dedicated networking spike before entering scope.

Narrative requires product decisions: default shared world quests have one authoritative outcome selected by a designated conversation leader, with an optional explicit voting policy. Personal quests and relationships are keyed by player character, not by connection ID. NPC memory identifies which player acted and which companions witnessed it. A shared scene can reserve participants without overwriting another player's personal romance agreement. Late join/reconnect receives a consistent snapshot and relevant current scene checkpoint.

Tactical pause cannot freeze a server whenever one client opens a menu. Choose unanimous pause, host-controlled pause, or non-pausing tactical orders and disclose the choice in the profile. Save ownership, host migration, disconnect custody, loot distribution, dialogue interruption, and absent-player consequences require explicit contracts. The provisional first co-op profile excludes host migration and cross-campaign item transfer to contain scope, subject to product approval before implementation.

Before funding co-op, prototype latency, packet loss, concurrent reward claims, reconnect during a dialogue/ability, and two players proposing conflicting world changes. Record added engineering/QA/content costs and revise the roadmap. If co-op becomes a launch requirement, make that decision before P2 expansion rather than treating it as a late networking adapter. No transport or service provider is selected by this plan.

## Configurable controls and authoring

The Project workspace selects profile, installed capabilities, time scale policy, simulation limits, diagnostic detail, and supported save policy. Combat → Pause & Tactics and player Settings → Gameplay → Pause & Tactics expose permitted pause policies/overrides through UI Toolkit. Basic mode exposes presets. Advanced mode shows dependency order and effective settings. Lifecycle settings apply at next session; a display-only diagnostic filter applies immediately. Disabling a pause option never releases unrelated active holds.

The player sees readable errors and appropriate loading progress, not module internals. Developers see session state, owner revisions, command history, pending reservations, causal links, and active clock values. A “why unavailable?” query is identical whether invoked by UI, AI debug, or an authoring preview.

## Persistence, failures, and scale

Core saves session identity, clock values, random streams, and committed global transaction sequence at a barrier. Domain owners save their own state. Async presentation completion callbacks include session/view generation so a response from an old scene cannot bind to a new entity.

Initial caps: 1,024 gameplay commands per tick, 128 operations per atomic transaction, depth 8 and 64 follow-up triggers per root operation. A transaction that cannot fit is rejected before it commits. A causal chain exhausting its budget rejects remaining uncommitted children with a trace; it never undoes an already committed parent hit. Required queued work uses bounded fair scheduling and explicit expiration/rejection rules, not silent drops. Delays, projectiles, and status pulses preserve ancestry and cannot reset a root's budget. These are validation defaults to tune against legitimate content. No per-frame global scene scans.

Actors, StatusEffects, CombatLinks, and Encounters are separate state participants described in plans [24](24-Combat-Integration-Procs-and-Combos.md), [26](26-Status-Control-and-Actor-Lifecycle.md), and [27](27-Encounters-Bosses-and-World-Continuity.md). Their integration packages consume contracts and register pure planners; they do not create reciprocal runtime implementation references. A save barrier captures queued required jobs with owner revisions. Do not stop input while waiting for safety: gameplay must be allowed to finish the action that makes a checkpoint safe.

## Acceptance and phase

CORE-01: start a minimal game with only declared modules; missing capabilities produce actionable errors. CORE-02: inject a preparation failure into a quest reward and observe no partial owner changes. CORE-03: repeat an operation ID and obtain its prior result without duplicate mutation. CORE-04: unload/reload a scene while an asset request completes; no stale binding occurs. CORE-05: pause/resume preserves clocks and reservations. CORE-06: build runtime/authoring assemblies without UnityEditor references. Core ships in P1, with P0 transaction and lifecycle spikes.
