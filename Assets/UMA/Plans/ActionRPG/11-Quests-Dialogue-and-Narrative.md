# Quests, Dialogue, Scenes, and Consequences

[Index](README.md) · [Relationships](10-Relationships-and-Romance.md) · [Persistence](15-Content-Persistence-and-Mods.md)

## Purpose and ownership

Support authored stories that acknowledge player initiative, failure, and different solutions. Narrative owns quest runs, objective state, dialogue sessions, authored world facts, scene checkpoints, and scheduled consequence plans. It does not directly own inventory, faction standing, relationships, or physical entities; operations affecting those domains are prepared through their contracts.

Required dependencies are Core and Rules. Objective/effect primitives declare their actual capabilities. A conversation-only quest can run without combat. Presentation is an adapter for voice, gesture, and cinematics; it cannot independently decide a quest outcome.

Narrative also provides the Evidence and Missions capabilities specified in [29](29-Starting-Profiles-and-Campaign-Contracts.md). Evidence records observed/reported/inferred/established information and player notes separately from authored truth and Social knowledge. Missions own run state, approach/roster references, extraction/debrief and consequence orchestration; World, Items, Party and Stats keep their own mutations. These shared contracts support Hearthbound's investigation, Frontier's contract/log disputes and Wildsong's experiments without a bespoke truth or reward service per profile.

## Definitions and runtime state

QuestDefinition includes scope, repeat policy, availability, activation, objectives, branches, journal entries, consequences, rewards, cancellation/failure behavior, and content revision. ObjectiveDefinition defines completion query/event, pre-acceptance credit, count/quantity, target role, visibility, and fallback. DialogueDefinition contains speakers/roles, lines, choices, conditions, intent tags, operations, scene requests, and checkpoints.

Facts are typed and namespaced, with explicit scope: campaign, region, quest run, character, or conversation. An objective does not invent a second global `bridgeFixed` flag. Use a declared fact such as `demo.fact.bridge_repaired`, with an owner and allowed writers.

QuestRun stores stable run ID, pinned definition revision, state, objective results, chosen branches, reward claim IDs, deferred consequences, and local variables. DialogueSession stores participants, selected choice, current checkpoint, pending scene request, and commit state. Text localization keys are stable; translations and voice assets are content references.

## Quest lifecycle and flexible solutions

Lifecycle: unavailable → available → active → resolved-success/resolved-failure/abandoned. Optional suspended state handles missing participants or deferred conditions. Failure is a meaningful resolved outcome where authored, not always a red journal label followed by a dead end.

Objectives may be sequential, parallel, any-of, optional, timed, or conditional. Pre-acceptance policy is explicit: current-state query, historical-evidence credit, or must-occur-after-activation. Possessing an herb before meeting a healer can count; an escort may require the actual escort sequence. Designers see this choice in the objective form.

Target references prefer roles with bindings and fallback candidates over fragile scene-object references. If an actor dies, disappears, or becomes hostile, the quest can select alternate evidence, a successor, remote contact, changed outcome, or acknowledged failure. If no fallback exists, validation surfaces the dependency.

A systemic solution reports domain facts—bridge traversable, hostage safe, hostile group dispersed—rather than forcing a specific animation or interaction sequence. The quest can recognize those facts regardless of whether the player fought, negotiated, or used construction.

## Choices, consequences, and atomic outcomes

Choices state intent clearly and preview only what the character plausibly knows. Not every choice needs a morality label. Consequence plans can include immediate response, a later reminder, a changed encounter, relationship interpretation, faction reaction, and epilogue.

A resolution transaction prepares quest state, fact changes, item rewards, title grants, and relationship operations together. Each unique outcome has an operation ID derived from quest run and outcome entry. Replaying an event or loading the same checkpoint cannot award twice. Delayed consequences have their own saved operation IDs and eligibility windows.

Conflicting writers use explicit policies. A settlement-control fact has one authority operation; two quests proposing opposing rulers must resolve through a narrative priority/choice rule rather than last-write-wins. Temporary scene reservations prevent two conversations from simultaneously taking the same actor. Reservations expire or release on cancellation.

## Combat objectives and reliable consequence delivery

Combat objectives select explicit outcomes: hit, damage threshold, guard break, nonlethal incapacitation, revive, final defeat, or encounter clear. A kill objective consumes the target LifeId's unique Defeated outcome, not a zero-health poll or DamageResolved count. Filter by quest role, source attribution, ally/environment credit, origin tags, and pre-acceptance policy. A boss with multiple colliders or phases still awards one configured objective credit. Repeated enemies use encounter-generation policies; campaign-unique objectives cannot be farmed by resetting the encounter.

For required reactive progression, a pure indexed Narrative contributor prepares a durable objective inbox entry with the originating domain transaction. Processing that entry later is idempotent and records its source outcome ID. A save between defeat and objective evaluation must preserve the entry. Ordinary event subscriptions remain useful for UI and recomputable availability, but are not the sole delivery guarantee for irreversible progress. Contributors evaluate committed/proposed outcome data through typed contracts, never inspect partially applied private state.

Outcome preparation can include proposed fact values when validating rewards/titles in the same transaction. This is an explicit typed transaction evaluation context, not a global fact mutation before validation. A failed title or item preparation leaves the quest/facts unchanged. Delayed quest-spawn operations create encounter runs through the Encounters contract, with durable operation IDs and failure/fallback policy.

Scenes acquire Actors claims and can begin only at a legal boundary. A dialogue UI opening cannot cancel a combat recovery or convert an incoming hit into harmless presentation. Authored protected scenes request a visible protection policy; otherwise hard control/death interrupts through the shared lifecycle. Test skip, retry, travel, and resume against the same scene checkpoint.

NAR-08 verifies one boss defeat progresses the quest once across multiple hit zones, procs, and reload before inbox dispatch. NAR-09 verifies nonlethal and companion-assisted branches use their declared outcome/credit rules. NAR-10 verifies a quest/title reward condition can read the same transaction's proposed facts without partial commits.

## Dialogue, cinematic scenes, and pacing

Support conversation trees, reusable exchanges, conditional barks, party banter, ambient scenes, and framed cinematics. Line selection includes audience, tone, recent event compatibility, repeat policy, and voice availability. Dialogue intent tags distinguish friendly, romantic, hostile, deceptive, and neutral responses for tools and optional player hints.

Scene playback requests semantic actions and checkpoints from Presentation. Choosing an option records intent; resulting irreversible operations commit at an explicit authored checkpoint. Skipping jumps to that checkpoint and applies the same outcome once. Interruption can resume, restart the current beat, or select an alternate response. A player's silence or UI dismissal is not automatic agreement unless the scene explicitly presents a timed-choice rule.

Writers annotate tension, expected duration, player action, information delivered, emotional turn, and consequence. Tools flag long sequences without interaction as review candidates, not automatically bad writing. Localized line length and recorded voice duration may differ; gestures and subtitle pacing need flexible timing.

## Runtime authoring

Story → Quests offers an outline/list first, with an optional graph of the same model. The detail pane displays motive, objective contract, alternatives, consequences, journal text, and validation. Graph ports are typed and labeled. Reusable subquests have explicit inputs/outputs; hidden shared variables are disallowed.

Story → Dialogue uses speaker/line/choice rows, a scene preview, and a history simulator. Search supports facts read/written, involved characters, missing localization, unvoiced lines, and content affected by a world-state change. Designers can run a quest with predefined histories: actor dead, item already owned, faction hostile, romance active, or companion absent.

Narrative graphs may contain intentional loops, unlike derived formulas. Loops require a yield/wait or bounded iteration policy; immediate cycles that never await an external change are rejected. A step budget prevents authoring mistakes from freezing the game.

## Example: The Broken Crossing

The bridge is failing; a merchant wants trade restored, Mara wants a safe repair, and displaced families need access. Combat can clear dangerous scavengers, negotiation can secure tools, investigation can expose a faulty contract, and environmental ingenuity can create a temporary crossing.

The resolution distinguishes safe permanent repair, temporary access, concealed negligence, and publicly exposed negligence. A Bridgekeeper title requires protecting civilians and establishing safe access. Mara's trust/respect reactions depend on what she learns and the player's honesty. A later inspection exposes a concealed defect, creating an authored consequence with a reminder beat before its payoff.

The quest checks bridge safety/access facts, not “player clicked repair button.” A dead merchant moves negotiation to an appointed successor or changes the available resolution. Early repairs receive credit through current-state queries. Reward claims remain unique across all successful paths.

## Persistence, validation, and performance

Pin quest-run definitions for the run's lifetime. A package update needs an explicit migration at a safe checkpoint; do not reinterpret an old branch index in a new graph. Save deferred consequences, local variables, role bindings, claims, and scene checkpoints. Restore owner state before activating subscriptions to prevent load-time duplicate outcomes.

Index objective subscriptions by event/query dependency. Avoid polling every quest every frame. Proposal limits: 128 immediate narrative steps per command, 32 scene reservations, and bounded branch simulation runs. Authoring can enumerate finite branches and use sampled scenarios for combinatorial state; it must not claim exhaustive coverage of arbitrary conditions.

NAR-01 credits an early completed prerequisite correctly. NAR-02 supports combat/social/environmental solutions. NAR-03 repeats a completion event without duplicate rewards. NAR-04 saves, skips, and interrupts at each dialogue checkpoint. NAR-05 handles missing/dead/hostile role actors. NAR-06 rejects non-yielding loops and conflicting fact writers. NAR-07 migrates a changed quest from a declared checkpoint. Narrative foundations in P1/P2; integrated quest/romance slice in P3; campaign-scale tools in P4.

## Profile story coverage

Story → Missions, Story → World Bible, Evidence, Dialogue and Quests are canonical runtime libraries, with contextual World/Companion shortcuts to the same records. Notebook/codex unlocks and player theories belong to Narrative; spatial discovery/pins belong to World. Every romantic gameplay branch uses ordinary quest/objective/interaction and reward contracts, including opt-in, withdrawal, gameplay prerequisites and skip-safe scene checkpoints. The profile feature manifests require these editors and production content under [30](30-Profile-Conformance-and-Runtime-Configuration.md).

## Migration, scene pause and player information

HBW.04/UI.12 implement real Narrative/evidence/scenes in M5, including a quest/evidence/title migration before expanded-pack work. UI.19 supplies player codex/journal/service navigation over filtered queries. These deliverables cannot be replaced by an authoring graph backed only by mock state.

Under [plan 32](32-Optional-Real-Time-Pause-and-Surprise.md), objective clocks, scene progression, dialogue deadlines and consequence dispatch freeze with gameplay. Browsing or highlighting a choice while paused does not commit it; Resume alone cannot select dialogue or establish an agreement. Interrupted/hostile scenes retain their declared safe-claim and interruption rules. An auto-pause adds a reason rather than secretly skipping or granting scene immunity. Only legitimately observed attack details reach player UI; full threat diagnostics remain author-only.
