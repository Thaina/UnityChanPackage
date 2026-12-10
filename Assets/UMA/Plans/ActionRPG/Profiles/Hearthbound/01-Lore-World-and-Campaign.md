# Hearthbound — Lore, World, and Campaign

[Overview](README.md) · [Quest details](04-Quests-Companions-and-Romance.md) · [Blockout](06-Opening-Slice-Content-and-Validation.md)

## World premise and boundaries

The Mereward Marches are a network of river towns protected by hearth compacts: agreements between communities and place-bound presences. A compact binds a recognizable action to a public benefit. Maintain a crossing and the river keeps a ford calm; provide a winter shelter and the hill leaves a pass open. These presences are powerful but local, limited by material anchors and remembered agreements. They are neither omniscient judges nor machines that score morality.

The last war consumed the Marches' timber, engineers, and trust. Reconstruction contracts sold future labor against obligations nobody fully understood. Bellwether's crossing still carries painted assurances of safety while its stones crack underneath. The antagonist is a system of deferred responsibility with identifiable human beneficiaries, not a faceless curse that excuses every decision.

Magic redirects stored heat, motion, or resonance through prepared materials and practiced gestures. Battle spells consume mana and follow actual range, line-of-sight, resistance, and interruption rules. Hearth compacts are authored world agreements, not an unrestricted player natural-language spell generator. A personal promise is not automatically a mechanical oath; only explicitly offered pact interactions create a tracked obligation.

## Recent history

| Relative date | Event | Evidence and continuing effect |
|---|---|---|
| 80 years ago | The first river compact joins two isolated settlements | Original foundation inscription; annual maintenance festival |
| 18 years ago | Road guild codifies inspection seals | Competing seals appear on reused stone; retired inspectors can interpret them |
| 9 years ago | Border war closes the southern road | Refugee families become permanent residents; differing claims to land/work |
| 3 years ago | Reconstruction Office refinances the bridge | Debt ledger, altered maintenance schedule, missing procurement accounts |
| 6 months ago | Unusually long fogs interrupt trade | Grain prices and travel routes change; no universal random famine simulation |
| Opening week | A retaining pier moves during the spring market | The player arrives before the town chooses a repair contractor |

Codex entries distinguish observed fact, testimony, local belief, and player interpretation. Contradictory accounts can coexist. Discovering a damaged seal proves tampering, not automatically who benefited from it. Optional lore provides context but never hides essential safety instructions behind a collectible count.

## Factions and institutions

| Group | Public goal | Internal disagreement | Gameplay relationship |
|---|---|---|---|
| Bellwether Assembly | Keep trade and winter access open | Merchant seats want speed; tenant seats want accountable repair | Procurement, safe lodging, public hearings; standing based on known deeds |
| Roadwardens | Maintain reliable routes and inspection records | Some protect the guild's reputation more than the roads | Contracts, training, investigation expertise |
| Hearthkeepers | Sustain compacts and communal shelter | Literal observance versus renegotiation when populations change | Ritual access, practical restoration, no universal church morality meter |
| Reconstruction Office | Honor repayment schedules and fund growth | Audit reformers oppose officials concealing unsafe shortcuts | Financial/political investigations and competing repair bids |
| Reed Families | Protect river livelihood and common access | Older fishers resist traffic; younger workers need market income | Alternative routes, boat knowledge, witness testimony |

Standing runs from -100 to +100 per faction, initially 0 unless a background supplies documented recognition. A background does not give blanket friendship. Thresholds -40/40 unlock hostile/cooperative policy variants, while quest facts and personal knowledge remain separately required. Prices may vary within the economy's explicit caps; essential quest alternatives do not disappear merely because a price rose.

## Regional geography and visual identity

Bellwether sits on the north bank of the River Lorn. East lies the damaged crossing and a toll house; west lies the willow floodplain and an older ferry landing. The north road climbs to an abandoned inspection lodge. South-bank orchards and kiln terraces support the next regional chapter. Roads connect places with social reasons to exist: kiln workers carry mortar, fishers cross before dawn, and caravans wait near the inn.

| Cluster | Narrative role | Mechanical identity | Revisit change |
|---|---|---|---|
| Bellwether | Home, public accountability, downtime | Conversations, crafting, vendors, safe rest | Banners, schedules, prices and public dialogue reflect the bridge decision |
| Reedbank | Whose labor is invisible | Wet surfaces, sightlines, evidence and route choice | Ferry or footpath becomes a meaningful alternate connection |
| Crossing/toll house | Opening convergence | Guardian encounter, repairs, ward controls, confrontation | Safe, temporary, or closed access has distinct persistent presentation |
| Kiln terraces | Cost of reconstruction | Heat/material hazards, vertical combat, labor dispute | Output and ownership change through authored quest states |
| Old North Road | Obligation beyond home | Isolation, stronger enemies, abandoned compacts | Earlier allies provide distinct assistance, never mandatory rescue |

Architecture uses reused masonry, visible braces, limewash, wool and practical metalwork. Wardlight is restrained amber/blue with clear combat silhouettes. Flood danger is communicated by water marks, debris and sound, not color alone. Weather supports atmosphere and material states; it cannot invalidate an active quest through an unannounced calendar deadline.

## Campaign spine

| Act | Central question | Major playable conflicts | Persistent result |
|---|---|---|---|
| I — A Place to Return | What does helping actually require? | Broken Crossing; river labor; roadwarden records | Access, trust, a home base and first public title |
| II — Debts of Shelter | Who pays when an old promise excludes new people? | Kiln labor, displaced households, Mara's mentor, Ilyan's refugee negotiation | Faction alliances, method of repair, companion commitments |
| III — The Account Comes Due | Can institutions be repaired without repeating their harm? | Coordinated failures across compacts; office audit; disrupted supply lines | Negotiated coalition, exposed responsibility or concentrated authority |
| IV — A Promise Kept Differently | What will the Marches protect next? | Restore, renegotiate or dismantle the central compact network | Epilogues for access, governance, livelihoods and relationships |

Final solutions are viable alternatives with costs. Restoration preserves familiar protections but requires continuing labor; renegotiation distributes obligations and creates transition risk; dismantling frees towns from the old network but requires built infrastructure. A single approval score cannot select the ending. Named facts about evidence, allies, repair capacity, and agreed responsibilities determine available approaches.

## Tone, presentation and content rules

Humor comes from recognizable people, stubborn institutions and practical inconveniences. It does not interrupt grief with randomized banter. Violence is consequential but not the only proof of competence. Monsters have readable motives or ecological functions where relevant; human opponents can surrender through declared encounter states. Investigation scenes need an action, a discovery, or a choice rather than uninterrupted exposition.

The player chooses adult appearance, name, male/female presentation and background. Neither presentation choice locks the main story or either planned romance. Mara and Ilyan have authored attraction and consent responses; selecting an interest option can be declined without loss of the complete friendship route. Relationships are grounded in independent work and disagreement, not the player becoming everyone's sole purpose.

Use a lore dictionary with canonical spellings, place pronunciations, faction terms, material tags, date conventions, and localization notes. Speaker notes distinguish sarcasm from literal intent. New lore facts have explicit Narrative ownership and reveal conditions. Writers can add local stories through runtime forms without adding a global singleton or a new C# class.

## Runtime authoring and review

Story → World Bible organizes factions, places, terminology, facts and revelations using the shared registry. A record shows its description, player-facing codex variants, known witnesses, quest consumers, and source assets. World → Regions shows the same places spatially without storing a second copy of narrative truth. A consequence preview switches between safe repair, temporary route and unresolved closure, showing changed objects, schedules, dialogue and journal entries together.

Review each location for a plausible livelihood, an observable affordance, a decision, a changed state and an accessibility route. Review each major promise for who made it, who knows it, who benefits, its exact mechanical obligation, how failure is detected, and an honest recovery path. Do not imply a simulated legal system beyond those authored contracts.
