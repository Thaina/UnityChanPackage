# Encounters, Bosses, Travel, and World Continuity

[Index](README.md) · [AI](09-AI-Companions-and-Factions.md) · [World](12-World-Exploration-and-Construction.md) · [Lifecycle](26-Status-Control-and-Actor-Lifecycle.md)

## Responsibilities and definitions

The `encounters` capability owns encounter run/generation, participant roles, wave/phase progression, pressure reservations, leash/reset state, objective integration, and encounter reward eligibility. World owns spawning/location; Actors owns life; AI owns decisions; Narrative owns story interpretation. Encounter state is not reconstructed solely by counting currently loaded GameObjects.

EncounterDefinition contains spawn/activation conditions, region/arena, participant templates, roles, faction/level/ability profiles, difficulty budget, goals, waves, boss phases, hazards, failure/success conditions, retreat/leash, persistence, respawn/rest policy, reward table/claim policy, and narrative-safe alternatives. Spawn records bind stable placement IDs to encounter generation and actor LifeIds.

Define a shared actor-build pipeline: archetype → profile → level/progression grants → equipment → stat resolution → action/trigger grants → status/control defaults → AI/party settings → animation/aim/hit-zone compatibility. Compile a resolved loadout before spawning. A monster with a proc that references a missing skill or a gun without an aim profile is a publish error.

## Boss and encounter composition

BossPhaseDefinition declares entry predicate, transition priority, transition action, allowed ability set, movement/camera constraints, targetable hit zones, armor/shield/break policy, adds/hazards, telegraphs, and exit/reset behavior. Health thresholds, stagger breaks, arena objectives, time, and player actions may trigger transitions. Simultaneous thresholds resolve by priority with a recorded selected edge; never run two phase entrances unintentionally.

Transition invulnerability, phase locks, and cinematic movement are visible authored policies with cues. A finishing hit, active projectile, DoT, or proc arriving during transition follows the selected defense policy. Phase changes cannot silently reset global cooldowns, duplicate loot, or bypass control cleanup. Multi-part bosses share an actor/encounter identity and declared part states; a broken weak point is not automatically a second kill reward.

Use pressure budgets for simultaneous melee commitments, ranged suppression, elite actions, and disruptive crowd control. AI reserves opportunities but still validates normal ability costs and target conditions. Telegraph design tests color-independent readability, offscreen threats, camera occlusion, audio masking, and recovery opportunities. Enemy variation should challenge timing, target priorities, positioning, and builds; it must not reduce to more health.

Example slice boss: a bridge guardian with a readable sweeping attack, armored front, a breakable conductor, and a recovery window that permits the player's Crescent → Rising → Storm Finish chain. Wet from the environment is a reusable damage condition. A separate single-use Conductive primer from the companion enables an explicitly configured detonation; the fixture states whether that blast also benefits from Wet so the bonus is not applied twice accidentally. Triggered skills obey the same recursion/status contracts as ordinary enemies. Difficulty may adjust pressure, recovery windows, and assistance within a named profile; author preview shows the differences.

## Aggro, leashing, failure, and reset

Leash policy declares distance/time thresholds, return path, pursuit exceptions, and player feedback. Reset is an explicit transaction/process: stop new encounter intents, invalidate active combo/scene claims as declared, resolve or cancel outgoing hazards/projectiles by ownership policy, restore participant/world state from the encounter template/checkpoint, and update generation/reward policy. Partial unload must not count as victory.

Player defeat chooses retry checkpoint, revive at safe anchor, lose configured currency/items, or authored fail-forward outcome. Record deductions/recovery containers and companion custody atomically. A failed retry cannot subtract currency twice. Persistent quest/faction consequences are restored or retained according to the chosen death model; the author cannot mix checkpoint rollback with retained side rewards accidentally.

Respawn policies include never, rest, calendar interval, region revisit, and explicit quest event. Distinguish reusable spawn definitions from each spawned life. Reward eligibility declares once-per-campaign, once-per-encounter-generation, or repeatable with limits. Reloading or repeatedly resurrecting the same encounter does not create a new eligible generation.

Large resets use a persisted Resetting state and bounded prepared batches, with gameplay admission restricted for affected participants until finalization. Save readiness either captures the certified process state or waits; partially reset state is never exposed as a completed encounter. Spawn/load failure retains the prior checkpoint and retryable reset operation ID. Reset does not issue ordinary kill/loot notifications for actors it removes.

## Rest, wait, fast travel, and long-time changes

These are authored actions with eligibility, cost, destinations, interruption, companion handling, time advancement, and save policy. Default travel/rest rejects active hostile engagement, dangerous periodic damage, unresolved forced scene, and occupied action channels; it cannot become a free dodge, heal, or proc reroll. Optional escape/travel spells explicitly use the ability lifecycle.

Time advancement uses a bounded catch-up planner: expire relevant effects by policy, advance schedules and crafting/vendor deadlines, evaluate deferred quest/relationship consequences, then commit a coherent new calendar/world state. Do not simulate every skipped frame, skip important deadlines, or trigger all scene presentations simultaneously. Interactive scenes become queued opportunities with priorities; missed windows select authored fallbacks.

Calendar skip adds an explicit calendar offset; it does not pretend thousands of combat ticks executed. Simulation-timed effects/cooldowns therefore require an explicit rest treatment: preserve remaining time, remove/restore by the authorized rest operation, or convert elapsed calendar time through a declared rule. The reference safe-rest template restores configured health/mana/stamina, clears short beneficial buffs, and resets selected ordinary ability cooldowns at commit; harmful statuses block rest unless the location explicitly cures them. Waiting alone does not restore resources or reset cooldowns. Proc-attempt/loot ledgers are retained, and every changed status/cooldown appears in preflight. Large catch-up plans stage resumable bounded work and commit a consistent new calendar boundary; they cannot partially award a quest while failing the travel cost.

Fast travel validates destination availability and safe arrival, loads required region/content, transfers party identities/custody, and commits once. On load failure, keep the prior safe world state and return any reserved uncommitted cost. Discovery/fast-travel unlocks, fog-of-war and spatial map pins belong to World exploration state. Narrative owns codex unlock entries, journal/evidence records and theory notes; Social owns who learned their contents. Cross-references use stable campaign identities. These states survive save/load independently of scene residency without duplicate evidence owners.

## Traversal and environment integration

Swimming/drowning, falls, climbing exhaustion, mounts, movable platforms, and environmental hazards resolve through the same damage/lifecycle contracts with origin attribution. A water volume cannot decrement health directly behind Combat's back. Party traversal uses supported navigation/traversal capabilities and declared regroup/fallback anchors; teleport catch-up is a visible profile rule with combat restrictions, not a pathfinding failure hidden by arbitrary movement.

Interaction targeting ranks eligible actions by authored priority, focus, reach, line of sight, actor state, and accessibility preferences. Stealth takedowns, executions, harvesting, lockpicking, and dialogue entry reserve participants/channels and validate again before commit. All release claims on interruption. Optional minigames are UI/action adapters with typed success/failure outcomes, not separate reward writers.

## Runtime authoring and test UX

World → Encounters offers a wave/phase list, participant roles, arena/hazard preview, pressure timeline, resolved-loadout inspector, and one-click fixtures for low health, broken weak point, missing companion, target outside leash, and save/retry. A phase graph is optional. “Why isn't the boss using this skill?” links to the same ability eligibility, pressure reservation, and control-state explanation as ordinary actors.

World → Travel & Rest exposes preconditions, clock policies, party transfer, calendar catch-up, and failure recovery. An “advance 8 hours” preview lists exact changed deadlines, stock, statuses, and narrative opportunities before execution. The player sees travel availability/reason and predictable loading/retry choices.

## Persistence, performance, acceptance

Persist run/generation, participant LifeIds, phase, spawn tombstones, reward claims, reset state, discovered locations, and scheduled deadlines. Suspend loads either restore the certified encounter snapshot or use the last stable checkpoint; never infer a reset by missing a view. Encounter orchestration and boss phases use the shared AI/World budgets, with explicit per-tick spawn and hazard limits.

ENCOUNTER-01: assembled actor loadouts validate all ability/stat/aim/presentation dependencies. ENCOUNTER-02: simultaneous phase triggers enter one deterministic phase and retain cooldown/reward invariants. ENCOUNTER-03: reset/unload/reload cannot duplicate actors or rewards. ENCOUNTER-04: defeat/retry applies loss and recovery exactly once. ENCOUNTER-05: rest/travel cannot bypass combat, DoT, or action claims. ENCOUNTER-06: time skip advances due systems once and surfaces story opportunities coherently. ENCOUNTER-07: pressure/telegraphs make player timing and different builds useful in playtests. ENCOUNTER-08: environmental/party traversal and interaction cancellation share the same lifecycle. P2 includes one representative encounter/boss, retry, and travel/rest proof; P3 connects campaign consequences; P4 expands scale and polish.

## Pause episodes, rest authority and encounter fairness

CombatEpisodeId tracks the party's current hostile participation and surprise rearm; it is separate from this module's EncounterRunId/generation and reward scope. [Plan 32](32-Optional-Real-Time-Pause-and-Surprise.md) pauses encounter phases, pressure, waves and disengagement clocks without resetting either identity. One additional attacker or an unloaded view cannot repeatedly auto-pause the same fight. An observable warning needs real future simulation time before impact to advertise pre-impact pause.

World coordinates rest/travel over owner readiness and prepared operations; Encounters supplies restrictions, and Items owns fees. Frozen combat is still combat and cannot approve rest, respawn or a save-normalizing reset. G4's HBW.02 arena baseline must provide real interaction/material/rest services before the full M5 settlement. Test guardian telegraphs, simultaneous impacts, pending procs, defeat and retry with optional pause enabled and disabled.
