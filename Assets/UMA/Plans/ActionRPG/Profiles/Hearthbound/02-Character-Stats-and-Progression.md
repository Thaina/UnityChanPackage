# Hearthbound — Characters, Stats, and Progression

[Overview](README.md) · [Abilities and equipment](03-Combat-Skills-and-Equipment.md) · [Shared Stats](../../04-Stats-and-Progression.md)

## Creation and backgrounds

Character creation is identity → background → appearance → build preview → confirm. Backgrounds are editable recommendations and narrative recognition sources, not permanent classes. Every new character begins with 60 allocated attribute points, minimum 6 and maximum 14 in each attribute at creation. Players may redistribute within those bounds; the preview shows damage, resources, bow settling and conversation approaches. Confirmation applies all starting grants in one idempotent campaign-creation transaction.

| Background | Strength | Dexterity | Vitality | Will | Insight | Presence | Narrative recognition; equal-value kit variant |
|---|---:|---:|---:|---:|---:|---:|---|
| Wayfarer, default | 10 | 10 | 12 | 10 | 8 | 10 | Familiar with route shelters; mended travel coat |
| Bridge Guard | 14 | 8 | 12 | 8 | 8 | 10 | Knows inspection procedure; reinforced travel coat |
| Hedge Adept | 8 | 10 | 10 | 14 | 10 | 8 | Recognizes ward materials; insulated travel coat |
| Advocate | 8 | 10 | 10 | 10 | 10 | 12 | Can read contract forms; clerk's travel coat |

All coats have the same opening armor and total stat budget; visual identity and one nonexclusive testimony prompt differ. Every background gets the same currency, essential tools and base action access. Knowledge prompts offer an interpretation or faster introduction, not exclusive access to the only correct quest ending. Background facts remain after respec; refunded attribute points do not rewrite biography.

## Attributes and consumer bindings

| Attribute | Main consumers | Deliberate boundary |
|---|---|---|
| Strength S | Weapon raw melee damage; carrying capacity | Does not accelerate every animation |
| Dexterity D | Aim settling/sway; bounded critical chance | Does not alter UI wobble independently of shots |
| Vitality V | Health, stamina capacity | Does not grant invisible damage reduction |
| Will W | Mana capacity, SpellPower | Does not automatically win dialogue checks |
| Insight I | Investigation interpretations, alchemy quality prerequisites | Reveals reasoning possibilities, not secret truth as fact |
| Presence P | Persuasion approach eligibility, negotiated concessions | Does not force romance or override an NPC's core boundary |

All six have a post-creation purchased cap of 40; temporary effects may raise effective values to 60 where the consuming parameter permits it. Aim formulas use the shared [D-based handling preset](../../25-Aiming-and-Stat-Driven-Handling.md), with its own clamped input and output. Conditions use effective values unless explicitly marked base-only. Stat changes in dialogue are sampled again at the actual choice commit.

| Derived value | Formula and unit | Default Wayfarer |
|---|---|---:|
| Maximum health | 100 + 8V health points | 196 |
| Maximum stamina | 60 + 4V stamina points | 108 |
| Maximum mana | 40 + 4W mana points | 80 |
| SpellPower | 2W power points | 20 |
| Carry allowance | 20 + 2S mass units | 40 |
| Sword raw physical | Weapon base 24 + 2S damage points | 44 |
| Critical chance | clamp(0.05 + 0.002D, 0.05, 0.30) | 7% |
| Bow settling | clamp(1.2 / (1 + D/20), 0.2, 1.2) seconds | 0.80 s |
| Maximum bow sway | clamp(1.5 / (1 + D/25), 0.15, 1.5) degrees | 1.071429° |

Constants carry typed units in the formula AST; shorthand arithmetic is explanatory. Armor is a gear stat, not derived from Vitality. Crit and weak-point bonuses use the larger applicable ×1.5 multiplier by default, not their product. Critical randomness is disabled in numerical fixtures unless a specified roll is under test.

Crescent Cut has a ×1.25 action multiplier. Against armor 50 with no other effects, Strength 10 gives round(44 × 1.25 × 100/150) = 37 health damage; Strength 30 gives 70. The default full-charge Stormlance at SpellPower 20 deals 60 raw lightning, 75 against Wet, and 60 after 20% resistance. These retain the shared fixtures without making every enemy have those defenses.

## Resource and injury behavior

Stamina regenerates at 18 points/s after 2 s without spending, while grounded and not blocking, sprinting, climbing, or executing a stamina-cost action. Mana regenerates at 4 points/s after 6 s without casting and only outside combat. Health does not regenerate in combat or merely from waiting. Maximum changes preserve absolute current amount and clamp; increasing Vitality does not heal the difference. Resource reads expose current, reserved and available values.

Sprint drains 6 stamina/s. Dodge costs 18 and spends at movement commit. Blocking uses 8 stamina per confirmed defended hit plus 0.20 times incoming pre-block physical damage; insufficient available stamina grants no block reduction and causes the guard break defined in the [combat plan](03-Combat-Skills-and-Equipment.md). Regeneration and block drain go through Stats; an animation callback cannot spend twice. Exhaustion prevents new stamina costs, while ordinary walking and repositioning remain available without invulnerability.

Player zero health causes final defeat and complete checkpoint restore. Companions enter Downed for 30 simulation seconds; a 3 s uninterrupted revive within 2 m restores 35% health and consumes one bandage at completion. A failed revive releases its reservation. Bleed-out removes the companion from that encounter until a safe recovery state; it does not randomly kill a campaign romance character. Authored permanent deaths are explicit story outcomes with alternate quest bindings, outside this ordinary combat rule.

## Level track and reward accounting

Level cap is 30. XP to advance from level L to L+1 is `100 + 50(L−1)`; cumulative XP to reach level L is `100(L−1) + 25(L−1)(L−2)`. Thresholds: L2 100, L3 250, L4 450, L5 700, L10 2,700, L30 23,200. Start at L1 with 3 unspent talent points. Each gained level awards 2 attribute points and 1 talent point; the cap yields 118 total allocated attribute points and 32 total talent points before explicit temporary effects. Level-cap XP is recorded for history but awards no hidden extra power.

Opening rewards total 450 XP once per campaign: arrival/rescue 50, verified inspection 50, establishing safe or acknowledged temporary access 150, resolving guardian/ward danger 100, public settlement/debrief 100. Negotiation or engineering resolutions receive the same danger-resolution XP as combat. Enemy kills inside these objectives do not add a second quest XP pool. Optional bounties have unique contract IDs and bounded budgets; repeatable practice gives no progression XP.

Companions use the player's earned level threshold and their own predefined allocation/talent templates, with editable loadouts. Recruiting late cannot require repetitive catch-up kills. Their resource stats are individually resolved; shared level does not mean shared health. Party XP is awarded once to the campaign track, not once per active companion.

## Talent tracks

Expanded-pack content must provide actual nonromantic progression to L10, not merely define its threshold. A 450-XP completed opening needs another 2,250 XP; a 200-XP responsible-closure save needs 2,500 in total. The production reward ledger records each quest/milestone ID, unique claim, prerequisites, equivalent solution/recovery and XP/currency/supply budget before expanded content lock. A later repair can claim only outstanding original milestones. If closure remains permanent, substantive civic alternatives must supply the remaining progression without falsely completing access/danger facts. No migration grants missing XP automatically, and no romance or compulsory companion is required to reach L10. The 12-point L10 talent budget is tested through separate legal builds; all-grant diagnostics remain isolated.

Nodes have one rank and the displayed cost. Each track's final node requires both preceding branch nodes; earlier nodes follow the prerequisites shown. All action definitions can exist in the package before a player has access to them. Universal base actions and story tools are separate grants and cannot be accidentally removed by respec.

| Track / node | Cost | Level; prerequisite | Grant |
|---|---:|---|---|
| Steel: Measured Edge | 1 | L1 | Crescent Cut perfect feedback/tutorial; +5% poise damage on deliberate single attacks |
| Steel: Rising Cut | 1 | L2; Measured Edge | Second action in the timed chain |
| Steel: Storm Finish | 2 | L3; Rising Cut | Third action; physical despite its name |
| Steel: Patient Guard | 2 | L4; Measured Edge | Block stamina coefficient reduced from 0.20 to 0.15 |
| Steel: Counterstep | 3 | L6; Patient Guard | Parry-follow-up action and dedicated window |
| Steel: Keeper's Rhythm | 3 | L8; Storm Finish + Counterstep | Perfect incoming edge bonus ×1.15 replaces ×1.10; never stacks with it |
| Ember: Kindling | 1 | L1 | Ember Thread spell |
| Ember: Stormlance | 1 | L2; Kindling | Charged lightning action |
| Ember: Held Spark | 2 | L3; Stormlance | Armed Sigil skill |
| Ember: Clear Mind | 2 | L4; Kindling | Out-of-combat mana regen delay reduced to 4 s |
| Ember: River Circuit | 3 | L6; Held Spark | Conductive primer/detonator variant, explicitly single-use |
| Ember: Hearth Aegis | 3 | L8; River Circuit + Clear Mind | Party protection spell with a separate absorption cap per recipient |
| Ways: Field Dressing | 1 | L1 | Improved bandage action; +15 healing, no faster revive |
| Ways: Patient Aim | 1 | L2; Field Dressing | Bow steady-sway multiplier 0.20 replaces 0.25 |
| Ways: Scent and Sign | 2 | L3; Patient Aim | Tracking interpretation overlay, no automatic culprit reveal |
| Ways: Careful Mixture | 2 | L4; Field Dressing | Second alchemy preparation slot; no duplicated ingredients |
| Ways: Quiet Passage | 3 | L6; Scent and Sign | Crouch noise multiplier 0.75 and conditional stealth approach |
| Ways: Shared Shelter | 3 | L8; Quiet Passage + Careful Mixture | Safe camp treatment for one named injury category |

Each track totals 12 points; all three total 36, exceeding the normal 32-point budget. Builds therefore retain tradeoffs without prohibiting hybrids. The opening reaches L4 with six earned/start talent points; a Steel path can spend four on the full chain and two elsewhere. The extended validation fixture may grant all abilities explicitly but must label itself a test build rather than a legitimate L4 character.

## Respec, loadouts, difficulty and UI

At a safe inn, attribute and talent respec is free before L5; afterward it costs 100 crowns per confirmed operation. Preview dependent removals, active grants, resulting resources and displaced slots. Declining spends nothing. Background recognition, quest grants, learned evidence and title history persist. Equipped-only skill sources are reconciled, while cooldown/attempt ledgers remain. No mid-action respec or refill exploit is permitted.

Story / Standard / Veteran difficulty sets hostile damage ×0.70/1.00/1.25 and incoming poise pressure ×0.75/1.00/1.15. Enemy HP, XP, loot and recipe costs stay fixed. Active melee commitments cap at 1/2/2; Veteran changes composition and flanking within authored budgets, not enemy omniscience. Timing/aim accessibility is orthogonal and may widen valid windows without claiming an unassisted perfect grade. Changes apply at the next safe encounter boundary and are recorded in the run.

Character UI groups attributes by **Survive**, **Fight**, **Cast**, **Read the world**, with no duplicated stored stats. Selecting a value opens affected formulas and equipment sources. The talent list shows cost, level, prerequisites, grants and a short preview; the optional tree represents the same data. Runtime designers can duplicate the classless preset, alter any coefficient or node, validate unit/budget/dependency constraints, and publish through the shared profile compiler.
