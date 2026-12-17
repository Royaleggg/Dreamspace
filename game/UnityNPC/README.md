# Dreamspace • People of Nytherra

Meet 31 residents in the Unity Editor. Each has English dialogue, working hours and a memory of your decisions. The package runs locally and was tested with Unity 6000.7.0f1 and URP. [Borim's production notes](../Art/Borim/README.md) cover his three skinned meshes, textures and limitations. Other residents still use temporary visuals.

Borim uses High in the Editor portrait and Auto in Play Mode. Call `NpcAppearance.SetModelDetail(mode, camera)` to override the mode or use a specific viewing camera. The choices in `NpcAppearance.ModelDetail` are Auto, High, Balanced and Low. The package uses the main camera if none is supplied. A missing camera defaults to High. The runtime loads each mesh and atlas on demand, then caches them for that actor. Moving away reduces active drawing cost. Previously viewed assets can remain in memory.

## Install

For local development, choose **Install package from disk** in Unity Package Manager and select [package.json](package.json). To test the branch from Git, choose **Install package from Git URL** and paste this address.

```text
https://github.com/Royaleggg/Dreamspace.git?path=/game/UnityNPC#codex/nytherra-player
```

This package works on its own. For desktop rehearsal, install the [guardian package](../UnityPlayer/README.md) second from the same checkout or branch.

## Try the Editor simulation

Open **Dreamspace > People of Nytherra** outside Play Mode. Press **Ctrl+F** or **Cmd+F** and search by name, ID or profession. Try `smith`, `healer` or `reporter`. Press **Enter** to open the first result or **Esc** in the field to clear it. Drag the rotation slider to inspect a resident.

Select **Meet Borim** and choose **Show me how to forge one.** Shape the iron shell, seat the echo crystal and secure it with silver wire. If you crack the crystal or mute the bell, Borim lets you retry. Finishing the Ferryman’s Bell grants 15 trust once, sets `bor_bell` and unlocks a new question for Lyra. Ask Borim to repeat the pattern on a later visit.

Changing residents keeps the window’s memory. Watch the trust, visit and rumor displays as you go. **New simulation** resets this window only. It is a quick way to try the other side of a decision without affecting game saves.

### More paths to try

- **[Two Voices](../../Context/content/TwoVoices.md).** Ask Seravin about the arch and Tessaly about his tickets. Ask what else came through the box, read the interruption and copy the fragment. Find Wren, ask about Rennard and decide how much of the story to share. Return to Tessaly. The guardian's grimoire keeps the note in either case. The Editor simulation has its own history.
- **Mara’s medicine shelf.** Ask Pip about the empty jars, speak to Mara, then ask Borim for a rack. Return to Mara and see what appears in *The Dreamspace Chronicle*.
- **The missing wages.** Ask Orra about the twelve lamps. Show her slate to Saff, verify the mark with Edric, then choose whether Wren prints Orra’s name. Have Kit distribute the edition and return to Orra to hear the outcome.
- **The night shift’s supper.** Help Fen choose wood, visit Tamsin about the cart and ask Lio for a route. Talk to Nell and Ivo about ingredients before seeing Bea. Take a bowl back to Fen.
- **A sound from tomorrow.** Carry a grain from Chronus to Master Silens. Decide whether to keep its secret or trade it to Vesper. Return to Chronus to learn what your choice meant.

## Resident IDs

The desktop rehearsal lists these residents in order. Press **R**, pick a page and use the number in the first column to select a resident. Press **E** to talk. **B** brings in Borim directly.

| Key | Page 1 | Page 2 | Page 3 | Page 4 |
| --- | --- | --- | --- | --- |
| 1 | Seravin `sera` | Vandrel `van` | Sorel `sorel` | Bea `cook` |
| 2 | Mara `mara` | Aldric `king` | Orra `miner` | Kit `crier` |
| 3 | Pip `pip` | Vela `vela` | Fen `wood` | Edric `clerk` |
| 4 | Tessaly `tess` | Cain `cain` | Nell `fish` | Wren `press` |
| 5 | Bolin `bol` | Lessinor Inanis `less` | Ivo `farm` | Chronus `chronus` |
| 6 | Dusk `dusk` | Issinor `iss` | Saff `alch` | Master Silens `silens` |
| 7 | Kleen Inanis `kleen` | Lyra `lyra` | Tamsin `carp` | Vesper `vesper` |
| 8 | Borim Firebeard `bor` | Aylin `ayl` | Lio `guide` | — |

## Runtime interface

Add **Dreamspace > Nytherra Resident** (`NpcActor`) to an empty GameObject at foot level with local +Z facing the visitor. Enter an ID above in the Inspector or call `Configure(id)` before `Start`. The model appears in Play Mode. Disable **Generate Model** to supply your own visuals. The component leaves the anchor in place. A conversation requires a clear line of sight from the visitor’s eyes to the resident’s face within the default range of 3.2 m.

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

Call `actor.Leave()` when the visitor cancels. Save again on leaving to include visits without answers. Read the latest headline with `memory.LatestRumor("chronicle")`. Working hours affect greetings and `OpenAt`. Story conversations remain available after hours. The guardian package handles conversation input and saving when you use it.

### Passing remarks

Borim, Lyra, Mara, Pip, Seravin and Tessaly may address a visitor before the conversation begins. Borim remembers the Ferryman’s Bell, Lyra hears it underwater, and Mara remembers whether the visitor asked for wages. The castle spirits stay quiet. These short English subtitles read existing decisions without recording a visit or changing a save.

The guardian handles timing and display. For a custom player, keep one [NpcRemarks](Runtime/NpcRemarks.cs) instance per visitor. On each interaction scan, check `actor.CanSpeak(eyes)` for distance and obstacles and `actor.HasMutualAttention(eyes, view)` for close range and facing. Pass the eligible ID or `null` to `remarks.Observe(id, memory, localTime, elapsedSeconds)`. Show its nonempty result beside the talk prompt and use `actor.GlanceAt(eyes)` for the gesture. Clear the subtitle and call `actor.GlanceAt(null)` when it ends. Call `remarks.Clear()` when switching modes or opening a menu. A regular conversation always takes priority.

For a repeatable simulation without a GameObject, use `new NpcDialogue(id, visitorName, memory, localTime)` with a fixed local date and time.

These are authored stories with local memory. The package does not run a language model, synthesize speech, handle player input or synchronize multiplayer state.

## Editing and verification

[NpcStories.cs](Runtime/NpcStories.cs) defines the roster, shared dialogue helpers and stories from Seravin through Sorel. [NpcTrades.cs](Runtime/NpcTrades.cs) adds the trade stories and the encounters with Chronus, Master Silens and Vesper. Preserve existing IDs and one-time flags across revisions. Give each new node an unconditional exit and add a path to [VerifyNpcs.cs](Tests~/VerifyNpcs.cs) for each new outcome.

With the package installed and Unity Pipeline running, run this command from your Unity project. Replace `<checkout>` with the absolute path to this repository.

```text
unity command script run --file "<checkout>/game/UnityNPC/Tests~/VerifyNpcs.cs" --entry VerifyNpcs.Run
```

The current roster has 31 residents, 193 dialogue nodes, 399 choices and 76 decision flags. The checks validate links, prerequisites, exclusive outcomes, stale choices, trust, rumors, calendar dates and Unity JSON serialization. They include both newspaper editions, the supper, the hourglass decision, the royal court, the Forgotten Castle and both recoverable mistakes in Borim’s lesson. Two Voices checks cover refusing, deferring, publishing and sealing the fragment, including reloads and preservation of older headlines. Additional checks cover passing remarks, interrupted attention, the shared cooldown and unchanged memory. The checks load no scenes and write no saves.
