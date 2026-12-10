# Standalone UI Toolkit Authoring Application

[Index](README.md) · [Player UI](14-Player-UI-and-Accessibility.md) · [Workflows](19-Worked-Authoring-Scenarios.md)

## Product contract

Authoring is a primary product, not an Inspector mirror. A designer must create supported gameplay content, test it, save it, close the application, reopen it, and distribute a validated package with Unity Editor closed. The authoring application runs the same gameplay rules as the player build in isolated preview sessions.

Authoring owns drafts, undo history, workspace layout, selection, validation presentation, and preview orchestration. Content owns publication and packages. Domain modules supply field schemas, specialized screens, validators, preview fixtures, and help. The shell never edits arbitrary domain objects through reflection.

The [feature conformance contract](30-Profile-Conformance-and-Runtime-Configuration.md) makes this exhaustive: every enabled profile leaf feature and editable field needs a reachable runtime control, persistence behavior and fixture. Project → Profiles → Coverage lists missing controls/providers/assets and distinguishes specified, installed, preview-validated and target-build-verified support. Player settings and designer authoring have separate command permissions. A library record is editable through all its contextual shortcuts without duplicated drafts. Story → Missions is the canonical mission library; World → Missions is a shortcut to the same records. Story → World Bible holds lore/terminology/revelations; physical placements remain World-owned.

Project → Profiles now has complete [Hearthbound](Profiles/Hearthbound/05-UI-Layouts-and-Runtime-Authoring.md), [Frontier Company](Profiles/FrontierCompany/05-UI-Layouts-and-Runtime-Authoring.md), and [Wildsong](Profiles/Wildsong/05-UI-Layouts-and-Runtime-Authoring.md) task flows. Shared forms cover starting grants, point/XP budgets, protected tool/loadout groups, mission custody, evidence, shield conversion, cover/traversal/material providers, responsive layouts and contextual input. Missing providers/assets, inaccessible prerequisites and unattainable sample builds appear before publication. The profile screen references owning library records and never becomes a second configuration store. PROFILE-01 through PROFILE-12 define the additional completion gates.

## Navigation and information architecture

| Workspace | Main sections | Common next action |
|---|---|---|
| Project | Game profile, capabilities, defaults, build targets | Preview profile |
| Characters | Archetypes, stats, progression, titles, avatar profiles | Test character |
| Combat | Abilities, movesets/combos, hit links, statuses, aiming, movement, cameras | Run encounter |
| Items | Inventory types, equipment, recipes, vendors, loot | Compare/build/trade |
| World | Regions, placements, interactions, encounters, weather | Enter preview |
| Story | Quests, dialogue, companions, relationships, factions | Simulate history |
| Interface | Screens, widgets, themes, localization, accessibility | Preview device/locale |
| Testing | Scenarios, validation, causal traces, performance captures | Reproduce failure |
| Packages | Dependencies, versions, assets, export, migrations | Validate package |

Search spans display names, tags, IDs, references, and help. Results distinguish content from commands. Breadcrumbs, recently visited content, pinned working sets, and “return to caller” support deep reference editing. Modules contribute navigation entries only where their capability is installed; an unavailable optional module is shown in Packages rather than as a broken editor.

## Main workspace wireframe

```text
[Project: Hearthbound v1] [Search content or command........] [Validate] [Preview]
Navigation       Content list             Detail / task steps              Preview
 Characters      Filter: [Abilities]      Stormlance                        Actor/target
 Combat >        + New  Duplicate         Overview | Rules | Timeline      [Play][Reset]
 Items           Crescent Cut             Cost: 20 mana [why?]             Effective values
 World           Stormlance *             Charge: 0.2--1.2 s               [Explain result]
 Story           Ward                     Next: choose presentation        Warnings (1)
 Interface                                [Save draft] [Publish revision]
[Draft autosaved] [2 errors: click to locate] [Undo] [Redo] [Preview isolated]
```

The left navigation answers “what kind of work?” The content list answers “which thing?” The detail area answers “what do I need to decide?” Preview answers “what happens?” The status bar distinguishes draft saved, publication valid, and preview running. A dirty asterisk never ambiguously represents all three.

## Editing model and safety of iteration

Every edit is a typed authoring command with inverse data, validation scope, affected content IDs, and transaction grouping. Dragging a timeline marker creates one undo entry when released, not hundreds. Multi-object edits preview differences before commit. Undo applies to drafts, not to an already distributed package or live player save.

Autosave writes a recoverable draft journal after short idle periods; explicit Save compacts it to canonical documents. On crash recovery, present recovered changes against the last saved draft. External source-control changes trigger a three-way comparison; never overwrite silently. Package publication freezes and validates a snapshot and does not erase the editable draft.

Basic mode presents coherent presets and necessary fields. Advanced mode reveals rule details, evaluation order, and overrides. The same underlying schema serves both views. A field shows unit, default, current source, valid range, contextual help, and when a change applies. Invalid edits may remain in drafts with errors but cannot be published.

## Ability/timeline wireframe

```text
Stormlance    Template: Charged spell     [Actor: mage] [Target: wet dummy]
1 Identity   2 Target/cost   3 Effects   4 Presentation   5 Test
Timeline:    |------ charge ------|release|-- recovery --|
Gameplay:    reserve mana          commit + projectile   cleanup
Animation:   [charge loop.........][release clip][recover]
VFX/audio:   [charge aura.........] [bolt/sound]
Details:     Selected cue: release   Time: phase start + 0 ms
Validation:  Required socket 'cast.right' resolves on selected rig
Test:        [Interrupt before commit] [Low-frame-rate replay] [Explain damage]
```

Gameplay cues are visually distinct from cosmetic cues. Scrubbing previews presentation; testing uses reset/replay. Dragging a clip does not silently move damage unless the author chooses an explicit timing-link operation.

## Stats/formulas wireframe

```text
Maximum Health   Unit: health points    [Formula builder] [Expression]
Base health [100] + Vitality [12] * Health per vitality [8] = 196
Modifiers: Coat +20 | Trait +10% | Blessing x1.05
Result: 249.48   Display: 249     [Show evaluation order]
Dependencies: Vitality -> Maximum Health -> Regeneration
Consumers: Character sheet (1), enemy profiles (4), healing formulas (2)
```

Typed slots prevent invalid units. The dependency view highlights cycles with a direct path to the offending formula. Reference pickers can create a new definition inline and return to the original task.

## Quest/dialogue wireframe

```text
The Broken Crossing   [Outline] [Graph] [History simulator]
Overview: motive / player promise / expected changed state
Objectives: Discover defect -> {repair | negotiate | temporary crossing}
Outcome: Safe access   Rewards: Bridgekeeper + supplies
Consequences: Mara reaction -> reminder -> later inspection
History fixture: [merchant dead] [bridge already repaired] [romance pending]
[Run path] [Explain unavailable branch] [Find contradictory fact writers]
```

Graph layout is optional and separate from logic. A large campaign uses nested outlines and reusable subquests with declared interfaces. Search and dependency lists remain usable when the graph is too large to view comfortably.

## Relationship wireframe

```text
Mara / Player     Arc: Trust through repair
Stage: Trusted   Intent: Not expressed   Agreement: None
Dimensions: Trust 38 | Respect 44 | Affection 22 [author view]
Memories: Kept promise; disclosed defect; supported independent work
Next beats: Private conversation [eligible] / Commitment [blocked]
Why blocked: No mutual courtship; unresolved mentor conversation
[Simulate disagreement] [Friendship path] [Commitment interruption test]
```

Player-facing visibility can hide numbers without depriving authors of diagnostic detail. The screen separates measured dimensions, milestone facts, explicit intent, and mutual agreement.

## Titles and validation wireframes

```text
Bridgekeeper   Acquisition: safe crossing + civilians protected
Display: available   Equip slots: 1   Effects: +10 maximum stamina
Social: known-title tag; vendor discount 10% where recognized
[Preview acquire] [Preview revoke] [Show modifier source] [Find NPC reactions]
```

```text
Publish package: Hearthbound Demo 0.1
Errors 2 | Warnings 3 | Changes 17 | Affected saves: migration required
ERROR Stormlance: missing required cast socket -> Open animation mapping
ERROR Quest inspection: fact writer conflict -> Open consequence comparison
WARNING Mara: committed arc has no post-commitment scene in this package
[Export report] [Revalidate] [Publish disabled until errors resolved]
```

Warnings carry a rationale and optional acknowledged exception. Missing required references and invalid state transitions remain errors. Validation results have stable IDs so fixing one error does not move keyboard focus unpredictably.

## Connected combat authoring

Normal work uses guided forms; graph editing is optional. Each form shares the schema, undo journal, compiler, and preview runtime with its advanced view. Four required entry points are:

| Task | Guided steps | Preview and explanation |
|---|---|---|
| A hit releases a skill | Select source attack/item/title → choose eligible hit outcome → choose Activate skill / Release armed skill → target → costs/channels → chance/limit | One causal trace from hit to eligibility, roll, job, commit/rejection |
| Create a timed combo | Choose current/next action → input → valid/perfect windows → required hit → earliest/latest handoff → costs/bonus | Play recorded early/correct/late input; compare accepted token and animation handoff |
| Strength increases melee damage | Select damage input → bind Strength → coefficient/units → sampling → limits | Compare Strength 10/30; show 44/84 raw and 37/70 against the 50-armor fixture |
| Dexterity stabilizes aim | Select aim profile → bind Dexterity to settle/sway presets → bounded formula → sampling | Same input/seed at Dexterity 10/30, actual shot traces and matching reticles |

**When this hits** defaults to an unblocked, nonimmune hit with positive eligible shield/health loss. Expanding Advanced reveals per-target/per-pulse scopes, proc/periodic origins, internal cooldown, cost policy, ancestry limits, and source lifetime. The summary updates in plain language whenever a field changes. Choosing a costly triggered spell without available mana displays a preview rejection, not a successful fake effect. A switch between new activation and armed release explains different ownership and reservation behavior.

The combo timeline has separate rows for action phases, contact pulses, input eligibility, perfect timing, accepted-input token, legal handoff, animation blends, and VFX/audio. Tick positions and exact input timestamps are visible; half-open end boundaries have a clear excluded-end marker. A form alternative edits the same values with units and keyboard controls. Show requested seconds, compiled ticks, action-rate scale, and any quantization difference together. A three-step chain remains readable without opening three unrelated asset windows.

Cross-content edits are one authoring transaction: creating a Spark variant, attaching its trigger to a weapon, and adding a presentation mapping either save together or remain an explicitly incomplete draft. Undo restores the entire operation. Publication validates the affected dependency closure, not just the currently selected file. **Used by**, **Where granted**, **Why unavailable**, and **Return to source** connect stats, items, titles, actions, statuses, AI, and UI. Moving between these screens preserves unsaved drafts and selection.

Preview includes fixed-seed replay, frame-hitch injection, input history, hit-zone visualization, stat provenance, action claims, proc ancestry, and save-before-dispatch scenarios. Designers can jump from a rejected child skill to the precise conflicting action channel or missing resource. Advanced traces are collapsible; ordinary forms show a concise cause and a corrective action. Runtime-authoring changes affect disposable preview sessions until explicitly published.

Status screens show stack/refresh/pulse/removal policies and active source leases. Encounter screens show phase/wave rows, pressure/telegraph previews, reward scope, and reset behavior. Rest/travel preview reports actual calendar and resource consequences. Every configured gameplay field must appear in a normal or advanced runtime form; a schema descriptor without a usable control is not a completed feature. New primitives/custom controls require an SDK extension, while all supported content variations remain data-only.

Combat → Statuses and Characters → Statuses are contextual entry points into the same library and screen, with the same draft identity and history. Similar shortcuts from weapon, title, or stat details must not create duplicate configuration stores. The breadcrumb indicates the caller and offers a direct return.

UX-08 creates all four table workflows with Editor closed and no JSON/C# editing. UX-09 atomically undoes a multi-definition combat-link edit and publishes a complete dependency closure. UX-10 diagnoses blocked proc, mistimed combo, missing primer, and incorrect stat unit from the UI. UX-11 edits status/encounter/reset policies and reopens them unchanged. These are mandatory P2/P3 authoring gates.

## Runtime control implementation

Use UIDocument and prepared PanelSettings, reusable UXML/USS shell components, and runtime-created VisualElements for schema-driven fields. Use dedicated presenters/view models between domain queries and views. Change notifications and virtualization prevent large catalogs from polling every property every frame. Runtime binding is supported; its exact property-bag and AOT behavior must be proven with the chosen model types. [Unity runtime binding](https://docs.unity3d.com/6000.3/Documentation/Manual/UIE-runtime-binding.html).

Basic forms, lists, tabs, trees, and popups can use runtime controls after build verification. Timeline tracks, graph canvas, connections, curve editor, color/theme preview, rich reference picker, and causal trace viewer are planned custom runtime controls. UnityEditor.Experimental.GraphView is an Editor API, so it cannot be the standalone graph implementation. [GraphView API](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Experimental.GraphView.GraphView.html).

Do not depend on UI Builder, SerializedObject, AssetDatabase, editor icons, or EditorWindow for routine use. Runtime layout configuration instantiates approved widget templates and style tokens. Arbitrary runtime UXML/USS source parsing is not assumed. Source changes to custom controls remain SDK work.

## Accessibility and usability gates

All controls have keyboard operation, visible focus, text labels, and alternatives to dragging. Authoring prioritizes desktop keyboard/mouse; controller support is required for previewing game UI, not every professional editing gesture in the first release. The tool itself supports scalable text, contrast themes, reduced motion, and no color-only error states. Screen-reader support is a capability spike with platform testing.

Target after a 30-minute introduction: at least 80% of representative first-time authors create a template spell within 15 minutes and a title within 10 minutes without code help. At least 90% locate and correct a seeded missing reference within 3 minutes. These are proposed usability gates, not measured results. Track errors, requests for help, recovery, and the author's explanation of what they configured.

UX-01 completes save/close/reopen/publish with Editor closed. UX-02 undo/redo restores a multi-field edit exactly. UX-03 crash recovery preserves a recoverable draft. UX-04 all core workflows have keyboard paths. UX-05 large catalogs remain responsive under the shared budget. UX-06 no runtime authoring assembly references UnityEditor. UX-07 every custom control has a simpler list/form alternative where practical. Shell and first workflow in P1; domain tools evolve with their modules; usability hardening in P4.

## Implementation-aligned configuration and tactical tools

The [core/tool backlog](Implementation/01-Core-and-Runtime-Authoring-Backlog.md) assigns each usable editor to its first executable domain handoff, not to final polish. This includes typed formulas/curves, early Stats/Statuses/World/Titles, appearance/presentation, localization/preferences, package conflicts/Save Browser, player services and isolated fixture replay.

UI.21/UI.22 add Combat → Pause & Tactics forms, allowed player settings, reason/order views and actual pause/surprise fixtures under [plan 32](32-Optional-Real-Time-Pause-and-Surprise.md). While gameplay is stopped, author draft editing, undo, search, progress, errors and Resume continue on the runtime control loop. Preview activation/migration still obeys readiness; frozen combat is not a safe recomputation barrier automatically. Runtime fields include adapter availability, clock units, trigger origins/awareness, episode suppression, order caps/deadlines, input rearm and pending/effective settings. Every graph/list equivalent and error repair remains available with the Unity Editor closed.
