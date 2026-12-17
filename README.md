# Dreamspace

Create a guardian and meet 31 residents of Nytherra. Learn to forge a bell with Borim Firebeard, trace a missing wage payment with Orra or help Bea feed the night shift. Residents remember what you say, and some pass the news to others.

[Borim Firebeard](game/Art/Borim/README.md) is the first resident to use a model reconstructed from concept art, refined in Blender and rigged for Unity. [View him in Unity](game/Previews/Borim.png) or compare [the front render](game/Art/Borim/Previews/Borim-Front.png) with [the design](game/Art/Borim/Concept/Borim-front.png). The [guardian](game/Previews/Guardian.png), [face controls](game/Previews/Face.png) and [other residents](game/Previews/Seravin.png) still use prototype artwork.

## Try it in Unity 6

Use a project with URP, uGUI and the Input System. The development version is Unity 6000.7.0f1. For local development, choose **Install package from disk** in Package Manager and select these files in order.

1. [game/UnityNPC/package.json](game/UnityNPC/package.json)
2. [game/UnityPlayer/package.json](game/UnityPlayer/package.json)

For Git installs, use the URLs in the [NPC guide](game/UnityNPC/README.md) and [player guide](game/UnityPlayer/README.md) in that order. Both point to the `codex/nytherra-player` branch.

### Meet Borim

1. In the Editor, open **Dreamspace > People of Nytherra** and click **Meet Borim**. You can also search by name or profession. Ask him to teach you to forge a Ferryman’s Bell. Visit Lyra when it rings. **New simulation** clears only this window’s history.
2. To try the same story with a guardian, open an empty test scene with a directional light. Choose **Dreamspace > Test Character** outside Play Mode, customize your guardian and select **Enter Nytherra**.
3. Press **B** to bring in Borim and **E** to talk. Click a reply or press its number. Press **Esc** to leave. Press **R** for the resident directory and select Lyra on page 2. **Tab** cycles through residents. **C** reopens the mirror while grounded.
4. Use **Model detail** to compare High, Balanced and Low. **Auto** switches Borim’s mesh and texture with viewing distance. The rest of the project retains its own graphics settings.
5. Leave the conversation. Press **G** for the [grimoire](game/Previews/Grimoire.png). Select **Ferryman’s Bell** and bind it for a sprint bonus. Find Lyra's ferry call to weave the two lessons into one page.

### Hear Two Voices

Ask Seravin what he sees through the arch. Ask Tessaly about the tickets and what else came through her box. Copy the two accounts, open **G → 6** to read them, then find Wren on page 4 of the resident directory. Go back to Tessaly after making a decision. This optional prototype leaves the source of the broadcast open.

Move with **WASD** and hold the right mouse button to turn. Stopping Play Mode removes the rehearsal objects. The guardian and story progress are saved locally, separately from the Editor simulation.

## Work together

- Start with the [project brief](PROMPT.txt), [continuity guide](Context/CANON.md) and [team agreement](game/AGENTS.md). Share the [short prompt](game/PROMPT.txt) or [offline brief](Dreamspace-brief.zip) with a collaborator. Use English throughout.
- The [writing archive](Context/content/Archive.md) separates older worlds, societies, character histories, runes and game systems from established continuity. It includes an index for checking future additions against previous drafts.
- Use the [NPC guide](game/UnityNPC/README.md) for the resident IDs, story paths, component setup and dialogue events. Keep existing IDs and decision flags stable so earlier saves still work.
- Use the [player guide](game/UnityPlayer/README.md) for controls, local saves, tracked camera and hand input. See [artwork and prompts](game/ART.md) for the visual references.

## Verification

The package guides include the commands for running the checks. `VerifyNpcs` checks 193 dialogue nodes, 399 choices and 76 decision flags, including both outcomes of Two Voices, trust, calendar events and memory serialization. `VerifyPlayer` exercises 70 ancestry and class combinations, all 31 conversations, the directory, Borim’s lesson, the grimoire, movement, appearance restoration and a simulated hand ray.

This is a local character prototype. The trade lessons use dialogue choices. Inventory crafting, combat, networked sessions, voice synthesis and photo-to-face reconstruction are outside the current scope. Headset testing is still required.
