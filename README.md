# Dreamspace

Create a guardian of Nytherra and meet 17 people who remember your choices. This branch contains two Unity 6 packages and an English [project brief](PROMPT.txt). The world team develops the map separately.

![A Dragonkin Runesmith in the Mirror of the Void](game/Previews/Guardian.png)

[See the face controls up close](game/Previews/Face.png)

## Try it in Unity

Use an existing Unity 6 project with URP, uGUI and the Input System. Tested on 6000.7.0f1. In Package Manager choose **Install package from disk** and select these files in order.

1. [game/UnityNPC/package.json](game/UnityNPC/package.json)
2. [game/UnityPlayer/package.json](game/UnityPlayer/package.json)

Open an empty test scene with a directional light. Choose **Dreamspace > Test Character**, edit a guardian and select **Enter Nytherra**. Move with WASD and hold the right mouse button to turn the camera. Press E to talk, select a numbered reply, then Esc to leave. Use Tab to meet the next resident or C to reopen the mirror. This rehearsal is temporary and uses a plain background.

Choose **Dreamspace > People of Nytherra** to inspect models and dialogue in the Editor. Ask Pip about the empty jars and visit Mara to see how one conversation changes another.

![Seravin speaking with a returning guardian](game/Previews/Seravin.png)

## Work together

- The [NPC guide](game/UnityNPC/README.md) lists resident IDs, component setup, dialogue events and installation by Git URL. Place one `NpcActor` per resident in the map project.
- The [player guide](game/UnityPlayer/README.md) covers controls, local saves, the optional tracked camera and hand input, and Play Mode tests. The host project supplies XR tracking and the environment.
- Read the [continuity guide](Context/CANON.md) and [team agreement](game/AGENTS.md). Share the [short prompt](game/PROMPT.txt) or the [offline brief](Dreamspace-brief.zip) with a collaborator. Use English throughout.
- [Artwork and prompts](game/ART.md) document the painted backdrop and portrait sheet. The animated characters are generated from original mesh and rig code.

## Verification

The Unity story checks cover 101 nodes, 201 choices, 45 decision flags, rumors, trust, calendar events and serialization. The Play Mode checks cover all 70 ancestry and class combinations, 17 conversations, movement, save restoration and a simulated hand ray. See each package guide for repeatable commands.

The package is an early character prototype. It has no playable map, networked sessions, voice synthesis, combat system or photo-to-face reconstruction. The mirror has been exercised with simulated poses. Hardware testing is still required.
