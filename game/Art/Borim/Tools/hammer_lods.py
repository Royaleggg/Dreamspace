"""Build Daybreak's two smaller GLBs with Blender 5.3 in a factory session.

blender --background --factory-startup --python game/Art/Borim/Tools/hammer_lods.py -- --build --review

The original GLB is read only. Each reduced model shares the same grip socket,
striking axis and workshop measurements. Omit --review to skip the contact sheet.
"""

from collections import Counter
import json
from pathlib import Path
import struct
import sys

import bmesh
import bpy
from mathutils import Vector


TOOLS = Path(__file__).resolve().parent
ART = TOOLS.parent
CHECKS = ART.parents[1] / ".local-checks" / "hammerlod"
sys.dont_write_bytecode = True
sys.path.insert(0, str(TOOLS))
import build_hammer as workshop


def inspect(path):
    """Check the exported triangles, welding coincident normal splits per part."""
    raw = path.read_bytes()
    magic, version, length, size, chunk = struct.unpack_from("<4sIIII", raw)
    assert (magic, version, length, chunk) == (b"glTF", 2, len(raw), 0x4E4F534A)
    doc = json.loads(raw[20:20+size])
    assert not any("uri" in entry for entry in doc["buffers"] + doc.get("images", []))
    assert any(n["name"] == "Daybreak • Grip socket" for n in doc["nodes"])
    assert not any(k in n for n in doc["nodes"] for k in ("matrix", "translation", "rotation", "scale"))
    points, parts = [], {}
    errors = Counter()

    def read(index):
        a = doc["accessors"][index]
        view = doc["bufferViews"][a["bufferView"]]
        start = 28 + size + view.get("byteOffset", 0) + a.get("byteOffset", 0)
        unpack = struct.Struct("<" + {5121:"B", 5123:"H", 5125:"I", 5126:"3f"}[a["componentType"]])
        stride = view.get("byteStride", unpack.size)
        return [unpack.unpack_from(raw, start+i*stride) for i in range(a["count"])]

    for mesh in doc["meshes"]:
        edges = Counter()
        total = 0
        for prim in mesh["primitives"]:
            assert prim.get("mode", 4) == 4
            vertices = read(prim["attributes"]["POSITION"])
            points.extend(vertices)
            indices = [row[0] for row in read(prim["indices"])]
            assert len(indices) % 3 == 0
            total += len(indices)//3
            for i in range(0, len(indices), 3):
                a, b, c = (vertices[k] for k in indices[i:i+3])
                if (Vector(b)-Vector(a)).cross(Vector(c)-Vector(a)).length_squared < 1e-28:
                    errors["degenerate"] += 1
                edges.update(((a,b), (b,c), (c,a)))
        parts[mesh["name"]] = total
        for (a,b), n in edges.items():
            if a > b and (b,a) in edges:
                continue
            opposite = edges[b,a]
            if n+opposite == 1:
                errors["boundary"] += 1
            elif n+opposite > 2:
                errors["nonmanifold"] += 1
            elif n != opposite:
                errors["winding"] += 1
    bounds = [[round(f(axis), 7) for axis in zip(*points)] for f in (min, max)]
    report = dict(file=path.name, bytes=len(raw), meshes=len(parts), materials=len(doc["materials"]),
                  triangles=sum(parts.values()), bounds=bounds, errors=dict(errors))
    print(json.dumps(report), flush=True)
    report["parts"] = parts
    return report


def reduced(low):
    """Resample whole profile loops before meshing to preserve closed shells."""
    original = workshop.Part

    class Profile(original):
        def __init__(self, *args):
            super().__init__(*args)
            self.code = self.title.split()[0]
            self.count = 0
            # A single chamfer catches the broad steel cheek highlight at mid range.
            self.bevel = .39 if self.code == "01" and not low else 0

        def shell(self, sections, close=False):
            n = len(sections[0])
            code = self.code
            self.count += 1
            if code == "10":
                # Retain the spiral's complete winding and the ridge of each turn.
                keep = (0,5,11) if low else (0,2,5,9,11)
                sections = [[row[i] for i in keep] for row in sections[::3 if low else 2]]
            elif code == "11":
                if low or self.count % 3:
                    return
            elif code == "11b":
                if low or self.count % 3 != 2:
                    return
            elif code == "05":
                if low:
                    return
                sections = sections[::2]
            elif low and code == "14" and close:
                # The seal already has a gold bezel. Drop its hairline inner ring.
                return
            elif low and code == "14" and n == 4:
                depth = abs(sections[0][0][1])
                if abs(depth-42.85) < .001:
                    # Keep every sun ray, replacing its four-sided tip by a triangle.
                    sections = [row[1:] for row in sections]
                elif abs(depth-44.31) < .001:
                    return  # Threads on the tiny hammer inside the seal.
            elif n in (24,48):
                target = (8 if low else 12) if n == 24 else (16 if low else 24)
                sections = [row[::n//target] for row in sections]
            elif code == "18":
                if low:
                    return
                sections = [row[::2] for row in sections]
            elif low and code in ("13", "15", "16", "17") and n == 8:
                # The four apexes of a faceted crystal are enough in silhouette.
                if max(v[0] for v in sections[0])-min(v[0] for v in sections[0]) < 20:
                    sections = [row[::2] for row in sections]
            super().shell(sections, close)

        def finish_mesh(self, collection, parent):
            if not self.faces:
                return
            obj = super().finish_mesh(collection, parent)
            bm = bmesh.new()
            bm.from_mesh(obj.data)
            bmesh.ops.recalc_face_normals(bm, faces=list(bm.faces))
            assert all(e.is_manifold for e in bm.edges), self.title
            bm.to_mesh(obj.data)
            bm.free()
            return obj

    workshop.Part = Profile
    try:
        return workshop.build_hammer()
    finally:
        workshop.Part = original


def build():
    CHECKS.mkdir(exist_ok=True, parents=True)
    hero = inspect(ART / "Borim-Daybreak.glb")
    assert hero["meshes"] == 19
    reports = [hero]
    for level in ("Medium", "Low"):
        bpy.ops.wm.read_factory_settings(use_empty=True)
        collection = reduced(level == "Low")
        path = CHECKS / f"Borim-Daybreak-{level}.glb"
        bpy.context.view_layer.update()
        bpy.ops.export_scene.gltf(filepath=str(path), export_format="GLB", collection=collection.name,
                                  export_apply=True, export_yup=True, export_cameras=False,
                                  export_lights=False, export_extras=False)
        report = inspect(path)
        reports.append(report)
    (CHECKS / "metrics.json").write_text(json.dumps(reports, indent=2), encoding="utf-8")
    for report, (lo, hi) in zip(reports[1:], ((8000, 10000), (2000, 4000))):
        assert not report["errors"] and report["bounds"] == hero["bounds"], report
        assert lo <= report["triangles"] <= hi, report
    for report in reports[1:]:
        name = report["file"]
        (ART / name).write_bytes((CHECKS / name).read_bytes())
    if "--review" in sys.argv:
        review([ART / r["file"] for r in reports])


def review(paths):
    """Reimport the shipped GLBs and compare them under identical studio lighting."""
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    for path, offset in zip(paths, (-.30, 0, .30)):
        bpy.ops.import_scene.gltf(filepath=str(path))
        for obj in bpy.context.selected_objects:
            if not obj.parent:
                obj.location.x += offset
                obj.rotation_euler.z = -.27
    scene.world = bpy.data.worlds.new("Slate")
    scene.world.color = (.062, .079, .108)
    scene.render.engine = "CYCLES"
    scene.cycles.samples = 5
    scene.cycles.max_bounces = 3
    scene.cycles.use_denoising = True
    scene.view_settings.view_transform = "AgX"
    scene.view_settings.look = "AgX - Medium High Contrast"
    scene.render.resolution_percentage = 100
    scene.render.image_settings.file_format = "PNG"
    for x, y, z, power, rgb in (
            (-.52, -.37, .75, 16, (1, .83, .7)), (.52, -.45, .21, 9, (.76, .89, 1)),
            (.0, .25, .32, 10, (.74, .86, 1)), (-.36, -.06, -.32, 5, (1, .58, .26))):
        light = bpy.data.lights.new("Softbox", "AREA")
        light.energy, light.color, light.size = power, rgb, .68
        lamp = bpy.data.objects.new("Softbox", light)
        scene.collection.objects.link(lamp)
        lamp.location = (x, y, z)
        lamp.rotation_euler = (Vector((0,0,.14))-lamp.location).to_track_quat("-Z","Y").to_euler()
    cam = bpy.data.cameras.new("Inspection")
    cam.type, cam.ortho_scale = "ORTHO", .913
    scene.camera = bpy.data.objects.new("Inspection", cam)
    scene.collection.objects.link(scene.camera)
    scene.camera.location = (0, -1, .22)
    scene.camera.rotation_euler = Vector((0, 1, -.12)).to_track_quat("-Z","Y").to_euler()
    scene.render.resolution_x, scene.render.resolution_y = 1380, 734
    scene.render.filepath = str(CHECKS / "Hero-Medium-Low.png")
    bpy.ops.render.render(write_still=True)


if __name__ == "__main__" and bpy.app.background and "--build" in sys.argv:
    build()
