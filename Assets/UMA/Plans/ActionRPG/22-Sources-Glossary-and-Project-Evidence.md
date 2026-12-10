# Sources, Capability Evidence, Glossary, and Project Record

[Index](README.md) · [General plan](00-General-Plan.md)

## Evidence status

Prepared on 2026-10-26. This is a proposed product/architecture plan grounded in read-only project inspection and selected primary sources. Numerical defaults, workloads, staffing, schedules, game examples, and acceptance targets are original design proposals. They are not measurements of an implemented RPG framework.

The [profile library](Profiles/README.md), introduced in revision 3 and reconciled with the main plans in revision 4, contains original settings, characters, quest plots, UI layouts and configurable numerical models. These are authored proposals, not additional claims about the reference games or unpublished Unity capabilities. Existing official API evidence remains subject to the installed-version implementation gates. Profile-specific providers, assets, complete campaign content and performances are planned work.

Official documentation establishes API intent; successful compilation and behavior in the exact installed Unity patch remain implementation gates. Some documentation pages render dynamically or were accessible only through search excerpts. GDC Vault redirected to maintenance during direct access, so claims here rely only on retrieved session descriptions, not unseen talk contents.

## Game-design sources

| Source | Supported observation | How used |
|---|---|---|
| [Nintendo: Tears of the Kingdom developer interview, chapter 5](https://www.nintendo.com/au/news-and-articles/ask-the-developer-vol-9-the-legend-of-zelda-tears-of-the-kingdom-chapter-5/) | Developers describe experimentation, intuitive rules, and unexpected player solutions; search excerpt retrieved | Basis for consistent interaction rules; full-page direct fetch failed |
| [Nintendo: developer interview introduction](https://www.nintendo.com/th/interview/totk/index.html) | Developers discuss revisiting a known world and expanding traversal freedom | Context for exploration/profile design |
| [BioWare: Inquisition update](https://blog.bioware.com/2014/07/22/dragon-age-inquisition-update/) | Relationship response to actions and emotional consequences were production goals | Basis for connected companion/narrative design |
| [BioWare: Dragon Age Keep](https://blog.bioware.com/2013/08/28/the-dragon-age-keep/) | Historical world state includes companions, romance, and major decisions | Basis for persistent relationship/fact modeling |
| [CD Projekt RED: quest-design session description](https://www.gdcvault.com/play/1028897/10-Key-Quest-Design-LessonsStartup) | Abstract names emotional impact, narrative structure, choices/consequences, novelty, and production effectiveness | Research lens only; full talk not reviewed |
| [CD Projekt RED: living-world session description](https://www.gdcvault.com/play/1023867/The-Living-World-of-The) | Abstract discusses economy, loot, progression, and rewarding activity beyond the main quest | Context for coherent economy/exploration; direct site under maintenance |
| [EA: Mass Effect 3 official manual](https://eaassets-a.akamaihd.net/eahelp/manuals/mass-effect-3-manuals_Microsoft%20XBOX360.pdf) | Documents combat and squad power commands | Basis for squad-profile requirements; retrieved manual excerpts |
| [Xbox: Fable](https://www.xbox.com/en-US/games/fable) | Official announced positioning emphasizes identity, reputation, and consequences | Upcoming-game inspiration; no claim of shipped quality |

The plan does not rank these games scientifically or claim their mechanics are universally optimal. Its fun pillars and profile choices are design inferences to evaluate through playtesting. Original characters Mara and Ilyan and the Broken Crossing quest are illustrative framework content, not material from the reference games.

## Unity capability sources and verification gates

| Capability | Primary source | Planning conclusion / gate |
|---|---|---|
| Runtime UI data binding | [Unity 6.3 runtime binding](https://docs.unity3d.com/6000.3/Documentation/Manual/UIE-runtime-binding.html) | Supported foundation; test chosen models/property bags in IL2CPP |
| Data sources and change tracking | [Unity 6.3 data sources](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-data-binding/uie-runtime-binding/define-data-source) | Use presentation models and explicit change tracking; profile actual binding cost |
| World-space UI | [Unity 6.3 world-space creation](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-support-for-runtime-ui/world-space-ui/create) | Versioned documentation exists; verify exact patch/input/render path before adoption |
| GraphView | [Unity 6.3 GraphView API](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Experimental.GraphView.GraphView.html) | Editor API; standalone graph/timeline controls are custom scope |
| Playables | [Unity 6.3 Playables API](https://docs.unity3d.com/6000.3/Documentation/Manual/Playables.html) | Candidate runtime animation graph foundation; timing/rig quality needs spike |
| Addressables updates | [Addressables 2.10 update builds](https://docs.unity3d.com/Packages/com.unity.addressables@2.10/manual/ContentUpdateWorkflow.html) | Prebuilt asset content and update pipeline; no assumption of runtime code/native import compilation |
| Timestamped input delivery | [Input System 1.20 event queue](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.20/manual/timing-input-events-queue.html) | Event time can differ from callback processing time; preserve timestamps for combo grading. Retrieved minor-version docs identify 1.20.1; project declares 1.20.0, requiring an installed-version spike |
| World-to-screen projection | [Unity 6.3 Camera.WorldToScreenPoint](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Camera.WorldToScreenPoint.html) | Foundation for reticle projection; screen-to-panel, viewport, scale, and timing correctness remain adapter work |

Do not infer support for arbitrary runtime UXML/USS parsing, full native asset import, Editor graph controls, complete screen-reader integration, or every language's shaping from the existence of UI Toolkit. These are explicitly bounded or require proof in the platform matrix. Unity 6.3 is the minimum baseline; features requiring later versions must either remain optional with a declared newer minimum or wait for a deliberate baseline change.

## Read-only checkout observations

| Item | Observed value / evidence |
|---|---|
| Project | `C:/GitHub/UMA/UMAProject` |
| Applicable instructions | [Root AGENTS.md](../../../../AGENTS.md) |
| Unity | `6000.3.26f1`, revision `de8167e7440c`, from [ProjectVersion.txt](../../../../ProjectSettings/ProjectVersion.txt) |
| Installed UMA asset | [UMASettings.asset](../../InternalDataStore/InGame/Resources/UMASettings.asset) |
| Asset format check | Leading bytes matched `%YAML 1.`; decoded header confirmed `%YAML 1.1` and Unity `%TAG` |
| UMA version | Asset field `UMAVersion: 3.1.5`; source fallback not used |
| Preferred override search | No `*UMAProjectSettings*` file returned in the scoped Assets search |
| Manifest | [Packages/manifest.json](../../../../Packages/manifest.json) |
| Relevant declared packages | Addressables 2.10.3; AI Navigation 2.0.15; Animation Rigging 1.4.1; Cinemachine 3.1.7; Input System 1.20.0; Timeline 1.8.13; Test Framework 1.6.0 |
| Render packages | URP and HDRP 17.3.0 declared; active rendering setup was not verified; URP is a proposed reference profile |
| Localization | Unity Localization was not listed in the inspected manifest; adapter/package selection is future work |
| Existing plan location | `Assets/UMA/Plans`; this plan set is in its `ActionRPG` child folder |
| Runtime test status | No Unity launch, compilation, gameplay test, performance capture, or provider certification performed for this documentation task |

Future tests must reverify actual installed settings and Unity version, record the tested project, and use the current main project when Unity is closed. Do not treat this dated observation or an unsynchronized isolated project's version as a later test result.

## Glossary

| Term | Meaning in this plan |
|---|---|
| Framework | Reusable gameplay/runtime/tools product built on Unity |
| Module | Installable code capability with declared contracts and state ownership |
| Content package | Versioned definitions/localization/catalog references using installed code |
| Definition | Immutable reusable description of content or rules |
| Instance | Mutable state of a particular actor, item, effect, quest, or relationship |
| Generation | Validated immutable collection of compiled content revisions |
| Primitive | Registered small behavior or query from which content is composed |
| Capability | Contract a module provides and another module/content may require |
| Command | Intent to change state, validated before commit |
| Query | Read-only request, often with an explanation of results |
| Event | Notification of an already committed outcome |
| Transaction | Bounded prepared changes committed together across state owners |
| Barrier | Stable scheduler point used for commit or coherent save capture |
| Source grant | Effect/ability contribution owned by a particular item/title/progression source |
| Idempotent | Repeating the same operation does not repeat its side effects |
| Provenance | Recorded origin of a value, rule, fact, or effect |
| Snapshot policy | When an input value is captured versus reevaluated |
| Semantic socket | Stable role such as cast.right mapped to a provider-specific attachment |
| Authoring build | Standalone desktop application for editing/testing content |
| Player build | Game application exposing only approved player tools/settings |
| Profile | Coherent selection of modules, rules, content presets, and UX policies |
| AOT/IL2CPP | Ahead-of-time build constraints requiring explicitly supported types/code paths |
| P0–P5 | Delivery phases defined in the production roadmap |
| ImpactRecord | One adjudicated attack contact with defense, actual damage, life identity, and ancestry |
| Proc / linked skill | Configured reaction to an eligible outcome; new activation, armed release, or follow-up opportunity |
| Internal cooldown / ICD | Stable trigger-specific throttle that starts at the declared commit and survives source toggling |
| Reaction job | Durable, idempotent follow-up prepared with its cause and dispatched on a later eligible tick |
| Combo edge/token | Authored transition rule / accepted timestamped input and grade awaiting legal handoff |
| Primer | Status-owned interaction token that a detonator consumes atomically; distinct from reusable Wet condition |
| LifeId | Actor life incarnation distinct from persistent identity and visual generation |
| Action claim | Actor-owned permission to occupy conflicting movement/body/hand/aim/interaction channels |
| Parameter binding | Typed, unit-validated stat/formula connection to a registered gameplay consumer |
| ShotSolution | Committed aim/weapon/muzzle/dispersion result used to deliver the actual shot |
| AimPresentationFrame | Read-only aim state and provenance projected by UI Toolkit |
| Encounter generation | Explicit reset incarnation with declared reward eligibility; not a scene reload |
| ProfileDefinition | Typed selection of owner presets and required capabilities, locked to a campaign revision |
| Creation grant | Starting content entry applied once to a campaign/actor through a stable ledger key |
| EvidenceRecord | Observed/reported source information, separate from inference, authored truth and NPC knowledge |
| MissionRunId | Narrative-owned deployment/objective/extraction/debrief execution identity |
| Damage budget | Mitigated incoming quantity conserved through typed shield resource conversion and health spillover |
| Airborne episode | Traversal state interval whose tool eligibility resets only through declared support/grounding rules |

## Document verification record

Revision 1 structural checks on 2026-10-26 covered the original 25 Markdown files. Local link targets resolved, code fences were balanced, and all five fenced JSON examples parsed successfully. The acceptance-reference check found 122 owner-defined acceptance IDs and no undefined references, including abbreviated references such as STAT-03/04. These are historical pre-review counts.

Independent arithmetic checks confirmed Stormlance's full-charge Wet result of 60 and minimum-charge Wet result of 30, the health examples of 249.48 and 258.72, and the 10 ms sum of the proposed main-thread subsystem allocations. A consistency review clarified tick quantization, retention of referenced content generations, and the separate authority requirements for optional co-op.

These checks validate documentation structure and example consistency. They do not demonstrate implemented gameplay behavior, performance, Unity compilation, accessibility compliance, or successful UMA integration.

Revision 2 reviews all original files and adds plans 24–28. The [integration audit](28-Integration-Audit-and-Release-Gates.md) records findings and their resolution. Structural checks covered 30 Markdown files, 302 local links, eight valid fenced JSON examples, balanced code fences, and 210 owner-defined acceptance IDs with no unresolved references (including abbreviated IDs). No empty section headings or scanned obsolete save/slot-cooldown wording remained.

Seventeen independent arithmetic checks and eight input-boundary checks passed for the documentation examples: Strength damage 37/70, Stormlance 60/30, maximum-health examples, Dexterity settling/sway/spread, Crescent duration, chain stamina, and subsystem CPU allocations. Review explicitly separates the 0.24-second continuous aiming example from the authoritative 15-tick/0.25-second fixture. These are calculations and document checks, not tests of an implemented solver or input system. All 210 gameplay/tool acceptance specifications remain planned rather than passed.

Revision 3 adds the profile library, seven Markdown documents for each of Hearthbound, Frontier Company and Wildsong, and shared plan 29. It updates the affected parent modules, roadmap, workflows and traceability rather than isolating integration fixes in the new folders. Recursive structural checks on 2026-10-26 covered all 53 Markdown files, 446 local links resolved relative to their owning documents, nine parsed JSON examples, balanced code fences, nonempty headings and 266 owner-defined acceptance IDs with no undefined references. Historical revision 1/2 counts above are retained as earlier observations.

The numerical review passed 326 documentation assertions. These include all 12 background sums and creation bounds; 54 talent nodes, prerequisite references and three 12-point tracks per profile; 18 displayed cumulative XP thresholds and every intermediate level's monotonic/integral threshold; opening and cap point budgets; health/resource/damage/aim examples; combo costs; typed shield conversion conservation; jump/glide quantities; exclusive-end Burning pulses; powered-burst cadence; and the authored positive relationship-event budgets. Calculations exposed and corrected Wildsong's L8 threshold to 1,400 XP and aligned the shield parry interval with its entry duration. A qualitative integration pass also closed missing counter producers, primer consumers, controls, supply caps, companion depletion behavior and safe-recovery token semantics.

The current checkout evidence was reverified for this revision: project `C:\GitHub\UMA\UMAProject`, Unity `6000.3.26f1` (`de8167e7440c`), installed UMASettings `UMAVersion: 3.1.5` after positive Unity YAML header validation. Only plan Markdown was intentionally authored. No Unity build, gameplay, performance, accessibility or provider test was run. The 266 acceptance specifications remain planned implementation obligations; passing documentation assertions does not mark any runtime gate passed or certify AAA quality.

### Revision 4: profile conformance verification

The review on 2026-10-26 adds shared plan 30 and an eighth document in each profile folder: its runtime configuration and feature coverage map. It reconciles publication versus campaign activation, state ownership, action inputs, companion resources/builds, protective effects, opening progression, traversal fixtures, character presentation and optional romance gameplay across the parent modules and all three profiles. Earlier revision counts above remain historical records.

Recursive structural checks covered 57 Markdown files, 518 local links, nine valid fenced JSON examples, balanced code fences, nonempty headings and 278 owner-defined acceptance IDs without unresolved references. All three profile indexes resolve their eight documents. The existing 326 arithmetic/reference assertions passed again with Frontier Company's revised XP distribution; its total remains 750.

An additional 215 conformance assertions passed. They checked all 54 named talents against their configuration maps and prerequisite-level ordering; 76 feature-family map rows; runtime input and author-privilege declarations; all 30 unique romance quest entries and their five ordered stages per candidate; the six candidate rosters and player eligibility; optional quest XP/currency budgets; six timed combo edges; pre-encounter combo affordability; steady-glide geometry and resource limits; fractional aura costs; and protection/shield damage-budget conservation. The romance duration arithmetic is an authored production target, not measured playtime. Feature-family rows are indexes; implementation validation must still traverse every enabled leaf feature and editable field.

Project/version evidence was rechecked in the current checkout: `C:\GitHub\UMA\UMAProject`, Unity `6000.3.26f1` (`de8167e7440c`), installed `UMASettings.asset` with `UMAVersion: 3.1.5`, decoded only after positive Unity YAML header validation. This revision intentionally changes Markdown only. No Unity launch, compilation, player build, runtime UI interaction, accessibility evaluation or performance capture was performed. All 278 acceptance specifications, including PARITY-01 through PARITY-12, remain implementation obligations; document consistency is not runtime feature support or AAA certification.

### Implementation plan revision 1

The 2026-10-26 [phased implementation plan](31-Phased-Implementation-Plan.md) and its three backlog/evidence appendices add delivery detail without marking any implementation milestone complete. M0–M10 refine the existing P0–P5 roadmap, starting with the core engine and Hearthbound. The plan separates the action laboratory, opening, expanded starter and later campaign; dependencies include runtime UI Toolkit editing, persistence, presentation and target-build validation with each feature.

Structural checks now cover 61 Markdown files, 559 local links, nine valid fenced JSON examples and the same 278 domain acceptance IDs, with no unresolved references, unbalanced fences or empty headings. The implementation documents define 11 milestones, 10 gates, eight risk spikes, 21 engineering packages, 15 UI Toolkit packages, 16 Hearthbound packages and 22 fixture families. A separate 343-check review verified their identifiers/references, explicit predecessor graph without cycles, phase-duration partitions and repeated numerical budgets. The earlier 326 numerical/reference and 215 profile-conformance assertions also passed again; these remain documentation checks.

Official Unity 6.3 runtime-binding, UI Document and GraphView documentation was rechecked for the implementation plan's narrow UI foundations and linked at the relevant claims. Runtime binding and prepared UI documents do not supply the custom graph/timeline, undo, validation or AOT evidence automatically. All selected providers and controls still require exact-build proof.

Current checkout observations were reverified before document validation: project `C:\GitHub\UMA\UMAProject`, Unity `6000.3.26f1`, installed UMA `3.1.5` from the settings asset after positive Unity YAML header validation. No Unity asset, source implementation, build or runtime test was produced by this planning task. Schedule blocks, staffing reserve, endurance workloads and release thresholds are proposed execution/qualification targets, not measured production results.

### Implementation plan revision 2: dependency and configuration review

The 2026-10-26 [implementation review and coverage matrix](Implementation/04-Implementation-Review-and-Dependency-Coverage.md) records 20 resolved planning findings and maps 22 source module/contract groups to their runtime implementation and UI Toolkit contributions. The execution plan and its backlogs now stage World identity, source reconciliation, Titles and build proof before their consumers; assign missing avatar, presentation, localization, settings, package/save and preview tooling; and distinguish baseline, integrated and release evidence. Hearthbound's owning catalogs also specify a reachable opening inspection and an actual nonromantic expanded reward-ledger obligation. Combat formulas, timings and reward amounts remain unchanged.

Recursive structural validation passed for 62 Markdown files, 589 local links, nine fenced JSON examples and 278 owner-defined domain acceptance IDs, including balanced fences and nonempty headings. The five execution/review documents define 11 milestones, 10 gates, eight risk spikes, 28 engineering packages, 20 UI Toolkit packages, 16 Hearthbound packages and 26 fixture families. The updated implementation checker passed 452 reference, predecessor-graph and arithmetic checks; the explicit predecessor graph has no cycle. A further 275 assertions checked work-package milestone assignments, six early runtime/editor handoffs, all 12 A–L workflow scope rows, 22 module/editor rows and the newly added scope/save/content rules. These are document checks, not an executable scheduler or proof of runtime behavior.

The existing 326 numerical/reference assertions and 215 profile-conformance assertions passed again. Current checkout evidence was reverified: `C:\GitHub\UMA\UMAProject`, Unity `6000.3.26f1` (`de8167e7440c`), and installed UMA `3.1.5` from UMASettings only after positive Unity YAML header validation. This review intentionally edits Markdown only; no Unity launch, compilation, asset mutation, player build or runtime/UI/performance test was performed. All implementation gates remain pending. In particular, the expanded quest reward ledger must still be authored and exercised during implementation; the plan now rejects its gate if those reachable reward sources are absent.

### Revision 5: optional pause and final foundation reconciliation

The 2026-10-26 review adds [optional real time with pause and surprise auto-pause](32-Optional-Real-Time-Pause-and-Surprise.md) and the [final foundation review/future-project handoff](33-Final-Foundation-Review-and-Project-Handoff.md). Main systems, profile combat/UI/coverage/validation plans and implementation backlogs now share the same control-plane, clock, order, awareness, capture and optional-setting contracts. The final review records 16 additional findings/resolutions and a 23-group system-to-delivery map, retaining the prior implementation review's 20 resolved findings. Implementation remains explicitly deferred to another project.

Structural checks cover 64 Markdown files, 679 local links, nine valid fenced JSON examples and 302 owner-defined domain acceptance specifications: the previous 278 plus PAUSE-01 through PAUSE-24. No unresolved local reference, unbalanced fence, empty heading or undefined acceptance reference was found. Each profile retains eight documents. The implementation catalog now contains 11 milestones, 10 gates, nine risk spikes, 30 engineering packages, 22 UI Toolkit packages, 16 Hearthbound packages and 30 fixture families.

The revised implementation/reference/dependency checker passed 494 assertions with an acyclic explicit predecessor graph. The staged handoff checker passed 302 assertions covering 68 engineering/UI/Hearthbound packages, six early gates and 13 A–M workflow rows. A separate 298-check pause/foundation audit verified 24 owned PAUSE specifications, 14 clock/provider groups, the 23-group delivery map, all eight independent option combinations, consistent defaults across the three profiles, runtime-editor/source links, table structure and numerical reference conversions. The earlier 326 numerical/reference and 215 profile-conformance assertions passed again. These are static document and reference checks, not execution of the proposed engine, UI, physics or pause scheduler.

Official Unity 6.3 documentation was consulted for timeScale, unscaledDeltaTime, manual Physics.Simulate and UI Toolkit runtime binding; plan 32 links those sources at the relevant claims. They support the narrow API distinctions, not a guarantee that custom gameplay providers freeze correctly. The future project must prove those adapters, AOT builds, controls, save behavior and human usability on its actual versions and targets.

No Unity launch, source implementation, UXML/USS, package installation, scene/asset change, build, gameplay test or performance capture was initiated. Historical Unity/UMA observations above remain observations of this planning checkout; they do not certify the separate future project. All runtime gates remain pending, including the real expanded reward/content ledger, production assets, optional-mode playtests and support matrix.
