# Hearthbound — UI Layouts and Runtime Authoring

[Overview](README.md) · [Shared player UI](../../14-Player-UI-and-Accessibility.md) · [Shared authoring](../../13-Runtime-Authoring-UI.md)

## Visual language and layout rules

Use charcoal/slate surfaces, warm ivory text and restrained amber emphasis; condition, threat and selection also use shapes/text. Proposed tokens: background `#171C22`, raised surface `#252D35`, primary text `#F2EBDD`, muted text `#BEC3C5`, focus `#FFD878`, danger `#F28B82`. Validate actual combinations and gameplay backdrops; decorative texture never sits directly behind essential text. Body text reference size is 20 logical pixels, headings 28–36, labels at least 18; support 200% text with reflow.

The reference canvas is 1920×1080, with a default 48-pixel logical safe inset subject to platform safe-area overrides. Use flexible rows/columns and content-driven sizing. At narrow or large-text layouts, side-by-side panes become tabs or stacked sections; no clipped half-width dialogue. The world view remains readable at 16:9 and ultrawide without spreading important controls to unreachable extremes.

## Field HUD

```text
┌───────────────────────────────────────────────────────────────────┐
│ Landmark compass / known route              One tracked objective │
│                                                                   │
│                   Target name / defense tell                      │
│                      aim or lock indicator                        │
│                                                                   │
│                   Context action / alternatives                   │
│                                                                   │
│ Health / stamina / mana     Optional timing cue    Skills / items  │
│ Companion state + order                             Active title  │
└───────────────────────────────────────────────────────────────────┘
```

Resources anchor bottom-left in an approximately 320×120 reference region; skill/consumable controls bottom-right occupy up to 360×120. The lower center reserves subtitle space above action prompts; combo feedback cannot overlap subtitles. Objectives occupy at most two lines plus a details action in the upper-right; completed updates coalesce instead of covering combat. Compass fades outside navigation use; map markers reflect discovery and player guidance settings.

The HUD shows current/reserved resources, cooldowns, armed readiness and unavailable reasons separately. Optional combo teaching mode shows valid/perfect windows and an accepted-input token; normal mode uses short timing/grade cues from Abilities. Bow reticle uses actual sway, spread and obstruction from AimPresentationFrame. Turning it off cannot improve accuracy. A title icon opens its currently active effects and recognition conditions, not a developer ID dump.

## UI Toolkit structure and binding contract

```text
[VisualElement] name="hearthboundRoot" class="profile-hearthbound"
├── [VisualElement] name="safeArea" class="hud-safe-area"
│   ├── [VisualElement] name="navigationBand" class="hud-navigation"
│   ├── [VisualElement] name="combatOverlay" class="hud-combat"
│   ├── [VisualElement] name="resourceCluster" class="hud-resources"
│   ├── [VisualElement] name="actionCluster" class="hud-actions"
│   └── [VisualElement] name="subtitleRegion" class="hud-subtitles"
├── [VisualElement] name="screenHost" class="screen-host"
└── [VisualElement] name="modalHost" class="modal-host"
```

This is a planned element hierarchy, not generated UXML. A prepared UIDocument/PanelSettings and registered screen factories are bootstrap assets. Runtime schema-driven composition supplies layout/theme choices; required gameplay configuration never depends on editing the scene or Inspector. Use change-tracked presentation models for values/lists; high-frequency reticle geometry uses a bounded presenter. No native Editor GraphView, SerializedObject binding, arbitrary property-path writes, or duplicate damage calculations.

| View model | Owner query | UI responsibilities |
|---|---|---|
| ResourceClusterModel | Stats current/max/reserved | Format and announce changes; never spend |
| ActionAvailabilityModel | Abilities/Actors/CombatLinks | Show cooldown, armed state, blocked claim and combo grade |
| CharacterExplanationModel | Stats and parameter provenance | Show why Strength or Dexterity changes the selected action |
| EvidenceBoardModel | Narrative evidence plus permitted Social knowledge | Distinguish observed/reported/inferred/established |
| CompanionSummaryModel | Party/Actors/Relationships authorized view | Show availability and known milestones without exposing private motives |
| TitleEffectsModel | Titles/Stats/Social | Distinguish display, equipped benefits and audience recognition |

## Main screens

**Character:** left navigation (Attributes, Talents, Skills, Equipment, Titles), center character/build preview, right explanation. Selecting Strength previews the currently selected sword action and target assumptions; selecting Dexterity opens the bow's settle/sway comparison. At 200% text, preview becomes an optional tab and the explanation remains primary.

**Equipment:** virtualized list, selected item card, proposed-loadout comparison. Compare damage, stamina/cast costs, actual handling and source grants separately. Select → Equip/Swap replaces mandatory drag-and-drop. Inventory categories include Weapons, Protection, Consumables, Materials, Quest custody; quest items do not compete with ordinary carry capacity. New loot is marked once, with batch comparison and explicit favorites.

**Journal:** Quests, Evidence, People, Places. The default quest page is a readable objective/consequence outline; the optional evidence board is a spatial view over the same records. Players can pin a hypothesis without committing it as true. Selecting a witness shows what the player knows they said, not their hidden relationship dimensions. Navigation guidance can emphasize landmarks or an explicit route according to accessibility preference.

**Companions:** one active slot plus roster list, command policy, equipment, known milestones and pending invitations. Friendship and romantic intent use clear wording. Do not label an NPC “romance complete.” Invitations show context and a way to decline/defer. An absent companion's planned location is a story-visible fact, not an always-on omniscient tracker.

**Dialogue:** speaker/name near subtitles, choices in a focused vertical list, optional intent hints. Long choices wrap and remain fully selectable. No time limit unless the scene explicitly states one. Inventory/modal opening pauses only under the profile policy; it does not skip ability recovery or commit a conversation response.

## Input and focus map

| Intention | Keyboard/mouse default | Controller default | Context rule |
|---|---|---|---|
| Move / look | WASD / mouse | Left / right stick | Gameplay only |
| Sprint | Hold Left Shift | Left-stick press toggle | Motor/resource intention; hold/toggle alternatives |
| Crouch / walk modifier | Left Ctrl / Caps Lock toggle | D-pad left / partial left stick | Stance/noise policy; does not bypass committed action claims |
| Lock-on / cycle target | Middle mouse / wheel while locked | Right-stick press / D-pad right | Observed target, range/occlusion and destruction policy |
| Light / Heavy | Left mouse / R | Right trigger / Y | Timed Heavy press judged by event timestamp |
| Guard or bow aim | Right mouse | Left trigger | Equipped-set context chooses exactly one |
| Dodge / jump | Space / C | B / A | Jump only if no higher-priority contextual interaction |
| Interact / alternatives | E / hold E | X / hold X | Tap activates selected intent; hold opens alternatives without also activating |
| Active skills | 1–4 | Hold left bumper + A/B/X/Y | Chord consumes face actions; no leaked dodge/interaction |
| Consumable / swap set | Q / Tab | D-pad down / up | Legal phase/cost checks remain active |
| Companion command | F | Hold right bumper | Command list/radial alternatives |
| Journal / menu | J / Escape | View / Menu | Modal generation clears unaccepted gameplay buffer |

All bindings are remappable and support toggle alternatives. The controller's Y and keyboard R both map to the same Heavy intention, not to direct animator state changes. With the sword, neutral Light requests Light Cut and neutral Heavy requests Crescent Cut; new Heavy presses during a valid chain request Rising/Storm according to the earned grants. An available Counterstep token makes a fresh Light press request the counter and consume its token only on accepted activation; a failed counter request reports its reason instead of silently executing another strike. Companion-command menu pause is optional and defaults on; manual tactical pause and surprise auto-pause are independent options. Closing the command screen releases only its menu hold. Planning creates no perfect input grades, and resume uses fresh-press/held-action reconciliation. Focus returns to the selected item/quest by stable ID after sorting, errors or popups.

## Runtime profile authoring

Project → Profiles → Hearthbound opens **Identity**, **Starting character**, **Combat**, **Progression**, **Story**, **World**, **Interface**, **Validation**. Each category links to the actual owning library record. A designer can create a background, adjust the bow's Dexterity binding, add a title proc, change a talent cost, alter a quest branch and preview all affected outputs in one isolated session.

The profile checklist includes point-sum/cap validation, talent affordability, mandatory traversal/interaction reachability, asset/rig compatibility, title source reconciliation, and complete quest/romance fallbacks. Example task: duplicate Wayfarer, add +2 Dexterity and subtract 2 Presence, compare actual aim and known dialogue approaches, save, reopen, publish a new profile variant. No C# or JSON editing is part of that designer workflow.

Audio priorities reserve intelligibility for danger telegraphs, dialogue and accessibility cues. Reduced motion, high contrast, subtitle scale/background, target outlines, optional timing assistance and reticle selection are independent settings. The required usability session includes controller-only play, keyboard-only authoring, long localized strings, 200% text, color-independent statuses and recovery from one intentionally invalid trigger binding.

## Complete configuration coverage

The [runtime configuration map](07-Runtime-Configuration-and-Coverage.md) completes this plan's inherited defaults, named feature/field editors, companion utility and release proof. Every enabled definition must pass the shared PARITY gates as well as this profile's suite. Character presentation and optional romance gameplay follow the current story plan; the expanded release includes its five romantic quests and two activities per candidate, while the opening retains its explicitly smaller scope.

## Pause settings, planner and input extension

**Settings → Gameplay → Pause & Tactics** exposes Manual tactical pause, Pause on surprise attack, and Pause while command/tool menu is open, with Action/Tactical/Careful presets and Custom combinations. Defaults are **Manual tactical pause Off, surprise auto-pause Off, command-menu pause On**. Author configuration uses **Combat → Pause & Tactics**, plus linked AI perception, Interface input/layout and Project clock forms. All fields round-trip through runtime UI Toolkit; source/default/effective values remain visible.

Keyboard P is the remappable manual toggle when enabled. When manual tactical pause is enabled, controller users can choose Tactical planning from the normal Menu/Start screen. The existing command/tool list's Pause/Resume action respects the same permissions; an authorized menu/surprise hold still permits its planner and Resume. Toggle alternatives avoid mandatory holds. Do not reuse an unconsumed combat face button as Resume. Existing movement/combat bindings remain intact.

The planner lists the player and Mara when she is the active eligible companion, available actions/items, only observed targets or known positions, one pending order per actor, uncommitted costs, clear/order-failure feedback, pause reason and Resume. 200% text uses tabs/list alternatives. Show **Live orders — time is running** when appropriate. Closing the command/tool menu releases only its own hold; manual/surprise or disconnect/loading reasons can keep the world paused. Unknown attackers remain unnamed/unlocated, and the frozen reticle is distinct from a proposed target. PAUSE-20/21 and [plan 32](../../32-Optional-Real-Time-Pause-and-Surprise.md) govern focus, privacy and rearm.
