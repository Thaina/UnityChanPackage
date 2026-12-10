# Hearthbound — Phased Delivery Backlog

[Implementation plan](../31-Phased-Implementation-Plan.md) · [Hearthbound design](../Profiles/Hearthbound/README.md) · [Feature/configuration map](../Profiles/Hearthbound/07-Runtime-Configuration-and-Coverage.md) · [Gate evidence](03-Validation-and-Release-Evidence.md)

**Review revision 3 — 2026-10-26. Status: planned implementation.** Build Hearthbound with reusable engine modules and hb content. Its distinctive narrative, timing, tuning and presentation are data definitions. A new framework behavior belongs in a registered module with a runtime control, codec and fixture; it must not become an untracked Bellwether scene script.

## Content authority and ordering

The [stats catalog](../Profiles/Hearthbound/02-Character-Stats-and-Progression.md), [actions/equipment catalog](../Profiles/Hearthbound/03-Combat-Skills-and-Equipment.md), [story catalog](../Profiles/Hearthbound/04-Quests-Companions-and-Romance.md) and [world/content manifest](../Profiles/Hearthbound/06-Opening-Slice-Content-and-Validation.md) remain authoritative. Numbers repeated here identify fixtures, not new tuning sources.

Prepare designs and blockouts early, but mass-produce animation and voiced branches only after their contracts and content inventories stabilize. The opening teaches normal earned actions. Advanced skill and rune-proc fixtures prove engine support separately; the expanded-pack Spark rune is not secretly granted to every opening character.

| Work package | Milestone / predecessor | Accountable role | Runtime/module deliverable and authoring route | Completion proof |
|---|---|---|---|---|
| HBW.01 — blockout and route inventory | M3; G2, ENG.22 | World designer | Eight place records, two interiors, landmarks, safe anchors and prepared placement catalog; pair with UI.11's M3 World → Regions baseline | All planned routes mapped with widths, camera clearance, encounter boundaries and explicit critical alternatives |
| HBW.02 — persistent world/interactions | M4 fixture, M5 complete; HBW.01, ENG.09, ENG.10, ENG.11, ENG.22 | World engineer | Build on the existing persistent registry; discovery, interactions, bridge variants, navigation invalidation, Wet/material sources and rest/travel orchestration; World → Interactions | M4 supplies real arena interaction/material/rest providers; M5 region/campaign transitions. Visual/open route agrees with physical/nav access through unload/reload |
| HBW.03 — profile creation/combat content | M3 baseline: ENG.08–ENG.12, ENG.23, ENG.24; M4 adds ENG.13–ENG.16, ENG.21, ENG.29, ENG.30 | Systems / animation | Four backgrounds, tracks/items, action catalog and secondary/companion actions, all forms and mappings. M3 uses a reduced creation manifest; M4 action fixture; G6 complete opening | Every enabled leaf entry resolves grant/input/AI, cost, claims, target, asset and save behavior; missing full-profile providers cannot be bypassed by a test manifest |
| HBW.04 — narrative/evidence/scenes | M5; ENG.02, ENG.06, ENG.21, HBW.02 | Narrative engineer | Quest/objective/dialogue state machines, early credit, inbox, evidence/interpretation/notebook/codex, roles, scene checkpoints and first schema migration; Story → Quests/Evidence/Scenes | Observation, inferred theory and truth stay distinct; skip cannot complete required gameplay; old quest checkpoints migrate without repeated consequences |
| HBW.05 — social/economy/title | M5; ENG.10, ENG.24, HBW.04 | Systems engineer | Witness/disclosure/faction/crime, vendor/craft/loot tables, paid-rest quotes and Bridgekeeper recognition integration. Items owns fees/stock; World owns rest/travel | One atomic reward; recognized discount differs from uninformed vendor; no equip/refill/trade loop or duplicate rest service |
| HBW.06 — Broken Crossing and side stories | M5 baseline: HBW.04, HBW.05, HBW.07, ENG.18; M6 adds HBW.08 interpretation | Quest designer | All solution/outcome branches, replacement roles, optional/recovery stories, reachable early independent inspection and separate later-inspection fixture | G5 world/knowledge/reward subcases; G6 relationship/companion consequences complete the opening proof |
| HBW.07 — party, civilians and Mara runtime | M5 party/schedule baseline, M6 complete; ENG.17, ENG.10, ENG.08, ENG.30, HBW.04 | AI / companion designer | One active slot, finite supplies, signature powers/orders, catch-up/respec, knowledge/absence, schedules/banter; Story → Companions/AI | G5 permits real party/dismissal/custody tests; G6 completes Mara narrative behavior and absence/downed-recovery matrix |
| HBW.08 — relationship runtime | M6; HBW.04, HBW.05, HBW.07 | Narrative engineer/designer | Directed memories, stage/intent/agreement, unique events, decline/defer/withdrawal and continuing-quest hooks; Story → Relationships | Kindness/Presence/menu dismissal never forces interest; shared utility and independent boundaries survive reload |
| HBW.09 — integrated opening | M6; HBW.06–HBW.08, UI.07–UI.14 and UI.16–UI.22 opening handoffs | Creative / UX | Arrival-to-return pacing, complete HUD/journal/map/codex/creation/dialogue/vendor/craft/save/settings, tutorials and runtime-authoring handoff | First complete opening profile export; external designer publishes a variation and another person plays without coaching |
| HBW.10 — opening production assets | M7; G6 | Art / audio / animation | Final selected rig/clip/cue/voice/environment/lighting/UI asset coverage, localization binding, balancing and performance passes | No missing essential mapping, placeholder hiding identity, unreadable tell or broken critical path |
| HBW.11 — expanded region/problem | M8; G6, HBW.02 | World / narrative | Second region and persistent civic problem, travel/recovery, contracts and economic sources | No new hardcoded quest primitive; low-stat/solo/depleted alternatives, region cycling and save continuity |
| HBW.12 — Ilyan and loyalty stories | M8; HBW.07, HBW.08, HBW.11 | Companion / narrative | Ilyan recruitment/kit/knowledge and one complete loyalty story per companion | Independent companion agency, late-join level reconciliation and shared nonromantic utility |
| HBW.13 — complete optional romances | M8; HBW.08, HBW.11, HBW.12, UI.13, UI.16 | Narrative / content production | Ten romance quests, four activities, commitment/continuation/withdrawal, presentation/assets and rewards; all quest/relationship/scene fields editable in runtime UI | Five reachable stages per candidate, actual gameplay, either-player-sex eligibility, no forced route or reward duplication |
| HBW.14 — M6 reward ledger / M8 expanded progression | HBW.03 for ledger; M8 integration adds HBW.11 | Systems | Register nonromantic quest/milestone XP/currency/supply sources, closure recovery and prerequisites before content lock; then levels 1–10, all node grants/assets, respec/recipes/rune acquisition | Reach 2,700 XP from every imported outcome without romantic XP or debug grants; all 18 nodes work through legal alternate builds |
| HBW.15 — M5 first migration / M8 expansion | ENG.06, HBW.04, HBW.05; M8 adds HBW.11–HBW.14 | Persistence / QA | M5 migrates a real quest/evidence/title fixture; M8 adds expanded defaults, safe entry triggers and retained outcomes; UI.18 exposes comparison/recovery | Completed/closed/concealed/absent-companion saves preserve claims and agreements; meet the previous-two-shipped-major-formats policy from the shared persistence plan |
| HBW.16 — release/support package | M9; G7, G8 for expanded scope | Release / QA | Selected production catalogs, documentation, migrations, clean-install artifacts and support matrix | Scoped G9 evidence and companion packaging; opening and expanded release claims match installed content |

A range of work-package references in this table denotes all applicable artifacts in that range, not a shortcut around their gates. Narrative/World/Relationship implementations are generic modules; hb packages register concrete definitions, presentation mappings and fixtures.

For multi-stage dependencies, only the named earlier handoff is needed to begin a task. HBW.06 uses HBW.07's M5 party baseline; HBW.07 does not depend on the finished quest or relationship arc. G5 leaves relationship interpretation pending for G6. This prevents a circular requirement to finish Mara's full story before the underlying quest/party services can be integrated.

## First playable build and combat maturity

The first M3 playable is deliberately small: a legal Wayfarer, movement/camera, one prepared room, one target, equipment and save/restore. It already uses runtime authoring and real owners. Avoid a second prototype code path that later has to be reconciled with campaign state.

M4 expands in four ordered increments:

1. **Contact and consequence:** Light/Crescent, stamina, actual sweep/contact, guard/parry/dodge, armor, stagger and life. Add hit/miss/block feedback before adding attack count.
2. **Skill expression:** Rising/Finish and exact timestamp/handoff rules; bow and real arrows; charged Stormlance with aiming/rig cues. Compare deliberate timing, random mashing and defensive exits.
3. **Connected mechanics:** Spark proc, Armed Sigil release, Conductive producer/consumer, Wet, protection, treatment, source loss and reserved-resource failure. Every action has animated presentation appropriate to its claims.
4. **Encounter reading:** scavenger, slinger, hound and guardian; pressure limits, tells, conductor/phase state, retreat and noncombat shutdown hooks. Add spectacle only after camera and threat readability pass.

The action laboratory proves all relevant APIs with recorded input and labeled grants. The actual opening uses its earned L1–L4 progression. At 250 cumulative XP, a player is L3 with five available starting/earned talent points; Measured Edge + Rising Cut + Storm Finish costs four. Aid 50 + inspection 50 + safe alternate access 150 can make that choice available before the guardian. Access must be physically safe; awarding this milestone cannot mark an unsafe bridge repaired.

The expanded L10 build has 12 talent points and 78 purchased attribute points before temporary effects. A complete 12-point track is affordable; all three tracks are not. Validate every node through legal alternate builds plus explicitly labeled all-grant diagnostics, never by pretending one normal L10 character owns all 36 points of talents.

HBW.14 must turn that mathematical threshold into an actual content ledger before expanded content lock: quest ID, milestone/claim ID, XP/currency/supplies, prerequisites, alternate solution, failure/recovery and runtime editor route. A completed opening needs 2,250 more XP to reach 2,700; a 200-XP responsible-closure save needs 2,500. Restoring safe access/danger later claims only the missing original milestones; those claims cannot also pay as new regional milestones. Provide a viable nonromantic progression path for every imported outcome, with no required companion, random drop, forced repair choice or migration XP injection. If a closure remains permanent, budget equivalent substantive civic work rather than assuming the original 450 XP. Optional additional rewards remain explicitly bounded; romance continues to award zero level XP. Author and simulate this ledger in Characters → Progression and Story → Quests, and fail G8 if any required reward source remains unspecified.

The complete main quest awards 450 XP and 120 crowns once when all applicable successful milestones are met. Responsible closure awards only its completed milestones and offers recovery. Do not test every outcome against an invented automatic full payout. No extra enemy-kill XP is layered on top of objective XP.

### Action and talent production checklist

All 18 talent names must resolve through their existing catalog: Measured Edge, Rising Cut, Storm Finish, Patient Guard, Counterstep, Keeper's Rhythm; Kindling, Stormlance, Held Spark, Clear Mind, River Circuit, Hearth Aegis; Field Dressing, Patient Aim, Scent and Sign, Careful Mixture, Quiet Passage, Shared Shelter. Some grant actions, others replace coefficients or add services; each needs its actual consumer and explanation.

For every action/variant produce: entry control or AI policy; source/slot eligibility; resource reservation and commit; target/LOS/range; phase and attack-group data; movement/body/hand claims; animation/socket mapping; cue priority; interruption/cancellation; cooldown; source removal; save readiness; and a usable runtime form. Staff Light, preparations, salve, revive and companion signatures are additional leaf entries even where absent from the primary 15-row action table.

The bow's UI must show the real shot solver, including obstruction and Dexterity effects. A changed reticle animation without a changed committed shot does not pass. Likewise, equipping a proc cannot be implemented as a VFX-only hit callback. Trace the causal job to its actual ability activation and once-only damage/resource result.

## Bellwether world and spatial production

Use the opening manifest's approximate 900×700 m cluster and eight anchors: square, inn/workshop, inspection lodge, reedbank ferry, crossing approach, bridge, toll house and south landing. Prepare two interior sets. Confirm usable paths, navigation links, camera behavior, interaction reach, lighting contrast and safe-ground anchors in the blockout before environment dressing.

The ferry is an authored transfer/interaction, not a new boat simulation. The bridge has prepared closed/repaired states and separate inspected access facts; navigation changes follow committed state. River/marsh hazards supply bounded exposure records; World owns the material/exposure state and StatusEffects owns actor Wet/Burning/poison. Prepared placements and state transitions are editable through World forms and numeric alternatives to gizmos.

At M4 a small arena proves collision, guardian/conductor, rest/retreat and material cases. M5 connects the full route graph and persistent regions. Test walking every critical route with minimum legal attributes, no companion, depleted optional supplies and the appropriate failed/closed world variant. Do not rely on free climbing, general construction or an unadvertised teleport.

World dressing needs a functional pass for silhouettes/landmarks, a gameplay pass for enemy/camera/readability, then lighting/audio/weather and optimization passes. Every asset row records catalog ID, platform/rig support, source/licensing, memory/LOD budget, collision/nav representation and delivery date. Runtime authoring places/configures prepared content; DCC and bake work stays in the asset pipeline.

HBW.07 supplies bounded civilian appointments and distant abstract scheduling through AI, with safe-anchor fallback after a failed path or region reload. Rest/travel advances the game calendar once and exposes due opportunities without replaying unique events or vendor replenishment. Social handles witnessed theft/assault, report propagation and title recognition; Narrative supplies absent/dead role alternatives. Contextual banter uses tone, location, known events and cooldowns, with dialogue/danger priorities preventing chatter from obscuring a telegraph or repeating inappropriate celebration.

## Quests, investigation and consequence implementation

Build Narrative's reusable objective primitives around actual registered owner operations: inspect/observe, interact, compare/interpret, talk/choose, acquire/transfer, repair/prepared-state change, defeat/shutdown, reach and report/disclose. Each declares pre-acceptance credit, progress owner, cancellation, role substitution, reset and checkpoint behavior. A quest-specific condition can compose these before a new native primitive is considered.

The Broken Crossing implementation must keep five concepts separate: physical route safety, guardian/ward danger, observed evidence, public disclosure and individual NPC knowledge. A hidden fact is not a player notebook entry. Insight can offer an interpretation; it cannot publish truth automatically. An accusation prepares the appropriate disclosure and reaction, not a global overwrite of everyone’s memory.

| History to author/test | Required result |
|---|---|
| Combat solution | Defeat resolves danger once; access/safety still checked; no automatic confession |
| Ward repair | Valid controls resolve danger without kill XP or a duplicate guardian reward |
| Negotiated support | Actual promised supplies/access enable shutdown; dialogue alone cannot fabricate delivered materials |
| Temporary ferry/access | Safe alternate can award access early; bridge remains closed until actually repaired |
| Concealed responsibility | Physical safety can justify the title; public account and later known betrayal remain separate |
| Responsible closure | Missing access is visible; supplies/recovery route and partial earned milestones remain coherent |
| Merchant absent/dead | Osa or document evidence fills the declared role; no forced resurrection |
| Mara absent | Critical quest remains solvable; later reactions wait for knowledge |
| Early evidence/repair | Credit uses declared early rules and stable claims; accepting the quest cannot repeat rewards |
| Reload before consequence dispatch | Saved Narrative inbox produces the consequence once after restore |

The Unpaid Kiln, A Lantern for the Ferry and The Inspector's Return have separate objective/reward ledgers. The later inspection is a previewable, authored consequence fixture in the opening when its campaign time gate is not yet part of playable content. An expanded release advertising its follow-up must provide that reachable content, not only an authoring button.

Bridgekeeper acquisition, display and equip are distinct. +10 maximum stamina belongs to the equipped title source and does not refill current stamina. Vendor discount requires recognition and uses the shared total discount cap. A correct title test compares knowledgeable and uninformed vendors, then revokes/re-equips without healing, duplicated grants or erased cooldowns.

## Mara, Ilyan and optional relationships

Mara is an engineer with a motive and boundary, not a resource dispenser. Implement Grounding Pin/Brace, finite resources, useful AI fallback, companion command feedback, independent knowledge, ordinary Downed recovery and protected custody. Her recommended build uses the existing point budget. Recruitment/dismissal cannot replenish supplies.

Mara's opening scenes cover repair, mentor conflict, a difficult promise, personal repair and friendship/interest/defer/decline at the appropriate eligibility. The early independent-inspection role and scene defined in the story plan let an honest successful path earn Trust 10 + 10 + 15 = 35 without waiting for The Inspector's Return. That later follow-up is a different consequence and cannot award the promise memory twice. G6 proves this reachable early path and the engine's agreement lifecycle in isolated fixtures; G8 validates both complete playable arcs. A clearly unfinished future arc is not described as complete romance.

Ilyan joins in the expanded pack with Disrupting Shot/Call the Opening and his own motives, knowledge and promised obligations. Late recruitment catches up to campaign XP without repeated grants or shared health. Both companions can be absent; mandatory story paths remain complete.

Male presentation uses male/he/him and female presentation uses female/she/her, regardless of biology. Mara is female and Ilyan male. Either adult player sex is eligible for either candidate. Attraction, mutual interest, stage, unresolved conflicts and explicit agreement remain separate conditions. Friendly choices, high Presence, gifts and closing a UI never establish consent or commitment.

Shared utility stays nonromantic: Mara's Clearbreath recipe after independent inspection also has the herbalist purchase route; Ilyan's optional road-lodge report also has a public survey source. Record those as stable grants. Optional romantic adventures add their own personal/cosmetic outcomes and currency without becoming the only way to obtain essential systems.

### Expanded romance production batches

Quest suffixes and exact objectives remain in the story catalog. Each batch includes playable interactions/encounters, scene roles, localized dialogue, reward claims, interruption/recovery, animation/audio and editor fixtures.

| Candidate | First production batch | Second batch | Final batch |
|---|---|---|---|
| Mara | Lanterns Along the Lorn; lantern-making activity | The Borrowed Blueprint; river picnic; Two Bearings and explicit commitment choice | The Next Contract; Return in Winter; withdrawal/absence/kept-or-broken-plan variants |
| Ilyan | The Unsealed Letter; shared map-and-letter puzzle | A Festival Debt; dance practice; Two Roads Home and explicit commitment choice | The Missed Letter; The New Posting; withdrawal/absence/kept-or-broken-plan variants |

Each arc contains three courtship quests, two activities and two continuing quests after commitment. Together they create ten quests and four activities, including four continuing quests. Each quest awards 50 crowns once and zero level XP; five quests total 250 crowns for a complete arc. Activities pay no extra currency and do not repeatedly grant unique relationship milestones. Cosmetic/keepsake/journal rewards are individually cataloged and have explicit custody/claim rules.

A complete arc targets 150–270 minutes including connective scenes. This is a production target requiring observed playtime. It is not additive guaranteed campaign length: players may decline, stop, or choose one exclusive commitment. A complete shared friendship arc remains meaningful while the player deliberately skips the substantial romance-specific adventures.

Test interest, defer, decline, rejected commitment, breakup during a quest, current partner absence, recruitment order and save/reload at each claim/agreement boundary. Withdrawal preserves earned rewards and returns protected items through declared custody; it cannot strand the main campaign. Scene skip changes presentation only. It cannot finish a route puzzle or bypass explicit agreement.

## Player UI and runtime authoring deliverables

Use the existing [Hearthbound layouts and input map](../Profiles/Hearthbound/05-UI-Layouts-and-Runtime-Authoring.md). Implement responsive constraints rather than fixed screenshot coordinates. At 200% text, optional preview panes become tabs while explanations and actions remain available.

| Screen/task | Milestone | Domain source and runtime configuration |
|---|---|---|
| Creation/background/build preview | M3 | Profile/Stats grants, point bounds, presentation, prepared appearance/voice; Project → Profiles → Creation |
| Character/talents/equipment/titles | M3 basic, M5 complete | Stats/Items/Title queries with source explanations and typed equip/respec commands |
| Field HUD, aiming and timed action feedback | M4 | Stats, Abilities, Actors, Aiming and Party snapshots; Interface → Screens, Combat → Aiming/Presentation |
| Journal/evidence/people/places | M5 | Narrative known records plus World discovery; theory notes never mutate truth |
| Dialogue/objectives/consequences | M5–M6 | Narrative scene/quest state, explicit choices, roles and interruption checkpoints |
| Companion/relationship screens | M6, M8 expanded | Party/Relationship filtered queries, invitations and command policy; no hidden score leakage |
| Settings/input/accessibility | M3 onward | Remapping, chords, toggle alternatives, independent timing/aim assistance, subtitles/audio/motion, safe apply |
| Avatar/animation/audio configuration | M3 appearance, M4 action, M5 scene | UI.16: prepared avatar/UMA ranges, wardrobe/rig/physical mappings, clips/blends/sockets/cues, mix/haptic priorities and scene presentation |
| Localization/preferences/recovery | M2–M3 base, M5 full screens | UI.17–UI.18: runtime translated-content editing, user settings migration/reset, campaign Save Browser and content-patch conflict/recovery |
| Map/vendor/craft/rest/travel and notification history | M5 | UI.19: approved screen/query bindings over World, Narrative and Items; price, readiness, discovery and knowledge remain authoritative |
| Fixture/trace/replay workbench | M2 baseline, M4–M6 domain workflows | UI.20: real owner services, versioned input/seed and scoped failure cases; diagnostic grants cannot enter normal campaigns |
| Pause settings and tactical planner | M2 policy, M3 input, M4 player/surprise, M5–M6 party | UI.21/UI.22 over ENG.29/ENG.30; independent manual/menu/surprise switches, reason/Resume, actual orders and hidden-information filtering |
| Authoring profile dashboard | M2 skeleton, M7 coverage | Identity, Starting character, Combat, Progression, Story, World, Interface, Validation routes to the actual owner records |

Controller chords must consume their face-button actions; an ability selection cannot also dodge/jump/interact. Menu transitions clear only unaccepted buffered gameplay input, preserving accepted actions/tokens according to their policy. Counterstep uses a fresh Light request and consumes its token only on accepted activation; a denied request explains why instead of silently attacking differently. Command-menu pause is optional and independent of manual/surprise pause. All three use plan 32's clock/reason/input policy; selecting Action keeps commands live. Pause cannot manufacture a perfect input grade.

The canonical runtime author workflow changes a background, Strength/Dexterity bindings, a Guard window, a hit-triggered skill, one quest outcome, a relationship gate and a HUD layout; then undo/reopen/publish/activate and play. Search and backlinks connect each task without losing dirty work. Runtime editing is complete only when it changes actual behavior.

## Production inventory and asset gates

Track each content entry through: specified → blocked out → playable → reviewed → presentation complete → localized → performance checked → target verified. A feature manifest links every entry to runtime fields, providers and fixtures; production status cannot replace those technical checks.

| Family | Minimum opening obligation | Expanded obligation |
|---|---|---|
| World | Eight places, two interiors, bridge/ferry/ward state variants, safe anchors and alternate routes | Second region/problem, additional contracts and romance route/season variants |
| Characters | Four background kit variants, supported player range, Mara, supporting/replacement NPCs, three enemy roles and guardian | Ilyan, loyalty and romance participants with supported scene roles |
| Gameplay | Core action catalog, real gear/consumables/preparations, title, three tracks and labeled advanced fixtures | All L1–10 grants/assets, optional Spark rune acquisition and complete economy/respec loop |
| Narrative | Main quest, optional/recovery definitions, evidence, public account, early relationship scenes and later-consequence fixture | Two loyalty stories, ten romance quests/four activities, second regional resolution |
| Animation/audio | Locomotion, turns/stops, all supported action phases/handoffs, defense/control/downed/revive/treatment, two dialogue posture sets and meaningful cues | Node/power variants, paired activities, continuing scenes and final selected performances |
| UI/localization | All selected player/author forms, help, subtitles, focus, known-data filtering and long-text fixtures | Every added field/quest/scene/item and migration explanation |

“Supporting NPC role” is not an actor count or voiced-line estimate. Before G6 estimate actual speakers, line/branch counts, animation sets, VFX, audio events and required locations; assign delivery owners and costs. Lock dialogue/branch revisions before recording, then track pickups by stable line ID. Keep subtitles and skip behavior in prototype scenes so cinematic polish cannot later remove accessibility.

A content budget includes worst-case simultaneous actors/effects/voices and asset residency, not just file size. Review the combined encounter with production rigs and UI. Re-test action readability after lighting, VFX and audio changes; visually attractive effects can still fail the combat gate.

## Playtest sequence and go/no-go

M4 tests deliberate timing, threat interpretation, recovery and whether stat changes are perceptible. M5 tests alternate-route discovery and clue versus truth. M6 tests the complete pacing arc, Mara's agency, choice consequences and author-to-player handoff. M7/M8 test production readability, economy/progression and optional relationship gameplay. M9 repeats these on release candidates after optimization and migration work.

Use recorded uncoached tasks and observed misunderstandings. A forced explanation by the designer is a failure signal, not proof the UI is clear. Log where players stop experimenting, why a hit felt unfair, which clue they misunderstood and whether a romance choice sounded optional. Revise the responsible content/form, then test again with new participants.

The opening can pass without a complete expanded pack, but its published feature list must be accurate. The expanded pack cannot pass with missing Ilyan quests, dialogue-only substitutes for romantic adventures, inaccessible high-level grants, or migrations that discard prior relationships. Full campaign production remains a later, separately costed decision.

## Optional pause integration through Hearthbound

ENG.29/UI.21 establish control/policy before content work; ENG.30/UI.22 prove real player orders and surprise detection at M4. HBW.03 includes the selected policy/providers and the same authored skills in live and paused fixtures. HBW.07 integrates real roster, Mara sensing/commands and ordinary downed permissions at M5–M6. HBW.09 includes pause settings, reason/Resume, live commands and the unsafe-save explanation in the complete opening.

Use the existing scavenger/slinger and guardian fixtures for observed-warning, hidden/same-tick impact, simultaneous threats, active combo/armed action and legitimate disengagement. No extra encounter or reward is required. HBW.15 migrates effective policy/episode records without replaying pending orders. G6 and G9 include all optional switch combinations and uncoached use; full-suspend remains separate. [Plan 32](../32-Optional-Real-Time-Pause-and-Surprise.md) is the semantic authority.
