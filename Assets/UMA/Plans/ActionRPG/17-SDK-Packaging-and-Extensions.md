# SDK, Packages, and Extension Workflows

[Index](README.md) · [Architecture](02-Core-Architecture.md) · [Contracts](20-Contracts-and-Schemas.md)

## Goals and responsibilities

An experienced C# developer should be able to add a narrow behavior without understanding every game system. The SDK owns registration contracts, diagnostic conventions, public compatibility policy, example templates, and package validation. Domain services still own their rules and data.

The default is explicit registration and typed interfaces. Avoid runtime scanning of every assembly, magic naming conventions, or generated code that hides control flow. Generated registries/property bags may be used at build time if their output and diagnostics remain inspectable.

## Package boundaries

Proposed package IDs use `com.<publisher>.rpg.<feature>`; the actual publisher namespace is an unresolved distribution decision. A feature package contains Contracts, Runtime, Unity adapters where necessary, Authoring contributions, documentation, and optional BuildTools. BuildTools alone may reference UnityEditor. Contracts stay small and stable.

Examples and tests ship as separate companion packages. This is mandatory for every optional UMA plugin and the recommended convention for all optional framework modules. The installer lists parent and companions together:

```text
RPG Relationships
  Relationships Examples
  Relationships Tests
UMA Character Adapter
  UMA Character Adapter Examples
  UMA Character Adapter Tests
```

Dependency validation explains why a module is required and what content will stop working if removed. Runtime disabling is supported only where the module declares a valid transition. Uninstalling a stateful module during a running quest is not a generic checkbox operation.

Profiles resolve concrete providers for capabilities such as Evidence, Missions, PreparedCover and Wildsong traversal/material tools. An optional package can be required by a particular profile without becoming a global framework dependency. [Profile contract 29](29-Starting-Profiles-and-Campaign-Contracts.md) specifies registration/ownership and publish gates. Provider examples/tests stay companion packages; test content does not satisfy a missing production provider by merely declaring its capability name. Minimal-profile builds and one deliberately missing-provider fixture are required SDK integration evidence.

## Public API conventions

Commands have immutable request/result types, operation ID, caller context, and structured errors. Queries return snapshots with revision and explanation where needed. Events describe committed outcomes in past tense. Async APIs accept cancellation and must reject completions for obsolete session generations.

Use content IDs for definitions, entity IDs for persistent actors, and typed value objects for units. Never expose raw dictionary mutation or Unity object identity as a domain key. Capability contracts declare required contexts and save implications. Public docs show call sequence, ownership, failure modes, and one real use case.

Illustrative registration sketch, not compilable production API:

```csharp
registry.RegisterEffect("rpg.effect.restore_poise", definitionCodec, planner);
registry.RegisterFieldSchema("rpg.effect.restore_poise", fieldSchema);
registry.RegisterValidator("rpg.effect.restore_poise", validator);
registry.RegisterAuthoring("rpg.effect.restore_poise", formContribution);
registry.RegisterPreview("rpg.effect.restore_poise", fixtureFactory);
```

A registered primitive advertises capabilities, contexts, serialization version, limits, and help. The registry rejects duplicate IDs. Every runtime type needed by IL2CPP is explicitly rooted/generated; arbitrary data cannot instantiate arbitrary CLR types.

## Extension recipe: new effect primitive

Example: RestorePoise removes a bounded amount of stagger from an actor using Combat's prepared operation contract.

Expected files: definition/value schema; planner; validator; registration module; authoring help/example; companion test fixture. The planner performs a pure query, clamps the amount, and prepares a Combat operation. It never reaches into a MonoBehaviour field. The validator checks unit, nonnegative amount, actor context, and Combat capability. The authoring form is generated from descriptors unless a custom widget is justified.

Tests cover negative input, missing actor, maximum restoration, repeated operation ID, and save/load of any persistent source. A new primitive requires an application rebuild; new content using it does not. Document this distinction in the tool's publication report.

## Extension recipe: new quest objective

Example: HoldArea requires eligible actors to remain within an area for a configured simulation duration. Files: objective definition; runtime objective handler/state codec; area-query adapter or existing contract binding; validator; registration/authoring contribution; companion tests.

The handler uses indexed occupancy dependencies and schedules bounded tick updates only while active. Recomputable current occupancy can use notifications; irreversible objective transitions use Narrative's durable inbox/transaction contributor so a save cannot lose them. It owns progress in the quest run's objective state. Policies define whether leaving resets, pauses, or decays progress. Pre-acceptance credit and save restoration are explicit. It does not scan every world entity every frame.

Test leaving/reentering, pause, region unload, actor death, save/load near completion, and duplicate completion events. The tool adds a readable duration/area form and a preview timer automatically through the objective contribution.

## Extension recipe: relationship condition

Example: RememberedPromise tests a significant relationship milestone and whether its evidence is known to the character. Files: condition definition; pure evaluator; schema/validator registration; documentation; companion test fixture. No new save chunk is needed if existing milestone state is sufficient.

The evaluator reports absent evidence separately from an unfulfilled promise. It cannot mutate trust while checking eligibility. Test directed pair reversal, unknown evidence, fulfilled/broken states, and content migration. This small extension should not require editing the Dialogue implementation.

## Extension recipe: character/animation adapter

A new avatar provider supplies catalog preparation contracts, appearance codec/migrations, build lifecycle, semantic rig/socket resolution, cancellation, and cleanup. An animation provider supplies action-phase mapping, cue presentation, root-motion requests, checkpoint restoration, and diagnostic playback.

Typical implementation is six to ten focused files plus companion fixtures, depending on external SDK integration. Contract tests cover rebuilds, missing sockets, canceled async work, body variants, paired scenes, and asset lease balance. Third-party SDK constraints are documented rather than concealed inside gameplay code.

## Extension recipe: optional module

Example: Housing defines property/residence state, ownership commands, queries/events, state codec, content schemas, authoring screens, player UI contributions, and migrations. Its manifest requires World and Items and optionally integrates Relationships through a separate contribution. The framework shell is not edited to add a hardcoded Housing tab.

The module declares uninstall/load behavior and provides a data-only example pack plus test companion. A minimal-game test starts the framework both with and without Housing. Any core code change required solely to discover the module is a design failure to review.

## Extension recipe: stat-driven behavior and combat integration

To add a handling parameter such as bow draw steadiness, register a typed consumer descriptor (unit, range, actor/weapon context, sampling, smoothing, explanation), its bounded domain solver, codec, form contribution, and preview fixture. Designers then bind any compatible stat/formula without adding source code. Separate immutable tuning from mutable runtime state and presentation. A new descriptor never enables arbitrary reflection writes into Unity components.

To add a new combat outcome filter or ability style, register its typed input/output contracts, pure preparation logic, source lifetime, action-channel requirements, and serialization/validation. Integrations use the ImpactRecord, ReactionJob, ComboEdge, and PrimerToken contracts in [24](24-Combat-Integration-Procs-and-Combos.md) and [20](20-Contracts-and-Schemas.md). Required consequences cannot be implemented by a best-effort event subscription. An extension must inherit root ancestry/budgets, stable idempotency, and original chance-roll identity.

Keep `Actors`, `StatusEffects`, `CombatLinks`, `Encounters`, and their contracts separate from Unity presentation. CombatLinks consumes Combat outcomes and Abilities commands without making Combat depend on Abilities implementation. Status effect planners use owner contracts, not private stat dictionaries. New control types declare compatibility in Actors' action-channel matrix. Optional adapters may contribute integrations only when all capabilities exist.

SDK-08 adds one typed aim parameter and runtime form without editing unrelated domains. SDK-09 adds a linked-skill binding that survives reload before dispatch and cannot recurse outside the root budget. SDK-10 rejects an extension missing source cleanup, save codec, unit validation, action claim rules, or a usable runtime control. The companion fixtures are executable examples of these contracts; they remain separate packages under the existing packaging rule.

## Diagnostic and build integration

Every error includes stable code, content ID, field path, operation/correlation ID, and suggested recovery. Verbose traces include evaluation inputs, owner revisions, and source contributions. Release logs avoid dumping entire saves or personal user text. A bounded trace recorder can export a reproducible scenario with explicit user action when needed.

CI checks package/assembly dependencies, runtime absence of UnityEditor references, registered type/codecs, schema compatibility fixtures, link/help coverage, and companion package layout. Pure domain tests run without a scene. Unity integration and IL2CPP tests run in supported project environments with recorded versions. Docs must distinguish tested combinations from planned support.

## Compatibility and acceptance

Use semantic versions for code APIs and separate versions for data schemas. Deprecation identifies replacement, migration, and removal release. Save compatibility is proven with fixtures, not inferred from a package's minor version. Keep source-compatible adapters when practical, but do not carry unsupported pre-6.3 Unity guards.

SDK-01 implements RestorePoise without modifying unrelated domains. SDK-02 HoldArea survives save/load. SDK-03 the relationship condition remains pure. SDK-04 a new module contributes UI and state through registration. SDK-05 player/authoring IL2CPP builds retain registered types. SDK-06 optional UMA companions are separate and correctly indented in the installer. SDK-07 sample/test packages are excluded from release dependency closure. Foundation P1; templates expand with domains; compatibility hardening P4.

## Feature and editor contribution closure

Each domain's feature contribution registers typed fields, runtime control factories, commands/queries, localization/help, validators, fixtures and owner codecs as specified in [30](30-Profile-Conformance-and-Runtime-Configuration.md). Player and authoring manifests are checked separately: an authoring preview provider cannot substitute for the shipping player implementation. Registered leaf-feature coverage is required even when many definitions reuse one template. CI reports specified/installed/configured/preview-validated/target-verified states distinctly.

## Pause-aware providers and future-project delivery

The SDK includes pause/control and tactical-order contracts from [plan 32](32-Optional-Real-Time-Pause-and-Surprise.md). A provider declares its clocks, authority, pause/resume hooks, async installation boundary, capture support, failure behavior and runtime controls. Registration cannot claim pause support solely by exposing a Boolean. Extensions cannot write time scale or gameplay state from an unscaled callback outside the coordinator. Adding an order kind requires its normal command adapter, preview/filtering, field controls and failure fixtures.

ENG.20 supplies a real M1 player/authoring build and explicit AOT registration proof before M2 distribution work; ENG.27/UI.18 supply data-patch and save compatibility tooling. The eventual separate project must pin its own target/backend/packages and certify these contracts there. This planning repository receives no bootstrap scene, package installation, source implementation or build changes. Preserve optional plugin companion packaging and verify the actual installed UMA version only where that provider is selected.
