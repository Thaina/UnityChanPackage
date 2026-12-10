# Phased Implementation Plan — Core Engine and Hearthbound

[Index](README.md) · [Product scope](00-General-Plan.md) · [Production budgets](18-Production-Roadmap-and-Validation.md) · [Profile conformance](30-Profile-Conformance-and-Runtime-Configuration.md)

**Planning revision 3 — 2026-10-26. Status: reviewed implementation plan; no milestone is complete.** Deliver the reusable engine and standalone runtime authoring application first, prove them through Hearthbound, then expand into other profiles. AAA is the quality target for responsiveness, presentation, coherent systems, usability and production reliability. Passing a feature checklist alone does not establish that quality.

## How to use this plan

This is the execution plan for the existing design, not a replacement balance document. Shared contracts in plans 02, 20 and 24–30 govern semantics; the Hearthbound catalogs govern its numbers and content. Resolve discrepancies by updating the owning specification and its fixtures before implementation. Keep demo fixtures under their own namespace; they must not become invisible starting-player grants.

[Optional real time with pause and surprise](32-Optional-Real-Time-Pause-and-Surprise.md) adds the shared pause semantics and PAUSE acceptance suite. The [final foundation review](33-Final-Foundation-Review-and-Project-Handoff.md) reconciles system ownership and delivery with this backlog and defines handoff to the separate future project. RISK.09, ENG.29/ENG.30, UI.21/UI.22 and V.27–V.30 are additional explicit work; re-estimate their capacity rather than assuming earlier schedule blocks absorb them.

| Execution document | Purpose |
|---|---|
| This plan | Delivery order, dependency model, staffing, milestone decisions and scope |
| [Core and runtime authoring backlog](Implementation/01-Core-and-Runtime-Authoring-Backlog.md) | Implementable engine/tool work packages, predecessors, ownership and completion evidence |
| [Hearthbound delivery backlog](Implementation/02-Hearthbound-Delivery-Backlog.md) | World, combat, quests, companions, content production and expanded pack sequence |
| [Validation and release evidence](Implementation/03-Validation-and-Release-Evidence.md) | Gate matrix, fixtures, performance/UX protocols, save compatibility and release decisions |
| [Implementation review and dependency coverage](Implementation/04-Implementation-Review-and-Dependency-Coverage.md) | Resolved contradictions, early runtime/editor handoffs, workflow scope and remaining implementation evidence |

The milestone labels M0–M10 refine the existing P0–P5 roadmap. They do not create ten new phases to add on top of its estimates. Work-package IDs such as ENG.01 and HBW.01 are planning identifiers; existing CORE, HB, PARITY and other acceptance IDs remain authoritative test requirements.

## Delivery contracts and release scopes

Implementation is deferred to a separate project; this repository stores the plans only. The first target is offline single-player on Windows, with keyboard/mouse and controller play, desktop keyboard/mouse authoring, Unity 6.3+, prepared humanoid assets, and a proposed URP reference scene. Verify the actual render setup and obtain the product decision in M0; the installed presence of URP/HDRP packages is not proof of an active pipeline. Use the current checkout and actual installed UMA version whenever testing its optional adapter.

Four deliverables have distinct scope manifests and compatibility records:

| Deliverable | Includes | Completion boundary |
|---|---|---|
| Engine foundation | Domain services, content compiler, persistence, diagnostics, SDK and standalone authoring shell | G2 plus subsequent domain gates; G2 alone is not the full RPG engine |
| Hearthbound action laboratory | Core combat/aim/status/equipment/encounter systems, optional pause/orders/surprise and authoring; labeled advanced-skill fixtures | G4; not a campaign release |
| Hearthbound opening | Complete 120–180 minute target opening, eight places/two interiors, Mara, three danger-resolution approaches, four world outcomes, early friendship/interest fork | Integrated design proof G6, production-complete opening candidate G7, distribution only after applicable G9 checks |
| Hearthbound expanded starter | Levels 1–10, second region/problem, Ilyan, two loyalty stories, two complete optional romance arcs, all selected progression content | Content beta G8 and release G9; the four-act level-30 campaign remains separately funded |

An opening-only release is valid after its own G9 release audit. It must identify its smaller scope and cannot advertise the expanded pack as delivered. A full expanded release includes the opening and migrates its saves. New content may add quest instances and sources; it must not replay already claimed opening rewards.

G0–G5 use explicitly named validation manifests, such as validation.hb.creation, validation.hb.action and validation.hb.world, for their implemented subsets. They may reuse hb definitions but cannot export the complete profile.hearthbound while its required providers are missing. The complete opening manifest first passes at G6. Disabled/future definitions remain visible in authoring with scope/dependency reasons; diagnostic grants stay isolated. Correctness evidence for an HB subcase from an early manifest is reusable evidence, not a claim that the full HB acceptance specification has passed.

Reusing a production definition still requires its complete dependency closure. If an early fixture needs fewer grants or a mock delivery provider, create an explicitly named validation derivative, record every difference and leave the corresponding production case pending. Never silently strip grants from an hb definition or register a mock as its production provider to make a partial manifest pass.

The project character convention is male/he/him or female/she/her according to presentation, regardless of biology. Either player sex may pursue either adult candidate through explicit mutual interest. Romance remains optional and contains substantial exclusive gameplay: five quests and two activities per candidate, including two continuing quests after commitment. Main-campaign completion, essential tools and shared friendship utility remain available when romance is declined.

## Dependency model

Dependencies have three meanings. **Code dependencies** point to contracts and lower-level libraries. **Capability dependencies** identify providers a chosen build must install. **Delivery predecessors** identify work that must have passed before a milestone can be accepted. Do not convert a delivery arrow into reciprocal implementation references.

Every gameplay module receives Core scheduling/identity, immutable definitions, explicit registration and state-participant contracts. Persistence coordinates registered owners without depending on their concrete implementations. Module Authoring contributions reference runtime authoring contracts and domain contracts; only separate BuildTools may reference UnityEditor. Host integration packages wire cross-domain planners.

| Module/capability | Requires for integrated operation | Authoritative state / special boundary | Foundation → completed slice |
|---|---|---|---|
| Core | No gameplay implementation | Sessions, typed identity values, clocks, transactions, campaign lock and creation coordinator; World owns persistent entity records and Actors owns life/action claims | M1–M2 → M3/M4 integration |
| Definitions / Rules | Core contracts | Immutable typed rules and compiled dependency graph; no mutable actor dictionaries | M1 → M2 |
| Content / Assets / Profiles | Core, Rules, explicit provider registry | Generations, catalog references, profile feature manifest and dependency closure | M1 → M2, then every milestone |
| Persistence | Core state contracts, content-lock reader, owner codecs | Snapshot orchestration/files/migrations; domain chunks stay with owners | M1 → M2, fault hardening through M9 |
| Runtime authoring shell | Core, Rules, Content, authoring contracts | Drafts, undo journal, field/control registry and publication UI | M1–M2 → every domain milestone |
| Localization / user preferences | Rule/value contracts, prepared text/font catalogs, UI contracts | Content owns locale tables; UI owns separately persisted settings/layout/input preferences; domain commands own gameplay overrides | M1 service → M2–M3 runtime forms → M9 qualification |
| Stats / Progression | Rules, actor identity and prepared operations | Attributes, derived values, resources/reservations, XP and build grants | M2 → M3 |
| Actors / StatusEffects | Stats operations, clocks; World/Combat integration through contracts | Life/claims separately from timed effects, primers and protection capacity | M2 → M3/M4 |
| Source-grant integration | Registered owner planners and stable source/entry IDs | Coordinates grants/reconciliation without creating another gameplay-state owner | M2 contracts → M3 Items/Titles → M4 Abilities/CombatLinks |
| Items / Economy | Stats/actor contracts, asset catalog; source-grant integration | Containers, equipment, finite ammunition, currencies, trade/reward claims | M3 → M5 |
| Abilities | Actors, Stats, Items spending where needed; target/delivery contracts | Activation, phase timing, costs, cooldowns, readiness and combo tokens | M3 → M4 |
| Combat / Aiming | Actor/stat/status queries, motion/contact provider, item snapshots | Impact adjudication, defense, poise, shot solution and aim state | M3 → M4 |
| CombatLinks | Combat outcomes, Abilities requests, source/clock contracts | Eligibility, retained rolls, internal cooldowns, durable reaction jobs | M4 → M4 |
| Presentation / Characters | Asset/rig catalogs, World entity bindings, actor and phase/cue contracts | Appearance codec/provider and view lifecycle; audiovisual playback has no damage authority | M0 proof → M3 prepared avatar → M4 action/M5 scene → M7 polish |
| World / Navigation | Content/asset catalogs, state contracts; motion integration after spatial baseline | Persistent entity registry, places, region state, material exposures, discovery, physical routes and rest/travel orchestration | M2 identity → M3 spatial/navigation → M4 interaction/material/rest → M5 world |
| AI / Party | Perception/navigation, Actors, Abilities, Combat, Items and Stats contracts | Tactical intent, party membership/custody coordination and build policy | M4 enemies → M5/M6 |
| Encounters | World, AI, Actors, Combat, reward operations | Run/generation, phases, pressure and reset eligibility | M4 → M5 |
| Narrative / Evidence / Scenes | Rule queries, interaction/actor claims, World/Items integration | Facts, quests, dialogue, evidence/notebook and required consequence jobs | M5 → M6 |
| Social / Factions | Narrative disclosure and World witness queries through integration | Persistent learned claims, standing, recognition and crime | M5 → M6 |
| Relationships | Actor identity, known-evidence queries, Narrative integration | Directed memories, stages, intent and agreements | M6 → M8 |
| Titles | Stats/source-grant contracts; Social/Narrative integrations | Earned/equipped/displayed state; effects and recognition use owners | M3 grant proof → M5 |
| Player UI / Accessibility | Read-only domain queries, typed commands, input/context service | Presentation/preferences; no duplicate health, quest or aim solver | M2 shell → M3–M9 |
| Optional UMA adapter | Character provider contracts, installed UMA and prepared catalogs | Appearance codec and asynchronous view build only | M0 spike → M4 supported range → M9 certification |
| SDK / Build / Validation | Registry, package manifests, all selected contributions | Dependency/API/codec/editor coverage reports and evidence | M0 → every milestone |

Actors/StatusEffects foundations remain P1 obligations: establish their ownership, schemas and small lifecycle fixtures in M2. M3 connects them to live builds and combat resources. Similarly, M4 contains a representative World/AI/guardian test; it does not wait for the finished settlement in M5.

World identity and region/query contracts precede the M3 character/motion provider. Source-grant reconciliation and a real Titles owner precede the M3 equip/title fixture. ENG.20 supplies the G1 build baseline before its M2 distribution work. The core backlog's runtime/editor handoff matrix is mandatory: status forms arrive in M2, action tables and appearance controls in M3, and connected timelines/presentation controls in M4. Later polish cannot supply a missing earlier editor retrospectively.

```mermaid
flowchart TD
    M0["M0: risk proof"] --> M1["M1: kernel and contracts"]
    M1 --> M2["M2: standalone authoring and saved content"]
    M2 --> M3["M3: characters, stats, items and motion"]
    M3 --> M4["M4: linked action combat and guardian laboratory"]
    M4 --> M5["M5: world, quests, evidence and consequences"]
    M5 --> M6["M6: Mara and complete opening design proof"]
    M6 --> M7["M7: opening production alpha"]
    M6 --> M8["M8: expanded starter content beta"]
    M7 -->|expanded beta| M8
    M7 -->|opening release| M9["M9: release qualification"]
    M8 -->|expanded release| M9
    M4 -. "bounded reuse experiments" .-> M10["M10: other profiles and optional scope"]
    M9 --> M10
```

These are acceptance dependencies, not a prohibition on preparing art or designing later content. Expanded-region blockout and writing can start after G6 with separate capacity; expanded beta G8 also consumes G7's stabilized opening. Other-profile experiments cannot displace unresolved Hearthbound gates. An opening-only G9 audit does not require G8.

## Milestone schedule and decisions

The baseline team is the existing 10–14 experienced framework/slice staff, with separately budgeted art, animation, audio, writing, voice, localization and specialist testing. Durations below partition the roadmap into planning blocks, not fixed delivery promises. Re-estimate with actual throughput after G0, G2, G4 and G6.

| Milestone | Roadmap | Indicative block | Acceptance predecessors | Deliverable / gate |
|---|---|---|---|---|
| M0 | P0 | 4–6 weeks | Existing design and checkout audit | Reproducible risk evidence, scope and provider decisions / G0 |
| M1 | P1 first part | 4–6 weeks | G0 | Minimal kernel, ownership, rules and registered build / G1 |
| M2 | P1 second part | 4–6 weeks | G1 | Standalone create/edit/validate/save/publish/activate loop / G2 |
| M3 | P2 first part | 4–6 weeks | G2 | Character creation, stats/equipment, locomotion and durable actor state / G3 |
| M4 | P2 second part | 6–10 weeks | G3 | Animated combat, skills, hit links, combos, aiming and guardian laboratory / G4 |
| M5 | P3 first part | 6–10 weeks | G4 | Bellwether routes, quest/evidence/economy/title/world integration / G5 |
| M6 | P3 second part | 6–10 weeks | G5 | Complete opening with Mara and external author/player proof / G6 |
| M7 | P4 opening completion | 4–6 weeks | G6 | Opening assets, coverage and balance complete / G7 |
| M8 | P4 expanded content | 8–14 weeks provisional, separately resourced | G6 to start; G7 before beta acceptance | Expanded starter inventory and two complete romance arcs / G8 |
| M9 | P4 qualification | 12–20 weeks provisional, work begins earlier | G7; also G8 for expanded release | Performance, compatibility, usability, localization and release evidence / G9 |
| M10 | P4 other profiles / P5 optional | Estimate per capability after its spike | G4 for experiments; G9 for production expansion | Frontier/Wildsong and independently funded advanced capabilities |

M1+M2 preserve P1's 8–12 weeks; M3+M4 preserve P2's 10–16; M5+M6 preserve P3's 12–20. M7–M9 nominal blocks total 24–40 weeks but use overlapping disciplines; do not add full parallel staffing twice or subtract overlap without resource loading. Expanded romance and additional-profile production may exceed that envelope and must be re-estimated explicitly. The existing 9–15 months to an integrated slice and 18–30 months to broad readiness remain uncertain planning envelopes, not a claim that all content in all profiles fits.

### M0 — prove the difficult assumptions

**Accountable:** technical lead; tools, combat, integration and QA leads supply evidence. Start with a read-only package/code/asset inventory; record reusable components, missing capabilities and licenses before creating packages. Existing UMA functionality is not evidence of an RPG capability.

Build small standalone experiments for: 10,000-entry catalog/search and draft undo; custom timeline/graph plus list equivalent; registered rule/control/codec loading in IL2CPP; phase-driven animation/contact poses independent of visible rig culling; input timestamp mapping through 30/60/144 fps and hitches; reward/cause-job crash recovery; and avatar rebind during an action. Include actual projectile-to-reticle projection, paired-scene rig bounds and user-input focus. RISK.09 proves coherent pause/resume, manual physics freeze, nested holds, observed versus hidden surprise and responsive control UI.

Decide provider, supported rig range, renderer, reference hardware, checkpoint policy, package namespace before public distribution, and supported locales/accessibility claims. A failed mandatory proof returns to design/implementation; it cannot be covered by a promised future Editor tool. Optional UMA failure can restrict that adapter's support scope while preserving the prepared-character path.

**Gate G0:** reproducible built artifacts, measurements, known limitations, decision records, updated estimate and no unresolved foundational risk with an untested default. Spike code is reused only after production review; each experiment lists retained and disposable parts.

### M1 — kernel and shared contracts

**Accountable:** runtime lead. Implement IDs, time domains, named RNG streams, command/rejection contracts, bounded scheduler, pure prepare/apply transactions, revision/operation ledgers and owner registration. Establish immutable definitions, unit-aware formula evaluation and explicit registrations. Add state/asset lifetime contracts, build separation and ENG.29's live pause/control plane immediately.

Deliver a headless-style domain harness plus a minimal Unity host with three mock owners. Repeat operations, reject preparation, inject stale callbacks, unload views and shut down partial startup safely. Start draft models and authoring contribution contracts in parallel once value/schema boundaries settle.

**Gate G1:** missing-provider and cycle diagnostics work; failed prepare leaves every owner unchanged; duplicate intent returns the recorded outcome; runtime assemblies have no UnityEditor dependency; player and authoring IL2CPP builds retain the exercised registrations. No generic event callback may become the authoritative reward path.

### M2 — runtime configuration becomes a working product

**Accountable:** tools lead, supported by persistence/runtime leads. Deliver the shell, typed field factories, search/reference navigation, units/provenance, templates, draft recovery, undo/redo and accessible list/forms. Implement content compilation, asset leases, profile selection/creation skeleton, atomic save files, content locks and candidate activation. Establish Actors/StatusEffects/Stats minimal source/reservation/lifecycle fixtures.

Ship a usable vertical workflow: duplicate a stat/effect template, alter a coefficient, see an actual preview, undo/redo, save, close, reopen, validate, publish, activate a disposable preview and load the candidate in a player build. Show draft saved, candidate published and campaign generation separately. Invalid drafts remain editable; invalid publications are blocked with an error that focuses the failing field.

**Gate G2:** this workflow succeeds with Editor closed and without JSON/C# editing; a retail screen cannot acquire author authority; publication alone leaves a locked campaign unchanged; damaged writes recover the previous complete save; all enabled fields have a reachable runtime control. Graphics-heavy tools can still be simple at this stage, but their form alternatives must work.

G2 includes real stat/status/World-record forms, the fixture runner, locale-table editing, package/save browsing, grant/creation contracts and UI.21 pause-policy forms. Mock action/quest records may exercise generic activation compatibility, but their real action and narrative subcases remain pending until G4/G5. Runtime package patch conflicts have their own resolution UI, distinct from draft file merge.

### M3 — build a controllable, persistent character

**Accountable:** gameplay lead. Implement Hearthbound's four backgrounds, six attributes, derived stats, point budgets, XP/respec and source grants; real equipment/container ownership; actor life, control claims and statuses; motion, targeting and camera; a prepared character provider and creation/character/inventory HUD.

A player can create any legal background in the creation validation manifest, move through a small traversal fixture, equip a sword/shield/bow, apply/remove a stat source, receive a fixture resource/life operation, restore a checkpoint and rebind the view. The real hit/defense pipeline is tested in M4. ENG.24 supplies the Titles owner for a small acquisition fixture; its quest-driven award arrives in M5. Inventory and calculated previews use authoritative queries without claiming an actual shot solver before M4.

**Gate G3:** HB-01 and applicable progression/lifecycle cases pass, creation retry cannot duplicate inventory, equip/respec cannot heal or refill reserved resources, minimum-stat paths work, and supported input actions are configurable through runtime screens. Start world blockout and production animation once motion/rig contracts are stable.

### M4 — prove real-time combat and optional tactical pause

**Accountable:** combat lead with technical animation, UI and QA. Implement the entire action pipeline, not disconnected damage and animation demos: actions own phases; the motion/contact provider delivers ordered impacts; Combat adjudicates; owner changes and required reaction jobs commit; eligible next-tick jobs request abilities; UI/audio/animation show the result.

Deliver Light/Crescent/Rising/Finish, guard/parry/counter, dodge, bow, charged Stormlance, Spark hit proc, armed release, primer/detonator, protective status and treatment. Complete each source's cost, target, claims, interruption, lifetime, save and explanation. Advanced unlocks are exercised in labeled fixtures; ordinary new characters retain legitimate progression.

Provide three enemy roles and a guardian laboratory with telegraphs, pressure, phase/reset rules, revive/retry and rest restrictions. Keep material interactions narrow but authoritative: Wet/Conductive and a bounded ignition case. Compare Strength/Dexterity variants through actual damage/shot traces. ENG.30/UI.22 integrate real player orders and surprise pause with ENG.29's clock/control foundation; all optional switches remain independently usable.

**Gate G4:** connected action and selected PAUSE acceptance, manual/surprise on/off proof, full timing/hitch matrix, no duplicated resource spending/rewards, truthful aiming, animation/rig coverage, readable enemy intent and editor-closed creation of a new linked skill/combo. A 20-minute external combat session must expose reasons for misses and recovery; final fun evidence is required again at G6/G9. If feel fails, iterate contact, timing, enemy behavior and feedback before expanding encounters.

### M5 — make the world and its consequences coherent

**Accountable:** narrative/systems leads with world engineering. Assemble Bellwether's eight places/two interiors using prepared asset catalogs and runtime placement/state forms. Integrate World persistence/navigation, quest/dialogue/evidence, social knowledge, economy, Titles, scene claims and delayed consequence jobs.

Complete The Broken Crossing's combat, ward-repair and negotiated-support routes. Support safe permanent access, safe temporary access, concealed responsibility and responsible closure without merging physical safety and public truth. Add The Unpaid Kiln, A Lantern for the Ferry and The Inspector's Return at the opening's declared scope. Budget optional/recovery rewards separately from the 450-XP/120-crown successful main-quest budget.

**Gate G5:** the world/narrative validation manifest proves its route, role, party-baseline, public settlement, reward/title/knowledge and reload cases. Safe early access allows the L3 chain choice before the principal fight. Runtime authors change a route, clue and consequence without a scene-script workaround. HB-06's relationship interpretation and HB-09's full companion behavior finish at G6; G5 cannot mark their whole specifications passed. Stage and recover a real quest/evidence/title schema migration here, before the expanded-pack migration at M8.

### M6 — complete Hearthbound's opening experience

**Accountable:** creative lead; narrative, companion AI, UX and QA sign off their parts. Integrate Mara's real kit, targeting, resources, orders, catch-up build, knowledge and independent boundaries. Add friendship, clearly labeled optional interest/defer/decline and the early personal repair scenes. No kindness or menu dismissal silently establishes a romance.

Finish arrival, exploration/tutorial pacing, combat/noncombat branches, public account and quiet return. Include title/vendor recognition, absent-Mara paths, safe rest, checkpoint restoration, evidence journal/map/codex, vendor/craft/save screens, dialogue, settings and all opening-scoped runtime authoring journeys. Mara's independent-inspection promise has a reachable opening scene/role, so Trust 35 and the optional interest offer are earned without a debug grant or a later campaign time jump. Run the external author-to-player handoff: one designer edits a background, action link and consequence, another plays the published package without coaching.

**Gate G6:** the opening works end to end with legitimate progression, all selected shared/HB/PARITY/PAUSE gates have scoped evidence, and players can explain a combat error, meaningful clue, world consequence and Mara's motive. Record which art/performance placeholders still prevent G7/G9. Re-estimate the expanded pack using measured quest, animation, voice and QA throughput.

### M7 — opening production alpha

**Accountable:** production lead with art/audio/animation/QA owners. Replace every blocking placeholder, finish action identities, camera-safe interiors, character faces/voices, mix priorities, cinematic skip/resume, asset loading behavior and all localized UI bindings. Alpha means selected opening features and content are complete; polish issues may remain, but missing promised systems cannot be reclassified as polish.

Audit every opening leaf feature against its runtime provider, control, codec, asset, entry point and fixture. Freeze the candidate scope, checkpoint schema and support matrix; subsequent incompatible changes require migration work and regression. Complete economy/loot/route exploits and first supported rig/performance qualification.

**Gate G7:** no missing selected content, required asset mapping or inaccessible essential control; no open critical save/progression/authority failures; opening field/feature coverage is complete. This is the earliest content-complete opening, not automatic release permission.

### M8 — expanded starter beta

**Accountable:** narrative/content production lead. Implement the second region/problem, levels 1–10, Ilyan recruitment, both companion loyalty stories, Mara and Ilyan's complete optional romances, four shared activities total, and their continuing outcomes. The ten romantic quests include the four post-commitment quests; do not double-count those as four extra quests.

Use runtime forms and reusable objective/action/scene primitives. Build all supported branch/absence/breakup cases and migration from completed opening saves. Every advertised quest has actual playable objectives, prepared assets, localized content, claims and recovery; a conversation reel cannot substitute for the gameplay inventory. Unlock timing and rewards remain aligned with the profile catalog.

**Gate G8:** expanded content is feature/content complete, all 18 talents have working grants and presentation, all five quest stages per candidate are reachable by either player sex, and declining all romances preserves essential/main-story routes. Optional quest rewards remain 50 crowns once per quest, zero level XP, with no repeat-activity farming. Validate playtime targets through observation rather than counting script pages.

The expanded progression ledger must supply a nonromantic path to the L10 threshold of 2,700 XP: 2,250 beyond a completed 450-XP opening. A 200-XP closure save needs 2,500 more in total, including recovery or other explicitly budgeted civic milestones; do not assume it already earned 450. HBW.14 must register actual quest IDs, alternatives, XP claims, currency/supplies and route prerequisites before expanded content lock, then prove reachability from each imported outcome. This is a content deliverable, not permission to grant missing XP at migration.

### M9 — qualification and release

**Accountable:** release/QA lead, with domain and product sign-off. Run combined performance, soak, migration, install/update/rollback, AOT, controller/keyboard, localization/accessibility and outside-team usability suites on locked builds. Complete bounded SDK extension exercises, runtime-authoring help, package companions, support documentation and reproducible defect exports.

Run opening-only and expanded manifests separately if both ship. Compare supported UMA and prepared-character builds; an adapter's failure cannot be hidden by only testing another provider. Retest human-facing action and relationship quality after performance/art changes.

**Gate G9:** release evidence meets the [qualification contract](Implementation/03-Validation-and-Release-Evidence.md), unresolved defects are within explicit severity limits, support claims match tested targets, and a tested content/save migration and rollback policy accompanies the artifacts. Record go/no-go and exact package/content locks. Maintain a release branch and migration corpus; a hotfix that changes semantics reruns affected gates.

### M10 — expand without rewriting the core

Start with bounded portability probes after G4: a firearm/shield/squad fixture for Frontier Company and a staff/tool/material fixture for Wildsong. Integrate production profiles after Hearthbound's selected G9 release or with a genuinely separate team/capacity plan.

Frontier requires prepared cover, finite magazines/reload, squad order policies, typed shield conversion and Narrative mission deployment/extraction/custody. Wildsong requires climbing/gliding/lift/tether, airborne episode recovery, bounded material rules, route/nav updates and its tool-wheel input. Each must pass its own FC/WS suite plus shared and PARITY gates, with full runtime controls. Cross-profile acceptance never consists of renaming Hearthbound assets.

General construction, housing/life simulation, unrestricted runtime art import, cooperative multiplayer and new platforms retain separate feasibility, ownership, performance and funding decisions. None is a hidden dependency of Hearthbound's critical route.

## Runtime UI Toolkit delivery policy

Every work package includes its authoring form, player explanation, persistence and verification; tool completion does not wait for a final UI phase. Template → basic form → preview → explanation → save/validate/publish is the default route. Advanced configuration exposes the same schema with provenance and units.

The baseline uses UIDocument with prepared PanelSettings and UXML/USS templates, plus runtime-created controls/presenters. Runtime binding supports C# data objects, but the selected property bags/codecs and build stripping must be proven in the installed version. These choices are grounded in [Unity 6.3 runtime binding](https://docs.unity3d.com/6000.3/Documentation/Manual/UIE-runtime-binding.html) and the [UI Document component](https://docs.unity3d.com/6000.3/Documentation/Manual/UIE-create-ui-document-component.html). This plan does not require newer-version-only UI components.

Build graph/timeline/curve/trace controls as runtime contributions with list/numeric alternatives. Unity's [GraphView API](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Experimental.GraphView.GraphView.html) belongs to UnityEditor.Experimental.GraphView; it is not the standalone implementation. The framework must supply draft undo, multi-edit and validation rather than assuming Editor serialization facilities exist in a player.

Only initial host/panel wiring, package/build setup and asset preparation are Editor/build tasks. Routine profile creation, stats, skills, hit links, combos, animation mappings, quest graphs, scene roles, relationships, loot, layouts and localization references are configured in the standalone runtime tools. Creating a new native primitive/control or producing new art may require code/build/DCC work; editing supported data does not.

UI.16 explicitly covers character/UMA appearance and all prepared audiovisual mappings; UI.17 covers localization and separately stored preferences; UI.18 covers packages, data-patch conflicts, saves and recovery; UI.19 covers player maps/services; UI.20 covers executable preview fixtures; UI.21/UI.22 cover optional pause policy, settings and actual planning/surprise behavior. The module-to-editor matrix in the review records these handoffs. Formula curves, conditions and effects have typed list/builders and registered runtime curve controls; graphs are optional views over the same editable records.

## Staffing, integration and estimates

Use role owners until actual staff are assigned: technical/runtime lead, gameplay/combat lead, tools/UI lead, narrative/systems lead, world/integration lead, technical animator, QA lead and producer/UX owner. One person may cover more than one role; capacity must be allocated once. The nominal 10–14 team supports concurrent lanes, not a separate team for every module.

| Lane | Continuous responsibility | Capacity constraint |
|---|---|---|
| Runtime/contracts | Core, state, content, persistence, actions and integration | Protect one owner for save/transaction work; avoid parallel incompatible contract changes |
| Tools/UI | Shell, controls, domain forms, player HUD/focus and usability | Every new schema creates tool work; reserve capacity with the feature |
| Gameplay/world | Motion, combat, AI, encounters, spatial interactions | Technical animation and representative art are required dependencies |
| Narrative/content | Quests, evidence, relationships, economy and profile authoring | Branch inventory and voice/animation procurement precede final performances |
| QA/performance/production | Fixtures, CI/builds, external sessions, assets and gate review | Begins M0; no final-month-only QA allocation |

Estimate work packages as engineering, authoring/content, art/audio, integration and verification effort separately. Include 20–30% planning reserve for integration/unknowns as a provisional budgeting policy, track it openly and replace it with measured risk once available. This reserve is not permission to assume every phase's upper bound already includes all new scope.

Use two-week planning iterations and a weekly standalone integrated build. Each iteration demonstrates a complete user task, reports regressions and updates remaining effort. A milestone review uses one candidate build with evidence; selected screenshots from several incompatible builds do not pass it. Contract/schema changes include migration, affected manifest entries, UI changes and fixtures in the same review.

Revision 2 makes previously implicit foundation, editor, localization, save/mod and avatar work explicit. Re-estimate these work packages and the expanded XP/reward content ledger at G0/G2/G6. The old duration ranges are retained as historical planning assumptions, not evidence that these clarified obligations fit without additional effort.

## Definition of ready and done

A work package is ready when its owner, predecessors, source specification, release scope, runtime control route, assets/provider dependencies, failure cases and validation fixture are identified. Unresolved product choices are assigned a decision deadline; provisional assumptions are recorded rather than silently embedded in code.

A feature is done only when the selected build contains the registered implementation, every editable field has a usable control, the correct input/AI/world path can invoke it, the owner codec and source cleanup work, errors explain the cause, and its boundary/save/rig/UX tests pass. The capability state progresses from Specified to Installed, Configured, Validated in preview and Verified in target build as evidence arrives. All work in this plan currently starts at Specified.

Gate failures keep the milestone open. Remove a feature only through a coherent scope update that removes its dependent grants/routes and revises the release claim; never hide a missing control while retaining its content requirement. Critical save loss, duplicate rewards, forced relationship transitions, broken campaign routes and missing required providers are release blockers.

## First implementation handoff

The first implementation iteration completes the inventory and starts the G0 fixtures in the core backlog. Its reviewable output is an initial standalone player/authoring pair, a version/asset/provider report and the first reproducible risk results. It does not imply that every G0 experiment fits in two weeks or start mass quest production.

| Initial two-week iteration | Concrete reviewable output |
|---|---|
| 1 | Checkout/scope audit, support assumptions, first player/authoring IL2CPP builds, catalog/form/undo sample and contact/input/save fixture scaffolds |
| 2 | Timestamp/contact/aim and crash-recovery results, AOT/control tests, graph/timeline alternatives, supported-rig/accessibility probes and first content-cost sample |
| 3, if required | Resolve failed/uncertain spikes, repeat affected measurements, choose providers and revise staffing/estimates; perform G0 review when evidence is complete |

These iterations implement the existing 4–6-week P0 assumption. Unresolved mandatory risk extends P0 rather than forcing a pass at the end of iteration 3.

After G0, take ENG.01–ENG.04 and UI.01–UI.02 in predecessor order. Keep the first integrated task small: edit one typed effect in the standalone workbench, publish it, activate a preview, execute it through a command and restore the saved result. Expand that proven path into the Hearthbound action laboratory, then the complete opening.

