# Starting Profiles and Campaign Contracts

[Index](README.md) · [Profile library](Profiles/README.md) · [Shared schemas](20-Contracts-and-Schemas.md)

**Revision 3, 2026-10-26.** Detailed Hearthbound, Frontier Company and Wildsong design exposed shared integration gaps beyond the combat review. This plan closes those gaps at contract level. It adds no claim that the required implementation, assets or providers already exist. Profile content remains data over registered capabilities, with mandatory runtime UI Toolkit configuration.

## Profile composition and campaign identity

ProfileDefinition selects starting-character rules, progression, combat/aim/shield policies, party/missions, world/traversal/material rules, economy, narrative/relationships, failure/save, UI layout/theme/input defaults and difficulty/assistance policies. Each selection is a typed reference to an owning module definition. No profile may write arbitrary service fields through reflection, or hide an absent required provider by omitting a menu.

Definitions compile using the shared override order, field permissions, units, context validation and cycle checks. A profile variant changes only declared fields. Package patches are explicit; two profiles do not overwrite the same story actor merely because both use an Engineer template. `demo.*` test fixtures stay separate from `hb.*`, `fc.*` and `ws.*` content. Localization, input intention IDs and shared primitive types can be reused without sharing campaign state.

```json
{
  "id": "profile.frontier_company",
  "typeId": "rpg.profile",
  "schemaVersion": 1,
  "minimumUnitySeries": "6000.3",
  "contentNamespace": "fc",
  "requiredCapabilities": [
    "actors", "stats", "status_effects", "abilities", "combat", "aiming",
    "combat_links", "party", "missions", "prepared_cover", "world",
    "narrative", "evidence", "relationships", "items", "runtime_ui",
    "pause_control", "tactical_orders", "surprise_detection", "perception"
  ],
  "optionalCapabilities": ["uma_avatar"],
  "presets": {
    "character": "fc.profile.character.creation",
    "progression": "fc.profile.progression.company",
    "combat": "fc.profile.combat.standard",
    "pause": "fc.pause.standard",
    "shieldAllocation": "fc.profile.shields.field",
    "mission": "fc.profile.mission.meridian",
    "ui": "fc.profile.ui.command",
    "failure": "fc.profile.failure.squad_checkpoint"
  },
  "campaignSwitchPolicy": "new_campaign_required"
}
```

This illustrative JSON is not a production schema or a complete dependency closure. Transitive Core/Rules/Content/persistence/presentation/authoring dependencies still resolve through module manifests. Exact provider types/codecs and all referenced IDs must exist before export. A content plan naming a capability is not implementation evidence.

Core owns CampaignId, selected ProfileId/revision, creation operation, campaign-level configuration lock and save namespace. Domain owners hold their own state. Character-creation input is validated before constructing a candidate campaign snapshot: identity, point budget, background, appearance compatibility, mandatory tool grants, starter inventory, party, initial world anchors and story facts. Prepare assets outside the commit. Activate the candidate coherently only after all required participants validate; a failure leaves the prior menu/session intact.

Each starting grant has a stable key derived from CampaignId and grant entry ID. Retrying confirmation, loading a creation checkpoint or rebuilding an avatar never regrants it. Background biography is a Narrative fact/source, while purchased attributes and talents belong to Stats. Respec can change mechanics without rewriting biography or deleting story tools. Appearance and gameplay physical profile remain separately validated.

## Progression, shared XP and loadouts

Stats owns campaign XP/level tracks and actor grant ledgers. A profile declares whether companions share the campaign track or earn individually; all three starting profiles share level thresholds but have independent resources and allocations. Recruiting, dismissing or deploying an actor reconciles earned grants once, including levels crossed while inactive. Shared XP is one award to one track, not multiplied by party size.

Progression definitions state next-level versus cumulative formulas, integrality/monotonicity, cap, overflow, point budget, node costs/prerequisites, unlock sources and respec rules. A budget validator checks every milestone path and advertised sample build. It flags a quest that needs an L8 skill while its mandatory opening ends at L4 unless an independent story grant or alternate route exists. Diagnostic all-skills fixtures are labeled and cannot be exported as ordinary starting defaults by accident.

Every advertised node must resolve to a concrete action, modifier, recipe, interpretation query or service definition, including high-level passives. Validate the full activation path: grant source, slot or universal/tool group, reachable input/AI intention, eligible target, resource/claim requirements, outcome, cancellation and player explanation. A counter requiring a block token is invalid if the profile has no action that can produce that token. An effect called a primer is incomplete without a compatible consumer and specified bounded result. Supply caps, depletion fallback and overflow custody belong in the profile budget rather than being invented by a HUD or quest script.

Publish the resolved inherited values as well as overrides: action poise contribution, target control thresholds/decay/reactions, movement units, capacity limits and default availability must not depend on unspecified code constants. The profile library supplies one named control preset for these starting packages; individual actor/action overrides retain their provenance in preview and exported configuration.

Item/Abilities owners distinguish learned, source-granted, equipped and currently available actions. Weapon movesets, permanent story tools, universal movement and optional skill slots are separate loadout groups. A required traversal tool cannot be sold or refunded by talent respec. Source loss still follows existing cancellation/snapshot policies; retaining a required tool does not grant free cooldown resets. Per-actor resources/ammunition and shared campaign storage use explicit custody.

Reward entries define source, claim scope, recipient track/wallet/container, delivery point, overflow and repeatability. Milestone pools avoid double-paying a combat kill and its alternative noncombat solution. A mission/quest debrief cannot award another copy of a reward already committed at an objective. Keep unique rewards and rolls across reload; complete checkpoint rollback is distinct from a retained fail-forward outcome.

## Difficulty, accessibility and clocks

Difficulty is a named rules overlay with explicit affected parameters; accessibility is a separate allowed overlay. The starter profiles keep XP, loot, quest facts and relationship thresholds independent of difficulty. Profile changes that alter installed capabilities, world semantics or campaign identity require a new campaign or tested migration. A difficulty/assistance setting applies at a declared safe boundary, preserves existing resource values and action clocks, and cannot refresh a proc, heal an actor or rescue an active fall for free.

All timer-bearing content declares simulation, action, calendar or presentation time. [Optional real time with pause](32-Optional-Real-Time-Pause-and-Surprise.md) freezes all reference gameplay clocks, preserves airborne/aim/ability state and accepts only planning intentions. Manual, command-menu and surprise pause are independent options in all three starter profiles; surprise auto-pause defaults off. Tactical mode cannot generate perfect timing grades. Narrative urgency without an actual timer is not implemented as a hidden deadline. A real mission deadline displays its start, remaining time and consequence and freezes with tactical pause in the reference profiles; a non-pausing real-world deadline requires an explicitly different supported mode.

## Evidence, claims and knowledge

The `evidence` capability is an owned part of Narrative, not a second world truth service. EvidenceRecord has record ID, subject, source entity/document, observation time, observed payload, reliability/category, reveal policy and originating operation. Player interpretation/notes are separate from authored truth. Social owns which NPCs know the observation or claim; Relationships owns personal interpretation of known evidence.

Use four player-facing categories: Observed, Reported, Inferred, Established. Establishing a quest conclusion is an explicit reasoning/objective operation with prerequisites; a high Insight/Wits/Technology stat can expose an approach or interpretation but cannot manufacture a physical observation. Alternative witnesses/documents protect critical paths from absent actors. Revealing evidence to a faction prepares knowledge changes and relevant objective/relationship jobs together. Reopening the notebook does not award discovery XP again.

Runtime authoring uses an outline/list plus optional board. Each record exposes **Who can know this?**, **Which fact is asserted?**, **What would contradict it?**, **Where is the alternate source?**, and **What changes when it is shared?** Player bindings reveal only authorized known content. Evidence schemas and migrations are saved with quest/mission revisions.

## Typed shield conversion and damage conservation

CombatProfile chooses an allocation mode; existing whole-damage profiles remain valid. Frontier Company selects continuous damage budgets/resources to support shield conversion. After component mitigation, a shield with conversion c>0 consumes `min(incomingBudget, shieldCurrent/c)` budget and loses `consumedBudget*c` shield. Remaining budget proceeds to the next compatible layer, then health. Each layer declares compatible types, priority, leakage/bypass rules and remaining capacity. Zero/negative conversion is invalid; immunity is a separate explicit rule.

Store preallocation budget, component type, converted shield loss, health loss, overkill and per-layer consumption. Conservation is measured in incoming budget, not by summing incomparable resource losses. Default proc qualification still uses actual eligible health/shield reduction; a profile's lifesteal rule states whether it uses health loss, converted shield loss or consumed damage budget. Frontier's starter kit uses no lifesteal, avoiding an undocumented benefit from shield amplification.

Display rounding cannot change these resources. Whole-damage allocation still follows the existing single-round/largest-remainder rule. A package cannot combine continuous shield conversion with per-layer integer rounding unless it declares and tests a conserving quantization algorithm. Unit, conservation, overflow, multi-shield priority, zero-capacity and save/load fixtures are required.

## Missions, deployment and extraction

The `missions` capability extends Narrative with MissionRunId, lifecycle, roster lock, approach selection, checkpoints, custody references, objective/outcome set and debrief state. World owns region transfers, Party owns membership, Items owns custody/wallets, Stats owns XP/resources, Encounters owns encounter runs, and Relationships/Social own consequences. A Mission coordinator prepares their operations; it does not become a second inventory or life-state database.

Deployment validates the roster, mandatory tools, mass/ammunition rules, destination capabilities/assets, safe anchors and active scene/action conflicts before departure. Async loading occurs outside commit. A failed load releases uncommitted reservations and retains the source campaign. Extraction includes absent/downed actors, protected quest items, optional abandoned loot, pending outcomes and the chosen failure model. Confirmation must explain unresolved objectives and actual custody changes.

Large transitions use a persisted, resumable process with bounded steps and a visible finalization barrier; they cannot exceed transaction caps by spawning a whole mission in one commit. Restore/retry uses one coherent campaign generation. Fail-forward extraction commits a different authored outcome. A debrief listener or UI button cannot independently mint rewards. Mission profile templates provide combat, stealth, technical and negotiated branches over the same objective/reward contract.

## Prepared cover, traversal and material affordances

`prepared_cover` is a Combat/World adapter capability: authored geometry/normal/extents, stance, lean/muzzle positions, occupancy leases, approach/vault anchors and destruction invalidation. Claims arbitrate with Actors movement/aim. No implicit damage reduction arises from being in Cover state; actual obstruction/exposure determines hits. Runtime placement of prepared cover is supported; reliable arbitrary-mesh cover generation is a separate provider and is not required by these profiles.

Wildsong's required traversal providers implement prepared climb links, glider state, lift action and bounded anchor/object manipulation. State includes mode, support/anchor identity, position/velocity, resource drain, wind sample revision, airborne episode/token and recovery anchor. One motor remains authoritative. Two seconds on a qualifying physical support resets the lift token; menus, visual rebuilds and loading cannot impersonate grounding. Local fall recovery has explicit cost and reached-anchor constraints, separate from checkpoint retry and fast travel.

World manipulation validates target authority, mass/range, path, collision, static/anchored permissions, ownership and source lifetime. Visual cables and wind effects cannot move objects directly. Material schemas declare abstract state units, thresholds, decay, tags, affected targets and bounded reactions. Runtime tools show actual pulse counts under exclusive-end lifetimes. Compound interactions share root ancestry; moving work to another tick/region/module does not allocate a fresh reaction budget.

Each critical route has a capability/resource reachability fixture: minimum legal stats, solo, absent companion, empty expendable inventory, supported accessibility profile, changed object state and previous quest branches. Validators can check declared topology and budgets; dynamic physical reachability still needs gameplay tests. Never call a static graph check proof that a glider can actually clear a roof.

## UI composition and production dependency gates

Profile UI definitions select registered screens/widgets and semantic input intentions. Each layout specifies safe area, hierarchy, focus order, responsive fallback, binding owner, cadence, privacy and paused/non-paused behavior. Shared buttons/chords have explicit consumption rules; closing a tool wheel cannot fire a weapon or activate a lift. Multiple contextual entry points edit the same definition, not copies of the configuration.

A profile wizard provides Background/Stats, Loadouts/Progression, World/Capabilities, Combat/Handling, Story/Relationships, UI/Input and Validation. Its publish report lists missing code providers, prepared assets, schema/context errors, inaccessible route/quest prerequisites and unverified platform gates. Normal profile authors use presets/forms/previews; new solvers, controls or primitives remain SDK work with companion examples/tests.

Hearthbound is the first framework slice. Frontier adds required shooting/cover/mission proofs; Wildsong adds traversal/material proofs. Those providers can be optional packages globally while mandatory for the selected profile. Main P4 profile expansion cannot be marked complete until each required provider and its profile gates pass. P5 construction, advanced life simulation and co-op remain separately funded; the three complete campaign directions require independent content estimates.

## Shared acceptance

PROFILE-01: creation/retry applies one background/loadout/party grant set with valid attribute and mandatory-tool constraints.

PROFILE-02: each profile loads in its own campaign namespace and rejects missing required capabilities or cross-profile save substitution before mutation.

PROFILE-03: XP thresholds, point budgets, inactive-companion reconciliation, loadout eligibility and respec preserve owned grants without duplicate awards/refills. Every talent/grant resolves to a usable action/effect/query/service; counters and primers have reachable producers/consumers, and supplies have capacity/depletion/overflow rules.

PROFILE-04: an evidence observation, inference, disclosure and established conclusion remain distinct across absent witnesses, reload and player/author views.

PROFILE-05: continuous shield conversion conserves incoming budget through multiple layers, overflow and save/load; whole-damage profiles retain their own rule.

PROFILE-06: deployment/extraction load failure, abort, retry and debrief preserve one coherent roster/custody/reward/campaign generation.

PROFILE-07: cover occupancy/destruction and traversal/manipulation conflicts use the actor/motor/world claims and clean up exactly once.

PROFILE-08: route/resource fixtures detect an unavailable required tool/provider and test low-stat, solo, empty-consumable and changed-world alternatives.

PROFILE-09: difficulty/assistance/pause changes preserve resource/clock/airborne state and do not create free heals, resets, actions or hidden narrative penalties.

PROFILE-10: runtime profile forms, responsive UI, focus/chord consumption and package validation work with Editor closed, including clear missing-provider diagnostics.

PROFILE-11: profile reward/romance prerequisites are attainable through listed content, and every advertised continuation has a funded content entry or explicit release gate.

PROFILE-12: all HB/FC/WS gates and shared performance/persistence/accessibility/AOT contracts have recorded evidence before a profile is called production-ready.

## Revision 4 completion contract

[Plan 30](30-Profile-Conformance-and-Runtime-Configuration.md) completes these contracts with per-feature/field runtime editing manifests, approved generation activation, corrected evidence/ammunition/protection ownership, resolved controls/defaults, companion build policies and scoped release evidence. The profile coverage maps supplement their numerical/story/UI catalogs; each leaf action/talent/quest remains individually validated. Profile creation uses the current male/female presentation convention and explicit optional romance rules. Campaign locking never prevents authoring a draft or isolated preview; it governs when that candidate may affect a save.

## Pause options and complete profile support

Use the default matrix and all eight option combinations in [plan 32](32-Optional-Real-Time-Pause-and-Surprise.md). Existing command/tool-menu pause remains an optional starter default; the Action preset disables it alongside manual and surprise pause. Companion control does not require pause, and Frontier still has no direct companion possession. Wildsong's airborne tools retain actual claims/costs while tactical Move remains limited to a supported ground provider.

Profile manifests include pause/control, tactical order and surprise/perception support even when a player has the corresponding toggle off. Ordinary saves record the effective permitted overlay and relevant episode consumption, not unexecuted planning drafts. Future migration must not run stale orders, reset attack suppression or substitute current user defaults for an incompatible campaign policy.
