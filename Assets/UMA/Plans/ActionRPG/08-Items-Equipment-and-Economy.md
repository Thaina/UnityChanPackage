# Items, Equipment, Inventory, Economy, and Crafting

[Index](README.md) · [Stats](04-Stats-and-Progression.md) · [Characters](16-Characters-and-UMA-Integration.md)

## Purpose and boundaries

Items should support preparation, identity, and build decisions without turning every session into sorting work. This module owns item instances, containers, equipment allocation, wallet balances, vendor stock, recipe execution, and loot generation. Stats owns resulting modifiers; the character adapter owns appearance. Quest ownership/protection is expressed through explicit item policies and Narrative contracts.

Required dependencies: Core and Definitions. Equipment stat/ability grants require their respective capabilities. Crafting can operate without combat. Durability, weight, rarity tiers, and random affixes are selectable profile features.

## Definition and state model

ItemDefinition defines category/tags, stack policy, size/weight, value, allowed actions, localization, icon, world/held/equipped visuals, quality, grant bundle, ownership policy, and quest relevance. EquipmentSlotDefinition defines semantic slot, capacity, compatibility, conflicts, and visual sockets. RecipeDefinition defines ingredients, tools/station requirements, duration, output rules, skill checks, failure/refund policy, and discovery conditions.

ItemInstance has stable instance ID where uniqueness matters, definition revision, quantity, quality/affixes, durability, owner, binding flags, and provenance seed. Stackable identical commodities may aggregate by a stable stack key; unique quest state, custom names, or affixes prevent inappropriate stacking. Container state records slots or capacity, item references, reservations, and revision. Equipment is an allocation of item instances, not a second copy of inventory.

Items also owns magazine/chamber quantities and loose ammunition pools. Reload and powered-burst actions hold Items reservation handles; Combat consumes a validated shot snapshot, and UI reads that same ledger. Per-actor caps count quantities across carried stacks; moving a stack into another pocket cannot evade a cap. Shared stash/mission loot has distinct custody and capacity. Zero-mass starter supplies still obey quantity caps, overflow and depletion rules from [profile conformance](30-Profile-Conformance-and-Runtime-Configuration.md).

Wallets use integer minor units per currency. Prices specify rounding and exchange policy; do not use binary floating-point balances for purchases. Vendor stock and restock schedules use the game calendar with explicit catch-up limits.

## Equipment and source grants

Equip prepares container changes, slot conflict removals, source-grant changes, and ability availability in one transaction. Source IDs derive from the item instance and grant entry ID. Unequip removes only that source. Passive grants reconcile against actual equipped state on load, preventing duplicated bonuses.

Two-handed weapons, layered armor, race/body compatibility, and cosmetic overrides are explicit compatibility rules. Visual build failure uses an approved placeholder or keeps the prior appearance while reporting an error; it cannot silently roll back only the numerical equipment change. Publication checks required catalog coverage.

Transmog changes appearance references within compatibility limits while preserving gameplay item identity. The player preview makes this distinction clear. Respec or body changes that invalidate equipment show a proposed relocation to inventory/overflow before committing.

## Weapon actions, handling, and linked grants

Weapon definitions reference an action/moveset loadout, contact or shot profile, compatible animation set, stat parameter bindings, and optional source-owned trigger grants. Affixes and sets may grant a skill, a proc, a primer interaction, or an aim modifier through the same APIs as progression and titles. A two-handed weapon reserves both equipment slots; action-channel compatibility for dual wield, offhand casting, and reloading is validated before publication. Changing a moveset never rewrites the core ability runner.

Equip/unequip is one prepared source-grant transaction across Items, Stats, StatusEffects, Abilities, and CombatLinks as needed. At runtime it obeys the profile's combat/action restrictions. In-flight shots and committed attacks keep their weapon/offensive snapshot; changing equipment does not retroactively strengthen them. Loss of an item cancels only actions/status leases whose declared source-removal policy requires it. Proc internal cooldowns and ability cooldowns survive re-equipping the same source; new UI slots cannot reset them. [CombatLinks](24-Combat-Integration-Procs-and-Combos.md) defines stable occurrence and cooldown keys.

Item comparison shows damage assumptions and handling separately: “+20 raw melee damage with this action,” “aim settles 0.32 s sooner,” and “eligible hit: 20% chance to release Spark, 2 s internal cooldown.” Do not present conditional proc damage as guaranteed DPS. The comparison evaluates removed bonuses, replacement grants, set thresholds, and typed aim bindings using an isolated loadout snapshot. Random affix/loot results are attached to the committed reward claim so replaying a notification or reloading cannot reroll them.

ITEM-08 swaps equipment during a released projectile and verifies original damage/attribution. ITEM-09 toggles an on-hit item/title/set without resetting its internal cooldown or duplicating a grant. ITEM-10 compares damage and aim handling against the actual reference actions. Required dependencies: [stat consumers](25-Aiming-and-Stat-Driven-Handling.md), [source lifetimes](26-Status-Control-and-Actor-Lifecycle.md), and [encounter reward claims](27-Encounters-Bosses-and-World-Continuity.md).

## Loot and rewards

Loot tables support weighted entries, guaranteed bundles, conditional pools, quality/affix rolls, and bounded nested tables. Reject cycles. Named seeded streams make a reward reproducible for a saved encounter. Opening the same claimed reward twice returns its previous claim status; it never rerolls because a UI was reopened.

Reward operation IDs link quest/encounter sources to claims. Default overflow is a persistent recovery container visible in the UI; games can choose block-before-claim or drop-in-world with a recoverable location. Critical quest rewards cannot vanish because inventory is full.

Rarity communicates item properties, not a promise that every rarer item is superior. Comparison shows final relevant changes for the current build, including conditional effects and lost set bonuses. Avoid a single misleading power number as the only comparison.

## Trading and economy

Trade quote captures vendor revision, buyer state revision, item quantities, applicable reputation/title modifiers, and expiry tick. Confirm revalidates the quote and commits both wallets and inventories atomically. If standing changed, show the new quote before taking payment. Buyback retains provenance and declared limits.

Price pipeline: base value → quality/condition → market/profile modifiers → standing/title modifiers → caps → integer rounding. Prevent accidental profitable buy/sell loops through asymmetric rates and a validator that scans reciprocal conversions and recipes. Deliberate arbitrage is a named design choice with bounded stock/supply.

The economy workbench simulates representative progression, acquisition rates, crafting costs, vendor drains, and inventory load. It reports sinks/sources and outliers without claiming to predict player behavior perfectly. Balancing must include actual playtests.

## Crafting and optional systems

Craft reserves ingredients and station capacity, validates requirements, then commits consumption/output at the declared checkpoint. Interrupted timed crafting returns or consumes ingredients according to visible policy; default preparation interruption refunds reservations. Random output is rolled once at commit and saved with the operation result.

Gathering, cooking, alchemy, enchanting, repair, and upgrades are recipe/action families. Enchanting changes an item's granted sources, not a hidden permanent stat. Upgrading preserves the unique item ID when intended and records the new definition/quality state. Durability is off in the default profile; when enabled, breakage, repair, feedback, and spare-weapon recovery must all exist.

Ownership and theft use Social evidence: stealing creates a theft fact, but NPC reactions require witnesses or later discovery according to the profile. Quest items declare transfer/sell/destroy restrictions and the player's explanation. Restrictions should be narrow and reviewed rather than a blanket “quest object cannot interact” rule.

## Authoring and player workflow

Items workspace provides template creation, slot compatibility matrices, loot previews, recipe forms, vendor simulation, and a live equipped character preview. “Used by” shows quests, vendors, recipes, and grant bundles. Designers can create an item from an approved model/icon and existing effect primitives entirely in the standalone tool.

Player inventory supports search/filter, compare, favorite/lock, bulk sell where safe, clear capacity, and controller alternatives to dragging. A short confirmation is reserved for consequential loss, such as destroying a unique item. Ordinary equipping should be immediate and reversible. Recipe UI explains missing quantities, substitutes, station requirements, and expected output.

## Persistence, limits, and acceptance

Save instance identities, containers, equipment allocations, wallets, stock, claims, seeds, and active craft checkpoints. Migration maps removed definitions to approved replacements or quarantined recoverable items; it never silently deletes valuable inventory. Rebuild derived equipment modifiers from source grants.

Campaign creation and mission deployment use stable grant/custody entries defined in [29](29-Starting-Profiles-and-Campaign-Contracts.md). Individual combat inventories, shared storage, protected story tools and mission loot remain distinct containers. Extraction/debrief cannot independently grant the same item or currency. Supply caches define per-run/per-actor caps and claims. Research is a recipe/unlock operation with fixed costs and source IDs, not a second progression writer. Each profile publishes its starter kit, price/recipe assumptions, reward budget and respec costs for economic and conservation tests.

Large inventories use indexed queries and virtualized UI. Loot-table evaluation has depth and entry budgets. Proposed fixtures: 10,000 item definitions, 1,000 carried/stored instances, 200 visible vendor entries, and bulk actions under transaction limits.

ITEM-01 equips conflicting slots atomically. ITEM-02 retries a reward without duplication. ITEM-03 trades with stale quote revisions without losing currency. ITEM-04 interrupts crafting at each checkpoint. ITEM-05 reloads unique items and source grants. ITEM-06 flags a simple buy/craft/sell exploit. ITEM-07 handles full inventory and removed content recoverably. Inventory/equipment in P2; economy/crafting in P3; advanced market systems in P5 only if justified.

## Tactical costs, services and early grant integration

Items/equipment joins ENG.23 source reconciliation in M3, with UI.07, real custody, ammunition and source-removal tests. M5 adds trade/craft and paid-rest quotes; World coordinates rest/travel while Items owns the actual fee and stock transaction. UI.19 presents these services through their queries.

A tactical UseConsumable order references actual custody/item identity and spends only through the ordinary accepted action after resume. Planning reserves nothing; two orders cannot assume ownership of the same last item. While paused, inventory/equipment/title screens can inspect or compose a pending selection, but cannot use pause to bypass combat restrictions, reorder grants or refund ammunition. Vendor timers, crafting progress and quote expiry tied to gameplay clocks freeze. Resume revalidates every quote/resource/claim; UI has no second stock or ammo ledger.
