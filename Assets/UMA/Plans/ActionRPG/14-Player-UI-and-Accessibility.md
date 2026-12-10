# Player UI, Input, Localization, and Accessibility

[Index](README.md) · [Authoring tools](13-Runtime-Authoring-UI.md) · [Validation](18-Production-Roadmap-and-Validation.md)

## Purpose and ownership

The player interface makes choices understandable and keeps attention on play. It owns screens, navigation/focus, presentation models, input prompts, notifications, and configurable layout/theme state. It does not maintain a second copy of combat formulas or mutate game objects directly. View models query domain snapshots and submit commands.

Use UI Toolkit for HUD, menus, dialogue, world labels, and authoring. Screen-space UI is the reference baseline. World-space support exists in the versioned Unity 6.3 documentation, but the selected installed patch and input/render path still require a player-build spike before committing to diegetic screens. [Unity world-space UI](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-support-for-runtime-ui/world-space-ui/create).

## Screen information architecture

| Screen | Primary question | Key behavior |
|---|---|---|
| HUD | What needs attention now? | Resources, target, threats, cooldowns, contextual prompt; hide low-value clutter |
| Character | What can this character do and why? | Stat categories, derived breakdowns, status effects, titles |
| Equipment | Is this useful for my build? | Side-by-side changes, lost/granted effects, equip requirements |
| Skills/spells | What can I use or learn next? | Current loadout, prerequisites, resource/cooldown explanation, preview |
| Journal | What am I trying to accomplish? | Motive, known objectives, alternatives discovered, consequences already known |
| Map | Where might I go? | Layers, landmarks, known routes, optional guidance, controller navigation |
| Dialogue | What do I intend to say or do? | Clear choices, speaker identity, optional intent hints, history |
| Party | Who is available and what should they do? | Roles, orders, equipment, availability reasons |
| Relationships | What has changed between us? | Known milestones, invitations, descriptive stage, optional numbers |
| Craft/vendor | What will I give and receive? | Exact quantities, quoted costs, missing requirements, comparison |
| Save/load | Which world state am I resuming? | Character/location/time, content compatibility, recovery options |
| Settings | How do I make this comfortable? | Input, text, audio, graphics, assistance, accessibility, restore defaults |

Use consistent back behavior and screen titles. A deep link from a tooltip to a stat/quest returns to the original context. Opening a screen should not silently consume a held input from gameplay.

## Presentation contracts

Each screen presenter owns subscriptions and disposes them when hidden/destroyed. Data binding targets prepared view models with change tracking. Lists use stable IDs and virtualization. High-frequency resource bars update efficiently; expensive formatted descriptions are cached until relevant state changes.

Tooltips ask the same explanation queries used by authoring. Show base/conditional outcomes and relevant assumptions, such as “75 lightning damage against a Wet target before resistance.” Avoid claiming an exact final damage value when the target's defenses are unknown. Item comparison evaluates the proposed loadout in an isolated query, including removed sources and set changes.

Notifications merge repeated low-priority events and prioritize consequential information. Quest updates, title acquisition, and companion reactions cannot all occupy the same focal area simultaneously. A notification history preserves important messages. Spoiler policy comes from content metadata and known facts, not scattered UI checks.

## Aiming and action feedback

The reticle consumes a read-only `AimPresentationFrame` from Combat/Aiming. Center, sway, spread/confidence ring, settling progress, recoil, and muzzle obstruction reflect the model used for actual shots; UI code owns none of their gameplay randomness or formulas. [Aiming](25-Aiming-and-Stat-Driven-Handling.md) defines viewport, FOV, panel coordinate conversion, static projection tolerances, interpolation, and authoritative ShotSolution feedback. UI Toolkit uses a bounded custom VisualElement/presenter for high-frequency geometry and change-tracked bindings for descriptive values. Test scale, aspect ratio, letterboxing, multiple camera viewports, and dynamic resolution.

Display a skill's unavailable reason, armed readiness, queued follow-up, committed activation, and cooldown as distinct states. A combo readiness indicator reflects the actual eligible input window and hit evidence; perfect feedback appears only after Abilities accepts the timing grade. Animation/HUD effects cannot promote an early input to a success. Tutorials can show the full timing bar; normal play may use compact cues; both read the same state.

Character and item screens explain behavior: “Strength adds 20 raw damage to this melee skill” and “Dexterity reduces settling from 0.80 to 0.48 s in this loadout.” Conditional values name assumptions. Status icons distinguish stacks, remaining duration, source, control restrictions, and dispellable category. Death/downed/revive and rest/travel screens query their actual command availability and costs; dismissing a screen never commits a gameplay choice.

Cosmetic reduced shake changes only presentation. Reduced gameplay sway, wider combo windows, hold/toggle alternatives, and automatic follow-up belong to explicit assistance profiles, with truthful descriptions and matching gameplay/preview behavior. One physical input event cannot generate both ordinary and assisted follow-ups. Preserve remappable bindings and show prompts for the active device without hiding important timing cues behind color alone.

UI-08 verifies the displayed reticle against shot solutions and camera/panel transforms. UI-09 verifies combo readiness/grade and armed state against accepted domain transitions. UI-10 verifies cosmetic versus gameplay assistance and stat explanations. These complement the AIM and COMBO integration tests.

## Input routing and focus

The input router selects a context stack: gameplay, targeting, radial command, screen, modal, or text entry. Top contexts declare which actions they consume and whether lower contexts continue. Opening a modal blocks its confirm button from also firing a weapon. Rebinding detects conflicts and supports keyboard, mouse, and controller schemes with device-specific prompts.

Context transitions carry an input-generation boundary: discard consumed/unaccepted gameplay buffer entries on modal/text takeover, preserve only already accepted domain combo tokens according to the pause policy, and require an appropriate new press on resume. Map hardware event timestamps to the domain action clock before routing; UI animation time cannot judge precision. A non-pausing inventory does not freeze attacks or evade damage. Focus loss/disconnect uses the declared single-player pause policy, suppresses stale held-input replay, and never refunds committed costs.

Every interactive screen declares initial focus, directional neighbors or layout navigation, restoration target, and fallback if an element disappears. Lists retain selection by content ID when sorting. Returning from item details restores the selected item or nearest valid sibling. Controller disconnect, resolution changes, and locale changes are test cases.

Dragging is optional. Equipment supports select → equip/compare/move commands. Map and construction support step/zoom/snap controls. Radial menus have list alternatives where needed. Press/hold/toggle choices are configurable for repeated or sustained inputs.

## Configurable UI composition

Screen definitions choose approved page templates, sections, widget types, data-query bindings, visibility conditions, ordering, and responsive rules. Theme definitions choose fonts, scale, colors, spacing, icons, sounds, and motion presets. All have bounds and validation to prevent unreadable combinations.

The runtime composer creates controls from registered factories. Designers can rearrange supported components without C# or external UI Builder. A new widget behavior requires an SDK extension. A freeform web browser/CSS engine is not part of the plan.

The [profile UI plans](Profiles/README.md) specify actual HUD/screen hierarchies, reference safe areas, large-text fallbacks, keyboard/controller mappings and query owners. Layout dimensions are reference design constraints, not fixed screen coordinates. Evidence/People presenters filter hidden knowledge before binding. Shared tool/skill buttons have explicit pending/chord/release consumption so closing a menu cannot fire, dodge or lift the actor. Tactical/tool-wheel pause preserves authoritative aim, airborne and action state; selected orders revalidate on resume. PROFILE-09/10 and each profile's UI gate test these combinations.

Player customization includes HUD scale, opacity within contrast bounds, selected element positions, notifications, and guidance preferences. Layout resets are per screen and global. Authoring presets are versioned so a game update can migrate stored layouts rather than overlap new controls on old positions.

## Accessibility and localization

Required design coverage includes scalable text, high-contrast themes, non-color-only state distinctions, subtitle size/background/speaker identification, readable targeting cues, reduced motion, flash intensity settings, independent audio categories, aim assistance, timing assistance, and alternatives to repeated input. Assistance profiles clearly state gameplay effects.

Screen-reader support must be verified against Unity 6.3 and each target platform. Provide semantic labels, value descriptions, focus order, and announcement priorities in the model now; do not claim platform certification without testing. Audio cues and haptics supplement rather than replace visual/text information.

Localization uses stable keys, contextual notes, plural/select forms, named arguments, and translated content imports. Avoid string concatenation that fixes English word order. Test long text, CJK font coverage, right-to-left layout/shaping, mixed scripts, and voice/subtitle timing. Font assets and shaping capabilities are verified in the actual UI Toolkit/TextCore path; do not assume TextMeshPro assets substitute directly.

Use a localization service adapter. The current manifest did not list Unity Localization during planning; selecting/installing it is future implementation work. The initial contract can use a simple table provider for the slice without coupling all game logic to a vendor API.

## Authoring workflow and wireframe

Interface → Screens opens template composition with device, aspect ratio, locale, text scale, and input preview selectors. A synthetic data fixture can show full inventories, maximum-length names, missing quests, and extreme stats.

```text
Character > Statistics                [Compare equipment] [Titles]
Health           249 / 249             Selected: Maximum Health
Stamina          110 / 110             Base/Vitality: 196
Spell Power      20                   Coat: +20; Trait: +10%; Blessing: x1.05
Lightning Resist 20%                 Exact value: 249.48
[Select] [Inspect] [Back]              Conditional effects: [Show 2]
```

Validation checks text clipping, missing labels, focus traps, overlapping reserved areas, inaccessible color-only cues, and unresolved bindings. Some checks require human observation and platform testing; automated layout checks alone are not sufficient.

## Persistence, performance, acceptance

Save user settings/layout separately from campaign state. Resetting graphics or controls cannot delete saves. Store input mappings by logical action ID and migration version. Pause policy is profile-defined; UI animation uses unscaled time while gameplay clocks stop.

Target UI CPU contribution below 1.5 ms p95 in the reference workload and zero steady-state allocations from closed screens. This is a budget to measure. Stress a 1,000-item virtualized list, large quest history, locale swap, and 200% text scale.

UI-01 completes all main screens using controller only. UI-02 restores focus after list changes and disconnect. UI-03 shows identical formula results to gameplay. UI-04 localizes without clipping in fixtures. UI-05 rejects unreadable theme settings or provides warnings with fixes. UI-06 verifies platform accessibility claims. UI-07 ensures modal input cannot leak into combat. First HUD/settings in P2; full screens in P3; accessibility/localization hardening in P4.

## Profile authority and complete controls

[Profile conformance](30-Profile-Conformance-and-Runtime-Configuration.md) requires every player action to have a reachable keyboard/controller/context path and every author field to have a runtime editor. Identity screens offer Male/Female presentation and derive matching language; romance invitations clearly distinguish interest, friendship and defer. Optional romantic adventures are presented as available personal content, never mandatory completion chores. Designer diagnostics can inspect hidden eligibility; ordinary player view models receive only authorized knowledge. Test the new crouch/lock-on/scan/guard/tool paths, pause boundaries and input chords together with camera and accessibility variants.

## Optional pause settings, planning and persistence

[Plan 32](32-Optional-Real-Time-Pause-and-Surprise.md) defines independent Manual tactical pause, Pause on surprise attack and Pause while command/tool menu is open settings, plus Action/Tactical/Careful presets. Keep these separate from difficulty and ordinary options/focus/disconnect holds. Show a distinct live-orders state when simulation is running; display why time stopped and any remaining resume blocker when paused.

The planner includes the player and eligible companions, known targets/positions, projected uncommitted costs, one pending order per actor, Clear, Resume and Settings. Input generation/focus rules prevent paused presses from firing or earning perfect grades. An unknown attacker stays unknown. The reticle shows frozen authoritative state and labels a proposed target as pending. Unsafe paused saves say that natural safety requires resuming; save completion never auto-resumes gameplay.

ENG.26/UI.17 deliver localization and separately versioned preferences/layout/input recovery; UI.18 delivers Save Browser/conflicts/recovery; UI.19 delivers map, services and notification history. User settings hold requested preferences; Core records the effective permitted pause overlay. Resetting UI preferences cannot rewrite a campaign, clear surprise suppression, dismiss an active safety hold or acquire author privileges.
