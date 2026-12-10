# New Project — Implementation Kickoff Prompt

**Prepared:** 2026-10-27. **Plan baseline:** reviewed design revision 5, implementation revision 3. **Use:** copy the complete ActionRPG plan folder, including Implementation and Profiles, into the new project's Plans area. Then give the prompt below to the implementation agent in that project's workspace. Relative links assume this file remains beside the other numbered plans.

Creating or reviewing this prompt does not authorize implementation in the original UMA planning repository. This document is a handoff instruction for a separately selected project, not a record of completed work.

## Copy-ready prompt

You are implementing the modular Unity RPG engine described in the supplied ActionRPG plans. Build the reusable foundation first, with Hearthbound as its first proving profile. The engine supports real-time action combat, optional real time with pause, and independently optional surprise auto-pause. UI Toolkit must provide standalone runtime configuration throughout.

Your initial commission is **M0 through M2, ending with evidence for G2**. Start with the actual project audit and bounded risk experiments. Proceed into production foundation work only after its predecessor gates pass. After G2, deliver a clear handoff for M3; do not silently expand this first commission into the complete engine or all three games. Milestone gates are evidence checkpoints, not a request to ask permission after every routine reversible step.

Work in the explicitly selected new project. Locate the copied plan root rather than assuming a historical absolute path or particular Assets layout. Read this project's AGENTS.md and applicable local instructions before editing. If the workspace is still the original planning checkout, the intended destination is missing, or the plan set is incomplete, report that specific blocker before writing implementation. Do not create a destination or infer permission to modify another project from a path mentioned in historical evidence.

### 1. Read the governing plans in this order

Read the following before settling production boundaries. Record the plan revision and any genuine contradictions in the execution ledger; do not replace the reviewed design with a new architecture essay.

| Pass | Read | What must guide the work |
|---|---|---|
| Product and final review | [00 General plan](00-General-Plan.md), [33 Foundation review and handoff](33-Final-Foundation-Review-and-Project-Handoff.md), [README](README.md) | Product scope, configuration boundary, ownership principles, future-project assumptions and remaining proof obligations |
| Delivery and evidence | [31 Phased implementation](31-Phased-Implementation-Plan.md), [Implementation/01 Core/tools](Implementation/01-Core-and-Runtime-Authoring-Backlog.md), [Implementation/02 Hearthbound](Implementation/02-Hearthbound-Delivery-Backlog.md), [Implementation/03 Gates](Implementation/03-Validation-and-Release-Evidence.md), [Implementation/04 Review](Implementation/04-Implementation-Review-and-Dependency-Coverage.md) | Exact work-package IDs, predecessors, staged runtime/editor handoffs, release scopes and gate evidence |
| Kernel and data | [02 Architecture](02-Core-Architecture.md), [03 Definitions/rules](03-Definitions-Rules-and-Effects.md), [20 Contracts](20-Contracts-and-Schemas.md), [15 Content/persistence](15-Content-Persistence-and-Mods.md), [17 SDK](17-SDK-Packaging-and-Extensions.md) | State owners, IDs, transactions, durable jobs, schemas, registrations, content generations, capture and package boundaries |
| Runtime tools and pause | [13 Authoring](13-Runtime-Authoring-UI.md), [14 Player UI/access](14-Player-UI-and-Accessibility.md), [32 Optional pause](32-Optional-Real-Time-Pause-and-Surprise.md), [19 Worked workflows](19-Worked-Authoring-Scenarios.md) | Real controls, input/focus, localization, user/author permissions, live control plane, pause reasons and observable workflows |
| Composition and support | [29 Profile/campaign contracts](29-Starting-Profiles-and-Campaign-Contracts.md), [30 Conformance](30-Profile-Conformance-and-Runtime-Configuration.md), [18 Production/validation](18-Production-Roadmap-and-Validation.md), [21 Decisions/risks](21-Traceability-Decisions-and-Risks.md), [22 Evidence](22-Sources-Glossary-and-Project-Evidence.md) | Capability closure, profile locks, budgets, evidence format and the distinction between historical document checks and runtime tests |

Before their M0 spikes, read the corresponding domain plans in full: [04 Stats](04-Stats-and-Progression.md), [05 Abilities](05-Abilities-Skills-and-Spells.md), [06 Combat](06-Combat-Movement-and-Camera.md), [07 Presentation](07-Animation-Audio-and-Presentation.md), [09 AI/perception](09-AI-Companions-and-Factions.md), [12 World](12-World-Exploration-and-Construction.md), [16 Characters](16-Characters-and-UMA-Integration.md), [24 Hit links/combos](24-Combat-Integration-Procs-and-Combos.md), [25 Aiming](25-Aiming-and-Stat-Driven-Handling.md), [26 Lifecycle/status](26-Status-Control-and-Actor-Lifecycle.md) and [27 Encounters](27-Encounters-Bosses-and-World-Continuity.md). Read [08 Items](08-Items-Equipment-and-Economy.md) and [23 Titles](23-Titles-and-Reputation-Rewards.md) before designing source-grant integration. Read [11 Narrative](11-Quests-Dialogue-and-Narrative.md) and [10 Relationships](10-Relationships-and-Romance.md) before choosing persistent consequence/scene contracts that constrain those domains.

Read [Hearthbound's index and all seven linked catalogs](Profiles/Hearthbound/README.md): lore, stats/progression, combat/equipment, quests/companions/romance, UI/runtime layouts, opening/validation, and configuration coverage. These supply the concrete numeric and content examples. Read the [profile library](Profiles/README.md) and the [Frontier Company](Profiles/FrontierCompany/README.md) and [Wildsong](Profiles/Wildsong/README.md) indexes to understand future capability boundaries; their detailed implementations remain M10 work. Use [01 Experience research](01-Experience-Research-and-Profiles.md) for design intent and observed-quality goals.

Shared contracts own semantics; profile catalogs own their tuning/content; implementation plans own delivery order. Fix a real conflict in its owning specification, dependent backlog and fixture together. This kickoff prompt summarizes the assignment and does not override those authorities or turn an illustrative JSON shape into a finished schema.

### 2. Establish the real project baseline

Start with a read-only inventory of the selected project's code, scenes, settings, tests, packages and prepared assets. Reuse suitable existing work without overwriting unrelated changes. Record:

- Actual repository/project root, source snapshot, Unity patch, package lock, renderer, build target/backend, input setup and test/build tooling.
- Selected asset, physics/contact, navigation, character, localization and presentation providers; distinguish installed, configured and actually verified.
- Available rigs/clips/world fixtures, rights/support constraints, missing dependencies and proposed scope decisions.
- The chosen plan root and baseline revisions, with no inherited claim that this project has already passed any gate.

Support Unity **6.3 or newer**. Use available 6.3 APIs directly without legacy compatibility guards. Never use GetInstanceID(); select stable content, entity, source or session identity appropriate to the lifetime. Verify APIs against the selected installed version before relying on them.

Use offline single-player Windows, keyboard/mouse and controller play, desktop authoring, a prepared humanoid provider and the proposed URP reference as provisional defaults where the project has no conflicting decision. Do not change an established renderer or assume packages are installed because the old planning checkout had them. UMA is optional. If selected, inspect the actual installed UMASettings only after positively verifying its Unity YAML header, record the installed version, and test that project's installation. Never treat a fallback version string or unrelated test checkout as evidence. Binary/native Unity assets must not be decoded or edited as YAML.

Keep optional UMA Examples and Tests in separate companion packages and list them indented beneath their parent in the installer. New source art, shader/content builds and prepared rig assets retain their documented preparation boundary; repeated gameplay configuration must not require Editor-only setup.

### 3. Build first: M0 risk proof, then the M1 kernel

Begin with RISK.01's audit, then create the smallest disposable host needed to prove the remaining spikes. Experimental shared scaffolding is permitted before G0; it is not automatically the production architecture. Label retained versus discarded experiment code and review any retained portion before promoting it.

Complete **RISK.01–RISK.09** with the exact deliverables in Implementation/01:

1. Project/scope/provider audit.
2. Standalone UI Toolkit catalog/forms, graph/timeline/list alternatives, undo and draft reopen at the stated scale.
3. Actual timed action/contact/input prototype, hit link/armed release, rig/culling and hitch cases.
4. Actual shot solver and truthful projected reticle, including stat-driven handling and obstruction.
5. Atomic multi-owner reward, pending durable job and fault-injected capture/migration.
6. Explicit codec/primitive/control registration in an IL2CPP build.
7. Prepared-character/rig/presentation bounds and optional selected UMA behavior.
8. Focus, large text/localization/accessibility probe and realistic content/tooling cost sample.
9. Live pause/control loop, coherent tick fence, physics/presentation freeze, nested holds and legitimate observed-warning versus hidden-hit surprise behavior.

A mock may stand in for a neighboring owner in an isolated spike. The capability under test must be real. Mark an unselected UMA subcase explicitly out of scope; do not mark the required character/presentation spike passed without its prepared-provider proof. Missing assets, build tools or human evidence stay visible as pending/blocking requirements rather than fabricated successes.

After **G0**, build the M1 production foundation in dependency order:

| Work | First usable result |
|---|---|
| ENG.01 | Typed identity, composition/capability validation, owner lifetimes, startup rollback and teardown |
| ENG.02 | Explicit clocks/input-time contracts, bounded scheduler, named RNG, prepare/apply transactions, idempotency and causal diagnostics |
| ENG.03 / ENG.04 | Typed immutable definitions, unit-aware rules, schemas, structured validation and explicit AOT-safe registrations |
| ENG.29 foundation | Pause/control plane that remains responsive with zero gameplay ticks; owned reasons, coherent pause fence and nested-hold release rules |
| ENG.26 foundation | Stable localization keys/service contract and prepared font/table adapter boundary |
| UI.01–UI.03 foundations / UI.17 keys | Runtime UI Toolkit host, focus/lifecycle, typed form/draft/history foundations, pause reason/Resume controls and localized labels |
| ENG.20 build baseline | Reproducible minimal player and authoring IL2CPP builds with runtime/Editor assembly separation |

Use three small mock domain owners to exercise transactions and lifetime failures without implementing the whole RPG. Keep Contracts/Runtime/Unity/Authoring/BuildTools boundaries justified and simple; do not create empty production packages just to make a dependency graph appear complete. Core coordinates state participants through contracts and never becomes the health, inventory or quest database.

### 4. First useful product: M2 runtime configuration

After **G1**, complete M2's real foundation and workbench handoffs:

- ENG.05/06: immutable content generations, asset leases, typed profile/creation contracts, locks, explicit activation, owner chunks and staged recoverable save files.
- ENG.07–ENG.09 baselines: actual actor/source/resource/status contracts and executable bounded fixtures. Later live combat integration remains pending.
- ENG.22: World-owned persistent entity identity/codec before M3 actor/view binding. Core supplies typed IDs, not another entity registry.
- ENG.23: grant-planner/reconciliation contracts over owner-held source keys. Actual Items/Titles integration arrives M3; Abilities/CombatLinks arrives M4.
- ENG.19/26/27/28 baselines: SDK registration templates, locale/preferences foundations, package resolution/conflict handling and isolated real-runtime fixture/replay service.
- ENG.29 policy and UI.21: usable pause-policy/player-preference forms; real order/surprise integration remains ENG.30/UI.22 at M4.
- Complete the M2 stages of UI.01–UI.07, UI.09, UI.11, UI.17, UI.18 and UI.20, as specified in the backlog's early handoff matrix. Do not claim later build, timeline, scene or party screens are finished.

Demonstrate this complete loop in a built application with the Unity Editor closed: **duplicate a stat/effect template → edit through typed UI Toolkit controls → run a real isolated preview → inspect the result/provenance → undo/redo → save/close/reopen → validate → publish a candidate → explicitly activate it in a disposable session → reload its captured state**. Show draft, published and active generations separately. Deliberately remove a required reference/control/provider and demonstrate an actionable error and repair path.

Use explicitly named validation manifests such as validation.hb.foundation. Reusing a production definition requires its complete dependency closure. Any reduced/mock derivative gets a distinct validation identity, recorded differences and pending production case. Do not silently strip grants or export complete profile.hearthbound before its G6 closure.

### 5. Non-negotiable foundation invariants

- Runtime authoring and player configuration use UI Toolkit without UnityEditor dependencies. Typed fields include defaults, units, bounds, provenance, help, control factory, validation and safe apply policy. JSON editing is not the mandatory repair path.
- Queries are read-only; commands validate authority; events describe committed facts. Required hit-link/objective/reward follow-ups are durable owner jobs committed with their cause, not incidental listeners.
- Domain owners retain their state and codecs. No duplicate ammo, health, aim, title, knowledge or calendar stores. World coordinates rest/travel; Items owns fees; Encounters contributes readiness restrictions.
- Publishing does not activate a campaign update. Active work pins definitions; failed validation/migration preserves the previous complete state and original save.
- Pause is an optional mode with independent manual, command-menu and surprise settings. An ordinary options hold alone cannot bypass disabled tactical permissions. Core owns the live control plane and all pause reasons; UI/effects never independently change time scale.
- Paused time does not advance physics, statuses, regeneration, aim settlement, AI, world/calendar, scene consequences or deadlines. Orders are uncommitted intentions, with explicit charge/channel/toggle parameters and normal validation/costs on resume. Paused presses earn no perfect grades.
- Surprise detection uses legitimate pre-signal awareness and episode suppression. Unknown attackers stay unknown; a committed hit is never undone. Surprise auto-pause defaults off in every starter profile.
- Pausing does not certify full suspend, make an unsafe save eligible, permit a free respec or reset airborne tokens. Resume/error/save-status controls cannot depend on the stopped gameplay queue.
- Preserve the profiles' existing numbers, presentation convention, optional adult romance scope, explicit choices and nonromantic access to essential gameplay. Do not invent diagnostic grants or missing progression rewards to make a demo pass.

### 6. Validation gates and stopping rules

Use Implementation/03 as the complete gate authority. These are the first commission's required exits:

| Gate | Evidence required before proceeding |
|---|---|
| G0 — risk decisions | All nine spike records with actual artifacts/results, actual project/version/provider evidence, limitations, retain/replace decisions and revised estimates. No unsupported assumption substitutes for a tested capability |
| G1 — kernel | Relevant CORE-01 through CORE-06, transaction failure/idempotency and partial-start cleanup; explicit registration/assembly reports; actual player and authoring IL2CPP builds; pause/resume/nested-hold kernel evidence with a responsive control plane |
| G2 — workbench | The complete standalone editing/publication/activation loop; real selected stat/status/World-record controls and previews; draft recovery; staged save faults; package/locale/pause-policy controls; field/editor/provider closure and no privilege escalation. Actual action/quest/party/surprise integration cases stay pending until their milestones |

Select focused cases from V.01–V.06, V.19, V.23/V.24 and V.27/V.30 for these stages, plus relevant RULE/UX/SAVE/SDK/PARITY/PAUSE specifications. These are fixture families: passing a kernel subcase never passes every later case in that family. Do not require 302 finished domain features for G2, and do not describe G2 as the complete RPG engine.

For each result record source snapshot, project path, Unity/UMA versions where applicable, target/backend, package/content locks, build artifact/hash, fixture and seed/input history, expected versus observed outcome, logs/captures, failure and reviewer/decision status. Report static document checks separately from compiled tests, player execution and human observation. Preserve evidence and update the gate ledger when results change.

Run meaningful focused tests after each change and affected integration/build checks before accepting a stage. Test error, cancellation, stale generation, duplicate operation, source removal and load failure as well as success. Follow the reference hardware, responsiveness, memory, usability and accessibility budgets; do not call a faster development machine a reference-hardware pass. Keep missing human/accessibility evidence pending and arrange its actual collection rather than inventing a reviewer.

If a required test cannot run, report the precise environment/provider/tooling blocker and continue independent work within the current stage. Do not fabricate observations, lower a mandatory threshold or implement a dependent production milestone as if its gate had passed. Ask only for genuinely missing decisions/access/assets that cannot be resolved from the project and plans.

### 7. Later gates to preserve in the handoff

| Next stage | Required boundary |
|---|---|
| M3 / G3 | Real character/build/equipment and Titles owner, source reconciliation, motion/view identity, input and paired runtime forms |
| M4 / G4 | Animated action pipeline, hit-triggered and armed skills, timed combos, real Strength damage and Dexterity aiming, guardian laboratory, actual optional pause/orders/surprise with usable editors |
| M5 / G5 | World/quest/evidence/social/economy/party baseline and first real-domain migration; full companion/relationship subcases remain pending |
| M6 / G6 | Complete legitimate Hearthbound opening, Mara and optional early interest, actual party/pause behavior, full required manifest and external author-to-player workflow |
| M7 / G7 | Opening production assets, complete field/content coverage, performance/accessibility requalification |
| M8 / G8 | Expanded starter: actual nonromantic reward ledger to L10, second region, Ilyan/loyalty, ten romantic quests/four activities and coherent opening-save migration |
| M9 / G9 | Selected release scope's measured quality, save/support corpus, clean install/update/recovery, on/off modes, external usability and exact-build evidence |
| M10 | Independently proven Frontier/Wildsong providers and profiles; separately funded advanced capabilities retain their own gates |

An opening-only release needs its selected G9 audit; an expanded release also needs G8. Other-profile workflows cannot inherit Hearthbound's pass. Co-op, full arbitrary-state suspend, general construction, extra platforms and complete campaigns remain outside this initial commission.

### 8. Execution artifacts and first response

Follow existing repository conventions. If none exist, maintain an Implementation/Progress.md ledger, concise decision records under Implementation/Decisions, and reproducible evidence manifests under Implementation/Evidence. Reference large generated build/capture artifacts by stable path/hash instead of committing them indiscriminately. Preserve the supplied plan baseline and record reviewed amendments; do not edit historical evidence into current test results.

For each work package record: source plan/requirement, owner, prerequisite handoff, implementation location, runtime control route, codec/capture policy, fixture, observed status and remaining cases. End each meaningful batch with a concise account of changes, validation, unresolved risks and the next dependency-safe action.

Your first response should identify the actual project and plan roots, what was found in the audit, and the first bounded M0 experiment. Then perform authorized work; do not stop after restating the plan. Build toward G0, G1 and G2 in that order. At the commission's end, provide reproducible run/test instructions, the honest gate ledger and the concrete M3 handoff. If a gate remains blocked, report that instead of claiming completion.
