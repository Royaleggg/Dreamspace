# Borim | Local reconstruction

Borim uses one front view for shape inference. The back view and an optional side view supply texture detail. The generated result is a static, Y-up mesh facing +Z, scaled to a provisional height of 1.43 metres with its lowest point at Y = 0. The closed intermediate surface has 88,900 triangles. The game uses the three smaller textured versions below.

## Install once

[TripoSR's official repository](https://github.com/VAST-AI-Research/TripoSR/tree/107cefdc244c39106fa830359024f6a2f1c78871) and [Stability AI's weights](https://huggingface.co/stabilityai/TripoSR/tree/5b521936b01fbe1890f6f9baed0254ab6351c04a) are released under MIT. Retain the [copyright notice and license](https://github.com/VAST-AI-Research/TripoSR/blob/107cefdc244c39106fa830359024f6a2f1c78871/LICENSE) with any copies or substantial portions of the upstream software. The local loader also uses [Meta's DINO ViT-B/16 configuration](https://huggingface.co/facebook/dino-vitb16/blob/main/config.json). Its weights are already part of the TripoSR checkpoint. The concept art is separate input.

From this directory in PowerShell, with Python 3.12, uv and curl available, prepare the isolated environment. The requirements file records the installed Windows CPU environment. Set TRIPOSR_HOME to override where model files are stored.

```powershell
$tools = Join-Path $env:LOCALAPPDATA 'DreamspaceTools'
$env:TRIPOSR_HOME = Join-Path $tools 'TripoSR'
$env:HF_HOME = Join-Path $tools 'hf'
$env:UV_CACHE_DIR = Join-Path $tools 'uv-cache'
$venv = Join-Path $tools 'tsr-venv'
$py = Join-Path $venv 'Scripts/python.exe'
uv venv --python 3.12 $venv
uv pip install --python $py -r requirements.txt
& $py fetch_model.py
```

The fetch script verifies SHA-256 for the official source archive, weight checkpoint and configurations. It only downloads these public files. The art stays local.

## Run offline

From this directory, copy the reconstruction scripts to a local build folder. Set `$blender` to the installed Blender 5.3 executable. These commands generate separate FBXs and atlases under `release` and leave the installed Unity package alone.

```powershell
$source = (Get-Location).Path
$art = (Resolve-Path '../../Concept').Path
$work = Join-Path (Resolve-Path '../../../..').Path '.local-checks/borim-build'
New-Item -ItemType Directory -Force $work | Out-Null
Copy-Item "$source/*.py" -Destination $work
Push-Location $work
& $py reconstruct.py --name raw --res 196 --threshold 25 --height 1.43 --input "$art/Borim-front.png"
foreach ($spec in @('Low,5000,1024','Medium,14500,2048','High,30000,4096')) {
    $label,$budget,$size = $spec.Split(',')
    & $py unwrap.py raw-density.npz --height 1.43 --size $size --budget $budget --output "$label-uv.npz"
    & $py bake.py --name "Match-$label" --size $size --unwrap "$label-uv.npz" --front "$art/Borim-front.png" --back "$art/Borim-back.png" --profile "$art/Borim-turnaround.png"
    & $py inspect_mesh.py "Match-$label.glb"
}
& $blender --background --factory-startup --python-exit-code 1 --python "$source/../export_unity.py" -- $work "$work/release"
Pop-Location
```

TripoSR runs on CPU with a restricted weights-only loader. The script samples density adaptively, extracts the surface with scikit-image and closes small voids. Each budget uses independent quadric decimation and xatlas UV packing. UV layouts can vary, so keep the texture generated alongside each FBX. The projection matches the front, rear and middle panel of the 1536 × 1024 turnaround. The landmarks and occlusion masks are specific to this character.

The GLBs in the work folder show the intermediate reconstruction with fused fingers. Blender welds the split UV seams, refines the profile, replaces both hands, adds fittings and generates the 22-bone rig and beard shape. The final FBXs exclude materials because the Unity runtime supplies the matching atlas and shader. Reload each exported file before copying it into the [character resources](../../../../UnityNPC/Runtime/Resources/Characters) folder. Preserve the Unity metadata and check the result in the Editor. The [character guide](../../README.md) lists the expected triangle counts and known limitations.
