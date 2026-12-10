# Requirements, Decisions, Risks, and Acceptance Traceability

[Index](README.md) · [General plan](00-General-Plan.md) · [Validation strategy](18-Production-Roadmap-and-Validation.md)

## Requirement-to-acceptance mapping

Acceptance IDs are defined in the linked owner plans. They are planned tests, not pass results. A requirement is complete only when implementation, content, tool workflow, persistence, and required validation are all delivered.

| ID | Requirement | Owner plan | Acceptance evidence |
|---|---|---|---|
| R01 | Unity 6.3+; no routine Editor-only dependencies | [Core](02-Core-Architecture.md) | CORE-06, UX-06, SDK-05 |
| R02 | Stable identity; no GetInstanceID() | [Contracts](20-Contracts-and-Schemas.md) | CORE-04, SAVE-02; code audit |
| R03 | Standalone create/save/reopen/publish | [Authoring](13-Runtime-Authoring-UI.md) | UX-01, SAVE-08 |
| R04 | Explicit configuration/asset/code boundary | [General](00-General-Plan.md) | Workflow A–K publication reports |
| R05 | Presets and traceable overrides | [Rules](03-Definitions-Rules-and-Effects.md) | RULE-05 |
| R06 | Independently installable modules | [Core](02-Core-Architecture.md) | CORE-01, SDK-04/07 |
| R07 | No partial multi-domain rewards | [Core](02-Core-Architecture.md) | CORE-02/03, NAR-03 |
| R08 | Safe conditions/formulas/effects | [Rules](03-Definitions-Rules-and-Effects.md) | RULE-01/03/06 |
| R09 | New stats and explained derived stats | [Stats](04-Stats-and-Progression.md) | STAT-01/02, RULE-02, workflow F |
| R10 | Costs, reservations, modifiers, respec | [Stats](04-Stats-and-Progression.md) | STAT-03/04/05/06/07 |
| R11 | Animated skills and spells | [Abilities](05-Abilities-Skills-and-Spells.md) | ABL-01/02/03, ANI-01/02; workflows A/B |
| R12 | Active/passive/channel/utility families | [Abilities](05-Abilities-Skills-and-Spells.md) | ABL-02/04/07 plus family fixtures |
| R13 | Responsive melee/ranged/squad combat | [Combat](06-Combat-Movement-and-Camera.md) | COM-01/02/03/04/06, EXP-01 |
| R14 | Movement/camera ownership | [Combat](06-Combat-Movement-and-Camera.md) | COM-05/07 |
| R15 | Rig variation, cues, audiovisual cleanup | [Animation](07-Animation-Audio-and-Presentation.md) | ANI-03/04/05/06 |
| R16 | Inventory/equipment/loot/crafting/economy | [Items](08-Items-Equipment-and-Economy.md) | ITEM-01 through ITEM-07 |
| R17 | Same action rules for AI and player | [AI](09-AI-Companions-and-Factions.md) | AI-01/02/06, ABL-04 |
| R18 | Companions, schedules, custody, absence | [AI](09-AI-Companions-and-Factions.md) | AI-04/05, NAR-05 |
| R19 | Faction standing, witnesses, knowledge | [AI](09-AI-Companions-and-Factions.md) | AI-03/07, REL-05 |
| R20 | Meaningful friendship and romance | [Relationships](10-Relationships-and-Romance.md) | REL-01/02/07, EXP-04; workflow E |
| R21 | Intent, commitment, conflict, reconciliation | [Relationships](10-Relationships-and-Romance.md) | REL-03/04/06 |
| R22 | Branching quests and multiple solutions | [Narrative](11-Quests-Dialogue-and-Narrative.md) | NAR-01/02/05, EXP-02; workflow D |
| R23 | Dialogue/cinematics/skip/resume | [Narrative](11-Quests-Dialogue-and-Narrative.md) | NAR-04/06, ANI-05 |
| R24 | Delayed persistent consequences | [Narrative](11-Quests-Dialogue-and-Narrative.md) | NAR-03/07, SAVE-04 |
| R25 | Titles with effects and recognition | [Titles](23-Titles-and-Reputation-Rewards.md) | TITLE-01 through TITLE-07; workflow C |
| R26 | Exploration and systemic interactions | [World](12-World-Exploration-and-Construction.md) | WORLD-03/04, EXP-03 |
| R27 | Streaming and persistent entities | [World](12-World-Exploration-and-Construction.md) | WORLD-01/02/05/06 |
| R28 | Optional construction/life systems | [World](12-World-Exploration-and-Construction.md) | BUILD-01/02; separate module gates |
| R29 | Clear authoring navigation and recovery | [Authoring](13-Runtime-Authoring-UI.md) | UX-02/03/05/07 |
| R30 | Player HUD/menus and honest explanations | [Player UI](14-Player-UI-and-Accessibility.md) | UI-03/05, EXP-01/05 |
| R31 | Controller, focus, modal input correctness | [Player UI](14-Player-UI-and-Accessibility.md) | UI-01/02/07, UX-04 |
| R32 | Localization and accessibility | [Player UI](14-Player-UI-and-Accessibility.md) | UI-04/06, human evaluation |
| R33 | Atomic saves and versioned migrations | [Persistence](15-Content-Persistence-and-Mods.md) | SAVE-01/02/03/04 |
| R34 | Safe live edits and content revisions | [Persistence](15-Content-Persistence-and-Mods.md) | SAVE-05, ABL-06 |
| R35 | Asset catalogs and optional data mods | [Persistence](15-Content-Persistence-and-Mods.md) | SAVE-06/07/08 |
| R36 | Optional UMA with independent identity | [Characters](16-Characters-and-UMA-Integration.md) | CHAR-01 through CHAR-05 |
| R37 | Separate optional UMA Examples/Tests | [SDK](17-SDK-Packaging-and-Extensions.md) | CHAR-06, SDK-06/07 |
| R38 | Small discoverable programming extensions | [SDK](17-SDK-Packaging-and-Extensions.md) | SDK-01/02/03/04 |
| R39 | AOT/IL2CPP and runtime build proof | [SDK](17-SDK-Packaging-and-Extensions.md) | SDK-05, RULE-06, SAVE-08 |
| R40 | Measurable performance and usability | [Production](18-Production-Roadmap-and-Validation.md) | Captured budgets and UX/EXP protocols |
| R41 | Actual checkout/version before tests | [Evidence](22-Sources-Glossary-and-Project-Evidence.md) | Test environment record and installed asset verification |
| R42 | Unity asset serialization safety | [Characters](16-Characters-and-UMA-Integration.md) | Asset-edit audit and byte/YAML validation |
| R43 | Three coherent game profiles | [Experience](01-Experience-Research-and-Profiles.md) | Workflow G, CORE-01, EXP-05 |
| R44 | Research distinguished from speculation | [Sources](22-Sources-Glossary-and-Project-Evidence.md) | Source review and evidence status |
| R45 | Realistic AAA scope and delivery | [General](00-General-Plan.md) | P0–P4 gates; separate content/platform estimates |
| R46 | Hits activate normal/auxiliary skills or release armed skills | [Combat links](24-Combat-Integration-Procs-and-Combos.md) | LINK-01/02/05, ABL-08; workflow H |
| R47 | Intentional timing-sensitive, animated multi-step combos | [Combat links](24-Combat-Integration-Procs-and-Combos.md) | COMBO-01/02/03/04/05, ANI-08, EXP-06; workflow I |
| R48 | Strength drives authoritative melee damage | [Stats](04-Stats-and-Progression.md) | STAT-08/09, COM-01; workflow J |
| R49 | Dexterity drives actual settling/sway and matching reticle | [Aiming](25-Aiming-and-Stat-Driven-Handling.md) | AIM-01 through AIM-08, UI-08/10, EXP-07; workflow J |
| R50 | Typed behavior bindings with sampling and provenance | [Rules](03-Definitions-Rules-and-Effects.md) | STAT-09, SDK-08/10, UX-08/10 |
| R51 | Explicit proc scope, ancestry, rolls, internal cooldowns | [Combat links](24-Combat-Integration-Procs-and-Combos.md) | LINK-03/04/06, ITEM-09, TITLE-09, SAVE-10 |
| R52 | Status stacks, timers, primers, and source lifetimes | [Status/lifecycle](26-Status-Control-and-Actor-Lifecycle.md) | STATUS-01 through STATUS-06, COMBO-06, AI-09 |
| R53 | Action claims, downed/death/revive, one defeat identity | [Status/lifecycle](26-Status-Control-and-Actor-Lifecycle.md) | LIFE-01 through LIFE-06, STAT-10, NAR-08/09 |
| R54 | Enemy builds, boss phases, pressure, reset/reward policy | [Encounters](27-Encounters-Bosses-and-World-Continuity.md) | ENCOUNTER-01/02/03/04/07, AI-10; workflow K |
| R55 | Rest/travel/calendar catch-up and world discovery | [Encounters](27-Encounters-Bosses-and-World-Continuity.md) | ENCOUNTER-05/06/08, WORLD-08/09, COM-10 |
| R56 | Save requests cannot cancel combat; jobs survive capture | [Persistence](15-Content-Persistence-and-Mods.md) | SAVE-09/10/11/12, COMBO-07 |
| R57 | Simulation pose/contact independent of render rate/LOD | [Animation](07-Animation-Audio-and-Presentation.md) | ANI-07/09, CHAR-07/08, COM-02 |
| R58 | Runtime forms connect skills, stats, items, titles, AI | [Authoring](13-Runtime-Authoring-UI.md) | UX-08 through UX-11, ITEM-08/10, TITLE-08/09 |
| R59 | Combat consequences integrate with quests and romance | [Narrative](11-Quests-Dialogue-and-Narrative.md) | NAR-08/09/10, REL-08/09, EXP-08 |
| R60 | Extensible integration contracts with required codecs | [SDK](17-SDK-Packaging-and-Extensions.md) | SDK-08/09/10, RULE-06, SAVE-10/11 |
| R61 | Three detailed playable starter specifications | [Profile library](Profiles/README.md) | HB-01 through HB-14, FC-01 through FC-15, WS-01 through WS-15 |
| R62 | Profile/campaign identity and retry-safe starting grants | [Profile contracts](29-Starting-Profiles-and-Campaign-Contracts.md) | PROFILE-01/02, HB-01, FC-01, WS-01 |
| R63 | Valid XP/attribute/talent budgets and inactive crew catch-up | [Profile contracts](29-Starting-Profiles-and-Campaign-Contracts.md) | PROFILE-03/11, HB-12, FC-13, WS-13 |
| R64 | Evidence, interpretation, truth and knowledge are separate | [Narrative](11-Quests-Dialogue-and-Narrative.md) | PROFILE-04, HB-05/06, FC-09, WS-09 |
| R65 | Typed shield conversion conserves incoming damage | [Profile contracts](29-Starting-Profiles-and-Campaign-Contracts.md) | PROFILE-05, FC-03 |
| R66 | Mission deployment/extraction/custody/debrief consistency | [Profile contracts](29-Starting-Profiles-and-Campaign-Contracts.md) | PROFILE-06, FC-07/09/10 |
| R67 | Prepared cover occupancy/exposure/destruction | [Combat](06-Combat-Movement-and-Camera.md) | PROFILE-07, FC-08 |
| R68 | Bounded traversal/material tools and reachable critical routes | [World](12-World-Exploration-and-Construction.md) | PROFILE-07/08, WS-05/06/07/08/11 |
| R69 | Responsive profile layouts and safe input/pause overlays | [Profile contracts](29-Starting-Profiles-and-Campaign-Contracts.md) | PROFILE-09/10, HB-10, FC-12, WS-12 |
| R70 | Attainable friendship/romance and funded continuation scope | [Relationships](10-Relationships-and-Romance.md) | PROFILE-11/12, HB-08, FC-11, WS-10 |
| R71 | Every enabled profile leaf feature has runtime/editor/assets/codec closure | [Conformance](30-Profile-Conformance-and-Runtime-Configuration.md) | PARITY-01/12 |
| R72 | Every editable field has a usable runtime UI Toolkit control and round-trip | [Authoring](13-Runtime-Authoring-UI.md) | PARITY-02, UX-01/02/08 |
| R73 | Publication and campaign activation have distinct authority | [Content](15-Content-Persistence-and-Mods.md) | PARITY-03, ABL-06, SAVE-05 |
| R74 | Player permissions/privacy differ from designer configuration | [Player UI](14-Player-UI-and-Accessibility.md) | PARITY-04/10 |
| R75 | Complete defense, stance, counter and tool input paths | [Profile maps](Profiles/README.md) | PARITY-05, COM-03, UI-07 |
| R76 | Protection, personal shields and resource quantization are explicit | [Lifecycle](26-Status-Control-and-Actor-Lifecycle.md) | PARITY-06, PROFILE-05 |
| R77 | Companion point budgets, power slots and supplies remain valid | [AI/Party](09-AI-Companions-and-Factions.md) | PARITY-07, PROFILE-03 |
| R78 | Opening timing makes advertised builds attainable before key encounters | [Conformance](30-Profile-Conformance-and-Runtime-Configuration.md) | PARITY-08, HB-12, FC-13, WS-13 |
| R79 | Material and traversal fixtures distinguish calculations from transitions | [World](12-World-Exploration-and-Construction.md) | PARITY-09, WS-05/07/11 |
| R80 | Evidence, codex and spatial discovery have one owner each | [Contracts](20-Contracts-and-Schemas.md) | PARITY-10, PROFILE-04 |
| R81 | Male/female presentation uses matching language; either player sex eligible | [Characters](16-Characters-and-UMA-Integration.md) | PARITY-11, profile character/romance gates |
| R82 | Optional romance includes substantial exclusive playable content | [Relationships](10-Relationships-and-Romance.md) | PARITY-11/12, HB-08, FC-11, WS-10 |

## Architecture decisions

| Decision | Recommendation | Rejected default and reason | Revisit trigger |
|---|---|---|---|
| D01 | Standalone runtime authoring is mandatory | Inspector-first tools violate the core workflow | Only an explicit product scope change |
| D02 | Canonical JSON + compiled immutable definitions | ScriptableObject-only authoring ties work to Editor; database adds early complexity | Measured library/collaboration needs |
| D03 | Explicit composition and typed contracts | Global service locator/event-driven mutation hides ownership | Demonstrated integration cost |
| D04 | Bounded cross-owner transactions | Independent event listeners permit partial rewards | Distributed authority requirements |
| D05 | Conventional C# + targeted optimization | Whole-framework ECS before profiling adds tooling burden | Profiling identifies suitable data-parallel work |
| D06 | Ability phase runner owns timing | Clip callbacks alone can miss/duplicate gameplay events | Contract-equivalent alternative proven |
| D07 | Runtime-built Playables adapter | Per-skill Animator editing breaks runtime authoring | P0 fails required quality/performance |
| D08 | Custom runtime graph/timeline controls | Editor GraphView is unavailable in standalone tools | A verified runtime library meets requirements |
| D09 | Offline single-player first | Casual co-op promise hides replication/authority cost | Funded multiplayer product decision |
| D10 | Prepared asset catalogs | Arbitrary runtime native asset import/build is unsupported scope | Verified importer/platform requirement |
| D11 | Relationship stages + dimensions + memory | One approval bar loses intent and character-specific meaning | Narrative playtest evidence |
| D12 | Optional UMA adapter | Hard dependency excludes other avatar pipelines | No expected trigger; preserve contract |
| D13 | Profile-specific combat/world rules | One universal balance model produces incoherent games | Add another documented profile |
| D14 | Pin active content revisions | Hot replacement can reinterpret in-progress quests/actions | Explicit migration/checkpoint support |
| D15 | Durable reaction/objective jobs committed with their cause | In-memory event delivery can lose required work across save | Proven alternative with equivalent delivery/idempotency |
| D16 | Separate input eligibility, accepted token, and action handoff | Buffer duration or animation state alone cannot judge timing | New profile with explicit timing fixtures |
| D17 | Stat consumers declare units/sampling; Aiming owns shot state | A cosmetic wobble widget can misrepresent actual accuracy | New consumer/solver with equivalent contract |
| D18 | Actors and StatusEffects own life/control and effect instances | Distributed health/animation listeners duplicate death and cleanup | Ownership redesign with migration/tests |
| D19 | Natural checkpoint saves; full suspend separately certified | Save-induced cancellation is a combat/reward exploit | Full transient-state restore passes all enabled modules |
| D20 | Encounter run/generation separate from view and LifeId | Streaming or resurrection must not silently reset campaign rewards | Explicit repeatable encounter design |
| D21 | Simulation contact provider independent of visual LOD | Culled skeleton poses can change gameplay hits | Measured equivalent simulation provider |
| D22 | Profile locks campaign identity; creation grants have stable keys | Retrying UI confirmation or switching settings can duplicate/invalidate state | Tested campaign migration |
| D23 | Evidence capability inside Narrative, distinct from truth/knowledge | A notebook entry or stat check should not rewrite world facts | Different narrative ownership model with equivalent contracts |
| D24 | Explicit continuous shield-conversion mode | Naive shield multipliers create/destroy damage on spillover | A tested conserving alternative |
| D25 | Mission orchestration coordinates existing state owners | Separate mission inventory/reward writers drift from campaign state | Proven contract-equivalent adapter |
| D26 | Required provider closure per profile | Optional globally cannot mean missing for the game that needs it | Explicit reduced profile variant with valid routes |
| D27 | Starter slices and full campaigns have separate estimates | Three detailed lore plans do not fund three AAA games | Approved production/content scope |
| D28 | Publishing stages a candidate; activation obeys the campaign lock | Next-activation editing must not silently upgrade saves | Explicit compatible activation/migration |
| D29 | Every enabled feature/field has runtime editing and target-build evidence | A schema or plan is not proof of usable support | Explicit reduced release scope with removed dependencies |
| D30 | Presentation controls character language; romance is optional with substantial gameplay | Follow the project's character convention and preserve deliberate player choice | Explicit user direction and coherent content migration |

## Open decisions with provisional defaults

| Question | Current default | Owner / deadline | Cost of postponement |
|---|---|---|---|
| First reference game emphasis? | Resolved: core engine first, then Hearthbound melee + narrative, per implementation direction | Creative lead maintains scope through M0/G0 | Reopen only with an explicit scope revision; see plan 31 |
| Render pipeline and visual target? | URP reference; adapter boundaries for others | Art/technical leads, P0 | Shader/VFX/lighting divergence |
| Target platforms? | Windows authoring/player; console later | Product lead, P0 | Input, storage, accessibility, memory rework |
| Multiplayer? | Out of initial scope | Product/technical leads before P2 expansion | Authority, saves, scene/romance ownership redesign |
| Mod distribution? | Local data-only packs first | Product/technical leads, P3 | Packaging and platform policy changes |
| Voice/localization production? | English source; localization infrastructure from P1 | Narrative/production, P1 | Re-recording and text-layout rework |
| Character range? | Prepared humanoid fixture; bounded UMA variation | Art/animation leads, P0/P2 | Retarget/contact/cinematic rework |
| Commercial package namespace/license? | Placeholder publisher namespace | Product lead before public package release | Stable identifiers/distribution migration |
| Cloud collaboration? | File/source-control workflow | Product lead, after P3 evidence | Conflict UX changes, backend cost |

These questions do not block writing or using the plan. They must be resolved before the indicated implementation commitments.

## Risk register

| Risk | Likelihood / impact | Early evidence or mitigation | Owner |
|---|---|---|---|
| Runtime authoring expands into a full DCC tool | High / high | Enforce imported-asset boundary; P0 custom-control proof | Tools lead |
| “Configurable” becomes unusable complexity | High / high | Presets, task flows, basic/advanced views, author cohorts | UX/systems leads |
| Animation quality fails across body variation | High / high | Rig matrix, paired scenes, bounded supported ranges | Technical animator |
| Rewards/commitments corrupt on save/load | Medium / critical | Transactions, operation IDs, interruption fixtures | Runtime lead/QA |
| Branching narrative exceeds content budget | High / high | Beat/branch cost reports, reusable roles, scoped slice | Narrative/production |
| Romance reads as approval grinding | Medium / high | Explicit intent, unique memories, authored conflict, friendship parity | Narrative lead |
| Physics construction destabilizes scope | High / high | Separate module/team, caps, early solver fixture | World lead |
| IL2CPP stripping breaks dynamic tools | Medium / high | Early AOT build, explicit codecs/registries/property bags | Tools/runtime leads |
| Content updates invalidate campaigns | High / high | Revision pinning, migration fixtures, compatibility reports | Persistence lead |
| Third-party/Unity API assumptions are wrong | Medium / high | Exact-version player spikes and official source checks | Integration lead |
| UI inaccessible on controller or locale | Medium / high | Focus contract, long-text fixtures, human access testing | UI/QA |
| Performance evidence is unrepresentative | Medium / high | Locked hardware/content fixtures, p95/p99 and long runs | Performance lead |
| Optional modules quietly become mandatory | Medium / medium | Minimal dependency-closure builds and removal tests | Architecture lead |
| Development validates the wrong UMA checkout | Medium / high | Actual installed settings/version record before tests | Integration/QA |
| Timing windows change with render hitch/pause | High / high | Timestamp mapper, boundary and catch-up fixtures | Combat/input lead |
| Procs loop, reroll, double-cast, or evade cooldown | High / high | Root budgets, durable roll/attempt keys, child-commit ICD validation | Runtime/combat lead |
| UI reticle does not describe actual shot | Medium / high | One solver, projection and muzzle-cover fixtures | Combat/UI leads |
| Effects/lifecycle leave blocked actors or duplicate rewards | High / critical | Single owners, source leases, one LifeId defeat, save fixtures | Runtime/QA |
| Save/rest/travel becomes an unintended combat cancel | Medium / high | Natural readiness, command restrictions, coherent retry policy | Persistence/world leads |
| Revision 2 integration exceeds original estimate | High / high | Re-estimate P2 after P0; track required additions explicitly | Production/technical lead |
| Profile ambitions silently triple content scope | High / high | Opening/expanded/campaign ladders and separate content budgets | Production/creative leads |
| Starting grants, crew leveling or mission custody duplicate rewards | Medium / critical | Campaign/entry keys, shared XP ledger and transition failure fixtures | Runtime/persistence leads |
| Tool respec or unavailable provider blocks a critical route | High / high | Protected story grants, provider closure, low-stat/solo/empty-item route tests | World/tools leads |
| Material/airborne behavior changes through menu/save shortcuts | Medium / high | Explicit clocks, support identity, airborne token and recovery contract | Movement/persistence leads |
| Romance threshold cannot be reached through shipped scenes | Medium / high | Unique-memory budget audit plus explicit continuation inventory | Narrative/QA |
| Delivery dependencies are acyclic but editors/providers arrive after their gates | High / high | Runtime/editor handoff matrix in implementation plan; record baseline versus integrated subcases | Runtime/tools/QA leads |
| Partial-profile or mock evidence is mistaken for full release support | Medium / critical | Validation manifests, case-level gate ledger and explicit A–M workflow scope | QA/release lead |
| Expanded L10 promise lacks reachable rewards after a closure outcome | Medium / high | Named nonromantic XP/currency/supply ledger, original-claim deduplication and all-outcome traversal | Systems/narrative leads |

## Coherence audit rules

Before approving a plan revision, check that every mutable state has one owner, every cross-owner mutation has a transaction boundary, every supported content type has a standalone authoring workflow, every persistent state has a codec/migration owner, and every required dependency appears in a manifest. Verify that player explanations use the same rules as gameplay and that numerical examples agree across documents.

Specific invariants: Stormlance's full-charge/Wet/resistance example yields 60; Bridgekeeper's +10 stamina is active while equipped; NPC recognition requires knowledge; quest reward retry is idempotent; romance commitment requires explicit mutual progression; runtime authoring cannot depend on UnityEditor; existing actions pin content revisions; default saves use stable checkpoints.

Revision 2 invariants: Strength 10/30 produces 37/70 in its specified melee fixture; Dexterity 10/30 yields 0.80/0.48-second settle; Crescent's 440 ms input is perfect and cannot hand off before 500 ms; 280/550 ms inputs fail its timing edge; the complete reference chain spends 58 stamina; one multi-collider hit does not multiply proc attempts; no save request cancels recovery; required queued jobs and roll outcomes survive capture; source removal does not reset cooldowns; one life defeat feeds all relevant domains without duplicate credit. [Audit 28](28-Integration-Audit-and-Release-Gates.md) records the reviewed files and release proof obligations.

Record scope changes in the general plan and this register, then update dependent module scenarios. Do not let different module documents silently define different meanings for the same field.

## Revision 5 pause and foundation requirements

| Requirement | Contract/owner | Validation |
|---|---|---|
| R83 — Manual and surprise pause are independent optional features | Core/Combat and runtime settings under [plan 32](32-Optional-Real-Time-Pause-and-Surprise.md) | PAUSE-01/20/23/24 |
| R84 — Pause cannot deadlock its own controls or partially commit gameplay | Core control plane, token ownership and tick fence | PAUSE-02/03/04/05 |
| R85 — Planned orders use normal authority, costs, input and aim semantics | Core adapters plus Actors/Abilities/Items/Movement/Combat | PAUSE-06 through PAUSE-12 |
| R86 — Surprise pause uses legitimate awareness with bounded repeat policy | AI/Perception, Combat episodes, Core trigger acknowledgement | PAUSE-13 through PAUSE-17 |
| R87 — Pause does not imply suspend, free safety or an untested provider | Persistence and pause-aware adapters | PAUSE-18/19/22 |
| R88 — Source plans and execution handoffs agree before the separate project starts | [Foundation review](33-Final-Foundation-Review-and-Project-Handoff.md) | Document traceability plus all selected implementation gates |

New high-impact risks are a frozen gameplay queue preventing Resume, manual physics or async work advancing during pause, unseen-threat information leakage, repeat-trigger loops, stale held-input replay and paused saves waiting without explanation. ENG.29/ENG.30, UI.21/UI.22 and V.27–V.30 name the implementation and proof owners. Missing tested providers, actual expanded reward content, production assets and target-build evidence remain openly pending; they are not waived by this review.
