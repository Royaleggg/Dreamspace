"""Replace Borim's fused hands immediately after finish.sculpt, before skinning.

All measurements below are in millimetres in Borim's local frame. For both
hands x increases towards the outside of the body. Mirror only at insertion.
The existing albedo supplies every finish, including the enamel and nails.
"""

from math import sin, cos, tau, pi
import bmesh
import numpy as np
from mathutils import Vector


_PAINT = {
    'skin': (210, 138, 112, 21), 'tan': (188, 113, 87, 8),
    'nail': (235, 172, 150, 5), 'tip': (245, 191, 162, 4),
    'crease': (152, 81, 61, 5), 'hide': (86, 50, 40, 8),
    'welt': (56, 36, 31, 7), 'gold': (198, 132, 54, 5),
    'bronze': (133, 77, 33, 5), 'shine': (252, 197, 109, 4),
    'steel': (71, 66, 72, 8), 'silver': (142, 139, 147, 5),
    'slate': (47, 42, 46, 7), 'black': (28, 21, 24, 7),
    'cyan': (15, 191, 193, 3), 'ice': (100, 233, 222, 3)
}


def _palette(image):
    """Find broad, stable paint samples after each independent atlas unwrap."""
    w, h = image.size
    if min(w,h)<64:
        raise ValueError("Borim requires a loaded color atlas")
    raw = np.empty(w*h*4, dtype=np.float32)
    image.pixels.foreach_get(raw)
    pixels = raw.reshape(h,w,4)[:,:,:3]
    # Blender's byte image buffers expose the original PNG samples. Float
    # buffers instead hold linear RGB and need linear targets.
    linear = image.is_float
    step = max(2,min(w,h)//600)
    margin = min(32,min(w,h)//4)
    yy,xx = np.mgrid[margin:h-margin:step,margin:w-margin:step]
    samples = pixels[yy,xx]
    palette = {}
    for name,(r,g,b,span) in _PAINT.items():
        target = np.array([r,g,b],np.float32)/255.
        if linear:
            target = np.where(target<=.04045, target/12.92, ((target+.055)/1.055)**2.4)
        radius = min(margin-1,max(2,round(span*min(w,h)/3072)))
        distance = np.sum((samples-target)**2,axis=-1).ravel()
        n = min(2200, len(distance)-1)
        closest = np.argpartition(distance,n)[:n]
        x,y = xx.ravel()[closest], yy.ravel()[closest]
        error = np.zeros(len(closest),np.float32)
        tonal = []
        for i in np.linspace(-radius,radius,5,dtype=int):
            for j in np.linspace(-radius,radius,5,dtype=int):
                error += np.sum((pixels[y+i,x+j]-target)**2,axis=-1)
                if name=='skin':
                    tonal.append(pixels[y+i,x+j])
        if tonal:
            # Keep natural variation in the skin while rejecting edge pixels
            # from unrelated UV islands, which read as dirt at the knuckles.
            mean = np.mean(tonal,axis=0)
            std = np.std(tonal,axis=0)
            error = np.sum((mean-target)**2+1.6*(std-.05)**2,axis=-1)
        k = int(np.argmin(error))
        palette[name] = ((x[k]+.5)/w,(y[k]+.5)/h,radius*.89/w,radius*.89/h)
    return palette


def _paint(face, uv, palette, finish):
    x,y,w,h = palette[finish]
    if finish=='skin':
        # A single projection across the whole hand lets the tonal variation
        # in the forearm sample run naturally over the palm and knuckles.
        for loop in face.loops:
            p=loop.vert.co
            u=(p.y+.06)*10.2-(p.x+.4)*4.4
            v=(p.z-.64)*9.65+p.x+.4
            loop[uv].uv=(x+w*u,y+h*v)
        return
    # Distinct face-corner UVs keep tangents finite. Reuse only the inside of
    # the selected patch so bilinear filtering never hits a neighbouring island.
    for i,loop in enumerate(face.loops):
        a = i*tau/len(face.loops)
        loop[uv].uv = (x+.39*w*cos(a), y+.39*h*sin(a))


def _cut_cuff(bm, sign, uv, palette, mask):
    """Slice the forearm just inside its existing bracer and seal the cut."""
    height = .738 if sign==1 else .725
    region = {v for v in bm.verts if sign*v.co.x>.282 and v.co.z<.87}
    geom = list(region)
    geom.extend(e for e in bm.edges if all(v in region for v in e.verts))
    geom.extend(f for f in bm.faces if all(v in region for v in f.verts))
    bmesh.ops.bisect_plane(bm,geom=geom,dist=.000001,plane_co=(sign*.390,0,height),
                           plane_no=(.18*sign,.04,1),clear_inner=True)
    boundary = [e for e in bm.edges if e.is_boundary and
                all(v.co.x*sign>.28 and abs(v.co.z-height)<.035 for v in e.verts)]
    if not boundary:
        raise ValueError("Wrist section not found on Borim's sculpt")
    closed = bmesh.ops.holes_fill(bm,edges=boundary,sides=0)['faces']
    cap_count = sum(len(f.verts)-2 for f in closed)
    for face in closed:
        _paint(face,uv,palette,'slate' if sign==1 else 'hide')
        for loop in face.loops:
            loop[mask].uv=(1.,float(sign==1))
        face.smooth = False
    bmesh.ops.triangulate(bm,faces=[f for f in bm.faces if len(f.verts)>3])
    return cap_count


V = Vector
X, Y, Z = V((1,0,0)), V((0,1,0)), V((0,0,1))
# With a relaxed forearm the thumb faces forward and slightly inward.
BACK = V((.886,-.464,0)).normalized()
ROW = V((.464,.886,0)).normalized()


class _Hand:
    def __init__(self, bm, side, lod, uv, paint, mask):
        self.bm,self.side,self.lod,self.uv,self.paint = bm,side,lod,uv,paint
        self.mask=mask
        self.faces = []
        self.shapes = list(bm.verts.layers.shape.values())
        self.count = 0

    def point(self, p):
        v = self.bm.verts.new((p.x*self.side*.001,p.y*.001,p.z*.001))
        for layer in self.shapes:
            v[layer] = v.co
        return v

    def face(self, points, finish, smooth=False):
        face = self.bm.faces.new(points)
        face.smooth = smooth
        self.faces.append(face)
        self.count += len(points)-2
        _paint(face,self.uv,self.paint,finish)
        for loop in face.loops:
            loop[self.mask].uv=(1.,float(self.side==1))

    def loft(self, rows, colors, smooth=True):
        rings = [[self.point(p) for p in row] for row in rows]
        n = len(rings[0])
        if isinstance(colors,str):
            colors = [colors]*(len(rows)-1)
        for i,(a,b) in enumerate(zip(rings,rings[1:])):
            for j in range(n):
                k = (j+1)%n
                self.face([a[j],a[k],b[k],b[j]],colors[i],smooth)
        self.face(rings[0][::-1],colors[0],smooth)
        self.face(rings[-1],colors[-1],smooth)

    def tube(self, profiles, colors, n, u=BACK, v=ROW, smooth=True, exponent=1.):
        def curve(a):
            return (1 if a>=0 else -1)*abs(a)**exponent
        xy = [(curve(cos(j*tau/n)),curve(sin(j*tau/n))) for j in range(n)]
        self.loft([[V(c)+u*(r*x)+v*(s*y) for x,y in xy]
                   for c,r,s in profiles],colors,smooth)

    def turn(self, a,b,sections,colors,n=8, smooth=False):
        axis = (b-a).normalized()
        u = axis.cross(Y if abs(axis.y)<.93 else X).normalized()
        v = axis.cross(u)
        self.tube([(a.lerp(b,t),r,r) for t,r in sections],colors,n,u,v,smooth)

    def pin(self,center,axis,radius):
        normal = axis.normalized()
        a,b = center-normal*.9,center+normal*2.1
        if self.lod or radius<9:
            self.turn(a,b,[(0,radius),(1,radius*.72)],'gold',5 if self.lod or radius<4 else 6)
        else:
            self.turn(a,b,[(0,radius),(.6,radius),(1,radius*.76)],
                      ['bronze','shine'],8)

    def cuff(self):
        steel = self.side>0
        x,y,z = (389,-13,739) if steel else (390,-32,726)
        n = (16,12,8)[self.lod]
        rings = []
        for dz,rx,ry in ((12,39,45),(4,41,47),(-9,39,44),(-14,34,39)):
            row = []
            for i in range(n):
                dx,dy = rx*cos(i*tau/n),ry*sin(i*tau/n)
                row.append(V((x+dx-dz*.28,y+dy+dz*.38,z+dz-.18*dx-.04*dy)))
            rings.append(row)
        self.loft(rings,['gold','steel','bronze'] if steel else ['welt','hide','welt'])
        if self.lod<2:
            for i in range(-3,3):
                a = i*pi/4
                d = V((cos(a),sin(a),0))
                p = V((x+1+40*cos(a),y-1+46*sin(a),z-3-7*cos(a)-2*sin(a)))
                self.pin(p,d,3 if steel else 2.1)

    def finish(self):
        bmesh.ops.recalc_face_normals(self.bm,faces=self.faces)
        bmesh.ops.triangulate(self.bm,faces=self.faces)
        return self.count

    def paths(self):
        # The knuckle line slopes down to the middle finger, then rises to
        # the little finger. Flexion increases towards the ulnar side.
        dy = 14 if self.side>0 else 0
        dz = 5 if self.side>0 else 0
        for i,(offset,r,length,curl,rise) in enumerate((
                (-37,11.45,82,24,3),(-12,11.6,88,31,0),
                (13,10.75,80,36,3),(36,9.25,65,38,10))):
            base = V((420,-60+dy,636+dz+rise))+ROW*offset
            spread = (i-1.5)*2.25
            middle = base+BACK*6+ROW*spread-Z*(length*.43)
            end = base-BACK*(curl*.23)+ROW*(spread*1.4)-Z*(length*.77)
            tip = base-BACK*(curl*.88)+ROW*(spread*1.55)-Z*(length*.99)
            yield [base,middle,end,tip],r,ROW
        # The thumb has a saddle at the palm and two phalanges. Its nail
        # faces the viewer as it turns away from the four curled fingers.
        shift = V((0,dy,dz))
        yield [V(p)+shift for p in ((392,-65,687),(364,-92,669),
                                    (348,-106,646),(341,-109,624))],13.4,V((-.91,.415,0))

    def nail(self, a,b,r,v,thumb):
        t = (b-a).normalized()
        side = (v-t*t.dot(v)).normalized()
        normal = t.cross(side)
        if thumb:
            normal = -normal
        start = a.lerp(b,.17)
        end = a.lerp(b,.91)
        rows=[]
        for f,width,height in ((0,.34,.77),(.2,.52,.855),(.74,.51,.758),(.94,.4,.616)):
            p = start.lerp(end,f)
            rows.append([p+side*(r*width*x)+normal*(r*(height+y))
                         for x,y in ((-1,-.18),(-.77,-.05),(0,.018),(.77,-.05),
                                     (1,-.18),(0,-.36))])
        self.loft(rows,['nail','nail','tip'])

    def skin_finger(self, joints, r, lateral, thumb=False):
        a,b,c,d = joints
        # Rounded cuticle beds, a slight swell at each joint and a taper
        # towards the free edge of the nail.
        profile = [(a.lerp(b,-.27),.65),(a,1.09),(a.lerp(b,.35),.98),
                   (a.lerp(b,.76),.91),(b,1),(b.lerp(c,.21),.955),
                   (b.lerp(c,.75),.845),(c,.895),(c.lerp(d,.21),.835),
                   (c.lerp(d,.59),.81),(c.lerp(d,.84),.705),
                   (c.lerp(d,.97),.47),(d,.225)]
        if self.lod==1:
            profile = [profile[i] for i in (0,1,3,4,6,7,9,10,12)]
        if self.lod==2:
            profile = [profile[i] for i in (0,1,4,7,9,12)]
        if self.lod==0:
            # Round both hinge transitions without blending the fingertip.
            profile.insert(4,(a.lerp(b,.91),.97))
            profile.insert(9,(c.lerp(d,.09),.881))
        n = (10,8,6)[self.lod]
        rows = []
        for i,(p,scale) in enumerate(profile):
            tangent = (profile[min(i+1,len(profile)-1)][0]-profile[max(i-1,0)][0]).normalized()
            u = tangent.cross(lateral).normalized()
            v = u.cross(tangent).normalized()
            rows.append([p+(u*cos(j*tau/n)+v*(.94*sin(j*tau/n)))*r*scale for j in range(n)])
        self.loft(rows,'skin')
        if self.lod<2:
            self.nail(c,d,r,lateral,thumb)

    def natural(self):
        self.cuff()
        n = (16,12,8)[self.lod]
        palm = [((390,-30,732),30,36),((394,-37,712),29.5,36),
                ((399,-45,697),29,39),((406,-52,676),28.5,45),
                ((413,-57,659),25.5,48),((419,-60,644),19,48),
                ((420,-60,636),14,46),((421,-60,630),8,39)]
        # Break up the palm edge into the four metacarpal heads. Let the
        # little finger root sit higher than the middle knuckle.
        rows=[]
        for i,(center,width,span) in enumerate(palm):
            ring=[]
            for j in range(n):
                angle=tau*j/n
                def rounded(a):
                    return (1 if a>=0 else -1)*abs(a)**.8
                along=rounded(sin(angle))*span
                depth=rounded(cos(angle))*width
                strength=max(0,(i-3)/4)
                arch=along*along*.004+max(0,along)*.077
                bulge=-cos(along*pi/12)
                shift=(arch-3*bulge)*strength
                depth+=strength*bulge*2.6
                ring.append(V(center)+ROW*along+BACK*depth+Z*shift)
            rows.append(ring)
        self.loft(rows,'skin')
        # Thenar eminence and web bridge the opposed thumb and palm.
        self.tube([((393,-46,708),14,17),((389,-56,695),20,26),
                   ((387,-61,680),22,30),((388,-64,666),20,25),
                   ((393,-66,656),13,16),((398,-64,651),6,9)],'skin',min(n,12))
        for i,(joints,r,lateral) in enumerate(self.paths()):
            self.skin_finger(joints,r,lateral,i==4)

    def mechanical_finger(self, joints, r, lateral, thumb):
        n = (8,6,5)[self.lod]
        for idx,(a,b) in enumerate(zip(joints,joints[1:])):
            # Individual cross pins pass through the pivot of each phalanx.
            axis = lateral.normalized()
            radius = r*(1.,.92,.815)[idx]
            if self.lod==0:
                rings=[(0,.66*radius),(.14,.91*radius),(.86,.91*radius),(1,.66*radius)]
                colors=['steel','black','steel']
            else:
                rings=[(0,.79*radius),(1,.79*radius)]
                colors='slate'
            self.turn(a-axis*radius*.88,a+axis*radius*.88,rings,colors,n)
            if self.lod<2:
                for s in (-1,1):
                    center = a+axis*(s*.85*radius)
                    self.pin(center,axis*s,.71*radius)
            # Telescoping dark steel with lighter chamfers, then a dorsal
            # brass runner shaped to clear the adjoining knuckle.
            if self.lod==0:
                rings=[(.09,.64*radius),(.23,.94*radius),(.67,.885*radius),
                       (.89,.81*radius),(.99 if idx==2 else .93,.58*radius)]
                colors=['silver','steel','gold' if idx==2 else 'steel','bronze' if idx==2 else 'silver']
            elif self.lod==1:
                rings=[(.09,.66*radius),(.27,.94*radius),(.8,.86*radius),(.97,.66*radius)]
                colors=['silver','steel','gold' if idx==2 else 'silver']
            else:
                rings=[(.08,.86*radius),(.8,.88*radius),(.97,.62*radius)]
                colors=['steel','gold']
            self.turn(a,b,rings,colors,n,True)
            if self.lod<2:
                u = (b-a).cross(axis).normalized()
                if thumb:
                    u = -u
                rails=[]
                for t,w,h in ((.21,.51,.9),(.42,.49,.95),(.8,.28,.88)):
                    p = a.lerp(b,t)
                    rails.append([p+axis*(x*radius*w)+u*((h+y)*radius)
                                  for x,y in ((-1,-.18),(-.8,0),(0,.08),(.8,0),(1,-.18),(0,-.37))])
                self.loft(rails,'gold' if idx==2 else 'silver',False)
                if idx==0 and self.lod==0:
                    self.pin(a.lerp(b,.44)+u*radius,u,2.45)

    def mechanical(self):
        self.cuff()
        n=(10,9,7)[self.lod]
        self.tube([((389,-13,740),27,33),((394,-19,722),27,32),
                   ((398,-23,710),25,31),((403,-28,699),28,34)],
                  ['black','slate','bronze'],n,exponent=.8)
        # Wrist bearing, palm chassis and thumb saddle.
        self.turn(V((395,-22,712))-ROW*35,V((395,-22,712))+ROW*35,
                  [(0,15),(.09,19),(.91,19),(1,15)],['gold','steel','gold'],n)
        self.tube([((402,-27,705),25,31),((407,-34,692),26,38),
                   ((417,-41,666),24,44),((420,-46,646),21,47),((420,-46,638),9,42)],
                  ['slate','steel','slate','black'],n,exponent=.64)
        self.tube([((392,-44,703),19,21),((389,-52,689),22,24),
                   ((387,-53,670),18,25),((390,-50,660),10,15)],
                  ['slate','steel','bronze'],n,exponent=.75)

        # Armour in the plane of the back of the hand. The sidewall, rolled
        # rim, enamel bed and inset stone are separate layers of the casting.
        def plate_point(x,z,depth):
            return V((412-.32*(z-678),-38+.29*(z-678),z))+BACK*depth+ROW*x

        def plate(outline, levels,colors):
            self.loft([[plate_point(x*scale,676+(z-676)*scale,d) for x,z in outline]
                       for d,scale in levels],colors,False)
        outline=[(-32,705),(-12,711),(12,711),(32,705),(36,676),
                 (43,649),(29,642),(-29,642),(-43,649),(-36,676)]
        plate(outline,[(9,1),(22,1),(25,.954)],['steel','shine'])
        plate(outline,[(24,.88),(26,.86)],'slate')
        panel=[(-18,700),(0,705),(18,700),(19,670),(25,652),(0,645),(-25,652),(-19,670)]
        plate(panel,[(25,1),(29,.95),(30,.84)],['gold','silver'])
        stone=[(0,699),(11,676),(0,653),(-11,676)]
        plate(stone,[(29,1),(32,.85)],'bronze')
        plate(stone,[(31,.78),(34,.64),(36,.19)],['cyan','ice'])
        if self.lod<2:
            for s in (-1,1):
                for z,w in ((699,24),(655,32)):
                    self.pin(plate_point(w*s,z,26),BACK,3.7)
                # Inlaid rails echo the arm's blue runework.
                rail=[(23*s,692),(27*s,688),(30*s,670),(27*s,675)]
                plate(rail,[(25.5,1),(26.7,1)],'cyan')
                for a,b in [((19*s,701),(24*s,676)),((24*s,676),(29*s,651))]:
                    self.turn(plate_point(*a,26),plate_point(*b,26),
                              [(0,1.3),(1,1.3)],'gold',5)
            if self.lod==0:
                for s in (-1,1):
                    self.pin(V((395,-22,712))+ROW*(s*35),ROW*s,11)
                    start=V((395,-22,712))+ROW*(s*37)
                    self.turn(start,start+ROW*(s*1.7),[(0,6.7),(.65,6.7),(1,4.8)],
                              ['black','steel'],8)
                    self.turn(start+ROW*(s*1.6),start+ROW*(s*2.1),
                              [(0,3.2),(1,2.7)],'gold',6)
                for i in (-1,0,1):
                    a = V((397,-35,696))+ROW*(i*15)-BACK*12
                    b = V((417,-46,649))+ROW*(i*19)-BACK*18
                    self.turn(a,b,[(0,2.8),(.55,3.2),(1,1.8)],'bronze',6)
        for i,(joints,r,lateral) in enumerate(self.paths()):
            self.mechanical_finger(joints,r,lateral,i==4)


def replace_hands(body, lod=0):
    """Rebuild ten digits in body.data. Return the triangle budget by hand.

    Use lod 0 for the hero, 1 for medium and 2 for distant characters. Run
    once on each untouched sculpt before assigning the skeleton and keys.
    All edits remain in a temporary BMesh until both hands have been built.
    """
    if lod not in (0,1,2):
        raise ValueError("Hand LOD must be 0, 1 or 2")
    mesh=body.data
    image=next(node.image for node in mesh.materials[0].node_tree.nodes
               if node.type=='TEX_IMAGE' and node.image)
    paint=_palette(image)
    bm=bmesh.new()
    try:
        bm.from_mesh(mesh)
        if not mesh.uv_layers.active:
            raise ValueError("Missing albedo UVs")
        if bm.loops.layers.uv.get('HandMask') is not None:
            raise ValueError("Hands already fitted")
        mask=bm.loops.layers.uv.new('HandMask')
        uv=bm.loops.layers.uv.get(mesh.uv_layers.active.name)
        if uv is None:
            raise ValueError("Missing albedo UVs")
        for face in bm.faces:
            for loop in face.loops:
                loop[mask].uv=(0.,0.)
        counts={}
        for side,label in ((-1,'natural'),(1,'mechanical')):
            cap_count = _cut_cuff(bm,side,uv,paint,mask)
            hand = _Hand(bm,side,lod,uv,paint,mask)
            if side==1:
                hand.mechanical()
            else:
                hand.natural()
            counts[label]=hand.finish()+cap_count
        if sum(counts.values())>7000:
            raise ValueError("Hand topology exceeds 7000 triangles: "+str(counts))
        if any(not e.is_manifold for e in bm.edges):
            raise ValueError("Open hand seam")
        bm.normal_update()
        bm.to_mesh(mesh)
        mesh.uv_layers.active_index=0
        mesh.uv_layers[0].active_render=True
        mesh.update()
        return counts
    finally:
        bm.free()
