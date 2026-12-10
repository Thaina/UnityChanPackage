# AI, Companions, Factions, and Social Knowledge

[Index](README.md) · [Relationships](10-Relationships-and-Romance.md) · [World](12-World-Exploration-and-Construction.md)

## Purpose and ownership

Enemies create readable tactical problems; companions support the player while expressing motives; civilians make places feel inhabited. AI owns intentions, perception/knowledge, schedules, and decision state. Companion services own the party roster and control orders. Social services own faction standing, witnessed evidence, crime records, and NPC awareness. Relationships owns interpreted bond state and personal relationship memories, not omniscient world knowledge.

Dependencies are Core, Rules, and capability contracts for movement, abilities, world queries, and narrative availability. AI must consume the same valid action commands as a player. It cannot bypass resource costs or target checks through direct state mutation.

## Definitions and runtime state

AgentArchetype specifies senses, goals, tactical roles, allowed abilities, decision policy, schedule, personality tags, and simulation tier. DecisionProfile uses a hierarchical state machine for mode and scored actions within a mode. Reusable sequence nodes handle narrow tasks such as move-to-cover or investigate-sound. Avoid starting with an unrestricted visual behavior-programming language.

PerceptionProfile defines ranges, angles, hearing categories, occlusion policy, update frequency, and uncertainty decay. FactionDefinition defines directional base relations, crimes, standing bands, and response policies. CompanionDefinition adds recruitment, departure boundaries, party role, command options, availability, personal-story references, and banter pools.

Runtime state includes current goal, action/order, local blackboard, perceived contacts, confidence/last-known position, evidence records, schedule appointment, roster status, and faction standing. Distinguish an NPC's suspicion from confirmed knowledge. An observed crime is evidence with witness, time, location, and source, not an automatic broadcast to every actor.

## Decision and tactical flow

Perception updates a bounded contact set. Mode selection chooses idle, schedule, investigate, combat, flee, incapacitated, or scripted scene. Combat scoring considers threat, role, range, resource availability, friendly exposure, cooldowns, and current order. It submits an action request and handles a structured failure reason by replanning.

Decision frequency varies by urgency and distance. Player-adjacent combat agents think more often; distant schedules advance abstractly. Low-frequency decisions do not imply low-frequency collision or ability timing. Hysteresis and minimum commitment intervals prevent rapid action switching.

Group coordination uses limited roles and reservations: flanker, suppressor, supporter, melee pressure, or retreat. Reserve cover/interaction points to prevent several agents choosing the same slot. Telegraphs and turn-taking budgets keep encounter pressure readable without making enemies obviously idle. Difficulty adjusts selected policy coefficients and timing aids, not hidden unlimited resources unless the profile explicitly exposes them.

## Shared action rules and encounter integration

AI uses the same actor action arbiter, ability timelines, hit-confirm requirements, cost rules, status restrictions, and authoritative aiming model as players. An AI skill policy can schedule a synthetic input timestamp after its configured perception/reaction delay; it cannot backdate a perfect input or read a future hit result. Skill level may affect timing error, aim knowledge, and decision quality through visible profiles. It does not secretly remove cooldowns or give UI-only accuracy penalties to the player.

Squad combination plans declare primer capability, detonator ability, target life identity, estimated readiness, and a bounded reservation/expiry. The reservation is advisory; actual primer consumption is atomic through StatusEffects. If another actor consumes it first, AI replans and the UI reports the reason. A queued command never reserves an enemy forever or freezes the player waiting for an impossible combo. Companion abilities can participate in the same linked-skill and combo system with explicit attribution.

Encounter composition, waves, boss phases, leash/reset, and attack-pressure allocation belong to [Encounters](27-Encounters-Bosses-and-World-Continuity.md); AI decides legal intents within those constraints. Perception and locomotion budgets remain in this module. Actors owns downed/dead/control state; an AI view disappearing is not evidence that the actor died. Social evidence for assault, rescue, or defeat carries unique outcome identity and instigator, avoiding one reputation change per collider, pellet, or repeated event delivery.

AI-08 tests shared combo/aim rules with bounded reaction delay and no backdated inputs. AI-09 has two companions attempt one primer and verifies one consumption plus sensible replanning. AI-10 unloads/reloads a boss encounter without restoring defeated actors or resetting rewards. AI debug offers **Why this action?**, **Why no follow-up?**, and **What does this NPC know?** as separate explanations.

## Companion control

Player orders include follow, hold, move, attack, use ability, defend, regroup, and interact. A priority stack resolves player orders, emergency self-preservation, scripted narrative obligations, and default autonomy. The UI shows when an order cannot execute and offers a retry/reposition action.

Recruitment and departure are transactions affecting roster, inventory custody, location, availability, and narrative state. A departing companion cannot strand irreplaceable quest items. Downed, injured, dead, dismissed, temporarily absent, and permanently departed are distinct states. Resurrection and permanent death are profile choices with narrative fallbacks.

Starting profiles share campaign level thresholds while each actor has independent resources, attribute allocation, talents and inventory. Inactive-level reconciliation cannot duplicate grants. Mission deployment locks an explicit roster; extraction reconciles unavailable/downed actors and protected custody. Solo/absent-companion critical-route fixtures are mandatory. Traversal regroup uses authored reached safe anchors and combat restrictions, never an arbitrary teleport across a locked barrier. [Profile contracts](29-Starting-Profiles-and-Campaign-Contracts.md) and the three profile roster plans specify these policies and numerical templates.

Companions have goals and boundaries. A refusal can be authored and explained without making every companion mechanically unreliable. Personal quests, disagreements, and romance use the Narrative/Relationship integration contract. Banter eligibility considers party composition, location, recent events, cooldown, and tone; major grief can suppress cheerful repetition.

## Faction standing, crime, and recognition

Standing is directional: faction A's view of the player is not automatically the player's allegiance or another faction's view. Reputation change operations record reason, source, and audience. Titles provide recognition tags and effects; the Social owner decides whether a particular NPC knows that title.

Crime flow: action occurs → eligible witnesses observe → evidence is recorded → witness reacts or reports → receiving authority updates knowledge → response policy runs. Rumor propagation is bounded by routes/cadence, not every NPC notifying every other NPC. The default avoids continuously simulating a global social network.

Knowledge can be false, incomplete, or stale if the game explicitly supports those features. The first implementation supports confidence and provenance; elaborate deception modeling is a later extension. Narrative conditions distinguish objective facts, perceived facts, and public standing.

## Authoring and player presentation

The AI workbench combines archetype forms, role presets, schedule calendar, encounter preview, perception overlays, and a decision explanation panel. Selecting an agent shows candidate scores, blockers, chosen action, last-known targets, and next decision tick. Designers edit policies and test in a disposable scene.

The Social view displays faction relation matrices, crime-response tables, evidence paths, and title recognition. A witness simulator asks “Who saw this?” and “Who learned it later?” The Companion screen previews orders, availability, personal content, and inventory custody transitions.

Players receive readable ally status, order feedback, companion availability, and contextual social reactions. Developer knowledge values remain hidden unless a game's design deliberately exposes them.

## Persistence, failures, and performance

Persist roster, standing, significant evidence, personal schedule state, and stable knowledge needed for consequences. Recompute path requests and transient tactical scores. On region unload, store schedules/locations abstractly. Do not simulate every footstep of a distant town. On load, validate destinations and fall back to authored safe anchors.

If a path fails, use bounded retries and alternative anchors, then report inability; never loop indefinitely. If a scheduled scene needs an absent/dead actor, Narrative chooses its fallback. If an optional AI module is removed, preserve owned save chunks rather than pretending autonomous actors still work.

Proposed slice budget: 30 nearby combat-capable actors, 100 abstract civilians, and no global all-pairs perception scans. Expand only after profiling. Query batching and spatial partitioning precede complex multithreading.

AI-01 compares AI/player ability costs. AI-02 explains a failed order. AI-03 verifies an unseen crime does not immediately affect an uninformed NPC. AI-04 unloads/reloads a scheduled actor without duplication. AI-05 handles companion departure with quest-item custody. AI-06 prevents oscillating tactical choices and cover collisions. AI-07 applies title recognition only to eligible knowledge contexts. Combat AI in P2; companions/social systems in P3; richer schedules in P4.

## Profile companion and knowledge closure

The runtime profile maps specify recommendation builds, actual two-power companion loadouts, supply caps, departure minimums, and depleted-resource alternatives. Tactical perception/confidence belongs to AI, persistent known claims/standing to Social, and evidence/notebook/codex records to Narrative. Companion/player requests use one ammunition ledger and one availability query. PARITY-07/10 verify this closure in [30](30-Profile-Conformance-and-Runtime-Configuration.md).

## Tactical pause, player sensing and surprise

The AI/Perception capability supplies legitimate player-side as well as NPC tactical awareness snapshots for [plan 32](32-Optional-Real-Time-Pause-and-Surprise.md). Surprise classification uses pre-signal awareness and authorized party observation; it does not read the render camera or Social's hidden knowledge. Combat owns hostility episodes; Core owns pause reasons and consumed trigger acknowledgements.

Pause freezes AI decision/reaction time, sensing updates, cover/pressure leases and path following. Async path computation may complete, but installation waits for resume and validates world/actor revisions. Queued orders use the same action costs/claims as autonomy and expose emergency deferral. M4 ENG.17/ENG.30 proves real player/enemy sensing and orders; M5 HBW.07 supplies party baseline; M6 completes companion interpretation and lifecycle cases. A G5 partial case cannot certify all companion/relationship behavior.
