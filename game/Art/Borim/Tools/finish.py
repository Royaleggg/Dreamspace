"""Finish Borim's 1.43 m reconstruction in the studio. No scene clearing or downloads."""
import bpy
import bmesh
import math
from mathutils import Vector

def ease(lo,hi,v):
    f = min(1.,max(0.,(v-lo)/(hi-lo)))
    return f*f*(3.-2.*f)

def activate(o):
    bpy.ops.object.select_all(action='DESELECT')
    o.select_set(True)
    bpy.context.view_layer.objects.active = o

def sculpt(o):
    # Weld split GLB vertices without welding their face-corner UVs.
    activate(o)
    mesh = o.data
    if mesh.has_custom_normals:
        bpy.ops.mesh.customdata_custom_splitnormals_clear()
    bm = bmesh.new()
    bm.from_mesh(mesh)
    shared, weld = {}, {}
    for v in bm.verts:
        first = shared.setdefault(tuple(v.co),v)
        if v is not first:
            weld[v]=first
    bmesh.ops.weld_verts(bm, targetmap=weld)
    assert not any(not e.is_manifold for e in bm.edges), 'Check incoming volume'
    bm.to_mesh(mesh)
    bm.free()
    # Push the face forward from under the hair, shape the bridge, muzzle,
    # cheekbones and brows, and seat the soles firmly on the ground.
    for v in mesh.vertices:
        x,y,z = v.co
        a = abs(x)
        def fall(c,w,h,t):
            return math.exp(-((a-c)/w)**2-((z-h)/t)**2)
        front = ease(.105,-.025,y)
        # The facial landmarks, apron rings and crown are measured on the
        # front painting. Preserve their projected positions while adding depth.
        v.co.y -= front*(
            .044*fall(0,.109,1.264,.115)
            + .032*fall(0,.022,1.258,.019)
            + .016*fall(0,.062,1.367,.023)
            + .014*fall(0,.073,1.348,.046)
            + .009*fall(0,.042,1.235,.029)
            + .013*fall(0,.015,1.279,.029)
            + .014*fall(.052,.024,1.264,.026)
            + .010*fall(.034,.029,1.309,.014)
            - .006*fall(.035,.020,1.289,.014)
            + .024*fall(0,.076,1.153,.081)
            + .019*fall(.041,.020,1.102,.058)
            + .008*fall(.048,.025,1.057,.041)
            + .007*fall(.100,.025,.995,.021)
            + .007*fall(.124,.027,1.087,.025)
            + .006*fall(.011,.049,.812,.026)
            + .010*fall(.026,.019,1.227,.011)
            + .008*fall(0,.044,1.199,.022))
        # Bring the topknot behind the crown and open up both ear silhouettes.
        v.co.y += .043*ease(1.381,1.413,z)
        v.co.y -= .022*ease(.070,.145,y)*ease(1.367,1.396,z)
        v.co.y += .010*ease(.067,.094,y)*fall(0,.055,1.345,.034)
        v.co.y -= .012*ease(.095,.145,y)*fall(0,.111,1.225,.065)
        v.co.x += math.copysign(1,x)*.004*fall(.091,.023,1.265,.036)*math.exp(-((y-.056)/.031)**2)
        if z < .035:
            v.co.z *= ease(.009,.035,z)
    # Simplification is done before unwrapping each level. Never collapse
    # triangles after baking as that can interpolate across unrelated UV charts.
    mesh.update()
    mesh.polygons.foreach_set('use_smooth',[True]*len(mesh.polygons))
    bm = bmesh.new()
    bm.from_mesh(mesh)
    assert all(e.is_manifold for e in bm.edges)
    print('Welded surface',len(bm.verts),len(bm.faces),'closed')
    bm.free()

def skeleton(coll, body):
    # Standard Mixamo body names. The apron shares both thighs at its center.
    arm = bpy.data.armatures.new('Firebeard | skeleton')
    rig = bpy.data.objects.new('Borim',arm)
    coll.objects.link(rig)
    rig.show_in_front = True
    arm.display_type='STICK'
    activate(rig)
    bpy.ops.object.mode_set(mode='EDIT')
    bones = arm.edit_bones
    def bone(name,start,end,parent=None):
        b = bones.new('mixamorig:'+name)
        b.head, b.tail = start,end
        if parent:
            b.parent = bones['mixamorig:'+parent]
    bone('Hips',(0,.025,.638),(0,.035,.735))
    bone('Spine',(0,.035,.735),(0,.045,.846),'Hips')
    bone('Spine1',(0,.045,.846),(0,.055,.96),'Spine')
    bone('Spine2',(0,.055,.96),(0,.062,1.13),'Spine1')
    bone('Neck',(0,.062,1.13),(0,.062,1.21),'Spine2')
    bone('Head',(0,.062,1.21),(0,.065,1.38),'Neck')
    for sign,side in ((1,'Left'),(-1,'Right')):
        shoulder=(.184*sign,.078,1.095)
        elbow=(.281*sign,.058,.921)
        wrist=(.387*sign,-.015,.732)
        bone(side+'Shoulder',(.049*sign,.065,1.111),shoulder,'Spine2')
        bone(side+'Arm',shoulder,elbow,side+'Shoulder')
        bone(side+'ForeArm',elbow,wrist,side+'Arm')
        bone(side+'Hand',wrist,(.414*sign,-.066,.594),side+'ForeArm')
        hip=(.105*sign,.036,.65)
        knee=(.133*sign,.0,.341)
        ankle=(.134*sign,.018,.097)
        toe=(.134*sign,-.132,.046)
        bone(side+'UpLeg',hip,knee,'Hips')
        bone(side+'Leg',knee,ankle,side+'UpLeg')
        bone(side+'Foot',ankle,toe,side+'Leg')
        bone(side+'ToeBase',toe,(.134*sign,-.21,.042),side+'Foot')
    bpy.ops.object.mode_set(mode='OBJECT')
    groups = {b.name.split(':')[-1]:body.vertex_groups.new(name=b.name) for b in arm.bones}
    for v in body.data.vertices:
        x,y,z = v.co
        a = abs(x)
        w = {}
        def distribute(amount,labels,blends):
            for name,factor in zip(labels,blends):
                w[name] = amount*(1-factor)
                amount *= factor
            w[labels[-1]]=amount
        side='Left' if x>=0 else 'Right'
        edge=.171+max(0,.94-z)*.31
        limb=ease(edge-.037,edge+.045,a)*ease(.45,.6,z)
        # Allow the two sides of the skirt to overlap gently at the split.
        legs=(1-limb)*(1-ease(.49,.67,z))
        left=ease(-.064,.064,x)
        for s,f in [('Left',left),('Right',1-left)]:
            distribute(legs*f,[s+k for k in ('UpLeg','Leg','Foot','ToeBase')],
                       [1-ease(.281,.414,z),1-ease(.065,.155,z),1-ease(-.171,-.096,y)])
        distribute(limb,[side+k for k in ('Shoulder','Arm','ForeArm','Hand')],
                   [1-ease(1.02,1.2,z)*(1-ease(.17,.25,a)),1-ease(.858,.972,z),1-ease(.688,.759,z)])
        # The beard and collar share a surface. Limit transmitted twist at the seam.
        neck=z+ease(.035,-.062,y)*.055*(1-ease(.041,.099,a))
        distribute(1-limb-legs,['Hips','Spine','Spine1','Spine2','Neck','Head'],
                   [ease(.715,.833,z),ease(.815,.907,z),ease(.91,1.032,z),
                    ease(1.1,1.207,neck)*(1-ease(.091,.164,a)),ease(1.15,1.247,neck)])
        pairs=sorted([(n,p) for n,p in w.items() if p>1e-5],key=lambda p:-p[1])[:4]
        total=sum(p for n,p in pairs)
        for n,p in pairs:
            groups[n].add([v.index],p/total,'REPLACE')
    body.parent=rig
    mod=body.modifiers.new('Armature','ARMATURE')
    mod.object=rig
    return rig

def surface(body):
    mat=body.data.materials[0]
    mat.name='Borim | Weathered leather and brass'
    nodes, links = mat.node_tree.nodes, mat.node_tree.links
    tex=next(n for n in nodes if n.type=='TEX_IMAGE')
    bs=next(n for n in nodes if n.type=='BSDF_PRINCIPLED')
    bs.inputs['Roughness'].default_value=.63
    bs.inputs['Specular IOR Level'].default_value=.21
    # Height and roughness detail from the painted atlas, in addition to the actual sculpt.
    tex.location=(-1050,300)
    bump=nodes.new('ShaderNodeBump')
    bump.location=(-300,-320)
    bump.inputs['Strength'].default_value=.22
    bump.inputs['Distance'].default_value=.0016
    links.new(tex.outputs[0],bump.inputs['Height'])
    links.new(bump.outputs[0],bs.inputs['Normal'])
    ramp=nodes.new('ShaderNodeValToRGB')
    ramp.location=(-660,-240)
    ramp.color_ramp.elements[0].position=.025
    ramp.color_ramp.elements[0].color=(.79,.79,.79,1)
    ramp.color_ramp.elements[1].position=.55
    ramp.color_ramp.elements[1].color=(.36,.36,.36,1)
    links.new(tex.outputs[0],ramp.inputs[0])
    links.new(ramp.outputs[0],bs.inputs['Roughness'])
    nodes.active=tex
    return tex.image

def finish(path,scene,lod=0,hands=None):
    known=set(scene.objects)
    bpy.ops.import_scene.gltf(filepath=str(path))
    body,=[o for o in set(scene.objects)-known if o.type=='MESH']
    coll=scene.collection.children['02   Sculpt  |  review']
    for c in list(body.users_collection):
        c.objects.unlink(body)
    coll.objects.link(body)
    body.name='Borim | smith'
    body.data.name='Borim | weighted'
    sculpt(body)
    if hands:
        hands(body,lod=lod)
    rig=skeleton(coll,body)
    # The moustache and split beard follow a small downward jaw motion.
    # A closed sculpt cannot form visemes or expose teeth.
    body.shape_key_add(name='Basis')
    speak=body.shape_key_add(name='Beard')
    for v in speak.data:
        x,y,z=v.co
        w=ease(-.022,-.092,y)*(1-ease(.038,.083,abs(x)))
        w*=ease(1.063,1.177,z)*(1-ease(1.209,1.241,z))
        v.co.z-=.007*w
        v.co.y-=.004*w
    image=surface(body)
    assert image.packed_file
    image.filepath_raw='//../../UnityNPC/Runtime/Resources/Characters/'+('Borim','Borim-Medium','Borim-Low')[lod]+'-Albedo.png'
    return body,rig

def export_body(folder,body,rig,name='Borim'):
    activate(rig)
    body.select_set(True)
    # Unity supplies its own shader. FBX embeds the full local source path
    # even in STRIP mode when a material links an image, so export skin only.
    materials=list(body.data.materials)
    body.data.materials.clear()
    try:
        bpy.ops.export_scene.fbx(filepath=str(folder/(name+'.fbx')),use_selection=True,
            object_types={'ARMATURE','MESH'},apply_scale_options='FBX_SCALE_ALL',
            use_mesh_modifiers=False,add_leaf_bones=False,bake_anim=False,
            path_mode='STRIP',axis_forward='-Z',axis_up='Y',use_custom_props=False)
    finally:
        for mat in materials:
            body.data.materials.append(mat)
