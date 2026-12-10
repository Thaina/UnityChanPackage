# Shared Contracts and Schema Reference

[Index](README.md) · [Core](02-Core-Architecture.md) · [Rules](03-Definitions-Rules-and-Effects.md)

This document is the shared authority for names and ownership used by the module plans. JSON blocks are illustrative valid JSON shapes, not complete production JSON Schema specifications. Required codecs, schema validators, migrations, and registered types are implementation deliverables.

## Identity and ownership matrix

| Concept | Representation/lifetime | Owner |
|---|---|---|
| ContentId | Immutable namespaced string; example `demo.ability.stormlance` | Content registry |
| ProfileId / ProfileRevision | Typed preset composition and immutable revision | Content registry/compiler |
| ProfileFeatureManifest / FeatureEntryId | Enabled leaf features, runtime editors/providers/assets/codecs and evidence per release scope | Content compiler with domain/authoring contributions |
| CampaignId / CreationOperationId | Persistent campaign namespace and once-only creation attempt | Core |
| CreationGrantId | Campaign + stable starting-grant entry key | Issuing domain and recipient grant ledger |
| MissionRunId | Deployment/objective/extraction/debrief execution identity | Narrative Missions capability |
| EvidenceRecordId | Stable observed/reported source record, separate from interpretation/truth | Narrative Evidence capability |
| AirborneEpisodeId / RecoveryAnchorId | Traversal reset scope / previously reached permitted safe anchor | Movement/World contracts |
| DefinitionRevision | Canonical content hash within package generation | Content compiler |
| PersistentEntityId | Saved UUID; independent of scene/view | World/entity registry |
| SessionHandle | Counter + session generation; never persisted | Core |
| PauseReasonId / PauseEpisodeId / ResumeEpoch | Owned hold / coherent frozen interval / input-admission generation | Core PauseCoordinator |
| TacticalOrderId / PlanningRevision | Stable pending intent and edit/seal identity; not an ActivationId | Core TacticalOrders |
| CombatEpisodeId / SurpriseTriggerKey | Hostile participation incarnation / rule + episode + committed cause | Combat episode owner / Core consumed-trigger ledger |
| OperationId | Stable unique ID for one intent/outcome; retries reuse it | Issuer, validated by owner ledgers |
| SourceInstanceId | Stable ID for one grant/effect source entry | Granting domain |
| ActivationId | Unique ability execution instance | Abilities |
| LifeId | Actor life incarnation; changes on respawn/final-death resurrection, not downed revive or view rebuild | Actors |
| AttackGroupId | Groups one committed attack's deliveries/pellets for default proc scope | Abilities, propagated by Combat |
| ImpactId / EventId | One adjudicated impact / one typed committed outcome | Combat/Core event envelope |
| RootOperationId / ParentOperationId | Causal ancestry shared by delayed descendants and jobs | Core, preserved by every participant |
| ArmedActivationId | Reference to an existing readiness/reservation owner, not permission for a new free cast | Abilities |
| ReactionJobId | Durable follow-up from a committed outcome; idempotent dispatch | CombatLinks |
| InputEventId / ComboTokenId | One admitted input / one accepted edge and grade | Input adapter / Abilities |
| ShotId | Unique committed discharge with saved random result and offensive snapshot | Combat/Aiming |
| PrimerTokenId | Consumable status interaction, including potency/source/expiry | StatusEffects |
| EncounterRunId / GenerationId | Persistent encounter and explicit reset incarnation | Encounters |
| QuestRunId | Stable quest execution instance | Narrative |
| AgreementId | Mutual relationship commitment | Relationships |
| AssetId | Typed catalog key, mapped during preparation | Content/asset provider |

Names are display metadata. Renaming a display label never changes identity. Never use GetInstanceID(). IDs are opaque to gameplay logic even if readable names are permitted at authoring creation.

| State | Authoritative owner | Other domains access through |
|---|---|---|
| Health/mana/stamina, modifiers | Stats | Resource/modifier query and prepared operations |
| Campaign XP/actor earned-level reconciliation | Stats | Track and source-grant operations; no party-size multiplier |
| Campaign/profile lock and creation ledger | Core | Creation/capture/session contracts |
| Effective pause overlay, holds and trigger acknowledgements | Core | Runtime control-plane commands and filtered reason snapshots |
| Pending tactical intentions and dispatch results | Core TacticalOrders | Registered normal command adapters; no gameplay reservations while drafting |
| Combat participation/surprise episode | Combat | Threat/hysteresis queries; separate from encounter reset identity |
| Tactical perception/awareness snapshots | AI/Perception | Authorized observation queries, including player-side sensors |
| Requested settings, layout, input and locale preferences | UI/preferences | Versioned independent storage; Core validates effective gameplay overlay |
| Mission run and evidence record state | Narrative | Missions/Evidence capability queries and prepared operations |
| Individual/shared/protected item custody | Items | Transfer/reservation operations coordinated by mission/party lifecycle |
| Magazine/chamber/reserve ammunition | Items | Reload/burst reservations and atomic shot spending; Combat/HUD read the same ledger |
| Activation/cooldown/armed readiness/ComboState | Abilities | Activation, release, handoff and availability contracts |
| Life state/action claims/control arbitration | Actors | Life and action-claim queries/prepared operations |
| Status instances/stacks/timers/primers | StatusEffects | Effect lifecycle, control contributions, atomic primer consumption |
| Temporary protection capacity/lifetime | StatusEffects | Ordered Combat allocation; personal shield resources remain Stats-owned |
| Proc bindings/roll results/internal cooldowns/reaction jobs | CombatLinks | Outcome contribution and queued activation contracts |
| Aim progress/sway/recoil/ShotSolution | Combat/Aiming | Typed parameter inputs; read-only AimPresentationFrame |
| Damage/defense adjudication | Combat | Damage request/result |
| Encounter generation/phase/pressure/reward eligibility | Encounters | Encounter queries, spawn/reset requests and reward claims |
| Equipment/wallet/claims | Items | Equip/trade/reward operations |
| NPC observed evidence/standing | Social | Knowledge and standing queries |
| Trust/memories/commitment | Relationships | Directed-pair queries and operations |
| Quest/dialogue/facts | Narrative | Fact/quest/scene contracts |
| Notebook/codex unlocks/theory notes | Narrative | Evidence/knowledge-filtered presentation; World owns spatial map pins/discovery |
| Title earned/equipped/displayed | Titles | Title queries and grant reconciliation |
| Persistent entity/location/environment/discovery state | World | Entity/interactions/exploration contracts; actor life is separate |
| Mesh/rig/audio/VFX | Presentation/adapters | View/cue requests; not gameplay authority |

## Command/event contract

Commands contain type/version, operation ID, issuer, session generation, expected revisions where relevant, content generation, and typed payload. Rejections contain reason code, localized player message key, author diagnostic, and retry classification. Events are immutable committed outcomes with causal parent IDs and resulting revisions.

```json
{
  "eventType": "rpg.combat.damage_resolved",
  "schemaVersion": 2,
  "operationId": "8bf6531e-bada-4309-9c85-f41371f790b5",
  "eventId": "demo.event.impact720.damage",
  "impactId": "demo.impact.720.1",
  "parentOperationId": "demo.operation.release719",
  "rootOperationId": "demo.operation.cast700",
  "correlationId": "b42ba830-5685-47fa-95c6-f850f75cbbec",
  "simulationTick": 720,
  "contentGeneration": "demo-generation-001",
  "payload": {
    "abilityId": "demo.ability.stormlance",
    "activationId": "demo.activation.700",
    "attackGroupId": "demo.attack.719",
    "deliveryId": "demo.projectile.719",
    "pulseIndex": 0,
    "origin": "direct_ability",
    "sourceEntityId": "8036ae6d-ed27-4c80-9d47-628563432e24",
    "sourceLifeId": "demo.life.player.1",
    "targetEntityId": "42f31e09-afdd-490e-a76b-dc364e2b327a",
    "targetLifeId": "demo.life.dummy.1",
    "hitZoneId": "body",
    "defenseOutcome": "unblocked",
    "critical": false,
    "rawDamage": 60,
    "conditionalDamage": 75,
    "resolvedDamage": 60,
    "actualShieldDamage": 0,
    "actualHealthDamage": 60,
    "overkillDamage": 0
  }
}
```

The event reports the canonical full-charge/Wet fixture against a target with at least 60 health. It is one typed view of a committed ImpactRecord, not an instruction to subtract health again. Complete records additionally retain hit point/normal, instigator/original owner, per-component amounts, sampled stat revisions, and action/item revision provenance. A critical flag does not create another HitConfirmed event. Required reaction/quest jobs were prepared with the impact; UI notifications cannot guarantee them. These illustrative IDs are opaque strings; production identity factories define collision-safe representations.

## Definition envelope and representative fields

```json
{
  "id": "demo.ability.stormlance",
  "typeId": "rpg.ability.charged",
  "schemaVersion": 1,
  "displayNameKey": "ability.stormlance.name",
  "tags": ["magic", "lightning"],
  "payload": {
    "minimumChargeSeconds": 0.2,
    "maximumChargeSeconds": 1.2,
    "releaseSeconds": 0.15,
    "recoverySeconds": 0.35,
    "resourceCost": {"resourceId": "demo.resource.mana", "amount": 20, "policy": "reserve_then_commit"},
    "cooldownSeconds": 6,
    "cooldownStart": "commit",
    "damageFormulaId": "demo.formula.stormlance_damage",
    "presentationId": "demo.presentation.stormlance",
    "targetingId": "demo.targeting.line_of_sight_spell"
  }
}
```

Values are authoring units; compilation resolves seconds to the declared tick policy and validates representability. IDs are references, not CLR type names. The actual compiled action also contains its explicit cue/phase records and interruption table.

| Example field | Type/unit/default | Validation | Apply policy |
|---|---|---|---|
| minimumChargeSeconds | Number/seconds/0.2 | ≥0 and ≤maximum | Next activation |
| maximumChargeSeconds | Number/seconds/1.2 | ≤project action-duration cap | Next activation |
| resourceCost.amount | Number/resource units/20 | Nonnegative; resource exists | Next activation |
| damageFormulaId | Typed reference | Required contexts/units valid | Next activation |
| stat maximum formula | Typed expression | Acyclic; finite; correct unit | Paused recompute |
| title active slot count | Integer/count/1 | 0–8 reference UI support range | Next session or explicit migration |
| relationship trust threshold | Number/dimension units/35 | Within selected dimension range | New evaluation after validated publish; active scene pins revision |
| UI text scale | Number/ratio/1 | Supported range; layout validation | Presentation-immediate |

Every production field must provide equivalent metadata; this table illustrates the required contract rather than enumerating every domain field.

## Content package manifest

```json
{
  "packageId": "demo.hearthbound",
  "version": "0.1.0",
  "manifestSchema": 1,
  "frameworkRange": ">=0.1.0 <0.2.0",
  "requiredCapabilities": ["stats", "actors", "status_effects", "abilities", "combat", "combat_links", "encounters", "narrative", "relationships", "titles"],
  "contentDependencies": [],
  "definitions": ["definitions/stormlance.json", "definitions/bridgekeeper.json"],
  "assetCatalogs": [{"id": "demo.assets.windows", "platform": "Windows", "hash": "example-hash"}],
  "patches": [],
  "migrationIds": []
}
```

The manifest is a shortened example, not the whole slice dependency closure. Production validation expands transitive capabilities and verifies actual hashes. Placeholder hashes are rejected for a shipping package.

## Title definition shape

```json
{
  "id": "demo.title.bridgekeeper",
  "typeId": "rpg.title",
  "schemaVersion": 1,
  "displayNameKey": "title.bridgekeeper.name",
  "payload": {
    "acquisitionConditionId": "demo.condition.safe_crossing_and_civilians",
    "awardPolicy": "once_per_character",
    "visibility": "reveal_on_earn",
    "equipGroup": "heroic_title",
    "activeGrantIds": ["demo.grant.stamina_plus_10", "demo.grant.recognized_vendor_discount"],
    "recognitionTags": ["bridgekeeper"],
    "historyPolicy": "retain_earned_history"
  }
}
```

Recognition requires Social knowledge. Active grants require equipment/activation policy; earned history alone does not apply the vendor discount. Title and grant source IDs survive reload.

## Save envelope shape

```json
{
  "saveFormat": 1,
  "saveId": "10ce2372-9a83-48e1-98bd-d10a4a70a44b",
  "gameId": "demo.hearthbound",
  "profileId": "demo.profile.hearthbound",
  "transactionSequence": 418,
  "contentLock": [{"packageId": "demo.hearthbound", "version": "0.1.0", "hash": "example-hash"}],
  "clocks": {"simulationTick": 14400, "calendarMinute": 240},
  "chunks": [
    {"owner": "relationships", "schema": 1, "required": true, "payloadFile": "relationships.json", "hash": "example-hash"},
    {"owner": "narrative", "schema": 1, "required": true, "payloadFile": "narrative.json", "hash": "example-hash"}
  ]
}
```

Real saves include every enabled state participant, identity maps, random streams, timestamps, and checksums. Owner payloads are captured at the same transaction sequence. An omitted required participant is invalid, not an empty default.

## Connected combat schemas

These shapes are author-facing examples; default values are materialized and explained by the compiler. [CombatLinks](24-Combat-Integration-Procs-and-Combos.md) and [Aiming](25-Aiming-and-Stat-Driven-Handling.md) define complete semantics. All referenced demo definitions must be supplied by the eventual fixture package.

```json
{
  "id": "demo.trigger.sword_spark",
  "typeId": "rpg.combat.trigger_binding",
  "schemaVersion": 1,
  "payload": {
    "event": "hit_confirmed",
    "perspective": "outgoing",
    "qualifiers": ["unblocked", "positive_eligible_damage"],
    "allowedOrigins": ["direct_ability"],
    "attemptScope": "attack_group_and_binding_source",
    "chance": 0.2,
    "internalCooldownSeconds": 2,
    "cooldownStart": "child_commit",
    "targetMap": "hit_target",
    "operation": "activate_linked_skill",
    "abilityId": "demo.ability.spark_proc",
    "executionProfileId": "demo.execution.free_auxiliary_spark",
    "sourceLifetime": "required_until_child_commit",
    "maximumDelaySeconds": 0.25,
    "excludedRelations": ["self", "friendly"],
    "inheritCausalBudget": true
  }
}
```

The execution profile explicitly declares zero cost, supported auxiliary channel, presentation, and target rules; that exemption is not implied by the trigger. Replacing `operation` with `release_armed_skill` requires a selector for an existing compatible ArmedActivationId and its readiness/release policy. Replacing it with `open_followup_opportunity` requires a ComboEdge reference; it cannot automatically fire the next action. Chance is rolled once for the stable scope key and preserved across retry/load.

```json
{
  "id": "demo.combo.crescent_to_rising",
  "typeId": "rpg.ability.combo_edge",
  "schemaVersion": 1,
  "payload": {
    "fromAbilityId": "demo.ability.crescent_cut",
    "toAbilityId": "demo.ability.rising_cut",
    "inputAction": "heavy_attack",
    "inputKind": "press",
    "clock": "source_action",
    "eligibilityMicroseconds": {"open": 300000, "closeExclusive": 550000},
    "perfectMicroseconds": {"open": 420000, "closeExclusive": 470000},
    "executionTicks60Hz": {"earliest": 30, "latestExclusive": 36},
    "earlyBufferAllowed": false,
    "requires": "eligible_hit_before_handoff",
    "targetContinuity": "same_life",
    "costPolicy": "destination_ability",
    "priority": 100,
    "perfectVariantId": "demo.variant.rising_cut.perfect"
  }
}
```

The ticks are an illustrative compiled 60 Hz view of authored time values. A compiler for another approved tick rate recomputes them through the shared timing policy; it cannot reinterpret 30 ticks as 500 ms at every frequency. The accepted token stores input ID, source activation, edge, target life, timing grade, expiry, and pinned chain generation. Missing/overlapping ambiguous edges fail validation or use an explicit priority/tie rule; implicit array order cannot choose a move.

```json
{
  "id": "demo.binding.dexterity_settle",
  "typeId": "rpg.parameter.binding",
  "schemaVersion": 1,
  "payload": {
    "consumer": "aim.settle_duration",
    "unit": "seconds",
    "formulaId": "demo.formula.dexterity_settle",
    "context": "aiming_actor_and_weapon",
    "sampling": "next_simulation_tick",
    "stateContinuity": "preserve_normalized_aim_progress",
    "minimum": 0.2,
    "maximum": 1.2,
    "missingInputPolicy": "reject_content",
    "explanationKey": "aim.settle.dexterity"
  }
}
```

The formula uses unit-typed constants: 1.2 seconds / (1 + Dexterity / 20 Dexterity points), clamped to [0.2,1.2] seconds. Sway is another binding with degree units. ShotSolution captures parameter/state revisions, random outcome, camera intent, muzzle path, and final launch direction at commit. AimPresentationFrame is a read-only projection of this solver; its UI cannot change a stat or generate spread.

## Integration invariants and API responsibilities

| Contract | Input → result | Mandatory invariant |
|---|---|---|
| Runtime parameter query | Binding + typed context → value/unit/provenance | Valid finite bounds; declared sampling; no UI computation of gameplay |
| Actor action claim preparation | Action/life/channels → claims or conflict reasons | Cost and claims commit together; cleanup exactly once |
| Impact preparation | Delivery + target observation → prepared owner changes/outcomes | Deduplicate before damage; one target life; stable ordering |
| Combat reaction contribution | Proposed impact + active bindings → prepared jobs/attempt state | Pure; persisted with parent; no recursive child commit |
| Combo evaluation | Timestamped input + source state → token or rejection | Half-open windows, one input consumed once, no hidden backdating |
| Armed release | Existing activation + outcome/target → release or rejection | Readiness, reservation and life identity still valid |
| Primer consumption | Token + detonator → consumed potency or failure | One token consumed once with the resulting operation |
| Defeat contribution | Life transition → unique defeat credit/jobs | One Defeated outcome per LifeId; phase/visual rebuild cannot reset |
| Encounter reset | Run/generation + policy → new valid state | Reward claims and campaign consequences obey explicit reset scope |
| Capture readiness | All enabled owners → safe barrier or pending reasons | No gameplay cancellation caused by asking to save |

Cooldown keys are actor + ability/group (or explicitly item-instance charges), never UI slots. StatusEffects owns duration/stack/pulse state while Stats owns projected modifiers. Source lease removal must reconcile projections and control contributions without removing other sources. Module manifests include every required contributor and codec; absent optional integrations are not silently treated as successful operations.

The base damage pipeline samples offensive action values at commit and target defense at impact. Live handling samples at its declared tick boundary. Existing action/chain definition revisions stay pinned even as allowed runtime values change. This separation is mandatory in traces and saves. Full suspend captures pending jobs, rolls, claims, combo/action clocks, life/encounter generations, statuses, and aim/delivery state, or rejects capture before touching the previous save.

## Query and transaction interfaces

Illustrative responsibilities: `IAbilityAvailability.Query` returns eligibility and reasons; `IStatExplanation.Query` returns resolved inputs and contributions; `IRelationshipQuery.QueryPair` returns authorized pair state; `IStateParticipant.Capture` returns an immutable chunk; `ITransactionParticipant.Prepare` returns a validated change set; `IAssetProvider.Acquire` returns a cancelable typed lease.

Do not turn these sketches into a single giant service interface. Domain APIs remain small. A transaction preparation cannot invoke Unity animation, write files, or start asynchronous work. Owner state revisions are checked before apply. Idempotency ledgers are scoped to durable reward/commit operations; bounded transient action histories use session scope to avoid unbounded save growth.

## Failure codes and diagnostics

Standard reason families are missing-capability, invalid-content, stale-revision, insufficient-resource, invalid-target, unavailable-participant, incompatible-state, budget-exceeded, asset-unavailable, migration-required, and storage-failure. Domain-specific codes extend these with stable identifiers. Player text is localized and may hide spoilers; author details include field paths and causal IDs.

Contract acceptance is CORE-02/03, RULE-05/06, SAVE-02/08, and SDK-01/04. Changes to shared semantics require updating this reference and all affected module scenarios before implementation proceeds.

Revision 3 adds [ProfileDefinition and campaign contracts](29-Starting-Profiles-and-Campaign-Contracts.md): background/grant creation, exact progression budgets, evidence/claims, mission custody, typed shield conversion, prepared cover and traversal reset state. The example profile JSON and PROFILE-01 through PROFILE-12 are authoritative companion requirements. Continuous shield resources conserve incoming damage budget using per-layer conversion; whole-damage profiles retain their existing quantization. A mode change is versioned pipeline/configuration state, not a hidden change to a tooltip.

## Pause and tactical control schemas

The full semantics are in [plan 32](32-Optional-Real-Time-Pause-and-Surprise.md). These are planning contracts; production codecs and schemas remain future work.

| Record | Required fields and invariants |
|---|---|
| PausePolicyDefinition | Version/ID, permitted reasons/options/defaults, command adapters/cap, wait deadline, input/camera/presentation policy, surprise rule refs, override permissions, apply policy and runtime controls |
| PauseReason | Token/owner/session generation, category, acquired tick/sequence, release authority, sanitized reason key; stale release cannot remove a replacement |
| PauseSnapshot | Simulation/action clock snapshot, effective policy revision, active/pending reasons, episode/resume epoch and whether planning/resume is permitted; player-filtered details |
| TacticalOrder | Order/revision/issuer/actor life, typed command/target or known position, content/source/item refs, observed revision, sequence/deadline and rejection policy; drafting spends/reserves nothing |
| SurpriseEvidence | Source operation/attack, combat episode, target life, pre-signal awareness result, known-warning/contact classification, origin, sanitized reason; contributed with the committed cause |
| PauseCaptureContribution | Effective configuration, admitted trigger/episode state; certified suspend adds holds/orders/epochs/held-action reconciliation without native device handles |

Control operations include AcquirePause, ReleaseOwnedReason, AcknowledgeSurprise, EditOrClearPlannedOrder, SealAndResume and RequestPermittedPauseSetting. They validate issuer, session generation and expected planning revision even while gameplay ticks stop. They cannot invoke arbitrary domain mutation. Sealed orders reach normal command admission only after the final hold releases; application shutdown and read-only error/progress reporting remain reachable.

New failure codes include PauseUnsupported, ResumeBlocked, StalePauseOwner, PlanningRevisionChanged, ActorNotCommandable, UnknownTacticalTarget, OrderCapacityExceeded, OrderWaitExpired, GameplayPaused and SaveWaitingForResume. Each has localized player guidance and a separate authorized diagnostic. Combat/AI/UI cannot mint each other's authoritative state or turn a pause token into an actor claim.
