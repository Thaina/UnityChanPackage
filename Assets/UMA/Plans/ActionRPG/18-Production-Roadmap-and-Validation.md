# Production Roadmap, Performance Budgets, and Validation

[Index](README.md) · [Requirements and risks](21-Traceability-Decisions-and-Risks.md)

## Scope of this schedule

The schedule covers the reusable framework, standalone tools, and representative slice. It does not estimate a full Witcher-scale campaign or the asset production of a AAA game. All effort ranges are planning assumptions requiring calibration after P0. No performance values in this document are measured results.

Assume a 10–14 person experienced team: technical lead, three to four runtime/integration engineers, two tools/UI engineers, systems designer, narrative designer, technical animator, one to two QA engineers, and production/UX coverage. Some roles may be shared, but reducing them increases schedule and iteration risk. Environment/character art, animation, audio, writing, localization, and external accessibility testing need separately budgeted contributors.

## Delivery phases and gates

The [phased implementation plan](31-Phased-Implementation-Plan.md) is the detailed execution companion: M0 maps to P0; M1–M2 to P1; M3–M4 to P2; M5–M6 to P3; M7–M9 to Hearthbound's P4 production/qualification; M10 covers other-profile P4 work and separately funded P5 capabilities. Its [core/tool backlog](Implementation/01-Core-and-Runtime-Authoring-Backlog.md), [Hearthbound backlog](Implementation/02-Hearthbound-Delivery-Backlog.md) and [gate evidence](Implementation/03-Validation-and-Release-Evidence.md) specify predecessors, owners and observable exits. These are subdivisions and scope refinements, not extra phases added to the ranges below.

| Phase | Indicative duration | Deliverable | Exit gate |
|---|---|---|---|
| P0 Risk proof | 4–6 weeks | Runtime UI/graph proof, action timing, save transaction, avatar rebind spikes | Critical assumptions demonstrated in standalone builds |
| P1 Foundation | 8–12 weeks | Modules, definitions, authoring shell, first rule/forms, package/save loop | Editor-closed create/save/reopen/publish workflow |
| P2 Action slice | 10–16 weeks provisional; re-estimate after expanded P0 | Stats/behavior bindings, three-step combo, charged/armed/proc skills, aiming, statuses/life, equipment, boss encounter, animation, basic AI/UI | Linked combat and runtime-authoring gates in plans 24–28 pass with coherent checkpoints |
| P3 Narrative slice | 12–20 weeks | Branching quest, companion, early romance, title, vendor consequences | Integrated Broken Crossing slice and usability evidence |
| P4 Production hardening | 24–40 weeks, partly overlapping | Scale, localization/accessibility, second/third profiles, migration, pipelines | Release-like performance and compatibility gates |
| P5 Optional capabilities | Separately funded | Construction, advanced life systems, additional platforms, possible co-op | Capability-specific business and technical acceptance |

Allow approximately 9–15 calendar months to an honest integrated slice and 18–30 months to broad production readiness, including integration/rework and overlapping disciplines. These ranges assume timely asset support and limited initial platforms. Construction at Zelda-like ambition or online co-op can materially exceed them and requires a separate plan.

Revision 3 adds [detailed starter profiles](Profiles/README.md), not three funded full campaigns. Hearthbound remains the first integrated slice; Frontier's cover/shield/mission proofs and Wildsong's traversal/material proofs precede their profile expansion. P4 cannot claim those profiles complete without their required providers and acceptance suites. Their expanded packs and full campaign directions need separate content inventories, staffing, voice/localization/art estimates and schedules. Re-estimate after each provider spike rather than absorbing this scope into the original range implicitly.

The implementation breakdown allocates nominal P4 blocks to Hearthbound opening completion, expanded starter content and qualification. Its expanded romance inventory and the additional-profile workload require measured re-estimation and explicit capacity; the historical 24–40-week envelope is not a promise to fit every profile and full romance pack within one team's existing budget. An opening-only release has its own scoped qualification; an expanded release additionally requires the complete continuation inventory and opening-save migration.

The [implementation dependency review](Implementation/04-Implementation-Review-and-Dependency-Coverage.md) makes earlier handoffs explicit: persistent World identity before motion, source-grant reconciliation and Titles before their fixtures, M1 build proof, and runtime editors with each domain baseline. It adds named appearance/audiovisual/localization/preferences/package/save/preview work and real-domain migration in M5. Gates distinguish partial fixture evidence from complete profile support. Re-estimate this work; full three-profile workflow G remains M10, and expanded Hearthbound requires a populated nonromantic reward ledger to reach L10 from every supported opening outcome.

## P0 spikes with concrete decisions

1. **Standalone tools:** build a 10,000-entry searchable list, formula form, small graph, timeline, draft undo, and save/reopen using no UnityEditor assembly. Measure typing/search responsiveness and memory. Gate the custom-control scope.
2. **Action/animation:** execute charged/armed spell, hit-triggered auxiliary skill, and three-step combo; interrupt every phase, change render rate, inject delayed input, and rebuild an avatar. Prove event-time grading, simulation contact poses independent of visual culling, legal action claims, and once-only cues/costs. Compare stat-driven shot solutions with UI Toolkit reticles under FOV/viewport changes.
3. **Persistence:** transact quest-like reward across three mock owners, capture a parent impact with pending reaction/objective jobs, interrupt writes, and migrate a changed definition. Prove coherent snapshots, no rerolls, and recovery. Request saves mid-combo without canceling gameplay; distinguish natural checkpoints from optional certified full suspend.
4. **AOT:** load a new data-only definition using registered primitives in an IL2CPP build. Verify codecs/property bags survive stripping.
5. **Accessibility/version:** test runtime controls, world-space UI if selected, text shaping, and platform accessibility support in the exact Unity patch.
6. **Construction feasibility:** only if prioritized, prototype a small assembly and saved moving platform. Decide whether P5 warrants a dedicated team; do not delay the core framework for an unbounded experiment.

Each spike ends with an artifact, measured result, known limit, and decision record. A demo video without source/build reproducibility is insufficient.

Profile-specific spikes additionally prove: campaign-creation retry and point/grant budgets; evidence disclosure versus truth; continuous shield conservation; deployment/extraction failure and custody; prepared-cover occupancy/destruction; glider/lift/resource/reset behavior; bounded tool/material reactions; and profile UI chords/large-text layout. Each uses the exact numerical and physical fixture in its profile folder. PROFILE-01 through PROFILE-12 and HB/FC/WS acceptance IDs supplement the shared module suite; none are marked passed by writing these plans.

## Integrated slice content

Use one settlement, a short wilderness route, a bridge site, one interior, Mara, several civilians, a merchant/successor, two enemy archetypes, a melee weapon, Stormlance, basic equipment, a vendor, and three quest solutions. Include Bridgekeeper and an early friendship/courtship fork with explicit intent. Provide a later consequence preview fixture even if the full campaign is not built.

The revision 2 minimum also includes Crescent Cut → Rising Cut → Storm Finish, a configured Spark hit proc, an armed release variant, a ranged weapon with Dexterity-driven handling, Wet/primer/stun/periodic effects, a downed/revive case, and the phased bridge-guardian encounter. Reuse prepared assets where suitable, but do not omit these mechanics while calling the action integration complete. The added work requires re-estimation after P0; the original ranges are planning assumptions, not a commitment to absorb unmeasured scope.

Prepared art may be modest, but animation timing, feedback, dialogue intent, and interaction readability must be representative enough to assess the framework. Placeholder art is not evidence of final AAA visual quality. The slice is complete only when someone outside the implementation team can author a variation and another person can play it without guidance.

## Proposed performance reference

Reference PC assumption: Windows 11, Ryzen 5 7600-class CPU, 32 GB RAM, RTX 4060-class 8 GB GPU, NVMe SSD, 1080p, 60 fps, URP reference content. Equivalent hardware is acceptable if recorded. Console targets require separate budgets and dev-kit measurement.

| Area | Proposed target | Measurement condition |
|---|---|---|
| Main-thread CPU | ≤10 ms p95; ≤14 ms p99 | 10-minute warmed representative traversal/combat capture |
| GPU | ≤14.5 ms p95 | Same scene/quality; CPU/GPU times overlap, not sum |
| Rules/stats/abilities | ≤1.0 ms p95 | 200 rule-bearing actors; active workload defined below |
| AI decisions/perception | ≤1.25 ms p95 | 30 nearby combat actors plus 100 abstract civilians |
| Physics | ≤2.0 ms p95 | Reference contact/projectile fixture |
| Animation CPU | ≤1.5 ms p95 | Supported visible actor count/rig complexity recorded |
| UI CPU | ≤1.5 ms p95 | Active HUD or large virtualized screen |
| World/streaming scheduling | ≤1.0 ms p95 | Async loading excludes GPU upload stalls, reported separately |
| Other main-thread work | ≤1.75 ms p95 | Rendering submission and framework overhead |
| Memory | ≤6 GB process / ≤6 GB GPU working target | Reference slice with 30-minute region cycling |
| Save capture | ≤5 ms p95 at barrier | Representative fixture; serialization async |
| Save completion | ≤2 s target on reference SSD | 25 MB logical save fixture; compression recorded |
| Authoring search | ≤100 ms p95 after indexing | 10,000 definitions; typing stays responsive |
| Preview edit feedback | ≤250 ms for data-only change | Excludes required asset builds; clear pending state |

Subsystem budgets are allocations within the main-thread target and must be profiled together. They are not independent guarantees under arbitrary content. Startup, shader compilation, first-load, and rare migration costs are reported separately rather than hidden in warm-up.

Steady-state core-rule updates and closed UI screens target zero managed allocations after warm-up. Measure the whole application's allocation profile separately; Unity/third-party subsystems may allocate. GC pauses, loading stalls, and long frames need counts and causes, not only average fps.

## Representative load fixtures

Maintain small correctness fixtures and larger performance fixtures separately. Scale fixtures include 10,000 definitions, 200 actors with 100 stats, 100 simultaneous activations, 200 projectiles, 5,000 persistent world entities, 200 quest runs, 100 significant relationship pairs, 1,000 item instances, and a 1,000-row virtualized inventory. These are stress dimensions, not a claim that every maximum runs simultaneously at the budget. Define combined realistic scenarios and publish their exact content.

Construction has separate 20/100-piece fixtures, joint counts, solver settings, and stability tolerances. No general “supports infinite objects” claim is permitted.

## Test strategy

| Layer | Meaningful tests |
|---|---|
| Pure domain | Formula order, resource reservations, transition predicates, reward idempotency |
| Integration | Equip/title grant reconciliation; quest + inventory + relationship transaction |
| Play mode | Motor/physics timing, animation interruptions, view rebuild, streaming |
| Standalone | Runtime authoring, input/focus, no Editor dependencies, package loading |
| IL2CPP | Registered primitives/codecs/property bags, stripping, reflection-free paths |
| Persistence | Crash stages, corruption, missing content, released migration fixtures |
| Content | Missing references, unreachable branches, graph loops, locale completeness |
| Performance | Release-like captures, long traversal, repeated previews, memory lease balance |
| Human UX | Task success, comprehension, recovery, controller/accessibility sessions |

Use unit tests for contracts and edge cases, not tests that merely copy implementation arithmetic into assertions without independent examples. Content test scenarios carry exact package locks, initial state, commands, expected facts, and checkpoints. Randomized testing uses recorded seeds and shrinks failures where practical.

## Usability and fun protocols

Author cohort: at least five representative designers initially, expanding to ten or more across disciplines for P4. Give a 30-minute introduction, then observe without coaching. Target 80% successful template-spell creation within 15 minutes and title creation within 10 minutes; 90% seeded reference-error recovery within 3 minutes. Track help requests, abandoned paths, and confidence versus correctness.

Player sessions combine observation and interview. Test EXP-01 through EXP-08: explain combat failure, recognize consequences, discover a systemic solution, describe companion motives, demonstrate viable builds, deliberately time a combo, perceive stat-driven handling, and understand encounter/recovery pacing. Do not translate all emotional outcomes into a single score. Review frustration, confusion, memorable moments, and whether players understood their choices. Romance sessions specifically test intent clarity and whether friendship feels complete.

Accessibility evaluation includes controller-only play, keyboard-only authoring, 200% text, color-vision simulations plus human review, long localization, reduced motion, and supported screen-reader/platform checks. Automated scans do not substitute for users with relevant access needs.

## Mandatory action-integration matrix

| Dimension | Required cases | Evidence |
|---|---|---|
| Outcome and target | Hit/miss/block/parry/immune/crit, shield-only, overkill, mixed damage, multi-collider, multi-target, dead/replaced life | ImpactRecord and expected eligible trigger count |
| Linked action | New normal cast, explicit free auxiliary, armed release, denied cost/channel, source removal, two pending jobs sharing ICD | Parent remains valid; each accepted child spends once |
| Input timing | Each open/close boundary ±1 microsecond, perfect boundary, early buffer off/on, held/repeated input, conflicting edges | Same accepted edge/grade for same event history |
| Scheduling | 30/60/144 fps, 100/250 ms render hitches, catch-up input, late event, hit stop, pause, haste | No fabricated timing success, missed/duplicate cue, or free recovery cancel |
| Stat behavior | Strength 10/30 melee, Dexterity 10/30 settle/sway, buff while aiming, haste at action boundary | Shared formulas and declared snapshot/continuity policy |
| Aiming projection | Muzzle cover, weak points, hip/ADS, FOV/aspect/letterbox/UI scale, cosmetic shake disabled | Authoritative shot trace and matching projected reticle |
| Lifecycle | Stun/root/silence overlap, pulse expiry, drain reserved resource, downed/revive/death, source loss | Valid claims/modifiers, one defeat identity, no negative resource |
| Persistence | Save request mid-action, capture before job dispatch, reload after primer use, boss reset/retry | Preserved rolls/ancestry/claims and coherent campaign generation |
| Runtime tools | Create hit link, combo, Strength binding, Dexterity binding; undo/reopen/publish; list alternatives | Editor closed, no JSON/C# or Inspector setup for content |

Use independently calculated expected outputs and recorded event histories. Do not assert equality with a copy of the production formula alone. Include pairwise combinations and targeted adversarial combinations such as lethal reflected periodic damage during a queued combo with source unequip. Pure fixtures test deterministic rules; physics fixtures use declared geometric tolerances. Capture source/target life, package generation, stat revision, input timestamp, transaction sequence, and job ancestry for every failure.

Add author usability tasks after the shared introduction: target 80% successful hit-link creation within 10 minutes, three-step combo creation within 20 minutes, and Dexterity-binding/reticle comparison within 15 minutes. At least 90% should correctly distinguish blocked proc, insufficient resource, early input, and unavailable primer from the tool's explanation. These are targets to validate, not observed results. Compare initial attempts with repeat tasks to expose learning burden.

CombatLinks, statuses, actor arbitration, and aim solving consume the existing combined rules/abilities budget; their UI and motion providers consume the existing UI/animation budgets. Do not add the original budget anew for every module. Measure worst permitted proc fan-out and paired status/AI loads in addition to representative encounters. Precision input handling must remain bounded without discarding an admitted history silently.

## Release environment and certification

Before any implementation tests, record project path, Unity version, actual UMASettings asset/version if UMA is involved, package lock, build target/backend, content lock, and test commit/snapshot. The planning inspection observed C:/GitHub/UMA/UMAProject, Unity 6000.3.26f1, UMA 3.1.5; reverify rather than assuming this remains current.

Use the current main project when Unity is closed. An isolated test checkout must be synchronized and explicitly recorded; fallback version strings do not prove installed UMA. Never text-edit Unity assets without confirming valid YAML. This documentation task performed no Unity runtime tests.

Release gates include zero blocking content errors, no unresolved save-loss/duplicate-reward failures, pass of required module acceptance scenarios, measured performance, known platform limits documented, and authoring usability targets reviewed. Schedule pressure cannot turn an untested feature into “AAA ready.”

## Production risks and scope control

Most expensive risks are runtime tooling scope, animation/rig variation, narrative branch cost, persistent content migration, and systemic physics. Maintain a risk burndown with a named owner and experiment. Defer optional systems through explicit manifests rather than half-implemented mandatory hooks. If a gate fails, reduce supported scope or improve the implementation; do not merely lower the label on a checklist. The detailed risk and decision register is in [21](21-Traceability-Decisions-and-Risks.md).

## Revision 4 profile conformance scope

[Conformance plan 30](30-Profile-Conformance-and-Runtime-Configuration.md) adds PARITY-01 through PARITY-12 and a field/feature coverage report per profile release scope. Prove publication versus activation, editor reachability, complete controls, companion supplies/builds, temporary protection, notebook ownership and actual traversal transitions. Re-estimate the expanded content scope: six completed romance arcs together require 30 quest entries (including their 12 post-commitment quests), 12 first-play activities and connective scenes. Existing continuation beats become playable quest entries; do not count them twice. The 150–270-minute target per complete arc is an authored-content budget, not measured playtime. Scope the opening separately, retain nonromantic main-story/essential-system access, and budget production writing, environments, animations, voice, localization and QA for the optional adventures.

## Final foundation and optional-pause delivery

[Plan 32](32-Optional-Real-Time-Pause-and-Surprise.md) adds optional real time with pause and surprise auto-pause; [plan 33](33-Final-Foundation-Review-and-Project-Handoff.md) reconciles the foundation and future-project handoff. P0/M0 RISK.09 proves clock/control/physics/awareness boundaries. P1/M1–M2 ENG.29 and UI.21 establish responsive pause/resume and runtime policy configuration; P2/M3–M4 ENG.30/UI.22 connect actual input, order adapters, perception and combat. P3/M5–M6 includes world/party/story integration. P4/M9 qualifies both on/off modes and their migrations; M10 repeats provider-specific profile cases.

This work is additional explicit scope. Re-estimate after the spike; do not silently absorb its engineering, accessibility and eight-option-combination coverage into previous dates. Existing main-thread/UI budgets remain shared, not additive allowances. All earlier performance, persistence, rig, AOT, content, external authoring and player-quality gates still apply. The separate implementation project must establish its own actual engine/packages/provider versions; this checkout remains a Markdown planning artifact.
