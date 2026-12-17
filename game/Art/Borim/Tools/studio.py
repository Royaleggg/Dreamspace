"""Borim's reference and review stage. Use a fresh General file in Blender 5.3."""
import bpy
import math
from pathlib import Path
from mathutils import Vector, Euler

def collection(name, scene):
    coll = bpy.data.collections.new(name)
    scene.collection.children.link(coll)
    return coll

def add(coll, data):
    obj = bpy.data.objects.new(data.name, data)
    coll.objects.link(obj)
    return obj

def aim(obj, at):
    obj.rotation_euler = (Vector(at) - obj.location).to_track_quat('-Z', 'Y').to_euler()

def board(coll, sheet, name, left, right, center, height):
    # Use the actual pixel bounds of the three views on the artist's sheet.
    # Keep a single source, with its boots on the studio floor.
    k = height / (998 - 12)
    x = (right - left)*k/2
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata([(-x,0,-26*k),(x,0,-26*k),(x,0,998*k),(-x,0,998*k)], [], [(0,1,2,3)])
    uv = mesh.uv_layers.new(name='Sheet')
    for loop, (u,v) in zip(uv.data, [(left,0),(right,0),(right,1),(left,1)]):
        loop.uv = (u/1536,v)
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    nodes = mat.node_tree.nodes
    image = nodes.new("ShaderNodeTexImage")
    image.image = sheet
    image.location = (-460,200)
    mat.node_tree.links.new(image.outputs[0], nodes['Principled BSDF'].inputs[0])
    nodes.active = image
    mesh.materials.append(mat)
    ref = add(coll, mesh)
    ref.location = (center,0.6,0)
    ref.hide_select = True
    return ref

def setup(folder, height=1.43):
    scene = bpy.context.scene
    if bpy.data.filepath or set(scene.objects.keys()) != {'Cube', 'Light', 'Camera'}:
        raise RuntimeError("Start with a new General file to protect existing work.")
    for obj in list(scene.objects):
        bpy.data.objects.remove(obj, do_unlink=True)
    scene.name = 'Silent Hammer | Borim Firebeard'
    scene.unit_settings.system = 'METRIC'
    scene.collection.children[0].name = '01   Sculpt  |  source'
    source = scene.collection.children[0]
    source.hide_render = True
    source.hide_viewport = True
    collection('02   Sculpt  |  review', scene)
    studio = collection('07   Studio  |  review angles', scene)
    refs = collection('08   References  |  show in front view', scene)
    refs.hide_render = True
    sheet = bpy.data.images.load(str(Path(folder)/'Concept/Borim-turnaround.png'), check_existing=True)
    sheet.pack()
    sheet.filepath_raw = '//Concept/Borim-turnaround.png'
    for name, a, b, x in [('Front',0,558,-0.779),('Profile L',558,956,0),('Back',956,1536,0.793)]:
        board(refs, sheet, name, a, b, x, height)
    for label, angle in [('Front',0),('Arm',90),('Back',180),('Strike',-50),('Hero',29)]:
        cam = add(studio,bpy.data.cameras.new('View | '+label))
        a = math.radians(angle)
        cam.location = (4*math.sin(a),-4*math.cos(a),height*.5+(.22 if label=='Hero' else 0))
        aim(cam,(0,0,height*.5))
        cam.data.type = 'ORTHO'
        cam.data.ortho_scale = height*1.105
        cam.data.display_size = .15
        if label=='Hero':
            scene.camera=cam
    for name, loc, color, power, size in [
        ('Key | forge',(-2,-3,3.4),(1,.82,.68),245,3.3),
        ('Fill | window',(2,-1.8,1.85),(.57,.80,1),100,2.3),
        ('Rim | brass',(1.1,1.8,2.75),(1,.68,.45),285,1.9),
        ('Edge | steel',(-1.6,1,1.7),(.35,.72,1),80,1.4)]:
        light=add(studio,bpy.data.lights.new(name,'AREA'))
        light.location = loc
        light.data.energy = power
        light.data.size = size
        light.data.color = color
        aim(light,(0,0,height*.58))
    scene.world = bpy.data.worlds.new('Ink')
    scene.world.color = (.036,.047,.072)
    scene.view_settings.view_transform = 'Standard'
    scene.render.engine = 'CYCLES'
    scene.cycles.samples = 8
    scene.cycles.max_bounces = 2
    scene.cycles.use_denoising = True
    scene.render.resolution_x, scene.render.resolution_y = 792,1100
    scene.render.image_settings.file_format = 'PNG'
    scene.render.resolution_percentage = 100
    for area in bpy.context.screen.areas:
        if area.type != 'VIEW_3D':
            continue
        v=area.spaces.active
        v.overlay.show_overlays=False
        v.shading.type='SOLID'
        v.shading.light='FLAT'
        v.shading.color_type='TEXTURE'
        v.shading.show_specular_highlight=False
        r=v.region_3d
        r.view_location=(0,0,height/2)
        r.view_rotation=Euler((math.pi/2,0,0)).to_quaternion()
        r.view_perspective='ORTHO'
        r.view_distance=1.82
    return scene
