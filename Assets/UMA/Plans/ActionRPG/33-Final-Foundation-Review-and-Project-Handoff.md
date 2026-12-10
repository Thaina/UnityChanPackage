# Final Foundation Review and Future-Project Handoff

[Index](README.md) · [General plan](00-General-Plan.md) · [Implementation plan](31-Phased-Implementation-Plan.md) · [Optional pause contract](32-Optional-Real-Time-Pause-and-Surprise.md) · [Evidence](22-Sources-Glossary-and-Project-Evidence.md)

**Review revision 5 — 2026-10-26. Planning only.** This review reconciles the system plans and three profile catalogs with the reviewed implementation backlogs, then adds optional real time with pause and surprise auto-pause. The engine will be implemented later in another project. No source implementation, Unity asset, package installation, scene setup, running prototype or runtime test is part of this task.

## Specification authority and delivery discipline

Plans 02/03/20 define shared ownership, typed rules and transaction contracts. Plans 24–27 define action integration, aiming, actor lifecycle and encounter continuity. Plans 29/30 define profile composition and complete field/provider coverage. Plan 32 owns the pause-specific contract. Profile catalogs own their numbers, lore, content and layouts. Plan 31 and Implementation/01–03 assign delivery and verification; they cannot silently redefine gameplay semantics.

If a delivery review exposes a missing owner, editor, operation or content path, update the owning specification and its workflow/fixture as well as the backlog. A mock/reduced validation derivative keeps its own namespace and differences. It cannot export an incomplete production profile, strip required grants or pass a complete acceptance specification. “Specified,” “implemented,” “verified in preview” and “verified in target build” remain distinct.

The previous [implementation audit](Implementation/04-Implementation-Review-and-Dependency-Coverage.md) resolved 20 planning findings. Those decisions remain in force. This final pass brings their early World/Titles/source/UI/build handoffs back into the main system documents and records the new cross-system pause obligations here. Numeric combat/progression/romance catalogs are not rebalanced by this review.

## Foundation decisions to preserve in implementation

1. One mutable owner per state, stable entity/life/source/operation identity, and explicit contract dependency direction. Core composes owners; it is not a global gameplay database.
2. Atomic prepare/validate/apply operations commit resources, state and required follow-up jobs together. UI/audio callbacks report consequences, never guarantee them. Bounded delayed work retains ancestry and deterministic claim identity.
3. One simulation schedule and one physics-step coordinator. Timestamped input, action microseconds, simulation ticks and calendar time have explicit mapping. Presentation and wall time cannot silently enter gameplay calculations.
4. A control plane that survives gameplay pause. Pause tokens, lifecycle holds and planning revisions have release authority and generation checks. Paused does not mean safe for capture, respec, migration, collider replacement or travel.
5. Immutable definition generations, separate publication/activation, retained revisions and safe staged migrations. Profile creation and source reconciliation are idempotent across retry and view rebuild.
6. Every advertised field has runtime UI Toolkit editing, defaults/provenance, validation, undo/reopen and a real-runtime fixture at its first usable milestone. A serializer, JSON escape hatch or late polish task is insufficient.
7. Player screens read permitted queries and submit authorized commands. Author diagnostics cannot leak hidden threats, evidence, intentions or relationship state into retail bindings.
8. Optional player settings remain configurable when their default is off. Omitted capabilities are different and cannot be enabled without their provider/asset/codec/control closure. Global optional modules may still be mandatory for a selected profile.
9. Checkpoint saves and certified full suspend are different products. All owners share one captured generation and recovery policy. Required pending jobs survive; unsupported state cannot be canceled just to produce a save.
10. “AAA” remains an evidence standard: responsive controls, coherent rules, readable animation/audio, observed agency and enjoyment, accessible tools, reliable saves, real content and measured performance. Document completeness alone cannot certify it.

## Reconciled system-to-delivery map

Every row includes owner codecs, failure cleanup, prepared assets where needed and the selected build's actual evidence. The “first handoff” column does not imply that all later subcases have passed.

| Source system | Implementation / runtime UI Toolkit contribution | First handoff and later proof |
|---|---|---|
| [Core/identity/transactions](02-Core-Architecture.md) | ENG.01/02/04/05; UI.01/06/20 | M1 kernel; M2 content/creation contracts; M3 real grants |
| [Rules/definitions](03-Definitions-Rules-and-Effects.md) | ENG.03/04; UI.02 typed forms, formulas, curves, conditions/effects | M1–M2 real controls; each new primitive carries its own field coverage |
| [Stats/progression](04-Stats-and-Progression.md) | ENG.08/23, HBW.14; UI.07/20 | M2 numeric baseline; M3 builds; M8 actual expanded reward reachability |
| [Actor/status lifecycle](26-Status-Control-and-Actor-Lifecycle.md) | ENG.07/09/23; UI.09 and claim views in UI.08 | M2 sources/status forms; M4 real combat/life integration |
| [Items/custody/economy](08-Items-Equipment-and-Economy.md) | ENG.10/23, HBW.05; UI.07/12/19 | M3 actual item/ammo/grant owner; M5 services and quotes |
| [Titles](23-Titles-and-Reputation-Rewards.md) | ENG.24; UI.07, then HBW.05/UI.12 | Actual owner/codec/stat effects M3; recognition/acquisition integration M5 |
| [Abilities](05-Abilities-Skills-and-Spells.md) | ENG.12; UI.08/16 | M3 runner and action tables; M4 real delivery/timeline/animation |
| [Combat/motor/camera](06-Combat-Movement-and-Camera.md) | ENG.11/13/14; UI.08/10/11/14 | M3 motor; M4 authoritative impact/shot and readable player feedback |
| [Hit links/combos](24-Combat-Integration-Procs-and-Combos.md) | ENG.15/16; UI.08/09/20 | M4 real proc/armed/timing/claim tests, with pinned generations |
| [Stat-driven aiming](25-Aiming-and-Stat-Driven-Handling.md) | ENG.14; UI.10/14 | M3 formula preview only; M4 actual ShotSolution/reticle/obstruction |
| [World/navigation/rest](12-World-Exploration-and-Construction.md) | ENG.22, HBW.01/02; UI.11/19 | M2 identity; M3 spatial/navigation before actors; M4 arena/material/rest; M5 region continuity |
| [Encounters/bosses](27-Encounters-Bosses-and-World-Continuity.md) | ENG.18; UI.11/20 | M4 encounter/run/reset/pressure; M5 campaign consequences |
| [AI/perception/party/social](09-AI-Companions-and-Factions.md) | ENG.17/30, HBW.05/07; UI.11/12/13/22 | M4 enemy/player sensing; M5 party/social baseline; M6 full companion behavior |
| [Narrative/evidence](11-Quests-Dialogue-and-Narrative.md) | HBW.04/06/15; UI.12/16/19 | M5 real quest/evidence migration; M6 complete opening outcomes |
| [Relationships](10-Relationships-and-Romance.md) | HBW.08/12/13; UI.13/16 | M6 early consent/lifecycle; M8 actual optional full arcs/continuations |
| [Animation/audio/scenes](07-Animation-Audio-and-Presentation.md) | ENG.21; UI.08/16 | M4 action playback/cues; M5 scene/voice; M7 production assets |
| [Characters/UMA](16-Characters-and-UMA-Integration.md) | ENG.11/25; UI.07/16 | M3 prepared provider; M4 selected UMA; M9 support matrix/companions |
| [Player UI/access/localization](14-Player-UI-and-Accessibility.md) | ENG.26; UI.14/17/19/22 | M1 localization contract; M2–M3 independent settings/forms; M6 complete opening screens |
| [Content/save/mods](15-Content-Persistence-and-Mods.md) | ENG.05/06/27, HBW.15; UI.05/18 | M2 locks/staged saves/packages; M5 actual migration/patch; M8 expansion; M9 compatibility |
| [Runtime authoring/preview](13-Runtime-Authoring-UI.md) | ENG.28; UI.01–UI.22 | M1 shell; M2 real isolated runner; editor with each domain; M7–M9 hardening |
| [SDK/build/packaging](17-SDK-Packaging-and-Extensions.md) | ENG.04/19/20; UI.06/18 | M1 AOT/build baseline; M2 distribution; M9 external extension/install proof |
| [Profiles/campaigns](29-Starting-Profiles-and-Campaign-Contracts.md) and [conformance](30-Profile-Conformance-and-Runtime-Configuration.md) | ENG.05/23, all selected owners; UI.06 plus actual domain forms | G6 complete opening manifest; G8 expanded HB; M10 other profiles |
| [Pause/control/orders/surprise](32-Optional-Real-Time-Pause-and-Surprise.md) | ENG.29/30; UI.21/22 and domain forms | M1–M2 control/policy; M3 input; M4 real player/orders/surprise; M5–M6 party/world; M9 both on/off |

Core receives state-participant contracts before concrete Persistence/domains; World supplies persistent identity before view binding; Actors and Stats share prepared-operation contracts before cross-owner implementations; source-grant integration coordinates existing owners. These are stage dependencies as well as an acyclic package graph. A later stage within a work package cannot be used to pretend an earlier gate had its required provider.

## Gaps resolved in this final pass

| Finding | Resolution |
|---|---|
| Tactical pause was a short squad feature without a complete mode contract | Independent manual, menu and surprise options, player plus authorized party orders, live-orders alternative and eight-combination tests |
| Pause/resume could deadlock in the frozen gameplay queue | Live bounded control plane with generation/authority checks and explicit allowed operations |
| Bulk control requests could starve Resume or a required safety hold | Bounded queue/drain/hold limits, reserved priority path and fail-closed error hold |
| “Paused” could mean different clocks for each module | Shared freeze matrix includes physics, status/regen, aim, AI, world, mission clocks, scenes and async installation |
| One menu could resume another safety hold | Owned tokens, coalesced reasons, explicit resume/acknowledgement and remaining-blocker feedback |
| A queue could grant free actions or perfect grades | Intent-only planning, real command adapters, normal claim priority, bounded busy waits and input/charge rearm semantics |
| Ordered charge/channel/toggle actions lacked a hardware hold or release source | Explicit style parameters executed by the normal runner, bounded channel duration, desired toggle state and supported-adapter validation |
| Surprise could imply omniscience or undoing damage | Legitimate pre-signal awareness, observed-warning versus after-contact paths, unknown-attacker filtering and no rollback |
| Persistent hostility or many projectiles could trap the player in repeated pauses | Combat episode identity, once-per-rule consumption, coalescing and simulation-time rearm after true disengagement |
| Pause could improve aim or allow free camera scouting | Frozen AimPresentationFrame/RNG, pending target, normal resumed turn penalties and authorized visibility snapshot |
| Save completion could unpause gameplay or silently wait forever | Capture holds separate from gameplay holds; explicit waiting-for-resume UI; no unsupported suspend |
| Older module summaries placed World/Titles too late | Main plans now match M2 World identity and M3 Titles/source/UI handoffs |
| Localization, avatar, package/save and preview work was clear only in the backlog | Main system specifications now name those same runtime contributions and delivery boundaries |
| Optional meant both absent package and disabled setting | Profile manifests and index distinguish installed-off player support from unavailable capability |
| An ordinary options hold could bypass disabled tactical settings | Core checks reason-specific authority; ordinary lifecycle pause alone does not grant planning permission |
| Prior project evidence could be mistaken for the implementation destination | Explicit future-project handoff; no source/assets/packages/build work in this repository |

## Adversarial cross-system review cases

These are future executable obligations, not tests run by this review. Use the same recorded initial state and expected owner changes across the relevant families.

| Sequence | Required outcome / evidence |
|---|---|
| Tick N: observed enemy commits a windup, surprise hold begins; hit scheduled N+2 | Finish N coherently, no N+1 while held; no damage erased; normal action resumes, PAUSE-02/13 |
| Tick N: hidden instant hit commits damage plus proc/objective jobs | End-tick pause retains damage; jobs stay due no earlier than N+1 and execute once after resume, LINK/SAVE/PAUSE-16 |
| Perfect edge accepted, then pause and new Heavy presses | Existing token survives; paused presses create no grade or extra spend; fresh running input uses mapped time, COMBO/PAUSE-10 |
| Armed charge, last arrow/consumable and two competing orders | Existing reservation retained; drafts reserve nothing; normal stable arbitration accepts only affordable valid actions, ITEM/PAUSE-06/07/11 |
| Dexterity change preview, tactical camera orbit and unseen attacker | Preview does not mutate active aim; no RNG/settling gain or hidden target reveal, AIM/PARITY/PAUSE-12/14 |
| Player downed by first surprise hit while ally remains active | Normal LifeId/bleed-out/party permissions; freeze cannot revive or permit player's combat power, LIFE/PAUSE-17 |
| Wildsong falls while a menu pauses; avatar/path job completes | No support/collider/motion installation, token refresh or free grounding; legal resume uses actual resource state, CHAR/PROFILE/PAUSE-05/09 |
| Paused unsafe save, focus loss, write completion of an earlier capture | Explicit pending safety; no hold released by save completion; last good save remains usable, SAVE/PAUSE-03/18 |
| Content candidate published while action, job or quest is active | Locked generation preserved; compatible explicit activation/migration only; order previews revalidate, SAVE/PARITY |
| Region unload with boss defeat, source removal and pending social report | Identity/run/claim ledgers remain; no reward/proc/title duplication or premature knowledge, WORLD/ENCOUNTER/TITLE/NAR |
| Responsible closure imported into expanded Hearthbound without romance or companion | Actual unique civic/recovery rewards can reach L10; no automatic missing-XP grant or mandatory repair/romance, V.26 |
| New runtime field, provider or order adapter introduced without control/codec | Export fails with an actionable route; hidden fields and raw JSON do not meet the promise, PARITY/PAUSE-20 |

For pause traces record requested input time, admitted boundary tick, source operation, pre-signal awareness permission, consumed rule/episode key, active holds, input epoch, planning revision, actual order accept/reject and resulting owner revisions. Retail traces are filtered; author traces preserve causal evidence. A timestamp alone is not proof that every provider stopped.

## Remaining work that is deliberately not hidden

The specifications do not supply production C# APIs, schemas/codecs, prepared rigs/world assets, expanded nonromantic quest reward rows, localization translations, voice performances or measured usability. Those are explicit work-package deliverables. In particular, Hearthbound's L10 reward ledger must be populated and traversed, both optional romance arcs must contain the advertised playable inventory, and all required provider mappings must exist before their gates pass.

M0 must choose/prove the motion/contact/physics-loop integration, timestamp handling under pause/hitches, runtime controls, AOT registration, asset provider and checkpoint model in the eventual project. Proposed Windows/offline/URP and prepared-humanoid defaults remain planning assumptions until that project's scope audit confirms them. Existing package presence in UMA is not evidence that another project has a renderer, Localization, Addressables, navigation or UMA installed. Selecting equivalent adapters must preserve the same contracts.

Co-op, arbitrary full suspend, advanced construction, additional platforms and expanded campaign production retain separate funding and certification. Their absence is not a gap in the declared first product, but a required-profile feature cannot be moved into that list to pass a release. Pause support adds real work and must be re-estimated; the shared CPU/UI budgets cannot be enlarged by giving each new module its own unaccounted allowance.

## Future implementation project entry checklist

1. Carry the complete Plans tree and its source links/revision record into the selected project. Preserve profile IDs, numeric catalogs, acceptance IDs and scope distinctions. This task creates no new project now.
2. Record the actual Unity 6.3+ patch, source snapshot, target/backend, renderer, package lock, asset rights and supported providers. If UMA is chosen, verify the actual installed UMASettings with a valid YAML header before decoding and record its version. Do not copy historical tested-version claims.
3. Run the M0 spikes, including RISK.09, before committing to a package API or large content-production schedule. Write retain/replace decisions and revised capacity estimates.
4. Build the kernel/control plane, schema/control registry, state/asset lifetime contracts and minimal AOT player/authoring build. No domain can become a hidden scene-script exception to the owner model.
5. Deliver each runtime service with its actual UI Toolkit forms, codec, fixture and stage evidence. Use reduced validation manifests honestly until full Hearthbound opening closure at G6.
6. Require the real action laboratory, pause on/off cases and authoritative stat/aim results at G4 before increasing world/content scope. Do not substitute cinematic demos or calculated tooltips.
7. Complete the opening, expanded scope where selected, migrations, production presentation, observed author/player workflows, access and performance gates. Keep unmet evidence pending and retain original saves during repair.

## Review outcome

The identified ownership, dependency, runtime-configuration, pause and delivery contradictions have been addressed in the owning plans and backlogs. No implementation gate is marked complete. The evidence file records actual document checks separately from the unexecuted runtime suite. A solid foundation here means explicit contracts and falsifiable tests; the future project must prove them before relying on them for production.
