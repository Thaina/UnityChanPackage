# Hearthbound — Combat, Skills, Spells, and Equipment

[Overview](README.md) · [Stats](02-Character-Stats-and-Progression.md) · [Shared combo contract](../../24-Combat-Integration-Procs-and-Combos.md)

## Combat grammar

Default movement is walk 3.0 m/s, run 4.5 m/s, sprint 6.0 m/s, acceleration 18 m/s², with camera-relative movement and optional lock-on. These are editable motor values to validate against animation/scale, not measured feel results. Lock-on range is 18 m, soft break after 0.6 s complete occlusion, hard break at 24 m. Target cycling prefers visible direction and threat rather than arbitrary instance order. Camera collision must preserve enough view to read an overhead strike in the toll-house interior.

Ordinary jump spends 8 stamina at supported takeoff, with vertical speed 6 m/s and motor gravity 18 m/s², giving a 1 m apex above takeoff. No repeated airborne jump is available. Prepared vault links use their validated root path, 8 stamina and 36 action ticks; prepared climb links move at 1.5 m/s and drain 4 stamina/s. Start/end anchors and interruption recovery are explicit. These values use meters and the single authoritative motor, not animation distance interpreted independently.

Attack preparation, damage/contact activity and recovery are visible in stance and sound. Dodge and guard are choices with costs, not automatic animation overrides. Default physical armor follows the shared `100/(100+armor−penetration)` clamped policy; lightning/fire use explicit resistances. Friendly melee/projectile damage is off in Standard, but hostile/environmental hazards remain intelligible and never farm relationship rescue credit.

Timings below are compiled 60 Hz ticks: P/A/R means prepare/active/recover. A zero active duration means an explicitly instantaneous operation, not a skipped validation. Offense snapshots at commit, defenses at impact; costs reserve at start and spend at active/release commit unless stated otherwise. Existing clocks, hit deduplication, source-lifetime and loop budgets apply to every row.

## Starting and unlockable action catalog

| Action / access | Timing; cost; cooldown | Delivery and rules | Animation/presentation requirement |
|---|---|---|---|
| Light Cut, universal sword | 8/6/16; 8 stamina; recovery only | One 2 m swept contact; ×1.00 sword raw; one hit per target | Readable right-to-left slash, blocked variant |
| Crescent Cut, universal sword | 11/7/24; 15 stamina; recovery only | ×1.25 sword raw; chain starter; late dodge [500, 700) ms | Broad slash with clear contact trail and grounded recovery |
| Rising Cut, Steel node | 12/6/24; 18 stamina; recovery only | ×1.50 raw; normal control buildup, no universal boss launch | Rising strike plus large-body fallback |
| Storm Finish, Steel node | 18/6/30; 25 stamina; recovery only | ×2.00 raw; physical; +30 poise damage | Overhead commitment, strong anticipation, bounded camera cue |
| Dodge, universal | 0/18/12; 18 stamina at movement commit | 3 m collision-constrained motion; evade interval [3, 12) action ticks | Roll or sidestep by equipped preset; reduced-camera option |
| Guard / parry, universal shield | Enter 10 ticks; hold; exit 6 | Frontal 110°; parry [2, 8) entry ticks; block drains per Stats plan | Shield raises before protected interval; guard-break reaction |
| Counterstep, Steel node | 6/6/18; 12 stamina; 3 s | Requires parry token age in [0, 0.5) s; ×1.40 raw; no automatic free cast | Short riposte, target-loss recovery |
| Bow shot, universal bow | Draw 18 ticks; release 3; recovery 15; 1 arrow | Aim solver supplies direction; raw 18 + 0.8D; projectile 35 m/s, gravity 9.81 m/s² | Draw/hold/release, hand/muzzle mapping, obstructed feedback |
| Ember Thread, Kindling | 12/3/18; 12 mana; 2 s | 12 m projectile; 20 + 0.8 SpellPower fire; ignition checks material tag | Small clear cast, ignition and immune feedback |
| Stormlance, Ember node | Charge 12–72; release 9; recover 21; 20 mana; 6 s | 18 m lightning projectile 40 m/s; shared charge formula; Wet ×1.25 once | Charge loop, charge-ready cue, release and recovery |
| Armed Sigil, Held Spark | Prepare 12; armed ≤6 s; release 3; recover 12; 20 mana; 8 s from release | Reserve once; next eligible own melee hit releases 30 + SpellPower lightning at hit target | Sigil/voice auxiliary channel, no second full-body montage |
| Grounding Mark, River Circuit variant | 15/3/15; 14 mana; 5 s | Target within 12 m gets one Conductive token for 5 s; next lightning hit may consume for a 20 + SpellPower blast in 2 m | Clear primer icon and distinct consumed cue |
| Hearth Aegis, capstone | 24/1/30; 30 mana; 20 s | 6 m party status for 5 s, absorbs at most 50 total eligible damage per recipient; source-owned | Protective silhouette without obscuring enemy telegraphs |
| Bandage / Field Dressing | 120/1/12; 1 bandage; 8 s shared item cooldown | Heal 45/60 actual HP, capped at max; damage interrupts before commit | Two-handed treatment; readable canceled and completed states |
| Read the Ground, Scent and Sign | Enter 12; sustained; no cost | Highlights discovered relevant evidence categories within 8 m; no information through solid walls | Restrained audio/shape cues, color-independent alternative |

The reference sword allows the validated auxiliary sigil channel concurrently with its main-hand action; the sigil emits a rune/VFX pulse and does not take an incompatible hand/full-body claim. Ordinary Stormlance retains normal casting claims and cannot be substituted as a free auxiliary. The UI warns if a weapon animation profile cannot support the selected concurrent presentation.

Shield defense begins at entry tick 2. A parryable frontal hit during [2, 8) spends 5 available stamina, prevents that hit and adds 10 attacker poise buildup once. If parry is unavailable, a blockable frontal hit may use ordinary block: prevent 80% of physical and 20% of elemental pre-defense damage, then apply armor/resistance to the remainder. The cost is 8 stamina plus 0.20 times incoming pre-block physical damage, modified only by the declared Patient Guard coefficient. Insufficient available stamina consumes that available amount, grants no block reduction and starts a 30-tick guard-break recovery; reserved stamina is untouched. Unblockable attacks bypass both routes and have distinct tells. Holding guard never restarts the parry window; exit must complete before another entry. An accepted parry grants the Counterstep token even when its poise buildup does not stagger the attacker.

## Combo and linked-skill examples

Crescent accepts Heavy in [300, 550) ms, with perfect [420, 470), requires an eligible hit, and hands off in [500, 600) ms. Rising accepts its own Heavy in [300, 550), perfect [400, 450), and hands off in [500, 600) ms. Storm Finish ends the chain. Same target LifeId is required; no held-button repetition or early-buffer perfection. A perfect incoming edge gives ×1.10 to the destination action, replaced by ×1.15 only with Keeper's Rhythm. Each action pays its own cost.

From the default 108 stamina with regeneration suppressed by recent spending, a completed 15+18+25 chain leaves 50. The shared 100-stamina test fixture still leaves 42; these are different initial states. Against armor 50 and with no crit, perfect incoming Rising damage is round(44×1.50×1.10×2/3)=48; perfect Storm Finish is round(44×2.00×1.10×2/3)=65. A standalone Crescent remains 37.

An optional rune affix supplies **eligible melee hit → Spark**, 20% chance per attack group, 2 s internal cooldown, explicit free auxiliary profile, hit target, 0.25 s job deadline, source required through child commit. Spark deals 12 raw lightning, excludes recursive proc origins and retains its original roll. It is an expanded-pack item, not an undisclosed starting advantage. Armed Sigil is a separate deterministic release operation with an existing reservation; every trigger screen distinguishes them.

Wet remains reusable; Conductive is consumed once. For the profile's detonator blast, Wet multiplication is disabled on the bonus blast while the initiating lightning hit may use it. Thus the same reaction is not paid twice through two rules. The blast is bounded to four nearby hostile targets and the global ancestry budget; killing multiple colliders on one actor does not multiply credit.

## Equipment and preparation

| Item | Starting or acquisition | Mechanical definition |
|---|---|---|
| Service sword | Starting | Base 24; Strength coefficient 2; mass 4; one main hand; standard moveset |
| Road shield | Starting | Frontal block/parry profile; mass 3; off hand; no permanent armor bonus |
| Travel coat | Starting background variant | Armor 15; mass 5; no hidden attribute bonus |
| Ash bow | Early inspection cache or merchant | Base 18; Dexterity coefficient 0.8; mass 3; two-hand ranged set |
| Iron-capped staff | Vendor alternative | Base 20; Strength coefficient 1.5; mass 3; two hands; Staff Light is 10/6/20 ticks, 8 stamina, ×1.00 raw, 2.2 m sweep |
| Ward focus | Starting | Casting attachment/compatibility; no free SpellPower multiplier |
| Bandage | Start 3 | Treatment action; crafted from 2 linen and 1 clean water |
| Restorative draught | Start 1 | 25 mana, 36/1/12 ticks, 12 s shared draught cooldown; cost at drink commit |
| Reed salve | Optional recipe | Removes one minor poison category; no boss curse dispel |

Weapons, body, accessory and one title are explicit equipment groups; two-hand sets atomically release incompatible offhand allocations. Two weapon sets can be selected outside committed action phases with a 24-tick swap action. Swapping does not reset cooldowns, change launched shots, or refresh the rune affix. Durability is disabled. Arrows are finite: start with 20 on receiving the bow; recoverable world arrows use actual instance/claim rules, not an automatic chance on inventory reopen.

Starter consumable caps per actor are 40 arrows, 5 bandages, 3 restorative draughts, 5 salves and 3 doses of each preparation. These consumables have zero equipment mass in this preset; the ward focus has mass 1, so the initial sword/shield/coat/focus kit totals 13 of the default 40 allowance. Output overflow stays in the source container or transfers to an explicitly selected available stash. Critical bridge tools have protected custody; they cannot be lost to an ordinary capacity rejection. Basic walking, interactions and resource regeneration give depleted actors a usable fallback without duplicating supplies.

One alchemy preparation may be active by default; Careful Mixture raises this to two distinct preparations, separate from the two quick-consumable selections. Clearbreath grants +0.10 poison resistance under the normal resistance cap; Steadyhand grants sway ×0.90 through the actual aim consumer. Each preparation consumes its own dose, takes 180/1/12 ticks at a safe preparation station and lasts 300 simulation seconds. Reapplying refreshes that named status without stacking; replacing an occupied slot previews the lost benefit. Each dose recipe consumes one reed herb plus one clean water, with Steadyhand additionally requiring one resin; crafting takes 180 ticks and commits once at the station. Neither preparation is required by the critical route.

Reed salve removes `hb.status.reed_poison`: a nonstacking 10 s minor poison with 2 raw poison damage at each whole second strictly before expiry, first pulse at 1 s. Tagged marsh hazards apply it with visible warning; contact refreshes duration without duplicating simultaneous instances. Salve takes 90/1/12 ticks, one dose and an 8 s shared item cooldown; its station recipe uses two reed herbs and one clean water. Alternatively a dose treats `hb.status.road_strain`, a nonstacking stamina-regeneration ×0.75 injury from explicitly tagged hard-landing hazards, lasting until treatment. Shared Shelter offers a 30 s safe-camp service clearing Road Strain from the player and one willing present companion for one dose. Ordinary salve remains a single-recipient alternative without the talent. Dangerous statuses normally block ordinary rest; explicit treatment remains available without entering a heal/rest loop. These applications use ordinary source-owned effects and item custody, with ingredient/output capacity checked before commit.

## Economy fixture

Start with 120 crowns. Reference prices: bandage 12, restorative 24, arrows bundle of 10 for 10, ash bow 80, prepared ingredient bundle 8, inn rest 10. Baseline sell value is 25% of base price, rounded down after approved standing/title modifiers. Bridgekeeper offers 10% off only while equipped and recognized; capped total purchase discount is 20%. Vendors have stock revisions; essential bridge materials are quest-issued or accessible through alternate paths and are not locked behind an expensive purchase.

Opening completion pays 120 crowns once regardless of chosen solution. Optional civic contract pays 30 once. No buy/craft/sell conversion has positive guaranteed profit at default prices: a bandage's 8-crown ingredient bundle yields a 3-crown sale. Authoring tests all price/recipe cycles and explicitly permits only designed, stock-limited trade opportunities. Craft time is 3 s per bandage outside combat, station-bound, with ingredients reserved and consumed on completion.

## Enemies and encounter use

| Role | Reference level-one stats | Threat and counter |
|---|---|---|
| Toll scavenger | 110 HP, armor 10, raw strike 22 | Committed frontal attacks, surrender when encounter morale breaks; defend or flank |
| Reed slinger | 80 HP, armor 5, projectile raw 18 | Repositions after two shots, visible aim tell; close distance or use bow |
| Ward hound | 95 HP, armor 0, raw bite 20 | Side approach and leap tell; dodge/interrupt, never teleport behind camera |
| Bridge guardian | 650 HP, armor 30, lightning resistance 0.20 | Sweeps, conductor weak point, recoveries; phase rules below |

Guardian phase one uses 45-tick sweep preparation, 12 active, 72 recovery. At 60% HP or conductor break, select one transition, withdraw armor to 10 for 6 s and open a useful chain opportunity; do not emit a second death. Phase two adds bounded ground hazards with 1 s warning. The conductor is a part state, not a separate loot actor. A repaired ward control can end hostility without killing; the quest's danger-resolution credit and title checks use that authored outcome. Test camera readability, active melee pressure, status immunity explanations and noncombat escape before increasing spectacle.

## Runtime configuration

Combat screens expose action templates, timing lanes, target/range/cost, animation compatibility and linked effects. Items expose **Moveset**, **When this hits**, **Handling**, **Compare** and **Source lifetime**. A preview button selects the exact 196-HP/108-stamina Wayfarer fixture and armor-50 dummy; another selects the guardian encounter. Every result links to the controlling profile/definition and source revision. Creating a new supported sword skill or spell requires no Animator editing, Inspector work or source-code changes.

## Complete configuration coverage

The [runtime configuration map](07-Runtime-Configuration-and-Coverage.md) completes this plan's inherited defaults, named feature/field editors, companion utility and release proof. Every enabled definition must pass the shared PARITY gates as well as this profile's suite. Character presentation and optional romance gameplay follow the current story plan; the expanded release includes its five romantic quests and two activities per candidate, while the opening retains its explicitly smaller scope.

## Optional tactical combat and surprise

Use [plan 32](../../32-Optional-Real-Time-Pause-and-Surprise.md) without a second combat pipeline. Defaults: **Manual tactical pause Off, surprise auto-pause Off, command-menu pause On**. The player can plan one uncommitted order for each of the player and Mara when she is the active eligible companion; normal authorization, targeting, grants, cost/reservation and interruption checks occur on resume. Command/tool menus remain usable as live orders when their pause switch is off.

Use the existing scavenger/slinger clearing and guardian fixtures. Compare an observed slinger windup with a hidden first contact; guardian pressure, delayed Spark/armed jobs, parry/counter, recovery and Mara's finite supplies must remain coherent. An unknown attacker is not revealed by an auto-pause. A pause never earns a perfect combo input, completes a cooldown or improves settling. Surprise auto-pause occurs before a later impact only when a legitimate warning exists; an unseen instant attack retains already committed damage before pausing. Existing combat numbers, grants, enemy counts and reward budgets are unchanged.
