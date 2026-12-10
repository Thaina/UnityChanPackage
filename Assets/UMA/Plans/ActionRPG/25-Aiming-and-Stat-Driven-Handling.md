# Stat-Driven Aiming, Weapon Handling, and Reticle Presentation

[Index](README.md) · [Stats](04-Stats-and-Progression.md) · [Combat](06-Combat-Movement-and-Camera.md) · [Player UI](14-Player-UI-and-Accessibility.md)

## Required behavior and ownership

Dexterity can make a character settle aim faster, reduce weapon sway, recover recoil faster, or reduce spread through independent configurable bindings. Strength can increase melee damage, improve heavy-weapon handling, or affect carry capacity through different bindings. There is no hardcoded universal meaning for either stat.

Stats evaluates pure derived parameters. The Aiming runtime capability, part of Combat's family, owns mutable aim progress, sway phase, spread, recoil, breath state, and ShotSolution. Camera owns view transforms. UI Toolkit projects a read-only AimPresentationFrame. Changing or hiding the HUD cannot change accuracy; drawing a smaller crosshair is not a substitute for changing gameplay handling.

## Typed parameter bindings

A RuntimeParameterBinding declares parameter ID/unit, source formula or stat, context (actor/weapon/action), domain, clamp, sample policy, smoothing policy if any, missing-value policy, and explanation key. The consumer registers a typed descriptor; content never writes a reflected C# member by string path. Authoring shows only compatible consumers.

| Consumer parameter | Example input | Unit / sampling |
|---|---|---|
| melee attack base power | WeaponBase + Strength × coefficient | Damage; snapshot at attack commit |
| aim settle duration | Dexterity curve × weapon difficulty | Seconds; next simulation tick |
| maximum sway amplitude | Dexterity, fatigue, wound severity | Degrees; next simulation tick |
| hip/aim spread half-angle | Weapon profile, stance, movement | Degrees; current aim sample; snapshot at shot |
| recoil impulse/recovery | Weapon, Strength/Dexterity curves | Degrees / seconds; impulse at shot, recovery per tick |
| cast/attack speed | Agility, buff, weapon weight | Dimensionless rate; default snapshot at activation |
| movement acceleration | Stamina state, equipment weight | Meters/second squared; motor tick |
| lock acquisition/assist strength | Optional targeting skill/profile | Seconds / bounded coefficient; explicit device/assistance layer |

The registry includes tooltips and allowed refresh modes. Formula dependencies can cross read-only domain queries but cannot create feedback cycles. A UI-only formatting field may read Stats; a UI property may not become the authoritative source of weapon spread.

## Concrete Dexterity preset

For Dexterity D in [0,100], use these example authorable formulas:

```text
AimSettleSeconds = clamp(1.2 seconds / (1 + D / 20), 0.2 seconds, 1.2 seconds)
MaximumSwayDegrees = clamp(1.5 degrees / (1 + D / 25), 0.15 degrees, 1.5 degrees)
SteadySwayDegrees = 0.25 * MaximumSwayDegrees
SpreadHalfAngleDegrees = lerp(3.0 degrees, 0.25 degrees, AimProgress)
```

| Dexterity | Settle duration | Maximum sway | Steady sway |
|---|---|---|---|
| 10 | 0.800 s | 1.071429 degrees | 0.267857 degrees |
| 30 | 0.480 s | 0.681818 degrees | 0.170455 degrees |

AimProgress p is state, initially zero on entering aim: `p = clamp(p + simulationDelta / AimSettleSeconds, 0, 1)`. The continuous/pure-model example at 0.24 s yields p=0.30 at D10 and p=0.50 at D30, and spread half-angles 2.175 versus 1.625 degrees. That timestamp lies between 60 Hz simulation samples: use 0.25 s (15 ticks) for the actual fixed-step fixture, yielding p=0.3125/0.520833333 and half-angles 2.140625/1.567708333 degrees. A HUD interpolation at 0.24 s is not an additional authoritative combat sample. These are linear-settlement examples; a named curve may replace them. Changing D while aiming changes future progression rate without resetting p or teleporting the sway phase. Source debuffs and equipment use the same binding contract.

Movement, firing, being hit, stance changes, breath use, and aim exit have independent configured impulses/decay/reset policies. Default firing applies a recoil impulse and a spread increase, not a complete undocumented reset of every handling parameter. Sprint exits aimed mode; walking applies bounded instability. A stat buff cannot exceed the weapon/profile caps. Expose those caps and their sources in preview.

## Sway, spread, recoil, and assistance are separate

Sway is a bounded continuous angular offset of the intended aim direction. Use seeded continuous functions evaluated from simulation time, not new random offsets every rendered frame. Keep the vector magnitude within the configured amplitude and preserve phase across cosmetic UI changes. Sway amplitude interpolates from maximum to steady using p.

Spread is the distribution around that current direction. The reference sampler is uniform on a disk in tangent space: radius `sqrt(u) * tan(halfAngle)`, angle `2*pi*v`, then normalize the forward/right/up combination. The cone boundary is visible; a 90% containment ring uses `atan(sqrt(0.9) * tan(halfAngle))`. Different distributions must declare the ring's meaning. Shot/pellet sample seeds derive from saved shot IDs/streams, never from UI update count.

Recoil changes aim direction through a configured impulse/recovery model and optionally adds cosmetic camera motion. Weapon kick, actual aiming displacement, and presentation-only shake are labeled separately. Recovery integrates at simulation time with stable bounded parameters. Breath/focus can temporarily alter sway and consume a resource through the normal action/resource contract; exhaustion restores the ordinary policy without a stuck modifier.

Aim assistance is a distinct profile/device/accessibility layer with bounded candidate selection, occlusion, magnetism, slowdown, and disengagement. Dexterity does not silently turn controller aim assist on for mouse users. Authors can intentionally bind assistance strength to a stat, with clear explanation and tests. Reduced cosmetic camera shake cannot secretly remove gameplay sway; a reduced-sway assistance setting deliberately changes gameplay parameters and is recorded in the effective profile.

## ShotSolution and third-person obstruction

At fire commit, capture the current aim parameters, intended camera direction, sway/recoil offset, spread sample, muzzle transform/semantic socket, ammunition, and offense snapshot. Query the camera ray for an intended point, then resolve the actual muzzle path toward that point, respecting near cover and barrel obstruction. A clear camera ray cannot let a projectile pass through a wall beside the muzzle. Projectiles continue from their authoritative origin with the configured speed/gravity; optional trajectory/lead previews use the same solver and assumptions.

ShotSolution contains ShotId, simulation tick, actor LifeId, weapon snapshot, muzzle origin, intended point, sampled launch direction, distribution bounds, collision/obstruction result, and parameter provenance. Missing muzzle bindings block mandatory attacks before spending. A valid shot into nearby cover is still a fired shot with normal costs unless the selected weapon explicitly prevents firing while obstructed.

Hit tests use the solution, not the reticle's pixel coordinates. Target hit zones and weak-point multipliers come from the target's hit-zone profile. Multiple pellets have unique delivery/pulse IDs and share the parent AttackGroup for proc qualification.

## Honest UI Toolkit reticle

AimPresentationFrame includes intended direction/point, current sway/recoil center, spread bounds/containment, settle progress, obstruction marker, selected target confidence, and camera/viewport revision. The presenter projects these into panel coordinates. Unity's WorldToScreenPoint provides screen-space coordinates; the UI adapter must additionally account for viewport, Y orientation, panel scale, safe area, and multiple cameras. [Unity 6.3 projection API](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Camera.WorldToScreenPoint.html).

For a centered perspective fixture, cone radius in pixels is `viewportHeight * tan(halfAngle) / (2 * tan(verticalFov / 2))`. Use full projection for off-axis/aspect-dependent cases. Projected center and cone communicate the actual aim direction and uncertainty. The designer can choose a center dot, moving sway indicator, outer spread ring, inner containment ring, and settle meter independently. A visual minimum size preserves visibility but is marked as a display floor; it cannot claim extra accuracy.

Presentation may interpolate between authoritative samples for smoothness, with the recorded sample time/revision. It may not invent fresh sway/noise. Fire feedback uses the actual committed ShotSolution; overlay comparisons use its recorded camera sample. Validate center/cone error against an explicit tolerance of 1 physical pixel in the static reference fixture and a separately reported temporal error during interpolation. Do not claim a smoothed reticle is an exact prediction of a future spread roll.

## Runtime configuration workflow

Combat → Aiming Profiles → New → “Dexterity stabilizes aim” creates the formulas/bindings, a handling profile, and an approved reticle layout. Designer-facing fields are “Time to steady,” “Maximum wobble,” “Steady wobble,” “Movement penalty,” “Recoil,” and “What the reticle shows.” The advanced view exposes units, sampling, seeds, and distribution.

The side-by-side simulator pins identical weapon, target, input trace, and random seed while sliding Dexterity from 10 to 30. Charts show p/time, angular sway, spread, and expected containment. Overlay the muzzle obstruction ray and actual recorded shots. “Used by” navigates from a stat to its formula, handling profile, ability/weapon users, and UI projection. Undo changes the draft and restarts an isolated test, never rewriting a player's live shot history.

Saving/publishing is data-only once primitives and widgets are installed. New formulas/curves/customization need no C#. New physical aiming models or widgets are SDK extensions. AI uses the same parameters and trajectory solution, with separately defined perception and reaction limits; it cannot read unseen weak points from the UI model.

## Persistence, performance, acceptance

Normal checkpoint capture may omit transient aim only after the actor has naturally exited aim and its remaining recoil/handling state is irrelevant under the declared checkpoint policy. Requesting a save never clears active aim or accelerates recoil recovery. Exact-suspend support must preserve p, recoil, phase, random stream, weapon revision, and deadlines. Live definition edits apply only under the declared sample/revision policy. Stat state changes can update next-tick parameters while the definition generation stays pinned.

Reticle geometry has fixed small element counts; use a registered custom VisualElement for projected rings/lines where useful. Update its measured geometry from a presenter, with proper attach/detach and disposal. Runtime binding handles low-frequency labels/options; high-frequency geometry is a bounded direct presenter update. Closed screens do not sample aim. Performance is included in existing Combat/UI budgets, not a new free budget.

AIM-01: D10/D30 produce the table, pure 0.24 s model values, and fixed-step 15-tick values. AIM-02: hiding/resizing/retheming HUD and changing render rate do not change the same shot's trajectory. AIM-03: FOV, aspect, DPI/panel scaling, safe areas, shoulder swap, and split view preserve correct projection. AIM-04: camera-clear/muzzle-blocked shots hit cover correctly. AIM-05: seeded dispersion matches the declared containment distribution in an offline deterministic fixture. AIM-06: wounds, movement, fatigue, breath, and stat changes preserve bounded continuous state. AIM-07: source change/save policy cannot reroll a shot or reset cooldown. AIM-08: an author configures both bindings and reticle in the standalone tools without code. Mandatory P2 profile, with P0 timing/projection proof.

## Tactical camera versus authoritative aim

[Plan 32](32-Optional-Real-Time-Pause-and-Surprise.md) freezes settling, sway phase, recoil recovery, dispersion state and shot RNG with gameplay. UI can inspect the last AimPresentationFrame and project it through a permitted tactical camera; it cannot evaluate a new shot or advance Dexterity-driven settling. A planned target is visibly tentative. On resume, normal target rotation, turn penalties, obstruction and cost checks apply, so aiming for minutes while paused yields no hidden accuracy benefit.

The camera remains bounded by the local view volume and authorized visibility snapshot. Do not reveal hidden actors, weak points or world discovery while paused. UI.10's M3 calculated handling preview is not proof of the real solver; ENG.14/UI.10 and the actual reticle pass at M4, including pause/recoil/target-switch fixtures.
