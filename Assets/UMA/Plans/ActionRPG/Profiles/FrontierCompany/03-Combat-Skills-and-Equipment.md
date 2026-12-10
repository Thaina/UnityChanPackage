# Frontier Company — Combat, Powers, and Equipment

[Overview](README.md) · [Stats and shields](02-Character-Stats-and-Progression.md) · [Shared action links](../../24-Combat-Integration-Procs-and-Combos.md)

## Shooting, movement, and prepared cover

Movement defaults: walk/aim 2.6 m/s, run 4.8 m/s, sprint 6.2 m/s, acceleration 20 m/s². Sprint drains 8 stamina/s and exits aimed mode; dodge costs 16 stamina and uses a 2.5 m collision-constrained movement over 15 active ticks, with 12 recovery ticks. Evasion is [3, 10) action ticks, not every frame of the animation. The initial profile has prepared vault links and short drops; no unrestricted climbing or zero-gravity movement is assumed.

Cover uses prepared semantic surfaces with standing/crouched height, normal, extents, occupancy, lean points, vault exits and destruction states. The runtime placement tool chooses supported cover prefabs/volumes and validates approach clearance; it does not infer perfect cover from arbitrary imported geometry. Enter/exit each takes 12 ticks, can be rejected if the target becomes occupied, and shares Actors claims with movement/aim. Peeking changes actual shot/muzzle exposure. A cover UI icon does not apply an unexplained flat damage reduction.

AI reserves a position with a short lease, approaches, then revalidates occupancy. Destruction invalidates reservations and triggers a legal exposed/retreat response. Two agents cannot both bind to the same slot. Suppression affects willingness to peek through an explicit status/AI policy; it does not secretly redirect player bullets. Tactical order lines indicate unknown/occluded space and never reveal enemies the squad has not observed.

## Weapons and ammunition

| Weapon | Damage and rate | Capacity / reload | Handling and purpose |
|---|---|---|---|
| Service carbine, starting | 12 + 0.6D kinetic per bullet; 6 rounds/s | 24 magazine, 120 reserve; 120-tick reload, insert commit at tick 78 | General range; 0.8° recoil impulse, shared D settle/sway |
| Field pistol, starting | 16 + 0.4D kinetic; 3 rounds/s | 12 / 48; 90 ticks, insert at 60 | Lower recoil 0.6°, faster movement; precision backup |
| Breach shotgun, expanded | 5 + 0.15D per pellet, 6 pellets; 1 shot/s | 6 / 24; shell load 42 ticks each, each shell commits independently | One AttackGroup per shell; pellets cannot multiply default proc chance |
| Survey rifle, expanded | 32 + 0.8D kinetic; 1 shot/1.2 s | 5 / 25; 150 ticks, insert at 102 | Strong weak-point play; 1.6° recoil; cover obstruction still applies |

Raw gun damage snapshots at shot commit; aim and recoil parameters follow declared sample policies. ADS dispersion uses the shared 3°→0.25° linear-settle preset; hip fire adds 2° half-angle, clamped to 8°. Movement adds at most 1° under the authored speed curve. These are separate from actual angular sway and recoil. A shot samples current aim, emits from the authoritative muzzle, then applies its recoil impulse to subsequent aim. Holding a fire button uses declared cadence; event frequency or render rate cannot increase fire rate.

The carbine fixture at D10 and armor 20 produces 15 unshielded damage per normal bullet; a full unobstructed 24-round magazine therefore has 360 potential damage before misses/weak points. It is not a guaranteed DPS tooltip. Fire rate schedules commits on simulation time and carries fractional phase where necessary. Costs spend one owned round per shot; empty magazines reject fire without consuming a power resource.

Reload reserves the available reserve rounds and compatible weapon claim. Before insert, interruption retains the old magazine and releases reserved rounds; at insert, transfer rounds once, preserving a round in the chamber according to the explicit weapon profile (starting weapons use no separately modeled chamber). After insert, interrupted recovery keeps transferred rounds. Swap takes 24 ticks at a legal handoff; launched shots retain their original gun snapshot. Squadmates have their own ammo inventories and use the same conservation rules.

## Power and action catalog

P/A/R are 60 Hz ticks. Focus costs reserve at start and commit at release; cooldown starts at successful commit. Direct technology powers use observed targets and line of sight unless a row declares a ground area. EMP conversion follows the Stats plan. Every action has a validated upper/full-body/auxiliary presentation profile.

| Action / access | Timing, cost, cooldown | Effect and limits | Presentation |
|---|---|---|---|
| Melee Jab, universal | 10/5/15; 8 stamina | ×1.00 melee raw, 1.6 m, one hit/target | Short strike with contact cue |
| Shield Brace, universal with field rig | Enter 8; hold; exit 6; cost per blocked hit | Frontal 100° melee block from entry tick 3; needs positive shield at defense read | Braced forearm/weapon, visible protected arc and guard-break reaction |
| Breach Sweep, Assault | 12/6/24; 14 stamina | ×1.20 melee raw, 2 m; records breach-confirmed chain evidence | Horizontal sweep, shielded reaction variant |
| Anchor Break, Assault | 18/8/24; 20 stamina | ×1.70 melee raw +25 poise; requires same-life breach evidence | Heavy compact finisher, no automatic boss knockdown |
| Concussive Strike, starting | 15/1/18; 16 focus; 6 s | 12 m direct pulse, 20 + M kinetic and 30 poise buildup | Arm/tool gesture, visible impact direction |
| Shield Pulse, starting | 12/1/18; 18 focus; 8 s | Restore up to 30 own shield; cannot exceed max or heal health | Distinct restoration pulse; no hit event |
| Ion Tag, Systems | 12/1/15; 12 focus; 5 s | 15 m eligible target, one Ionized primer for 5 s, no direct damage | Target marker plus short electrical tell |
| Arc Detonator, Systems | 18/1/21; 20 focus; 7 s | 20 + 2T EMP; consumes Ionized for bonus 20 + T EMP, 3 m radius, max 4 hostiles | Separate primary hit and consumed-primer blast cues |
| Thermal Marker, Recon | 15/1/18; 14 focus; 6 s | Observed target carries Thermal primer for 5 s; no through-wall acquisition | Heat shape and target-local indicator |
| Disabling Shot, Recon | Charge 24; fire 1; recover 24; 15 focus + 1 round; 8 s | Weapon ×1.50 hit; eligible weak-point hit adds 40 poise buildup, subject to control resistance | Charge readiness, accurate muzzle and rejection cue |
| Remote Brace, Systems | 30/1/24; 24 focus; 16 s | Place prepared emitter within 6 m, max one/actor, lifetime 12 s, 100 HP | Projected valid placement footprint, materialize cue |
| Relay Step, Systems | 6/12/18; 18 focus; 8 s | 5 m collision-constrained dash; no protected door bypass | Readable start/end trail, blocked-motion fallback |
| Counterdrive, Assault | 6/6/18; 12 stamina; 4 s | Requires valid block token age in [0, 0.4) s; ×1.3 melee | Counter gesture, no auto-perfect input |
| Medgel, universal item | 90/1/18; one charge; 12 s shared item cooldown | Heal 60 health (80 with Field Triage); interrupt before commit releases charge | Treatment and completion feedback |
| Revive, universal | 180/1/12; one medgel; 2 m | Downed ally to 40% health and zero shield, same LifeId | Helper/victim paired interaction with interruption cleanup |

Thermal detonation is a Concussive Strike variant: consume Thermal atomically for one bonus 25 + T fire impact, cap four targets within 2.5 m. Ionized and Thermal are distinct tokens with explicit selection; a hit consumes at most the chosen matching token. Two squadmates racing for it do not both detonate. Default proc/periodic exclusions and shared ancestry limits prevent explosive loops.

Shield Brace reduces blockable melee physical budget by 70% before ordinary mitigation/shield allocation. It does not block bullets, EMP or unblockable attacks. Each accepted block spends 12 stamina plus 0.15 times pre-block physical damage and creates a 0.4 s Counterdrive opportunity against that attacker's LifeId. Insufficient available stamina spends only the available amount, gives no block reduction and causes 30 ticks of guard-break recovery; it never consumes another action's reservation. Brace allows 1.5 m/s movement and claims the weapon/aim channel. Counterdrive consumes its token and legally exits Brace on a fresh Melee press; it remains unavailable without its talent, range or resources. Merely absorbing a bullet with the passive shield creates no counter token.

Remote Brace creates one prepared 2 m-wide, 1.2 m-high barrier with 100 HP and 12 s lifetime. Its actual collider blocks either side's shot and supports the normal cover lease; it restores no personal shield. Validate ground, approach clearance and overlap before spending focus. Destruction/expiry invalidates cover leases once; death of the deployer does not shorten the already committed lifetime. Replacing it removes the previous instance through the same owner. Disabling Shot supports single-projectile carbine, pistol and survey-rifle profiles; the shotgun is rejected with a readable loadout reason until a separately tested pellet variant exists.

**Point of Entry** grants each present squad member one 3 s next-direct-hit token after the owner's confirmed Breach Sweep. Consuming the token multiplies that hit's poise buildup by 1.10, not health damage; one shared squad 8 s ICD prevents overlapping owners from stacking it. **Coordinated Surge** multiplies a successful squad Ionized/Thermal detonation's bonus damage by 1.20 if a conscious owner of this passive is within 10 m at detonation. Multiple owners still give one multiplier; the initiating impact is unchanged and the existing primer is consumed only once. **Shared Picture** publishes already observed hostile positions to squad knowledge for 4 s after a completed observed-target scan (12/1/12 ticks, no resource cost, 6 s cooldown, 20 m line of sight). It does not refresh observations through walls or expose hidden enemies. These grants use ordinary source-owned effects/queries and are removed when the talent source is lost.

## Timed melee and defensive follow-ups

Jab accepts Heavy in [180, 350) ms, perfect [240, 280), with handoff [300, 400) ms after a confirmed hit. Breach accepts Heavy relative to its own activation in [250, 500), perfect [360, 410), handoff [450, 600). Anchor Break requires Breach's same-target hit evidence and ends the chain. A perfect incoming edge applies an explicit ×1.10 destination multiplier; each action spends independently, totaling 42 stamina. The default 96-stamina character ends at 54 with regeneration suppressed. A blocked/immune hit cannot silently satisfy the normal hit requirement.

This close-range chain rewards opportunism rather than replacing guns. Enemy pressure, camera clearance and movement recovery must allow retreat. Counterdrive opens a separate deliberate input opportunity after a valid block; it does not execute because a parry animation happened to play. Default conflicts resolve emergency defense before a selected combo, ordinary action, and conflicting background proc, using the shared arbiter.

An expanded **Capacitor Spur** attachment grants eligible weak-point gun hit → auxiliary Arc Snap, 25% chance per shot group, 3 s ICD, 10 raw EMP, free explicit auxiliary profile. It cannot duplicate on pellets or on its own EMP damage. A separate **Armed Discharge** variant reserves 18 focus, arms after 12 ticks for up to 5 s, and releases 20 + T EMP on the next eligible own weapon hit; ordinary shooting channels are explicitly compatible. Death, stun, unequip, target loss and save follow the common armed-lifecycle contract.

Armed Discharge has 3 release ticks, 12 recovery ticks and an 8 s cooldown from successful release; it occupies an optional active-power slot. The expanded ship research recipe costs 12 recovered circuit components and 100 credits once after the verified relay schematic. Capacitor Spur fabrication costs 8 components and 80 credits per owned attachment after its unique schematic. A recovered component sells for 2 credits; the attachment's base resale value is 20. Both research/fabrication actions prepare for 180 ticks at the ship station, reserve inputs and commit once at completion. Canceling before commit releases reservations. Components and schematics are bounded mission loot, not rewards for reopening evidence; these are optional builds and cannot gate the first mission.

## Squad command policy

Order payloads contain companion, action, target/position, issuer, priority, deadline and observed-target revision. Queue one primary order per companion; new explicit orders replace uncommitted orders with a visible result. Active committed actions obey interruption rules. Companion autonomy may defend itself from an immediate threat and explains deferred commands. Tactical pause accepts orders, not arbitrary resource commits or timer advancement.

Primer/detonator coordination reserves intent for at most 2 s, but actual token consumption remains atomic at hit. Orders do not promise a hit before range, cooldown, ammo, focus, target life and path constraints are revalidated. The command wheel shows **Ready**, **Moving**, **Waiting for opening**, and **Unavailable: reason**. Enemy perception is not upgraded merely because the commander opened the wheel.

## Equipment economy and enemy composition

Start with 300 credits, field armor 20, shield rig, three medgel charges, both starting guns and their stated reserves. Mass: carbine 6, pistol 2, armor 8, shield rig 4; total 20 of the default 30 allowance. Mission-critical tools occupy protected custody and do not consume ordinary mass. Shared inventory capacity is not infinite: each actor carries their own combat kit while ship storage holds unassigned equipment.

Ammunition and medgel have zero equipment-mass contribution in this starter profile but retain per-weapon reserve and consumable-count caps. Their scarcity is governed by actual ownership and cache/mission supply limits, not hidden weight. This keeps the stated 20-mass starter kit exact. A stricter weight variant must declare its item masses and recompute every deployment fixture before publication.

The weapon table's reserve quantities are the reserve caps for that ammunition pool; magazines are separate capacity. Medgel caps at five charges per actor. A cache adds only missing reserve ammunition and never overwrites a magazine or reload reservation. Loot beyond a recipient's cap stays in the explicit shared loot container until claimed or abandoned through the mission custody rules; it is never silently deleted or converted into free supplies. The ship quartermaster applies the same capacity checks.

Reference prices: medgel 40, carbine reserve pack of 60 rounds 30, pistol pack of 24 rounds 12, recoil compensator 120, shield capacitor 150. Sell value is 25% base, with a 20% maximum purchase discount. Opening debrief pays 240 credits once; optional recovered equipment has a fixed loot claim. A mission supply cache restores each actor to a declared reserve cap once per cache/mission run, not every time the squad changes regions. Ship resupply is an explicit paid or mission-sponsored service shown before deployment.

Opening enemies: security rifle unit 120 HP/40 shield/armor 10; flanker 100 HP/no shield/armor 5; drone 70 HP/60 shield/EMP resistance 0; controller boss 600 HP/120 shield/armor 20. The controller's two remote conduits disable its shield recharge, not create duplicate boss kills. At 50% HP it changes cover and requests one reinforcement wave. A console/negotiation route can authorize shutdown once evidence prerequisites are met. Standard pressure caps and valid safe retreats apply to all approaches.

Validate cover destruction, two simultaneous primer consumers, hostile muzzle obstruction, depleted companion ammo, failed deployable placement, full-body power conflicts, downed rescue and phase transition under a pending proc. These cases are part of the profile's normal design, not deferred bug fixes.

## Complete configuration coverage

The [runtime configuration map](07-Runtime-Configuration-and-Coverage.md) completes this plan's inherited defaults, named feature/field editors, companion utility and release proof. Every enabled definition must pass the shared PARITY gates as well as this profile's suite. Character presentation and optional romance gameplay follow the current story plan; the expanded release includes its five romantic quests and two activities per candidate, while the opening retains its explicitly smaller scope.

## Optional tactical combat and surprise

Use [plan 32](../../32-Optional-Real-Time-Pause-and-Surprise.md) without a second combat pipeline. Defaults: **Manual tactical pause On, surprise auto-pause Off, command-menu pause On**. The player can plan one uncommitted order for each of the commander and up to two active squadmates; normal authorization, targeting, grants, cost/reservation and interruption checks occur on resume. Command/tool menus remain usable as live orders when their pause switch is off.

The planner extends existing one-primary-order squad commands to the commander through the same normal movement/ability adapters; it does not grant direct possession of companions. Cover occupancy, shield budgets, reload stages, finite medgel, primer contention and suppression retain their owners. Attack warning information comes from legitimate shared squad sensing. A pause never earns a perfect combo input, completes a cooldown or improves settling. Surprise auto-pause occurs before a later impact only when a legitimate warning exists; an unseen instant attack retains already committed damage before pausing. Existing combat numbers, grants, enemy counts and reward budgets are unchanged.
