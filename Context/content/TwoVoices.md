# Two Voices

Optional Unity prototype. The origin of the transmission remains open.

- **Location and trigger** — Ask Seravin what he sees through the arch, then ask Tessaly about the tickets. Choose “Anything else come through the box?”
- **Character** — Tessaly wants Wren to check a name while protecting her receiver. Wren wants a source independent of the broadcast.
- **Opening line** — “I took this down on the back of a bill for cloves. A man reading a roll of honor.”

| Choice | Response and result |
| --- | --- |
| “Leave the bill with Tessaly.” | She keeps it. Wren has nothing to check. You can return. |
| “Copy both voices for Wren.” | Tessaly singles out the word “good” in “my good coat.” The copy unlocks Wren's question and grants 5 trust with Tessaly once. |
| “Put the scrap away.” | Wren waits. The copy stays readable and no notice appears. |
| “Print a request for another account.” | Wren withholds the coat detail. The Chronicle asks for accounts of Rennard of Hagno. Ask Tessaly what came back. |
| “Seal the copy. Keep his name private.” | Wren seals the copy under two thumbprints. The headline stays unchanged. Ask Tessaly where she hid the bill. |

- **Follow-up** — No deadline. `tess_hagno` preserves the fragment. Either `press_hagno_call` or `press_hagno_hold` grants 5 trust with Wren once and closes both decisions. In the guardian rehearsal, open **G → 6** before and after deciding. The account stays the same and the margin changes. No binding slot is used.
- **Test** — Start a fresh simulation for each outcome. Read the interruption, decline, return and copy. Ask Wren about Rennard. Try “The man reading the roll.” Follow the correction, defer, then return and decide. Check Tessaly and the headline. Revisit Wren to verify the decision holds. [VerifyNpcs.CheckHagno](../../game/UnityNPC/Tests~/VerifyNpcs.cs) also checks reloading.
