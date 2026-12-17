# Dreamspace • Habitantes de Nytherra

Standalone NPC package for Unity 6, tested with Unity 6000.7.0f1 and URP. The dialogue is in Brazilian Portuguese. No scene, input bindings, navigation mesh, player spawn, external accounts or network requests are included.

## Try it without editing a map

In Unity Package Manager, use **Install package from Git URL** with

```text
https://github.com/Royaleggg/Dreamspace.git?path=/game/UnityNPC#codex/nytherra-npcs
```

For local development, install the package from disk using this folder's `package.json`. Open **Dreamspace → Habitantes de Nytherra**, choose Pip, ask about the bottles, then visit Mara. Watch the new choices, trust and rumors. Rotate the 3D model with the slider. **Nova simulação** resets just this window's temporary history.

## Map handoff

Add **Habitante de Nytherra** (`NpcActor`) to an empty GameObject at foot height, local +Z facing the visitor. Enter an ID in the Inspector. A model appears in Play mode. Disable **Generate Model** to supply your own art. The component doesn't move the anchor. Add your own collision shapes if desired. Keep interaction sightlines clear. The 3.2 m default is measured from the visitor's eyes to the actor's face.

| Area suggestion | IDs |
| --- | --- |
| Village | `sera` Seravin, `pip` Pip, `mara` Mara, `tess` Tessaly, `bol` Bolin, `van` Vandrel |
| Forge, coast and forest | `bor` Borim, `lyra` Lyra, `ayl` Aylin |
| Royal court | `king` Aldric, `vela` Vela, `cain` Cain, `sorel` Sorel |
| Ruins and optional castle | `dusk` Dusk, `kleen` Kleen, `less` Lessinor, `iss` Issinor |

The map team controls visibility, time and fog triggers. Lessinor belongs by the ashes, Issinor by the orchestra steps. The latter is seated. No specific coordinates are required.

## Runtime interface

Reference `Dreamspace.Npcs` and import the namespace of the same name. Share one memory across NPCs per local save slot. Keep separate memory instances for distinct visitors. For an existing input/UI layer:

```csharp
var memory = NpcSave.Read(slot);
var talk = actor.Talk(eyes, visitorName, memory);
if (talk != null)
{
    talk.Answered += _ => NpcSave.Write(slot, memory);
    // Present Greeting, Line, Options. Pass the selected NpcChoice to talk.Choose(choice).
    // Refresh after each valid choice. Close at talk.Ended or actor.Closed.
}
```

Call `actor.Leave()` when cancelling. Persist again on leaving to include visits without answers. A pure `new NpcDialogue(id, visitorName, memory, localTime)` also works without a GameObject. Supply your own clock for deterministic simulations. The Chronicle is in `memory.LatestRumor("chronicle")`. Working hours affect greetings and `OpenAt`. Story conversations remain available after hours.

These are authored stories with local memory. The package does not run a language model, synthesize speech, handle player input or synchronize multiplayer state.

## Verification

With the package installed and Unity Pipeline running, from the Unity project run the following command with the absolute path of the test file in this checkout.

```text
unity command script run --file "<checkout>/game/UnityNPC/Tests~/VerifyNpcs.cs" --entry VerifyNpcs.Run
```

The checks cover the roster, 101 dialogue nodes, 201 choices, 45 decision flags, exclusive paths, rumors, calendar dates, trust and Unity JSON serialization. The editor-only portrait sheet was generated for Dreamspace with OpenAI image generation. Sorel uses his 3D model alone.
