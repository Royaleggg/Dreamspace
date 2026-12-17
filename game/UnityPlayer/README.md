# Dreamspace • Playable guardian

Create a guardian, move in third person and talk to 31 residents. [Borim](../Art/Borim/README.md) is the first resident with a Blender rig and three levels of detail. The guardian and other residents still use temporary visuals.

## Install both packages

Use Unity 6 with URP, uGUI and the Input System. The development version is 6000.7.0f1. From a checkout, choose **Install package from disk** in Package Manager. Select [UnityNPC/package.json](../UnityNPC/package.json) first, then [UnityPlayer/package.json](package.json).

For Git testing, choose **Install package from Git URL** twice. Install [People of Nytherra](../UnityNPC/README.md) first.

```text
https://github.com/Royaleggg/Dreamspace.git?path=/game/UnityNPC#codex/nytherra-player
```

Then add the guardian from the same branch.

```text
https://github.com/Royaleggg/Dreamspace.git?path=/game/UnityPlayer#codex/nytherra-player
```

## Try it in the Editor

Open an empty test scene with a directional light. Choose **Dreamspace > Test Character** outside Play Mode. This creates a guardian and one temporary resident at runtime. The rehearsal limits falling to the starting elevation. It uses a solid background and leaves the scene file alone. If a Guardian already exists in the scene, the menu runs that character instead.

1. Set a name, ancestry, class, build and height in **Origin**. Dragonkin can choose fire, frost or lightning.
2. Adjust **Face**, **Details** and **Outfit**. Try the four face shapes, scars, paint, different colors and shoulder styles. Rotate with the arrows or drag the right mouse button. Randomize keeps your name, ancestry, class and body type.
3. Choose **Enter Nytherra**. Press **E** to talk to Seravin and choose **I see our village. What do you see?** Leave with **Esc**. Press **R** and select Tessaly on page 1, then talk to her to see the rumor.
4. Leave the conversation. Press **B** to meet Borim Firebeard, then **E** to ask for a forging lesson. Shape the iron shell, seat the echo crystal and secure it with silver wire. The lesson lets you retry mistakes. Finishing grants 15 trust once and unlocks a follow-up with Lyra. Find her on page 2, key **7**. If you already know the pattern, ask Borim to repeat it.
5. While Borim is present in desktop rehearsal, choose **High**, **Balanced** or **Low** to compare the same resident and conversation. **Auto** switches when the camera moves. This preference lasts for the rehearsal and affects only Borim.

Stop Play Mode to end rehearsal. The next session remembers your appearance and story progress. To test alternate outcomes independently, use **Dreamspace > People of Nytherra** and select **New simulation**.

### Let a resident speak first

[See Borim remember the forging lesson in Play Mode](../Previews/Borim-remark.png)

In **Test Character**, choose **Enter Nytherra**, press **B** straight away and wait facing Borim for a little over a second. A short subtitle appears above the usual talk prompt. Before the lesson he mentions the silver wire or the quiet of the closed forge. After the lesson he remembers the gulls you startled. Give the other residents a few seconds of quiet, then find Lyra on page 2 with **7**. Let her speak before pressing **E**.

On desktop and with a tracked head, a resident can speak first within 2.6 m when you face each other with a clear line of sight. The subtitle lasts five seconds. Look away, walk off or start a conversation to dismiss it. Hearing a line leaves the controls, visits, trust and story untouched. Each line plays once at most per session, with at least nine seconds between speakers.

## Try the grimoire

After **Enter Nytherra**, press **G** while grounded. Select a page by clicking it or pressing **1–6**. **Enter** binds or unbinds the selected pattern. **G** or **Esc** returns to play. [View the book in Unity](../Previews/Grimoire.png).

| Page | How to learn it | While bound |
| --- | --- | --- |
| 1 · Wayfarer’s Step | Available immediately | Walk 3–5% faster |
| 2 · Ferryman’s Bell | Complete Borim's lesson | Sprint 6–7% faster |
| 3 · Last Ferry | Ask Seravin about the arch, ask Tessaly about his tickets, then sing the notes to Lyra | Jump height increases 6–7% |
| 4 · The Bare Hilt | Take Vandrel's trial, ask Borim for a blade with no edge, then return to Vandrel | Move 8–9% faster while crouched |
| 5 · Homeward | Learn both the Bell and Last Ferry, then choose **Weave pages** | Gain 4–5% to both sprint speed and jump height for one slot |
| 6 · Two Voices | Ask Tessaly what else came through the box and copy both voices | A permanent note that follows Wren's decision and uses no slot |

Every guardian starts at rank 1 with one slot. The first distinct lesson from Borim, Lyra or Vandrel opens the second slot and rank 2. Completing all three reaches rank 3. The book keeps new lessons even when both slots are full. Unbinding removes the benefit immediately. Homeward replaces any bound ingredients and cannot stack with them. Unbind it to use the stronger individual effects again. Lessons, the note and earlier choices survive these changes.

These bonuses are experimental. The [archive](../../Context/content/PlayerSystems.md) also describes creature pacts, summoning and expeditions for later work.

## Desktop controls

| Input | Action |
| --- | --- |
| WASD or arrows | Move relative to the camera |
| Shift, Ctrl, Space | Sprint, crouch, jump |
| Hold right mouse, scroll wheel | Rotate, zoom |
| E | Talk to a nearby resident in view |
| G while grounded | Open or close the grimoire |
| Up / down, Enter in the book | Select a page and change its binding |
| Click or use the number keys | Choose a reply |
| Esc | Leave a conversation or close the directory |
| C while grounded | Return to the mirror |
| B or **Blacksmith** | Bring in Borim during desktop rehearsal |
| R or **Residents** | Open or close the four-page rehearsal directory |
| Left / right in the directory | Change pages, or click a page number |
| 1–8 in the directory | Select a resident by card number, then press E to talk |
| Tab or **Next resident** | Cycle through all 31 residents during rehearsal |

The directory shows names and professions, with up to eight residents per page. Switching guests preserves story progress. Finish or leave the current conversation before switching.

Gamepad sticks move and look. Press the left stick to run, the south button to jump, east to crouch or leave, and west to interact. North opens the book. Use D-pad up or down to pick a page, south to bind or unbind and east to close. Use a mouse or keyboard for text and replies on desktop.

## Component setup and saves

Add **Dreamspace > Playable Guardian** to one upright, unit-scale empty GameObject with its origin at foot level over a collidable floor. The component requires a CharacterController. It creates its own camera, HUD, model and input module if needed. If the scene already has an EventSystem, use an Input System UI Input Module. Reserve the preview layer (30 by default) for the mirror. Configure a unique nonnegative save slot. For resident components, see the [NPC guide](../UnityNPC/README.md).

The creator saves a validated `Traveler` in PlayerPrefs under `Dreamspace.Traveler.1.<slot>`. Relationships and rumors use `nytherra-npc-<slot>.json` under `Application.persistentDataPath`, with a backup on replacement. Rehearsal uses slot 9872, separate from the default scene slot 0. The tests use transient data.

Update both packages together. Learned pages come from the existing story flags. The optional `inscriptions` list in the same JSON stores bound page keys. Old saves open with their earned lessons available and no bonus active. The reader ignores duplicates, unknown or locked keys, excess entries and incompatible combinations.

## Optional tracked rig

Use an existing XR project with a working headset, floor origin, tracking and controller bindings. Make the rig a child of the guardian and avoid duplicate locomotion components. Assign **Tracked Head** to its camera and **Hand Aim** to the right controller aim transform (+Z forward) in the Inspector, or call `BindRig` before Start. This keeps the tracked view in control and puts a world-space mirror in front of the user.

- Aim and squeeze the right trigger to press or drag. Select **Type** for the virtual name pad. Use the left stick to move, the right trigger to talk, B to leave, and Y to open or recenter the creator.
- X on the left controller opens the grimoire. Point and squeeze to read or bind a page. Y recenters the open book. Close it with X, B or **Close book**. A hand-tracking host can call `Guardian.OpenBook()`.
- For hand tracking, leave Hand Aim empty and pass an aim ray and pinch state to `PointAtMirror(ray, pressed)` every frame, including release. The host supplies tracked hands.
- The input path was tested using a simulated head and pointer. Tracking, eye alignment and comfort still need a headset check. The package does not install an XR provider or change project XR settings.

## Scope and tests

The seven ancestries and ten class choices affect appearance, scale and selected movement traits. Elves and Rogues move faster. Lizardfolk and Rangers jump higher. The heart crystal and shoulder defaults reflect the class. Class combat, progression, photo reconstruction, voice and multiplayer remain future systems.

With Unity Pipeline running, open a test scene without a Guardian. Enter ordinary Play Mode using the Play button. Run these commands from the Unity project. Replace `<checkout>` with the repository path. Allow at least one frame between the two calls.

```text
unity command script run --file "<checkout>/game/UnityPlayer/Tests~/VerifyPlayer.cs" --entry VerifyPlayer.Begin
unity command script run --file "<checkout>/game/UnityPlayer/Tests~/VerifyPlayer.cs" --entry VerifyPlayer.Run
```

The desktop test covers all 70 ancestry and class combinations, all four creator tabs, movement, appearance restoration, all 31 conversations, directory pagination, Vesper’s selection and Borim’s shortcut and forging lesson. It checks movement before and after binding, learning at capacity, weaving, old and damaged saves, and the public record in Two Voices.

Restart ordinary Play Mode for the tracked interaction. Again, wait at least one frame between calls.

```text
unity command script run --file "<checkout>/game/UnityPlayer/Tests~/VerifyPlayer.cs" --entry VerifyPlayer.BeginMirror
unity command script run --file "<checkout>/game/UnityPlayer/Tests~/VerifyPlayer.cs" --entry VerifyPlayer.TestMirror
```

The simulated pointer checks the name pad, slider dragging, conversation, the private record, binding and returning to the mirror. Both tests check mutual attention and a temporary obstacle between the visitor and resident. Stop Play Mode when finished. Neither test writes a save.
