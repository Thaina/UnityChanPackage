# Wildsong — Characters, Stats, and Progression

[Overview](README.md) · [Tools and combat](03-Combat-Skills-and-Equipment.md) · [Shared Stats](../../04-Stats-and-Progression.md)

## Character creation and backgrounds

Create an adult waylistener with name, male/female presentation, prepared appearance and a background. The default point budget is 60, with 6–14 per attribute at creation. Redistribute freely within that budget; background recognition is independent and persists after mechanical respec. Purchased attributes cap at 40; effective attributes cap at 60 subject to each consumer's tighter bounds.

| Background | Might M | Dexterity D | Vigor V | Attunement A | Wits W | Heart H | Recognition/appearance |
|---|---:|---:|---:|---:|---:|---:|---|
| Waylistener, default | 10 | 10 | 10 | 12 | 10 | 8 | New route appointment; woven traveler layers |
| Meadow Runner | 8 | 14 | 12 | 8 | 10 | 8 | Knows waymarkers; light field clothing |
| Millwright | 14 | 8 | 12 | 8 | 10 | 8 | Understands basic mechanisms; practical workwear |
| Gathering Singer | 8 | 10 | 8 | 14 | 8 | 12 | Recognizes local songs and invitation customs |

All start with the same staff, toolbelt, sling, food and currency value. A mechanical expert can understand a hinge faster but does not bypass every material rule. Heart opens ways to listen/negotiate; it cannot compel affection. Any background can finish every critical route with learned tools and observed clues.

## Stats and behavior

| Parameter | Formula / rule | Default result |
|---|---|---:|
| Maximum health | 80 + 8V | 160 |
| Maximum endurance | 50 + 5V | 100 |
| Maximum resonance | 30 + 5A | 90 |
| Staff raw physical | 16 + 1.5M | 31 |
| Seed-sling raw | 8 + 0.6D | 14 |
| Wind/tool power input | A sampled at tool commit, each consumer bounded | 12 |
| Carry allowance | 16 + 2M mass units | 36 |
| Sling settle / maximum sway | Shared Dexterity preset | 0.80 s / 1.071429° |
| Practical interpretation | W plus known evidence, not a truth detector | 10 |
| Social approach eligibility | H plus deed/context conditions | 8 |

Might increases staff damage and carrying capacity; it does not silently let a 20-mass-limited tool move arbitrary buildings. Dexterity improves real ranged handling. Vigor controls survival/traversal resources. Attunement changes specific tool magnitude and capacity; it does not remove range/ancestry limits. Wits/Heart expose approaches that still need facts and consent. Typed unit descriptors accompany every formula.

Use whole-damage combat rounding, no random crit on basic staff/sling, and a ×1.5 sling weak-point multiplier on eligible targets. A staff hit against armor 20 deals round(31×100/120)=26. Might 30 gives raw 61 and final 51. The same Strength-like binding infrastructure supports either attribute name; no hardcoded universal Strength enum is needed.

## Endurance, resonance and recovery

Endurance regenerates 8/s after 2 s without spending while on stable ground. Sprint drains 5/s; prepared climb links drain 4/s; gliding drains 6/s. Glide baseline horizontal speed 6 m/s and descent 3 m/s; the fixture begins already fully deployed in steady glide 30 m above a flat landing plane, lasts 10 s and travels 60 m, spending 60 endurance without wind. Deployment, jump and Leaf Lift transitions are separate fixtures. Its remaining 40 is not a promise to fly beyond ground contact. Any wind lift or stat variant must use the authoritative traversal solver and the same route preview.

Resonance regenerates 6/s after 3 s without tool/power spending while grounded, outside active harmful effects. It does not regenerate in air. Leaf Lift can be used once per airborne episode; eligibility returns only after 2 s on a supported grounded surface. Landing briefly on a nonphysical effect or reloading cannot refresh it. The player always has walking and basic interaction when resources are exhausted.

Health recovers through food/treatment or authorized safe rest, not by waiting in a hazard. Eating has an action commit and shared cooldown. A supported fall-recovery affordance returns the actor to its recorded safe anchor, deducts an explicit health amount and ends airborne motion. Its spent lift token remains until the same 2 s physical-grounding rule succeeds; recovery cannot refill tools or cross an untraversed barrier. Lethal damage follows complete checkpoint rollback.

## Progression model

Level cap 20. XP to advance from level L is `80 + 40(L−1)`; cumulative threshold is `80(L−1) + 20(L−1)(L−2)`. Thresholds: L2 80, L3 200, L4 360, L5 560, L8 1,400, L20 8,360. Start with 2 talent points; each gained level grants 2 attribute points and 1 talent point. At cap, total allocated attributes 98 and talent points 21.

Opening milestone awards: learn and verify a safe bellway route 80 XP; establish safe mill/grove outer access 120 before the guardian encounter; settle the wind/water agreement and demonstrate restored safe travel 160 after danger/control resolution. The first two awards reach L3 at 200 XP and permit choosing the full four-point Way chain before the guardian. Total 360 reaches L4 exactly. Killing wildlife, repeatedly scanning a material, moving the same crate or repeating a gift awards no progression XP. Optional discoveries use named unique milestones, not proximity XP awarded every time the region loads.

Permanent tools are quest/source grants, separate from talent points and level gates. Wind Pulse is available at creation; Leaf Lift is learned during the route lesson; Reed Tether is obtained at the mill/tool demonstration. Respec cannot remove a mandatory tool after it becomes necessary. The critical route has a low-stat and solo solution, with no minimum talent build requirement. Optional talents expand style, efficiency or solution variety.

## Three talent paths

Each node has one rank and the displayed cost; each path totals 12. The full set costs 36 versus 21 available normal points. Story tool grants are not counted in that budget. The player equips three optional active skills separately from permanent toolbelt commands and weapon movesets.

| Path / node | Cost | Level; prerequisite | Result |
|---|---:|---|---|
| Way: Balanced Step | 1 | L1 | Sprint drain 4/s replaces 5/s |
| Way: Turning Reed | 1 | L2; Balanced Step | Second staff chain action |
| Way: Falling Star | 2 | L3; Turning Reed | Third ground-based chain action; name does not require aerial use |
| Way: Patient Glide | 2 | L4; Balanced Step | Glide drain 5/s replaces 6/s; same speed/route physics |
| Way: Sure Landing | 3 | L6; Patient Glide | Nonlethal fall-recovery health cost reduced by 25%, never below 1 |
| Way: Open Horizon | 3 | L8; Falling Star + Sure Landing | One authored midair steering burst, 4 endurance, no height gain/reset |
| Weave: Gentle Spark | 1 | L1 | Reliable small heat tool, not a free explosive |
| Weave: Raincall | 1 | L2; Gentle Spark | Small bounded Wet application |
| Weave: Rootsnare | 2 | L3; Raincall | Control skill respecting size/resistance and duration |
| Weave: Careful Current | 2 | L4; Gentle Spark | Wind Pulse cost reduced 8→6 resonance |
| Weave: Resonant Seed | 3 | L6; Rootsnare | Armed hit-release seed with explicit reservation |
| Weave: Living Chorus | 3 | L8; Resonant Seed + Careful Current | Bounded party tool-support aura; no additional causal budget |
| Kin: Field Meal | 1 | L1 | Food healing+10, no extra item duplication |
| Kin: Patient Sling | 1 | L2; Field Meal | Steady sway multiplier 0.20 replaces 0.25 |
| Kin: Read the Signs | 2 | L3; Patient Sling | Material/evidence interpretation overlay for discovered affordances |
| Kin: Shared Task | 2 | L4; Field Meal | Shorter noncombat cooperative work action, respects solo alternatives |
| Kin: Quiet Footfall | 3 | L6; Read the Signs | Crouch noise×0.75; does not remove visible presence |
| Kin: A Place at the Fire | 3 | L8; Quiet Footfall + Shared Task | Safe camp treatment for one configured environmental ailment |

At L4 the player has 5 points. Four can buy the full Way chain, leaving 1 elsewhere; a Weave build can buy Spark/Raincall/Rootsnare and one other node. Neither is required to solve the mill using permanent tools. Test fixtures may unlock all interactions for authoring but label the extra grant source.

## Economy, carrying and respec

Start with 80 leafmarks, three berry meals, twelve plain sling seeds, two ember seeds and the basic kit. Mass is a clear item property, with quest custody exempt from ordinary capacity. Dropped critical tools return through a named recovery action and preserve their source identity; the player cannot sell their only required glider. Optional appearance items may change style without changing reach or handling.

Respec at a safe village camp is free through L4 and costs 40 leafmarks afterward. It returns spent purchased points, checks dependencies, and preserves story tools, discovery, relationships and background. Increasing Vigor at respec preserves current health/endurance instead of refilling them. Talent substitutions replace a parameter modifier where specified; Patient Glide does not stack another subtraction every time the menu opens.

Story / Standard / Explorer's Trial hostile damage multipliers are 0.65/1.00/1.20; enemy HP, XP and material rules remain fixed. Trial allows more coordinated threat composition within the same visible pressure limits rather than changing whether wood burns. Traversal assistance—reduced drain, wider anchor selection, stronger route guidance—is a separate visible profile layer. No difficulty switch is allowed mid-fall to reset resources; apply at a safe boundary and preserve state.

## UI and authoring

Player screens organize **Body**, **Tools**, **Paths**, **Pack**, **Notebook**, **People**. A tool card shows cost, range, material compatibility, current reason for unavailability and actual route/aim parameters. Selecting Dexterity compares the sling with identical inputs; selecting Vigor shows a concrete glide fixture with stated height/wind assumptions rather than “fly farther” without limits.

Runtime authors can create backgrounds, rename attributes, change consumer bindings, add a supported tool variant, author path nodes and preview every required route at minimum legal stats. Publication checks accessible alternatives, resource budgets, source lifetime and tool/quest reachability. A needed traversal primitive unavailable in the target build blocks publication before a designer can export a broken starter profile.
