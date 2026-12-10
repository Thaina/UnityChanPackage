# Wildsong — Profile Overview

[Profile library](../README.md) · [Shared framework](../../00-General-Plan.md)

**Profile:** `profile.wildsong`. **Content:** `ws.*`. **Theme:** curiosity, reciprocity and finding a place without making it stop changing. A systemic fairytale action RPG built around expressive movement, understandable materials, reactive villages and relationships developed through shared work and small adventures.

The adult player is a newly appointed waylistener, traveling between communities to renew routes and interpret the seasonal signals that make them safe. In Aster Vale, the morning bell has stopped ringing and a mist lies over the low roads. People blame a mischievous grove presence, but the valley's wind channels were recently redirected to protect one orchard at the expense of a mill and wetland. The player learns the landscape's rules and helps decide how the valley should share them.

## Document map

| Plan | Coverage |
|---|---|
| [Lore, world, campaign](01-Lore-World-and-Campaign.md) | Place-bound magic, village factions, seasonal routes and campaign regions |
| [Character, stats, progression](02-Character-Stats-and-Progression.md) | Starting backgrounds, attributes, tools, resources, milestone XP and paths |
| [Combat, tools, materials](03-Combat-Skills-and-Equipment.md) | Timed actions, ranged handling, wind/heat/water interactions and bounded manipulation |
| [Quests, companions, romance](04-Quests-Companions-and-Romance.md) | Multiple solutions, Lark/Neri, shared activities and persistent village consequences |
| [UI and runtime authoring](05-UI-Layouts-and-Runtime-Authoring.md) | Quiet HUD, tool wheel, map/notebook, material explanations and profile forms |
| [Slice and validation](06-Opening-Slice-Content-and-Validation.md) | Valley blockout, traversal fixtures, required content and WS release gates |
| [Runtime configuration coverage](07-Runtime-Configuration-and-Coverage.md) | Every feature mapped to its owner, runtime form, complete defaults and proof obligations |

## Core profile choices

Combat combines a light staff chain, gliding/repositioning, aimed seed tools and environmental opportunities. Strength-like Might increases actual staff damage; Dexterity improves real aim; Attunement fuels magical tools. A clever solution can disable a hazard, open a route or resolve an encounter without pretending every problem is a combat kill. The player may travel alone or with one companion; optional companionship cannot be the sole way through a critical route.

| Configuration | Default |
|---|---|
| Required baseline | Shared core/Actors/rules/Stats/status/ability/combat/aim/links/World/Encounters/AI/Narrative/evidence/Relationships/Items/Titles/persistence/UI/presentation |
| Required profile providers | Prepared climb links, bounded glider, material exposure/reactions, small-object manipulation and tool targeting |
| Tools | Permanent story-granted toolbelt, separate from three equipped optional active skills |
| Progression | Exploration/quest milestone XP, horizontal utility paths, no repeat-scan or kill-grind requirement |
| Survival | Stamina/resonance and readable local hazards; hunger, thirst and weapon durability off |
| Failure | Checkpoint rollback for defeat; explicit local fall recovery where supported; no infinite air-recovery exploit |
| Optional, off initially | Freeform construction, simulated households/farming, mounts, vehicles, unrestricted free climbing, co-op |

Critical preset IDs include `ws.profile.combat.standard`, `ws.profile.aim.seed_sling`, `ws.profile.traversal.vale`, `ws.profile.materials.vale`, `ws.profile.progression.paths`, `ws.profile.ui.notebook`, and `ws.profile.failure.recovery`. Missing traversal/material providers block publishing this profile; they are not silently replaced by editor-only setup. Required capabilities are optional to other games, but mandatory to claim Wildsong is playable.

## Scope ladder

**Opening slice:** 90–150 minutes, one 800×800 m valley cluster, village/mill/meadow/grove routes, Lark available as optional companion, Neri as an important resident, staff and seed sling, three required story tools, Wet/heat/wind/weight interactions, a guardian encounter with nonlethal/technical alternatives, and an early friendship/interest beat. It reaches level 4 through a 360-XP milestone budget.

**Expanded starter pack:** levels 1–8, a second seasonal route, Neri companion recruitment, full friendship/romance paths for Lark and Neri, two continuing scenes each, all talent-path definitions and varied material puzzles. This proves systemic freedom at bounded scale without requiring general construction physics.

**Campaign direction:** four chapters through six regional clusters, level cap 20, competing route/land-use agreements and a finale about renewing the valley's seasonal network. General construction is a separately funded capability with the main BUILD gates; no required campaign solution assumes it before that capability is delivered and the content variant explicitly declares it.

Wildsong succeeds when players can predict a material interaction, improvise a useful route, recover from a mistake without losing the meaning of their choice, and remember a companion's independent goal. Readable physical affordances, stable saves and low-friction tools matter more than the number of things that can explode.

## Optional pause support

Wildsong includes [shared real time with pause and surprise auto-pause](../../32-Optional-Real-Time-Pause-and-Surprise.md). Defaults: **Manual tactical pause Off, surprise auto-pause Off, tool-menu pause On**. Each is independently configurable through runtime UI Toolkit. Selecting Action turns all three off; no main route or reward requires pause. These are supported options even when switched off, with the same underlying combat and save rules. Implementation remains deferred to the separate future project.
