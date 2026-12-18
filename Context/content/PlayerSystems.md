# Player systems from the design archive

These notes preserve the author's decisions and open questions for future work. [Canon](../CANON.md) governs continuity. Check the [resident](../../game/UnityNPC/README.md) and [player](../../game/UnityPlayer/README.md) guides for playable features.

References use the December 17 archive in the order supplied. Lines start at one and include blanks. **#6** is the game development conversation. **#7** is the grimoire conversation. Several exchanges appear twice in #6. Each decision counts once. The last section separates suggestions from previous assistants.

## Where to look in the game

| Idea | Example in the character packages |
| --- | --- |
| Learning from a craftsperson | [Borim's lesson](../../game/UnityNPC/Runtime/NpcStories.cs) records `bor_bell` when the guardian secures the crystal. The player can ask for a refresher and question Lyra about the sound. |
| Personal recognition | [Borim and Lyra](../../game/UnityNPC/Runtime/NpcRemarks.cs) remember different effects of that same bell. |
| A town paper with consequences | [Wren and Kit](../../game/UnityNPC/Runtime/NpcTrades.cs) handle the missing wages differently depending on whether the player names Orra in print or protects her identity. |
| Training | The [creator](../../game/UnityPlayer/Runtime/Traveler.cs) offers ten schools. The archive describes how players could learn more after character creation. |
| Binding and combining lessons | The [playable grimoire](../../game/UnityPlayer/README.md#try-the-grimoire) lets every guardian bind a starter pattern, earn three more lessons and weave a pair into a single slot. Its rank thresholds and movement effects are provisional. |

## The grimoire

Residents and entities can teach exclusive spells. A player can also find spells while exploring. The book stores discoveries, combines spells into new ones and gains capacity as it levels. Spells range from common to legendary (#6 lines 12885–12890, #7 line 1).

| Player action | Expected result | Source |
| --- | --- | --- |
| Place a card in a slot | Gain its rank-based bonus immediately, even with no creature present. | #6 lines 12908–12911 |
| Remove the card | Its contribution ends immediately. | #6 line 12911 |
| Leave a creature on watch | It can stay out indefinitely without fatigue or a forced return timer. | #7 lines 130, 233 |
| Increase Intelligence | Every 200 points allow one more simultaneous animal viewpoint. The starting count is open. | #6 lines 12885–12889 |
| Map a cave and come back | The same route still works. Modular rooms are welcome if their connections stay fixed. | #7 lines 420, 491, 756 |

The Summoner was conceived as a support and control specialist. An entity might become a friend, negotiate terms, demand a blood pact or submit under force. Breaking an agreement has consequences. Fusion could join abilities alone, join two beings temporarily or permanently, or involve the player directly (#6 lines 12802–12804). [Canon](../CANON.md) preserves companion memories across the player's death.

**Suggested checks for the character team.** Track learned lessons separately from occupied slots. Check that a saved bonus applies exactly once after loading, removing a card restores the prior value, and repeating a conversation cannot duplicate a lesson reward. Keep a full book from costing the player a unique lesson. The archive leaves the fate of a defeated summon open.

## Learning a trade

- **A short apprenticeship counts.** A player can spread lessons over several visits, work a short shift and leave early. A resident can take over during working hours and earns a share. Smiths teach recipes. Players can own businesses, staff a guild desk, manage a shop or sell medicine (#6 lines 5716, 6012, 12993–12999).
- **The order of work matters.** A helmet needs a covering and structure. The order of materials changes its appearance and properties predictably. Optional details can add effects. [Runecraft](Runecraft.md) has its own teacher, Vandrel, and calls for engraving a rune onto a physical object (#6 lines 12993–12999, 13088).
- **One action can teach several skills.** The character earns general experience. A relevant active class earns full class credit, a learned inactive class earns a fraction, and qualifying results can teach a trade. In the author's example, fire cooks the meat of a hunted wolf. The player earns some cooking experience and gets plain cooked meat without seasoning bonuses (#6 lines 7314, 7674–7675).
- **A starting class leaves room to learn.** Players can pursue several classes, subclasses and trades. The author wanted a limit on rapid switching and left its form open. Guilds can post player requests. Players or residents can distribute regularly updated town guides and a newspaper (#6 lines 3602, 6012, 6523, 7675).

## What a resident remembers

Keep a history specific to the visitor. A smith who saw the same guardian win several times has a different reason to greet them than someone reacting to news of a single victory. The author rejected a fixed five-death alarm for every population size (#6 lines 12720, 13345–13346).

Weather affects routines and mood. Family ties, inheritance, fears and personal history can shape a resident's plans. Today's task can conflict with another person's long-term ambition. Residents can recruit the player or join the player's plans (#6 lines 12753–12761).

Residents may speak first when the situation warrants it. In group conversations, use clues such as distance and where the player is looking to work out who should answer. The author also considered short prompts, spoken replies and subtitles for the early game (#6 lines 5526, 5716, 12671, 13060–13061).

## Other decisions that affect the player

| Area | Direction from the author | Source in #6 |
| --- | --- | --- |
| Danger | A defeated boss briefly weakens a region. Stronger creatures may move into an unguarded area. Residents can attract or calm threats. Invasions, disasters and player control affect danger. | 2436, 12908–12913 |
| Combat and recovery | A weapon can intercept a lunging wolf. Harvest useful parts from the creature, with its crystal near the heart. Poison or illness can kill after combat ends. A player keeps their identity and can recover belongings from the body or whoever took them. | 8350–8352, 13018, 13040, 13345 |
| Healing | A healer could learn by treating someone or alter bodies and memories. Divine protection makes rewriting residents exceptional. Seravin remains immune under canon. Rewinding time was floated as an event. | 499, 12932–12934 |
| Society | The crown and council, nobles, royal and town guards, religious orders, merchants and recognized guilds have different interests. Famous teams may be residents or players. Vex's cult was considered as a playable faction in an optional storyline. | 1429, 2764, 13022, 13084–13087 |
| Homes | Players can build with harvested and crafted materials, welcome friends and invite residents to live there. The author envisioned exceptional bounty searches with the structure protected. | 13023 |
| Travel | The main portals reopen gradually. Possible later worlds include farms, arenas, different eras and a contested relic. Portal credits and local metal coins were discussed. Access costs remain undecided. | 2218, 2444–2448, 2764, 3602, 3885 |
| Identity and movement | Vary ancestry, build, skin, faces and scars. Show arms and hands, use two-handed grips and climb physically. Use arm swing or stick to walk, trot and run. Crouch physically or with a button. Jump with a button. | 7314, 9090, 9138, 10756, 14145, 14171–14172 |

## Earlier assistant suggestions and conflicts

- **Summon defeat.** Temporary recovery and permanent card loss both appear in assistant drafts (#7 lines 449, 746, 1260). Neither resolves the author's choice.
- **Book balance.** Proposed slot counts, rank multipliers, deletion rewards, daily ability limits and a hundredfold experience grind came from examples (#6 lines 12899–12903, 14964–14968, #7 lines 1255–1268). The author explicitly rejected difficulty selection (#6 line 12908).
- **Cartography.** Automatic mapping, annotations and flying scouts are possibilities (#7 lines 1145–1152). The firm requirement is that players can rely on their maps. Local threats can change while a route stays familiar.
- **Schedules.** Exact shop hours in #6 line 13239 were a draft. Real-time shifts and flexible work are the author's priorities. The author considered regional clocks and a shared event time (#6 lines 4066, 6012, 12993).
