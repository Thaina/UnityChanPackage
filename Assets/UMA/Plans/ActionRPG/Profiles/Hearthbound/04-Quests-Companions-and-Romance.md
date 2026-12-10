# Hearthbound — Quests, Companions, and Romance

[Overview](README.md) · [Lore](01-Lore-World-and-Campaign.md) · [Shared Narrative](../../11-Quests-Dialogue-and-Narrative.md) · [Relationships](../../10-Relationships-and-Romance.md)

## Opening quest: The Broken Crossing

**Quest ID:** `hb.quest.broken_crossing`. **Promise:** investigate the dangerous bridge, help the people depending on it, and decide how the truth should affect the repair. **Roles:** player inspector, Mara the engineer, merchant Derren, deputy merchant Osa, office representative Vey, and Reed Family witness Anet. Each indispensable role has a fallback binding or alternate evidence source.

| Step | Player action and contract | Failure/fallback | Committed output |
|---|---|---|---|
| Arrival | Help move a damaged cart or organize a safe detour | Player may decline; the quest remains available | Unique rescue/help evidence; 50 XP for completed aid |
| Inspect | Find displaced bearing, compare two seals, read a maintenance entry | Insight offers an interpretation; physical clues remain obtainable by any build | Observations and validated inspection milestone; 50 XP |
| Hear accounts | Talk to Mara, merchant and a river worker | Dead/absent merchant routes to Osa; missing testimony has a document alternative | Witness knowledge and competing claims, not instant global truth |
| Resolve danger | Defeat guardian, repair its ward controls, or negotiate material/access support enabling shutdown | Retreat preserves discovered clues; actor loss does not duplicate or erase reward claims | `hb.fact.crossing_danger_resolved`; 100 XP once |
| Establish access | Permanent repair or inspected temporary ferry/footpath | If neither is safe, explicitly order closure and arrange supplies | Distinct access/safety facts; 150 XP for a valid access solution |
| Public account | Present evidence; expose negligence, negotiate supervised disclosure, or conceal a defect | Concealment has a later inspection consequence; an accusation without support may be challenged | Resolution, public knowledge, 100 XP; currency/title conditions evaluated atomically |

The standard successful path totals 450 XP and 120 crowns. A responsible closure without resolving danger/access awards only earned milestones (typically 200 XP if aid, inspection and public account are complete); its journal promises a recovery quest rather than pretending the bridge was repaired. Earlier claimed milestones do not pay again when the bridge is later fixed. No branching path requires a high Presence check to remain playable.

The displayed steps permit a deliberate parallel route: after aid/inspection, verify the safe temporary ferry/footpath before resolving the guardian. That earns 50+50+150=250 XP and reaches L3 with five total talent points, enough to choose the four-point Steel chain before the principal fight. This access reward requires actual safe alternate passage; it never declares the dangerous bridge repaired. A player who fights earlier can do so with a different legal build.

## Evidence and solution state

The actual cause is an understrength substitute bearing installed under a shortened maintenance contract. The guardian reacts to shifted anchors, not to the player's morality. Three clues are independent: the bearing's material stamp, conflicting inspection dates, and the unsigned substitution order. The player can discover the fault before finding all responsible parties. A public accusation requires two corroborating records or a signed admission; Presence may secure a hearing/concession, not fabricate proof.

Narrative stores authored truth and quest facts. An evidence collection stores observed clue IDs, source/reliability, player interpretation and which parties received them. Social stores witnesses' knowledge. Accusing Vey before finding the order does not change the underlying cause; it changes a public claim and reaction. The evidence board offers a list alternative and distinguishes **Observed**, **Reported**, **Inferred**, and **Established**.

| Resolution | Immediate state | Later reminder and consequence | Title/reputation |
|---|---|---|---|
| Safe permanent repair, public evidence | Bridge open; accountable work plan | Repairs become visible, later contract requires oversight | Bridgekeeper eligible; Assembly +10, Roadwardens +5, implicated office branch −10 |
| Safe temporary crossing, negotiated review | Ferry/footpath open; bridge closed | Inspection invitation before a later act; new work must be funded | Bridgekeeper eligible after safety verification; Reed Families +10 |
| Safe repair, concealed responsibility | Bridge physically safe; public record incomplete | A colleague discovers the order; Mara reacts only after learning it | Title can remain for the actual safe deed; trust conflict and office leverage are separate |
| Responsible closure | No safe access; supplies redirected | Recovery quest and visible shortages, no sudden quest fail timer | No Bridgekeeper yet; no blanket hostility for protecting civilians |

Bridgekeeper grants +10 maximum stamina while equipped and 10% off recognized vendor prices, with no heal on equip. The character may display another earned title independently. Public knowledge, equip state and historical deed remain separate. Applying the quest's proposed safety facts, reward claim and title acquisition is one prepared transaction.

## Companion roster

| Companion | Identity, motive, contradiction | Mechanical role | Independence and boundary |
|---|---|---|---|
| Mara Fen, 32, female (she/her) | Engineer who wants repair work to outlast her; protects a mentor whose shortcuts she fears | Support/control, uses knowledge of wards | Will not knowingly certify an unsafe repair; may refuse that specific act without abandoning every conversation |
| Ilyan Voss, 35, male (he/him) | Envoy who values people over institutions; has concealed a deal that saved refugees at someone else's cost | Ranged disruption and negotiation | Rejects unquestioning institutional obedience and also rejects being treated as a permanent exception to accountability |

Both have friendship and optional romance routes for an adult player of either sex. Other NPCs have friendship/civic arcs without romance. One active companion at a time; the other remains at a known hub and can contribute authored noncombat correspondence. Recruitment, dismissal and inventory custody are atomic; quest keys return to campaign custody before departure.

Mara's L1 attributes are S8/D10/V12/W8/I14/P8; Ilyan's are S8/D12/V10/W10/I8/P12. Both total 60 and use profile formulas. On level-up, Mara alternates her two attribute points between Will/Vitality and Insight/Dexterity; Ilyan alternates Dexterity/Will and Presence/Vitality, respecting caps and exposing the allocation preview. Players can respec these mechanical allocations safely without changing their authored personality.

Mara's **Grounding Pin** uses 18/3/18 ticks, 12 mana, 6 s cooldown, 12 m target, applying one Conductive primer for 5 s. **Brace** uses 12/1/18 ticks, 10 mana, 8 s cooldown, granting a 25-point damage-absorption status to one ally for 4 s. Ilyan's **Disrupting Shot** uses 15/3/18 ticks, one arrow plus 8 stamina, 5 s cooldown, dealing his ordinary bow damage and 20 poise buildup; **Call the Opening** uses 12/1/12 ticks, 10 mana, 10 s cooldown, marking one observed target for +10% allied poise damage for 4 s. These use ordinary claims, perception, costs and shared damage rules. Party orders cannot backdate perfect combos or consume the same primer twice.

## Mara: friendship, courtship, commitment, continuing life

Mara's default kit is the iron-capped staff, armor-15 travel coat, ward focus and two bandages; when mana is unavailable she can use her ordinary staff moveset and dodge/retreat policy. Ilyan carries the ash bow with 20 arrows, service sword, armor-15 coat and two bandages. Neither receives shield-specific guard without equipping a shield. Their ammunition/items are real personal inventory. Item use and revive consume the helper's stock; recruitment/custody reconciliation grants each kit once. The active party UI shows depleted resources and supports supplies transfer at safe boundaries.

Initial directed dimensions are Trust 10, Respect 10, Affection 0 on 0–100 scales. Positive moments are unique evidence-backed memories, not a payment system. The player does not see a shopping list of numerical romance thresholds; designers can inspect them.

| Beat | Eligibility and action | Distinct branch and memory |
|---|---|---|
| A repair worth standing under | Inspect together; danger resolved; she knows the work | Honest explanation +10 Trust/+10 Respect; taking credit for her work records a negative memory |
| The mentor's mark | Acquire substitution evidence and hear her position | Public exposure may reduce immediate Affection by 5 while adding Respect 10; concealment can postpone conflict but cannot erase evidence |
| A difficult promise | Agree to obtain an independent inspection, then actually do it | +15 Trust once; `kept_difficult_promise` milestone; bribing a false inspection fails it |
| Personal invitation | Trust ≥35, milestone, personal repair scene complete, no unresolved serious betrayal | Clearly labeled interest choice followed by her authored mutual response; friendship answer continues full friendship arc |
| Work of her own | Help her decide whether to establish a local workshop | Support may mean respecting her independent decision, not choosing for her |
| Commitment | Courtship, mentor conflict resolved, explicit discussion of travel/home obligations | Mutual exclusive agreement committed at scene checkpoint; no auto-accept on UI dismissal |
| After commitment: the next contract | Her new project conflicts with the player's departure | Negotiate responsibilities; no flat approval reward for always staying |
| After commitment: return in winter | Reunite after an authored absence and inspect what changed | Different dialogue for kept/renegotiated/broken plans; shared future remains an active conversation |

The first four beats can begin in the opening/expanded pack; commitment and continuing beats require the expanded pack's production gates. A boundary-respecting rejection keeps friendship and engineering access. A breakup offers an honest conversation, separate friendship recovery, and no confiscation of unrelated equipment. Serious repeated deception can end courtship through a written farewell with remembered reasons.

### Opening inspection and later follow-up are different scenes

The optional early promise has a reachable opening interaction, `hb.scene.independent_inspection`, using `hb.role.independent_inspector` at the inspection lodge or inn. This Roadwarden inspection role is one of the opening's supporting roles and has an authorized replacement; a missing actor cannot force a campaign time jump. The player submits the actual bearing/seal records and enables an independent physical check of the proposed work. Passing requires real verified safety or documented remaining faults, never a fabricated approval of unsafe work. Narrative records the inspection evidence; Social records Mara receiving the report; Relationships then applies the existing unique `kept_difficult_promise` memory when its conditions hold.

On the honest successful path, Mara's starting Trust 10, repair conversation +10 and fulfilled promise +15 reach 35 within the opening. The personal repair scene and mutual-interest conditions still apply. Declining interest retains the same promise/recipe utility. If Mara is absent, the report waits for a plausible delivery; known serious betrayal can still block the invitation. The later quest The Inspector's Return examines changed conditions and public accountability after its story gate. Its preview is not a substitute for this early inspection and it cannot grant the same promise memory again. Scene/role/evidence/knowledge/memory links are all authored and validated through the runtime Story forms.

## Ilyan's arc and relationship policies

Ilyan begins Trust 10/Respect 15/Affection 0. His loyalty mission **Names on the Manifest** reveals a concealed refugee transfer. Exposing the forged sponsor, negotiating restitution, and keeping names private can each be viable if the player addresses the endangered ally. Principled disagreement adds Respect when supported by action; agreeing with everything is not a universal success route.

Courtship requires Trust ≥30, Respect ≥35, the ally's danger resolved, and explicit mutual interest. Commitment requires resolving his posting obligations and agreeing on separation/contact expectations. Post-commitment beats concern a missed letter caused by a real route disruption and his offer of a new posting; the player can support, negotiate or end the relationship without making him an accessory. Friendship provides the same network-of-contacts utility.

Default commitments are exclusive. The first accepted commitment prevents a second conflicting commitment unless an explicit profile change and authored disclosure arc support another structure; this starter pack does not include that expansion. Unaccepted interest is not a commitment. Relationship stages survive save/skip/retry through Narrative/Relationships state, while downed combat revival never creates a new romantic identity.

## Additional quest seeds with real contracts

The positive Ilyan fixture starts at Trust 10/Respect 15. Honest discussion of the manifest adds 10 Trust/10 Respect; resolving the endangered ally's situation while honoring an explicit promise adds 10 Trust/10 Respect, reaching 30/35. Both are unique known-evidence memories and become playable in the expanded pack. Mara's listed repair and opening independent-inspection promise reach Trust 35 from 10 within the opening. These establish attainable eligibility at the advertised scope, without substituting thresholds for mutual interest or allowing repeated gifts to repair an unresolved betrayal.

- **The Unpaid Kiln:** investigate missing wages, secure a supply alternative, then choose who controls the repair contract. Its reward source is unique and does not pay for every crafted brick.
- **A Lantern for the Ferry:** repair or relocate a warning light; its visible world affordance helps later night travel and supports an accessible route.
- **The Inspector's Return:** revisit the bridge after a story gate; recognize safe temporary work, concealed responsibility or responsible closure. It is not an invisible real-time expiry while the player reads menus.

Runtime tools provide branch tables, role replacement, evidence provenance, scene eligibility and consequence previews. Required test histories include absent companion, merchant replaced, romance rejected, active commitment, unsupported accusation, early bridge repair, combat interruption and reload before objective inbox dispatch.

## Optional romance gameplay inventory

The expanded pack includes the following romance-only adventures in addition to the shared loyalty/friendship stories. They require explicit mutual interest; ordinary kindness does not unlock them. Each candidate is available to an adult player of either sex. Declining romance skips this substantial optional gameplay while preserving the complete main campaign, essential abilities and the shared utility described in the [configuration map](07-Runtime-Configuration-and-Coverage.md).

| Candidate | Stable quest suffix | Quest | Gate | Playable objective and consequence |
|---|---|---|---|---|
| Mara | mara.lantern_survey | Lanterns Along the Lorn | Courtship 1 | Survey a twilight flood route together, place prepared warning markers, and choose which limited landing to restore; a short ward encounter has a negotiation alternative. |
| Mara | mara.borrowed_blueprint | The Borrowed Blueprint | Courtship 2 | Recover her disputed design through evidence, stealth or a compact melee encounter; decide how her authorship will be acknowledged. |
| Mara | mara.two_bearings | Two Bearings | Courtship 3 | Test two prepared workshop layouts and obtain missing parts, then agree on personal space and travel expectations. Commitment is a separate explicit choice. |
| Mara | mara.next_contract | The Next Contract | After commitment 1 | Inspect a risky new site, divide responsibilities and resolve an encounter or repair puzzle without erasing her independent judgment. |
| Mara | mara.return_winter | Return in Winter | After commitment 2 | Reopen a weather-changed return route, inspect the promised work and resolve kept, renegotiated or broken plans with distinct outcomes. |
| Ilyan | ilyan.unsealed_letter | The Unsealed Letter | Courtship 1 | Carry a sensitive message through a watched market, choose a discreet route or public explanation, and decide what privacy means between the couple. |
| Ilyan | ilyan.festival_debt | A Festival Debt | Courtship 2 | Prepare for a local celebration, investigate a disputed favor and resolve a social challenge with optional dueling practice; agreement is not automatic. |
| Ilyan | ilyan.two_roads | Two Roads Home | Courtship 3 | Escort a small delegation along one of two prepared routes and negotiate the couple's future travel commitments after the practical problem is solved. |
| Ilyan | ilyan.missed_letter | The Missed Letter | After commitment 1 | Trace the actual road disruption behind a missed message, recover correspondence and confront the assumptions each person made. |
| Ilyan | ilyan.new_posting | The New Posting | After commitment 2 | Help prepare a departure or a local alternative through supplies, witnesses and a route encounter; choose shared plans, distance or an honest separation. |

Quest IDs use the hb.romance namespace plus the suffix above. Courtship quests unlock sequentially after mutual interest and their shared-story prerequisites; the third offers commitment without silently accepting it. Continuing quests require the current agreement and their declared chapter/departure gate, then unlock sequentially. A breakup can suspend or close unstarted romantic quests through an explicit consequence; it does not remove earned rewards, strand quest items or cancel unrelated missions.

Mara: a lantern-making workshop and a river picnic with route/equipment choices. Ilyan: festival dance practice and a shared map-and-letter puzzle. Each has a 15–25 minute first-play objective sequence; later repetitions are optional short variations without new currency or unique milestone credit.

Each courtship quest targets 20–40 minutes; each continuing quest targets 20–35 minutes. Together with two activities and connective scenes, the full chosen arc targets 150–270 minutes of optional content. Each of its five quests awards 50 crowns once, totaling 250 per complete arc, plus a personal keepsake, appearance or journal unlock explicitly listed in its reward record. Activities award no additional currency. All these added romantic branches award zero level XP in the starting balance preset; the documented opening and cap budgets stay unchanged. Ordinary side contracts provide comparable currency without romance.

Every quest is authored through the same Narrative/World/Abilities/Items primitives as other side content, with role fallback, reachable objectives, actual interactions, save checkpoints, localized dialogue and optional skip for presentation only. Required gameplay objectives cannot be completed by skipping a conversation. Prepared layouts and cosmetic rewards must exist in the target catalog. Test opting in, declining all, deferring, rejecting commitment, breaking up mid-arc, absent participants and save/reload at each reward/commitment boundary. The expanded release cannot substitute seven dialogue scenes for this playable content budget.
