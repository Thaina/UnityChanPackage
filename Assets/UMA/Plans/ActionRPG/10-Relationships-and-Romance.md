# Relationships, Friendship, and Romance

[Index](README.md) · [Narrative](11-Quests-Dialogue-and-Narrative.md) · [Companions](09-AI-Companions-and-Factions.md)

## Product intent and boundaries

Relationships provide attachment, identity, vulnerability, and evolving stakes. Romance is an authored continuing arc connected to the world, not a terminal reward for filling a bar. Friendship must offer meaningful characterization and a viable path through companion stories.

Relationship services own directed bond dimensions, interpreted memories, relationship stages, invitations, commitments, and conflict/repair state. Narrative owns dialogue sessions, quest runs, and scenes. Social owns what an NPC has observed or learned. An integration operation can update both domains atomically without either implementation depending on the other.

No real-time generative dialogue service is required. The reference implementation uses authored content and deterministic eligibility, allowing writers to control characterization, localization, continuity, and production cost.

## Presentation and optional substantial romance

The project convention is male presentation with he/him and female presentation with she/her, independent of biology. Use that consistent language in dialogue, biographies, UI, localization and voice directions. Each starting profile offers a male and a female adult romance candidate, both available to an adult player of either sex. Eligibility checks relationship history and explicit mutual interest, never the player's sex. Character presentation and localized forms are configured through runtime Character/Dialogue tools.

Romance remains an explicit choice. Ordinary kindness, a loyalty quest, accepted help, a closed menu or elapsed time never starts it. Invitations distinguish Interest, Friendship and Not now; a declined invitation does not return as repeated pressure unless the player deliberately reopens that possibility. Stopping an arc preserves earned items and main-campaign access. The shared friendship route remains complete, with equivalent core companion utility and essential ability access.

Choosing friendship does not unlock all romantic gameplay. Each complete romance has three substantial courtship quests, two shared activities and two playable post-commitment quests, with distinct objectives, encounters or puzzles, choices and persistent personal consequences. The profile story plans specify that content. Players who decline romance skip these optional adventures and their personal/cosmetic rewards; the main campaign remains complete and no essential skill, route or strongest-build requirement depends on romance.

Per complete candidate arc, the initial content budget is three 20–40 minute courtship quests, two 15–25 minute activities, two 20–35 minute continuing quests and 20–30 minutes of connective scenes: 150–270 minutes, approximately 2.5–4.5 hours. These are playtest/production targets, not measured playtime or mandatory waiting. Two candidate arcs are a content inventory, not a promise both exclusive commitments can be completed in one timeline. The expanded pack must fund and implement this scope before advertising complete romances; the opening contains only early invitations/shared groundwork.

Romantic quest rewards are once per campaign/actor/arc/beat. The starting profile defaults give no level XP for these additional branches, preserving the main progression budget, and award declared modest currency plus personal/cosmetic unlocks. Other optional play supplies comparable currency. UI may explain that an optional personal adventure is available, but must not shame the player or present romance as a required completion percentage. A quest's prerequisites/withdrawal/absence policy and reward ledger use ordinary Narrative/Items/Relationships contracts.

## Definitions and state

RelationshipDimension defines ID, range, visibility, decay policy, and explanation style. Examples are trust, respect, affection, attraction, rivalry, and comfort. These are optional dimensions selected per game/character, not universal psychological claims.

RelationshipArchetype defines relevant dimensions, preferences, boundaries, eligibility predicates, transition rules, scene pools, memory interpretation, and commitment policy. ArcDefinition contains beats, prerequisites, branches, cooldowns, required reminders, fallback scenes, and epilogues. MemoryDefinition includes event category, salience, repeat policy, interpretation, and whether it creates a persistent milestone.

State is keyed by directed actor pair. It contains dimension values, stage, milestone set, recent interpreted memories, active invitation, explicit player intent, commitment record, unresolved conflict, completed scenes, and revision. Mutual commitments refer to a shared agreement ID; one directional score cannot silently create a mutual relationship.

## Stages and transition rules

Reference stages: unfamiliar → acquainted → trusted → interest expressed → mutual courtship → committed. Friendship can remain a full branch at trusted and beyond. Conflict, cooling-off, separation, and reconciliation are orthogonal conditions where appropriate; avoid an enormous enum for every combination.

A transition requires a declared predicate plus a deliberate interaction for milestones such as expressing interest and committing. Example courtship eligibility requires trust ≥ 35, the “kept a difficult promise” milestone, and a completed personal scene. Those thresholds make the author's reasoning inspectable; they do not replace the scene's emotional writing.

Commitment is an atomic operation: validate current stage, character boundary rules, player intent, existing agreements, and scene checkpoint; record agreement and scene outcome once. If conditions change before the scene completes, the authored interruption policy chooses retry, alternate response, or cancellation.

Players can disagree and still build respect. Trust and agreement are separate. A character may be attracted but unwilling to commit while a conflict is unresolved. The UI should convey the story reason through dialogue rather than a cryptic “need +5 approval” unless the game intentionally exposes numerical systems.

## Memory and anti-exploit policy

Interpret only evidence the character could know, unless the arc explicitly includes supernatural knowledge. Relationship memories reference the originating Social/Narrative evidence, preserving causality. The relationship owner stores the personal interpretation and milestone, not a second global truth database.

Repeating a gift or trivial compliment uses diminishing or once-per-category effects. Milestones such as protecting a secret are unique operation-backed records. Repeating a dialogue after load cannot regrant trust. High-salience memories persist; low-salience ambient memories have bounded retention and cannot erase milestone history.

Avoid automatic romantic intent from ordinary kindness. Dialogue choices carry author-facing intent tags and player-facing wording. A heart or intent hint is a configurable accessibility/clarity aid. Invitations expire or remain pending according to an authored rule and never become accepted because a player closed the UI.

## Two example arcs

### Mara, the bridge engineer

Mara values competence, honesty, and protecting people from avoidable danger. The player meets her during the settlement's failing bridge investigation. Repairing the bridge helps her immediate goal; exposing her mentor's negligence creates a different, uncomfortable but potentially respectful path.

Friendship beats include a shared repair task, disagreement about responsibility, and helping her choose whether to stay in the settlement. Romance adds explicit interest, a private conversation about dependence, mutual courtship, and a commitment scene after the player demonstrates a difficult promise. Covering up negligence may increase short-term affection but create a later trust conflict when evidence emerges.

After commitment, playable quests and scenes concern shared responsibilities, travel absences, her independent work, and handling another risky contract. A breakup can be respectful, and friendship recovery is authored separately. She does not cease being an engineer when romanced. Friendship offers the same engineering utility unlock; romance adds its distinct optional adventures, personal outcomes and recognition.

### Ilyan, the envoy

Ilyan values independence, wit, and loyalty to people over institutions. Respect can rise through principled disagreement even when affection temporarily falls. Courtship is playful but blocked until the player explicitly addresses an unresolved allegiance conflict.

The central choice is whether to reveal a diplomatic deception that protected refugees but endangered an ally. Supporting or challenging Ilyan can each sustain an arc through different scenes; blindly agreeing is not a universal winning strategy. Commitment requires an explicit agreement about obligations during travel. The profile can author exclusive or another agreed relationship structure; policy is data, not an assumed universal rule.

Friendship culminates in mutual political trust and a joint mission. Romance continues through separation, reunion, and a dispute over a future posting. An irreversible betrayal can end courtship with an authored farewell rather than a numerical threshold silently deleting the relationship.

## Combat, life, and scene integration

Shared danger can matter to a relationship through authored memory categories such as protecting a civilian, respecting a companion's request, reviving a partner, or resolving an encounter without killing. These consume unique, witnessed committed outcomes with an encounter/scene repeat scope. They do not add affection for every damage/healing tick or permit deliberate friendly harm followed by healing to farm trust. Outcome interpretation can distinguish intent, instigator, credited helper, and what the companion actually observed.

Relationship scenes acquire participant and action claims through Narrative/Actors. Combat, hard control, downed state, departure, and final death have authored interruption/fallback paths; a romance scene cannot make someone invulnerable unless an explicit gameplay protection effect was configured. A living actor's region unload suspends availability; final death produces the configured grief/arc consequence once. Revival from downed state does not fabricate a new character relationship identity. Campaign retry restores the entire consistent checkpoint, including memories and agreements.

Rest/wait/travel advances calendar eligibility through [world continuity](27-Encounters-Bosses-and-World-Continuity.md). It may make a scene available but does not automatically play every overdue beat or complete consent/commitment checkpoints. Keep relationship opportunities queued with context, priority, expiry, and reminders. Friendship and romance use the same reliable scene pipeline without turning combat effectiveness into an entitlement to romance.

REL-08 verifies repeated rescue/healing evidence cannot farm a milestone and unwitnessed events do not create omniscient memories. REL-09 tests combat interruption, downed revival, final death, travel, and checkpoint retry around a relationship scene. Runtime tools expose these as named history presets alongside existing relationship previews.

## Ongoing relationship content

Committed relationships need milestone scenes, small recurring interactions with variation, acknowledgements of major quests, and evolving epilogues. Repetition budgets and remembered last-played content prevent the same intimate conversation from looping. Cooldowns pace authored scenes; they are not a substitute for meaningful content.

Detailed starting arcs now live in [Hearthbound](Profiles/Hearthbound/04-Quests-Companions-and-Romance.md), [Frontier Company](Profiles/FrontierCompany/04-Quests-Companions-and-Romance.md), and [Wildsong](Profiles/Wildsong/04-Quests-Companions-and-Romance.md). Each defines adult participants, complete friendship, explicit interest/commitment, unique evidence-backed milestones, attainable mechanical prerequisites, boundaries and two continuing beats. Opening slices prove early arcs; the expanded starter release gates require commitment and continuation content. Profile UI exposes only known summaries while author diagnostics can inspect actual eligibility. No universal affection algorithm replaces these authored arc rules.

Housing, households, marriage, and family are optional modules. Their contracts refer to relationship agreements, residence, responsibilities, and narrative milestones. They do not automatically add economy buffs that make romance mechanically mandatory. Define content scope and staffing before promising a full family simulation.

## Authoring workflow and UX

Story → Relationships shows character arcs, a stage timeline, dimension summaries, memories, and eligible scenes. The author can choose a simulated player history, inspect why a beat is available, and replay branches. Basic mode uses beat cards and forms; advanced mode exposes the transition graph and predicates.

A contradiction checker flags mutually exclusive commitments, scenes requiring both separation and active commitment, unknown prerequisites, repeated unique rewards, unreachable reconciliation, and missing reactions to required campaign events. Writers can deliberately waive a warning with a reason; structural contradictions block publication.

The player relationship screen defaults to descriptive summaries, remembered milestones, and current invitations. It avoids exposing private NPC thoughts the story has not communicated. Numerical visibility is configurable. Rejection and breakup choices are clear and have appropriate confirmation through dialogue, not an unrelated system popup.

## Persistence, performance, and acceptance

Save stages, dimensions, agreements, milestones, significant memories, scene completion IDs, and unresolved invitations. Restore Narrative scene checkpoints and Relationship agreements as one coherent save generation. Content migrations cannot silently convert friendship to romance or replace an explicit rejection with interest.

Evaluate affected arcs when relevant committed events occur, not every relationship every frame. Reference cap: 256 recent interpreted memories per important pair plus a separate compact milestone set. Exceeding limits compacts low-salience history according to rules; never drop unique commitment evidence.

REL-01 proves friendship and romance branches for Mara. REL-02 shows principled disagreement improving respect while lowering affection for Ilyan. REL-03 repeated gifts/dialogue do not farm unique milestones. REL-04 interruption/save/load around commitment produces exactly one agreement. REL-05 NPC knowledge gates reactions. REL-06 a breakup/reconciliation path remains narratively consistent. REL-07 committed relationships have at least two later meaningful beats in the reference content. P3 delivers the integrated early arc; P4 expands continuing content and author tools; household/family modules are P5 optional.

## Pause and opening/expanded evidence boundaries

Tactical pause cannot advance memories, stage, agreement, scene outcomes or time-gated relationship opportunities. Browsing a relationship screen is read-only; a draft choice is not committed by Resume or menu dismissal. Scene playback follows Narrative's pause/skip/checkpoint rules, with explicit consent and ordinary choices still required when play continues. Personal reactions queued from a committed rescue or hit remain durable and dispatch once.

Hearthbound's reachable opening independent inspection supplies the known evidence for Mara's existing promise memory and optional interest eligibility. The Inspector's Return remains a separate later consequence. G6 proves early relationship content and isolated lifecycle fixtures; G8 proves the complete optional quest/continuation inventory. UI.13/UI.16 arrive with actual relationship/scene owners; a preview of a later arc is not shipped gameplay.
