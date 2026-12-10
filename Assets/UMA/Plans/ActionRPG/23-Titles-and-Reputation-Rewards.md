# Titles, Recognition, and Earned Identity

[Index](README.md) · [Stats](04-Stats-and-Progression.md) · [Social systems](09-AI-Companions-and-Factions.md)

## Purpose and boundaries

Titles make accomplishments visible and connect identity to gameplay and social response. The system supports heroic, professional, political, notorious, secret, and humorous titles. A title can matter mechanically, narratively, cosmetically, or through several channels.

Titles owns acquisition, ranks, revocation, equipped title slots, display choices, and effect-source reconciliation. Stats owns numerical results. Social owns who recognizes a title and how factions/NPCs react. Narrative owns the deed/fact that qualifies a character. Keeping these responsibilities distinct prevents a title from becoming an unexplained global reputation flag.

## Definitions and runtime state

TitleDefinition includes ID, localized name/description, icon, category, acquisition condition, award frequency, rank thresholds, visibility/discovery rules, equip group/cost, mutual exclusions, passive/active grant bundles, recognition tags, revocation conditions, historical-memory policy, and presentation.

CharacterTitleState includes earned titles/ranks, acquisition operation and evidence IDs, acquisition date, active/equipped set, displayed title, revoked records, and source grant IDs. Earned, equipped, displayed, recognized, and revoked are separate concepts. Hiding a display label does not silently remove a mechanical effect. Displaying a title does not force every NPC to know its history.

## Acquisition and revocation

Acquisition can be explicit quest reward, threshold achievement, faction appointment, witnessed deed, or discovered secret. Conditions use the shared rule context. Award operations deduplicate by character, title, and award/rank policy. Rechecking a completed quest on load cannot grant another permanent bonus.

Ranks can improve grants, unlock scenes, or change display names. Rank-up replaces the previous rank's source bundle transactionally. A repeatable title-progress source specifies cooldown/category caps to avoid farming an accidental infinite event loop.

Revocation rules distinguish losing office, violating an oath, and voluntarily unequipping. Revocation removes active/passive grants according to definition policy and records history. NPCs may remember a former title even after its benefit ends. Clearing historical memory is a separate explicit operation, not a side effect of removing a bonus.

## Effect and stacking model

Passive grants apply while earned and valid; active grants apply only while equipped; display-only titles grant neither. Source IDs are stable per character/title/rank/grant entry. Reconciliation compares the desired source set with Stats/Abilities/other grant owners and adds/removes only the difference in one transaction.

Equip groups define slot count, exclusivity, and cost. Reference profile has one active heroic-title slot. Other profiles may support several title categories; the UI declares supported limits. Mutually exclusive titles can remain earned history while only one is active, or the definition can prohibit earning both. The author chooses the rule explicitly.

Grant effects may modify stats, unlock abilities, adjust allowed vendor pricing, change dialogue eligibility, or provide faction access. A social reaction is evaluated against NPC knowledge and current state; it is not an unconditional effect broadcast to every actor.

## Skills, handling, and proc grants

Titles may grant executable skills, passive status leases, stat-driven handling bonuses, and eligible-hit trigger bindings as well as flat modifiers. Use the same source-grant transaction as equipment/progression. Example: a Sharpshooter title changes Dexterity or an explicit aim parameter modifier, and the actual Aiming solver and UI reticle both reflect it. An Arc Warden title may grant **On eligible melee hit → activate Spark**, with an explicit chance, internal cooldown, resource policy, target, and auxiliary/full-body action channel. Earning the title alone does not activate an equipped-only benefit.

Unequipping/removing a title withdraws future trigger eligibility but preserves already committed costs, damage attribution, and cooldown/attempt ledgers. Pending jobs follow their declared source-required/commit-snapshot lifetime; they cannot gain an undocumented exemption from revocation. Stable source IDs prevent toggling a title from resetting its proc cooldown. Revoking one title cannot remove a shared ability still granted by progression or another source. [CombatLinks](24-Combat-Integration-Procs-and-Combos.md) and [status lifetimes](26-Status-Control-and-Actor-Lifecycle.md) define these rules.

The title form offers **Stat bonus**, **Handling bonus**, **Grant skill**, **When this hits**, and **Social recognition** templates. Preview shows affected actions and actual aim/damage changes, not only a list of effect IDs. TITLE-08 tests title-driven aim and hit-triggered skills against the same combat fixtures. TITLE-09 toggles/revokes/ranks up the title during pending jobs and verifies stable cooldowns, source cleanup, and retained independent grants.

## Three contrasting examples

| Title | Acquisition | Effects | Tradeoff/history |
|---|---|---|---|
| Stormbreaker | Defeat a lightning enemy using a declared challenge rule | Equipped lightning resistance and an expressive combat cue | Does not grant immunity; rank progress has unique encounter sources |
| Bridgekeeper | Establish safe crossing and protect civilians | Equipped +10 maximum stamina; 10% discount from recognizing vendors; dialogue acknowledgment | History persists after unequip; active discount stops |
| Crown's Quiet Hand | Resolve a faction problem through a concealed political act | Access to clandestine contacts and selected social options | Public discovery can revoke access and change faction reactions; some allies disapprove |

The third example is morally ambiguous because its meaning comes from the act and affected characters, not a universal evil number. It can coexist with a heroic public reputation when knowledge differs between audiences.

The [detailed profiles](Profiles/README.md) add Reach Responder (+10 maximum Focus and recognized civic medical discount) and Wayfriend (+10 maximum endurance and recognized local food discount), while Hearthbound retains Bridgekeeper. All use one equipped mechanical title slot by default, separate display/history, source-owned grants and no resource refill on equip. Acquisition checks actual safe evacuation/route facts, not kill counts. Title and faction/relationship interpretation remain separate, and the profile fixtures verify unavailable audiences and revoked/toggled sources.

## Authoring workflow

Characters → Titles → New asks for the accomplishment, recognition audience, and whether effects are passive, equipped, or cosmetic. The form then exposes acquisition, ranks, grants, presentation, and revocation. Inline reference creation can add a condition or existing effect bundle without leaving the workflow.

```text
Bridgekeeper    [Overview] [Acquisition] [Effects] [Recognition] [Test]
Earn: safe crossing AND civilians protected
Active slot: heroic_title (1)    Display: player selectable
Grant 1: maximum stamina +10     Source: generated per character/title
Grant 2: vendor price x0.90      Requires vendor recognizes Bridgekeeper
On unequip: remove active grants; keep earned history
[Acquire twice] [Equip/unequip] [Revoke] [Reload fixture]
```

Preview selects a character and NPC audience. It shows before/after stats, effective vendor quote, eligible dialogue, and knowledge requirements. A validation warning identifies benefits with no visible explanation or a title condition that can trigger itself through its own grant.

## Player UI and persistence

Character → Titles separates earned, undiscovered hints, active, and historical/revoked titles. The player can inspect exact mechanical effects, equip conflicts, acquisition story, and known social implications without spoilers. Unearned secret titles can be omitted entirely.

Save title state and evidence/source identities. Rebuild grants from ownership on load rather than adding a bonus again. If a title definition is removed, required effect content follows the package compatibility policy; a recoverable historical label can remain only through an explicit migration/fallback. Never leave a permanent modifier after its owning title disappears accidentally.

## Performance, failure cases, and acceptance

Evaluate acquisition conditions on relevant committed events or changed dependencies. Do not scan every title for every character every frame. Cache earned-title lookup and recognition tags; invalidation follows title/knowledge revisions. The index must support thousands of title definitions even if few are active on one character.

TITLE-01 earns Bridgekeeper through the quest and retries without duplication. TITLE-02 equips/unequips/reloads and sees exactly one +10 source. TITLE-03 recognizes the title only for eligible NPC knowledge. TITLE-04 revokes an active title without erasing historical dialogue unless configured. TITLE-05 resolves mutually exclusive equip groups atomically. TITLE-06 rank-up replaces effects correctly. TITLE-07 prevents self-triggering acquisition chains and repeated-progress exploits. P2/M3 includes the actual Titles owner, codec, grants and runtime UI via ENG.24/UI.07; P3/M5 adds Narrative acquisition/Social recognition. The first title fixture cannot depend on a service deferred to P3. Larger identity systems remain P4.

## Tactical pause and recognition invariants

Title queries remain available while paused, but acquisition, equip/revoke, source reconciliation and recognition consequences are gameplay operations. They cannot be committed by browsing the planner or through an unscaled callback. A title's damage/aim/proc grant keeps its existing source identity and cooldowns across pause; no free capacity or stamina refill occurs. UI.07 supplies the M3 title editor and HBW.05/UI.12 its M5 recognition integration, with the same owner-held grant keys used on load.
