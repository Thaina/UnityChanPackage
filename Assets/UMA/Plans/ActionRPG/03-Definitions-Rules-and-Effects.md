# Definitions, Rules, Formulas, and Effects

[Index](README.md) · [Architecture](02-Core-Architecture.md) · [Schema examples](20-Contracts-and-Schemas.md)

## Purpose and ownership

This module provides the shared language used by spells, titles, equipment, relationships, and quests. It owns definition compilation and pure evaluation. It does not directly own the state those rules change. An effect planner produces typed operations for the appropriate domain owner; it cannot mutate arbitrary objects.

The authoring experience should say “Target is wet” and “Increase maximum stamina by 10,” while developers retain typed contracts and predictable execution. Do not expose raw reflection paths as the primary design language.

## Definition structure

Every definition has ID, schema version, type ID, display/localization keys, tags, source package, optional template parent, typed payload, and provenance. Content revisions are identified by canonical hashes and package generations. Display labels and folder organization can change without breaking references.

Every field descriptor declares value type, unit, default, allowed range, null behavior, context dependencies, help key, editor control, reference type, override permission, and apply policy. Valid apply policies are presentation-immediate, next-activation, paused-recompute, next-session, and rebuild-required. Extensions must supply these descriptors before their fields appear in tools.

Authoring stores canonical UTF-8 JSON with deterministic property ordering and stable list-entry IDs. Build/activation compiles definitions into immutable, indexed runtime records. Store graph layout separately from executable graph logic so moving a node does not change gameplay hashes.

## Resolution and override order

There are two distinct pipelines:

1. **Definition compilation:** schema defaults → project content defaults → template ancestors from root to leaf → concrete definition → selected variant → explicitly ordered package patches. A patch may change only fields permitted by the target schema. Conflicting patches require a declared resolution; load order cannot silently decide.
2. **Session configuration:** compiled definition → selected profile's permitted runtime overrides → difficulty overrides → allowed spawn/instance overrides → approved live-session overrides.

Runtime stat modifiers are not another configuration layer. They are source-owned state evaluated by Stats after configuration resolves. The Effective Value panel shows both configuration provenance and, separately, active modifier contributions.

Template cycles are rejected. Arrays use stable element IDs with explicit add/update/remove operations; positional merging is forbidden. Removing a referenced entry produces a dependency error. Changing an ID requires an explicit migration map and is never a normal rename operation.

Profile compilation expands required capability providers and typed preset references, including background grants, progression, UI layouts and physical route requirements. A profile variant is a declared data override, not permission to mutate arbitrary services. Separate `hb.*`, `fc.*`, `ws.*` and `demo.*` content namespaces prevent fictional identities and numerical fixtures from overwriting each other. Difficulty and accessibility overlays declare allowed fields and safe application points. See [29](29-Starting-Profiles-and-Campaign-Contracts.md) for validation and campaign locks.

## Typed conditions and queries

Supported contexts include actor, target, item, location, quest run, relationship pair, and world snapshot. Conditions declare their required contexts and capabilities. An ability can use `Target.HasTag(wet)` only when a target is available. A dialogue condition querying relationship commitment must declare the Relationship capability.

Pure condition operators include All, Any, Not, Compare, HasTag, HasFact, HasItem, InRange, HasTitle, RelationshipStage, and capability-provided queries. Evaluation returns true, false, or unavailable with reasons. Unavailable is not silently equivalent to false in authoring; players receive a suitable generic unavailable message when content details should remain hidden.

Gameplay condition checks do not perform file reads, scan every entity, or allocate arbitrary collections. Query results use the current stable evaluation snapshot. Decisions that must remain valid at commit are revalidated by their state owner.

## Formulas and numerical rules

Use a small typed expression language represented as an abstract syntax tree. Support arithmetic, comparisons, min/max/clamp, named curves, bounded lookup tables, and approved read-only functions. No loops, reflection, file access, or arbitrary code evaluation. Functions declare units and contexts.

Compile and validate dimensional compatibility. Adding seconds to health points is an error. Division by zero, non-finite output, missing input, and recursion produce structured diagnostics. Derived-stat dependency graphs must be acyclic. Preview uses the same compiled evaluator as gameplay and exposes intermediate values.

Default limits: expression depth 32, 256 nodes per formula, 64 conditions per simple group, and 2,048 evaluated nodes per root operation. Limits are project policy with measured justification before raising. Formula authoring offers a sentence builder, a visual dependency view, and an advanced expression view sharing one AST.

Example: `maxHealth = baseHealth + vitality * healthPerVitality`. The preview displays baseHealth 100, vitality 12, healthPerVitality 8, result 196 health points. It also shows which inputs can change and which definition supplied the coefficient.

## Effects and triggers

An effect definition declares operation kind, target selector, magnitude/formula, duration clock, stacking policy, refresh policy, removal policy, required capabilities, and presentation cues. Supported primitives include damage, healing, resource change, stat modifier, tag/status application, item transfer, fact change, title grant, quest operation, and relationship memory/change through their owners.

StatusEffects owns runtime effect instances: effect ID, definition revision, source entity/life, source-instance ID, target/life, start/end tick, next pulse, stacks, snapshot values, and operation lineage. Rules supplies pure compilation/planning; Stats owns only the resulting numeric modifiers/resources. Passive equipment/title effects keep stable source leases; reconciling a lease must not reapply its one-time entry operation. [Status and lifecycle](26-Status-Control-and-Actor-Lifecycle.md) defines duration, refresh, dispel, death, and source-removal behavior. Wall-clock passage does not expire effects by default.

Stack policies are explicit: independent, refresh, replace-stronger, add-stacks-with-cap, or reject-duplicate. “Stronger” requires a declared comparison metric and tie-breaker. Dispel and immunity policies specify applicable categories. Snapshot-at-application and reevaluate-on-dependency-change are distinct options.

Trigger definitions select typed outcome records. CombatLinks prepares durable reaction jobs alongside the causing impact, then submits permitted ability commands no earlier than the next tick. An observer alone cannot guarantee activation. Each root operation carries visited trigger/source occurrences, depth, and a shared budget. Defaults: depth 8 and 64 trigger firings. Reject only uncommitted descendants when a budget is exhausted. [Combat integration](24-Combat-Integration-Procs-and-Combos.md) defines on-hit, on-damage, on-block, on-defeat, proc scopes, roll keys, and primer consumption. A critical hit is a property of one hit, not a second hit notification.

## Typed behavior bindings and connected rules

Any installed consumer may declare a `ParameterDescriptor`: semantic ID, value type/unit, bounds, required actor/weapon/target context, sampling policy, smoothing policy, and explanation provider. Stats supplies values to that descriptor through a validated binding. Damage, aim settling, sway amplitude, movement acceleration, and cast rate use this same mechanism; no arbitrary C# property paths or reflection writes are exposed to content. See [aiming and stat consumers](25-Aiming-and-Stat-Driven-Handling.md).

Validate dependencies across derived stats, modifier formulas, and consumer inputs. A damage event feeding a stat change is a scheduled state transition, not a recursive formula edge. A modifier that reads its own resulting stat must use an explicitly defined pre-modifier/base input or fail cycle validation. Sampling a new live stat value does not unpin a running action's definition revision: formula/configuration revision and sampled state revision are separate trace fields.

The authoring registry supplies sentence builders for trigger filters, combo windows, effect stacks, and stat bindings as well as advanced AST views. Unsupported contexts are rejected at authoring time: an area proc cannot assume a single hit target, and a targetless self-buff cannot query an undeclared enemy's resistance. Validate compatible units, required animation/action channels, and installed capabilities before publication.

## Transactions and live edits

Pure evaluation creates a proposed effect batch. Domain planners prepare changes through the Core protocol. A multi-effect spell cannot charge mana successfully and fail to create its required gameplay effect because a late authoring reference was missing: dependencies are validated before activation. Optional presentation failures are handled separately.

Draft edits do not touch running instances. Publication creates a candidate generation; approved activation selects it for a preview or compatible campaign. Publication alone never changes a locked campaign. After activation, eligible next activations use the selected generation, while running ability/effect instances pin their original generation unless an explicit migration is supported. Derived-formula edits require a paused recomputation with a preview of resource clamps and invalid builds. [Profile conformance](30-Profile-Conformance-and-Runtime-Configuration.md) defines selection, activation and field/UI completeness.

## Authoring and diagnostics

The shared Rule Builder has a searchable primitive catalog, context-aware slots, typed reference pickers, examples, and plain-language summaries. A test fixture selects actor/target snapshots. The result view lists every evaluated condition, intermediate formula, selected target, proposed operation, and failure reason.

Content search supports “used by,” “depends on,” “modified by,” and “can trigger.” Validation distinguishes errors blocking publication, warnings requiring acknowledgement, and informational recommendations. A warning is not permission to ship a missing required capability.

## Failure handling, performance, acceptance

Compile expressions once per content generation; cache derived dependency indices. Evaluate only invalidated formulas and relevant subscribed triggers. Cache keys include context revisions so old target state cannot leak into new results. Use bounded diagnostic buffers; verbose traces are opt-in outside tools.

RULE-01 rejects cycles and unit mismatch with a clickable path. RULE-02 shows the same numerical result in preview, combat, and tooltip. RULE-03 stops a self-triggering effect and preserves a consistent transaction state. RULE-04 removes an equipment/title source without removing another source's identical effect. RULE-05 explains every effective override. RULE-06 loads only explicitly registered AOT-safe primitives in an IL2CPP build. Deliver the definition/formula foundation in P1 and expand domain primitives during P2/P3.

## Pause policy and rule safety

[Plan 32](32-Optional-Real-Time-Pause-and-Surprise.md) adds typed pause/trigger/order policy definitions over the same field registry. Core owns the pause policy and runtime control state; registered pure contributors produce surprise evidence with its cause. A data effect cannot call a global time setter, execute arbitrary UI logic or recursively pause/resume a session. Explicit runtime factories edit all rule fields, enums, conditions, timing units and bounded lists. UI.02 supplies these builders in M1–M2; UI.21 supplies pause-specific views in M2. Invalid or missing clock/awareness/order providers block the affected advertised option instead of substituting hidden defaults.
