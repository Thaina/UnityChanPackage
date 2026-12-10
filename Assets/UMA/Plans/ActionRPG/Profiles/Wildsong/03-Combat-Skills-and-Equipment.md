# Wildsong — Combat, Tools, Materials, and Equipment

[Overview](README.md) · [Stats](02-Character-Stats-and-Progression.md) · [Shared World](../../12-World-Exploration-and-Construction.md)

## Action language

The player runs at 4.5 m/s, walks at 2.8 and sprints at 6, with acceleration 16 m/s². The staff offers a short deliberate chain; the sling rewards steadier aim; tools change a situation before or during combat. Hostile intent, active contact and recoveries remain readable through motion, sound and shaped cues. Mobility is not permission to bypass all action costs or phase restrictions.

The ordinary jump costs 8 endurance at supported takeoff, uses vertical speed 6 m/s under the motor's 18 m/s² gravity and reaches 1 m above takeoff without other forces. It cannot retrigger in air; a prepared step/climb interaction is a separate intention. Glider mode replaces freefall with its stated descent policy only after deployment succeeds. At zero endurance it folds into ordinary fall/recovery, with a visible low-resource warning before exhaustion. World units are meters; camera/presentation do not change motion measurements.

Damage follows the shared whole-damage pipeline. Environmental harm uses Combat with explicit origin, attribution and life identities. Movement, staff, glider, tether and scene interactions acquire the same actor claims. A dead actor cannot initiate a fresh tool action through a UI command. The default friendly-fire policy is off for direct player/companion attacks; environmental damage and property interactions have explicit target filters and witnessed consequences.

## Action and tool catalog

P/A/R timings are 60 Hz ticks. Costs reserve at start and spend at active/release commit unless a continuous rate is stated. Tool effects are bounded registered primitives; every named animation/cue requires prepared asset compatibility before publication.

| Action / access | Timing; cost; cooldown | Concrete effect | Presentation contract |
|---|---|---|---|
| Staff Tap, universal | 10/6/20; 8 endurance | ×1.00 staff raw, 2 m sweep, one hit/target | Short planted strike and clear contact |
| Turning Reed, Way node | 12/6/24; 12 endurance | ×1.30 raw, 2.2 m sweep; same target chain | Turning strike with grounded fallback |
| Falling Star, Way node | 18/6/30; 18 endurance | ×1.80 raw,+25 poise; grounded finisher | Overhead arc; aerial variant is separately configured |
| Evade, universal | 0/15/12; 15 endurance | 2.5 m constrained sidestep; evade [3, 10) ticks | Directional step with no mandatory camera roll |
| Seed sling, universal | Draw 12; release 3; recover 12; 1 seed | 8+0.6D physical, 22 m/s projectile, gravity 9.81 m/s² | Aim/hold/release with authoritative socket and trajectory |
| Wind Pulse, creation tool | 8/1/12; 8 resonance; 1.5 s | 6 m/70° cone; eligible small-object impulse or declared enemy poise/motion | Directional ribbon showing actual cone; no invisible full-screen force |
| Leaf Lift, story tool | 6/36/12; 12 resonance;airborne token | Request collision-constrained 6 m rise over 36 ticks; once per airborne episode | Lift anticipation, canopy/ceiling obstruction and safe interruption |
| Glider, story tool attachment | Deploy 12; sustained; 6 endurance/s | Horizontal 6 m/s, descent 3 m/s baseline; validated wind sampling and landing | Deployment, bank, exhausted/landing poses; no visual-only lift |
| Reed Tether, story tool | Aim/attach 12; sustained; 10 resonance then 4 endurance/s | Select prepared anchor or small movable object within 12 m; retrieve at 2 m/s along validated path | Endpoint/range/blocked-path preview; visual cable is not a general rope simulation |
| Gentle Spark, Weave | 12/1/15; 6 resonance; 2 s | 8 m prepared target; add 25 heat units; 8+0.5A fire damage to eligible combat target | Small precise ignition cue, readable immune material |
| Ember seed, item variant | Sling timing; 1 ember seed | Sling impact plus 35+0.5A heat; no extra hidden explosion | Distinct projectile and heat indicator |
| Raincall, Weave | 18/1/24; 14 resonance; 5 s | 2 m area within 10 m; max 8 targets; moisture to at least 80, cool 40 heat, apply Wet policy | Bounded rainfall and status icon |
| Rootsnare, Weave | 18/1/21; 16 resonance; 7 s | 10 m target; root for 2 s against eligible size/control resistance | Root tells actual blocked movement, not universal stun |
| Resonant Seed, Weave | Prepare 12; armed≤5 s;release 3/recover 12; 18 resonance; 8 s | Next eligible own staff/sling hit releases 20+A spirit damage once | Auxiliary seed orbit/readiness, no second full-body cast |
| Living Chorus, capstone | 24/1/30; 24 resonance; 18 s | 5 s aura within 5 m; allies' named tool costs×0.90, no extra grants/proc budget | Quiet shared motif, clear range exit/removal |
| Berry meal, item | 90/1/12; 1 meal; 10 s item cooldown | Heal 30 (+10 with Field Meal), cap current health at maximum | Eating can be interrupted before commit; no HUD-side heal |

Leaf Lift and gliding use an installed traversal provider; these are required Wildsong capability proofs. Prepared climb links cover designated walls at 1.5 m/s and 4 endurance/s, with entry/exit anchors and fall policy. The toolbelt never claims support for arbitrary surfaces, unlimited flight, full cloth simulation or general physical ropes. Tethering the player to a prepared traversal link uses that link's approved motion; tethering an ordinary movable object uses the World manipulation owner, not a second actor motor.

**Open Horizon** adds a glider steering intention: 0/12/6 ticks, 4 endurance at commit, at most 20° yaw change over 12 ticks, no speed/height gain and once per airborne episode. It uses a separate spent flag with the same 2 s supported-ground reset as Leaf Lift. Select it through the permanent tool selector after learning the node; it consumes no optional skill slot. **Read the Signs** opens the discovered-material interpretation overlay through the notebook/tool selector, with no resource cost or hidden-fact revelation. **Shared Task** changes designated noncombat cooperative work from 5 s to 4 s when one willing helper is present; additional helpers do not shorten it further, and the solo 5 s route always remains valid. Output/quest changes still commit once.

**A Place at the Fire** adds a 30 s safe-camp treatment consuming one salve to remove `ws.status.chilled`. Chilled is a nonstacking 60 s environmental status with endurance regeneration ×0.75, applied only by tagged cold-water hazards with visible/captioned warning. Ordinary salve use takes 90/1/12 ticks and removes the same status with a 10 s consumable cooldown; the camp talent treats the player and one willing present companion for that one salve, while an ordinary dose treats one recipient. No treatment creates a required route dependency, restores spent airborne tokens or resets cooldown ledgers. The listed salve recipe produces this usable item.

## Timed staff chain and hit release

Staff Tap accepts Heavy in [230, 400) ms, perfect [290, 330), and hands off in [350, 450) after an eligible hit. Turning Reed accepts its Heavy in [300, 550), perfect [400, 450), with handoff [500, 600). Falling Star ends the chain. Same target LifeId is the default; an optional retarget edge must request a new validated target explicitly. Perfect incoming edges multiply destination raw damage by 1.10 once.

Total endurance cost is 8+12+18=38, leaving 62 from the default 100 with regeneration suppressed. Against armor 20, crit disabled, Staff Tap deals 26; perfect incoming Turning Reed rounds to 37; perfect Falling Star rounds to 51. A hit can release the already armed Resonant Seed through its existing 18-resonance reservation. Duplicate colliders and zero-damage/blocked hits do not satisfy its default trigger. The seed uses an approved auxiliary presentation channel compatible with the weapon action.

An optional **Windchime Binding** accessory grants eligible direct staff hit → Breeze Dart, 20% chance per attack group, 2 s ICD, explicit free auxiliary skill dealing 10 spirit damage to the hit target. It preserves roll/ICD across unequip and excludes proc/periodic/environmental origins by default. Designers can choose broader origins with visible fan-out limits; the profile does not enable recursive firestorms accidentally.

## Material model

Materials use bounded abstract state, not a claim of scientific fluid/thermodynamic simulation. Heat and moisture run 0–100; tagged objects declare mass, ignition, conduction, movement, weight-switch and structural permissions. World owns persistent material state; StatusEffects owns actor Wet/Burning/control instances; Combat resolves damage. Each reaction carries the originating root budget and attribution across scheduled ticks.

| Input / condition | Result | Limits and feedback |
|---|---|---|
| Water/Raincall exposure | Moisture becomes at least 80; heat falls 40; compatible Burning removed | Wet status 3 s from last qualifying exposure; repeated exposure refreshes, not duplicate stacks |
| Moisture outside water | Decay 10 units/s; moisture≥60 refreshes Wet | Wet can outlast visible exposure by its remaining duration; notebook states this |
| Heat input | Add declared heat; decay 5 units/s after 1 s without heating | No negative/nonfinite values; material-specific max/eligibility |
| Combustible, heat≥70, moisture<40 | Start Burning; actor damage 6 raw fire/s for 4 s, first pulse after 1 s | [start,end) means pulses at 1/2/3 s only unless duration is authored longer; no pulse at 4 s |
| Wind Pulse on movable mass 0.5–20 | Impulse clamp((12/(1+mass/10))×(1+A/40), 0, 6) m/s along cone | Collision and target permissions apply; heavy/anchored targets show why they resist |
| Weight on marked platform | Compare supported mass with authored threshold; emit stable state change | Debounce 0.2 s; no reward every physics callback |
| Electricity on Wet | Use named damage interaction only where an electric source exists | No universal electricity power in starter kit; Wet is reusable, not a consumed primer |
| Conductive seed token | Matching spirit/tool hit may consume one token for authored reaction | Token and Wet remain distinct; one consumer wins atomically |

The Burning example intentionally has three periodic pulses under the shared exclusive-end rule. If content wants four pulses, its duration must exceed the fourth scheduled pulse or an explicit on-apply pulse must be authored; the UI exposes this before publication. Fire does not grant a skill proc each tick unless its binding explicitly includes periodic origin. Environment caps remain 32 reactions/four environment hops inside 64 root triggers/depth 8.

Neri's Grounding Seed applies `ws.primer.conductive_seed`; its single token snapshots her Attunement at application. An eligible direct Resonant Seed impact or accepted Wind Pulse contact can consume it for `12 + 0.5 × primer-source Attunement` spirit damage within 1 m, capped at three hostile targets. With Neri's starting A8 the blast is 16 raw. Wind Pulse explicitly accepts its successful bounded movement/poise contact as this trigger even without health damage. Rejected/immune contacts and the blast itself cannot consume another seed. Wet remains independent and reusable. The trace identifies the primer owner, consumer and resulting damage attribution.

Wind-driven machinery uses prepared affordances such as rotate-vane, lift-counterweight or move-platform; open-ended machine assembly is not required. A small crate can be pushed to a weight platform, dried for ignition, or moved with tether. It cannot pass through a closed wall because its animation requests it. Breakable props persist as changed state, with critical puzzle replacements/restoration authored where needed.

## Equipment and economy

Starting kit: willow staff mass 3, seed sling mass 1, traveler wraps armor 10/mass 4, toolbelt mass 2, glider attachment granted during tutorial, three berry meals, twelve plain seeds, two ember seeds, 80 leafmarks. The toolbelt holds permanent tools; three optional active skill slots and two quick consumable selections are separate. Mandatory tools cannot be sold, consumed in crafting or removed by talent respec.

Per actor, plain seeds cap at 36, ember seeds at 6 and berry meals at 5. These consumables have zero equipment-mass contribution in this starter preset; quantities still persist and limit use. Overflow remains in the source loot container or is explicitly transferred to an available stash with a preview. Mandatory route tools use their stated renewable resources and never require a particular consumable supply. Recipes and merchants check output capacity before committing ingredients or currency.

Prices: berry meal 10, six plain seeds 6, ember seed 8, salve 12, prepared craft bundle 6, safe village rest 5. Sell value 25% base rounded down; total purchase discount capped 20%. Recipe examples: two berries + clean water → one meal; one resin + one dry pod → one ember seed; two reed fibers + resin → one salve. Each recipe commits once after 3 s at an appropriate station; ingredient bundle acquisition costs at least the output's resale value. No infinitely repeatable material transformation grants money or XP by default.

The opening grants 60 leafmarks on agreement completion, once. Two optional caches grant 6 plain seeds each; claiming them is persistent, not regenerated on region reload. Essential route tools consume regenerating resonance, and critical puzzle solutions never require an exhaustible ember seed with no alternative. Safe rest restores profile resources through its declared transaction and clears short beneficial buffs; dangerous statuses must be cured or resolved first.

## Creatures, guardian and recoverable experimentation

Opening threats: briar prowler 90 HP/armor 0/raw strike 18; shellback 120 HP/armor 20/raw strike 22 with visible exposed flank; gust sprite 70 HP/armor 0/spirit resistance 0.20 with ranged tell; mill guardian 480 HP/armor 25 with two mechanical part states. They use ordinary life/hit/loot identities. Wildlife that is not hostile offers observation or route information and no repeatable combat XP.

Guardian phases shift after the vane is corrected or health falls below 50%; one deterministic transition changes its sweep pattern and exposes a 12 s repair/control opportunity. Technical resolution can power it down and reopen the route. A staff/tools approach can break its guard without making every control effect work on a large body. Enemy telegraphs stay visible through wind/leaf effects. Failure should teach a rule: the notebook records an observed failed interaction and its known material cause, without spoiling untested solutions.

Runtime screens link tool properties, target material, world reaction, status, damage and outcome trace. Designers can reproduce the same crate/heat/Wet setup with a seed and inspect why a chain stopped. A UI preview is insufficient unless the player build produces the same bounded reaction and saves it correctly.

## Complete configuration coverage

The [runtime configuration map](07-Runtime-Configuration-and-Coverage.md) completes this plan's inherited defaults, named feature/field editors, companion utility and release proof. Every enabled definition must pass the shared PARITY gates as well as this profile's suite. Character presentation and optional romance gameplay follow the current story plan; the expanded release includes its five romantic quests and two activities per candidate, while the opening retains its explicitly smaller scope.

## Optional tactical combat and surprise

Use [plan 32](../../32-Optional-Real-Time-Pause-and-Surprise.md) without a second combat pipeline. Defaults: **Manual tactical pause Off, surprise auto-pause Off, tool-menu pause On**. The player can plan one uncommitted order for each of the player and the active eligible companion; normal authorization, targeting, grants, cost/reservation and interruption checks occur on resume. Command/tool menus remain usable as live orders when their pause switch is off.

Pause freezes glider velocity/support, airborne episode/token, material heat/moisture, tether/load state, hazards and endurance costs. A tactical ground move cannot launch, teleport or land the actor. Existing earned airborne actions still need their normal source/cost/claim adapter; unsupported airborne move orders are unavailable. Paused inspection cannot discover a new recovery anchor. A pause never earns a perfect combo input, completes a cooldown or improves settling. Surprise auto-pause occurs before a later impact only when a legitimate warning exists; an unseen instant attack retains already committed damage before pausing. Existing combat numbers, grants, enemy counts and reward budgets are unchanged.
