# Frontier Company — Missions, Crew, and Romance

[Overview](README.md) · [Campaign](01-Lore-World-and-Campaign.md) · [Shared campaign contracts](../../29-Starting-Profiles-and-Campaign-Contracts.md)

## Mission lifecycle and custody

Mission states are Offered → Briefed → LoadoutLocked → Deploying → Active → Extracting → Debriefed, with explicit Aborted/RetryPending branches. Each run has a stable MissionRunId, profile/content generation, squad roster snapshot, custody ledger, committed outcome set and reward claims. A contract may have repeatable combat content without repeating its unique campaign reward.

Deployment validates capabilities, destination load, roster availability, ammunition, equipment mass, mandatory tools, difficulty snapshot and scene conflicts before committing departure. Ship items assigned to an actor change custody once; a load failure restores the prepared pre-deployment state without duplication. Extraction does not simply reload the ship scene: it transfers surviving/downed actors, mission items, evidence, rewards and queued crew consequences through a coherent process. The player sees any abandoned optional loot decision before confirming departure.

Mission checkpoints restore the entire recorded generation on retry. Consumables, loot rolls, XP, wounds, evidence, relationships and boss phases cannot mix a failed run with retained rewards accidentally. Fail-forward extraction is a different authored branch, with its losses/consequences committed instead of rolling back. Critical items transfer to protected campaign custody if a carrier leaves or is unavailable.

## Opening mission: Blackout at Meridian Reach

**ID:** `fc.mission.meridian_blackout`. **Contract:** deliver a relay core and assist evacuation. **Conflict:** the delivery instructions prioritize restoring contract-controlled communications before the civic evacuation network. A damaged local controller treats unauthorized power rerouting as intrusion.

| Stage | Actions/approaches | Output and once-only reward |
|---|---|---|
| Dock safety | Stop a live conduit, suppress a drone, or authorize maintenance through a terminal | Secure arrival anchor; 150 XP |
| Route choice | Fight through cargo gallery, sneak through service spine, or negotiate access using two logs | Evacuation/relay route available; 225 XP, bringing the player to L3 before the controller |
| Controller resolution | Destroy, isolate its conduits then disable, or prove authorization mismatch and order shutdown | One danger-resolution outcome; 150 XP |
| Core allocation | Reconnect contracted relay, repurpose for evacuation support, or hold the core as evidence with a reduced-capacity workaround | Explicit station/contract facts, custody and public knowledge |
| Extraction/debrief | Choose departure roster/cargo, account for the decision, hear crew response | Mission completed/partial/aborted outcome; 225 XP and 240 credits for completed authorized branch |

Standard completion awards 750 XP regardless of combat, stealth or technical resolution. Core allocation changes future access and crew/faction responses rather than denying all progression for a moral choice. A partial extraction retains only actually earned milestones under the authored fail-forward model; replaying the same unique contract cannot claim them again. The first mission's urgency has no hidden real-time civilian death timer; an optional later timed fixture declares its clock and pause behavior explicitly.

## Evidence and consequences

Three sources explain the blackout: a maintenance log showing a disabled civic fallback, a signed priority amendment, and resident testimony about repeated alarms. The amendment proves a contractual choice; it does not prove every engineer knew the outcome. Insight/Technology can interpret terms or diagnose routing, while the same facts remain accessible through a specialist conversation or alternate terminal. Successful hacking cannot rewrite historical truth.

| Allocation | Immediate benefit | Cost / delayed consequence | Crew interpretation |
|---|---|---|---|
| Restore contracted relay | Full communications and formal sponsor support | Civic evacuation remains constrained until a later repair mission | Ishan values reliable infrastructure but asks about the bypassed fallback; Juno presses for a concrete patient plan |
| Support evacuation | Better immediate medical/civilian transfer | Relay sponsor disputes ownership; alternate route access is slower | Juno respects the actual rescue; Ishan can support it if risks are disclosed rather than hidden |
| Preserve core as evidence | Protects diagnostic chain of custody | Smaller evacuation groups and negotiated third-party aid required | Both judge whether the player secured a workable alternative, not the abstract label “truth” |

Social knowledge spreads through delivered reports and witnesses. A private debrief does not instantly change every station's prices. The commendation **Reach Responder** is earned for a documented safe evacuation, not for the number of kills. While equipped, it grants +10 maximum Focus and up to a 10% recognized civic medical-supply discount; no free refill on equip. Display-only commendations remain separate from the one active mechanical title slot.

## Crew roster and combat roles

| Crew member | Adult identity and motive | Opening role | Limit/boundary |
|---|---|---|---|
| Juno Vale, 34, female (she/her) | Field medic who believes triage must be accountable; keeps working after others tell her she has done enough | Revive/treatment, Thermal Marker and cover-aware pistol | Will not falsify a casualty report to make the company look efficient |
| Ishan Nadir, 31, male (he/him) | Systems engineer who values explainable tools; once accepted a proprietary shortcut that harmed a colleague | Ion Tag, Arc Detonator and carbine | Refuses remote control of a person's implants without an authored valid consent/emergency boundary |
| Ro Venn, 42, male (he/him) | Heavy specialist and former dock organizer seeking reliable shared ownership | Expanded-pack shielding/suppression | Friendship only; challenges treating crew shares as unconditional obedience |

Juno's L1 M8/D10/E12/T10/I14/L6 yields 152 HP, 80 shield, 96 Focus. Ishan's M8/D10/E10/T14/I12/L6 yields 140 HP, 96 shield, 88 Focus. Both total 60. Juno alternates level points Endurance/Insight then Dexterity/Technology; Ishan alternates Technology/Insight then Endurance/Dexterity. Their approved talent templates and UI explain actual allocations. Ro's M14/D8/E14/T8/I8/L8 totals 60; his full skills/animations enter the expanded-pack manifest before he becomes recruitable.

Each opening squadmate carries their own listed weapon reserve and two medgel charges. Revive uses the helper's charge; an AI order cannot conjure medical supply. Juno's two signature power grants/slots are Thermal Marker and Shield Pulse, with universal treatment/revive separate; Ishan selects Ion Tag and Arc Detonator. These reuse the same action definitions/costs as the commander with their own stats. Signature grants are explicit sources, independent of purchased talent nodes. Squad tooltips show actual costs, range and delay rather than “always ready” buttons.

Juno's actual starting kit is the field pistol (12 loaded/48 reserve), field armor 20, shield rig and two medgel. Ishan uses the service carbine (24/120), the same armor/rig category and two medgel. Their inventory/stat sources are independent; the commander cannot spend the same charge from both. Reload and unavailable-ammunition behavior follow ordinary weapon rules. Recruitment and mission preparation reconcile these inventories rather than reissuing a fresh kit every deployment.

Ro's expanded kit uses the breach shotgun (6/24), field armor 20, shield rig and two medgel. His **Bulwark Pulse** takes 12/1/18 ticks, 18 Focus, 12 s cooldown and applies a 40-point protective status for 4 s to one ally within 8 m. **Pinning Burst** takes 12/50/18 ticks, 10 Focus plus five carbine rounds, 10 s cooldown and applies a 2 s AI suppression status after an eligible hit; it requires equipping a carbine with at least five available rounds. Reserve five rounds, spend Focus on the first shot, then consume one round at active offsets 0/10/20/30/40 ticks. Interruption releases only unfired reserved rounds. The five deliveries share one powered-burst AttackGroup for proc scope. The default shotgun loadout uses Bulwark plus universal treatment until the carbine alternate is equipped. Suppression does not steer player shots or bypass boss immunity. Both variants need their own validated presentation/loadout coverage before Ro's recruitment ships.

## Loyalty and romance structure

Juno and Ishan have optional romance for an adult player of either sex, with complete friendship routes and equal mechanical loyalty rewards. Ro does not become romanceable by reaching a high approval number. Default relationship structure permits one mutually agreed exclusive commitment. Initial dimensions for both romance candidates: Trust 10, Respect 10, Affection 0. Ordinary kindness and successful orders do not set romantic intent.

**Juno — The People Left Waiting:** her loyalty mission traces patients displaced by prior triage decisions. The player can fund transport, expose falsified capacity records, or negotiate distributed care, each with evidence and resource consequences. Courtship requires Trust ≥35, a completed independent-accountability milestone, and explicit mutual interest in a quiet ship scene. Respectful disagreement can increase Respect even when she dislikes a particular allocation. Commitment follows a discussion about medical duty, privacy and time apart, not a generic loyalty-meter completion.

Her two continuing beats are **After the Alarm**, where she must accept help without surrendering professional judgment, and **The Quiet Berth**, where a temporary clinic posting tests the agreed contact/return plan. Supporting her posting is not punished as romantic failure. A breakup can preserve friendship and medical utility. Falsifying a report after promising honesty creates a specific repair or farewell branch; repeatedly healing her in combat cannot substitute for that repair.

**Ishan — Tools We Can Explain:** his loyalty mission retrieves a proprietary diagnostic record from Sable Yard. He must decide how to acknowledge his earlier shortcut and whether to publish an unsafe workaround with proper limits. Courtship requires Trust ≥30, Respect ≥35, completed accountability scene and explicit mutual interest. The player can challenge secrecy while respecting uncertainty; blindly demanding public release of every record is not automatically virtuous.

Commitment addresses independent work, travel obligations and how disagreement will be handled. Continuing quests are **A Workshop of One's Own**, an offer that need not be rejected for the relationship, and **An Unsent Revision**, recovering after the player relied on an outdated plan. Friendship grants the same improved diagnostic/research access. Romance adds the substantial optional missions and activities listed below, shared history and recognition without a required damage advantage.

## Scene scheduling, privacy, and recovery

The positive prerequisite fixture is explicit and once-only. Juno starts at Trust 10; a witnessed documented rescue adds 10 and completing the accountability promise adds 15, reaching 35 without gifts or repeat healing. Ishan starts Trust 10/Respect 10; honest diagnostic disclosure adds 10 Trust/15 Respect, and completing the repair/accountability promise adds 10 Trust/10 Respect, reaching 30/35. Affection and mutual-interest scene outcomes remain separately authored; meeting these numerical thresholds is eligibility, not forced acceptance. Negative or contradictory memories can require a repair path. Authoring validates that those paths exist in the expanded pack rather than silently lowering thresholds at runtime.

Ship opportunities are scheduled after debrief facts commit, with a priority queue for serious reactions before light banter. The ship summary may say “Juno would like to talk in the medbay,” but never reveals her unspoken private thoughts. Declining/defering a conversation is not accepting an invitation. No invitation expires because the player spent time in an equipment menu; meaningful expiry uses a stated story departure gate.

Scenes acquire actor/interaction claims at safe boundaries. Combat interruptions in a mission use explicit abort/resume checkpoints; ship scenes cannot duplicate a commitment through skip. Companion downed recovery preserves identity and memories. A major authored departure moves irreplaceable items and supports mission-role replacements. All milestone memories consume witnessed outcomes with repeat scopes, preventing damage/heal/mission-retry farming.

## Mission authoring workflow

World → Missions combines briefing, roster requirements, deployment manifest, encounter/evidence graph, extraction anchors and debrief consequence table. Story → Crew links to the same participant identities and mission facts. Designers preview three core allocations with Juno/Ishan present or absent, disputed testimony, a failed extraction load and an interrupted commitment scene. Publication blocks a mandatory tool existing only in an unavailable companion's inventory or a reward appearing in both an extraction script and a debrief listener.

The expanded pack adds **A Fair Repair** at Sable Yard and **The Last Transfer** at Glasswake, each with at least one noncombat resolution and a crew consequence. Full campaign branching remains a budgeted authored inventory; it does not promise every possible combination has a unique cinematic.

## Optional romance gameplay inventory

The expanded pack includes the following romance-only adventures in addition to the shared loyalty/friendship stories. They require explicit mutual interest; ordinary kindness does not unlock them. Each candidate is available to an adult player of either sex. Declining romance skips this substantial optional gameplay while preserving the complete main campaign, essential abilities and the shared utility described in the [configuration map](07-Runtime-Configuration-and-Coverage.md).

| Candidate | Stable quest suffix | Quest | Gate | Playable objective and consequence |
|---|---|---|---|---|
| Juno | juno.night_transfer | Night Transfer | Courtship 1 | Volunteer together for a bounded medical transfer, choose a cargo/cover route and protect the rendezvous; no main-story patient dies because the player declines the invitation. |
| Juno | juno.quiet_frequency | A Quiet Frequency | Courtship 2 | Repair a ship-to-outpost communication path using prepared console/relay interactions and uncover a personal message through a playable investigation. |
| Juno | juno.time_to_stay | Time to Stay | Courtship 3 | Plan a shore visit, navigate a supply complication and choose how the couple will protect shared time without asking her to abandon medical duty. |
| Juno | juno.after_alarm | After the Alarm | After commitment 1 | Share an emergency-support assignment with explicit roles, then solve the practical follow-up while she learns when to accept help. |
| Juno | juno.quiet_berth | The Quiet Berth | After commitment 2 | Prepare and accompany a temporary clinic posting through logistics and a short mission; agree on contact and return rather than treating distance as failure. |
| Ishan | ishan.shared_circuit | A Shared Circuit | Courtship 1 | Recover two diagnostic components through a small technical/combat mission, then configure a prepared personal project together. |
| Ishan | ishan.unfinished_signal | The Unfinished Signal | Courtship 2 | Trace a private recorded signal across an accessible station route; choose what to restore and what to leave private. |
| Ishan | ishan.tolerances | Close Tolerances | Courtship 3 | Run a cooperative calibration scenario with alternating control roles and resolve an equipment fault, then explicitly discuss commitment. |
| Ishan | ishan.own_workshop | A Workshop of One's Own | After commitment 1 | Evaluate a workshop offer through a supply mission and prepared-space layout choices; his independent work remains a valid choice. |
| Ishan | ishan.unsent_revision | An Unsent Revision | After commitment 2 | Recover from relying on an outdated plan, reconstruct what was known when and repair both equipment and the couple's communication. |

Quest IDs use the fc.romance namespace plus the suffix above. Courtship quests unlock sequentially after mutual interest and their shared-story prerequisites; the third offers commitment without silently accepting it. Continuing quests require the current agreement and their declared chapter/departure gate, then unlock sequentially. A breakup can suspend or close unstarted romantic quests through an explicit consequence; it does not remove earned rewards, strand quest items or cancel unrelated missions.

Juno: a galley cooking task and a quiet observation-deck route/scavenger activity. Ishan: a paired simulator puzzle and a prepared-model assembly challenge. Each has a 15–25 minute first-play sequence with actual choices; these are bounded interactions, not new cooking or free-construction simulators.

Each courtship quest targets 20–40 minutes; each continuing quest targets 20–35 minutes. Together with two activities and connective scenes, the full chosen arc targets 150–270 minutes of optional content. Each of its five quests awards 75 credits once, totaling 375 per complete arc, plus a personal keepsake, appearance or journal unlock explicitly listed in its reward record. Activities award no additional currency. All these added romantic branches award zero level XP in the starting balance preset; the documented opening and cap budgets stay unchanged. Ordinary side contracts provide comparable currency without romance.

Every quest is authored through the same Narrative/World/Abilities/Items primitives as other side content, with role fallback, reachable objectives, actual interactions, save checkpoints, localized dialogue and optional skip for presentation only. Required gameplay objectives cannot be completed by skipping a conversation. Prepared layouts and cosmetic rewards must exist in the target catalog. Test opting in, declining all, deferring, rejecting commitment, breaking up mid-arc, absent participants and save/reload at each reward/commitment boundary. The expanded release cannot substitute seven dialogue scenes for this playable content budget.
