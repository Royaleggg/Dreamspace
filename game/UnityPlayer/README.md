# Dreamspace • Playable guardian

Unity 6 package for the player and character creator. Tested in Unity 6000.7.0f1 with URP and the Input System. Install [People of Nytherra](../UnityNPC/README.md) first. From a checkout choose **Window > Package Manager > Install package from disk** and select `game/UnityPlayer/package.json`. To install from Git use

```text
https://github.com/Royaleggg/Dreamspace.git?path=/game/UnityPlayer#codex/nytherra-player
```

## Try it in the Editor

Open an empty test scene with a directional light. Choose **Dreamspace > Test Character** outside Play Mode. This creates a guardian and one temporary resident at runtime. The rehearsal limits falling to the starting elevation. It uses a solid background and leaves the scene file alone. If a Guardian already exists in the scene, the menu runs that character instead.

1. Set a name, ancestry, class, build and height in **Origin**. Dragonkin can choose fire, frost or lightning.
2. Adjust **Face**, **Details** and **Outfit**. Try the four face shapes, scars, paint, different colors and shoulder styles. Rotate with the arrows or drag the right mouse button. Randomize keeps your name, ancestry, class and body type.
3. Choose **Enter Nytherra**. Talk to Seravin, ask about the Creator, then cycle to Tessaly. Look for the new rumor. Stop Play Mode to return to the editor.

| Input | Action |
| --- | --- |
| WASD or arrows | Move relative to the camera |
| Shift, Ctrl, Space | Sprint, crouch, jump |
| Hold right mouse, scroll wheel | Rotate, zoom |
| E | Talk to a nearby resident in view |
| Click or use the number keys | Choose a reply |
| Esc | Leave a conversation |
| C while grounded | Return to the mirror |
| Tab | Cycle through all 17 residents during rehearsal |

Gamepad sticks move and look. Press the left stick to run, the south button to jump, east to crouch or leave, and west to interact. Use a mouse or keyboard for text and replies on desktop.

## Integrate with a map

Add **Dreamspace > Playable Guardian** to one upright, unit-scale empty GameObject with its origin at foot level over a collidable floor. The component requires a CharacterController. It creates its own camera, HUD, model and input module if needed. If the scene already has an EventSystem, use an Input System UI Input Module. Reserve the preview layer (30 by default) for the mirror. Configure a unique nonnegative save slot. Place residents using the [NPC handoff](../UnityNPC/README.md). The map owns colliders, lighting, spawns and environment.

The creator saves a validated `Traveler` in PlayerPrefs under `Dreamspace.Traveler.1.<slot>`. Relationships and rumors use `nytherra-npc-<slot>.json` under `Application.persistentDataPath`, with a backup on replacement. Rehearsal uses slot 9872, separate from the default scene slot 0. The tests use transient data.

## Optional tracked rig

Use an existing XR project with a working headset, floor origin, tracking and controller bindings. Make the rig a child of the guardian and avoid duplicate locomotion components. Assign **Tracked Head** to its camera and **Hand Aim** to the right controller aim transform (+Z forward) in the Inspector, or call `BindRig` before Start. This keeps the tracked view in control and puts a world-space mirror in front of the user.

- Aim and squeeze the right trigger to press or drag. Select **Type** for the virtual name pad. Use the left stick to move, the right trigger to talk, B to leave, and Y to open or recenter the creator.
- For hand tracking, leave Hand Aim empty and pass an aim ray and pinch state to `PointAtMirror(ray, pressed)` every frame, including release. The host supplies tracked hands.
- The input path was tested using a simulated head and pointer. Tracking, eye alignment and comfort still need a headset check. The package does not install an XR provider or change project XR settings.

## Scope and tests

The seven ancestries and ten class choices affect appearance, scale and selected movement traits. Elves and Rogues move faster. Lizardfolk and Rangers jump higher. The heart crystal and shoulder defaults reflect the class. Class combat, progression, photo reconstruction, voice and multiplayer remain future systems.

With Unity Pipeline installed, use a clear test scene, enter ordinary Play Mode and run these commands from the Unity project. Replace `<checkout>` with the repository path. Allow at least one frame between the two calls.

```text
unity command script run --file "<checkout>/game/UnityPlayer/Tests~/VerifyPlayer.cs" --entry VerifyPlayer.Begin
unity command script run --file "<checkout>/game/UnityPlayer/Tests~/VerifyPlayer.cs" --entry VerifyPlayer.Run
```

Restart ordinary Play Mode and repeat with `VerifyPlayer.BeginMirror` followed by `VerifyPlayer.TestMirror` to simulate the tracked interaction. Stop Play Mode when finished. Neither test writes a save.
