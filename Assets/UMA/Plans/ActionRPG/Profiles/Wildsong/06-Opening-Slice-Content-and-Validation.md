# Wildsong — Opening Slice, Content, and Validation

[Overview](README.md) · [Tool rules](03-Combat-Skills-and-Equipment.md) · [Shared validation](../../18-Production-Roadmap-and-Validation.md)

## Valley blockout

Plan an approximately 800×800 m valley with a maximum opening elevation difference of 80 m. Coordinates are local planning meters, +X east/+Z north and Y elevation; they are not existing scene placements. Prepare terrain, navigation and source assets once, then configure places/routes/encounters/materials through runtime tools.

| Location | Anchor (X,Y,Z); footprint | Purpose |
|---|---|---|
| Brindlecross green | (0, 10, 0); 90×80 m | Arrival, public discussion, food/workshop and safe rest |
| Bell mound | (70, 25, 60); 55×45 m | First observations, wind ribbons and route marker |
| Training launch | (−80, 40, 80); 35×30 m | Safe approach to a landing at Y10; separate steady-glide and deployment-transition fixtures |
| High Meadow | (−220, 70, 200); 160×120 m | Optional traversal route, readable gusts and ground alternative |
| Orchard vanes | (210, 35, 160); 120×100 m | Social access, controlled wind alignment, competing livelihood |
| Hollow Mill | (230, 10,−130); 130×100 m | Weight/heat/tether route, guardian, controls and Neri scenes |
| Murmur Grove | (−180, 15,−180); 160×140 m | Alternate evidence, guardian interpretation, material encounters |
| Reed Basin | (40, 0,−260); 160×120 m | Wet/route consequences and safe inspection anchors |

```mermaid
flowchart LR
    Village[Brindlecross] --> Bell[Bell mound]
    Bell --> Launch[Training launch]
    Launch --> Meadow[High Meadow]
    Bell --> Orchard[Orchard vanes]
    Village --> Grove[Murmur Grove]
    Meadow --> Mill[Hollow Mill]
    Orchard --> Mill
    Grove --> Basin[Reed Basin]
    Basin --> Mill
    Mill --> Village
```

Every critical destination has a prepared ground/low-resource alternative, although optional discoveries may reward advanced traversal. Main paths are at least 2.5 m wide with camera-safe turns. The training landing is at least 20×20 m and clear of damage volumes. The analytical no-wind fixture starts fully deployed at (−80,40,80) and travels east to (−20,10,80), exactly 60 m. The playable tutorial starts from the supported launch and validates the actual 12-tick deployment and approach trajectory within that broad landing; it cannot assume the analytical starting state. Tutorial fall recovery uses the last reached safe anchor, never the undiscovered far bank.

The mill's weight puzzle uses two tagged small objects and one platform threshold, with an alternate hand-operated mechanism available through inspection/repair. Losing a crate has an authored reset/replacement that costs no unique irreplaceable item. The game does not require general construction, realistic rope dynamics or a buoyancy simulation to solve this opening.

## Pacing and discovery

0–15 minutes: arrive, choose identity, hear the silent bell and meet residents.15–35: observe material/wind clues and learn the safe launch.35–70: choose meadow/orchard/grove approach, experiment with one new rule and meet optional Lark.70–110: resolve mill access and guardian through tools, combat or a technical approach.110–150: agree on allocation, demonstrate the route, receive recognition and share a quiet activity. Targets are tested through observed play; they are not mandatory pauses.

The first Wind Pulse moves a readable light object, the second solves an actual choice. Rain/heat tutorials show a reversible consequence and a correction before adding dangerous propagation. The notebook records observed failures without calling the player foolish. A player who chooses ground routes still learns tools and receives full critical-path rewards; mastery is not measured only by jumping accuracy.

## Minimum content and presentation

Opening content includes eight place records, three critical-route variants, four backgrounds, six stats and behavior bindings, 18 path nodes, the 16 action/tool entries, three required permanent tool families plus glider attachment, staff/sling/wraps, meals/seeds/salve/ingredients, four enemy roles including guardian, one main quest, three side/recovery stories, Lark and Neri identities, supporting council/orchard/grove roles and a Wayfriend title.

All story-tool source grants and fallbacks must exist before opening play. Advanced talents may be present for authoring tests but are not awarded to a legitimate L4 player automatically. Expanded pack adds the second seasonal route, Neri's combat recruitment, full personal quests/commitments and two post-commitment beats per romance. Future construction adds a separate profile/content variant and dependency closure, not invisible assumptions in existing route data.

Animation requires walk/run/stop/turn, jump/fall/recovery, prepared climb entry/loop/exit, glider deploy/bank/exhausted/landing, Leaf Lift, tether/tool use, staff chain/handoffs, sling, elemental skills, reactions/downed/revive, eating, cooperative tasks and dialogue poses. VFX wind direction must agree with actual force; watery effects must not imply unbounded real fluid. Audio supports bell/wind landmarks with captions and visible equivalents, clear enemy tells, voice priority and distinct failed-tool feedback.

## Economy and state fixtures

Start with 80 leafmarks, three meals, twelve plain seeds and two ember seeds. Successful opening agreement awards 60 leafmarks and 360 total milestone XP. At level 4, allocated attributes total 66 and earned/start talent points 5. Two unique optional caches each grant six plain seeds. Reentering the grove, moving a weight repeatedly, cooking for the same scene or respecing cannot repeat these grants.

Persist material state changes, destroyed/replaced props, weight-platform state, wind-vane setting, route discovery, safe anchors, airborne token where supported, story-tool grants, evidence/interpretation/public knowledge, companion availability, title and relationship scene state. A normal safe checkpoint waits for active motion/reactions to settle naturally; it does not rescue the player from a fall on demand. Full airborne suspend requires the certified traversal codec or remains unavailable.

Safe checkpoints occur after arrival creation, successful training-route grant, mill/grove resolution and public agreement. Ordinary lethal defeat restores the complete checkpoint generation. An explicit local nonlethal fall recovery deducts 20 HP by default, returns to the last reached permitted anchor, preserves spent consumables/resonance and does not reset an airborne token until its genuine grounding condition is met. If the deduction would be lethal, use the normal defeat policy. Recovery cannot be a fast-travel exploit across locked routes.

Companions enter Downed for 30 s; a 2 s treatment within 2 m consumes one berry meal from the helper and restores 30% health. If no legal rescue occurs, they become encounter-unavailable and recover at the next safe authored regroup point, with custody preserved. No random combat event permanently deletes a romance. Authored permanent absence uses alternate story/tool roles.

## Combined load fixture

Representative play includes player, one optional companion, up to 8 active hostile creatures, 24 small physical interactables, eight simultaneously exposed material targets per area tool, and one bounded environmental chain. A stress fixture separately reaches the configured root/fan-out caps. Nearby village residents may use reduced simulation, but material and narrative changes must persist across tier transitions.

All of this consumes the shared CPU/physics/animation/UI budgets. Measure landing/collision stability, tool targeting, low-LOD hit poses, streaming and long preview sessions together. Construction is excluded from this baseline and has its own 20/100-piece fixtures only when that separate capability is selected.

## Profile acceptance suite

WS-01: create all 60-point backgrounds, verify default 160 health/100 endurance/90 resonance, and prevent duplicate tool/inventory grants on retry.

WS-02: actual staff damage is 26 at Might 10 and 51 at Might 30 against armor 20; Dexterity changes actual sling settling/sway with matching reticle.

WS-03: correct staff chain timing spends 38 endurance, leaving 62 with regeneration suppressed; perfect follow-ups against armor 20 produce 37 and 51. Early/late/held input never fabricates success.

WS-04: arm Resonant Seed then release it through one eligible hit, once; compare with an independent chance-based Windchime proc and verify costs/ICDs/source loss.

WS-05: starting fully deployed in steady no-wind glide at 30 m above the landing plane lasts 10 s, travels 60 m and costs 60 endurance. Separately test actual launch/deployment and ceiling-blocked Leaf Lift, exhaustion, landing, pause and genuine 2 s grounded reset without infinite flight.

WS-06: push/tether a supported object, reject heavy/blocked/unsupported targets, race actor movement claims and remove a target without orphaned constraints.

WS-07: run heat/moisture/ignition/Wet examples and three 6-damage Burning pulses at 1/2/3 s with no pulse at 4 s; repeated refresh/dispel and scene reload preserve pulse policy and ancestry limits.

WS-08: finish the critical route solo, at minimum legal stats, without expendable ember seeds and with a missing crate. Optional companion absence and declined romance do not block completion.

WS-09: complete each safe allocation variant for 360 XP/60 leafmarks once; world path, bell, knowledge, title and later maintenance obligations match the selected outcome.

WS-10: play friendship/explicit interest/rejection for Lark and Neri; expanded release proves commitment and two continuing beats each. Repeated activities/gifts do not farm unique milestones.

WS-11: save/retry and local fall recovery preserve all required state without recharging air tools, duplicating caches or skipping barriers. Unsupported airborne suspend is rejected clearly.

WS-12: controller-only tool wheel/chords, keyboard-only authoring, 200% text, localization and reduced motion preserve clear material explanations, route guidance and actual aim feedback.

WS-13: validate XP thresholds, 21-point talent cap budget, recipes, all critical tool sources and route capability dependencies; missing traversal provider blocks export.

WS-14: observed players predict and combine at least two known rules, explain one failed tool use, choose a recovery and describe a companion's independent goal.

WS-15: an external designer creates a tool/material/route variation with Editor closed; standalone/AOT/performance/accessibility/rig/save gates pass on the recorded current project before release.

## Release boundary

The opening is accepted as a bounded systemic adventure only after the required traversal/material providers and WS gates pass. Expanded story content requires actual performances, localization, continuation scenes and migrations. Freeform construction and household simulation remain separate products until their own contracts and evidence exist. No cinematic or UI mockup substitutes for a working physical affordance.

## Complete configuration coverage

The [runtime configuration map](07-Runtime-Configuration-and-Coverage.md) completes this plan's inherited defaults, named feature/field editors, companion utility and release proof. Every enabled definition must pass the shared PARITY gates as well as this profile's suite. Character presentation and optional romance gameplay follow the current story plan; the expanded release includes its five romantic quests and two activities per candidate, while the opening retains its explicitly smaller scope.

## Pause-mode scope and acceptance

Repeat pause during glider deployment/steady flight, ceiling-blocked Lift, falling, tether/material interactions, guardian attacks and companion absence. Hold pause beyond the two-second grounded reset and prove no token reset without real supported simulation time. Live tool selection with every tactical setting off remains playable.

The opening manifest includes pause/control, perception/surprise and tactical-order providers plus their runtime configuration/player views. It does not require players to turn them on. Apply PAUSE-01 through PAUSE-24 at the profile's actual supported scope: all eight option combinations, reason ownership, hidden information, input/cost/clock conservation, coherent scene/save behavior and observed usability. A small fixture does not pass another profile's providers or expanded content. [Shared pause plan](../../32-Optional-Real-Time-Pause-and-Surprise.md) contains the exact policies; no full-suspend support is added by this plan.
