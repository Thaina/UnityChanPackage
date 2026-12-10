# Modular Action RPG Framework — General Plan

**Design revision:** 5, 2026-10-26. **Status:** reviewed planning baseline with optional real time with pause, detailed profiles and runtime configuration coverage; implementation gates remain open. [Document index](README.md) · [Foundation review and future-project handoff](33-Final-Foundation-Review-and-Project-Handoff.md).

## 1. Product definition

Build a Unity framework and standalone authoring application that let designers assemble coherent action RPGs from shared rules, reusable content, and optional modules. The product must support fantasy melee adventures, science-fiction squad RPGs, and systemic fairytale worlds without forcing all three into one game. Its defining workflow is **create → validate → preview → play → explain → revise → save → distribute** through UI Toolkit.

This repository currently stores design documents only. Implementation will begin later in a separate project. Existing Unity/UMA observations are historical planning evidence, not a requirement to implement inside this checkout. The future project must establish its own supported engine, packages, assets, version evidence and build baseline before tests.

Success means a designer can build new supported content without editing C#, an Animator Controller, a scene hierarchy, or an Inspector. A programmer implements genuinely new behavior through a small documented extension surface. Artists still create and import animation, environments, characters, VFX, and audio. Writers still author character motivations, scenes, and consequences. The framework makes those disciplines productive; it does not automatically create their work.

The shipped product has three applications/configurations sharing the same runtime: a desktop authoring application, a game player build, and an automated content/logic validation runner. Developer diagnostics are included in authoring/development builds. Player settings expose only approved options. Mod authoring is optional and reuses a restricted subset of the same tools.

Every enabled profile feature must resolve its runtime implementation, usable UI Toolkit editor, source/entry point, state owner, assets and verification fixture under [profile conformance](30-Profile-Conformance-and-Runtime-Configuration.md). The profile coverage maps make this an explicit deliverable. Publication creates a candidate; campaign activation obeys the save's content lock. Character presentation uses male/he/him or female/she/her regardless of biology. Each profile offers adult male and female romance candidates to a player of either sex. Romance is optional and contains substantial exclusive quests/activities; declining it preserves the full main campaign and essential capabilities while skipping those adventures.

## 2. Quality and experience

The experience pillars are mastery, agency, curiosity, expression, attachment, and understandable surprise. Combat must respond promptly and communicate causes. Exploration must reward observation. Quests must preserve the significance of player choices. Companions and romance must develop through shared events and authored character motivations. Builds must create different decisions rather than only larger numbers.

AAA quality is evaluated through playtest evidence, reliable saves, animation continuity, accessible interfaces, content iteration speed, and performance on stated hardware. Feature count alone is not a quality gate. [Experience research](01-Experience-Research-and-Profiles.md) describes the reference games, conflicting design choices, and testable hypotheses.

Default commercial profile: single-player, offline-capable, third-person, PC keyboard/mouse and controller, 60 fps target. Console delivery is a later platform program. Multiplayer is a separate product decision with explicit authority and replication work; the command architecture alone does not make the engine multiplayer-ready.

## 3. Scope and configuration boundary

| Category | Required capability | Boundary |
|---|---|---|
| Gameplay content | New stats, skills, spells, items, titles, quests, relationships, encounters | Composes installed primitives; no new source code for supported variations |
| Presentation | Pick clips, cue timing, sound, VFX, camera styles, UI templates | New source art needs import/build preparation |
| World content | Place catalog objects, define encounters/regions, connect interactions | Terrain creation, nav baking, source-mesh import and lighting preparation remain art/build operations unless an explicit runtime tool is delivered |
| Rules | Conditions, formulas, effects, reaction tables | Typed, bounded evaluation; no unrestricted C# scripts from data |
| New capability | New motion solver, networking model, effect primitive, asset importer | Programmer extension and player rebuild where code changes |
| User interface | Reorder supported sections, compose approved widgets, theme and scale | Custom controls require SDK work; runtime layout does not mean arbitrary runtime UXML/USS compilation |

Initial Editor setup is limited to installing chosen packages, source-asset import, a bootstrap scene, render/input/platform settings, reusable catalogs, rig preparation, and builds. Every repeated content task must have a standalone workflow. A new spell may select an imported clip; it may not require a new Animator state or serialized Inspector setup. A new quest may use an existing objective primitive; it may not require a bespoke MonoBehaviour.

Configuration has three levels: usable presets, contextual forms for normal work, and advanced rule/timeline/graph views. Defaults should produce a coherent playable result immediately. Each effective value exposes its source, unit, allowed range, override state, and apply policy.

## 4. Core decisions

1. **Unity 6.3+ and UI Toolkit.** No legacy compatibility branches. Runtime authoring assemblies cannot depend on UnityEditor. UI Toolkit runtime bindings use presentation models; editor serialization binding is excluded.
2. **Plain typed definitions and runtime state.** Canonical authoring documents are versioned JSON. Built content becomes immutable validated snapshots. ScriptableObjects may hold bootstrap/catalog adapters, not the mandatory editing workflow.
3. **Explicit composition.** A small composition root creates services in dependency order. Constructors receive interfaces. Avoid service lookup hidden inside gameplay code.
4. **Commands mutate; queries explain; events report.** Modules own their state. Cross-module atomic gameplay operations use a bounded transaction coordinator. Observers never become required steps for committing a reward or deducting a cost.
5. **Shared rules, specialized experiences.** Stats, conditions, effects, clocks, identifiers, persistence contracts, and diagnostics are shared. Romance, combat, crafting, and narrative retain domain-specific models and tools.
6. **Runtime action timing.** The ability runner owns authoritative action phases and gameplay cues. Animation follows its presentation contract. Changing clip speed cannot accidentally duplicate damage.
7. **Content revisions are explicit.** Publishing creates a new immutable generation. Running actions pin their generation. Structural edits require migration or restart. Live edits are staged and validated.
8. **Optional modules are real boundaries.** No hard dependency on UMA, construction, multiplayer, housing, or every reference game's mechanics. The installer resolves dependencies before activation.
9. **Determinism is scoped.** Pure rules and seeded selection can be reproducible. Unity physics and full-world replay are not promised bit-identical across hardware.
10. **Stable identity.** Immutable namespaced content IDs, saved entity UUIDs, and monotonic session handles serve separate roles. Never use GetInstanceID().
11. **Combat is a connected action system.** Hits can activate linked skills, release armed skills, open timed combo opportunities, and consume primers. Typed outcome filters, action arbitration, costs, causal budgets, and saved reaction jobs govern every connection. These are required P2 features, not optional polish.
12. **Stats drive behavior as well as numbers.** Typed parameter bindings connect stats to damage, movement, casting, aiming, recoil, and other registered consumers. An aiming stat changes the authoritative shot model; UI Toolkit displays that model. Each binding declares units, bounds, sampling time, and an explanation.
13. **Lifecycle and statuses have owners.** Actors owns life and action/control claims; StatusEffects owns effect instances, stacks, timers, and primers; Stats owns numeric projections. Encounters owns encounter runs and boss progression. Presentation cannot decide death, successful input timing, or damage.
14. **Optional real time with pause.** Manual tactical pause, command-menu pause and surprise auto-pause are independent runtime settings. Core owns pause reasons and a control loop that remains responsive while gameplay stops. Tactical intentions use existing action owners on resume. Surprise detection uses legitimate awareness, bounded episodes and committed outcomes; it cannot reveal hidden enemies or undo a hit. [Plan 32](32-Optional-Real-Time-Pause-and-Surprise.md) is authoritative for clocks, orders, UI, saves and tests.

The [architecture](02-Core-Architecture.md), [rules](03-Definitions-Rules-and-Effects.md), and [contracts](20-Contracts-and-Schemas.md) are authoritative when a module plan refers to shared behavior.

## 5. Complete module map

| Module | Owns | Main integration | Delivery |
|---|---|---|---|
| Core | Session lifecycle, commands, clocks, transactions, pause/control plane | Every module | P1; tactical integration P2 |
| Definitions/rules | Compiled definitions, formula evaluation, effect dispatch contracts | Every gameplay domain | P1 |
| Stats/progression | Attribute/resource values, modifiers, advancement | Abilities, items, titles | P1/P2 |
| Abilities | Activation state, costs, cooldowns, action timelines | Combat, animation, AI | P2 |
| Actors | Life state, action claims, control arbitration | Abilities, StatusEffects, World | P1/P2 |
| StatusEffects | Effect instances, stacks, durations, control sources, primers | Rules, Stats, Actors, Combat contracts | P1/P2 |
| CombatLinks | Trigger bindings, proc attempts/cooldowns, durable reaction jobs | Combat outcomes, Abilities commands, StatusEffects primers | P2 required |
| Combat/movement | Damage resolution, targeting, motor intents, combat state | Physics adapters, stats | P2 |
| Aiming (Combat service) | Aim state, shot solutions, stat-driven handling | Stats, input, camera projection, read-only HUD | P2 required |
| Encounters | Encounter runs, enemy composition, boss phases, reset/reward eligibility | World, Actors, AI, Narrative contracts | P2/P3 |
| Animation/presentation | Clip graphs, cue realization, rig bindings, audio/VFX lifetimes | Ability and scene presentation requests | P2 |
| Items/economy | Item instances, containers, equipment, trades, recipes | Stat/effect grants, visuals | P2/P3 |
| AI/companions/factions | AI intent, party roster, observed knowledge, faction standing | Same commands as players | P2/P3 |
| Relationships | Directed bonds, memories, stages, commitments | Narrative, companions | P3 |
| Quests/dialogue | Quest/mission runs, evidence, dialogue, narrative facts, consequence plans | All domains through explicit commands and custody contracts | P3/M5 real owner; M6 complete opening |
| World | Region/entity lifecycle, persistent environmental state and rest/travel coordination | Streaming, interactions, narrative | P1 identity, P2 spatial/interaction, P3 settlement, P4 expansion |
| Construction | Assemblies, joints, devices, bounded simulation | World and persistence | P5 optional |
| Authoring | Drafts, editing history, validation UI, previews | All installed module contributions | P1 onward |
| Player UI | Presentation models, navigation/focus, HUD and menus | Queries and player commands | P2 onward |
| Content/persistence | Packages, revision manifests, save coordination, migrations | Owner-provided state codecs | P1 onward |
| Characters/UMA | Avatar composition and visual attachment lifecycle | Optional UMA adapter | P2/P4 |
| Titles | Earned/displayed/equipped title state and grant sources | Stats, narrative, social standing queries | P2 owner/grants; P3 recognition |
| SDK/diagnostics | Registration contracts, extension examples, causal traces | All modules | P1 onward |

## 6. Data and gameplay ownership

A definition is reusable content; an instance is mutable state. A title definition describes an effect, while a character's title state says whether it was earned and equipped. The title owner contributes a uniquely identified modifier; Stats owns the resulting numeric value. An NPC's memory is not the world's truth. Narrative owns an authored fact; social AI owns evidence an NPC has learned about it.

Every committed gameplay transaction has a correlation ID, stable operation ID, originating content revision, and state-owner results. The scheduler validates all affected owners, stages changes, commits them together, then emits immutable notifications. File I/O, animation, and arbitrary callbacks cannot run inside that commit. See the [transaction protocol](02-Core-Architecture.md).

Time domains are explicit: simulation time for combat, game-calendar time derived from simulation for schedules, unscaled time for interface feedback, and wall time only for file timestamps or explicitly selected offline systems. Pausing does not advance cooldowns by accident.

## 7. Authoring and player UX

The authoring shell groups work into Project, Characters, Combat, Items, World, Story, Interface, Testing, and Packages. Content screens share search, an item list, a task-oriented detail pane, and an optional live preview. Errors identify the affected content and provide direct navigation. Advanced fields stay hidden until relevant; designers can always inspect effective values and causes.

Required tools include ability timelines, animation previews, formula explanations, narrative branch simulation, relationship state inspection, title effect previews, dependency search, bulk editing, undo/redo, draft recovery, content comparison, and package validation. [Authoring UX](13-Runtime-Authoring-UI.md) includes concrete wireframes.

Player UI uses the same authoritative queries as preview tools. Tooltips derive their numbers from rules rather than maintaining duplicate formulas. Controller support includes a visible focus path and alternatives to dragging. Localization, scalable text, reduced motion, configurable telegraphs, and meaningful error reasons are first-class requirements. [Player UI](14-Player-UI-and-Accessibility.md) defines screens and accessibility verification.

## 8. Persistence and distribution

Content packages contain manifests, typed definitions, localization references, and references to prebuilt asset catalogs. The loader checks schema versions, dependencies, references, and enabled capabilities before activating a new snapshot. Mods cannot silently replace a definition another mod changed; conflict policy is explicit.

Saved games contain a package lock, owner state chunks, entity/life identities, clock state, persistent random streams, required reaction/narrative jobs, and schema versions. Normal saves wait for a naturally safe checkpoint while gameplay continues, then capture a simulation barrier. Requesting a save cannot cancel an attack, refund a cost, clear a defense window, or reroll a proc. A separately certified full-suspend mode must serialize all participating transient state; until certified, the last completed checkpoint remains the recovery point.

The [content and persistence plan](15-Content-Persistence-and-Mods.md) specifies atomic file operations, migration, content removal, asset-loading lifetimes, and live-edit behavior.

## 9. Build order and staffing assumption

The [phased implementation plan](31-Phased-Implementation-Plan.md) turns this strategy into M0–M10 milestones, module dependencies, core/runtime UI Toolkit and Hearthbound work packages, and explicit validation gates. It starts with the core engine and Hearthbound as requested, preserves the P0–P5 roadmap, and treats the opening, expanded starter and full campaign as separate scope decisions.

P0 proves risky capabilities before broad content production. P1 delivers the standalone authoring loop, shared data, and save/load. P2 delivers a combat/world slice. P3 completes an integrated narrative/relationship slice. P4 hardens production workflows and additional profiles. P5 delivers individually justified advanced modules.

Planning assumption: a 10–14 person experienced cross-disciplinary framework/slice team, with dedicated engineering, tools/UX, systems design, narrative design, technical animation, QA, and production coverage. A representative vertical slice is approximately 9–15 months including risk resolution; broad production readiness is approximately 18–30 months. These are provisional ranges, not a game-production quote. Art outsourcing, content scale, platforms, and novel physics can change them substantially. [Production planning](18-Production-Roadmap-and-Validation.md) details the assumptions and gates.

The slice is a settlement and nearby wilderness containing melee and lightning abilities, equipment, derived stats, a quest with several solutions, one companion with friendship and early romance, a consequential title, and saveable world changes. Finishing a slice is not permission to call every optional module complete.

## 10. Acceptance standard

With Unity Editor closed, a trained designer creates and saves an animated skill, an animated spell, a new stat/formula, a branching quest, an early romance arc, and a title with mechanical and social consequences. A player build loads the validated package and preserves those consequences across save/load. A second designer understands and modifies the content without inspecting code.

The framework must also show a meaningful game-profile change without replacing core services. Performance targets must be measured in release-like builds. Representative authors and players must complete usability tasks. Each module has numbered acceptance tests mapped in [traceability](21-Traceability-Decisions-and-Risks.md).

Detailed starter packages now live in [Hearthbound](Profiles/Hearthbound/README.md), [Frontier Company](Profiles/FrontierCompany/README.md), and [Wildsong](Profiles/Wildsong/README.md). Each specifies original lore, character backgrounds, numerical stat/resource/XP rules, skills and unlock costs, equipment/economy, companion romance, world blockout, UI Toolkit layouts, runtime authoring and opening acceptance scenarios. Their campaign directions are separately costed content ambitions, not three full games included in the framework estimate.

The [profile/campaign contract](29-Starting-Profiles-and-Campaign-Contracts.md) defines campaign identity and creation, required capability validation, evidence records, mission custody, typed shield conversion and traversal/provider gates. Hearthbound is the first slice; Frontier's prepared cover/mission adapters and Wildsong's bounded traversal/material providers are optional globally but required for those profiles. Missing providers block export. Profile switching creates a new campaign; difficulty/assistance changes preserve state at an approved safe boundary.

The action slice must additionally prove: Strength changes actual melee damage; Dexterity changes actual aim settling and sway with truthful reticle feedback; one confirmed hit activates a configured skill exactly once; a hit releases an already armed skill without double cost; a correctly timed input advances a combo while early/late input does not; status interruption and death cleanly release action claims; and saves preserve those outcomes without exploits. Designers create all these variations in the standalone UI Toolkit workbench using existing primitives. See [combat links](24-Combat-Integration-Procs-and-Combos.md), [aiming](25-Aiming-and-Stat-Driven-Handling.md), and the [worked workflows](19-Worked-Authoring-Scenarios.md).

## 11. Decisions still needing product ownership

Assume Windows desktop authoring first, URP reference visuals, external asset-creation tools, English-first source text with localization infrastructure, no required online account, and no multiplayer for initial release. Hearthbound's melee/narrative experience is the selected first reference game; Frontier squad combat and Wildsong exploration follow its shared-engine proof. Confirm target consoles, mod policy, final render pipeline and distribution/license model before their implementation commitments.

The inspected checkout declares Unity 6000.3.26f1 and its installed UMASettings asset stores UMA 3.1.5. These observations anchor future integration work; no Unity runtime tests were performed for this documentation task. [Evidence and sources](22-Sources-Glossary-and-Project-Evidence.md) records the exact paths and verification limitations.
