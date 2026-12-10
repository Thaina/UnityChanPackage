# Animation, Audio, VFX, and Cinematic Presentation

[Index](README.md) · [Abilities](05-Abilities-Skills-and-Spells.md) · [Characters](16-Characters-and-UMA-Integration.md)

## Purpose and ownership

Make character actions convincing and readable while keeping gameplay timing authoritative. Presentation owns playback graphs, view bindings, audiovisual instances, cue realization, camera requests, and visual cleanup. It does not deduct mana or award quest progress when a clip happens to reach an event marker.

Use a runtime-built Playables animation adapter as the reference approach, with reusable locomotion graphs and action layers. Unity documents Playables as a programmable graph API; the specific mixer, rig, and transition design below is a proposed implementation requiring a P0 build proof. [Unity 6.3 Playables](https://docs.unity3d.com/6000.3/Documentation/Manual/Playables.html).

## Data model

AnimationSet defines rig compatibility, locomotion clips, weapon/stance variants, transition profiles, masks, additive clips, action mappings, contact markers, and fallback mappings. ActionPresentation binds semantic phases such as prepare, release, impact, and recover to clips and cue lanes. RigProfile defines semantic sockets, bone bindings, body limits, IK support, and facial channels.

Cue definitions include stable cue ID, semantic channel, asset reference, trigger timing, attachment, spatialization, priority, lifetime, cancellation policy, intensity, and fallback. Audio cues additionally define mixer route, variation pool, concurrency group, and subtitles where appropriate. VFX cues declare pooling and stop behavior. Haptics/camera cues have reduced-intensity alternatives.

Runtime state is per-view generation: graph handles, phase presentation time, active cues, loaded asset leases, rig readiness, and ownership tokens. Gameplay action state remains in Abilities; scene progression remains in Narrative.

## Playback composition

The default stack is base locomotion → action full-body/upper-body masks → additive aim/look/recoil → IK/contact correction → facial channels. Mask compatibility is validated by rig profile. A full-body action declares whether locomotion can continue; the motor receives the resulting movement constraint explicitly.

Clip selection resolves body/rig, weapon, stance, ability mapping, and fallback. The resolution trace explains why a fallback was chosen. No new ability should require a new Animator Controller state. A custom animation provider may replace Playables through the adapter contract, but it must preserve phase/cue ownership and interruption cleanup.

Blend profiles specify duration, curve, inertial continuity policy if implemented, and interruption behavior. Motion warping begins with limited target alignment and collision-constrained correction; advanced predictive warping is an explicitly costed extension. Do not label a simple transform snap as production-quality motion matching.

## Timing, root motion, and IK

The ability runner advances authoritative action phases in simulation ticks. Presentation maps that progress onto clip playback. Designers can bind a semantic cue to a normalized clip position during authoring, but publication resolves the intended gameplay timing into the action definition. Playback speed changes follow the shared phase contract.

An authoritative motion/contact-pose provider samples the action's declared motion at simulation rate, supplying root deltas and swept attachment poses before physics coordination. It may evaluate a dedicated gameplay animation stream or prepared motion curves; the chosen P0 implementation must reproduce the approved contact geometry. A visually culled, interpolated, or delayed skeleton cannot supply the only collision poses. The motor constrains requested displacement and reports the result to presentation. The visual adapter compensates within a bounded policy, blends to blocked movement, or interrupts as configured; it cannot move an actor independently.

IK solves aiming, feet, hands, and declared contact points within rig limits. Paired actions reserve participants and anchor placements before starting. Different heights and body proportions are fixture dimensions, especially with UMA. If a required contact cannot be achieved, reject or select a declared fallback rather than distorting the skeleton indefinitely.

Missing mandatory clips block publication. Optional presentation assets can use a visible fallback in tools and an approved fallback in games. If a required asset fails to load at runtime, the action remains unavailable with a structured reason; do not begin a gameplay-critical animation blind.

## Cinematic and dialogue integration

Narrative submits a ScenePresentationRequest containing participants, shot/gesture definitions, dialogue segment, and checkpoint. Presentation supplies completion/interruption results; Narrative decides which story state to commit. Skip resolves to the authored checkpoint and stops outstanding cues. It must not simulate every skipped gesture as a gameplay event.

Conversation layouts support ambient exchanges, framed two-person scenes, and group scenes. Camera coverage, look targets, gesture slots, facial clips, lip-sync asset references, voice lines, and subtitles are data-driven. Automatic lip-sync generation is an external preparation pipeline unless a verified runtime generator is intentionally added. Text-only and missing-voice previews remain usable.

## Audio and visual readability

Route audio through declared categories such as dialogue, player actions, enemies, world, music, and UI. Voice priority and ducking protect dialogue intelligibility. Music states react to committed combat/narrative state with hysteresis to avoid rapid switching. Variation selection uses a presentation random stream that cannot affect gameplay outcomes.

VFX budgets include concurrent particles/lights/decals and silhouette clarity, not only maximum spectacle. Distinguish hostile, friendly, and environmental cues using shape and timing as well as color. Accessibility intensity controls affect camera shake, flashes, motion blur requests, and haptics independently.

## Standalone authoring and player behavior

The animation preview presents actor/rig/weapon selectors, scene ground/contact anchors, a phase timeline, layered playback controls, and missing-mapping diagnostics. Designers edit blend timings, cue attachments, masks from approved catalog entries, and action mappings. New masks requiring asset preparation are honestly labeled; a reusable semantic-mask runtime implementation is a separate SDK feature.

Timeline scrubbing evaluates presentation in a disposable preview session. Gameplay verification uses reset-and-replay so scrubbing backward cannot refund mana or duplicate rewards. A “test interruptions” action enumerates each permitted interruption and checks that graph layers, VFX, sound loops, camera claims, and movement claims return to baseline.

Player presentation exposes no graph concepts. It should communicate readiness, impact, recovery, and state changes consistently with UI and audio.

## Persistence, failure, performance, and acceptance

Save semantic pose/action checkpoints only where explicitly supported. Do not serialize native graph handles. Recreate graphs after load and restore the stable semantic state. Release all leases and cue instances when the view generation changes. A late audio/VFX completion cannot attach to a replacement character.

Budget animated actors by distance and importance; offscreen visual evaluation can reduce frequency while gameplay continues at its declared rate. Pool cue instances, limit voice concurrency, and prewarm common action assets. Body rebuilds and graph rebinding must be scheduled to avoid spikes during active combat.

ANI-01 creates a skill using existing clips without controller editing. ANI-02 verifies game cues once across speed changes and low frame rates. ANI-03 interrupts every phase without orphaned VFX/audio/camera claims. ANI-04 tests short/tall supported rigs and paired scenes. ANI-05 skips/reloads a conversation checkpoint consistently. ANI-06 validates missing/fallback mappings in a player build. P0 Playables and body-rebind spikes; P2 action presentation; P3 dialogue/cinematics; P4 advanced polish.

## Action, combo, and aiming synchronization

The [combo timeline](24-Combat-Integration-Procs-and-Combos.md) displays distinct gameplay phases, input windows, perfect windows, hit-confirm windows, legal handoffs, and presentation blends. Blend duration never extends an input window or creates a second hit. Haste maps cues, input offsets, authoritative motion, and clip progress through the same action-time scale. A cosmetic speed adjustment cannot move gameplay cues. Combo tokens carry the selected edge/grade into the next action so VFX/audio feedback agrees with the accepted input.

Each transition declares compatible source/destination poses, motion continuity limits, facing rules, and full/upper-body claims. The preview tests chained attacks with root motion blocked, target lost, hard control, and changing body proportions. A missing transition must choose a validated fallback or block publication; silently snapping into a large translation is not acceptable. Hard control cancels through Actors/Abilities before presentation starts the corresponding reaction.

Aiming owns gameplay sway, recoil, dispersion, and shot direction. Additive poses and camera effects consume those values. Cosmetic camera shake is an additional presentation channel and cannot apply the gameplay recoil twice. Aim IK follows the resolved target/muzzle direction within declared limits; a visually aligned hand cannot override an obstructed muzzle. Telegraphs identify startup, active danger, vulnerability, and recovery consistently with the actual combat windows.

ANI-07 compares visible, offscreen, low-LOD, and low-render-rate actions for equal contact counts, root-motion constraints, and damage. ANI-08 verifies the three-step combo's accepted grade, handoff, blend, and hit cues agree. ANI-09 verifies gameplay recoil is applied once and reduced camera motion preserves the declared shot model. These are P2 gates, not optional visual polish.

## Profile presentation completeness

The profile feature manifest requires action/weapon/stance/rig mappings for every enabled ability, including companion signatures, guard/counter, crouch, traversal, utility, romance activities and prepared interaction states. Runtime tools select prepared clips/masks/sockets, phase cues, blend profiles and scene shots. Missing mandatory mappings block that release scope. New source clips or native presentation code follow the explicit asset/SDK build boundary; a shipped skill cannot require per-skill Animator editing. See [conformance](30-Profile-Conformance-and-Runtime-Configuration.md).

## Pause-safe presentation and delivery

ENG.21 provides action playback at M4 and scene playback at M5; UI.16 supplies runtime rig/clip/socket/blend/cue/mixer/haptic and scene mappings alongside those handoffs. They are implementation deliverables, not preparation assumed from Unity's animation APIs.

The [pause clock matrix](32-Optional-Real-Time-Pause-and-Surprise.md) freezes gameplay poses, telegraphs, particles, root motion and semantic scene playback. UI fades and permitted music/ambience can continue without advancing a cue or scene checkpoint. Voice/subtitle holds resume coherently rather than completing an unseen conversation. Culling/rebind/async completion cannot advance contact poses, fire missed cues or release actor claims. Remaining hit stop and slow motion are retained beneath global pause; they do not become independent time-scale writers.
