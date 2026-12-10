# Integration Audit and Release Gates

[Index](README.md) · [General plan](00-General-Plan.md) · [Contracts](20-Contracts-and-Schemas.md) · [Requirements](21-Traceability-Decisions-and-Risks.md)

**Review:** 2026-10-26, design revision 2. **Scope:** all 25 original Markdown files in this ActionRPG plan set, plus the new integration specifications in plans 24–27. This is a documentation and architectural consistency review. No RPG implementation, Unity build, gameplay certification, or measured AAA-quality claim follows from it.

The original plans described most feature families, but several essential connections were only named. The revision gives those connections owners, data, timing, transaction boundaries, runtime authoring workflows, failure behavior, persistence requirements, and acceptance evidence. It also replaces contradictory original wording where adding a supplement would have left two different rules in force.

## Principal gaps and resolutions

| Gap or contradiction | Resolution | Authoritative detail |
|---|---|---|
| “Triggered ability” did not define what a hit means or how it releases a skill | Typed impact outcomes, deduplication, three link operations, explicit costs/channels and target mapping | [24 Combat links](24-Combat-Integration-Procs-and-Combos.md) |
| Combo windows were mentioned without a complete input/execution contract | Timestamped half-open input windows, perfect grades, accepted tokens, hit prerequisites, legal handoffs, complete three-step fixture | [24 Combat links](24-Combat-Integration-Procs-and-Combos.md) |
| Stats changed numbers but behavioral consumers were not defined | Typed bindings with units, sampling, continuity, provenance, Strength damage and Dexterity handling fixtures | [04 Stats](04-Stats-and-Progression.md), [25 Aiming](25-Aiming-and-Stat-Driven-Handling.md) |
| Crosshair effects could diverge from actual accuracy | One authoritative aim/shot solver and a read-only UI Toolkit projection, including muzzle cover | [25 Aiming](25-Aiming-and-Stat-Driven-Handling.md) |
| Required follow-up work relied on in-memory event delivery | Durable reaction/objective jobs prepared with the parent transaction; idempotent later execution | [02 Core](02-Core-Architecture.md), [20 Contracts](20-Contracts-and-Schemas.md) |
| Effect instances and actor death/control had incomplete ownership | StatusEffects owns instances/timers/primers; Actors owns life/action claims; Stats owns numeric projections | [26 Lifecycle](26-Status-Control-and-Actor-Lifecycle.md) |
| Cooldowns attached to slots could reset when rearranged | Stable actor/ability/group or explicit item-instance keys; internal cooldown revalidated at child commit | [05 Abilities](05-Abilities-Skills-and-Spells.md), [24 Combat links](24-Combat-Integration-Procs-and-Combos.md) |
| Trigger limits implied rejection of an already committed parent | Reject uncommitted descendants only; share ancestry and budget across delays and modules | [02 Core](02-Core-Architecture.md), [24 Combat links](24-Combat-Integration-Procs-and-Combos.md) |
| Normal saving canceled/normalized active combat | Wait for natural checkpoint readiness; no save-induced refunds/cancels; full suspend separately certified | [15 Persistence](15-Content-Persistence-and-Mods.md) |
| Visual skeleton culling could change melee collision/root motion | Simulation-rate pose/contact provider independent of render LOD; one motor owns movement | [07 Animation](07-Animation-Audio-and-Presentation.md) |
| Boss phases, reset/respawn and campaign rewards were scattered | Encounter run/generation, complete actor-build pipeline, pressure/phase/reset and reward ownership | [27 Encounters](27-Encounters-Bosses-and-World-Continuity.md) |
| Rest/travel/time skips could bypass combat or silently advance effects | Shared action restrictions, explicit calendar offset and rest effects, staged catch-up, coherent transfers | [27 Encounters](27-Encounters-Bosses-and-World-Continuity.md) |
| Runtime configuration risked exposing disconnected low-level objects | Four guided combat workflows, linked dependency navigation, atomic multi-content undo and causal preview | [13 Authoring](13-Runtime-Authoring-UI.md) |

## Review record for every original file

| Original file | Integration change in revision 2 |
|---|---|
| [README](README.md) | Updated revision, reading paths, and map for all new specifications and this audit |
| [00 General](00-General-Plan.md) | Added required connected combat, typed stat behavior, lifecycle/encounter owners, corrected save policy and slice acceptance |
| [01 Experience](01-Experience-Research-and-Profiles.md) | Added deliberate combo mastery, perceived handling differences, bounded low-stat behavior, and encounter/companion pacing tests |
| [02 Core](02-Core-Architecture.md) | Specified tick/commit ordering, durable jobs, precise input clocks, causal limits, and new state participants |
| [03 Rules](03-Definitions-Rules-and-Effects.md) | Separated pure definitions from live statuses; defined typed consumers, cross-formula validation, and required trigger contribution |
| [04 Stats](04-Stats-and-Progression.md) | Added Strength/handling examples, sampling and haste rules, generic reservation ownership and shortfall resolution |
| [05 Abilities](05-Abilities-Skills-and-Spells.md) | Corrected cooldown identity; added armed release, combo ownership, source/rank rules, legal handoffs and checkpoint behavior |
| [06 Combat](06-Combat-Movement-and-Camera.md) | Added complete outcome identity, actual damage, aim/shot integration, ammo/obstruction and combat-state restrictions |
| [07 Animation](07-Animation-Audio-and-Presentation.md) | Separated gameplay pose sampling from visual culling; synchronized combo, haste, recoil and reaction presentation |
| [08 Items](08-Items-Equipment-and-Economy.md) | Connected movesets/procs/handling/source grants; preserved committed snapshots and cooldowns through swaps |
| [09 AI](09-AI-Companions-and-Factions.md) | Applied common action/aim/timing rules, bounded reaction delay, primer competition, encounter ownership and unique social evidence |
| [10 Relationships](10-Relationships-and-Romance.md) | Integrated witnessed combat memories, anti-farming, scene claims, death/revive, retry and time-skip opportunities |
| [11 Narrative](11-Quests-Dialogue-and-Narrative.md) | Defined outcome-specific objective credit, durable inboxes, proposed-fact validation and scene/action arbitration |
| [12 World](12-World-Exploration-and-Construction.md) | Unified hazard/chemistry damage and ancestry; delegated encounter state; connected traversal, discovery and interactions |
| [13 Authoring](13-Runtime-Authoring-UI.md) | Added hit-link/combo/stat-binding forms, timeline semantics, cross-content transactions and diagnostic workflows |
| [14 Player UI](14-Player-UI-and-Accessibility.md) | Added truthful reticle/action feedback, stat behavior explanations, assistance distinctions and input-generation boundaries |
| [15 Persistence](15-Content-Persistence-and-Mods.md) | Replaced cancellation saves, added job/roll retention, natural readiness, coherent retry and certified suspend requirements |
| [16 Characters](16-Characters-and-UMA-Integration.md) | Separated physical profiles from cosmetic rebuilds; added action-safe rig replacement and life/source identity tests |
| [17 SDK](17-SDK-Packaging-and-Extensions.md) | Added consumer/combat integration extension recipes and codec/claim/source requirements; corrected objective delivery |
| [18 Production](18-Production-Roadmap-and-Validation.md) | Expanded required P0/P2 proofs, combined budgets, adversarial test matrix, author tasks and re-estimation obligation |
| [19 Workflows](19-Worked-Authoring-Scenarios.md) | Corrected melee/fact examples; added complete hit/armed, combo, Strength/Dexterity and boss/continuity workflows H–K |
| [20 Contracts](20-Contracts-and-Schemas.md) | Added shared identities/owners, enriched impact payload, trigger/combo/binding JSON and explicit integration invariants |
| [21 Traceability](21-Traceability-Decisions-and-Risks.md) | Added requirements R46–R60, decisions D15–D21, integration risks and cross-document arithmetic/timing invariants |
| [22 Evidence](22-Sources-Glossary-and-Project-Evidence.md) | Added official input/projection sources, integration glossary and separate revision 2 documentation verification |
| [23 Titles](23-Titles-and-Reputation-Rewards.md) | Connected title skill/proc/handling grants, revocation/source lifetimes and runtime preview to common combat rules |

## One connected runtime path

```mermaid
flowchart TD
    Input[Timestamped player input or AI intent] --> Action[Abilities and Actors: eligibility, claims, costs]
    Stats[Stats: typed parameters and provenance] --> Action
    Stats --> Aim[Aiming: progress, sway, recoil, shot solution]
    Action --> Delivery[Simulation pose, melee sweep or projectile]
    Aim --> Delivery
    Delivery --> Impact[Combat: deduplicated impact and damage pipeline]
    Impact --> Commit[Prepared owner transaction]
    Commit --> Life[Stats, StatusEffects and Actors: resource, status, life]
    Commit --> Jobs[Durable CombatLinks and Narrative jobs]
    Jobs --> Action
    Input --> Combo[Abilities: timed edge and accepted token]
    Impact --> Combo
    Combo --> Action
    Commit --> Views[Read-only UI Toolkit and audiovisual presentation]
    Aim --> Views
    Life --> Encounter[Encounters: phase, defeat, reset and reward scope]
    Encounter --> Story[Quest, social and relationship consequence operations]
```

The diagram describes data flow, not implementation dependencies. Integrations reference capability contracts, while the composition root registers implementations. Gameplay required to complete a transaction is prepared before commit; later actions are durable jobs. UI and animation consume results and submit new intentions without owning authoritative outcomes.

## Configuration completion contract

A module is not fully configurable merely because its fields can be serialized. Every shipped parameter must have a usable runtime UI Toolkit control, a sensible preset, type/unit/range validation, help, provenance, an apply policy, dependency search, undo/redo, save/reopen, and a preview that uses actual runtime rules. Specialized graphs and timelines need a list/form route for normal work and keyboard use. Required primitives/widgets/codecs must already exist in the build; a new kind of behavior remains an SDK implementation task.

Every gameplay content type additionally declares source/grant lifetime, target context, resource cost, action claims, clock, mutation owner, commit point, idempotency, cancellation/failure, save/migration, and causal budget where relevant. A field that is inapplicable is explicitly marked so; a missing policy cannot silently take a different meaning in another module. Effective-value reports distinguish authored configuration from live stats, conditional modifiers, assistance settings, and cosmetic UI choices.

The standard novice path is template → small form → validate → preview → explain → save/publish. Advanced data is available progressively, and source IDs/registry names are diagnostic details rather than mandatory designer inputs. The runtime tools must let a designer move directly from an unexpected result to the responsible field. An author should not have to understand a transaction coordinator to fix a spell's resource cost.

## Release proof gates

| Gate | Required observable evidence | Primary acceptance owners |
|---|---|---|
| Connected hits | One eligible hit activates one configured child; an armed activation releases once; filtered outcomes do not qualify | LINK, ABL, COM |
| Deliberate combos | Three animated steps; correct boundary/perfect grading; clear misses; legal defense escape; no free cancel | COMBO, ANI, EXP |
| Stats affect play | Strength changes actual damage; Dexterity changes actual settling/sway and the visible reticle | STAT, AIM, UI |
| Consistent control/life | Overlapping effects clean up independently; conflicting actions cannot both claim channels; one defeat per life | STATUS, LIFE |
| Coherent world/campaign | Boss phase/reset/retry, rewards, quests, memories, rest/travel and discovery retain declared meanings | ENCOUNTER, WORLD, NAR, REL |
| Reliable persistence | No save-induced cancellation or rerolls; required pending work survives capture; unsupported suspend rejected before write | SAVE, LINK, COMBO |
| Usable runtime configuration | Workflows A–L run with Editor closed using templates/forms, undo, reopen, publication and explicit candidate activation | UX, SDK, TITLE, ITEM, PARITY |
| Production quality | Combined performance captures, supported rig/platform matrix, readable telegraphs, controller/localization/accessibility and human playtests | Production plan and all affected owners |

The [production matrix](18-Production-Roadmap-and-Validation.md) defines boundary/hitch/failure dimensions. The [requirements map](21-Traceability-Decisions-and-Risks.md) links individual acceptance IDs. A pass record includes the actual checkout and Unity/UMA versions, build/backend, content/package lock, fixture, input history/seed, observations, and failures. Plan prose, screenshots, or a successful standalone arithmetic calculation do not replace these records.

## Remaining implementation decisions and honest limits

There are no intended unnamed owners or optional placeholders for the required hit-link, combo, Strength, or Dexterity behaviors after this revision. Their algorithms, semantics, runtime forms, and proof obligations are specified. Exact C# APIs, final schemas/codecs, motion/contact provider, UI control implementation, content balance, and measured capacities remain implementation work governed by those contracts.

P0 must choose and prove the simulation pose provider, timestamp mapping through Unity's update loop, runtime controls/projection, AOT registration, and persistence barriers. Product owners still choose supported platforms, physical character range, render profile, and final assets. Co-op, general construction physics, advanced traversal/life systems, and full arbitrary-state suspend remain explicitly bounded or separately gated as documented; they cannot be advertised as delivered through the existence of an interface.

This review closes the identified plan-level integration gaps; it cannot establish that an unimplemented engine has no defects or that its combat is fun. The AAA target is enforced by the named quality gates and evidence, with required action integration kept in the core slice. New findings must update both the owning module and shared contracts/workflows, preserving one meaning for each policy.

## Revision 3 addendum: detailed starting profiles

The [profile library](Profiles/README.md) adds seven documents per game, covering lore, backgrounds, exact stats/progression, actions/equipment, quests/romance, UI/runtime forms and opening content/validation. The original review above remains the revision 2 record. Profile design exposed further shared gaps, resolved in [plan 29](29-Starting-Profiles-and-Campaign-Contracts.md) and the affected parent modules:

| New finding | Shared resolution | Validation |
|---|---|---|
| Profile switches/creation retries could reinterpret or duplicate a campaign | Campaign/profile lock and stable creation-grant keys | PROFILE-01/02 |
| Backgrounds, talent budgets, mandatory tools and inactive companions lacked one complete contract | Point/XP validation, shared track reconciliation, protected story grants, separate loadout groups | PROFILE-03/08/11 |
| A named counter/passive/primer could have no usable producer, consumer or control | Grant-to-action/effect/query/service closure, explicit defense/scan inputs and bounded reaction results | PROFILE-03/10 |
| Investigations and notebooks could confuse observations with truth | Narrative Evidence capability, player interpretation and Social knowledge separation | PROFILE-04 |
| Amplified shield damage had ambiguous health spillover | Conserved continuous incoming budget with explicit typed conversion and distinct resource losses | PROFILE-05 |
| Mission transitions could lose actors/items or pay rewards twice | Narrative Mission coordinator over existing state owners, durable custody/reward process | PROFILE-06 |
| Cover and traversal were optional concepts but necessary to particular starting games | Concrete required provider closure, occupancy/motion/support claims and missing-provider export failure | PROFILE-07/08 |
| Pause/respec/save could reset airborne tools or bypass route costs | Airborne episode identity, real grounding, reached recovery anchors and safe overlay application | PROFILE-09 |
| Screen/control descriptions were too general for distinct profiles | HUD hierarchies, responsive panels, query/privacy ownership and explicit chord consumption | PROFILE-10 |
| A campaign pitch could be mistaken for delivered/funded AAA content | Opening/expanded/campaign scope ladders and profile-specific evidence gates | PROFILE-11/12 |

Related requirements are R61–R70. The profile acceptance suites supplement the shared 210 revision 2 specifications; documentation calculations and link checks do not mark them passed. No Unity assets or runtime engine code were implemented as part of these profile plans.

## Revision 4: profile-to-framework conformance review

All three profile folders were checked against the main plans. [Plan 30](30-Profile-Conformance-and-Runtime-Configuration.md) and the new per-profile coverage files give each feature a runtime owner, editing path, defaults and proof obligations. This is a plan-level reconciliation; no implementation gate is marked passed.

| Gap or contradiction | Resolution and affected contracts |
|---|---|
| Publication changed the next cast despite a campaign content lock | Publishing stages a candidate; explicit preview/campaign activation selects it. Rules, Abilities, Content and ABL-06 now agree |
| A generic promise of runtime configurability did not enumerate every leaf feature/control | ProfileFeatureManifest requires every action, talent, item, quest and field to resolve provider, runtime control, execution, assets, codec and fixture; three coverage maps expose the editing paths |
| A type name or UI mockup could be mistaken for implemented support | Separate specified, installed, configured, preview-validated and target-build-verified states; missing mandatory providers/controls block scope export |
| Journal/codex/evidence ownership conflicted between Narrative and World | Narrative owns notebook/codex/interpretations; World owns spatial discovery/pins; Social owns learned claims; AI owns tactical perception |
| Weapon reload/squad/HUD descriptions could imply separate ammo stores | Items owns magazines and reserves; Abilities holds reservation handles and Combat/HUD query the same ledger |
| Finite protective spells lacked common allocation and refill semantics | StatusEffects-owned capacity before personal shields, explicit conversion/order/stack cap/lifetime and no capacity refill on view/radius reentry |
| Crouch talents had no crouch input; targeting/tool chords were incomplete | Added stance/walk/lock/cycle paths, clarified consumed versus unchorded tool release and required complete input-to-action closure |
| Juno was described as having two power slots but only one named power | Explicit Thermal Marker/Shield Pulse signature grants; treatment/revive remains universal; companion recommendation budgets and supply paths are defined |
| Frontier reached the controller before affording the L3 chain | Route reward 225, controller reward 150; total stays 750 and the pre-controller total becomes 375 |
| Wildsong access XP could be awarded only after the encounter that should teach its chain | Safe outer access pays 120 after the 80 route milestone, reaching L3 before guardian/inner control; no second danger XP |
| Hearthbound could imply a mandatory fight before a full chain was affordable | Explicit safe alternate passage can award access XP before guardian resolution, without marking the unsafe bridge repaired |
| A steady glide calculation was conflated with deployment/jump physics | Fully deployed 30 m/10 s/60 m fixture separated from actual 12-tick deployment and tutorial clearance tests |
| Some profile effects lacked bounded defaults/consumers | Defined firearm delivery/range, burst cadence, recharge disruption, tool poise/push/tether, aura cost list, companion target ranges, material exposure and common control inheritance |
| Shared friendship utility was named but not a grant | Defined recipe/report/discount/schematic sources and nonromantic alternatives; no duplicate unlocks or essential romantic gate |
| Character language and romance scope did not reflect the user's direction | Male/he/him and female/she/her presentation, either player sex eligible, explicit opt-in; five playable quests and two activities per completed romance, with separate production budget |

The review covered main plans 00–29 and the original 21 profile documents plus their library index. Main ownership/conformance updates affect 00, 01, 03–21 as applicable, 26–29 and new 30. Plans 02, 23–25 retain their existing core/title/link/aim semantics and are checked through the new manifest and profile cases. Plan 22 records structural/arithmetic evidence separately. Each profile now has eight linked documents; its 07 coverage map supplements the authoritative numeric/story catalogs rather than duplicating their values.

Required new evidence is PARITY-01 through PARITY-12, mapped by R71–R82. Perform editor-closed round trips for every editable field, module-spanning player workflows, target-build provider/asset validation and the full existing quality gates. The romance gameplay inventory contains 30 quest entries and 12 first-play activities across six candidates, including the previously planned continuing beats; those counts are production obligations, not implemented content or additional measured playtime.

## Implementation review follow-through

The [implementation review](Implementation/04-Implementation-Review-and-Dependency-Coverage.md) reconciles plan 31 and its backlogs with these module contracts. It fixes early dependency/editor handoffs, staged gate claims, appearance/localization/save/mod/testing deliverables, real-domain migration timing and legal checkpoint fixtures. Hearthbound now explicitly provides the early inspection scene/role required for Mara's existing threshold and requires an actual nonromantic reward ledger for expanded L10 progression, including closure outcomes. The review changes delivery obligations and supporting content paths, not combat balance or the existing 278 acceptance specifications. No runtime gate is marked passed.

## Revision 5 final foundation and optional pause

[Plan 32](32-Optional-Real-Time-Pause-and-Surprise.md) adds optional real time with pause and surprise auto-pause, with 24 PAUSE acceptance specifications. [Plan 33](33-Final-Foundation-Review-and-Project-Handoff.md) is the current reconciliation record. The earlier reviews above are historical; current normative workflow coverage is A–M and the domain acceptance catalog contains 302 specifications.

Main systems now explicitly consume the reviewed implementation handoffs: World identity before actor binding, actual Titles before their fixture, source-grant reconciliation, M1 build evidence, runtime forms with each domain, independently stored settings, package/save recovery and real preview drivers. Pause adds a responsive control plane, coherent clock/provider freeze, bounded order adapters, authorized awareness, episode suppression, truthful UI and capture semantics. All three profiles describe supported on/off settings and their actual provider-specific tests. No implementation, package, asset or scene work is started in this repository.
