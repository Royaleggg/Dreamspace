# Dreamspace • People of Nytherra

Meet 17 residents of Nytherra in the Unity Editor. Each has an original 3D model, English dialogue and a memory of your decisions. The package runs locally and was tested with Unity 6000.7.0f1 and URP.

## Try it without editing a map

In Unity Package Manager, choose **Install package from Git URL** and paste this address.

```text
https://github.com/Royaleggg/Dreamspace.git?path=/game/UnityNPC#codex/nytherra-npcs
```

For a local checkout, choose **Install package from disk** and select `game/UnityNPC/package.json`.

1. Open **Dreamspace > People of Nytherra** and select Pip. Drag the slider to rotate his model.
2. Ask whether Mara can use the empty jars. Switch to Mara and look for the rumor and the new dialogue choice.
3. Follow her request to Borim Firebeard, then return to Mara. Watch how her trust changes and check *The Dreamspace Chronicle*.

**New simulation** clears the window’s temporary history. Your game saves stay intact.

## Map handoff

Create an empty GameObject at foot level with its local +Z axis facing the visitor. Add **Dreamspace > Nytherra Resident** (`NpcActor`) and enter a resident ID in the Inspector. The model appears in Play mode. Turn off **Generate Model** to use your own art.

The component leaves the anchor in place. The map team supplies any colliders and navigation. To start a conversation, keep a clear line of sight from the visitor’s eyes to the resident’s face within the default range of 3.2 m.

| Area suggestion | IDs |
| --- | --- |
| Village | `sera` Seravin, `pip` Pip, `mara` Mara, `tess` Tessaly, `bol` Bolin, `van` Vandrel |
| Forge, coast and forest | `bor` Borim Firebeard, `lyra` Lyra, `ayl` Aylin |
| Royal court | `king` Aldric, `vela` Vela, `cain` Cain, `sorel` Sorel |
| Ruins and Forgotten Castle | `dusk` Dusk, `kleen` Kleen Inanis, `less` Lessinor Inanis, `iss` Issinor |

The map team controls visibility, time and fog triggers. In the optional Forgotten Castle encounter, place Lessinor by the circle of ash and Issinor on the orchestra steps. Issinor’s model is already seated.

## Runtime interface

Reference the `Dreamspace.Npcs` assembly and import the namespace of the same name. Load one `NpcMemory` per visitor and save slot, then share it across that visitor’s conversations. In your interaction code, pass the visitor’s eye transform and name to the resident.

```csharp
var memory = NpcSave.Read(slot); // Once per save slot.
var talk = actor.Talk(eyes, visitorName, memory);
if (talk != null)
{
    talk.Answered += _ => NpcSave.Write(slot, memory);
    // Present Greeting, Line, Options. Pass the selected NpcChoice to talk.Choose(choice).
    // Refresh after each valid choice. Close at talk.Ended or actor.Closed.
}
```

Call `actor.Leave()` when the visitor cancels. Save again on leaving to include visits without answers. Read the latest headline with `memory.LatestRumor("chronicle")`. Working hours affect greetings and `OpenAt`. Story conversations remain available after hours.

For a repeatable simulation without a GameObject, use `new NpcDialogue(id, visitorName, memory, localTime)` with a fixed local date and time.

These are authored stories with local memory. The package does not run a language model, synthesize speech, handle player input or synchronize multiplayer state.

## Verification

With the package installed and Unity Pipeline running, run this command from your Unity project. Replace `<checkout>` with the absolute path to this repository.

```text
unity command script run --file "<checkout>/game/UnityNPC/Tests~/VerifyNpcs.cs" --entry VerifyNpcs.Run
```

The checks cover the roster, 101 dialogue nodes, 201 choices, 45 decision flags, exclusive paths, rumors, calendar dates, trust and Unity JSON serialization. The editor-only portrait sheet was generated for Dreamspace with OpenAI image generation. Sorel uses his 3D model alone.
