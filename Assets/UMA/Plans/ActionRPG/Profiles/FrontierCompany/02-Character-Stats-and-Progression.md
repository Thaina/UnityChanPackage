# Frontier Company — Characters, Stats, and Progression

[Overview](README.md) · [Combat](03-Combat-Skills-and-Equipment.md) · [Shared profile contracts](../../29-Starting-Profiles-and-Campaign-Contracts.md)

## Backgrounds and identity

Create an adult commander with one of four backgrounds or a redistributed 60-point attribute allocation. Initial attributes range 6–14, purchased cap 40 and effective cap 60 subject to consumer limits. Background recognition, talent specialization and equipment are separate choices. Confirming character creation grants one ship/campaign identity and one starter inventory; retrying a failed UI transaction cannot grant additional ammunition or credits.

| Background | Might M | Dexterity D | Endurance E | Technology T | Insight I | Leadership L | Recognition |
|---|---:|---:|---:|---:|---:|---:|---|
| Field Officer, default | 12 | 10 | 12 | 10 | 8 | 8 | Knows deployment procedure; no automatic crew obedience |
| Survey Specialist | 8 | 14 | 10 | 10 | 12 | 6 | Reads sensor context and route annotations |
| Systems Medic | 8 | 10 | 10 | 14 | 10 | 8 | Recognizes medical/engineering terminology |
| Union Liaison | 8 | 10 | 10 | 8 | 10 | 14 | Knows contractual and worker representations |

All start with the same carbine, pistol, field armor, shield rig, medical supply and money. Clothing/voice/contextual introductions vary, while access to the only successful mission route does not. Field Officer is the numerical test baseline. There is no passive gun-damage multiplier merely for selecting a role title.

## Attribute and resource model

| Parameter | Formula/default | Field Officer result |
|---|---|---:|
| Health maximum | 80 + 6E | 152 |
| Shield maximum | 40 + 4T | 80 |
| Stamina maximum | 60 + 3E | 96 |
| Focus maximum | 40 + 4I | 72 |
| Carbine raw kinetic per bullet | 12 + 0.6D | 18 |
| Melee raw | 18 + 1.5M | 36 |
| Technology power coefficient input | T, sampled at activation commit | 10 |
| Aim settle / maximum sway | Shared Dexterity preset | 0.80 s / 1.071429° |
| Recoil recovery time | clamp(0.55/(1 + D/40), 0.20, 0.55) s | 0.44 s |
| Equipment mass allowance | 18 + M mass units | 30 |

Might affects melee and load carriage; Dexterity affects real handling and gun damage; Endurance affects health/stamina; Technology affects power/shield capacity; Insight affects focus and evidence interpretation; Leadership opens negotiation/tactical communication variants. Leadership never directly overrides another adult's refusal or increases romance attraction. AI reaction delay is a difficulty/personality parameter, not a player stat that secretly makes enemies blind.

Resources are continuous for this profile, including health and shields, to support typed shield-conversion budgets; UI rounds only display values. Combat logs can expose one decimal place. Stamina regenerates 20/s after 1.5 s without spending while grounded and not sprinting; Focus regenerates 8/s after 3 s without a power commit. Shield regenerates 16/s after 4 s without eligible damage, unless disrupted. Health needs treatment, an authorized checkpoint restoration or safe ship medical care.

## Shield and damage allocation

Use the shared mitigation order first. Armor mitigates kinetic damage, and typed resistance mitigates energy components; then the shield layer converts incoming eligible damage budget into shield resource loss. Field shields have kinetic conversion 1.0 and EMP conversion 1.5. Fire conversion is 1.0. No silent damage immunity is inferred from a shield being present. Shield disruption suppresses recharge, not all attacks.

Example: an unresisted 40-EMP-budget pulse facing 80 shield removes 60 shield and no health. Facing 20 shield, it consumes 20/1.5 = 13.333333 of the incoming budget; 26.666667 remains for health. Thus 20 shield loss plus 26.666667 health loss does not mean 46.666667 incoming damage was created: the conservation equation is `shieldLoss/1.5 + healthLoss = 40`. UI and proc filters record actual resource losses and consumed budget separately. Other profile pipelines may use whole-damage allocation; this profile explicitly chooses the continuous variant.

Against armor 20 with no shield, the default carbine does 18×100/120 = 15 health per ordinary hit. A head weak point is ×1.5, yielding 22.5. Random critical hits are disabled for ordinary firearms; weak-point success depends on the actual shot. Powers can have their own explicit crit rule but the starter set does not. Cover and armor remain separate; a body outside cover is not protected because the UI icon is lit.

## Level progression and budgets

Level cap 25. XP to advance from level L is `150 + 75(L−1)`; cumulative threshold is `150(L−1) + 37.5(L−1)(L−2)`. Thresholds: L2 150, L3 375, L4 675, L5 1,050, L10 4,050, L25 24,300. Begin with 2 talent points; each gained level gives 2 attribute points and 1 talent point. Normal cap totals: 108 allocated attribute points and 26 talent points. Research does not secretly award a second level currency.

Opening XP budget is 750: restore initial dock safety 150, establish the evacuation/relay route 225, resolve the relay controller 150, complete extraction/debrief 225. The first two milestones total 375, reaching L3 before the controller and affording the optional four-point Assault chain. Combat and negotiated/technical resolutions draw from the same milestone pool. Optional evidence collection changes options and an explicit commendation, not repeatable scanning XP. Reopening logs or cycling party members never grants additional level rewards.

Crew members share the campaign level/XP track, with their own attribute templates, talents, resources and gear. Inactive companions receive earned level grants exactly once so roster experimentation is viable. Mission contribution affects acknowledgement and personal memories, not an extra XP multiplier that rewards intentionally underperforming allies.

## Role tracks

Each node has one rank; each track totals 12 points. Basic Shoot, Reload, Cover, Dodge, Interact, Squad Order and Melee Jab are universal. Starting active skills are Shield Pulse and Concussive Strike, independent of the two talent points. The commander has four equipped active-power slots plus weapon/movement actions. Companion rosters expose two active powers each in the opening.

| Track / node | Cost | Level; prerequisite | Grant |
|---|---:|---|---|
| Assault: Controlled Burst | 1 | L1 | Burst firing option; recoil impulse ×0.90, no free bullets |
| Assault: Breach Sweep | 1 | L2; Controlled Burst | Second melee chain action |
| Assault: Anchor Break | 2 | L3; Breach Sweep | Third chain action with a vulnerability requirement |
| Assault: Mobile Guard | 2 | L4; Controlled Burst | Shield Pulse remains usable during validated walk/aim channels |
| Assault: Counterdrive | 3 | L6; Mobile Guard | Timed defensive counter after a blocked melee hit |
| Assault: Point of Entry | 3 | L8; Anchor Break + Counterdrive | One explicit squad opening bonus after a confirmed breach, 8 s group ICD |
| Systems: Ion Tag | 1 | L1 | Single-use Ionized primer power |
| Systems: Arc Detonator | 1 | L2; Ion Tag | Power that consumes Ionized for a bounded blast |
| Systems: Remote Brace | 2 | L3; Arc Detonator | Deployable prepared cover/shield emitter with lifetime and placement checks |
| Systems: Efficient Loop | 2 | L4; Ion Tag | Focus regen delay reduced from 3 to 2 s |
| Systems: Relay Step | 3 | L6; Remote Brace | Short collision-constrained dash, never a teleport through doors |
| Systems: Coordinated Surge | 3 | L8; Relay Step + Efficient Loop | Squad detonation support with one shared primer-consumption transaction |
| Recon: Settled Sight | 1 | L1 | Maximum sway ×0.85 through a real handling modifier |
| Recon: Thermal Marker | 1 | L2; Settled Sight | Observed-target primer, not wall-hack vision |
| Recon: Quiet Approach | 2 | L3; Thermal Marker | Crouched noise ×0.70; detection still uses line of sight |
| Recon: Field Triage | 2 | L4; Settled Sight | Medgel heal +20; revive rules unchanged |
| Recon: Disabling Shot | 3 | L6; Quiet Approach | Charged weak-point shot and explicit stagger effect |
| Recon: Shared Picture | 3 | L8; Disabling Shot + Field Triage | Share observed threat positions with squad for 4 s; uncertainty persists |

All three cost 36 versus 26 normal points. A complete track costs 12 and fits a hybrid at higher levels. The opening reaches L4 with five total talent points: a player can complete the four-point Assault action chain and buy one node elsewhere, or build a technical combination instead. Diagnostic fixtures can grant other abilities but must label that source.

## Research, equipment and respec

Research is a deterministic recipe/unlock system using recovered components and known evidence. It unlocks loadout variants—capacitor behavior, weapon attachment, deployable type—rather than random percentage rolls on a premium currency. Each research project has an operation ID, prerequisites, cost, result and cancellation point. Recovering a unique schematic twice does not duplicate its reward. Research effects use the same grants/modifier registry as talents.

At the ship hub, respec is free through L5 and costs 150 credits afterward. Confirming the preview removes dependent nodes, relocates invalid loadout entries, reconciles resources and retains mission/background/romance facts. Gear changes before deployment are normal; changing a gun in combat requires a legal swap action and cannot refill its magazine. Weapon mass above allowance blocks deployment with a proposed correction rather than making the character unexpectedly unable to walk.

Story / Standard / Veteran hostile-damage multipliers are 0.70/1.00/1.25; enemy HP/shields and reward budgets remain fixed. Active suppression commitments are capped 2/3/4 and require readable telegraphs; melee commitments cap 1/2/2. Enemy reaction/perception parameters remain explicit, with a minimum 0.25 s reaction delay for newly perceived player attacks in the baseline fixture. Assistance options change player aim/timing through named parameters and do not alter narrative outcomes or XP.

## Runtime and player explanations

The character screen separates **Attributes**, **Combat handling**, **Powers**, **Role tracks**, **Research**, **Equipment** and **Crew**. Selecting a stat shows affected actions and limitations: an aim buff changes the shot solver; Leadership can secure a hearing but cannot manufacture evidence. The authoring preview compares a low-Dexterity and high-Dexterity carbine with identical input/seed and displays shield loss, health loss and conserved incoming budget for each shot/power.

Validation checks point totals/caps, role prerequisites, mandatory mission access, ammunition custody, resource conversion, declared claim compatibility, and no duplicate level grants on deployment/roster changes. These are shared framework rules applied to `fc.*` data, not a separate Frontier-only character system.
