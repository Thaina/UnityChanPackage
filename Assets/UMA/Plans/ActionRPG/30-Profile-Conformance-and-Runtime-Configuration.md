# Profile Conformance and Runtime Configuration

[Index](README.md) · [Campaign contracts](29-Starting-Profiles-and-Campaign-Contracts.md) · [Profile library](Profiles/README.md)

**Revision 4 — 2026-10-26.** This review reconciles all three profile specifications with the main module plans. It defines the missing support and editing contracts; it does not claim those capabilities have been implemented. A feature is production supported only after its target build passes the linked evidence gates.

## Complete feature closure

Every shipped profile has a `ProfileFeatureManifest` compiled from its content inventory. Its entries cover all creation/background options, attributes/derived values, talents and grants, actions, weapon variants, defenses, statuses, interactions, item/recipe/service types, companion policies, quests/evidence/scenes, relationships, titles, world/navigation providers, UI widgets and input contexts. Opening, expanded pack and proposed campaign are separate release scopes. Definitions for a later scope may be included in an authoring fixture, but cannot masquerade as ordinary opening grants.

Each feature entry references these required records:

| Contract | Required information | Owning module |
|---|---|---|
| Identity and scope | Stable feature ID, profile namespace, release scope, content IDs, prerequisites and optional/off status | Content/Profile |
| Runtime implementation | Registered primitive/query/provider IDs, version ranges and supported build targets | Domain and SDK |
| Configuration | Typed definition/field descriptors, units, bounds, defaults, inherited provenance, apply policy and migrations | Domain and Rules |
| Runtime editing | Screen/form ID, searchable route, supported controls, help, error focus target, undo/redo and bulk behavior | Authoring contribution |
| Execution | Actor/input/AI or interaction entry point, source grants, claims, costs, target/lifetime and cancellation | Domain owners |
| Presentation | Compatible rig/clip/socket/cue references and approved fallback, localized player explanation | Presentation/Characters/UI |
| Persistence | Owner chunks, cross-owner references, safe checkpoint policy and optional suspend support | Domain/Persistence |
| Verification | Fixture IDs, negative/boundary cases, build/version evidence and unresolved gates | Validation/Production |

Each leaf talent and action is its own manifest entry, even when its form is shared with twenty others. The three configuration maps are navigable design indexes, not permission to validate only one representative ability. Export traverses every enabled entry and its references; an uneditable field, missing input, absent consumer, unresolved required asset or unregistered runtime type blocks the selected scope. A missing optional feature is explicitly disabled and removed from routes/grants; merely hiding its screen is insufficient.

Distinguish a capability omitted from the build from a supported player option currently switched off. All three starter profiles ship optional manual/surprise pause support under [plan 32](32-Optional-Real-Time-Pause-and-Surprise.md), so their providers, editable fields and toggle paths still need verification when defaults are off. The manifest enumerates every advertised on/off combination. A minimal product that omits the providers reports the options unavailable and cannot claim full starter-profile support. No toggle may bypass a missing provider or a topology restriction.

The maps are [Hearthbound](Profiles/Hearthbound/07-Runtime-Configuration-and-Coverage.md), [Frontier Company](Profiles/FrontierCompany/07-Runtime-Configuration-and-Coverage.md), and [Wildsong](Profiles/Wildsong/07-Runtime-Configuration-and-Coverage.md). New features must update the owning definition, profile inventory and coverage entry together. Count resolved entries, not prose mentions of a capability.

## What runtime configuration means

The standalone authoring application and an authorized in-game authoring workspace use UI Toolkit over the same typed commands, drafts and validators. A retail player's ordinary screens expose approved character choices, loadouts and settings; they do not acquire arbitrary author privileges by opening a console. Authoring may edit all supported profile fields, while the player uses the game's progression/respec/interaction commands. Both run outside Unity Editor. A shipping build may omit the authoring workspace without removing the standalone product's configuration support.

Use registered runtime control factories for typed scalar fields, enums, flags, references, stable-ID lists, curves, conditions, effects and localization. Field metadata must provide a usable control and explanation, not just a serializer. Timelines, graphs, spatial gizmos and layout composition have list/numeric alternatives. Source-control conflict resolution, reopen, import/export, capability diagnostics and migration previews are also runtime screens. Raw JSON editing is an optional expert view and never the only repair path.

Source art, terrain preparation, clip production, navmesh/lighting baking, shader compilation, new native providers and new UI control code remain the declared asset/SDK boundary. Configuring prepared clips, animation phase mappings, semantic sockets, cover anchors, approved navigation links, world placements, weather/material rules, scene shots, widgets and style tokens is runtime work. Changing a supported skill must not require an Animator state or a per-quest MonoBehaviour. A new provider can require an application rebuild; changing its registered data must not.

Capability display distinguishes **Specified**, **Installed**, **Configured**, **Validated in preview**, and **Verified in target build**. A design document supplies only the first state. Missing required providers remain visible in Project → Profiles → Validation with the missing dependency and corrective action, even if their editing contribution is unavailable. Do not show a green production-support badge based on a successful schema parse.

## Publication, activation and campaign locks

Publishing produces an immutable candidate generation; it does not by itself change an active campaign. Installing/staging assets likewise does not select them for a save. The campaign retains its recorded profile/content lock until an explicit compatible activation or tested migration succeeds. Changing to Hearthbound from Wildsong requires a new campaign or a deliberately supported conversion, never a settings toggle.

An isolated preview may explicitly activate a compatible candidate while running. In that preview, an ability change affects the next activation after candidate activation; the current action and its pending children retain their pinned generation. A player campaign update uses its declared safe checkpoint/migration flow and records the new content lock. Failed validation or activation preserves the prior campaign and assets. Cosmetic preferences and permitted difficulty/accessibility overrides are separately owned session/user configuration; they are not an implicit replacement of profile definitions.

| Change class | Runtime form behavior | Apply/persistence contract |
|---|---|---|
| Author text, theme, layout and localized display | Preview immediately in the disposable view; preserve dirty drafts | `presentation-immediate` where no gameplay meaning changes; published content still requires selection/activation |
| Action numbers, timing, target policy, cue mappings | Show current versus candidate and an isolated replay | `next-activation` after approved generation activation; pending actions remain pinned |
| Stat formulas, build allocations, resource maximum rules | Show clamp/reservation consequences and affected grants | `paused-recompute` at an eligible barrier; preserve current amount under the selected policy |
| Quest/romance structure, grant ledger, mission custody, traversal state schema | Show affected running instances and compatibility | `next-session` or explicit checkpoint migration; no unsupported live reinterpretation |
| Primitive/control/provider code or new prepared asset build | Show missing build/provider and dependency closure | `rebuild-required`; selecting another already prepared compatible asset is data configuration |

These are the existing field apply policies, not new synonyms. A multi-definition edit uses the most restrictive compatible policy and a coherent activation plan. Pause alone does not make an airborne actor or half-committed mission safe. Player difficulty applies at the declared safe boundary without healing, resetting cooldowns or erasing traversal tokens.

## Ownership corrections

Narrative owns authored truth, quests, evidence/notebook records, interpretations, codex unlock entries, player theory notes and disclosure operations. Social owns who learned an observation/report and persistent faction/crime knowledge. AI owns transient tactical perception/confidence. World owns discovered places/routes, physical route state, fog and spatial map pins. A journal link to a location references World; it is not another World-owned evidence record. Sharing knowledge prepares the participating owners together.

Items owns all loose ammunition, magazines, consumable stacks, capacity reservations and custody. Abilities owns reload/burst activations and their reservation handles; Combat reads an authoritative weapon snapshot and commits spend/impact through the owners. One ammo ledger supplies inventory, reload, squad orders, save and HUD. Zero mass does not mean unlimited quantity. Fractional resource costs remain valid even in a whole-damage profile: damage rounding is not automatic stamina/mana quantization.

Combat owns incoming damage budgets and poise accumulation. StatusEffects owns finite protection layers and control instances. Stats owns persistent personal shield resources. A protection layer has remaining capacity, compatible damage types, conversion, priority, stacking/replacement, duration and removal policy. Default starter protection layers absorb eligible post-mitigation damage before personal field shields, conversion 1, oldest application then stable source ID within priority. Reapplying the same source replaces only its own remaining capacity once, paid through the normal action; independent sources are bounded by the configured stack cap. The starter cap is four simultaneous protection layers per actor. Temporary protection does not silently refill a personal shield or create a second hit.

Every timed effect selects its clock and refresh rule. A World exposure can maintain Wet without allocating a new effect instance every physics callback. Exposure refresh preserves the existing pulse schedule and ancestry; cooling/extinguishing and source removal are explicit operations. Pooling or region unload does not reset material state, fire damage or reaction budgets.

Finite protection defaults apply once to the recipients selected at cast commit. Their lease key includes source activation and recipient LifeId. Rebinding a visual, reopening a UI or leaving/reentering a displayed radius cannot restore spent capacity. A continuous protective aura is a separate explicitly configured variant with tested admission/refill limits; the starter Hearth Aegis/Brace/Bracing Stake/Bulwark definitions do not silently become that variant.

## Starting defaults and complete action paths

Each profile resolves common fields that earlier catalogs left implicit: crouch/perception, attack mode and range, ordinary interaction reach, attack/control profiles, camera defaults, item capacity and services. Those values are editable definitions with documented inheritance in the profile coverage files. No hidden engine constants may decide an advertised build's behavior.

Companion templates use the same campaign XP budget, two attribute points per level and the profile's starting/earned talent points. Source-granted signature powers are separate from purchased nodes. Ordered auto-build recommendations spend only affordable eligible nodes; unspendable points stay visible and unspent. Respec can switch to manual allocation without reissuing signature powers or inventory. Auto-build never buys a node twice, bypasses its level gate or equips an action into a nonexistent slot. Skill/weapon incompatibility has a usable fallback, such as ordinary melee, retreat or a supply order.

Opening training must make promised mechanics accessible at an honest point in progression. The regular level-one player is not the all-skills diagnostic fixture. Frontier's route milestone now reaches L3 before the controller fight while preserving its 750-XP total; Wildsong separates access from guardian resolution so its 200-XP L3 threshold precedes the encounter. Hearthbound explicitly permits safe temporary access before guardian resolution. Each lets a player choose the four-point three-step chain before the principal fight without making that build mandatory. Advanced armed/proc demonstrations remain clearly labeled fixtures or later unlocks where specified.

## Physical and temporal edge cases

Wildsong's 30 m / 10 s / 60 m glide calculation begins in fully deployed, steady glide with zero wind, at 30 m above the landing plane. It excludes deployment latency, jumping and Leaf Lift. Actual tutorial clearance must test those transitions at minimum legal attributes with a ground alternative. A geometric budget calculation alone is not a collision proof.

Wet and Burning need actor/material exposure identities, decay and lifetime. Raincall must not be a UI-only wet icon; environmental effects use the same StatusEffects/Combat owners as spell effects. Prepared wind vanes, bell motion, pressure plates, repair projects and navigation changes are named World state machines over prepared assets. They require working dynamic obstacle/link invalidation or a validated prepared-state swap, but do not require general construction.

Local fall recovery ends the motion mode while retaining spent lift/steering tokens until genuine supported grounding. It preserves spent supplies and cannot reveal a new anchor. A full checkpoint retry restores the coherent earlier campaign, including its legitimately earlier resources and token state. The invariant is no mixing of retained failed-run rewards with restored resources; a full rollback is not prohibited merely because its earlier snapshot had an unused token.

## Runtime task acceptance and quality gates

For every enabled manifest entry, an author must be able to find it by name, explain inherited values, edit it in a normal/advanced form, undo/redo, save/close/reopen, validate, publish and activate a candidate in a disposable preview. An appropriate player/AI/World action then demonstrates the actual effect and its save/restore behavior. Batch automation checks field/editor coverage and manifest closure; representative humans test discoverability and explanations. Neither replaces the other.

Each profile runs at least one complete create-to-player workflow for every owning module, plus its specific difficult cases: Hearthbound guard/counter and investigation disclosure; Frontier shield spillover, finite squad ammunition and extraction; Wildsong airborne controls, material loops and route changes. Show failure explanations for every unavailable action category. Stress all of these in the shared CPU/memory/UI budget; profile providers do not receive extra unaccounted milliseconds.

No profile is labeled AAA or production-ready from feature count. Release requires the existing performance/rig/AOT/save/accessibility gates, measured responsiveness, readable telegraphs and enemy intent, controller-only play, keyboard-only authoring, localization/reflow, production assets/performances and observed player understanding/enjoyment. Missing romance continuation is a scope error for an expanded pack that advertises it. A smaller explicitly scoped opening can ship once its own gates pass.

## Acceptance specifications

PARITY-01: every enabled leaf feature resolves runtime implementation, typed fields, reachable UI controls, entry point, assets, persistence owner and fixture; deliberately omit each dependency and reject export with an actionable path.

PARITY-02: every editable field round-trips through standalone UI Toolkit create/edit/undo/redo/save/close/reopen without Inspector, Animator, C# or mandatory JSON editing.

PARITY-03: publication alone leaves a locked campaign unchanged; approved preview activation affects only eligible next activations, and migration failure preserves the prior campaign.

PARITY-04: ordinary player bindings cannot mutate author definitions or read hidden NPC/evidence state; author and player explanations use appropriately filtered owner queries.

PARITY-05: crouch, lock-on, defenses, counters, charged/released actions, tool modes and companion orders have complete keyboard/controller/AI paths without chord leakage or accidental fallback attacks.

PARITY-06: protection layers, personal shields, poise and control reactions resolve once with declared stacking, conservation, source removal and finite lifetime; fractional resource costs do not inherit damage rounding.

PARITY-07: every companion's creation, auto-build, manual respec, inactive catch-up, ammo/reload, supply transfer, depletion and departure preserves grants/custody exactly once.

PARITY-08: opening progression affords the advertised chain before its principal encounter, all alternate branches conserve milestone budgets, and no diagnostic grants leak into normal creation.

PARITY-09: material decay/refresh/ignition/extinguish, route/nav changes and fully deployed versus transition glide fixtures use authoritative state through unload and restore.

PARITY-10: World discovery/pins, Narrative notebook/codex and Social knowledge remain separate, with privacy-safe UI and one committed disclosure consequence.

PARITY-11: all six adult candidates have consistent male/he/him or female/she/her presentation and are eligible for either player sex through explicit mutual interest. Verify shared friendship utility, decline/defer/withdrawal, three optional courtship quests, two shared activities and two continuing quests per complete arc; rejection never blocks essential tools or the main campaign.

PARITY-12: each selected release scope has complete field/feature coverage reports, exact checkout/build/provider evidence and the shared quality gates; missing evidence cannot be replaced by a green plan checkbox.

## Final execution-plan reconciliation

The [foundation review](33-Final-Foundation-Review-and-Project-Handoff.md) maps every owning module to actual implementation packages, paired runtime editors and first usable handoffs. It carries forward World identity before binding, source-grant reconciliation, early Titles, build/AOT proof, localization/preferences, prepared presentation/UMA, package/save tools and legal checkpoint evidence. Partial validation manifests remain distinct from complete profile export; a mock or derived fixture cannot pass an unimplemented production case.

The PAUSE acceptance suite joins the existing profile/PARITY gates. Test both optional features on and off, all command-menu combinations, nested lifecycle holds and each profile's actual movement/AI/aim providers. Full engine support requires the source module contracts as well as the backlog; later corrections update both. All design and evidence remain documents until the separate implementation project is explicitly started.
