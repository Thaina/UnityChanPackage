# Implementation Review and Dependency Coverage

[Execution plan](../31-Phased-Implementation-Plan.md) · [Core/tools backlog](01-Core-and-Runtime-Authoring-Backlog.md) · [Hearthbound backlog](02-Hearthbound-Delivery-Backlog.md) · [Validation gates](03-Validation-and-Release-Evidence.md)

**Review revision 2 — 2026-10-26.** The implementation plans were reconciled against the main ActionRPG contracts and Hearthbound's eight profile documents. The findings below are resolved in the plan and owning catalogs; runtime implementation, asset production, observed usability and measured quality remain unverified.

## Findings and resolutions

| Finding | Plan correction | Required implementation evidence |
|---|---|---|
| Character/motion work preceded World-owned persistent entities and region/query contracts | ENG.22 supplies World identity in M2 and spatial/provider handoffs in M3 before ENG.11; HBW.02 expands the same owner | V.23 restores entity identity before actor/view binding, including unload and stale completion |
| M3 title fixtures had no actual Titles implementation until M5 | ENG.24 supplies earned/equipped/displayed state and source effects in M3; HBW.05 adds recognition | V.08 distinguishes stat grant, recognition and equip/revoke without refill |
| Equipment, talents, statuses, titles and procs lacked a named shared integration delivery | ENG.23 registers source-grant planners and load reconciliation while retaining the original state owners | V.23 injects failure, source removal and reload; no duplicate source or private-field mutation |
| G1 demanded standalone/AOT build proof while build work started in M2 | ENG.20 now has an M1 build baseline and M2 distribution handoff | G1 artifact/assembly/registration evidence; later packaging cannot be retroactively assumed |
| Early stat/status/World/action milestones had only later editor tasks | UI.07/UI.09/UI.11 begin in M2; UI.08 action tables and UI.16 appearance begin in M3; full combat tools arrive M4 | Gate handoff matrix requires an actual UI Toolkit editor alongside each enabled baseline |
| Runtime curves/rules were described without a clear editing deliverable | UI.02 explicitly implements typed builders and curve controls with numeric/list alternatives | V.03 edits every registered field type and repairs invalid units/context/cycles without mandatory source text |
| Character/UMA and audiovisual configuration had no complete task owner | ENG.25 provides optional UMA implementation; UI.16 covers appearance/physical bounds and prepared rig/clip/cue/audio/scene settings | V.25, supported rig matrix and separate UMA companions |
| Localization was a formatting requirement without a service/editor implementation; settings had no explicit independent storage | ENG.26 and UI.17 provide table adapter, arguments/fallback/fonts and versioned user settings/layout/input recovery | V.24 locale and corrupt/reset/migration cases preserve campaign/draft state |
| Patch conflicts, Save Browser and recovery were conflated with generic draft merge | ENG.27/UI.18 separate content patches, publication/activation, save compatibility and recovery-copy flows | V.24 plus V.20; conflicting base hashes cannot silently win by load order |
| Map, vendor/craft/rest/travel, codex and notification history were implicit in generic HUD work | UI.19 assigns query owners, presentation templates and controller/list interactions | V.18 checks full player screens and known-data/quote/readiness behavior |
| Testing relied on unspecified developer tooling despite runtime-authoring promises | ENG.28/UI.20 deliver isolated real-runtime previews, fixture editing, replay and evidence export | No diagnostic grants or imported-save changes leak into normal campaigns |
| M4 guardian/material/rest proof depended on a World task described as complete only in M5 | HBW.02 has an explicit M4 executable arena/interaction/material/rest handoff; World remains rest/travel coordinator | V.14/V.15 prove the baseline before G4, then world continuity at G5 |
| G5 claimed full companion/relationship requirements that mature in M6 | G5 now records exact HB-06/HB-09 subcases and M5 party baseline; full interpretation/companion behavior closes G6 | Case-level coverage records pending cases rather than a green parent acceptance ID |
| Early partial-module builds could pretend to publish a full profile with mandatory providers absent | G0–G5 use validation manifests; complete profile.hearthbound first passes G6 | Full-profile export rejects missing provider; a valid reduced fixture does not bypass this test |
| All A–L workflows could be claimed by a Hearthbound-only release | Explicit workflow ledger: G is M10; E/L distinguish isolated lifecycle proof, opening, expanded and all-profile content | G9 claims exactly its selected scope; future profiles and arcs remain unpassed |
| Save corpus implied snapshots of arbitrary downed/action states | Legal checkpoint files are separate from transient reproduction recipes | V.06 and action/save cases cannot manufacture unsupported full suspend |
| Save migration was too late and omitted the existing compatibility window | HBW.15/V.20 stage a real-domain migration at M5; M8 expands it; preserve previous two shipped major formats and safe optional-chunk rules | Staged migration validates cross-owner references, retained original save and explicit recovery path |
| L10 content promise had no requirement to supply actual reachable XP sources | HBW.14 and the profile stats catalog require a nonromantic quest/reward ledger: 2,250 beyond successful opening, 2,500 beyond typical 200-XP closure | V.26 traverses real milestone IDs and alternatives; no debug/migration XP or repeated old rewards |
| Early Mara eligibility could depend on a later inspection preview | Opening independent-inspector role/scene now fulfills the unique promise and known-report path; later return remains separate | Real opening path earns Trust 35 without an authored time jump; later inspection cannot repeat the memory |
| Expanded inventory could double-count continuing scenes as additional content | The profile manifest explicitly counts five quests per candidate including two continuing quests, plus two activities each | Ten quests/four activities total for Hearthbound; optional currency/zero-XP rules retained |

No numerical combat balance, attribute formula, timing interval, main-quest XP total or romance reward amount was changed by this review. New content constraints make existing promises testable. The expanded reward ledger is an implementation content deliverable that must be populated before its lock; this document does not claim those quests already exist.

## Module-to-runtime-configuration matrix

Every row inherits typed fields, provenance, bounds, reference search, undo/redo, save/reopen, validation and a real-runtime preview. A grouped row does not excuse missing leaf definitions or fields.

| Source module/contract | Runtime implementation work | Runtime UI Toolkit route / contribution | Earliest complete selected handoff |
|---|---|---|---|
| [Core](../02-Core-Architecture.md) | ENG.01/ENG.02; campaign creation integration ENG.05 | Project → Profiles/Capabilities/Runtime; UI.01/UI.02/UI.06; Testing → Trace via UI.20 | G2 foundation; G3 real creation |
| [Rules](../03-Definitions-Rules-and-Effects.md) | ENG.03/ENG.04 | Typed formula/condition/effect/curve builders in UI.02; units/provenance in UI.07 | G2 |
| [Stats/progression](../04-Stats-and-Progression.md) | ENG.08/ENG.23; HBW.14 content ledger | Characters → Stats/Progression; UI.07, runtime fixture UI.20 | G2 baseline; G3 builds; G8 expanded reachability |
| [Actors/statuses](../26-Status-Control-and-Actor-Lifecycle.md) | ENG.07/ENG.09/ENG.23 | Combat → Statuses/Defense, shared contextual entry; UI.09/UI.08 | G2 baseline; G4 action/life integration |
| [Abilities](../05-Abilities-Skills-and-Spells.md) | ENG.12 | Combat → Abilities/Movesets; UI.08 action tables then timeline | G3 runner/forms; G4 complete actions |
| [Combat/movement/camera](../06-Combat-Movement-and-Camera.md) | ENG.11/ENG.13 | Combat → Defense/Movement/Camera; UI.08/UI.11/UI.14 and schema forms | G3 motion; G4 adjudication |
| [Linked skills/combos](../24-Combat-Integration-Procs-and-Combos.md) | ENG.15/ENG.16 | When this hits / combo timeline/list; UI.08/UI.09 | G4 |
| [Stat-driven aiming](../25-Aiming-and-Stat-Driven-Handling.md) | ENG.14 | Combat → Aiming; UI.10, actual reticle UI.14 | G4; G3 calculation alone not proof |
| [Items/economy](../08-Items-Equipment-and-Economy.md) | ENG.10; HBW.05 | Items → Equipment/Loot/Recipes/Vendors; UI.07/UI.12; player services UI.19 | G3 equipment; G5 services |
| [Titles](../23-Titles-and-Reputation-Rewards.md) | ENG.24; HBW.05 | Characters → Titles; UI.07; predicates/recognition UI.12 | G3 source state; G5 social effect |
| [World](../12-World-Exploration-and-Construction.md) | ENG.22; HBW.01/HBW.02 | World → Regions/Interactions/Travel & Rest; UI.11; player map UI.19 | G2 records; G3 spatial; G4 arena; G5 world |
| [Encounters](../27-Encounters-Bosses-and-World-Continuity.md) | ENG.18 | World → Encounters; UI.11; real pressure/reset fixtures UI.20 | G4 |
| [AI/party/social](../09-AI-Companions-and-Factions.md) | ENG.17; HBW.05/HBW.07 | AI archetype/perception/schedule UI.11; Story → Factions/Companions UI.12/UI.13 | G4 enemy; G5 baseline; G6 complete companion |
| [Narrative/evidence](../11-Quests-Dialogue-and-Narrative.md) | HBW.04/HBW.06 | Story → Quests/Evidence/World Bible/Scenes; UI.12; known journal/codex UI.19 | G5 mechanics; G6 full opening |
| [Relationships](../10-Relationships-and-Romance.md) | HBW.08/HBW.13 | Story → Relationships; UI.13; scene mappings UI.16 | G6 early/lifecycle; G8 full arcs |
| [Animation/audio](../07-Animation-Audio-and-Presentation.md) | ENG.21 | Combat → Presentation / Story → Scenes; UI.16 plus UI.08 timeline | G4 actions; G5 scenes |
| [Characters/UMA](../16-Characters-and-UMA-Integration.md) | ENG.11; ENG.25 if selected | Characters → Avatar Profiles; UI.16 and creation UI.07 | G3 prepared; G4 UMA; G9 support |
| [Player UI/access/localization](../14-Player-UI-and-Accessibility.md) | ENG.26; domain presenters | Interface → Screens/Input/Localization/Settings; UI.14/UI.17/UI.19 | G2 locale; G3 base; G6 full screens |
| [Content/saves/mods](../15-Content-Persistence-and-Mods.md) | ENG.05/ENG.06/ENG.27 | Packages/Save Browser/Conflict & Migration; UI.05/UI.18 | G2 foundation; G5 real migration/patch; G9 compatibility |
| [Runtime authoring](../13-Runtime-Authoring-UI.md) | UI.01–UI.20; ENG.28 | Shared shell, every domain form, Testing → Fixtures/Replay | With each domain, never deferred en masse |
| [SDK/packaging](../17-SDK-Packaging-and-Extensions.md) | ENG.04/ENG.19/ENG.20 | Registered controls/help, Project capability report, Packages companions; UI.06/UI.18 | G1 build; G2 extension baseline; G9 qualification |
| [Profiles/conformance](../30-Profile-Conformance-and-Runtime-Configuration.md) | ENG.05/ENG.23; all selected owners | Project → Profiles → Coverage; UI.06 plus per-profile owner editors | G6 opening; G8 expanded; other profiles M10 |

Required fields for a newly registered provider must join the runtime form registry in the same work package. A custom widget may need native code; an instance using its supported fields must not require source editing. UI authority is enforced by command validation, not by hiding an authoring tab. Retail bindings cannot request hidden narrative state or author-only mutations.

## Dependency and ownership rules after review

Persistent entity identity is registered before binding actors. Actor LifeId changes only through its life protocol, not region streaming or avatar rebuild. Stats/resources, Items/custody, StatusEffects instances/protection, Abilities activations, Combat adjudication, CombatLinks jobs, World spatial state, Narrative evidence, Social knowledge and Relationships memories keep their existing owners.

World coordinates rest/travel over owner readiness and prepared operations. Items owns fees, stock and item claims; Encounters supplies safe-state restrictions; AI schedules and Narrative opportunities advance through the declared calendar transition. A UI button, vendor or encounter cannot independently heal actors or skip time.

Core coordinates campaign creation using registered domain grant planners. Source reconciliation is a host integration concern over owner-held source/entry keys. It is not a new central health, inventory or relationship database. Load restores owners non-running, reconciles grants, binds views and only then admits commands/subscriptions.

The explicit predecessor graph and the staged handoff matrix both require review. Broad work-package references can be acyclic while still delivering a required editor too late. The revised documents therefore state first executable/editor handoffs and separately record later cases; retrospective aggregate pass claims are disallowed.

## Scope and estimate consequences

These fixes expose work already required by the product contract. Re-estimate World foundations, source integration, Titles, UMA, localization/preferences, package/save tooling, previews and additional runtime controls rather than assuming the original blocks absorb them automatically. Count one person's capacity once across engineering, UI and integration tasks.

The early inspection needs a prepared role/scene/evidence path and shared-utility grant. It is not a new romance quest added to the ten-quest expanded inventory. The expanded XP ledger needs actual authored nonromantic content and closure alternatives; no arithmetic assertion can replace those quests.

The full optional romance inventory and user presentation convention remain unchanged. Friendship/essential-system access is preserved when romance is declined. Runtime configuration remains mandatory for all enabled fields; source art, baking, compiled provider code and new native controls remain the declared preparation/SDK boundary.

## Validation status

Document checks validate references, work-package dependencies, handoff coverage and numerical examples. All engine, UI, asset, save, performance, accessibility and playtest gates remain planned. The evidence record in plan 22 contains the actual document-check results and project/version observations; it does not certify runtime support or AAA quality.

## Revision 3 follow-through: optional pause and source-plan reconciliation

The revision 2 findings above remain the baseline review record. [Plan 33](../33-Final-Foundation-Review-and-Project-Handoff.md) records the final source-system reconciliation; [plan 32](../32-Optional-Real-Time-Pause-and-Surprise.md) adds optional manual/surprise pause and its clock/order/save contracts. The current core backlog extends to ENG.30 and UI.22; runtime authoring coverage is UI.01–UI.22, with V.27–V.30 and workflow M providing added evidence. The former 22-row matrix is extended by the pause/control/perception/order contributions in those plans.

The pause foundation belongs to M1–M2, real action integration to M4 and party/story integration to M5–M6. Main World/Titles delivery summaries now match the earlier corrected backlogs. This remains a planning review for a separate future project, not a claim of complete providers, authored expanded rewards, measured usability or AAA certification.
