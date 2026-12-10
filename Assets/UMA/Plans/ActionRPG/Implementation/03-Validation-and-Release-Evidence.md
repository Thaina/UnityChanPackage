# Validation Gates and Release Evidence — Core and Hearthbound

[Implementation plan](../31-Phased-Implementation-Plan.md) · [Existing production targets](../18-Production-Roadmap-and-Validation.md) · [Hearthbound acceptance suite](../Profiles/Hearthbound/06-Opening-Slice-Content-and-Validation.md) · [Shared conformance](../30-Profile-Conformance-and-Runtime-Configuration.md)

**Review revision 3 — 2026-10-26. Status: acceptance plan, not test results.** A gate is passed only against a recorded build and selected scope. Historical Markdown/link/arithmetic checks do not establish Unity behavior, usable controls, performance or AAA quality.

## Gate operation and evidence ownership

Technical lead owns architecture/risk decisions; domain owners own correctness; QA owns reproducibility/coverage; UX/accessibility specialists own observed usability evidence; art/audio/animation leads own presentation support; product/release lead owns the go/no-go decision. One person may fill multiple roles, but the implementation author is not the sole reviewer of critical persistence or reward tests.

A gate record includes: scope/manifest revision, milestone, source snapshot/commit, project path, Unity patch, installed UMA version when applicable, package/content locks, build target/backend, artifact hash, hardware/settings, supported rig/provider, fixture/seed/input history, expected results/tolerances, observed results, failures, capture paths, reviewer and decision date. Record Disabled and Not applicable with a dependency/scope reason; do not count them as Passed.

For every selected feature, retain links from requirement → owner → definition/field → runtime form/control → implementation → asset → codec → fixture → build evidence. Grouped feature-family rows are navigation indexes; they cannot replace leaf-feature or field coverage. The existing 278 specifications plus 24 PAUSE specifications total 302 domain acceptance requirements across the design. Select the shared and HB cases relevant to the chosen scope, keeping future FC/WS and excluded optional cases visible as unverified.

Track subcases separately with their parent acceptance ID, scope, prerequisite handoff, actual/mock provider and build evidence. Passing one subcase does not pass its whole specification. G0–G5 reduced validation manifests cannot claim complete profile.hearthbound export. G6 first tests the complete opening; G8 adds the expanded content. Missing future providers remain visible as pending requirements, and authored disabled scope is never represented as a passed runtime feature.

## Milestone gate matrix

| Gate | Candidate scope | Required evidence | Reject / return to work when |
|---|---|---|---|
| G0 | Risk experiments and scope | RISK.01–RISK.09 decisions, standalone/AOT artifacts, measured limits, version/asset audit and revised estimates | The capability under test is only an assumption/video or replaced by its own mock. Mock neighboring owners are allowed in a declared isolated spike |
| G1 | Kernel | CORE-01 through CORE-06 as applicable to minimal host; transaction/idempotency/lifecycle evidence; pause-control/nested-hold kernel proof; assembly/registry reports | Ownership is duplicated, failed prepare mutates state, startup leaks participants, or runtime references Editor assemblies |
| G2 | Foundation/workbench | Create/edit/undo/reopen/validate/publish/explicit-activate workflow; real stat/status/World-record forms, preview/locale/package/save tools, draft recovery, pause-policy/control forms, save fault and AOT coverage | Configuration requires Inspector/code/JSON, publication mutates campaign implicitly, or missing control/provider is hidden; real action/quest activation tests stay pending |
| G3 | Character/build | HB-01, progression/source/lifecycle cases, all backgrounds and creation budgets, equipment/reservation/custody, view rebuild | Creation repeats grants; respec heals/refills; actor identity depends on view; input/source has no usable execution path |
| G4 | Action laboratory | LINK-01 through LINK-06, COMBO-01 through COMBO-07, AIM-01 through AIM-08, applicable status/life/encounter cases, HB-02 through HB-04, real player pause/order/surprise cases and runtime author workflows | Proc/armed distinction is wrong; timing depends on rendering; reticle lies; source/removal/save breaks claims; representative combat remains unreadable |
| G5 | World/narrative validation manifest | HB-05 and HB-07, world/evidence/social subcases of HB-06, role/party-baseline subcases of HB-09, first real-domain migration and runtime editors | Hidden truth leaks; a critical fixture route fails; closure fabricates access/full payout; full HB-06/HB-09 claimed before G6 relationship/companion completion |
| G6 | Complete opening design proof | Scoped HB-01 through HB-14; applicable PROFILE/PARITY/PAUSE cases with real party integration; external author-to-player workflow, friendship/interest clarity and fun observations | A required opening feature is a disconnected demo, legitimate progression cannot reach promised play, or unresolved design confusion blocks comprehension |
| G7 | Opening production alpha | Complete opening manifest/control/asset coverage, production rig/voice/UI pass, production-asset performance/accessibility requalification, content freeze and defect review | Missing selected content, inaccessible essential controls, unknown placeholder status or unresolved critical failures |
| G8 | Expanded starter beta | All expanded HB/PARITY requirements, actual nonromantic XP/reward ledger to L10 from each outcome, Ilyan/loyalty, ten romance quests/four activities, migration histories | Continuing adventures/reward sources are absent, requirements cannot be earned, romance is forced, or old opening saves lose state |
| G9 | Selected release candidate | Full selected suites, reproducible install/update/rollback, migration corpus, measured budgets/soaks, external usability/accessibility and support documentation | Any release-blocking invariant, untested support claim, missing required evidence or exceeded approved performance budget |

G6's scoped HB-14 evidence is a representative technical pass on the opening, including performance/rig/accessibility checks possible with its assets; it does not imply final performance/presentation certification. G7/G9 repeat it with production assets and final scope. G6 tests early relationship content; expanded parts of HB-08 and PARITY-11 remain unpassed until G8/G9. No “all HB passed” claim may conceal those scope qualifications.

M10's additional profiles require their own gate plans after the capability spikes; they cannot inherit Hearthbound's passed status. Co-op, full arbitrary-state suspend and additional platforms require their own explicit certification matrix.

### Worked-workflow scope ledger

The workflows in plan 19 are split by their actual prerequisites. Record partial fixture evidence and shipped content evidence separately.

| Workflow | Earliest real execution | Complete selected-scope evidence |
|---|---|---|
| A — animated melee | G4 | G4 laboratory; repeat with production rig/content at G9 |
| B — charged spell | G4 | G4 laboratory; repeat production/asset-failure cases at G9 |
| C — title effects/recognition | G3 stat grant, G5 recognition | G5 with real Social/Narrative/Items owners |
| D — branching quest | G5 | G6 complete opening including companion/relationship consequences |
| E — friendship/romance authoring | G6 early content and isolated agreement/continuation fixture | G8 complete expanded playable arc; G6 does not claim those adventures shipped |
| F — derived stat and UI | G2 formula, G3 equipped/player presentation | G3 all stated source/UI cases; localizations repeated at G9 |
| G — three profiles | M10 provider/profile proofs | All three profiles' selected gates; never a Hearthbound-only G9 pass |
| H — hit trigger/armed release | G4 | G4, including failure and saved-job cases |
| I — three-step combo | G4 | G4 timing/claims/animation suite |
| J — Strength/Dexterity gameplay | G4 | G4 actual shot/damage and projection; calculated G3 preview alone is insufficient |
| K — boss/status/recovery | G4 mechanics, G5 campaign effects | G6 complete opening continuity |
| L — full profile configuration/romance | G6 opening subset; G8 both Hearthbound arcs | G8 Hearthbound subset and M10 all-profile proof; each missing case remains pending |
| M — optional pause and surprise | G2 policy/control, G4 real player/orders/surprise | G6 full Hearthbound party/story; G9 production on/off; M10 actual Frontier/Wildsong providers |

Opening-only G9 requires its full selected contract plus the isolated engine lifecycle proofs. Expanded quests, Ilyan content and other profiles remain unpassed excluded scopes; neither a narrower opening nor future work can be labeled a full A–M pass.

## Reusable qualification fixtures

V identifiers identify fixture families, not new domain acceptance specifications. Each family contains focused positive, negative and boundary cases. Keep small exact correctness fixtures separate from production physics/visual tests.

| Fixture | Earliest gate / owner | Required cases and observable result |
|---|---|---|
| V.01 — composition and teardown | G1 / Core | Minimal modules; missing/wrong-version provider; duplicate registration; dependency cycle; cancel partial startup; obsolete async callback. Correct diagnostics and no surviving stale owner/view |
| V.02 — atomic operations | G1 / Core | Three-owner reward, preparation rejection at each participant, repeated operation ID, stale revision and queue/transaction caps. All-or-none mutation; no silently dropped required work |
| V.03 — definitions and controls | G2 / Rules/Tools | Invalid units/cycles/nonfinite values, absent field factory/codec/primitive, reference rename/removal, bounds/inheritance, every typed control round trip. Invalid draft stays editable; invalid publication blocked |
| V.04 — draft and author workflow | G2 / Tools | Undo/redo composite edit, canceled drag, bulk diff, crash recovery, external conflict, search/navigation, error focus and keyboard-only completion. Reopen reproduces canonical draft state |
| V.05 — content activation | G2 baseline, G4 action, G5 narrative / Content | G2 generic owner fixture; repeat against real action/jobs at G4 and quest runs at G5. Publication leaves the campaign unchanged; valid activation/migration pins or migrates running work coherently, failure preserves the old generation |
| V.06 — persistence faults | G2 onward / Persistence | Terminate before/during write, before/after replace/manifest commit, corrupt/truncate chunks, missing package, unsupported schema, disk-full/access failure and simultaneous slot-write request. Recover one complete generation, never a blend |
| V.07 — creation and progression | G3 creation, G5–G6 party / Stats/Core | Four backgrounds, retry/back/cancel/double confirm, thresholds, prerequisites/protected grants/respec; add real recruit catch-up with Party. Exactly one creation set and no party-size XP multiplication |
| V.08 — resources/items/titles | G3/G5 / Stats/Items/Titles | Reserved versus available, cap shrink, source removal, equip/swap, overflow, stock quote revision, trade/craft, title recognition/revocation. Conservation, no refill, no duplicated custody |
| V.09 — contact/life/control | G4 / Combat/Actors | Miss/block/parry/immune/crit, multi-collider/target, dead/replaced LifeId, trade hits, overlapping status, downed/revive/final death. One adjudication/defeat and clean independent source cleanup |
| V.10 — action/animation | G4 / Abilities/Presentation | Every action phase interrupted; charge min/max, cancel before/after commit, incompatible rig/socket, visual cull/rebind, audio cue priority. Authoritative gameplay survives view changes and costs/cues occur once |
| V.11 — linked/armed actions | G4 / CombatLinks | Saved chance roll, ICD contention, free auxiliary versus costly ordinary cast, armed release, child target/cost/channel denial, source removal, reflection/periodic/proc filters and ancestry exhaustion. Valid parent remains committed; admitted child executes at most once |
| V.12 — combo/timing | G4 / Abilities/Input | All open/close/perfect boundaries ±1 microsecond; held/repeated input, early buffer on/off, wrong target life, stun, miss, low resource, pause/hit stop/haste, 30/60/144 fps and 100/250 ms hitches. Same admitted history gives the same grade and legal handoff |
| V.13 — aiming and stats | G4 / Combat/UI | S10/S30 damage; D10/D30 settling/sway/dispersion; moving/fatigued/buffed state; muzzle cover, weak point, FOV/aspect/DPI/panel scaling, hidden/rethemed HUD. Actual shot/damage changes and matching truthful feedback |
| V.14 — statuses/materials/protection | G4/G5 / StatusEffects/World | Stack/refresh/expiry/dispel, Wet/Conductive race, exclusive-end pulses, material decay, finite per-recipient protection, reenter radius/rebind and fractional costs. No duplicate pulses, primer consumption or protection refill |
| V.15 — enemies/encounter/recovery | G4/G5 / AI/Encounters | Perception/occlusion, pressure cap, simultaneous boss transition, conductor break, shutdown, retreat, unload/reset, safe rest/travel and whole-checkpoint retry. Coherent encounter generation and reward eligibility |
| V.16 — quest/evidence/knowledge | G5 / Narrative/Social | All solutions/outcomes, early credit, unsupported accusation, concealed truth, absent witness/merchant replacement, interrupted scene and save before inbox dispatch. Known evidence and physical state remain separate; consequences once |
| V.17 — companions/relationships | G5 party baseline, G6 early, G8 expanded / Party/Relationships | Real supplies/powers, catch-up/respec/departure, then directed-pair reversal, unique memories, interest/defer/decline, agreement/breakup/absence and skip. No forced intent; early inspection earns Trust 35 through real known evidence |
| V.18 — input/UI/access | G3 onward / UI | All remapped intentions and contexts; consumed skill chord, fresh counter press, modal focus/restoration, large text, long locale, reduced motion and subtitles. No leaked action, clipped essential choice or hidden truth |
| V.19 — scoped feature closure | G2 onward / Content/QA | Traverse every enabled feature/field/provider/control/asset/codec/fixture, with each missing-dependency mutation in isolation. Selected scope cannot export with a missing mandatory link |
| V.20 — compatibility and SDK | G5 real migration, G9 support corpus / SDK/Persistence | Real quest/evidence/title revision first, then released saves/data and previous two shipped major save formats. Test missing/removed modules, approved opaque chunks, recovery copies, SDK recipes and minimal builds; no unrelated edits or silent state loss |
| V.21 — scale and endurance | G4 baseline / G9 full / Performance | Locked combined encounter/world/UI loads, 30-minute region cycles, 2-hour play/author cycles and scheduled 8-hour soak. Record p95/p99, long frames, leaks, loading, job backlogs and memory/asset leases |
| V.22 — observed experience | G4/G6/G9 / UX/Creative | Uncoached author tasks, deliberate combat, build alternatives, investigation consequence and optional relationship choice. Record comprehension, frustration/recovery, agency and repeated play evidence |
| V.23 — foundation and grant handoffs | G2/G3/G4 / World/Integration | Restore persistent entity identity before binding actors; unload/rebind without new LifeId; reconcile item/title/status/ability/proc sources through registered planners, including partial failure and removed sources. Test missing actual provider as well as missing contracts |
| V.24 — locale/settings/packages | G2 baseline, G3 preferences, G5 patches / UI/Content | Runtime plural/select/argument/fallback/font forms, locale swap, corrupt/migrated settings, reset, save browsing and expected-base-hash patch conflict. Preferences reset cannot delete campaigns, edit author definitions or elevate privileges |
| V.25 — avatar and presentation editing | G3 appearance, G4 action/UMA, G5 scene / Characters/Presentation | Configure body/wardrobe/physical bounds, rig/socket/clip/blend/cue/mixer/haptic/camera mappings through UI.16; cancel/rebuild during permitted/blocked claims, reject stale results, recover missing assets and verify optional provider removal. No per-skill Animator setup |
| V.26 — attainable opening/expanded content | G6 early inspection, G8 progression / Narrative/Stats | Earn Mara Trust 35 via real inspection/report and unique memories; keep later follow-up separate. Traverse actual nonromantic XP/reward/prerequisite ledgers from successful and closure saves to L10; no migration/debug XP or duplicate original milestones |
| V.27 — pause control and clock boundary | G1 kernel, G3 input, G4 providers / Core | PAUSE-02 through PAUSE-05: live control plane, bounded tick fence, nested reason authority, pause/wall-time mapping, freeze matrix, loading/error/async and stale-view cleanup |
| V.28 — tactical intent execution | G4 player, G5–G6 party / Core/Combat/AI | PAUSE-06 through PAUSE-12: intent-only drafting, costs/claims, stable races, bounded waiting, normal movement, combo/charge rearm, truthful frozen aim and no hidden targeting |
| V.29 — surprise classification and episodes | G4 combat, G5 world/party / Combat/Perception/Core | PAUSE-13 through PAUSE-17: pre-signal awareness, observable windup versus hidden/same-tick contact, unknown attacker, exclusions, coalescing/rearm, lethal hit, pending durable jobs and scene priority |
| V.30 — pause configuration/capture/quality | G2 forms, G4 action, G6 opening, G9 release / UI/Persistence/QA | PAUSE-01/18 through PAUSE-24: eight setting combinations, paused save explanation, migration/ordinary versus full-suspend scope, real runtime form round-trip, input/access, endurance, profile variations and uncoached usability |

Full-suspend failure cases are exercised only when that capability is selected; otherwise requesting unsupported suspend returns a clear limitation while preserving the last completed checkpoint. Ordinary save requests mid-action remain mandatory tests and must let gameplay reach natural safety. A stable barrier may still contain durable queued work when the declared checkpoint policy admits it; saved jobs retain their roll, ancestry, deadline and generation.

## Independent numerical and timing reference cases

These values are examples from the existing catalogs and must be evaluated by independent fixture expectations, not by calling the same production calculation twice.

| Fixture | Expected output / boundary |
|---|---|
| Default Hearthbound Wayfarer | Attribute sum 60; maximum health/stamina/mana 196/108/80; raw sword damage 44; carry allowance 40 |
| Strength comparison | Crescent against armor 50, crit disabled: S10 → 37, S30 → 70 actual health loss with sufficient target health |
| Lightning charge | Full-charge SpellPower 20: 60 raw, Wet to 75, 20% resistance to 60; minimum-charge shared fixture yields 30 after Wet/resistance |
| Complete sword chain | Start stamina 108, suppress regen; spend 15+18+25 = 58, remain 50; Crescent 37, perfect incoming Rising 48, perfect incoming Finish 65 against armor 50 |
| Crescent edge | With eligible hit, valid Heavy interval [300,550) ms; perfect [420,470); 440 ms perfect, 280/550 ms reject; handoff never before 500 ms and must fit [500,600) |
| Rising edge | Own action-relative valid [300,550) ms, perfect [400,450), handoff [500,600); identical timestamp on another action clock is not equivalent |
| Shield/counter | Parry interval [2,8) entry ticks within 10-tick entry; holding does not reopen it; Counterstep token age exactly 0.5 s is expired |
| Dexterity | D10/D30 settle 0.80/0.48 s; max sway approximately 1.071429/0.681818 degrees. Compare the shared 0.24-second continuous model separately from the 15-tick/0.25-second fixture |
| Progression | L2/L3/L4/L10/L30 = 100/250/450/2700/23200 cumulative XP; L3 has 5 talent points and can buy the 4-point chain; all tracks cost 36 against 32 at cap |
| Opening rewards | 50+50+150+100+100 = 450 XP for a complete successful route; 120 crowns once. Responsible closure is checked against completed milestones, not unconditional full payout |
| Expanded romance | Five quests × 50 crowns = 250 per arc, zero level XP; two arcs = ten quests/four activities as content inventory, not two simultaneous exclusive agreements |
| Temporary protection | Capacity removed once in declared allocation order; rebind/radius reentry restores zero spent capacity; exact expected losses depend on the selected incoming budget and mitigation fixture |

Use tolerances only where justified: bounded floating-point/physics geometry or measured display projection. Integer claims, one-time rewards, action counts and half-open boundary eligibility use exact expectations. Physics and platform-dependent animation do not inherit a bit-exact replay promise from pure domain tests.

## Performance qualification

Use the existing reference: Windows 11, Ryzen 5 7600-class CPU, 32 GB RAM, RTX 4060-class 8 GB GPU, NVMe, 1080p/60 fps, selected URP content. Record equivalent hardware and actual settings. A faster development workstation is not proof of the reference budget.

| Metric | Required planning target | Capture |
|---|---|---|
| Main thread | ≤10 ms p95, ≤14 ms p99 | At least 10 minutes warmed traversal/combat with production content |
| GPU | ≤14.5 ms p95 | Same scenario; overlaps CPU rather than adding to it |
| Rules/stats/abilities | ≤1.0 ms p95 | Includes status/lifecycle/combat-link work in the shared allocation |
| AI/perception | ≤1.25 ms p95 | 30 nearby combat actors plus 100 abstract civilians in its fixture |
| Physics / animation / UI | ≤2.0 / 1.5 / 1.5 ms p95 | Recorded contact workload, visible rigs and active HUD/large screen |
| World scheduling / other CPU | ≤1.0 / 1.75 ms p95 | Complete the 10 ms allocation; report upload stalls separately |
| Process / GPU memory | ≤6 GB / ≤6 GB working target | 30-minute region cycling with peak/resident values and leak trend |
| Save capture / completion | ≤5 ms p95 at barrier / ≤2 s target | 25 MB logical fixture on reference SSD; serialization/compression recorded |
| Authoring search | ≤100 ms p95 after indexing | 10,000 definitions; responsive typing |
| Data-only preview feedback | ≤250 ms target | No required asset build; pending state clear |

The subsystem allocations sum to 10 ms, but percentiles of separate scenarios cannot prove the combined budget. Run a locked combined scenario and attribute costs. Report actual frame-time distribution, counts above 33.3/50/100 ms, cold start, first shader/asset loads, GC pauses and streaming stutters. Reproducible unexplained severe hitches remain defects even when averages pass.

Separate stress dimensions include 200 actors × 100 stats, 100 activations, 200 projectiles, 5,000 world entities, 200 quest runs, 100 relationship pairs, 1,000 item instances and a 1,000-row inventory. Define realistic combined subsets; do not promise every maximum concurrently. Test maximum permitted proc fan-out and status/AI combinations within the same budget.

Core-rule steady state and closed UI screens target zero managed allocations after warm-up. Record other subsystem allocation and collection behavior separately. Compare memory after repeated return-to-baseline cycles; a lease count rising indefinitely fails even if the current process is below 6 GB.

The additional 2-hour and 8-hour endurance runs are proposed qualification workloads, not observed results. Include repeated preview creation/disposal, content activation, region travel, companion changes, action interruptions, save/load and scene exits. Repeat significant failures with the captured seed/history and fix the owner.

## Author usability and player quality gates

Initial author cohort: at least five representative designers after a 30-minute introduction. P4 qualification expands to ten or more across disciplines. Observe without coaching and record denominators, prior experience, completion time, help, errors and recovery. Small-cohort percentages must be reported with counts.

Required targets from the shared plan: 80% create a template spell within 15 minutes and title within 10; 90% repair a seeded missing reference within 3; 80% create a hit link within 10, a three-step combo within 20 and a Dexterity-binding/reticle comparison within 15; 90% distinguish blocked proc, insufficient resource, early input and missing primer. At least one complete creation-to-published-player handoff is performed by different people.

Automated field coverage proves reachability and round trip. It does not prove that an author understands the field. Human task sessions must include ordinary forms, Advanced discovery, units/provenance and error recovery. A raw JSON workaround fails the ordinary configuration task.

Player observation covers all EXP requirements applicable to the scope. Players deliberately perform a combo, explain one failure, notice actual stat handling, use distinct viable approaches, identify a clue/consequence and describe the companion's motive. The research report includes negative/confusing findings and resulting changes. Do not reduce romance quality or combat fun to one satisfaction average.

For relationships, test explicit interest, friendship, defer and decline wording with users who choose each path. Confirm declining skips optional romantic adventures without making the main story incoherent or withholding essential tools. Test the expanded adventures as gameplay, including navigation/puzzles/encounters and after-commitment choices, rather than only a cinematic review.

Accessibility checks include controller-only play, keyboard-only authoring, no mandatory dragging, visible focus, 200% text, long strings, selected language shaping/fonts, color-independent cues, subtitle/mix choices and reduced motion. Platform/screen-reader claims require actual exact-version testing and relevant human evaluation. An unverified platform accessibility claim stays unverified; removing a label does not fix an inaccessible essential task.

## Save, migration and release corpus

Create immutable reference saves only where the selected checkpoint policy permits capture: arrival, inspection, safe pre-danger, safe alternate access, each committed world outcome, before/after public reward, title equipped/removed, Mara absent, interest declined/deferred and admissible pending consequence dispatch. Add expanded saves at valid checkpoints around recruitment, quest rewards, commitments/breakup and second-region outcomes. For transient downed/combat/armed/airborne/paired-scene cases that cannot be captured, store a prior legal checkpoint plus a recorded command/input recipe that reaches the state. Do not manufacture an unsupported suspend save merely to populate the corpus.

For every supported content/schema upgrade, load each relevant corpus entry and compare invariants and intended migrations. Preserve prior package locks for the supported rollback policy. A newer save is never assumed compatible with older binaries; rollback can preserve a backup and restore its compatible build/content without pretending to reverse arbitrary schema changes.

Apply plan 15's initial policy of migration support for the previous two shipped major save formats, or a longer explicit product promise. Before there are released formats, retain milestone migration fixtures without calling them shipped compatibility. Preserve an absent optional module's chunk as opaque data only when its manifest declares that safe and no unresolved required effect/relationship depends on it. Otherwise block normal load with a runtime repair path; explicit quarantine writes a separate recovery save. Test these cases during M5 integration and again for M8 expansion/M9 release.

Test install/update on a clean machine, absent/corrupt optional catalog, canceled download if remote distribution is selected, low disk space, failed asset load and incompatible provider. First release can distribute local data packs; no online service is required. Support instructions distinguish user preferences, author drafts, content packages and campaign saves so repair does not delete the wrong data.

Publication is an immutable candidate operation. Approval/activation and save migration are separate recorded events. Retain old asset generations while referenced by valid running work. Test recovery from failed migration before deleting any obsolete package.

## CI cadence and defect policy

| Cadence | Required checks |
|---|---|
| Per change | Relevant pure contract/codec tests, schema/reference/control coverage, assembly/package boundaries, affected integration fixture and focused regression |
| Integrated build | Player and authoring build, IL2CPP/stripping smoke, representative action/save/authoring flow and content dependency validation |
| Nightly scheduled test run | Expanded boundary/pairwise fixtures, migration corpus, selected performance smoke and rotating long-soak workload |
| Weekly milestone candidate | Full selected scope, external task/demo, combined performance trend and risk/content inventory review |
| Release candidate | Locked complete qualification matrix, clean install/update/recovery, human accessibility/UX evidence and final support claims |

Cadence is a planned development practice, not an automation created by this document. Keep fixtures reproducible; quarantine of a flaky required test leaves its gate unresolved until equivalent evidence and a fix exist.

Severity S0 covers unrecoverable save corruption, destructive upgrade and comparable integrity failures. S1 covers duplicate rewards, broken critical routes, unintended agreement, missing required provider/control, reproducible blocker crashes and gross authority errors. S2 covers significant degraded behavior with a documented safe workaround; S3 covers cosmetic/minor issues. Scope and impact determine severity, not schedule pressure.

Release requires zero open S0/S1, zero blocking content errors, every mandatory selected acceptance case passed, measured budgets met and no known leak/regression invalidating the test window. S2 exceptions need named owner, impact, workaround, release-note entry and fix target; they cannot waive the complete-configurability or integrity contract. Repeat the required smoke/migration/performance cases on two consecutive qualification candidates, and rerun affected suites after any material change.

## Release decision and follow-through

The release packet contains build/content/package hashes, feature coverage, supported environment/rig matrix, gate decisions, defects/exceptions, migrations/backups, install/update/rollback steps, authoring/SDK help and evidence captures. Distinguish the opening's smaller scope from the expanded starter and later campaign.

A failed critical gate returns the candidate to its owning work package. Product can revise scope coherently or fund the missing work; it cannot mark an unimplemented requirement passed. After release, triage issues against saved build/fixture evidence, preserve migration fixtures and qualify hotfixes through the same affected gates.

