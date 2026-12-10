# Experience, Research, and Game Profiles

[Index](README.md) · [General plan](00-General-Plan.md) · [Validation](18-Production-Roadmap-and-Validation.md)

## Evidence and interpretation

The reference games demonstrate different strengths. They are not a specification for combining every mechanic into one default experience. Nintendo's developers describe experimentation, understandable rules, and welcoming unanticipated solutions; that supports designing reusable world interactions. It does not establish that every player enjoys construction. [Nintendo interview](https://www.nintendo.com/au/news-and-articles/ask-the-developer-vol-9-the-legend-of-zelda-tears-of-the-kingdom-chapter-5/).

BioWare describes relationships that evolve with actions and choices whose emotional impact matters. Its historical-world-state design explicitly carries companions, romance, and consequential decisions forward. Our inference is that relationship memory and persistent consequences deserve shared infrastructure rather than isolated conversation scripts. [Inquisition production goals](https://blog.bioware.com/2014/07/22/dragon-age-inquisition-update/), [Dragon Age Keep](https://blog.bioware.com/2013/08/28/the-dragon-age-keep/).

CD Projekt RED's published GDC session descriptions identify emotional impact, narrative brevity, choice/consequence structure, novelty, and production effectiveness as quest-design concerns. Those abstracts support a balanced planning lens; the full recordings were not reviewed for this document. [Quest-design session](https://www.gdcvault.com/play/1028897/10-Key-Quest-Design-LessonsStartup).

Mass Effect 3's official manual documents squad powers and player commands. We adopt coordinated abilities and tactical readability as a profile goal, not a claim that its combat model suits every RPG. [Official manual](https://eaassets-a.akamaihd.net/eahelp/manuals/mass-effect-3-manuals_Microsoft%20XBOX360.pdf).

The upcoming Fable is a reference for intended identity, reputation, and social consequence. Announced material is not evidence of final shipped quality. Use only verified announced mechanics when revising its profile. [Official Fable page](https://www.xbox.com/en-US/games/fable).

## Pillars and tests

| Pillar | Decisions producing the feeling | Necessary interaction | Failure mode | Playtest evidence |
|---|---|---|---|---|
| Mastery | Commit, cancel, reposition, combine, prepare | Input + animation + enemy telegraphs + recovery | Opaque hits or one optimal rotation | Players explain misses and improve against a repeat encounter |
| Agency | Choose a solution and accept a tradeoff | Quest state + faction response + persistent change | Different lines lead to an indistinguishable result | Players identify at least one consequence of their choice without prompting |
| Curiosity | Notice a landmark, infer a rule, try a route | World affordances + traversal + rewards | Icons replace observation; travel has no decisions | Unprompted detours and explanations of what attracted attention |
| Expression | Build around a preferred style | Progression + equipment + abilities + encounter variety | Many options, one viable build | Multiple successful builds with different action patterns |
| Attachment | Learn a character, disagree, help, reconnect | Memory + scenes + downtime + consequences | Approval farming or romance ends at commitment | Players recall motives and describe a changed relationship |
| Understandable surprise | Combine known rules in a new context | Materials + effects + bounded simulation | Arbitrary exceptions or instant unreadable cascades | Players predict a rule, test it, and update their understanding |

These are design hypotheses. Validate them in qualitative sessions before optimizing telemetry. Voluntary experimentation and comprehension are more useful than maximizing session length through friction.

## Loop and pacing design

At 1–10 seconds, the player reads a threat, chooses an action, sees a clear result, and reassesses. Sound, animation, camera, and UI must agree about readiness and impact. A perfect formula does not rescue poor input response.

At 2–10 minutes, an encounter, conversation, investigation, or traversal challenge offers a small arc: anticipation, a choice, complication, and resolution. Enemy mixes should ask different questions of the same build. Investigation should involve evidence interpretation rather than only following a highlight.

At 30–90 minutes, progress changes something recognizable: a capability, a relationship, a location, or an understanding of the story. Return-to-settlement scenes create contrast and give companions room to respond. Avoid mechanically requiring the player to exhaust every companion's conversation after every mission.

Across a campaign, accumulated choices shape identity and belonging. Delayed consequences need intermediate reminders so they feel earned. Quest previews in authoring show the promised consequence, its reminder beats, and its eventual payoff.

An encounter rhythm profile defines target intensity, recovery space, traversal novelty, dialogue opportunities, and reward cadence. It is a review aid rather than a script that automatically makes a game entertaining. Designers annotate deliberate exceptions.

## Three supported starting profiles

| Setting | Hearthbound | Frontier Company | Wildsong |
|---|---|---|---|
| Fantasy | Grounded fantasy adventure | Science-fiction squad drama | Systemic fairytale adventure |
| Combat | Melee commitment, spells, preparation | Aiming, cover, squad powers, shields | Mobility, tools, materials, improvisation |
| Party | One active companion | Two active squadmates | Optional companion |
| Story | Authored investigations and difficult choices | Mission arcs and loyalty conflicts | Reactive villages and exploration stories |
| Romance | Slow trust and private scenes | Mission/downtime interplay | Personality, social memory, recurring activities |
| Progression | Classless skills and equipment | Role specializations and squad synergy | Utility unlocks and broad experimentation |
| Failure | Checkpoints; authored quest recovery | Encounter retry and squad recovery | Recoverable systemic mistakes |
| Optional emphasis | Alchemy, tracking, contracts | Tactical pause, advanced cover | Construction, housing, environmental chains |

All profiles use the same identity, rule, ability, narrative, and save contracts. They select different definitions and installed capabilities. A profile cannot merely hide unsupported mandatory dependencies.

The full packages are now specified in the [profile library](Profiles/README.md), with separate folders for [Hearthbound](Profiles/Hearthbound/README.md), [Frontier Company](Profiles/FrontierCompany/README.md), and [Wildsong](Profiles/Wildsong/README.md). Their original settings are the Mereward Marches, the Reach, and Aster Vale. Reference-game research informs experience goals; these settings/characters/mechanics are original proposals rather than claims about those games.

Hearthbound tests the Broken Crossing's evidence, melee and community consequences. Frontier tests Meridian Reach's aiming, shield/cover tactics and crew decisions. Wildsong tests the Missing Morning's traversal/material reasoning and village agreements. All include explicit friendship and romance continuation, known stat/skill budgets, responsive UI layouts, and concrete profile-specific acceptance suites. The shared [profile contract](29-Starting-Profiles-and-Campaign-Contracts.md) prevents story-tool softlocks, duplicate creation/reward grants and unsupported capability promises.

## Tensions and deliberate choices

Animation commitment and instant cancellation are conflicting combat goals. Each action declares its cancel windows; accessibility may widen timing within a named profile rather than silently changing every animation. Tactical pause must define which clocks and input maps stop. Weapon durability is off in the default profile because the framework should first prove interesting equipment decisions without replacement chores; Wildsong may enable it with repair/recovery options.

Authored narrative and systemic freedom can conflict when a player removes an important actor or object. Prefer alternate evidence, successor roles, remote contact, or acknowledged failure over unexplained invulnerability. Critical exceptions remain visible in the author's dependency tools.

Romance is optional but contains substantial exclusive gameplay: three courtship quests, two shared activities and two continuing quests per completed candidate arc, budgeted in the relationship/profile plans. Declining it skips those personal adventures. Friendship retains equivalent core companion utility, while essential abilities and main-story completion remain available without romance. Personal/cosmetic rewards and modest ordinary currency acknowledge the optional play without making romance a requirement for the strongest build.

## Content review rules

The required action slice must make **timing, positioning, and preparation** useful independently. Timed combos reward a deliberate press inside an understandable window; repeated presses do not guarantee the perfect grade. Enemy telegraphs provide enough information to choose between continuing the chain, defending, and repositioning. A failed follow-up gives a readable reason and leaves a viable recovery path. A boss must expose opportunities to use the tools it teaches, with no compulsory full-screen effects obscuring those opportunities.

Build expression must be felt in control as well as read in a damage number. Compare a Strength build that hits harder with a Dexterity build whose actual aim settles faster and sways less. Do not make a low-stat build unusable: bound the worst handling, retain accurate visual feedback, and test early progression. Separate cosmetic motion reduction from gameplay assistance. Wider timing windows, reduced physical sway, and automatic follow-up are named assistance rules with accurate previews, never hidden changes to the reticle alone.

EXP-06 asks players to demonstrate a deliberate three-step combo, explain an early/late failure, and decide when to abandon it for defense. EXP-07 asks players to distinguish Strength and Dexterity effects through play, then correctly explain the item/stat comparison. EXP-08 tests the encounter's combat → recovery → companion reaction → exploration pacing without repeated tutorials or reward spam. These extend EXP-01 through EXP-05; the [production protocol](18-Production-Roadmap-and-Validation.md) records observed results rather than asserting fun from the feature list.

Every substantial side quest needs a motive, an interesting action or decision, and a changed state. A collectible sequence may be a deliberate relaxation activity, but cannot masquerade as a rich narrative quest solely because it has dialogue. Loot should produce a decision or support a desired resource loop. Avoid filling every map location with obligatory chores.

Each companion pitch identifies a desire, a contradiction, a boundary, a behavior under stress, and a reason to stay with the party. Romance pitches add attraction, conflict, vulnerability, commitment, and continuing change. Banter is contextual and remembered; it is not background noise played on a timer regardless of recent tragedy.

## Acceptance and ownership

The creative director owns experience pillars; systems and narrative leads own profile coherence. P0 tests basic combat comprehension and the authoring concept; P3 tests the whole slice with players who did not build it. EXP-01: explain one combat failure. EXP-02: identify a consequential choice. EXP-03: discover a valid unscripted solution. EXP-04: describe a companion's motivation and relationship change. EXP-05: show three viable build approaches. Thresholds and observation protocols live in the production plan and are revised from evidence, not presented as measured results.

## Optional pacing and audience validation

The engine now supports the optional pacing contract in [plan 32](32-Optional-Real-Time-Pause-and-Surprise.md): real-time action, manual planning pause and independently selected surprise auto-pause. These are design hypotheses for broader access, not a claim that pause automatically improves every encounter. Test players who prefer continuous action as well as players who benefit from extra planning time. Compare threat comprehension, order failure, camera information, combo learning, interruption frequency and ability to disable the mode. No critical route or reward assumes pause is enabled; additional time to decide does not grant extra simulation time.
