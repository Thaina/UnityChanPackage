# Content Packages, Asset Loading, Save/Load, and Mods

[Index](README.md) · [Core](02-Core-Architecture.md) · [Schemas](20-Contracts-and-Schemas.md)

## Responsibilities and format decisions

Content owns package manifests, definition generations, reference resolution, publication, and asset catalog leases. Persistence coordinates snapshots and migrations; each domain owns its chunk schema and codec. Neither service writes arbitrary private fields through reflection.

Use canonical JSON for editable definitions and manifests: readable diffs, explicit schema versions, stable keys, and broad tooling support. Compile validated data into indexed immutable runtime records; optional binary caches are derived and discardable. ScriptableObjects remain appropriate for prepared Unity asset/bootstrap adapters, but are not the canonical mandatory gameplay-authoring format. A database adds deployment, merge, and migration costs without enough early benefit; reconsider only if measured library scale justifies it.

## Package structure and resolution

A package contains ID/version, compatible framework/module ranges, dependency lock, definitions, localization tables, asset catalog references, migrations, and content hashes. Store authoring layouts and preview fixtures separately from shipped gameplay content. Code modules and content packages have separate versions.

Resolve required modules and content dependencies before compilation. Detect cycles, ID collisions, forbidden overrides, missing assets, and unsupported schema versions. A package cannot declare a capability available merely because it includes an unknown type name. Runtime primitive IDs must already be registered in the player.

Publication flow: capture draft snapshot → validate schemas/references/rules and feature/UI closure → compile → validate target capability/asset coverage → produce manifest and hashes → stage installation. Session activation is a separate explicit operation: validate the selected preview or campaign's lock/migration policy → atomically activate the candidate generation. A failed validation leaves the current generation active. Logs identify the exact content and field. Publishing a package never silently upgrades a running campaign.

## Asset preparation and runtime limits

Use an asset-provider contract with an Addressables reference adapter for the current project. Asset preparation converts Unity asset GUIDs into typed catalog IDs. Consumers acquire/release leases; pooled objects retain leases until their pool is disposed. Region unload cannot release a clip still used by a surviving companion.

Unity content updates use prepared catalogs/bundles and build tooling. They do not deliver arbitrary new executable behavior to an existing player. Addressables documents a content-update build workflow, so asset updates must be treated as versioned build artifacts. [Addressables 2.10 update builds](https://docs.unity3d.com/Packages/com.unity.addressables@2.10/manual/ContentUpdateWorkflow.html).

Runtime tools can create definitions, placements, rule graphs, timelines, and supported UI layouts. They can select preimported assets. Importing FBX, compiling shaders, baking source lighting, or building Unity AssetBundles is not presumed available in a standalone app. Optional image/audio import can support explicitly tested formats, size limits, and licensing metadata; this is a separate capability, not a hidden claim of full Unity asset import.

Content packs are platform-targeted where asset formats require it. Desktop authoring export can queue an external Unity/CI content build for new art. The user sees “data-only publish” versus “asset build required” before export.

## Live editing policy

| Change | Application policy |
|---|---|
| Label, icon, theme token | Presentation-immediate after validation |
| Ability coefficient/timing | Next activation; current activation pins prior revision |
| Derived formula or maximum-resource policy | Pause, preview/recompute, commit or cancel |
| Quest graph or romance arc structure | Existing run pins revision; explicit checkpoint migration |
| Entity/item schema | Next session with migration |
| New primitive/control code | Rebuild player/authoring application |
| Required rig/asset dependency | Load and validate before switching; rebuild asset catalog if needed |

Live-session overrides are separate from authored defaults and visibly marked. “Apply to draft” is an explicit operation. A playtest adjustment cannot silently become a shipping balance change.

The application-policy table operates only after approved generation selection/activation, as specified in [30](30-Profile-Conformance-and-Runtime-Configuration.md). It does not override a campaign lock. User preferences and permitted difficulty/accessibility settings have their own saved overlay; authoring a new profile default is a separate operation. Feature manifest validation requires codecs and usable runtime editors for all enabled definitions, not merely a registered type name.

Retain old definition generations while an activation, quest run, save, or rollback policy requires them. A distribution build either includes compatible referenced revisions/assets or supplies a tested migration; pinning an ID is insufficient if its underlying data has been deleted. Garbage collection of archived revisions reports affected saves/packages and never runs merely because a newer version exists.

## Save envelope and capture protocol

Save envelope includes format version, game/profile ID, save UUID, timestamp, content lock/hash, module versions, entity identity map, clock/random state, and checksummed owner chunks. Each chunk declares owner, schema, required/optional status, and payload hash. Avoid serializing Unity native handles.

Include CampaignId, ProfileId/revision, creation-grant ledger, effective difficulty/assistance revision, protected story-tool sources, shared XP/actor reconciliation, evidence records, mission run/custody/debrief state and traversal support/airborne state where enabled. [29](29-Starting-Profiles-and-Campaign-Contracts.md) assigns each owner. Reject a different-profile save before constructing the active session. Profile changes are new campaigns or tested migrations, not arbitrary load-time substitutions. Deployment/extraction and local fall recovery are explicit persisted processes, not shortcuts around the save barrier.

Capture protocol:

1. Queue the save request and display pending status. Continue normal simulation and command admission while waiting for a naturally safe checkpoint; stopping commands first can prevent the action/scene from reaching safety.
2. When all participants report a compatible checkpoint, enter a simulation barrier, briefly stop new command admission, finish current atomic commits, and revalidate readiness. A save request never cancels an action, refunds a cost, advances recovery, clears a defensive window, or expires a combo. If readiness changed, resume and keep the request pending.
3. Capture immutable owner snapshots from one global transaction sequence, including required queued jobs and durable operation/roll results. Validate cross-owner references before leaving the barrier.
4. Leave the capture barrier while background serialization writes a temporary file in the destination directory. Gameplay resumes only if no independent pause/loading/error hold remains; completing a save never releases another owner's pause token.
5. Flush/verify checksum and atomically replace the target where the platform supports it, retaining the prior valid generation. Otherwise use a documented platform save adapter with equivalent recovery semantics.

Disk-full, interruption, or checksum failure preserves the last valid save. Never report success before the platform adapter confirms durable completion according to its contract.

Normal checkpoint policy is distinct from full suspend. Full suspend is an optional certified capture mode, requiring codecs for active actions and claim ownership, reservation owners, combo tokens/input clock mapping, in-flight deliveries, aim/recoil/shot RNG, status pulse schedules, life identities, boss phases, and all required jobs. It must also define physics/traversal restoration tolerances. If any enabled capability cannot suspend, offer the last completed checkpoint or a pending natural save; never quietly cancel unsupported state to claim success. Autosave requests coalesce rather than filling an unbounded queue.

[Optional tactical pause](32-Optional-Real-Time-Pause-and-Surprise.md) does not grant full suspend. An unsafe paused save explicitly waits for the player to resume natural progress or cancel the request; the save service never auto-resumes. Safe paused captures retain effective policy and relevant combat/surprise consumption state. Ordinary checkpoints exclude unexecuted planning drafts and say so. A certified suspend additionally restores planning/hold/input-epoch state into a load-confirm hold, with no automatic replay of stale device events. Required async save completion/error reporting uses the live control plane rather than the frozen gameplay queue.

An encounter checkpoint states whether failure rolls the whole campaign state back or commits a retained-loss/recovery policy. Inventory, XP, quest facts, relationship memories, title grants, loot claims, encounter generation, and random outcomes follow the same chosen generation. Saving and retrying are not interchangeable. Proc attempts/chance rolls, loot results, primer consumption, and defeat credits survive capture and retries without reroll or duplication. See [continuity](27-Encounters-Bosses-and-World-Continuity.md).

## Load protocol and migrations

Inspect compatibility before mutating the active session. Resolve the recorded content lock or an approved migration. Back up the original save. Migrate pure data into a new candidate envelope, validate all chunks and cross-references, then construct owners in a non-running state. Restore entities and owner state, reconcile source grants, bind views, and only then activate subscriptions/commands.

Support explicit migration chains for released schema versions. Initial support policy targets the previous two shipped major save formats, with longer-lived migration utilities when a product promises them. Version numbers alone do not prove compatibility. Every released fixture is retained for regression tests.

Removing required gameplay content blocks normal load and identifies the missing package. Optional cosmetic content may use declared fallbacks. Optional module chunks are preserved as opaque data only if the module manifest declares that safe; unresolved required effects still block load. An explicit recovery import can quarantine missing items or unresolved arcs into a separate recovered save. It never overwrites the original or silently changes a romance commitment.

## Mods and collaboration

First mod tier is data-only packs using installed primitives and prepared compatible assets. No arbitrary assembly loading or C# evaluation is part of that tier. Package limits bound file count, size, rule complexity, and reference traversal. Reject paths outside the package/workspace roots. These are concrete requirements for loading user content, not a substitute for a separate platform distribution review.

Mod patches declare target ID, expected base hash, changed fields, and conflict resolution. If two patches change the same field, the author selects a resolution or supplies an explicit compatibility patch. Save metadata records the chosen package lock.

Team authoring uses canonical files and source control. Stable graph/node IDs make merges possible. A three-way merge UI distinguishes value changes, deletions, and moved presentation layout. Initial collaboration is file-based with conflict detection; simultaneous cloud coauthoring is optional future scope.

## Authoring and player UX

Packages shows installed modules, content dependencies, hashes, version compatibility, asset-build requirements, and affected saves. Export produces a report and package artifact. Save Browser shows character/location, content compatibility, and recovery choices without asking users to read raw JSON.

Migration preview reports specific changes: three removed item definitions mapped to replacements, one quest kept on an old revision, or one required package unavailable. Players should never see a vague success message for a partially discarded campaign.

## Performance, failure cases, acceptance

Serialize off the main thread from immutable snapshots; capture still has a measured budget. Use chunk compression only after profiling, and keep checksums independent. Reference fixture: 10,000 definitions, 5,000 persistent entities, 200 quest runs, 100 significant relationship pairs, and 1,000 item instances.

SAVE-01 interrupts each write stage and recovers the previous generation. SAVE-02 loads all released migration fixtures. SAVE-03 rejects missing required content before replacing the active session. SAVE-04 preserves quest rewards and relationship commitments around checkpoints. SAVE-05 applies each live-edit class correctly. SAVE-06 balances asset leases across streaming and previews. SAVE-07 reports mod conflicts without silent last-write-wins. SAVE-08 proves an IL2CPP build can load a new data-only definition using existing primitives. Foundation in P1; integrated migrations in P3; distribution/mod hardening in P4.

SAVE-09 requests a save during attack recovery, parry, armed charge, harmful status, and combo handoff without changing gameplay eligibility. SAVE-10 captures after a parent impact but before reaction/objective dispatch and restores each job exactly once with its original roll and ancestry. SAVE-11 verifies a supported suspend restores every owner/claim/reference or refuses capture before replacing the old save. SAVE-12 retries a defeated boss and a relationship scene under the selected checkpoint policy with coherent rewards, facts, and memories. Publication tests must also retain the old generations referenced by pending reaction chains and combo continuations.
