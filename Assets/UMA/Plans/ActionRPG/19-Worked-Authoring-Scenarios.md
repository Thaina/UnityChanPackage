# Worked Authoring and Integration Scenarios

[Index](README.md) · [Authoring UI](13-Runtime-Authoring-UI.md) · [Validation](18-Production-Roadmap-and-Validation.md)

These are executable acceptance specifications for future implementation, not records of completed engine tests. Named demo assets are proposed catalog entries; their existence in the current project is not assumed. Prepare source art once, then perform the following workflows with Unity Editor closed.

## A. Animated melee skill: Crescent Cut

**Fixture:** a compatible prepared humanoid, sword socket/profile, slash/recovery clips, a target dummy, 100 stamina, and an existing melee-contact primitive. **Boundary:** new skill content needs no code; new sword art needs import; a new collision solver would need an SDK extension.

1. Open Combat → Abilities → New → Melee technique. Create `demo.ability.crescent_cut` and name it Crescent Cut.
2. Select sword compatibility and a frontal swept-contact profile. Set prepare 0.18 s, active 0.12 s, recovery 0.40 s. Reserve 15 stamina at start and consume at the active-phase commit.
3. Choose the weapon-damage effect and existing Strength scaling. Set one hit per target per swing. Select the imported slash/recovery mapping and semantic weapon socket.
4. In Timeline, set the follow-up input interval [0.30,0.55) s, perfect interval [0.42,0.47) s, required eligible hit, and handoff interval [0.50,0.60) s. Set the separate late dodge-cancel interval [0.50,0.70) s. Show compiled phases of 11/7/24 ticks at 60 Hz. An accepted input token queues Rising Cut until legal handoff; it does not erase spent costs or make an early press valid.
5. Validate socket, clip, damage, and target references. Preview at several render rates. Display contact volumes and the phase trace.
6. Interrupt before 0.18 s: current stamina stays 100 and the reservation disappears. Interrupt after commit: stamina is 85, no second spend occurs, and remaining presentation is canceled according to phase policy.
7. Hit the same dummy with several contact observations during the active window: one damage result. Start another swing: a new activation may hit again.
8. Save draft, publish, close/reopen, equip the ability in a player preview, and repeat.

**Evidence:** ABL-01/02/03, COM-02/03, ANI-01/03, UX-01, COMBO-01/02. Record exact content generation, input timestamps, result trace, and asset catalog lock. Workflow I expands the full chain.

## B. Animated charged spell: Stormlance

**Fixture:** 100 mana, SpellPower 20, a target with Wet and 20% effective lightning resistance, cast socket, charge/release/recovery clips, lightning projectile primitive, prepared bolt VFX/audio. **Boundary:** all behavior uses installed primitives; creating a new chaining algorithm would be programming work.

1. Combat → Abilities → New → Charged spell creates `demo.ability.stormlance`.
2. Set valid charge interval 0.2–1.2 s, release 0.15 s, recovery 0.35 s, and cooldown 6 s starting at commit. Set range/line-of-sight using the targeting preset and make target validity required at release.
3. Set reserve-at-start/consume-at-commit cost to 20 mana. During charge the UI shows current 100, reserved 20, available 80.
4. Add damage `(30 + 1.5 * SpellPower) * chargeFactor`, with chargeFactor rising from 0.5 to 1.0. Add the shared Wet interaction multiplier 1.25; use Combat's lightning resistance pipeline.
5. Pick presentation assets and align release cues to the release-phase start. The authoritative commit is the action phase, not an AnimationEvent.
6. Preview full charge: raw 60, Wet-adjusted 75, resistance-adjusted 60, then shield/health allocation. Mana becomes 80 at commit. No shield fixture means 60 health damage.
7. Remove Wet: expect 48 health damage after resistance. Release at minimum charge: expect 30 against the Wet fixture after resistance. These results use exact example coefficients and whole-damage quantization.
8. Cancel before commit or invalidate target before release: reservation is released, no full cooldown starts, no projectile is created. Cancel after commit: cost/cooldown remain and the released projectile continues by policy.
9. Publish a new damage coefficient while charging. The current cast finishes with its pinned revision; the next cast uses the new one. Compare traces.
10. Give the same ability to an AI fixture and verify identical costs, restrictions, and damage. Save/reload cooldown state after a stable checkpoint.

**Evidence:** RULE-02, STAT-03, ABL-02/04/05/06, COM-01, ANI-02, SAVE-05. This is the canonical cross-module numerical fixture.

## C. Title with mechanical and social effects: Bridgekeeper

**Fixture:** 100 maximum stamina, no equipped title, vendor with standing/title pricing support, and an NPC knowledge fixture. **Boundary:** the title is configuration; an unprecedented social simulation model would require code.

1. Characters → Titles → New creates `demo.title.bridgekeeper` with description and icon.
2. Select acquisition conditions: safe crossing established and civilians protected, evaluated from the quest's proposed facts inside the shared resolution transaction and exposed as committed facts afterward. Award policy is once per character. A failed preparation commits neither reward nor fact.
3. Configure one title slot. Set +10 maximum stamina while equipped; vendor price multiplier 0.90 while equipped and recognized by the vendor. Display choice is separate from mechanical equip.
4. Add a public recognition tag and a dialogue condition example. Earned history remains available for story references even after unequipping, while the active discount stops.
5. Preview acquisition. If the title slot is empty, the profile may offer/perform declared auto-equip; otherwise show an equip choice. Explicitly equip in the fixture: maximum stamina becomes 110.
6. Preview a vendor that knows the title: base 100 minor units becomes 90 before other configured modifiers. An uninformed vendor remains at 100.
7. Unequip: maximum stamina returns to 100 under the resource clamp policy; discount ends. The NPC can still remember the deed. Re-equip/reload: exactly one +10 source exists.
8. Add the title to the quest outcome transaction, validate, publish, and inspect the resulting source ID in the stat breakdown.

**Evidence:** TITLE-01/02/03/04, STAT-04/07, AI-07, ITEM-03, NAR-03.

## D. Branching quest: The Broken Crossing

**Fixture:** prepared settlement/bridge regions, Mara, merchant and successor roles, bridge access/safety facts, enemies/tools, and the three known solution primitives.

1. Story → Quests → New asks for motive, player promise, starting conditions, and changed world state. Enter safe passage and accountability as the central stakes.
2. Add discover-defect objective with current-state/evidence credit. Add alternatives: clear danger and repair, negotiate for tools, or establish a safe temporary crossing through world interactions.
3. Bind roles and define merchant-death/hostility fallback. Link objectives to domain facts instead of exact interaction animations.
4. Add outcomes for safe repair, temporary access, and unresolved danger. Add the once-only supplies/title reward to eligible outcomes.
5. Add a dialogue choice about exposing negligence. Configure Mara's reaction only after she knows the relevant evidence. Add a later inspection consequence with its own operation ID and reminder beat.
6. Open History Simulator: test bridge repaired before acceptance, merchant dead, player hostile to the merchant faction, companion absent, and repeated completion events.
7. Play each solution. Verify journal text, world state, reward claim, title state, and relationship interpretation. Repeat resolution input and reload: rewards remain singular.
8. Save during a conversation, interrupt, then skip on replay. Confirm the same checkpoint outcome and no duplicate relationship change.

**Evidence:** NAR-01 through NAR-06, WORLD-03, SAVE-04. The authoring report lists unreachable branches and known untested state combinations rather than claiming exhaustive narrative coverage.

## E. Companion friendship and romance: Mara

**Fixture:** the quest above, Mara's companion definition, relationship dimensions, memories, and prepared dialogue/scene assets. **Boundary:** dialogue and transitions are content; high-quality new performances require writing, voice, and animation production.

1. Story → Relationships → New arc selects Mara and directed player-pair rules. Enable trust, respect, affection, explicit intent, and commitment.
2. Create friendship beats for shared repair, principled disagreement, and her decision about staying in the settlement.
3. Add optional interest expression after trust ≥35 and the kept-promise milestone. Require an explicit player choice and Mara's authored mutual response before entering courtship.
4. Create a commitment scene requiring resolved mentor conflict. Link its checkpoint to an atomic agreement operation. Add rejection and return-to-friendship responses.
5. Add two post-commitment beats about an independent project and a later absence/reunion. Give friendship the same engineering utility unlock; romance adds distinct scenes and recognition.
6. Simulate honest disclosure, concealment followed by discovery, respectful disagreement, repeated gifts, explicit rejection, and absent/dead companion state.
7. Verify repeated gifts do not grant the unique promise milestone. Ordinary supportive dialogue does not set romantic intent.
8. Interrupt immediately before and after commitment, save/reload, and inspect the agreement. Exactly one agreement exists after commit; none exists before it.
9. Preview descriptive player UI and full author diagnostics. Confirm that player-facing text does not reveal private motives before the story communicates them.

**Evidence:** REL-01/03/04/05/07, NAR-04, UI-03. A later content pass implements breakup/reconciliation and tests REL-06 before claiming full arc completion.

## F. New derived stat and understandable UI

1. Characters → Stats → New creates Vitality, baseHealth, healthPerVitality, and Maximum Health using typed units. Select a template where applicable; content IDs are generated once.
2. Build `baseHealth + Vitality * healthPerVitality` using typed slots. Enter fixture values 100, 12, and 8. Preview 196.
3. Add coat +20, trait +10%, and blessing ×1.05 through distinct source grants. Preview 249.48 and display 249.
4. Interface → Character Sheet adds the registered stat-row widget bound to the Maximum Health query, with an Inspect action opening the shared breakdown.
5. Change Vitality to 13 in a paused fixture. Confirm dependency invalidation and the new result `(100 + 104 + 20) * 1.10 * 1.05 = 258.72`.
6. Deliberately reference Maximum Health from Vitality's own derivation. Publication fails with the cycle path. Undo repairs the draft.
7. Publish, reopen, change locale/text scale, and inspect the player sheet. Source contributions remain clear and consistent.

**Evidence:** STAT-01/02, RULE-01/02/05, UI-03/04, UX-02. No enum or C# change is required for the new stat.

## G. Three profiles from one framework

Use the full [profile library](Profiles/README.md), with [Hearthbound](Profiles/Hearthbound/README.md), [Frontier Company](Profiles/FrontierCompany/README.md), and [Wildsong](Profiles/Wildsong/README.md) definitions, layouts, opening content and validation. Each has a separate campaign namespace and eight linked plans. Test creation/retry, exact XP/attribute/talent budgets, permanent tools, evidence, difficulty and required-provider validation using [29](29-Starting-Profiles-and-Campaign-Contracts.md). Core `demo.*` fixtures remain unchanged numerical references, not accidental shared story identities.

Create Hearthbound, Frontier Company, and Wildsong from Project → Profiles. Choose installed modules first, then content presets. Hearthbound enables melee commitment and investigation. Frontier Company enables ranged/cover, two squadmates, shield types, and tactical pause. Wildsong emphasizes traversal/material rules; construction remains disabled until its independent gate passes.

Each profile gets a small representative encounter, quest/relationship variant, UI arrangement, and save slot. Profiles may choose distinct balance and content without sharing inappropriate lore. Build each from the same code modules and compare manifests. Confirm that disabling construction or UMA removes actual dependencies, not just menu entries. Changing a profile that affects save semantics starts a new campaign or requires an explicit migration.

**Evidence:** CORE-01, CHAR-01, SDK-04/07, SAVE-03. The success criterion is different player decisions and coherent presentation, not simply different colors and damage values.

## H. A sword hit activates or releases a skill

**Fixture:** Crescent Cut, a target with sufficient health, a separately authored Spark auxiliary ability, and an armed spell variant using imported clips. Set chance to 100% for correctness tests and separately test the configured 20% chance using a recorded roll sequence.

1. Combat → Action Links → When this hits selects the sword's outgoing eligible HitConfirmed outcome, hit target, once-per-attack-group scope, and exclusion of proc/periodic/reflected/friendly origins.
2. Choose **Activate skill → Spark**. Select an explicit free auxiliary profile, two-second internal cooldown, source required until child commit, and a 0.25-second job deadline. Preview its full explanation; the ordinary Stormlance profile still costs mana and has its ordinary preparation.
3. Strike a multi-collider target. Expect one parent hit, one recorded roll/attempt, one job, and one Spark activation no earlier than the following simulation tick. Crit does not create a second proc. Block/immune/miss does not qualify under this preset.
4. Change to a normal costly child with insufficient mana: parent damage remains committed, no child cost is paid, and the trace names the rejection. Create two pending jobs sharing an internal cooldown and verify the second revalidates eligibility at commit.
5. In a separate binding select **Release armed skill**. Arm the prepared variant with a 20-mana reservation and a compatible channel allowing a sword attack. Hit after readiness; the existing activation releases once, consumes 20 once, and emits its configured presentation. A second hit cannot release it again. Hit before readiness, stun, or expiry follows the configured rejection/cleanup policy.
6. Toggle the item/title granting the binding; its cooldown remains. Publish mid-chain and verify the pinned job/action revision. Request a save between hit and dispatch using the declared checkpoint/suspend fixture; the job/roll is neither lost nor repeated.

**Evidence:** LINK-01 through LINK-06, ABL-08/09, ITEM-09, TITLE-08/09, SAVE-10, UX-08/10. All content editing occurs in runtime forms.

## I. Three-step timed combo with deliberate failure cases

1. Combat → Combos creates Crescent Cut → Rising Cut → Storm Finish using plan [24's canonical timings](24-Combat-Integration-Procs-and-Combos.md). Use source-relative intervals, explicit destination costs, same-life target continuity, and hit evidence before handoff.
2. Record Heavy at 440 ms after Crescent Cut starts. Expect perfect grade, a retained accepted token, and Rising Cut at 500 ms if target/resources/channels remain valid. Press Heavy at the middle of Rising Cut's own perfect interval to request Storm Finish.
3. Replay Crescent inputs at 280, 300, 419.999, 420, 469.999, 470, 549.999, and 550 ms. Expect respectively invalid, standard, standard, perfect, perfect, standard, standard, invalid. An early raw-buffer entry does not earn success. Each input is consumed at most once.
4. Repeat with miss, parry, target leaving range, insufficient stamina, silence where relevant, stun, emergency dodge, and a conflicting full-body proc. The trace identifies the chosen branch/priority and preserves committed costs and legal recovery.
5. Replay the same timestamped history at 30/60/144 fps and injected render hitches; compare acceptance/grade, not visual frame numbers. Test slow motion, hit stop, haste, controller disconnect, and modal takeover with their named input/clock policies.
6. Publish and reopen. Edit the chain in the list/form alternative, undo the complete edit, and verify the timeline and compiled definitions agree. Test independent primer/detonator interaction with two companions; only one consumes a single-use token.

**Evidence:** COMBO-01 through COMBO-07, ANI-08, LIFE-06, UI-09, UX-08/09. Player tests EXP-06 assess whether timing success and failure are understandable.

## J. Strength changes damage; Dexterity changes actual aiming

1. Characters → Stats → Strength → Used by → Bind parameter selects melee raw damage. Set weapon base 24 and 2 damage points per Strength point, action multiplier 1.25, offensive snapshot at commit, and target armor 50. Compare Strength 10/30: raw 44/84, post-action 55/105, final 37/70. Verify actual health loss, preview, and tooltip under those assumptions.
2. Combat → Aiming → Dexterity stabilizes aim selects the bounded settle/sway formulas in [25](25-Aiming-and-Stat-Driven-Handling.md). Compare Dexterity 10/30 using the same inputs/seed: settling 0.80/0.48 seconds, base sway bounds approximately 1.071429/0.681818 degrees.
3. In the pure solver, 0.24 seconds gives normalized progress 0.30/0.50 and dispersion half-angle 2.175/1.625 degrees. In the actual 60 Hz run, sample at 15 ticks (0.25 seconds): progress 0.3125/0.520833333 and half-angle 2.140625/1.567708333 degrees. Fire repeated recorded shots; shot direction, cone, and UI Toolkit projection agree. The wobble is physical aiming state, not unrelated decorative cursor movement.
4. Move into nearby muzzle cover while keeping the camera reticle over the target. Show obstruction and the declared blocked-shot result. Change FOV, viewport, panel scale, and cosmetic shake; project the same authoritative model correctly.
5. Apply a Dexterity buff while aiming: change the declared parameter at the next tick while preserving normalized aim progress. Unequip it and verify the reverse without a sudden aim reset or duplicated source. Compare a title-granted handling bonus through the same query.
6. Attempt a seconds-plus-damage formula and an unregistered consumer; publication fails with a field-level reason. Undo, publish, reopen, and inspect the player stat/item explanations.

**Evidence:** STAT-08/09, AIM-01 through AIM-08, COM-09, UI-08/10, TITLE-08, UX-08/10, EXP-07.

## K. Boss, statuses, defeat, and campaign continuity

1. Build the bridge guardian with the [encounter phase template](27-Encounters-Bosses-and-World-Continuity.md): readable sweep, armored phase, primer opportunity, and recovery window. Assign validated actor build/moveset/rig/aim/hit-zone profiles.
2. Apply two overlapping control/status sources; remove one and verify the other still applies. Refresh a periodic status before expiry and verify no extra pulse at the exclusive end tick. Stun during a combo and revive from downed state; claims and unrelated effects remain consistent.
3. Defeat the guardian with a mixed-damage attack/linked skill while multiple colliders report contact. Exactly one LifeId defeat credits loot/XP/objective progress. Save before objective dispatch and restore the durable inbox. Changing phase or reloading the region does not restore rewards.
4. Fail the encounter and retry the selected checkpoint policy. Verify inventory, quest facts, relationship memories, proc/loot rolls, and encounter generation remain coherent. Rest/travel during combat or harmful status is rejected by default; a valid rest after combat advances only approved calendar systems.
5. Run Mara's scene after the encounter, interrupt with danger, and resume at an authored checkpoint without duplicate agreement or memory. An unwitnessed battle does not grant knowledge automatically.

**Evidence:** STATUS-01 through STATUS-06, LIFE-01 through LIFE-06, ENCOUNTER-01 through ENCOUNTER-08, NAR-08/09/10, REL-08/09, SAVE-09/10/12, EXP-08.

## Completion evidence

For each workflow capture author experience level, task time, help requests, errors/recovery, package hash, runtime build, project/version record, and final observable state. Failures create actionable issues linked to the owning module acceptance ID. These records become the evidence for P3/P4 gates; this plan itself is not that evidence.

## L. Complete profile configuration and optional romance

Open each profile's Runtime Configuration and Coverage map. Verify all enabled entries have a usable editor and actual provider. Change one action, one protection layer, one companion supply/build rule, one world interaction, one scene/romance quest and one UI layout; undo/reopen and activate a candidate in a disposable preview. Confirm publication alone leaves a locked campaign unchanged. Create male/female character fixtures using the matching language and exercise both candidates with either player sex. Play a selected optional romance quest, decline all in another history, and verify that only the optional personal content differs while essential access remains. Use PARITY-01 through PARITY-12; record field-level and target-build evidence rather than screenshots alone.

## M. Optional real time with pause and surprise response

1. In Combat → Pause & Tactics, duplicate the profile policy through UI Toolkit. Configure manual pause and command-menu pause independently, enable surprise auto-pause, select the registered awareness source, one-order-per-actor cap and bounded busy deadline. Inspect inherited clock and authority rules.
2. In Testing, choose the observed-ambush fixture. Start a real action, pause, inspect its frozen reservations/aim/phase, queue an available player action and one permitted ally order, then resume. Verify normal costs, action priorities and once-only results.
3. Compare an observed windup with an unseen same-tick hit. The former can pause before a later impact; the latter retains committed damage and shows no hidden attacker information. Repeated impacts in the same episode must not repeatedly pause.
4. Add a command-menu hold, then focus/disconnect hold. Resume or closing the menu cannot remove the other blocker. Confirm usable keyboard/controller recovery with 200% text.
5. Request a normal save during frozen recovery. Read the pending-safe-checkpoint explanation, resume deliberately, then capture without canceling recovery. Do not claim full suspend.
6. Undo/redo the policy, save/reopen, publish and explicitly activate it in an isolated session. Select Action and confirm all three tactical settings are off while live orders and the main route still work.

G2 proves forms/isolated control fixtures; G4 proves real player combat/surprise behavior; G6 adds the full Hearthbound party/story flow; G9 repeats selected release cases. Frontier/Wildsong's actual cover/traversal variations wait for M10. [Plan 32](32-Optional-Real-Time-Pause-and-Surprise.md) supplies PAUSE-01 through PAUSE-24; no partial fixture is a full three-profile pass.
