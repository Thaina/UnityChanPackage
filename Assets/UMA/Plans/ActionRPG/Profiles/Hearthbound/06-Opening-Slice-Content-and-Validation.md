# Hearthbound — Opening Slice, Content, and Validation

[Overview](README.md) · [Quests](04-Quests-Companions-and-Romance.md) · [Shared production gates](../../18-Production-Roadmap-and-Validation.md)

## Playable blockout

World coordinates below are local planning meters, with north as +Z, east as +X and river level Y=0. They are target blockout bounds, not claims about existing Unity scenes. The opening cluster fits approximately 900×700 m and uses separate prepared region/interior catalogs with persistent IDs.

| Place / anchor | Position (X,Z), approximate footprint | Purpose and exits |
|---|---|---|
| Bellwether square | (0, 0), 100×80 m | Creation arrival, vendor, public hearing; three visible outbound landmarks |
| Inn/workshop | (−70, 35), 50×40 m plus interior | Safe rest, Mara downtime, respec; two camera-safe entrances |
| Inspection lodge | (−100, 260), 55×45 m | Material comparison and optional combat tutorial; accessible road route |
| Reedbank ferry | (−250,−100), 120×90 m | Alternate access, Wet tutorial, witness; shallow-water safe edge |
| Crossing approach | (260,−40), 150×100 m | Guardian preparation, clear retreat line, two flank paths |
| Bridge | (350,−100), 90×18 m | Repair/safety puzzle, persistent open/closed variants |
| Toll house | (300,−130), 45×35 m plus interior | Records, ward controls, confrontation; alternate evidence entrance |
| South landing | (380,−220), 90×70 m | Visible future route and successful crossing payoff |

```mermaid
flowchart LR
    Square[Square] --> Inn[Inn and workshop]
    Square --> Lodge[Inspection lodge]
    Square --> Approach[Crossing approach]
    Square --> Ferry[Reedbank ferry]
    Lodge --> Toll[Toll house]
    Approach --> Bridge[Bridge and guardian]
    Toll --> Bridge
    Ferry --> South[South landing]
    Bridge --> South
```

Routes have readable landmark sightlines and physically plausible connections; the diagram does not imply every edge is a straight road. Main paths are at least 2.5 m wide; combat clearing about 28×22 m; alternate flanks about 3 m wide. Place recovery anchors at known safe ground outside damage volumes. The ferry is an authored transfer/interaction, not an unplanned boat-physics dependency. No critical route requires free climbing, a romance, or optional construction.

## Opening sequence and pacing

| Approximate first-play interval | Experience | System taught through action |
|---|---|---|
| 0–15 min | Arrival, move a cart, choose introduction | Interaction intent, movement, biography without a combat tutorial dump |
| 15–35 min | Meet Mara, inspect visible damage | Evidence categories, resource explanation, optional light-cut practice |
| 35–65 min | Choose lodge, ferry or toll-house approach | Exploration, first enemy role, bow/element interaction and alternate clues |
| 65–105 min | Resolve ward danger and access | Timed combo, charged/armed spell or engineering route, shared outcomes |
| 105–140 min | Public account and rewards | Consequences, title equip, recognition and nonduplicated reward claim |
| 140–180 min | Return to inn, personal repair scene, optional contract | Quiet pacing, friendship/interest clarity, safe rest and later promise |

Players may revisit or reorder discovered branches. Do not force a 180-minute route through mandatory conversations. Completion targets refer to representative first play; later playtests determine pacing. The tutorial introduces a single actionable concept, then allows immediate use. A Help archive retains explanations without repeating them after each death.

## Minimum content manifest

The opening package requires eight place records above, two prepared interior sets, four backgrounds, six attributes and all derived formulas, three talent-track definitions, the 15 action entries in the combat plan, one four-variant coat family, sword/shield/focus/bow, bandage/draught/salve and ingredient definitions, one title, one main quest, three optional/recovery quest definitions, Mara, six supporting NPC roles including replacements, three enemy roles and one guardian.

Unlockable L6–8 action definitions may be present but are not legitimately earned in the opening; the test menu grants them only in labeled fixtures. The expanded pack adds Ilyan, his loyalty quest, both five-quest romance arcs including two continuing quests per commitment, four activities total, a second region and all node-specific presentation variants. The early independent-inspection role/scene belongs to the opening; The Inspector's Return remains its separate later consequence. Placeholder icons or clips are acceptable in early spikes but fail final readability/coverage gates if they obscure action identity.

Animation coverage includes locomotion and turn/stop, sword phases and three handoffs, guard/parry/break, dodge, bow draw/hold/release, charged cast, auxiliary rune, hurt/stagger/downed/revive, item treatment, interactions and at least two dialogue posture sets. Each has valid supported-rig mappings and fallback. Audio needs distinct prepare/impact/block/prime/detonate/armed-ready cues, separate voice/mix priorities and optional accessibility cues. Budget voiced lines only after the branch inventory is frozen; do not call text placeholders a finished dramatic performance.

## Enemy and economy placement

The first clearing contains one scavenger and one slinger; a later optional encounter adds a hound. Standard allows at most two simultaneous melee commitments. The guardian arena has cover/safe edges without hiding its sweeping telegraph, a conductor reachable by melee or bow, and a ward-control route available through quest evidence. No enemy spawn is triggered solely by UI closure.

Three starting bandages and one draught permit experimentation without infinite healing. The bow cache and vendor share a once-only starter grant/claim so purchasing and looting do not accidentally award two free kits; a paid second bow remains an ordinary owned item if allowed. Core repair supplies come from quest contracts, not random drops. The 450-XP/120-crown reward budget is checked across every successful route, with partial milestone grants retained only according to the checkpoint model.

## Checkpoints and persistence

Create safe checkpoints after initial arrival grants, accepted inspection, completed danger/access transactions and public settlement. Manual saves queue until naturally safe; no save cancels a guardian hit, combo recovery or Armed Sigil reservation. Death restores a whole checkpoint generation, including XP, loot rolls, title grants, public facts and relationship memories. Companion downed states follow the profile recovery rule; they cannot dupe quest items on recovery.

The post-bridge save stores physical access, material/object state, witness knowledge, evidence records, ward/guardian outcome, reward claims, title state, party custody, dialogue checkpoint and pending consequence jobs. Region reload must not respawn the guardian or replay a unique public hearing. If Mara is absent, the bridge remains solvable and her later reaction waits for plausible knowledge.

## Profile acceptance suite

HB-01: create all four backgrounds in runtime tools; attribute sums are 60, derived default values are 196/108/80, and retrying creation grants no duplicate inventory.

HB-02: verify Strength damage 37/70 and default Stormlance 60 against the stated fixtures; compare actual resource loss and tooltips.

HB-03: execute all three combo steps with boundary timestamps; default stamina ends at 50 with regeneration suppressed; perfect Rising/Finish produce 48/65 against armor 50, crit disabled.

HB-04: create a rune proc and an armed release through runtime forms; observe distinct cost/ICD/claim behavior and once-only dispatch across save boundaries.

HB-05: finish the quest through combat, ward repair and negotiated supply routes; each successful full route awards 450 XP/120 crowns once and appropriate access facts. Closure awards only completed milestones and supplies a recovery route.

HB-06: expose, negotiate or conceal responsibility; witness knowledge, Mara interpretation, title eligibility and later inspection remain distinct and persistent.

HB-07: earn/equip/revoke Bridgekeeper, compare recognized/uninformed vendors, and verify no equip healing or cooldown reset.

HB-08: complete Mara friendship and explicit interest/rejection; expanded-pack tests cover commitment, breakup and both continuing beats. Repeat gifts and friendly-fire rescue loops cannot farm milestones.

HB-09: replace the merchant, dismiss/bleed out Mara, and inspect early; alternate roles/evidence keep the declared paths valid with no omniscient dialogue.

HB-10: complete all HUD/menu/authoring tasks with controller/keyboard, 200% text and long localization; reticle, combo cues and subtitles remain readable without overlapping vital feedback.

HB-11: complete death/retry, queued save, failed load, region streaming and live-publication tests without duplicate rewards, lost jobs, stale actor claims or changed active action revisions.

HB-12: validate XP thresholds, 32-point cap budget, every talent prerequisite, respec resource policy, recipe price cycles and essential-route reachability.

HB-13: in observed play, players can explain a missed combo, one meaningful clue and Mara's motive; three viable builds or approaches resolve the guardian problem. Record confusion and recovery, not just success rate.

HB-14: meet the shared combined performance/rig/accessibility gates in release-like standalone builds; record actual Unity/UMA/package versions before implementation tests.

## Production exits

The opening passes only when an external designer changes a background, an action link and one quest consequence with Editor closed, and another person can understand and play the resulting package. Expanded-pack release additionally needs Ilyan/romance continuation, all level 1–10 progression, localization and state-migration fixtures. Campaign expansion is separately staffed. No profile-specific unreviewed singleton or hidden scene-script reward bypass is accepted as completion.

## Complete configuration coverage

The [runtime configuration map](07-Runtime-Configuration-and-Coverage.md) completes this plan's inherited defaults, named feature/field editors, companion utility and release proof. Every enabled definition must pass the shared PARITY gates as well as this profile's suite. Character presentation and optional romance gameplay follow the current story plan; the expanded release includes its five romantic quests and two activities per candidate, while the opening retains its explicitly smaller scope.

## Pause-mode scope and acceptance

Repeat the clearing/guardian, solo/absent-Mara, optional interest scene and checkpoint paths with pause options on and off. Include a frozen armed spell, competing consumable orders, a lethal surprise result and the save-waiting-for-resume explanation. No new mandatory encounter or reward is added.

The opening manifest includes pause/control, perception/surprise and tactical-order providers plus their runtime configuration/player views. It does not require players to turn them on. Apply PAUSE-01 through PAUSE-24 at the profile's actual supported scope: all eight option combinations, reason ownership, hidden information, input/cost/clock conservation, coherent scene/save behavior and observed usability. A small fixture does not pass another profile's providers or expanded content. [Shared pause plan](../../32-Optional-Real-Time-Pause-and-Surprise.md) contains the exact policies; no full-suspend support is added by this plan.
