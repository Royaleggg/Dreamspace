"""Borim's daybreak hammer. Blender 5.3.

Import build_hammer() to add an independent collection to a scene. The empty
at its root is the grip socket. Local +Z runs up the haft and -X strikes.
Only the explicit --hammer-build command prepares an isolated studio scene.
"""

import json
import math
from math import cos, sin, pi, tau
from pathlib import Path
import sys

import bpy
from mathutils import Vector, Quaternion


# All workshop measurements are millimetres, converted once on mesh creation.
def oval(x, y, z, rx, ry, n=24):
    return [(x + rx*cos(i*tau/n), y + ry*sin(i*tau/n), z) for i in range(n)]


def octagon(a, b, c):
    return [(a, b-c), (a-c, b), (-a+c, b), (-a, b-c),
            (-a, -b+c), (-a+c, -b), (a-c, -b), (a, -b+c)]


def circle(x, z, r, n=32):
    return [(x+r*cos(i*tau/n), z+r*sin(i*tau/n)) for i in range(n)]


def metal(name, rgb, metallic, roughness, grain, bump, glow=0):
    mat = bpy.data.materials.new("Daybreak • " + name)
    mat.diffuse_color = (*rgb, 1)
    mat.metallic = metallic
    mat.roughness = roughness
    if mat.node_tree is None:
        mat.use_nodes = True
    nodes, links = mat.node_tree.nodes, mat.node_tree.links
    shader = nodes.get("Principled BSDF")
    shader.inputs["Base Color"].default_value = (*rgb, 1)
    shader.inputs["Metallic"].default_value = metallic
    shader.inputs["Roughness"].default_value = roughness
    if glow:
        shader.inputs["Emission Color"].default_value = (*rgb, 1)
        shader.inputs["Emission Strength"].default_value = glow
    if bump:
        coord = nodes.new("ShaderNodeTexCoord")
        coord.location = (-1060, -300)
        noise = nodes.new("ShaderNodeTexNoise")
        noise.location = (-810, -300)
        noise.inputs["Scale"].default_value = grain
        noise.inputs["Detail"].default_value = 4.0
        noise.inputs["Roughness"].default_value = .68
        links.new(coord.outputs["Object"], noise.inputs["Vector"])
        relief = nodes.new("ShaderNodeBump")
        relief.location = (-350, -260)
        relief.inputs["Strength"].default_value = bump
        relief.inputs["Distance"].default_value = .00056
        links.new(noise.outputs["Fac"], relief.inputs["Height"])
        links.new(relief.outputs["Normal"], shader.inputs["Normal"])
    return mat


class Part:
    """Batch disconnected ornaments sharing a finish into a named mesh."""

    def __init__(self, title, finish, bevel=0, smooth=False):
        self.title, self.finish, self.bevel = title, finish, bevel
        self.verts, self.faces, self.smooth = [], [], smooth

    def shell(self, sections, close=False):
        base, n = len(self.verts), len(sections[0])
        for row in sections:
            assert len(row) == n
            self.verts.extend(row)
        for i in range(len(sections) if close else len(sections)-1):
            a, b = base+i*n, base+((i+1) % len(sections))*n
            for j in range(n):
                k = (j+1) % n
                self.faces.append((a+j, a+k, b+k, b+j))
        if not close:
            self.faces.append(tuple(range(base+n-1, base-1, -1)))
            self.faces.append(tuple(range(len(self.verts)-n, len(self.verts))))

    def turned(self, *profile, n=24):
        self.shell([oval(0, 0, z, rx, ry, n) for z, rx, ry in profile])

    def forged(self, *profile):
        self.shell([[(x, y, 264+z) for y, z in octagon(w, h, c)]
                    for x, w, h, c in profile])

    def relief(self, side, *layers, close=False):
        # On the front an increasing radius in Y means a more negative Y.
        self.shell([[(x, -side*depth, z) for x, z in
                     (outline if side == 1 else outline[::-1])]
                    for depth, outline in layers], close)

    def stamp(self, side, depth, h, outline):
        area = sum(a*d-b*c for (a, b), (c, d) in zip(outline, outline[1:]+outline[:1]))
        if area < 0:
            outline = outline[::-1]
        self.relief(side, (depth, outline), (depth+h, outline))

    def finish_mesh(self, collection, parent):
        mesh = bpy.data.meshes.new(self.title)
        mesh.from_pydata([(x*.001, y*.001, z*.001) for x, y, z in self.verts],
                         [], self.faces)
        mesh.update()
        obj = bpy.data.objects.new(self.title, mesh)
        collection.objects.link(obj)
        obj.parent = parent
        mesh.materials.append(self.finish)
        if self.smooth:
            for poly in mesh.polygons:
                poly.use_smooth = len(poly.vertices) == 4
        if self.bevel:
            mod = obj.modifiers.new("Hand broken edges", 'BEVEL')
            mod.width = self.bevel*.001
            mod.segments = 2 if self.bevel >= .4 else 1
            mod.limit_method = 'ANGLE'
            mod.angle_limit = .38
            mod.harden_normals = True
        return obj


def build_hammer(scene=None):
    """Return the new collection. No selection, mode or existing data is changed."""
    scene = scene or bpy.context.scene
    collection = bpy.data.collections.new("Borim • Daybreak hammer")
    scene.collection.children.link(collection)
    socket = bpy.data.objects.new("Daybreak • Grip socket", None)
    socket.empty_display_size = .025
    socket["attachment"] = "hand"
    socket["strike_axis"] = "-X"
    collection.objects.link(socket)

    steel = metal("Oil black steel", (.056, .073, .104), .86, .34, 390, .42)
    flat = metal("Hammer scale", (.016, .024, .043), .72, .49, 640, .51)
    bright = metal("Honed steel", (.28, .315, .36), .93, .26, 720, .15)
    gold = metal("Burnished gold", (.69, .337, .088), .91, .29, 840, .18)
    gilt = metal("Light gold", (.928, .586, .204), .87, .25, 1030, .11)
    bronze = metal("Antique brass", (.265, .091, .022), .76, .38, 540, .24)
    hide = metal("Oxblood leather", (.138, .034, .017), .03, .56, 980, .8)
    welt = metal("Burnished welt", (.056, .012, .006), .04, .42, 1100, .75)
    thread = metal("Waxed ochre thread", (.46, .205, .069), .03, .73, 0, 0)
    stone = metal("Echo crystal", (.003, .292, .366), .27, .17, 0, 0, .36)
    heart = metal("Echo crystal • heart", (.018, .828, .789), .22, .14, 0, 0, .54)
    parts = []

    def part(*args):
        result = Part(*args)
        parts.append(result)
        return result

    # One through-forging, a broad dressed face and a transverse peen.
    head = part("01 • Forged cheeks and peen", steel, 1.2)
    head.forged((-113, 33, 35, 9), (-94, 33, 35, 9), (-77, 27, 28, 8),
                (-63, 27, 28, 8), (-43, 36, 38, 10), (-32, 38, 41, 11),
                (32, 38, 41, 11), (47, 34, 36, 10), (66, 29, 28, 8),
                (99, 30, 13, 5), (114, 31, 7, 3))
    face = part("02 • Tempered striking faces", bright, .45)
    face.forged((-122, 30, 32, 9), (-118, 34, 36, 10), (-108, 34, 36, 10),
                (-105, 33.5, 35.5, 9))
    face.forged((105, 30.8, 11, 4), (116, 31.8, 7, 3),
                (120, 31, 5.5, 3), (121, 30, 4, 2))
    ribs = part("03 • Gilt ferrules and stepped bands", gold, .55)
    beds = part("04 • Recessed chasing beds", flat, .45)
    ribs.forged((-102, 34.1, 36.1, 10), (-99, 34.1, 36.1, 10))
    ribs.forged((-96, 33.9, 35.9, 10), (-94, 33.9, 35.9, 10))
    for side in (-1, 1):
        x = 48*side
        beds.forged((x-7, 38, 39, 11), (x+7, 38, 39, 11))
        for e in (-1, 1):
            c = x + 6.5*e
            ribs.forged((c-1.4, 39, 40, 11), (c+1.4, 39, 40, 11))
    # Loft narrow continuous strands around each eight-sided collar.
    braid = part("05 • Double plaited gold wire", gilt)
    rim = octagon(38, 39, 11)
    for side in (-1, 1):
        for strand in (-1, 1):
            rows = []
            for edge in range(8):
                a, b = rim[edge], rim[(edge+1) % 8]
                for step in range(12 if edge % 2 else 4):
                    t = step/(12 if edge % 2 else 4)
                    angle = tau*(edge//2*2 + (.5*t if edge % 2 == 0 else .5+1.5*t))
                    x = side*48 + strand*3.25*sin(angle)
                    y = a[0]+(b[0]-a[0])*t
                    z = a[1]+(b[1]-a[1])*t
                    shift = .012+strand*.008*cos(angle)
                    rows.append([(x+w, y*(1+shift+h), 264+z*(1+shift+h))
                                 for w, h in ((-.61,-.013),(.61,-.013),(.61,.011),(-.61,.011))])
            braid.shell(rows, True)

    # Turned steel tang is protected by a tapered pair of dark langets.
    shaft = part("06 • Tapered steel haft", steel, .6, True)
    shaft.turned((-100, 15, 12), (84, 15, 12), (119, 13.5, 11),
                 (167, 15, 12), (202, 19, 15), (226, 20, 16))
    throat = part("07 • Octagonal socket", steel, .8)
    throat.shell([[(x, y, z) for x, y in octagon(w, d, c)] for z, w, d, c in (
        (177, 17, 14, 4), (198, 22, 17, 6), (215, 23, 19, 6),
        (224, 31, 24, 8), (233, 33, 26, 8))])
    throat.shell([[(x, y, z) for x, y in octagon(w, d, 5)] for z, w, d in (
        (301, 20, 15), (305, 20, 15), (308, 16, 11))])
    ribs.shell([[(x, y, z) for x, y in octagon(w, d, 7)] for z,w,d in (
        (210,24,20), (212,25,21), (215,25,21), (219,29,23))])
    ribs.shell([[(x, y, z) for x, y in octagon(w, d, 5)] for z,w,d in (
        (177,18.5,15.5), (182,19.5,16))])
    ribs.turned((169, 17, 14), (172, 17.5, 14.5))
    pommel = part("08 • Counterweight", steel, .55, True)
    pommel.turned((-112, 16, 13), (-109, 21, 17), (-105, 22, 18),
                  (-96, 22, 18), (-91, 18, 14))
    grip = part("09 • Leather underwrap", welt, 0, True)
    grip.turned((-94, 17, 14), (94, 17, 14))
    for z in (-93, 93):
        ribs.turned((z-3, 20, 16.5), (z-1, 21, 17.5),
                    (z+1, 21, 17.5), (z+3, 20, 16.5))
        ribs.turned((z-8, 19.1, 15.8), (z-6, 19.1, 15.8))
    ribs.turned((-109, 21.5, 17.5), (-107, 22.8, 18.8), (-105, 22.8, 18.8))
    beds.turned((96, 18.5, 15), (107, 17.5, 14))
    ribs.turned((104, 18.7, 15.5), (107, 18.7, 15.5))

    # A continuous skived leather spiral, two pressed grooves and saddle stitches.
    wrap = part("10 • Spiralled oxblood wrap", hide, 0, True)
    stitches = part("11 • Saddle stitches", thread)
    stamps = part("11b • Pressed lozenges", welt)
    def wrap_point(turn, offset, relief):
        a = turn*tau
        def edge(t):
            if t<0:
                return -90+2*t
            if t>11:
                return 86+5*(t-11)
            return -90+16*t
        z = edge(turn)+(edge(turn+1)-edge(turn))*offset/16
        swell = .68*cos(z*pi/47)
        return ((17.9+swell+relief)*cos(a), (14.9+swell+relief)*sin(a), z)
    rows = []
    for i in range(-24,265):
        t = i/24
        rows.append([wrap_point(t, h, d) for h, d in (
            (.15,-.58), (.56,.15), (1.22,.56), (2.02,.59), (2.4,.21),
            (2.87,.6), (7.5,.84), (13.4,.6), (13.8,.24), (14.2,.53),
            (15,.46), (15.74,-.52))])
    wrap.shell([row[::-1] for row in rows])
    for i in range(-12,154):
        t = i/14
        stitches.shell([[wrap_point(a, 3.85+m, r) for m, r in (
            (.38,.48), (.35,.97), (-.35,.97), (-.38,.48))]
            for a in (t, t+.043)])
    for i in range(11):
        for phase in (.25,.75):
            t = i+phase
            for dx in (-.118,0,.118):
                def lozenge(scale, r):
                    return [wrap_point(t+dx+u*scale,8.5+v*scale,r)
                            for u,v in ((.051,0),(0,2.95),(-.051,0),(0,-2.95))]
                stamps.shell([lozenge(1,.84),lozenge(.93,1.07),
                              lozenge(.71,1.07),lozenge(.67,.74)], True)

    # Both cheeks wear the same maker's mark so that it reads in either hand.
    bezel = part("12 • Repoussé escutcheons", bronze, .38)
    seal = part("13 • Blued enamel fields", flat, .12)
    chase = part("14 • Fire gilt sunburst", gilt, .12)
    badge = part("15 • Hammer maker's mark", gold, .27)
    gems = part("16 • Turquoise rune stones", stone)
    sparks = part("17 • Crystal tables and runes", heart)
    studs = part("18 • Brass rivets", gold, .17)

    def diamond(x, z, w, h):
        return [(x+w,z), (x,z+h), (x-w,z), (x,z-h)]

    def crystal(side, x, z, depth, w, h):
        def facets(s):
            return [(x+w*s*a, z+h*s*b) for a,b in (
                (1,0), (.63,.5), (0,1), (-.63,.5), (-1,0),
                (-.63,-.5), (0,-1), (.63,-.5))]
        badge.relief(side, (depth-.25, facets(1.36)), (depth+.7, facets(1.18)))
        seal.stamp(side, depth+.65, .46, facets(1.045))
        gems.relief(side, (depth+.82, facets(1)), (depth+1.31, facets(.94)),
                    (depth+1.3+w*.37, facets(.52)))
        sparks.stamp(side, depth+1.29+w*.37, .094, facets(.49))

    for side in (-1, 1):
        bezel.relief(side, (35, circle(0,264,34.7,48)), (39, circle(0,264,34.7,48)),
                     (41, circle(0,264,32.4,48)))
        badge.relief(side, (40.9, circle(0,264,32.6,48)), (42.2, circle(0,264,31.6,48)))
        seal.stamp(side, 42, .97, circle(0,264,30.2,48))
        chase.relief(side, (42.88,circle(0,264,29.85,48)), (43.27,circle(0,264,29.85,48)),
                    (43.27,circle(0,264,29.4,48)), (42.88,circle(0,264,29.4,48)), close=True)
        # Alternating long and short tapering rays surround the hammer.
        for i in range(26):
            a = tau*(i+.5)/26
            dx, dz = cos(a), sin(a)
            if dz < -.7 and abs(dx) < .36:
                continue
            inner = 13.2+5.2*abs(dx)
            def p(r, t):
                return (dx*r-dz*t, 264+dz*r+dx*t)
            chase.stamp(side, 42.85, .76, [
                p(inner,0), p(inner+1.6,-.89), p(28.9 if i%2 else 25.2,0),
                p(inner+1.6,.89)])
        badge.stamp(side, 42.95, 1.78, [
            (-15,263), (-15,272), (-9,274.8), (8,274.8),
            (14.8,272.7), (14.8,263.2), (8.8,265), (-8.8,265)])
        badge.stamp(side, 42.96, 1.47, [
            (-3.6,266), (3.6,266), (2.75,252), (3.9,246), (-3.9,246), (-2.75,252)])
        chase.stamp(side,44.18,.65,[(-3.85,260.6),(3.85,260.6),(3.85,262.3),(-3.85,262.3)])
        for z in (250,253.3,256.6):
            chase.stamp(side,44.31,.44,[(-2.95,z),(2.95,z+1.3),(2.95,z+2.2),(-2.95,z+.9)])
        chase.stamp(side, 44.16, .8, [(-4.5,244),(4.5,244),(4.5,247),(-4.5,247)])
        for k in (-1,1):
            x = 9*k
            chase.stamp(side, 44.48, .75, [(x-1,264.6),(x+1,264.6),(x+1,274.5),(x-1,274.5)])
            for corner in (-1,1):
                cx,cz = 32*k, 264+corner*23.4
                studs.relief(side, (37,circle(cx,cz,2.3,10)), (39.2,circle(cx,cz,2.3,10)),
                             (40.1,circle(cx,cz,1.6,10)))
        crystal(side,0,270,44.65,2.7,3.9)
        # Raised plunge-cut border down each langet.
        def lancet(s):
            return [(x*s,163+(z-163)*s) for x,z in (
                (14,166), (10,178), (0,193), (-10,178),
                (-14,166), (-10,149), (0,127), (10,149))]
        bezel.relief(side,(9,lancet(1.03)), (17.4,lancet(1.03)), (18.9,lancet(1)))
        badge.stamp(side,18.6,.82,lancet(.965))
        seal.stamp(side,19.33,.75,lancet(.87))
        crystal(side,0,164,19.99,7,16)
        for z,dy in ((142,-3.5),(185,2.4)):
            chase.stamp(side,20.03,.55, [(-3.6,z), (0,z+dy), (3.6,z),
                                        (0,z+.42*dy)])
        for k in (-1, 1):
            studs.relief(side,(18.8,circle(k*10.4,164,1.2,8)),(20.9,circle(k*10.4,164,.97,8)))
            studs.relief(side,(16.4,circle(k*12,202,2.2,10)), (18.5,circle(k*12,202,2.2,10)),
                         (19.2,circle(k*12,202,1.65,10)))
        bezel.stamp(side,16.45,2.32,diamond(0,200,6.7,11))
        seal.stamp(side,18.75,.32,diamond(0,200,5.4,9.3))
        sparks.stamp(side,19.03,.22,[(0,207), (3.27,200), (.85,202.1),
                                    (.41,194), (-.41,194), (-.85,202.1), (-3.27,200)])
        crystal(side,0,117,11.13,3.55,5.8)
        crystal(side,0,-100,17.8,4.5,5)
        # A narrow contrasting panel flows into the wedge of the peen.
        def panel(s):
            return [(82+(x-82)*s,264+(z-264)*s) for x,z in (
                (103,264),(95,272),(62,282),(68,264),(62,246),(95,256))]
        bezel.stamp(side,28.6,2.8,panel(1))
        chase.stamp(side,31.3,.65,panel(.95))
        seal.stamp(side,31.85,.52,panel(.86))
        crystal(side,82,264,32.26,6.6,7.8)
        for x, w, h in ((95,1.72,2.6),(71.1,1.08,1.94)):
            sparks.stamp(side,32.35,.65,diamond(x,264,w,h))
        # A smith's three-stroke hallmark on the near side of the neck.
        for k in (-1,1):
            bezel.stamp(side,26.4,2.8,[(k*4-74,248), (k*4-73,248),
                                      (k*4-73,280), (k*4-74,280)])
        sparks.stamp(side,26.9,1.05,[(-74,274),(-70,266),(-73,267),
                                    (-73,257),(-74,255),(-75,265),(-78,263)])
    for p in parts:
        p.finish_mesh(collection, socket)
    return collection


def studio(destination, quick=False):
    """Build the isolated review scene and export only the detached prop."""
    out = Path(destination).resolve()
    out.mkdir(exist_ok=True, parents=True)
    scene = bpy.data.scenes.new("Daybreak • inspection")
    bpy.context.window.scene = scene
    collection = build_hammer(scene)
    scene.world = bpy.data.worlds.new("Slate studio")
    if scene.world.node_tree is None:
        scene.world.use_nodes = True
    background = scene.world.node_tree.nodes.get("Background")
    background.inputs[0].default_value = (.048,.065,.105,1)
    background.inputs[1].default_value = .48
    scene.render.engine = 'CYCLES'
    scene.cycles.samples = 4 if quick else 9
    scene.cycles.use_denoising = True
    scene.cycles.max_bounces = 4
    scene.render.image_settings.file_format = 'PNG'
    scene.render.resolution_percentage = 100
    scene.view_settings.view_transform = 'AgX'
    scene.view_settings.look = 'AgX - Medium High Contrast'

    def area(name, point, energy, width, height, color):
        light = bpy.data.lights.new(name, 'AREA')
        light.shape = 'RECTANGLE'
        light.energy, light.size, light.size_y = energy, width, height
        light.color = color
        lamp = bpy.data.objects.new(name, light)
        scene.collection.objects.link(lamp)
        lamp.location = point
        lamp.rotation_euler = (Vector((0,0,.14))-lamp.location).to_track_quat('-Z','Y').to_euler()

    area("Northlight", (-.36,-.36,.58), 5.7, .35,.55, (1,.833,.655))
    area("Anvil", (-.49,.47,.134), 2.6, .3,.5, (.65,.74,1))
    area("Edge", (.42,.11,.46), 9,.16,.48, (.74,.825,1))
    area("Foot", (-.18,.1,-.15), 3,.2,.26, (1,.44,.18))
    area("Card", (.14,-.38,.04), 2,.27,.4, (.79,.84,1))
    data = bpy.data.cameras.new("Inspection")
    cam = bpy.data.objects.new("Inspection", data)
    data.type = 'ORTHO'
    scene.collection.objects.link(cam)
    scene.camera = cam

    def shot(name, target, offset, angle, span, w, h):
        scene.render.resolution_x = w//2 if quick else w*3//4
        scene.render.resolution_y = h//2 if quick else h*3//4
        data.ortho_scale = span
        cam.location = Vector(target)+Vector(offset)
        cam.rotation_mode = 'QUATERNION'
        cam.rotation_quaternion = (-Vector(offset)).to_track_quat('-Z','Y') @ Quaternion((0,0,1),angle)
        scene.render.filepath = str(out/(name+'.png'))
        bpy.ops.render.render(write_still=True)

    shot('detail', (0,0,.234), (.43,-1,.28), -.12, .298, 1720, 1200)
    if not quick:
        shot('reverse', (.026,0,.115), (.39,1,-.2), -.31, .505, 1440, 1720)
    shot('hammer', (.035,0,.122), (-.52,-1,.29), .5, .5, 1440, 1720)
    bpy.context.view_layer.update()
    dg = bpy.context.evaluated_depsgraph_get()
    meshes = [ob.evaluated_get(dg).data for ob in collection.objects if ob.type=='MESH']
    coords = [v.co for m in meshes for v in m.vertices]
    dimensions = [max(p[i] for p in coords)-min(p[i] for p in coords) for i in range(3)]
    stats = dict(meshes=len(meshes), vertices=sum(len(m.vertices) for m in meshes),
                 triangles=sum(len(m.loop_triangles) for m in meshes), dimensions=dimensions)
    print("HAMMER", stats)
    (out/'metrics.json').write_text(json.dumps(stats, indent=2))
    if not quick:
        scene.render.filepath = "//hammer.png"
        bpy.data.libraries.write(str(out/'Borim-Daybreak.blend'), {scene}, compress=True)
        bpy.ops.export_scene.gltf(filepath=str(out/'Borim-Daybreak.glb'),
                                  export_format='GLB', collection=collection.name,
                                  export_apply=True, export_yup=True, export_cameras=False,
                                  export_lights=False)


if __name__ == "__main__" and "--hammer-build" in sys.argv and bpy.app.background:
    studio(sys.argv[sys.argv.index("--hammer-build")+1], "--quick" in sys.argv)
