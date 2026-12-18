# The tide watch

An optional encounter implemented in the resident prototype. [The archive](Archive.md) records the author's idea of choosing between a Crown contract with board and working independently (#10, lines 5–9). This one tide, the two pay rates, the ferry callers and the five missing names are new material for review. The village can try the idea before anyone commits to a map or a wider economy.

- **Location and trigger** — In the Village of Waters, ask Edric at the registry or Lio the guide about work on the tide watch. No quest, level or time of day is required. Decline by leaving the book on the counter or telling Lio you'll decide later.
- **Characters** — Edric trusts a signed roll more than a head count. Lio knows people by their boots. Nell wants to keep the last recording of her mother. Tamsin has six boards to stretch across two jobs. Bea has five more mouths to feed than Edric planned for.
- **Opening line** — Edric says, “One high tide, three calls. Four bronze a call with the Crown. Your first earns a bunk and supper while you’re on the roll. Lio pays seven, but you’ll sleep under canvas.”
- **The deal** — “Sign me on for four and board.” Edric points to the water stain where your name goes. After one paid call, his bunk and Bea's supper are available. “I’ll work with Lio for seven a call.” Edric writes your name in pencil. Lio will lend a tent after a paid call. Anyone with the money can spend three bronze to rent a bed or two on supper. Each person gets one night's rest and one supper. Both are optional.
- **Changing crews** — Leave or switch between calls. You keep earned pay and all your decisions. Unused board goes back when you leave. Cover under a new arrangement begins with the next paid call. There is no clock, hunger penalty, debt, passive income or repeat pay. Only the three completed calls pay into this local purse. An agreement about future wages with Mara is separate.

<details>
<summary>Choice outcomes and follow-up</summary>

| Player's words | Reply and consequence |
| --- | --- |
| “Get the fish to Bea.” | Nell hears the voices until the lid goes under. Later she listens through the bottom of the boat. |
| “Save the chest. We’ll find another supper.” | Six ferry callers talk over each other. Bea stretches the barley. |
| “I can sling one crystal. Fish and one voice.” | Borim's bell lesson lets you keep the catch and the small blue crystal. Nell's son hears his grandmother calling him to put his shoes on. |
| “Lay the floor. I’ll take a stretcher.” | Children dance on the dry floor. Mara pairs the stretcher crews by height. |
| “Build the ramp. I’ll wring out the blankets.” | A patient gets outside for the first time in a year. The camp goes without a floor. |
| “Use my bunk for the ramp. Lay the floor too.” | Tamsin saves a piece of the headboard. The bunk is gone. You can still pay for a bed. |
| “Five bronze for axles. Copy the soup cart.” | After repairing the cart with Fen and Tamsin, copy its axle for the cots. The six boards go to the camp. Mara takes the long lane past the bakery. |
| “Keep the promised portions. Bake bread for five.” | Bea sends the last five home with a loaf apiece. One returns to ask how to earn a seat. |
| “Divide the pot. Everyone eats together.” | Everyone gets a smaller bowl. Bea hangs five more hooks. |
| “Use my supper ticket to open a second pot.” | Bea opens the stores. The five write back on one napkin. You can still buy a bowl. |
| “Five bronze for fresh supplies. Fill every bowl.” | Bea buys peas. The receipt carries five names on its back. |

**Follow-up** — Ask Edric what went in the register. He adds the forgotten names, the Chronicle reports the extra page and Lio gets a copy. The journal keeps a different account for each set of choices. Tell Nell, Tamsin or Bea you need time before committing to a call. The tide waits. You can leave to study Borim's silver wire or repair Fen's cart. A signed, finished shift still honors outstanding board until you sign out.

</details>

## Rehearsal

Open **Dreamspace → People of Nytherra**. Search for residents by name. Use **New simulation** between runs. This window keeps its own history. The [guardian rehearsal](../../game/UnityPlayer/README.md) uses the player's save instead.

1. Ask Edric about work. Sign on, save the chest with Nell, give Tamsin the bunk and Bea the ticket. Rent a bed and buy a bowl. Ask Edric to read back your pay. Twelve earned, seven left.
2. Join Lio. Ask Nell about one voice, then learn Borim's bell. Save the small crystal. Ask Tamsin about the long lane, repair the soup cart with Fen and Tamsin, then pay for the axles and extra food. Pitch a tent and buy your supper. Twenty-one earned, nine left.
3. Try changing terms. Earn four with the Crown, leave, earn seven with Lio, then take the last call for the Crown. The purse holds fifteen before any purchases. Check that switching back alone cannot restore forfeited board. Try the floor or the ramp and compare a shared pot with bread for five.
4. Read Edric's final page once. Check Lio, Nell, Mara, Tamsin and Bea on a return visit. Reopening an answered call should never give another payment or increase trust again.

[VerifyNpcs](../../game/UnityNPC/Tests~/VerifyNpcs.cs) checks pay, decisions, returns, old saves and interrupted conversations. [TideWatch](../../game/UnityNPC/Runtime/TideWatch.cs) derives the balance from receipts. [NpcJournal](../../game/UnityNPC/Runtime/NpcJournal.cs) reads the visitor's history without changing it. The tent, room, meal and village repairs are represented through dialogue and these records. No structures or actors are placed in the map.
