# Frontier Company — Profile Overview

[Profile library](../README.md) · [Shared framework](../../00-General-Plan.md)

**Profile:** `profile.frontier_company`. **Content:** `fc.*`. **Theme:** chosen loyalty under contractual pressure. A science-fiction squad action RPG about an independent rescue/security company operating between stations that cannot depend on a distant central authority. Shooting, power combinations, crew competence and conversations after missions carry equal narrative weight.

The player is an adult newly confirmed field commander of the *Common Ground*, a small tender whose crew owns shares in the ship. A relay failure cuts power to Meridian Reach during an evacuation. The contracted cargo is a replacement communications core; its transport capacity could instead carry people or medical supplies. The opening teaches the company to do its job while exposing who wrote the job's priorities.

## Document map

| Plan | Coverage |
|---|---|
| [Lore, world, campaign](01-Lore-World-and-Campaign.md) | Frontier institutions, station geography, technology limits and four campaign movements |
| [Characters, stats, progression](02-Character-Stats-and-Progression.md) | Roles/backgrounds, stats, shield math, leveling and specialization nodes |
| [Combat, powers, equipment](03-Combat-Skills-and-Equipment.md) | Guns, cover, thermal/EMP combinations, tactical commands and loadouts |
| [Missions, crew, romance](04-Quests-Companions-and-Romance.md) | Deployment/debrief states, evacuation branches, loyalty and continuing relationships |
| [UI and runtime authoring](05-UI-Layouts-and-Runtime-Authoring.md) | Aiming HUD, tactical orders, crew/deployment screens and input contexts |
| [Slice and validation](06-Opening-Slice-Content-and-Validation.md) | Ship/station blockout, content scope, mission budgets and FC gates |
| [Runtime configuration coverage](07-Runtime-Configuration-and-Coverage.md) | Every feature mapped to its owner, runtime form, complete defaults and proof obligations |

## Profile decisions

Two active squadmates accompany the player; Juno and Ishan form the opening squad, with Ro recruitable in the expanded pack. Players command companions but do not directly possess them in the initial profile. AI uses real perception, resource limits and the same aim/action rules. Optional tactical pause freezes simulation for planning, never creates perfect input grades, and revalidates orders on resume; all commands remain available through live-order UI when pause is disabled.

The company deploys from a playable ship hub into bounded mission regions. There is no spaceflight simulator, procedural galaxy economy or mandatory online service. Crew scenes, equipment preparation, mission history and research happen aboard the ship through ordinary game screens and interactions. Contract choices produce persistent allies, shortages, evidence and dialogue, not a hidden universal good/evil score.

| Configuration | Default |
|---|---|
| Required baseline | Shared core/rules/Actors/Stats/status/ability/combat/aim/link/encounter/world/AI/party/narrative/evidence/relationship/item/title/content/persistence/UI/presentation capabilities |
| Required profile extensions | Prepared-cover adapter; typed shield conversion; mission deployment/extraction/custody; squad command presentation |
| Player model | One controlled commander, two AI companions, individual resources and ammunition |
| Progression | Classless attributes plus three role tracks; background and specialization are separate |
| UI | Truthful reticle, compact resources, two squad cards, contextual cover and tactical orders |
| Failure | Downed player/squad recovery; team defeat restores complete mission checkpoint; fail-forward mission extraction where authored |
| Optional, off | Co-op, ship piloting, base-building, real-money purchases, online accounts, global procedural mission generator |

Key preset references are `fc.profile.combat.standard`, `fc.profile.aim.service_carbine`, `fc.profile.shields.field`, `fc.profile.progression.company`, `fc.profile.mission.meridian`, `fc.profile.ui.command`, and `fc.profile.failure.squad_checkpoint`. Content publication must resolve the actual contract/codec/adapter for every capability; listing an extension here does not claim it exists in the current checkout.

## Scope ladder and quality target

The opening slice targets 90–150 minutes: a small ship hub, one station mission with three approaches, two active companions, a three-step melee chain, meaningful gun/aim handling, two coordinated power combinations, one boss/controller encounter and a debrief with early interest/friendship branches. The slice reaches approximately level 4 under its once-only XP budget.

The expanded starter pack covers levels 1–10, Ro recruitment, two additional missions, loyalty conflicts, full Juno and Ishan romance/friendship arcs, two continuing scenes per commitment and research/loadout choices. The proposed full campaign has a level cap of 25 and four movements across five mission clusters; it requires separate production staffing and is not included in the framework schedule by implication.

The profile succeeds when a player can read incoming pressure, position the squad, choose a useful primer/detonator combination, and understand why a crew member supported or opposed the mission outcome. Performance, save reliability, controller usability, readable combat and narrative follow-through are release gates. Merely offering a gun, a pause wheel and many dialogue lines does not satisfy them.

## Optional pause support

Frontier Company includes [shared real time with pause and surprise auto-pause](../../32-Optional-Real-Time-Pause-and-Surprise.md). Defaults: **Manual tactical pause On, surprise auto-pause Off, command-menu pause On**. Each is independently configurable through runtime UI Toolkit. Selecting Action turns all three off; no main route or reward requires pause. These are supported options even when switched off, with the same underlying combat and save rules. Implementation remains deferred to the separate future project.
