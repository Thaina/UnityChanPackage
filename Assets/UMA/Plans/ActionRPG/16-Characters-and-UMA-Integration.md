# Character Composition and Optional UMA Integration

[Index](README.md) · [Animation](07-Animation-Audio-and-Presentation.md) · [SDK and packaging](17-SDK-Packaging-and-Extensions.md)

## Purpose and scope

Characters combine persistent gameplay identity with replaceable visual representations. This module owns character appearance definitions, avatar-provider selection, customization state, visual equipment requests, and avatar build/rebind lifecycle. Stats, relationships, and inventory remain independent of meshes and skeleton objects.

The reference framework supports a prepared prefab avatar provider first and an optional UMA provider. UMA is valuable for body/wardrobe customization but must not become a mandatory dependency for games using another character pipeline.

## Verified project context

Read-only planning inspection found Unity 6000.3.26f1 in ProjectSettings/ProjectVersion.txt and UMAVersion 3.1.5 in Assets/UMA/InternalDataStore/InGame/Resources/UMASettings.asset. The asset was verified to have a valid Unity YAML header before decoding. No alternative UMAProjectSettings asset was found in the scoped Assets search. These observations are not a runtime integration test. The source fallback version string is not used as the installed version.

Implementation is deferred to a separate project. Before its tests, verify that project's actual checkout, installed settings asset, loaded configuration, Unity patch and provider APIs. If validating this UMA repository later, use its current main project when Unity is closed. Record the actual tested project and versions. The historical observations above do not certify the future engine project or an unsynchronized isolated test project.

## Definition and state model

CharacterArchetype selects gameplay grants, avatar profile, rig profile, voice/presentation set, and allowed customization. AppearanceDefinition contains provider ID, stable catalog references, body parameters, colors, wardrobe choices, attachment choices, and version. RigProfile maps semantic sockets such as cast.right, weapon.main, head.look, and feet.contact to provider bindings.

Saved appearance uses the provider's supported versioned data contract plus catalog IDs. Never serialize raw Unity object references or assume a recipe asset can be safely edited as text. If a future asset edit is necessary, verify a valid YAML header first; binary/native assets are preserved or changed through supported serialization APIs.

An avatar view has a generation token and readiness state: absent, preparing, building, binding, ready, failed. The persistent entity UUID is independent of the avatar generation. Async completion must match both entity identity and current generation.

## Build and rebind protocol

Prepare required catalogs and appearance data, build through the selected provider, validate rig/socket coverage, bind animation/equipment/camera adapters, then publish AvatarReady. Retain the prior visible avatar until the replacement is ready when feasible. On failure, preserve gameplay state and show an approved placeholder or the prior appearance.

Gameplay-critical actions requiring unavailable sockets remain blocked with a reason. A cosmetic wardrobe change can be queued to a safe point. Full skeleton/body rebuilds should not occur mid-parry or paired romance scene without an explicit rebind strategy. Schedule expensive work and report progress in authoring.

Attachment references use semantic sockets, never cached bone names spread across ability definitions. Rebuild invalidates old bindings and releases asset leases. The animation adapter reapplies its stable semantic pose/action checkpoint; it does not retain native graph bindings to destroyed transforms.

## Equipment and body compatibility

Equipment provides requested appearance changes; the avatar provider resolves them against supported body/wardrobe rules. Preview incompatible combinations before equip where possible. Numerical item bonuses remain owned by the equipment transaction. Missing visual content cannot duplicate or remove stat sources.

Body variation fixtures include short/tall, supported body proportions, weapon reach, hand alignment, camera framing, locomotion contact, and paired scenes. Rig adaptation can guarantee only tested parameter ranges. Designers see those ranges and invalid combinations in the customization UI.

Player character creation uses supported appearance options, starting profile, identity text, and preview lighting. Gameplay implications are clearly separated from cosmetic choices. This project's character presentation field is Male or Female: male characters use he/him and female characters use she/her. Presentation determines those references regardless of biology; no biological classification is required for language or romance eligibility. Prepared appearance, character description and localized language must agree with the selected presentation. The UI derives the matching language forms rather than offering a separate language-identity selector. Voice choice remains independent within supported prepared assets. Clothing changes alone do not rewrite a saved character's presentation.

## Physical profiles and action-safe rebuilds

Character physical profiles declare hit zones, target bounds, contact/socket mapping, movement dimensions, and permitted body ranges independently of visual LOD. Validate these against every supported weapon/action/aim pose. A cosmetic wardrobe swap cannot silently alter melee reach, damage zones, or authoritative muzzle placement; an intentional physical change is a gameplay-profile transaction with a safe apply boundary and visible consequences.

Queue body/rig rebuilds while an incompatible attack, combo handoff, paired scene, or traversal claim is active. Keep the old view and gameplay pose provider valid until the replacement is ready, then rebind atomically. A forced replacement follows the configured interruption policy and releases claims once; it cannot provide a free cancel or duplicate a hit. Low-LOD/offscreen characters still supply simulation-rate collision/contact poses through the provider in [Animation](07-Animation-Audio-and-Presentation.md).

Actor life and relationship identity survive visual rebuilds. A new presentation generation does not create a new LifeId, reset status effects, refresh procs, or reacquire equipment grants. CHAR-07 tests these invariants during aiming, timed combos, stun, and an in-flight projectile. CHAR-08 compares valid body extremes for muzzle clearance, melee sweep, weak points, and telegraph readability. Runtime avatar tools report incompatible mappings before a designer publishes a content pack.

## Authoring workflow and packaging

Characters → Avatar Profiles chooses provider, prepared assets, compatible rig, customization ranges, wardrobe catalog, and fallback. Preview can rebuild, equip items, play an ability, and test dialogue framing. Required foundational source-art setup remains explicit; ordinary wardrobe/body selection works in the standalone tools.

The optional UMA integration is distributed with separate companions:

```text
UMA Action RPG Character Adapter
  Examples companion package
  Tests companion package
```

Examples and Tests are not embedded in the main optional plugin. Installer UI lists them directly below the parent, indented. A player build requires only runtime dependencies and selected content; test frameworks and demonstration scenes are excluded.

## Persistence, failure, and acceptance

Save provider version, appearance data, and catalog references. A migration validates old appearance against the installed provider before changing the session. Missing wardrobe items use an explicit replacement/fallback policy. Removing the UMA provider blocks loading a required UMA appearance unless a deliberate conversion profile exists.

CHAR-01 runs the framework without UMA installed. CHAR-02 creates and reloads a supported UMA appearance in the verified checkout. CHAR-03 changes wardrobe without duplicating equipment effects. CHAR-04 rebuilds during a canceled async request without stale attachments. CHAR-05 tests the supported body-range matrix with abilities and paired scenes. CHAR-06 verifies companion-package distribution and installer indentation. Prepared-avatar support in P2; UMA integration spike in P0/P2 and production hardening in P4.

## Runtime controls and paused rebuild constraints

ENG.11/UI.16 deliver prepared appearance and physical-profile controls in M3; ENG.25 and the selected UMA form/provider integration arrive at M4, with production support qualification at M9. Optional UMA Examples and Tests remain separate companion packages shown beneath the parent.

While paused, background avatar work may finish but cannot install changed collision, reach, sockets or gameplay physical state. A purely cosmetic rebind must preserve the frozen semantic pose and satisfy the action's existing rebind policy. Otherwise queue it with visible readiness feedback. Stale completion cannot change LifeId, episode identity, grants or resume another view's hold. These are PAUSE-05 obligations for each supported provider, not an assumption that UMA or a prepared rig pauses automatically.
