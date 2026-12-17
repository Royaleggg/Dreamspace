# Borim Firebeard

Borim is Nytherra’s master blacksmith. Look for his split copper beard, scar, quilted navy shirt, russet apron and brass prosthesis on his left. The sun and hammer on the mantle also appear on his tools.

[Front design](Concept/Borim-front.png) · [Rear design](Concept/Borim-back.png) · [Turnaround](Concept/Borim-turnaround.png) · [Image prompts](Concept/PROMPTS.md)

## Inspect the model

[Open the Blender file](Borim.blend) in Blender 5.3. The high-detail character and body rig are in collection 02. The initial neural estimate in 01, detachable hammer in 03 and reference boards in 08 start hidden. Use the named review cameras in 07 to inspect proportions. Textures are packed.

| Front | Three-quarter | Left | Back |
| --- | --- | --- | --- |
| ![Front render](Previews/Borim-Front.png) | ![Three-quarter render](Previews/Borim-Hero.png) | ![Side render](Previews/Borim-Arm.png) | ![Back render](Previews/Borim-Back.png) |

These renders show the actual Blender geometry. Inspect [Unity dialogue](../../Previews/Borim.png) for the real-time shader. In Unity open **Dreamspace > People of Nytherra > Meet Borim** to turn the model. With the [guardian package](../../UnityPlayer/README.md) installed, use **Dreamspace > Test Character**, enter Nytherra, press **B** and then **E**.

## Geometry and graphics options

Each [Unity model](../../UnityNPC/Runtime/Resources/Characters) uses one skinned renderer, one material, 22 body bones and a beard shape for speech. The FBXs contain geometry, weights and the shape. The runtime pairs each FBX with its matching atlas. Swapping the atlas alone breaks the UV layout.

| Mode | Triangles | Unity vertices | Color atlas | Desktop BC7 with mipmaps, approximate |
| --- | ---: | ---: | ---: | ---: |
| High | 36,632 | 32,368 | 4096 × 4096 | 21.3 MiB |
| Balanced | 18,366 | 17,358 | 2048 × 2048 | 5.3 MiB |
| Low | 6,482 | 6,145 | 1024 × 1024 | 1.3 MiB |

**Auto** starts on High within 3.2 m of the upper body, Balanced at intermediate distances and Low from 8 m. While backing away, High holds until 3.8 m. While approaching, Low holds until inside 7 m. This prevents flicker at the boundaries. The desktop selector also allows a fixed level. Loaded variants remain cached for that actor. The memory figures cover a single color atlas. Full-scene performance and headset comfort still need testing on the target hardware.

## Daybreak hammer

[Original render](Previews/Hammer.png) · [High](Borim-Daybreak.glb) · [Medium](Borim-Daybreak-Medium.glb) · [Low](Borim-Daybreak-Low.glb) · [Comparison](Previews/Hammer-levels.png)

The original 420 mm prop has 19 named parts and 36,052 triangles. Medium uses 9,714 triangles. Low uses 3,954 and omits the small braid, rivets, stitches and stamps. Each export preserves the grip pivot. In Blender the shaft points along +Z and the striking face along −X. These are standalone props. The current actor has empty hands, as in the reference. The full Blender shader adds procedural surface grain beyond the glTF materials.

## How it was made

1. Local TripoSR estimated a volume from the front. The back and profile guide the color projection. [Reconstruction and export steps](Tools/TripoSR/RECIPE.md) include the source and weight checksums.
2. The three mesh budgets were simplified independently before unwrapping. Each surface received a new atlas. Blender was connected through MCP for close-up inspections and adjustments to the face, silhouette, cuffs and fittings.
3. Blender replaced both fused hand shapes with ten distinct fingers. The second UV channel identifies surfaces needing stronger lighting. The script fitted the jewelry and the rig before exporting the FBXs.
4. Unity animates breathing, head turns, an arm gesture and the beard. Load the model through `NpcAppearance` for correct materials and behavior. The [NPC guide](../../UnityNPC/README.md) describes the actor API.

**Open issues.** From the side, some leather on the hip and hair along the neck still stretch. The beard and clothes share the body surface. Fingers move with their hand bones. There is no individual finger animation, articulated face or working hammer grip yet. The body uses Mixamo bone names and a custom bind pose. External retargeting has not been validated.
