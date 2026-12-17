"""Low relief jewelry fitted to the projected concept in the front orthographic view."""
import bmesh
from math import sin, cos, tau
from mathutils import Vector
from mathutils.bvhtree import BVHTree

def fittings(body, lod, palette, paint):
    if lod==2:
        return
    mesh=body.data
    bm=bmesh.new()
    bm.from_mesh(mesh)
    uv=bm.loops.layers.uv.active
    tree=BVHTree.FromBMesh(bm)
    added=[]
    image=next(n.image for n in mesh.materials[0].node_tree.nodes if n.type=='TEX_IMAGE')
    colors=palette(image)

    def face(vs,color,smooth=False):
        f=bm.faces.new(vs)
        f.smooth=smooth
        paint(f,uv,colors,color)
        if len(bm.loops.layers.uv)>1:
            for loop in f.loops:
                loop[bm.loops.layers.uv[1]].uv=(1,1)
        added.append(f)

    def tube(points,thickness):
        rings=[]
        n=6 if lod==0 else 4
        for i,p in enumerate(points):
            d=(points[(i+1)%len(points)]-points[i-1]).normalized()
            u=d.cross(Vector((0,1,0))).normalized()
            v=d.cross(u)
            rings.append([bm.verts.new(p+thickness*(u*cos(tau*j/n)+v*sin(tau*j/n))) for j in range(n)])
        for i in range(len(points)):
            for j in range(n):
                a,b=rings[i-1],rings[i]
                shade='shine' if j==0 else 'bronze' if j==n//2 else 'gold'
                face([a[j-1],a[j],b[j],b[j-1]],shade,True)

    # Hoop centers lie slightly inside the ear lobe so they follow head turns.
    for sign in (-1,1):
        hit=tree.ray_cast((sign*.19,.010,1.260),(-sign,0,0))[0]
        if hit is not None:
            n=16 if lod==0 else 10
            center=hit+Vector((sign*.003,-.002,-.005))
            tube([center+Vector((sign*.006*cos(tau*i/n),.003*cos(tau*i/n),.008*sin(tau*i/n))) for i in range(n)],.0015)

    def front(u,v,depth):
        # Reference units are pixels on the 900 px front inspection camera.
        x,z=(u-450)*1.48/900,.719+(450-v)*1.48/900
        hit=tree.ray_cast((x,-.6,z),(0,1,0))[0]
        if hit is None:
            raise ValueError('Fitting falls outside the character')
        return hit-Vector((0,depth,0))

    def gem(x,y,rx,ry):
        rings=[]
        for size,height in [(1.10,-.002),(.99,.001),(.78,.002),(.5,.005)]:
            rings.append([bm.verts.new(front(x+size*rx*u,y+size*ry*v,height))
                        for u,v in [(0,-1),(.72,-.33),(1,0),(.72,.33),(0,1),(-.72,.33),(-1,0),(-.72,-.33)]])
        for i in range(1,len(rings)):
            for j in range(8):
                a,b=rings[i-1],rings[i]
                c=('bronze','gold','cyan')[i-1]
                if j in (0,7,1):
                    c=('gold','shine','ice')[i-1]
                face([a[j-1],a[j],b[j],b[j-1]],c)
        face(rings[0],'bronze')
        face(rings[-1],'ice')
    # Clasp, pouch and greaves. Keep the engraved surrounds in the atlas.
    for spec in [(518,224,6.4,6.6),(351.5,460,6.1,9),(360.5,746,7.2,10.2),(539.5,746,7.2,10.2)]:
        gem(*spec)
    if lod==0:
        # Fine burnished lip on the double beard ferrules, set into the hair.
        for x in (424,475):
            for y in (209,228):
                curve=[]
                for j in range(20):
                    angle=tau*j/20
                    curve.append(front(x+13.6*cos(angle),y-1.7*sin(angle),.0025*sin(angle)-.001))
                tube(curve,.00124)
    bmesh.ops.recalc_face_normals(bm,faces=added)
    bmesh.ops.triangulate(bm,faces=added)
    assert all(e.is_manifold for e in bm.edges)
    bm.to_mesh(mesh)
    bm.free()
    mesh.update()
