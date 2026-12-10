# Frontier Company — UI Layouts and Runtime Authoring

[Overview](README.md) · [Shared UI](../../14-Player-UI-and-Accessibility.md) · [Aim model](../../25-Aiming-and-Stat-Driven-Handling.md)

## Design language

Use readable instrument panels rather than a dense fictional operating system. Proposed tokens: deep background `#101923`, panel `#1E2B38`, primary text `#EDF5FC`, secondary `#B9CBD8`, focus `#7DE3F4`, danger `#FF9B8F`. Health, shields, targeting and orders differ by icon/shape/label as well as hue. Decorative scan lines never cross small text. Use 20 logical pixels for body text, 18 minimum for noncritical labels, and 28–36 for headings, with verified 200% reflow.

Reference resolution is 1920×1080 with 48 logical safe-area inset, responsive to viewport/platform safe areas. Bound the center combat region so ultrawide displays do not move squad cards to the player's peripheral extremes. Textual mission information is concise during combat and expands in the journal.

## Combat HUD and hierarchy

```text
┌─────────────────────────────────────────────────────────────────┐
│ Mission objective / evacuation status        Threat direction   │
│                                                                 │
│                  Target shield / health / primer                │
│                        Actual aim reticle                       │
│                  Muzzle blocked / cover action                  │
│                                                                 │
│ Squad card Juno       Subtitles and contextual bark              │
│ Squad card Ishan                                                  │
│ Health / shield / focus / stamina           Ammo / four powers   │
└─────────────────────────────────────────────────────────────────┘
```

```text
[VisualElement] name="frontierRoot" class="profile-frontier"
├── [VisualElement] name="safeArea" class="hud-safe-area"
│   ├── [VisualElement] name="missionBand" class="mission-band"
│   ├── [VisualElement] name="aimOverlay" class="aim-overlay"
│   ├── [VisualElement] name="squadStack" class="squad-stack"
│   ├── [VisualElement] name="commanderResources" class="commander-resources"
│   ├── [VisualElement] name="weaponAndPowers" class="weapon-powers"
│   └── [VisualElement] name="subtitleRegion" class="hud-subtitles"
├── [VisualElement] name="tacticalHost" class="tactical-host"
├── [VisualElement] name="screenHost" class="screen-host"
└── [VisualElement] name="modalHost" class="modal-host"
```

The hierarchy is a UI Toolkit implementation plan, not an implemented scene. Resources/squad information share a bounded left column about 340 logical pixels wide, with two 72-pixel reference squad rows. If text grows, details move into a focusable expansion rather than hiding health. The lower center reserves subtitles. Powers/ammo use a right cluster of at most 380 reference pixels and move to a compact two-row form on narrow layouts.

## Truthful shooting and command feedback

The reticle displays actual aim center, uncertainty ring, settle progress and muzzle obstruction. A weak-point marker communicates observed geometry only; it does not make the shot home in. Shield bars show a distinct segmented outline and recharge delay/status. Floating damage feedback can summarize shield/health losses but the detailed log identifies converted damage budget, preventing misleading “40 incoming caused 46.7 damage” explanations.

Squad cards expose current health/shield, downed timer, selected order, progress and relevant unavailable reason. Power buttons indicate range, focus, cooldown and primer condition. A queued order is outlined; a committed action is filled; a failed order states its first actionable reason and offers retarget/reposition. Highlighting Ionized is not proof the queued detonator will hit before expiry.

Optional tactical pause freezes simulation, optionally dims the world, and retains last authoritative positions. The command overlay selects the commander or an eligible companion, with an action list, observed-target list and one planned order per actor. A radial is an optional representation of the same model, with list navigation available. Confirmation edits pending intents; actual command acceptance follows resume and revalidation. With menu pause off, the overlay explicitly shows live orders and submits through the running scheduler. It cannot directly spend focus, consume a primer or advance perfect-combo timing while paused.

## Main screen layouts

**Ship status:** mission board, crew opportunities, supply readiness and recent consequences. Serious debrief/injury notifications have priority; no flashing “talk to everyone” checklist. Choosing a crew invitation navigates to its known location and current availability, without spoiling its emotional conclusion.

**Deployment:** left mission brief and known objectives; center three slots for commander + two companions; right validation summary and supplies. Tabs for Loadout, Approach, Evidence and Accessibility. Confirm remains disabled with a readable correction for missing mandatory tool, excess mass, absent actor, insufficient minimum ammo or unavailable destination capability. A successful launch shows exactly which items change custody.

**Character/build:** Attributes, Role tracks, Powers, Research, Equipment, Commendations. The selected row explains raw damage, aim, actual recharge and shield conversions. Compare loadouts with conditional assumptions visible. Four active-power slots are always separately labeled from two weapons and universal controls.

**Mission journal:** objectives, evidence, contracted terms, public reports and crew-known facts. An optional diagram links logs/claims to decisions, but the default is a clear list. The player can mark a theory without changing truth. After debrief, display actual consequences and unresolved questions; do not retroactively pretend a withheld log was public.

**Crew:** roster, combat role/loadout, known milestones, current invitation and personal quest. Friendship and romance intent are expressed in words. Hidden numerical attraction is available to authorized authoring diagnostics only, not copied into the player binding model.

## Input and contexts

| Intention | Keyboard/mouse | Controller | Ownership |
|---|---|---|---|
| Move/look | WASD/mouse | Sticks | Gameplay |
| Sprint | Hold Left Shift | Left-stick press toggle | Leaves aimed/brace stance through legal motor handoff |
| Crouch / walk modifier | Left Ctrl / Caps Lock toggle | Right-stick press / partial left stick | Stance/noise; inside cover only supported stance transitions are allowed |
| Fire/aim | Left/right mouse | Right/left trigger | Aim/weapon; modal contexts consume them |
| Reload | R | X | Reload if no higher-priority selected interaction |
| Interact | E | X near selected interactable | Context router selects one explicit action |
| Cover / vault | C / Space near link | A / A at selected vault | Prepared-cover/traversal provider validates anchor |
| Dodge | Left Alt | B | Emergency defense priority where legal |
| Melee / Heavy follow-up | V / F | Y / Y new press during chain | Timestamped action intentions; holds do not repeat grades |
| Shield Brace / Counterdrive | Hold H, then fresh V for eligible counter | Hold D-pad left, then fresh Y | Guard claim; counter token takes priority over ordinary Jab, with separate-bind option |
| Powers | 1–4 | Hold right bumper + face button | Consumes underlying face intention |
| Tactical orders | Hold Tab or toggle option | Hold left bumper or toggle | Optional single-player menu pause or live-order context; no paused input grading |
| Weapon swap | Mouse wheel / Q | D-pad up | Legal action handoff; no magazine refill |
| Medgel | G | D-pad down | Item command, not UI-side heal |
| Journal/menu | J / Escape | View / Menu | Focus restoration and fresh-press resume |

Shared Picture uses the scan intention from the interaction/tool selector (keyboard B, controller D-pad right); its talent availability and observed target are checked before activation. It does not displace one of the four active-power slots. Hold/toggle alternatives are available for Brace, aim and tactical orders without repeating entry windows or counter grades.

Input conflicts are surfaced before accepting a rebind. The use/reload sharing on controller always shows the selected context, with a separate-bind option. A player in Downed can issue permitted squad orders and request retry, while their actor cannot fire/use powers; UI authority to request a companion action does not resurrect the commander.

## Runtime authoring workflow

Project → Profiles → Frontier Company selects **Starting crew**, **Mission policy**, **Weapons and shields**, **Roles**, **Presentation**, **Interface**, and **Validation**. Form tools create weapon cadence/reload, shield conversion, cover geometry references, squad order policy, mission custody and debrief consequences. Each field navigates to its owner library and exposes apply policy.

Required task: duplicate the carbine, bind Dexterity to recovery, change one recoil/settle parameter, compare D10/D30 shots with the same seed, and publish without editing an Animator or Inspector. Another task creates an Ion Tag → Arc Detonator sequence, then shows a failed second primer consumer with a clear explanation. Mission designers author extraction/debrief rewards in the shared consequence planner, not arbitrary button event listeners.

Change-tracked models update values and virtualized lists. Reticle geometry and aim indicators use bounded presenters with recorded simulation/camera revision. Player screens never write shield values or execute cooldown formulas. UI settings include text scale, color-independent indicators, contrast, reduced shake/flashes, aim assistance, hold/toggle alternatives and separate voice/alarm priorities. Test the tactical overlay with controller, long translations, 200% text and captioned alarms while preserving the firing reticle's actual meaning.

## Complete configuration coverage

The [runtime configuration map](07-Runtime-Configuration-and-Coverage.md) completes this plan's inherited defaults, named feature/field editors, companion utility and release proof. Every enabled definition must pass the shared PARITY gates as well as this profile's suite. Character presentation and optional romance gameplay follow the current story plan; the expanded release includes its five romantic quests and two activities per candidate, while the opening retains its explicitly smaller scope.

## Pause settings, planner and input extension

**Settings → Gameplay → Pause & Tactics** exposes Manual tactical pause, Pause on surprise attack, and Pause while command/tool menu is open, with Action/Tactical/Careful presets and Custom combinations. Defaults are **Manual tactical pause On, surprise auto-pause Off, command-menu pause On**. Author configuration uses **Combat → Pause & Tactics**, plus linked AI perception, Interface input/layout and Project clock forms. All fields round-trip through runtime UI Toolkit; source/default/effective values remain visible.

Keyboard P is the remappable manual toggle when enabled. When manual tactical pause is enabled, controller users can choose Tactical planning from the normal Menu/Start screen. The existing command/tool list's Pause/Resume action respects the same permissions; an authorized menu/surprise hold still permits its planner and Resume. Toggle alternatives avoid mandatory holds. Do not reuse an unconsumed combat face button as Resume. Existing movement/combat bindings remain intact.

The planner lists the commander and up to two active squadmates, available actions/items, only observed targets or known positions, one pending order per actor, uncommitted costs, clear/order-failure feedback, pause reason and Resume. 200% text uses tabs/list alternatives. Show **Live orders — time is running** when appropriate. Closing the command/tool menu releases only its own hold; manual/surprise or disconnect/loading reasons can keep the world paused. Unknown attackers remain unnamed/unlocated, and the frozen reticle is distinct from a proposed target. PAUSE-20/21 and [plan 32](../../32-Optional-Real-Time-Pause-and-Surprise.md) govern focus, privacy and rearm.
