# Stats, Resources, and Progression

[Index](README.md) · [Rules](03-Definitions-Rules-and-Effects.md) · [Titles](23-Titles-and-Reputation-Rewards.md)

## Purpose and responsibilities

Give players understandable build choices and give designers a consistent numerical foundation. Stats owns attribute values, resource current/maximum/reserved amounts, active modifier sources, progression grants, and advancement state. Combat owns damage resolution; equipment and titles own the reasons their modifiers exist. Stats must not query visual components to calculate power.

Required dependencies: Core and Definitions. Optional capability integrations: items, abilities, titles, relationships, difficulty. The minimal stat module works without any of them.

## Definitions and state

| Definition | Important fields |
|---|---|
| Stat | ID, numeric/unit type, default, minimum/maximum, rounding/display, visibility, category |
| Derived stat | Formula, declared dependencies, clamp and cache policy |
| Resource | Current/max stat references, reserve policy, regeneration, exhaustion response, max-change policy |
| Modifier | Target stat, operation, magnitude, priority, source, duration, stacking group |
| Progression track | XP curve, level cap, granted points, unlock schedule, overflow policy |
| Unlock node | Costs, conditions, grants, exclusivity, respec behavior, UI position |
| Build profile | Allowed tracks, starting grants, recommended paths, scaling policy |

Instance state includes earned XP, unspent points, purchased node IDs, grants by source, base-value overrides, current resources, reservations, and persistent modifiers. Derived caches are regenerated on load. Stat and resource types are content definitions, not enum entries for Health/Mana/Stamina.

## Numerical contract

For a normal stat:

1. Resolve base configuration or derived formula.
2. Add flat modifiers.
3. Multiply by one plus the sum of additive-percent modifiers.
4. Apply independent multipliers in a stable order.
5. Apply the highest-priority override if any; ties use stable source ID and raise an authoring warning.
6. Clamp to configured bounds and apply the stat's declared quantization policy.

Intermediates use double precision in pure numerical rules; Unity adapters convert as needed. Display formatting is separate from authoritative quantization. Defaults do not round every intermediate. A negative multiplier is rejected unless the stat explicitly allows signed values. Derived dependencies include referenced modified stats; cycles are blocked at publication.

Example: base health 100 + Vitality 12 × 8 = 196. A coat adds 20, a trait adds 10%, and a blessing multiplies by 1.05. Maximum health is (196 + 20) × 1.10 × 1.05 = 249.48. The default UI displays 249 but tooltips can reveal precision. An override to 200 takes precedence before final clamps; the explanation retains the suppressed contributions.

Resistance is a fraction, not a whole-number percent. The player sees 20%, while data stores 0.20. Damage formulas and caps belong to the CombatProfile. Do not bury an undocumented cap inside the stat getter.

## Resource reservations and maximum changes

Available resource equals current minus reserved. An ability may reserve 20 mana during preparation; other actions cannot spend that reservation. At commit, consume the reservation and current amount atomically. Cancellation releases it according to ability policy. Each reservation has an owning operation ID (activation, reload, revive, craft, or travel) and can be committed or released once. Stats cannot leave an orphan reservation when its owner is removed.

Damage, forced resource drain, and maximum reductions can invalidate reservations. The resource policy declares whether that operation affects only available value or can consume reserved value. The latter prepares cancellations/reductions with reservation owners in stable priority order in the same transaction; it cannot leave `reserved > current` or spend below zero. Health normally cannot be reserved as though it protects against damage; health-cost abilities revalidate survival at commit. UI distinguishes current, reserved, and available amounts.

Resources choose one explicit maximum-change policy: preserve absolute amount and clamp, preserve percentage, or preserve deficit. Default health uses preserve absolute and clamp; mana/stamina default likewise. Equipping and unequipping a max-health item must not become a free healing loop. Any intentional healing on equipment change is a separate authored effect.

Regeneration uses simulation time, supports delay after damage/spending, and defines combat/out-of-combat conditions. Starvation, exhaustion, overheat, and other resource-driven states are threshold rules with hysteresis where necessary. A zero maximum has a defined normalized value of zero; UI never divides by zero.

## Progression and build expression

Ship classless, class-based, skill-use, and hybrid presets over the same track and unlock model. Node prerequisites use the shared condition system. Class identity is a set of grants/restrictions and content presentation rather than a subclass per profession.

Detailed [profile progression models](Profiles/README.md) use explicit background point sums, purchased/effective caps, cumulative XP formulas, talent budgets and distinct universal/story/equipped grants. Stats owns the selected campaign XP track; shared companion leveling reconciles grants once per actor even while inactive. Background biography remains Narrative state after respec. Validate advertised builds against their earned points/level and preserve required story tools through loadout/respec changes. PROFILE-01/03/11 in [29](29-Starting-Profiles-and-Campaign-Contracts.md) covers creation, catch-up and attainability.

XP awards carry source operation IDs and deduplicate. Curves define cumulative or per-level costs explicitly. Crossing several levels in one award grants each level's rewards once. Level-cap overflow is either discarded, banked, or routed to a declared track.

Respec is a transaction: calculate dependent removals, preview lost capabilities and equipment validity, calculate refund/cost, and commit grants and point state together. Never remove a prerequisite while silently leaving an invalid dependent node. Quest-granted abilities and purchased abilities use separate source identities so respec cannot delete unrelated rewards.

Horizontal progression introduces new tactical options, utility, and tradeoffs. Scaling profiles separately define enemy level selection, health growth, damage growth, reward scaling, and preserved regional identity. Avoid scaling every challenge to erase the benefit of preparation. Designers compare time-to-defeat and survivability over representative builds in the balancing workbench.

## Authoring and player presentation

Characters → Stats opens categories, values, and dependencies. “Create derived stat” asks for units, inputs, and a formula, then supplies test values. The Breakdown tab shows configuration provenance, modifier sources, order, suppressed overrides, and final value. A Dependency tab navigates consumers.

Progression authoring offers a readable node list plus optional tree layout. A simulated character can gain XP, buy nodes, respec, change equipment, and compare builds. The player character sheet uses the same breakdown query but hides spoilers and developer IDs. Tooltips explain “+10 maximum stamina from Bridgekeeper” and show conditional effects with their conditions.

Bulk edits produce a before/after table for selected archetypes. New formulas apply only through a paused validated recomputation. Changing visibility or formatting is presentation-immediate; changing units or deleting a stat requires migration.

## Persistence, failures, and performance

Save source grants, current resources, progression state, and owned modifier projections; StatusEffects saves effect instances and timers. Rebuild caches and reconcile projections by stable source without applying entry effects twice. Do not serialize a title bonus as both a permanent independent bonus and a title source. Ordinary saves wait until transient actions naturally reach safe checkpoints; they cannot cancel them. A persistent or suspended action must restore both its reservation and owner, or the checkpoint is invalid.

Incremental invalidation follows a topological dependency graph. A changed stat invalidates its descendants, not every entity. Proposed stress fixture: 200 simulated actors, 100 stats each, 20 frequently changing effects, with no per-frame managed allocations after warm-up in stable updates. Measure rather than assume this budget.

STAT-01 verifies the worked arithmetic and each stacking mode. STAT-02 rejects cycles with the full path. STAT-03 interrupts an ability without leaking a reservation. STAT-04 equips/unequips a health item without free healing. STAT-05 grants multiple levels and retries the award without duplication. STAT-06 respecs a dependency chain atomically. STAT-07 reloads and obtains identical source grants and recomputed values. Foundation in P1; player progression and balancing tools in P2/P3.

## Stats as gameplay inputs

A stat is usable by any registered typed consumer, including damage, aim settling, sway, recoil recovery, cast rate, movement acceleration, carry limits, resource regeneration, and dialogue conditions. The registry declares units, context, range, sampling, and smoothing; arbitrary property paths are prohibited. Designers use **Stat → Used by → Add behavior binding** or begin from the consuming ability/weapon. Formula previews and gameplay use the same evaluator. [Aiming and stat-driven handling](25-Aiming-and-Stat-Driven-Handling.md) defines the complete contract and Dexterity fixture.

Reference melee formula: `rawPhysical = weaponBaseDamage + Strength × damagePerStrength`, with weapon base 24 damage points and coefficient 2 damage points per Strength point. Strength 10 gives 44 raw; Strength 30 gives 84. A 1.25 action multiplier and 50 armor produce 37 and 70 final damage respectively under the default Combat pipeline (no crit, shield, resistance, penetration, or other modifiers). The action multiplier is applied once. Combat reads the attack's committed offensive snapshot; target defenses are sampled at impact. The explanation names the coefficient, actor stat revision, weapon revision, and pipeline version.

Dexterity need not increase damage: the reference ranged profile binds it to settling duration and sway amplitude. At Dexterity 10/30, aim settles in 0.80/0.48 seconds and the base sway bound is approximately 1.071/0.682 degrees. These changes alter actual shot direction/dispersion and corresponding reticle state. They are separate from controller assistance and cosmetic camera shake. A profile may choose other bindings without recompiling code.

Attack/cast haste is a positive, bounded rate multiplier sampled at action start by default. Compile phases, cues, combo eligibility offsets, and handoff times through one action-time mapping; never speed up only the animation. Mid-action haste changes apply next activation unless a separately tested phase-boundary policy is selected. Live aim parameters may change next tick with continuous progress; each consumer makes that difference visible. Proficiency tracks such as Swordsmanship grant stats/unlocks; an executable skill is an Ability, not a second progression executor.

STAT-08 verifies the 37/70 melee results through actual combat and tooltips. STAT-09 verifies damage, timing, movement, and aim bindings share validation/provenance without UI-owned calculations. STAT-10 drains a reserved resource and lowers its maximum without negative values, duplicate costs, or stranded actions. Cross-module gates: AIM-01 through AIM-08 and COMBO-01 through COMBO-07.

## Profile build closure

The profile coverage maps define companion recommendation tracks and signature power sources. Automatic recommendations spend the same earned/start point budget, only on eligible affordable nodes; unused points stay visible. Manual respec switches allocation policy without reissuing inventory or signature abilities. Damage quantization never implicitly rounds mana/stamina/channel costs. The full grant-to-input-to-effect closure and opening affordability are tested by [conformance](30-Profile-Conformance-and-Runtime-Configuration.md).

## Delivery and paused-state invariants

ENG.08/UI.07 supply a real resource/formula baseline in M2 and creation/build controls in M3; ENG.23 coordinates owner-held source grants without becoming another Stats store. Every resource maximum, reservation and current value remains unchanged during a tactical pause. Stat comparison previews may evaluate pure queries but cannot apply a build, regenerate resources or refresh a grant. A permitted build/formula change still uses its declared readiness/activation transaction; a pause is not sufficient permission.

Hearthbound's expanded L10 promise includes an actual nonromantic reward-source ledger under HBW.14, not only an XP formula. Validate reachable quest claims and closure alternatives against the authoritative profile catalog. PAUSE-04/12 extend the existing stat fixtures to freeze regeneration and Dexterity-driven aim progression while preserving ordinary behavior when pause options are off.
