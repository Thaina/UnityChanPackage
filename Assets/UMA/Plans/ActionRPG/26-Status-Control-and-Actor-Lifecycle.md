# Status Effects, Action Control, and Actor Lifecycle

[Index](README.md) · [Rules](03-Definitions-Rules-and-Effects.md) · [Combat links](24-Combat-Integration-Procs-and-Combos.md)

## Missing ownership resolved

The initial plan described effect instances and actor defeat without assigning all lifecycle responsibilities. Add two capabilities: `status_effects`, owning active status/effect instances, durations, stacks, tags, periodic work, and primers; and `actors`, owning actor life state, action/control claims, and lifecycle transitions. They use Core/Rules contracts. Status projections contribute modifiers to Stats and trigger grants to CombatLinks. No other module keeps a second mutable status-duration or life-state table.

World owns generic entity existence and spatial placement. Actors owns whether a character is alive/downed/dead and allowed to act. Presentation owns its current body/rig view. These three identities remain distinct during unload, ragdoll, respawn, and avatar rebuild. Actor-owned LifeId changes on resurrection/respawn after final death; a downed revival retains that life. PersistentEntityId remains stable when the same story character returns.

## EffectDefinition and source leases

Define duration and clock, target scope, tags, stat projections, periodic operation, action restrictions, resistance/buildup, stacking group, stack/refresh rules, priority, cue bundle, dispel categories, persistence, source-loss behavior, and origin/attribution. The runtime record has EffectInstanceId, source grant ID, instigator/owner, actor LifeIds, content revision, start/end tick, next pulse tick, stack count, snapshot magnitudes, and source leases.

Definition-only template grants do not imply live instances. On application, prepare instance creation, tag/control changes, modifier projections, and trigger grants together. On removal/expiry, remove that instance's projections once. Reference-count overlapping tag/control claims: removing one stun or Wet source cannot erase another active source.

Source policies distinguish continuous equipped aura, finite debuff, released projectile, and persistent summon. An equipped aura ends on unequip. A finite poison may survive the weapon's removal using its application snapshot. Summons specify owner death/dismissal/unload behavior. The source policy is visible in runtime forms and inspected during save compatibility checks.

## Status application and timers

Check target eligibility, immunity, resistance or buildup threshold, and stacking before committing. Immunity can reject a status without rejecting damage from the same hit. The Hit/Damage result reports both decisions separately. Damage resistance is not automatically crowd-control resistance.

Supported stacking modes remain independent instances, replace stronger, refresh, capped stacks, and reject duplicate, with a required magnitude comparator/tie rule. Define whether refresh resets the next periodic pulse; default preserves the existing schedule to avoid rapid reapplication creating extra pulses. Magnitude snapshot versus dependency reevaluation is explicit. Recomputing a modifier after load does not replay its on-apply pulse.

Reference lifetime is `[startTick,endTick)`. Expiry is processed before operations at endTick; a periodic pulse exactly at endTick does not fire. Pulse intervals are positive compiled ticks; no unbounded catch-up loop. A dispel accepted before the tick's periodic batch removes the pending pulse. If a pulse already committed, later dispel cannot undo it. Clock and state snapshots expose this ordering.

Periodic damage enters the standard Combat pipeline with `origin=periodic`, source/life attribution, and its own pulse ID. Default hit-proc filters exclude it. Heal, resource regeneration, cleanse, aura entry/exit, damage-over-time, shield, invulnerability, slow, haste, fear, charm, silence, root, stun, knockdown, taunt, and elemental buildup use declared primitive families. Advanced new control behavior requires a primitive, but ordinary parameter/combination changes are content.

## Action channels and control aggregation

ActorActionArbiter manages claims for locomotion, rotation, full body, upper body, main/off hand, voice/casting, interaction, and aim. A conflict matrix defines compatibility; a bitmask alone is insufficient for paired or multi-hand actions. Ability definitions declare requested claims and phase-specific release/preemption rules. Scenes, traversal, item use, and AI orders request the same claims.

Hard control restrictions aggregate independently of voluntary claims. Example: Root blocks locomotion but permits turning/aiming; Silence blocks spell-tag activation but permits a sword; Stun blocks normal action initiation; disarm removes valid weapon-required grants. A blocked query returns all contributing causes and their sources. Designers can compose a named control profile without modifying input code.

Priority order is final death/despawn → hard control → safety/required lifecycle transition → accepted cinematic ownership at a safe boundary → explicit player actions → AI/default actions. Cinematic priority cannot silently immunize someone in an active attack. Entry validates safety/consent requirements and either waits, pauses through an authored rule, or presents a defined interruption path. Stale claim tokens cannot release a newer claim from another action.

Actions acquire all required claims and resource reservations atomically. Combo handoff prepares old-claim release and new-claim acquisition with its cost changes in one operation. On failure the existing recovery remains intact. Cancellation cleans up claims, movement constraints, aim locks, cues, reservations, and pending opportunities exactly once.

## Life state and defeat

Reference states: Spawning → Alive → Downed → Alive or Dead → Respawning/Removed. Games may disable Downed. Dying presentation is a view state; final gameplay death is a committed transition. Damage proposes resource changes and a lifecycle result in one transaction. Optional pre-defeat prevention consumes its charge and changes the result before commit. A subsequent heal cannot resurrect a Dead actor unless it is an explicit resurrection operation.

On Downed, stop ordinary actions, release uncommitted costs, invalidate combo/armed tokens, apply downed restrictions, and start a bleed-out timer if configured. Revival reserves helper/time/cost, validates range and both LifeIds at commit, restores declared resources, and removes only downed-owned restrictions. Independent poison/stun persists or clears according to policy. Interruption releases helper claims.

On Dead, finish one Defeated record per LifeId; capture cause, instigator, contributors, and encounter generation. Prevent later hits on the corpse from awarding kill credit again. A released projectile may continue using its launch snapshot; default on-hit child activations require a living actor. An authored on-death passive uses a separate explicit death-reaction capability and cannot bypass the normal restriction by pretending to be a living cast.

Loot, XP, quest credit, faction consequences, and relationship interpretation consume the same Defeated identity with their own deduplicated reward policies. Resurrection/respawn gets a new LifeId but does not automatically reset encounter reward eligibility. The Encounter owner defines that policy. Environmental kills and summoned actors have explicit attribution, so a player can receive credit for a trap without every reflected hit granting duplicate XP.

## Damage packets, healing, and shields

Support mixed-type packets with independent mitigation per component but one impact identity for on-hit scope. Track requested amount, mitigated amount, actual shield loss, actual health loss, absorbed/overkill amount, and reaction flags. Lifesteal is calculated from actual eligible loss by default; its heal is a prepared operation linked to that impact. Shield gain/loss and overheal rules identify their owning resource/effect source. Damage to breakable world objects uses a combat-target adapter with explicit damageable state, never a fake player health UI.

Temporary protection layers from Hearth Aegis, Brace, Bracing Stake and Bulwark are StatusEffects instances with finite remaining capacity; Frontier personal shields remain Stats resources. Their shared order, conversion, four-layer cap, replacement and persistence rules are specified in [30](30-Profile-Conformance-and-Runtime-Configuration.md). Runtime forms expose these fields and preview a hit through all layers. The common profile poise preset likewise resolves explicit accumulation, decay, thresholds, resistance/immunity and reaction durations; missing values cannot be supplied by undocumented callbacks.

For whole-damage mixed packets, sum nonnegative mitigated component values and round the total once using the CombatProfile rule. Allocate that integer total back to damage types by floors plus largest fractional remainders, with stable damage-type ID as the tie-breaker. Then apply type-compatible shields in declared priority/source order and allocate the remainder to health. This preserves component typing without rounding every fraction into extra damage. Continuous-resource profiles retain fractional values instead. Critical chance is evaluated once for the configured impact/attack scope with a retained roll; UI queries cannot reroll it. Store shield absorption and true overkill separately, and calculate lifesteal only from the configured actual health/shield loss.

Nonlethal incapacitation emits its own outcome and normally enters a configured downed/incapacitated mode; it is not final Defeated unless the profile explicitly maps a permanent nonlethal resolution to a separate reward policy. Quest filters can credit that outcome without pretending the target died. Final-death, nonlethal, and encounter-clear rewards each declare their own mutually compatible claim scope.

Nonlethal defeat, executions, ragdoll recovery, knockback, airborne/grounded restrictions, and crowd-control diminishing returns are profile policies. Diminishing returns track category history with decay and show their effective duration. Bosses use authored resistance/break mechanics rather than hidden universal immunity. A maximum-health clamp caused by unequip is a configured resource adjustment, not an offensive hit event.

## Runtime UI Toolkit workflow

Characters → Statuses provides templates, a stack/timer diagram, affected stats, blocked action categories, source-loss policy, and pulse preview. A control matrix previews what can move/aim/cast/use items under combinations of conditions. A lifecycle editor shows Downed/Dead/Revive transitions and their cleanup checklist generated from registered participants.

The test panel offers Apply twice, Refresh, Dispel one source, Expire at boundary, Stun during combo, Revive, Respawn, and Save checkpoint. It traces active source claims and why an action remains blocked. Player status icons expose meaningful duration/stack and reason text; hidden internal tags do not clutter the HUD.

## Persistence, limits, and acceptance

Save effect instance IDs, source leases, pulse schedules, primers, life state/LifeId, bleed-out, and persistent DR history. Rebuild projections after load without on-apply side effects. Restore control restrictions before accepting input. Exact-suspend support restores action claims through their action owners; ordinary checkpoint loading reconstructs only stable claims. Cap active instances, aura target counts, periodic work, and trigger ancestry through shared budgets, with authoring fan-out estimates.

STATUS-01: overlapping stuns/Wet sources remove independently. STATUS-02: reapplication, expiry, and dispel boundaries never duplicate pulses. STATUS-03: periodic/reflected effects preserve attribution and proc filters. STATUS-04: load rebuilds projections without reapplying damage. STATUS-05: primer selection/consumption is atomic. STATUS-06: new control/status templates work through runtime forms.

LIFE-01: lethal damage produces exactly one life transition and reward identity. LIFE-02: downed revival and final resurrection obey distinct LifeIds and costs. LIFE-03: stun/death clears claims, reservations, and combo tokens without deleting unrelated effects. LIFE-04: pre-defeat rescue prevents death in the same transaction. LIFE-05: released-projectile, on-death, and ordinary proc policies remain distinct. LIFE-06: two actions or a scene/action race cannot acquire conflicting channels. Actors and StatusEffects foundations are P1; action/lifecycle integration is mandatory P2.

## Global pause and frozen action claims

The [global pause contract](32-Optional-Real-Time-Pause-and-Surprise.md) freezes status duration, pulse deadlines, bleed-out, poise decay, protection lifetime and actor action clocks. Pause is not hard control, invulnerability, revival, a dispel or a claim cancellation. Existing costs, claims, LifeIds and finite protection remain unchanged. Expiry/pulse ordering resumes on the same next simulation tick.

A surprise hit may already down or kill its target before the coherent pause boundary; normal lifecycle/remaining-party permissions determine available orders and death UI. No auto-pause rule reverses that result. UI.09 exposes actual status/source/clock controls from M2, while M4 integrates their combat/proc/paused-lifecycle behavior. Paused controls cannot request a free release of an incompatible action claim.
