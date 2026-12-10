# Combat, Movement, Targeting, and Camera

[Index](README.md) · [Abilities](05-Abilities-Skills-and-Spells.md) · [Stats](04-Stats-and-Progression.md)

## Responsibilities

Combat owns hit adjudication, damage requests/results, defensive windows, poise accumulation, threat-producing outcomes, combat participation, and the Aiming service. Actors owns life transitions and action/control arbitration; StatusEffects owns persistent stagger/control effects. Movement owns motor state and applies authorized motion constraints. Camera owns view behavior and assistance presentation. Keep these services separable behind contracts: a top-down or custom motor adapter should not require rewriting damage.

Required dependencies: Core, Rules, Stats, and Actors contracts. Content using persistent statuses also declares StatusEffects; the reference action RPG profile includes it. Abilities supplies attacks but is not a reverse implementation dependency. Unity physics provides contact/raycast observations through adapters. AI and player input both submit movement/targeting intentions.

## Definitions and runtime state

CombatProfile defines defense ordering, critical policy, friendly-fire policy, timing presets, targeting, hit feedback, death/downed behavior, and allowed tactical pause. WeaponContactProfile defines swept shapes, attachment points, target masks, hit deduplication, penetration, and deflection. MotorProfile defines speed, acceleration, braking, slopes, grounding, air control, traversal capabilities, and root-motion policy. CameraProfile defines framing, collision, shoulder, lock-on, sensitivity, shake, and accessibility bounds.

State includes combat mode, selected target, defense windows, poise/stagger accumulator, last-hit records, motor velocity/grounding, active movement constraints, camera mode, and assistance state. Health remains in Stats. Death consequences are coordinated by an explicit lifecycle command, not inferred independently by several listeners.

## Input and game feel

Convert device actions into intentions before rules run. Default input buffer is 120 ms, configurable per action/profile with a proposed authoring range of 0–300 ms. Buffer entries expire in simulation time and are consumed once. A held input is distinct from repeated presses. Controller disconnect pauses the local single-player game through a declared policy and preserves focus on reconnect.

Tune movement acceleration, turn rate, hit stop, recovery, cancel windows, aim assistance, and camera response together in a feel workbench. Expose milliseconds and readable curves. Avoid a hidden “snappiness” multiplier changing unrelated systems.

Hit stop is a brief declared presentation/simulation treatment, not uncontrolled Time.timeScale writes from effects. Authoritative clocks use the session policy. Haptic, shake, and motion-reduction settings can reduce presentation intensity without changing damage.

## Hit and damage pipeline

Reference damage order is explicit:

1. Validate contact/target, faction rules, invulnerability, and per-action hit deduplication.
2. Evaluate raw ability/weapon damage from the action's snapshot policy.
3. Apply source outgoing modifiers, critical/weak-point multiplier, and target conditional interactions such as Wet.
4. Apply valid block/parry policy. Successful full parry can replace damage with a reaction operation.
5. Apply defense. Default physical armor factor is 100 / (100 + max(0, armor - flatPenetration)). Default elemental factor is 1 - clamp(resistance - penetration, -0.50, 0.80).
6. Clamp nonnegative damage and quantize once at the resource boundary using the profile's rule; default whole damage rounds midpoint away from zero.
7. Allocate against applicable shields, then health. Shield behavior is type-configured; no accidental spill into incompatible shield types.
8. Prepare stagger, threat, resource/status changes, pre-defeat prevention, actor life transitions, and required follow-up jobs; commit the impact once and publish its typed outcomes. CombatLinks prepares reaction jobs; Narrative prepares relevant objective inbox entries. Presentation notifications cannot implement those required consequences.

Healing has its own operation and cannot be achieved by negative damage. Immunity is a rule with visible reasoning rather than an undocumented extreme resistance value. Different games can define another named pipeline version, but saves and previews must record which version applies.

Frontier Company selects the continuous shield-conversion allocation mode in [29](29-Starting-Profiles-and-Campaign-Contracts.md). A shield conversion factor changes resource loss per incoming damage budget and conserves overflow; do not sum unlike shield/health loss as though it were newly created base damage. Hearthbound and Wildsong retain whole-damage allocation. Mixed modes require an explicit conserving quantization policy, and tooltips use the actual selected pipeline.

An ImpactRecord distinguishes contact, confirmed hit, damage actually applied, critical, block/parry/evade, guard break, stagger, downed, defeat, and miss. Critical is an attribute of one hit. Record requested/resolved damage, actual shield/health loss, overkill, hit zone, source/target LifeId, AttackGroupId, delivery/pulse IDs, ancestry, and content/stat revisions. Use actual eligible damage for lifesteal by default. Mixed physical/elemental packets mitigate components separately but produce one contact outcome for default on-hit triggers. [CombatLinks](24-Combat-Integration-Procs-and-Combos.md) defines filters and deduplication; [lifecycle](26-Status-Control-and-Actor-Lifecycle.md) defines defeat and reward identity.

## Melee, ranged, and squad profiles

Melee uses swept contact volumes between previous/current attachment poses, not only overlap at the current frame. Each swing records contacted entity IDs. Parries and dodges have explicit simulation windows and reaction priorities. Poise models accumulated stagger separately from health. Bosses can have phase-specific break thresholds without implicit immunity to all interaction.

Ranged supports hitscan and projectiles, aim/hip-fire states, recoil, spread, reload stages, ammunition reservations, cover transitions, and target assistance. Cover points derive from prepared geometry or a runtime spatial provider; choosing a provider is a P2 spike, not a claim that all geometry automatically provides good cover.

The starting Frontier profile chooses prepared cover: validated surface extents/normals, stance/lean/muzzle locations, occupancy leases, approach/vault anchors and destruction invalidation. Actual geometry determines protection; Cover state grants no hidden flat damage reduction. This adapter is required for Frontier export and tested for occupancy races, destroyed anchors and camera/muzzle disagreement. Wildsong's prepared climbing/glider uses separate traversal capabilities and the same actor/motor claims; being optional for the framework does not make them optional to that profile's release gate.

Tactical orders specify an authorized player/companion actor, target/position, action, observed revision and execution policy. Optional real time with pause and surprise auto-pause follow [plan 32](32-Optional-Real-Time-Pause-and-Surprise.md). Core owns pause reasons/planning records, Combat owns participation/surprise episodes, and AI/Perception supplies legitimate awareness. Commands execute through existing owners after resume, including target/life/resource/claim revalidation. When pause is disabled, the command screen submits live orders with a visible running-time indicator. Enemy compositions create positional and power-combination decisions, not just rising health totals.

## Movement and camera arbitration

Only one motor writes an actor's authoritative movement each tick. Actors arbitrates claims: death/removal and hard control precede ordinary actions; a cinematic obtains a safe scene claim and cannot silently override incapacitation. Within compatible claims, traversal/action root motion and locomotion use the declared channel policy. Root-motion deltas come from the simulation motion provider, are collision-constrained by the motor, and are reported to presentation; a visual animation graph never independently teleports through geometry.

Traversal begins with walking, sprinting, jump/fall, and authored vault/climb links. Free climbing, swimming, gliding, mounts, and vehicles are optional capability extensions with distinct fixtures. Camera modes use a stack with explicit ownership and blend/release behavior. Lock-on breaks or reacquires according to occlusion/range policy; it never strands the controller on a destroyed target.

Use a Cinemachine adapter when suitable; the domain contract does not depend on Cinemachine classes. Camera collision, cramped interiors, target switching, tall/short bodies, and paired scenes are mandatory evaluation cases.

## Authoring, persistence, and limits

The combat workbench has actor/target selection, encounter presets, timing overlays, contact-volume visualization, input latency stamps, damage breakdown, and repeat/reset. Designers compare builds and difficulty settings against the same encounter. Player UI offers adjustable telegraphs, aim assistance, timing aids, camera motion, and readable readiness cues.

Save stable position, motion mode, health/poise state where appropriate, ammunition, and persistent encounter state at a naturally safe checkpoint. Never normalize active defense/recovery windows to make a requested save eligible. A certified full suspend preserves them with aim/recoil, clock, and pending delivery state. Camera blends may be reconstructed cosmetically only where doing so cannot change the authoritative shot. On load, validate the spawn location and use a declared safe anchor if geometry changed.

Bound query work by layers and spatial indices. Do not allocate one global search per projectile or target indicator. High-speed projectile fixtures must test tunneling. Accessibility settings cannot bypass mandatory validation or create double inputs.

COM-01 verifies the damage pipeline numerically. COM-02 sweeps a fast melee weapon without double hits. COM-03 tests dodge/parry boundaries at low and high rendering rates. COM-04 pauses/resumes player and squad orders and supports the same command screen without pausing; the PAUSE suite specifies the full behavior. COM-05 releases movement/camera ownership after every interruption. COM-06 compares controller and mouse targeting. COM-07 tests save/reload on stairs, moving platforms, and invalidated geometry. P2 supplies the reference profile and optional pause integration; P4 expands advanced cover/traversal and second-profile polish.

## Required action connections

Weapon attacks, spells, linked skills, periodic statuses, environmental hazards, and companion powers enter the same versioned damage pipeline with explicit origin tags. No skill bypasses armor or life transitions by directly subtracting health. Default offensive Strength/weapon parameters snapshot at commit; defenses sample at impact. [Stats](04-Stats-and-Progression.md) supplies the 37-versus-70 melee fixture. Health changes from maximum-health recalculation are not fabricated hit events.

Raw contacts are deduplicated by activation, delivery, pulse, and target, not by collider count. An intentional multihit attack declares pulse intervals and rehit policy. A shotgun uses one AttackGroupId across pellets so its default proc attempt is once per shot. Blocking, parrying, immunity, reflection, damage-over-time, friendly fire, and zero damage each have explicit trigger eligibility. Released deliveries keep their attribution even if the wielder changes weapons or dies.

Ranged aiming uses the [Aiming contract](25-Aiming-and-Stat-Driven-Handling.md): Stats drives settling time, sway, spread and recoil parameters; one ShotSolution supplies the actual muzzle path and feedback; UI Toolkit projects the same aim state. Camera aim and muzzle clearance are separate, so a reticle over an enemy does not permit shooting through nearby cover. Weak points use registered hit zones and explicit multipliers. Reload reserves ammunition and defines per-stage committed rounds, interruption, weapon-swap behavior, and chamber state; no interrupted animation grants free ammunition.

Combat presence is a tracked state with entry/exit hysteresis and evidence from threats, recent hostile actions, encounter membership, and pursuit. A quiet frame or unloaded view cannot unlock rest, fast travel, equipment changes, or out-of-combat regeneration. Encounters supplies pressure and reset policy; AI supplies observed threats. Designers can inspect why combat persists and its bounded disengagement rules.

COM-08 verifies mixed damage, shields, overkill, and critical flags produce one eligible hit. COM-09 verifies interrupted reload/ammo conservation and camera-to-muzzle obstruction. COM-10 verifies combat-state hysteresis prevents rest/travel during pursuit and clears after a legitimate disengagement. P2 requires the LINK, COMBO, AIM, STATUS, LIFE, and ENCOUNTER fixtures alongside these tests.

## Resolved profile combat contracts

Every profile resolves its inherited perception/stance/camera/interaction defaults, attack model/range, control preset, temporary protection and input paths in its runtime coverage map. All are registered fields editable through Combat/World forms. Do not derive counter availability from an animation event or mistake a temporary absorption layer for a refill of a personal shield. PARITY-05/06/08 supplement COM/LINK/COMBO/AIM tests under [30](30-Profile-Conformance-and-Runtime-Configuration.md).
