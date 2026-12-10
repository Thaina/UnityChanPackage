# Hearthbound — Profile Overview

[Profile library](../README.md) · [Shared framework](../../00-General-Plan.md)

**Profile:** `profile.hearthbound`. **Content:** `hb.*`. **Theme:** belonging, promises, and the cost of protecting a place. A grounded fantasy action RPG with unsettling folklore, warmth between hard choices, deliberate swordplay, practical magic, and relationships that continue after the adventure returns home.

The player is an adult returning wayfarer licensed to inspect roads and ward-stones after a distant civil conflict. Bellwether, a market town around an old river crossing, offers lodging in exchange for investigating a failing bridge. The bridge is not the whole problem: old protective agreements were altered to finance reconstruction, and something in the river remembers the original terms. The player decides whose needs count when a promise can no longer be kept literally.

## Document map

| Document | Decisions and content |
|---|---|
| [Lore, world, campaign](01-Lore-World-and-Campaign.md) | History, magic, factions, regional map, tone, campaign acts |
| [Character, stats, progression](02-Character-Stats-and-Progression.md) | Backgrounds, attributes, formulas, resources, XP and 18 talent nodes |
| [Combat, skills, equipment](03-Combat-Skills-and-Equipment.md) | Action timings, full combo, spells, hit links, enemies, recipes and equipment |
| [Quests, companions, romance](04-Quests-Companions-and-Romance.md) | Opening quest branches, evidence, Mara/Ilyan, affection and later consequences |
| [UI and runtime authoring](05-UI-Layouts-and-Runtime-Authoring.md) | HUD, journal, character/build screens, layouts, input and editor-closed workflow |
| [Slice and validation](06-Opening-Slice-Content-and-Validation.md) | World blockout, opening pacing, content inventory, checkpoints and HB tests |
| [Runtime configuration coverage](07-Runtime-Configuration-and-Coverage.md) | Every feature mapped to its owner, runtime form, complete defaults and proof obligations |

## Playable identity

Fight by reading a threat, committing to a short action, recognizing a hit, then choosing a timed follow-up or a defensive exit. Strength increases actual melee damage; Dexterity improves bow handling. Magic emphasizes preparation and useful environmental interactions. Investigation presents observations and conflicting explanations; it does not reduce the entire mystery to glowing footprints. Returning to town changes conversations, trade access, work routines, and opportunities to spend time with companions.

One active companion accompanies the player; recruited inactive companions stay at authored lodgings and retain progression. All campaign-critical outcomes support a companion-absent route. Mara is available during the opening; Ilyan enters the expanded starter pack. The profile offers classless progression, one equipped title, four equipped active skills, two quick consumables, and separate universally available movement/defense actions. Equipped weapon movesets do not consume the four spell/utility slots.

## Configuration package

| Selection | Default |
|---|---|
| Required capabilities | Core/rules/content/persistence, Actors, Stats, StatusEffects, Abilities, Combat/Aiming, CombatLinks, World, Encounters, AI/party/social, Narrative/evidence, Relationships, Titles, Items/economy, presentation, runtime authoring/player UI |
| Character provider | Prepared humanoid provider; optional UMA adapter with separate Examples/Tests companions |
| Traversal | Walk/sprint/jump and prepared vault/climb links; no free-climb or glider requirement |
| Combat pipeline | Shared whole-damage pipeline; physical armor and elemental resistance; no player regenerating shield |
| Save/death | Natural safe checkpoints and explicit manual requests; player final defeat restores complete checkpoint; companion downed recovery |
| Rest | Safe inn/camp restores health/mana/stamina, clears short beneficial buffs and ordinary cooldowns; dangerous statuses block unless cured |
| Optional, off initially | Construction, housing simulation, survival hunger, item durability, co-op, unrestricted runtime art import |

Namespace the actual preset references: `hb.profile.combat.standard`, `hb.profile.aim.bow`, `hb.profile.progression.classless`, `hb.profile.ui.field`, `hb.profile.world.bellwether`, `hb.profile.relationships.community`, and `hb.profile.failure.checkpoint`. These are planned content IDs; publication must resolve every referenced definition and prepared asset before accepting a build.

## Scope and quality ladder

The [phased implementation plan](../../31-Phased-Implementation-Plan.md) schedules the core engine before this profile. Its [Hearthbound delivery backlog](../../Implementation/02-Hearthbound-Delivery-Backlog.md) assigns world, action, quest, companion, UI and production work to milestones; the [qualification plan](../../Implementation/03-Validation-and-Release-Evidence.md) defines evidence for opening and expanded releases separately.

**Opening slice:** 120–180 minutes of first-play content, one town/wilderness/bridge/interior cluster, Mara, three resolution routes, three enemy roles plus a guardian, a three-step melee chain, charged/armed lightning, a bow, one consequential title, and an early friendship/interest fork. These are authored content targets, not a promised playtime for every player.

**Expanded starter pack:** levels 1–10, Ilyan recruitment, one full companion loyalty mission each, courtship and commitment paths, two post-commitment beats per romance, a second regional problem and a working respec/economy loop. This pack proves the reusable campaign features; it does not require producing the entire proposed campaign.

**Campaign direction:** four acts, level cap 30, five regional clusters and six major promise disputes. Campaign production needs separate writing, cinematics, encounter, environment, voice, localization, QA, and platform budgets. Every apparent branching choice gets a defined observable consequence and a fallback; do not multiply every scene into an unbounded Cartesian product.

Hearthbound succeeds when players deliberately use timing and preparation, recall an NPC's motive, and understand one way their choice changed Bellwether. Use the shared performance/accessibility gates and the concrete HB acceptance suite before calling the profile production-ready. Feature completeness alone is insufficient.

## Optional pause support

Hearthbound includes [shared real time with pause and surprise auto-pause](../../32-Optional-Real-Time-Pause-and-Surprise.md). Defaults: **Manual tactical pause Off, surprise auto-pause Off, command-menu pause On**. Each is independently configurable through runtime UI Toolkit. Selecting Action turns all three off; no main route or reward requires pause. These are supported options even when switched off, with the same underlying combat and save rules. Implementation remains deferred to the separate future project.
