# Wildsong — UI Layouts and Runtime Authoring

[Overview](README.md) · [Shared authoring](../../13-Runtime-Authoring-UI.md) · [Shared player UI](../../14-Player-UI-and-Accessibility.md)

## Quiet presentation with useful explanations

The world carries navigation and material clues; UI supplies clarity without turning every sightline into icons. Proposed tokens: background `#18241F`, panel `#293D32`, text `#F3F0DB`, secondary `#C6D4BE`, focus `#FFE28C`, danger `#FFA08B`. Paper/leaf motifs frame panels but do not obscure text. Body text is 20 logical pixels, secondary labels at least 18, headings 28–36; verify contrast and 200% text reflow against actual assets.

Use a 1920×1080 reference with 48 logical safe inset and responsive layouts. Compass/map assistance is optional; quest-critical warnings and accessibility cues remain available. Reduced motion can remove decorative leaf drift or camera roll without changing wind, sway, glide behavior or shot accuracy. A separate traversal/aim assistance preset changes actual game parameters and says so.

## Field HUD and element plan

```text
┌─────────────────────────────────────────────────────────────────┐
│ Optional landmark bearing                   Known task reminder │
│                                                                 │
│                    Tool target / material cue                   │
│                      Actual sling reticle                       │
│                                                                 │
│                   Interaction / blocked reason                  │
│                     Subtitles and dialogue                      │
│ Health / endurance / resonance            Toolbelt / skills      │
│ Optional companion state                  Consumable / title     │
└─────────────────────────────────────────────────────────────────┘
```

```text
[VisualElement] name="wildsongRoot" class="profile-wildsong"
├── [VisualElement] name="safeArea" class="hud-safe-area"
│   ├── [VisualElement] name="routeBand" class="route-band"
│   ├── [VisualElement] name="toolAndAimOverlay" class="tool-aim-overlay"
│   ├── [VisualElement] name="resourceCluster" class="hud-resources"
│   ├── [VisualElement] name="toolbeltCluster" class="toolbelt-cluster"
│   ├── [VisualElement] name="companionRow" class="companion-row"
│   └── [VisualElement] name="subtitleRegion" class="hud-subtitles"
├── [VisualElement] name="notebookHost" class="notebook-host"
├── [VisualElement] name="screenHost" class="screen-host"
└── [VisualElement] name="modalHost" class="modal-host"
```

This describes runtime UI Toolkit controls, not existing UXML. Resource/tool clusters use roughly 320×130 and 360×140 reference regions with flexible contents. While gliding/climbing, endurance remains persistent and depletion warnings have visual/text/audio alternatives. The tool overlay previews only known eligible targets, actual range and blocked paths. A predicted route uses the solver's recorded wind/geometry assumptions and is labeled a preview, not a guarantee against future motion.

The sling reticle shares authoritative aim state with shots. Material cues distinguish **Dry**, **Wet**, **Heating**, **Anchored**, **Too heavy**, **Unknown interaction** using icons/words. Do not expose raw simulation fields unless the player selects an inspect/detail option or is in authoring. A weight puzzle can show an approximate physical clue without revealing the exact solution before experimentation.

## Notebook, map, pack and relationships

**Notebook:** Routes, Materials, Stories, People. A selected experiment shows what was tried, the observed result, known conditions and a player note. Observed/tested information differs from speculation. Unknown materials are not automatically populated with all hidden reactions. The default list is keyboard/controller accessible; optional scrapbook layout shares identical data.

**Map:** layered landmarks, discovered routes, known hazards and personal pins. Prepared vertical routes show start/end elevations and accessible alternatives. The map does not mark undiscovered treasure or secret NPC locations by default. The player may enable stronger guidance without changing reward or romance outcomes. Route state updates only after the responsible World/Narrative transaction commits.

**Pack/build:** equipment, consumables, materials, protected tools, talents and titles. Compare Might damage, Dexterity handling and Vigor traversal with stated fixtures. Permanent tools are visibly separate from sellable inventory. Select → Use/Equip/Transfer/Inspect provides a complete alternative to dragging. Food benefits list actual restored amount and cooldown; recipe previews show ingredient custody and output limits.

**People:** known milestones, relationship summary, current invitation, shared activity and companion availability. Ordinary friendship does not use a romantic heart by default. Interest choices say what they mean. The screen can say that Lark is preparing a journey only after that fact is known; it never reads private NPC state into a hidden-trust tooltip.

## Tool wheel and input contexts

| Intent | Keyboard/mouse | Controller | Contract |
|---|---|---|---|
| Move/look | WASD/mouse | Sticks | Gameplay motor/camera |
| Sprint | Hold Left Shift | Left-stick press toggle | Grounded resource/motor intention; never replaces glide drain |
| Crouch / walk modifier | Left Ctrl / Caps Lock toggle | Right-stick press / partial left stick | Ground stance/noise; unavailable during incompatible traversal |
| Staff / Heavy follow-up | Left mouse / R | Right trigger / Y | Timestamped actions with legal handoffs |
| Sling aim / fire | Right mouse / left mouse in sling set | Left trigger / right trigger | Actual aim solver, no HUD-side targeting |
| Jump / deploy glider | Space / hold Space airborne | A / hold A airborne | One context-selected action; hold never creates repeated lift |
| Evade | Left Alt | B | Shared action priority and endurance cost |
| Interact / alternate | E / hold E | X / hold X | Consumes input once, lists multiple intents |
| Tool selection | Q or toggle | Hold left bumper or toggle | Wheel/list; local pause policy stated |
| Selected tool | F | Right bumper | Requests validated tool action |
| Optional skills | 1–3 | Hold right bumper + A/B/X | Chord consumes underlying tool/face input; releasing a consumed chord never fires the selected tool |
| Quick food / set swap | G / Tab | D-pad down / up | Cost/claim checks; no free heal/aim reset |
| Notebook / menu | N / Escape | View / Menu | Focus and fresh-input resume rules |

The shared-tool/skill chord needs a deliberate router: right-bumper press begins a short pending selection, a face-button chord consumes it, and tool activation occurs only on a defined unchorded release or a separately bound press. The UI offers separate bindings for users who prefer them. Tests must prove no accidental Leaf Lift or food use when closing a wheel. A remapping conflict is explained before it is saved.

Tool selection pauses the default single-player simulation, preserving current airborne state and consuming no resource while paused. It cannot refresh the airborne token, advance a perfect-combo clock or give a fresh launch. Resume revalidates target/claim/readiness. The player may select a non-pausing wheel profile, with clear danger and clock behavior.

## Runtime authoring tasks

Project → Profiles → Wildsong contains **Starting traveler**, **Tools**, **Materials**, **Traversal**, **Routes**, **Paths**, **Stories**, **Interface**, **Validation**. Normal forms expose meaningful verbs: Push this object, Wet this area, Heat this material, Open this route, Offer this invitation. Advanced views expose exact units, clocks, caps and source lifetimes.

Required workflow one: create a small movable prop, select material and mass, add a weight-platform relation, preview Wind Pulse/tether/heat/Wet effects and publish. Workflow two: duplicate a glide profile, change its endurance drain, simulate the fully deployed 30 m no-wind fixture and the separate actual launch/deployment, and compare the player display with the actual solver. Workflow three: author a clue-based alternate route and a companion reaction to its public opening, then test solo/absent-companion histories.

All previews use isolated runtime sessions and reversible draft operations. Multi-definition edits save/undo together; graph, list and spatial views edit the same stable IDs. High-frequency trajectory/reticle geometry uses bounded presenters, while change-tracked view models bind resource/material/status text. Terrain import, source art and baking remain preparation tasks; choosing prepared regions, props, routes, tool rules and UI layouts is a runtime workflow.

Accessibility gates include controller-only tool use, keyboard-only authoring, wide and narrow aspect ratios, 200% text, long localization, color-independent material cues, captions for wind/bell landmarks, reduced motion and truthful assisted traversal. A beautiful quiet HUD still fails if a player cannot discover why their tool did nothing.

## Complete configuration coverage

The [runtime configuration map](07-Runtime-Configuration-and-Coverage.md) completes this plan's inherited defaults, named feature/field editors, companion utility and release proof. Every enabled definition must pass the shared PARITY gates as well as this profile's suite. Character presentation and optional romance gameplay follow the current story plan; the expanded release includes its five romantic quests and two activities per candidate, while the opening retains its explicitly smaller scope.

## Pause settings, planner and input extension

**Settings → Gameplay → Pause & Tactics** exposes Manual tactical pause, Pause on surprise attack, and Pause while command/tool menu is open, with Action/Tactical/Careful presets and Custom combinations. Defaults are **Manual tactical pause Off, surprise auto-pause Off, tool-menu pause On**. Author configuration uses **Combat → Pause & Tactics**, plus linked AI perception, Interface input/layout and Project clock forms. All fields round-trip through runtime UI Toolkit; source/default/effective values remain visible.

Keyboard P is the remappable manual toggle when enabled. When manual tactical pause is enabled, controller users can choose Tactical planning from the normal Menu/Start screen. The existing command/tool list's Pause/Resume action respects the same permissions; an authorized menu/surprise hold still permits its planner and Resume. Toggle alternatives avoid mandatory holds. Do not reuse an unconsumed combat face button as Resume. Existing movement/combat bindings remain intact.

The planner lists the player and the active eligible companion, available actions/items, only observed targets or known positions, one pending order per actor, uncommitted costs, clear/order-failure feedback, pause reason and Resume. 200% text uses tabs/list alternatives. Show **Live orders — time is running** when appropriate. Closing the command/tool menu releases only its own hold; manual/surprise or disconnect/loading reasons can keep the world paused. Unknown attackers remain unnamed/unlocated, and the frozen reticle is distinct from a proposed target. PAUSE-20/21 and [plan 32](../../32-Optional-Real-Time-Pause-and-Surprise.md) govern focus, privacy and rearm.
