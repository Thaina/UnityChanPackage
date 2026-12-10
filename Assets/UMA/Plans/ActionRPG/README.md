# Modular Action RPG Framework — Plan Set

**Status:** reviewed design, revision 5; optional real time with pause and surprise auto-pause included. Implementation is deferred to another project; no runtime certification is implied. **Reviewed:** 2026-10-26. **Baseline:** Unity 6.3 or newer, UI Toolkit, standalone desktop authoring, optional UMA integration.

Start with the [general plan](00-General-Plan.md). It contains the complete product scope, architectural choices, ownership rules, delivery strategy, and acceptance standard. The numbered plans provide implementation-level decisions for each module. The reference documents define shared contracts so modules do not invent conflicting rules.

## Reading paths

- Starting implementation in the new project: [copy-ready kickoff prompt](34-New-Project-Implementation-Kickoff-Prompt.md), with required reading, M0–M2 scope and validation gates. Preparing this prompt does not start implementation here.
- Product/design: [general plan](00-General-Plan.md), [fun and profiles](01-Experience-Research-and-Profiles.md), [authoring UX](13-Runtime-Authoring-UI.md), [worked workflows](19-Worked-Authoring-Scenarios.md).
- Engineering: [architecture](02-Core-Architecture.md), [rules](03-Definitions-Rules-and-Effects.md), [content/persistence](15-Content-Persistence-and-Mods.md), [contracts](20-Contracts-and-Schemas.md), [SDK](17-SDK-Packaging-and-Extensions.md).
- Narrative: [companions/social systems](09-AI-Companions-and-Factions.md), [romance](10-Relationships-and-Romance.md), [quests/dialogue](11-Quests-Dialogue-and-Narrative.md), [titles](23-Titles-and-Reputation-Rewards.md).
- Production: [phased implementation plan](31-Phased-Implementation-Plan.md), [core/tool backlog](Implementation/01-Core-and-Runtime-Authoring-Backlog.md), [Hearthbound backlog](Implementation/02-Hearthbound-Delivery-Backlog.md), [release evidence](Implementation/03-Validation-and-Release-Evidence.md), [roadmap and validation](18-Production-Roadmap-and-Validation.md), [traceability and risks](21-Traceability-Decisions-and-Risks.md).
- Action RPG integration: [hits, linked skills, and timed combos](24-Combat-Integration-Procs-and-Combos.md), [stat-driven aiming](25-Aiming-and-Stat-Driven-Handling.md), [statuses and actor lifecycle](26-Status-Control-and-Actor-Lifecycle.md), [encounters and continuity](27-Encounters-Bosses-and-World-Continuity.md).
- Review changes and remaining proof obligations: [integration audit](28-Integration-Audit-and-Release-Gates.md).
- Complete starting games: [profile library](Profiles/README.md), [Hearthbound](Profiles/Hearthbound/README.md), [Frontier Company](Profiles/FrontierCompany/README.md), [Wildsong](Profiles/Wildsong/README.md). Each profile has lore, stats, progression, skills, quests/romance, world/UI layouts, and a concrete opening slice.

## Document map

| Plan | Coverage |
|---|---|
| [00 General](00-General-Plan.md) | Entire product, configuration boundary, modules, phases, decisions |
| [01 Experience](01-Experience-Research-and-Profiles.md) | Research synthesis, fun, pacing, three game profiles |
| [02 Core](02-Core-Architecture.md) | Composition, state ownership, commands, transactions, clocks |
| [03 Rules](03-Definitions-Rules-and-Effects.md) | Definitions, formulas, conditions, effects, validation |
| [04 Stats](04-Stats-and-Progression.md) | Derived values, resources, modifiers, builds, respec |
| [05 Abilities](05-Abilities-Skills-and-Spells.md) | Skills, spells, powers, lifecycles, interruption, previews |
| [06 Combat](06-Combat-Movement-and-Camera.md) | Melee, ranged, targeting, movement, camera, feel |
| [07 Animation](07-Animation-Audio-and-Presentation.md) | Animation, IK, cues, sound, cinematics, rig profiles |
| [08 Items](08-Items-Equipment-and-Economy.md) | Equipment, inventory, loot, vendors, crafting |
| [09 AI](09-AI-Companions-and-Factions.md) | AI, party control, schedules, reputation, crime |
| [10 Relationships](10-Relationships-and-Romance.md) | Friendship, romance, memory, commitment, continuing arcs |
| [11 Narrative](11-Quests-Dialogue-and-Narrative.md) | Quests, dialogue, consequences, branching, scene control |
| [12 World](12-World-Exploration-and-Construction.md) | Streaming, exploration, chemistry, construction, optional life systems |
| [13 Authoring](13-Runtime-Authoring-UI.md) | Standalone UI Toolkit tools, navigation, wireframes, usability |
| [14 Player UI](14-Player-UI-and-Accessibility.md) | HUD, menus, focus, controller, localization, accessibility |
| [15 Content](15-Content-Persistence-and-Mods.md) | Packages, loading, saves, migration, live edits, mods |
| [16 Characters](16-Characters-and-UMA-Integration.md) | Character customization, avatars, equipment visuals, optional UMA |
| [17 SDK](17-SDK-Packaging-and-Extensions.md) | Public APIs, extension recipes, packages, CI integration |
| [18 Production](18-Production-Roadmap-and-Validation.md) | Milestones, staffing, budgets, test strategy, release gates |
| [19 Workflows](19-Worked-Authoring-Scenarios.md) | End-to-end proofs including romance, animated spells, hit links, combos, and stat-driven aiming |
| [20 Contracts](20-Contracts-and-Schemas.md) | IDs, event envelopes, schemas, authoritative ownership |
| [21 Decisions](21-Traceability-Decisions-and-Risks.md) | Requirements, tests, decisions, open questions, risks |
| [22 Sources](22-Sources-Glossary-and-Project-Evidence.md) | Evidence, capability verification, glossary, checkout record |
| [23 Titles](23-Titles-and-Reputation-Rewards.md) | Acquisition, display, mechanical effects, recognition, revocation |
| [24 Combat links](24-Combat-Integration-Procs-and-Combos.md) | Hit outcomes, triggered/armed skills, combo timing, primers, causal budgets |
| [25 Aiming](25-Aiming-and-Stat-Driven-Handling.md) | Typed stat consumers, Dexterity, recoil/spread/sway, truthful reticles |
| [26 Status and lifecycle](26-Status-Control-and-Actor-Lifecycle.md) | Status instances, control arbitration, downed/death/revive, source lifetimes |
| [27 Encounters](27-Encounters-Bosses-and-World-Continuity.md) | Enemy builds, bosses, encounter pressure, retry, rest, travel, respawn |
| [28 Integration audit](28-Integration-Audit-and-Release-Gates.md) | Per-file gap resolutions, ownership checks, cross-module release gates |
| [29 Profile and campaign contracts](29-Starting-Profiles-and-Campaign-Contracts.md) | Campaign creation, progression/rewards, evidence, shields, missions, cover, traversal and profile validation |
| [30 Profile conformance](30-Profile-Conformance-and-Runtime-Configuration.md) | Every-feature runtime editing coverage, ownership corrections, publication/activation, complete controls and release proof |
| [31 Phased implementation](31-Phased-Implementation-Plan.md) | Reviewed core-first M0–M10 delivery sequence, dependencies, runtime UI Toolkit handoffs, Hearthbound milestones and go/no-go gates; four backlog/evidence/review appendices |
| [32 Optional pause](32-Optional-Real-Time-Pause-and-Surprise.md) | Real time with pause, independent surprise auto-pause, clock/control ownership, order execution, UI and save semantics |
| [33 Foundation review](33-Final-Foundation-Review-and-Project-Handoff.md) | Final system reconciliation, dependency closure, adversarial cross-system cases and handoff to the future implementation project |
| [34 Implementation kickoff prompt](34-New-Project-Implementation-Kickoff-Prompt.md) | Portable prompt for the separately selected project: reading order, first foundation builds, G0–G2 evidence and later handoff gates |
| [Profiles library](Profiles/README.md) | Eight detailed plans per starting profile, including feature/configuration coverage, in separate subfolders |

## Interpretation

“Required” describes the planned product contract. “Target” describes an unmeasured goal. An optional module is separately installable with declared dependencies; an optional player setting, such as surprise auto-pause, can be switched off while its supported provider remains installed. “Deferred” identifies delivery order, not an omitted design obligation. Example numbers are editable defaults, not universal balance recommendations.

The Unity Editor and existing Unity assets were not modified to implement these plans. The project/version observations in the [evidence record](22-Sources-Glossary-and-Project-Evidence.md) are read-only observations, not results of runtime tests.
