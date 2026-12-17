"""Fit the original front and rear paintings to the reconstructed character.

The UV layout is independent of the cameras. Paint is sampled per texel from
each camera only where the skin is visible in its depth buffer. The predicted
TripoSR color fills undersides and surfaces facing away from both cameras.
"""
import argparse
from pathlib import Path
import numpy as np
import cv2
from PIL import Image
from scipy import ndimage as ndi
import trimesh
from inspect_mesh import raster
ROOT=Path(__file__).resolve().parent
ART=ROOT.parents[1]/'Concept'
cv2.setNumThreads(3)

def ramp(x,a,b):
    u=np.clip((x-a)/(b-a),0,1)
    return u*u*(3-2*u)

def sample(paint,u,v):
    # Sample both axes continuously. A nearest-neighbour displacement field
    # would introduce stair steps in the leather piping and fine beard hairs.
    uv=np.stack((u,v),axis=-1).astype('f')
    n=len(uv)
    uv=np.pad(uv,((0,-n%512),(0,0)),mode='edge').reshape(-1,512,2)
    return cv2.remap(paint,uv,None,cv2.INTER_LANCZOS4,
                     borderMode=cv2.BORDER_REPLICATE).reshape(-1,3)[:n]

def spans(mask):
    d=np.diff(np.r_[False,mask,False].astype(int))
    return [(a+2,b-3) for a,b in zip(np.where(d>0)[0],np.where(d<0)[0]) if b-a>9]

def fit_rows(mask,source,y_map,profile=False):
    h,w=mask.shape
    shifts=np.zeros((h,w),dtype='f')
    confidence=np.zeros_like(shifts)
    # Each disjoint silhouette interval can be a hand, arm, leg or torso.
    # Only pair intervals of comparable width whose horizontal extents overlap.
    for y in range(h):
        src=spans(source[int(np.rint(y_map[y]))])
        dst=spans(mask[y])
        for l,r in dst:
            costs=[abs(l-a)+abs(r-b) for a,b in src]
            if not costs: continue
            a,b=src[np.argmin(costs)]
            if not profile and (abs(l-a)+abs(r-b)>max(74,.39*(r-l)) or b-a>1.48*(r-l) or b-a<.55*(r-l)): continue
            if profile and (b-a<.3*(r-l) or b-a>2.8*(r-l)): continue
            shifts[y,l:r+1]=np.linspace(a-l,b-r,r-l+1)
            confidence[y,l:r+1]=1
    # Smooth between rows, avoiding jumps when adjoining intervals merge.
    weighted=cv2.GaussianBlur(shifts,(0,0),6,10)
    normalization=cv2.GaussianBlur(confidence,(0,0),6,10)
    fitted=weighted/np.maximum(.055 if profile else .31,normalization)
    return cv2.GaussianBlur(fitted,(0,0),4,6)

def camera(path,vertices,faces,side,profile=False):
    art=np.array(Image.open(path).convert('RGBA'))
    if profile:
        # Neutral ground surrounds the center view on Borim's turnaround.
        art=art[:,560:960]
        distance=np.linalg.norm(art[:,:,:3].astype('f')-[191,181,177],axis=2)
        profile_mask=ndi.binary_fill_holes(ndi.binary_closing(distance>51,iterations=2))
        labels,_=ndi.label(profile_mask)
        profile_mask=labels==np.argmax(np.bincount(labels.ravel())[1:])+1
        art[:,:,3]=ndi.binary_erosion(profile_mask,iterations=2)*255
    h,w=art.shape[:2]
    mask=art[:,:,3]>200
    # Extend edge colors into a small margin, with no dark matte contamination.
    _,inds=ndi.distance_transform_edt(~mask,return_indices=True)
    paint=art[inds[0],inds[1],:3]
    scale=(h-32)/np.ptp(vertices[:,1])
    x=w*.5+(-vertices[:,2] if profile else vertices[:,0]*side)*scale
    y=h-16-vertices[:,1]*scale
    z=vertices[:,0 if profile else 2]*side
    depth,hits,_=raster(np.column_stack((x,y,z)),faces,(h,w))
    _,idx=ndi.distance_transform_edt(hits<0,return_indices=True)
    zbuffer=depth[idx[0],idx[1]]
    ymap=np.interp((np.arange(h)-16)/(h-32),
                   [0,.099,.298,.434,.612,.72,.803,1],
                   ([25,143,430,642,918,1088,1205,1505] if side==1
                    else [16,164,439,646,942,1102,1225,1522])).astype('f')
    if profile:
        ymap=np.interp((np.arange(h)-16)/(h-32),[0,.1,.284,.434,.61,.72,.803,1],
                       [10,90,282,408,604,705,799,996]).astype('f')
    shift=fit_rows(hits>=0,mask,ymap,profile)
    if not profile:
        # Shoulder and torso intervals join on different rows in the rear painting.
        # Keep both the central harness and apron straps straight through this
        # transition, including the rows where the arms leave the torso.
        x=np.abs((np.arange(w)-w*.5)/scale)
        t=(np.arange(h)-16)/(h-32)
        torso=ramp(x,.218,.14)
        band=ramp(t,.187,.265)*ramp(t,.48,.41)
        shift*=1.-band[:,None]*torso[None,:]
        # The bare arm separates from the chest several rows earlier in the
        # mesh than in the art. Follow its sleeve seam through that gap.
        arm=(w*.5-np.arange(w))*side/scale
        sleeve=ramp(arm,.136,.187)[None,:]*ramp(t,.284,.316)[:,None]*ramp(t,.394,.354)[:,None]
        seam=(18 if side>0 else -26)*ramp(arm,.144,.233)
        shift+=sleeve*(seam[None,:]-shift)
        if side>0:
            # Lock the landmarks from the brow through the beard to the
            # centerline, letting the outer locks follow the silhouette.
            shift*=1.-ramp(t,.204,.144)[:,None]*ramp(x,.093,.052)[None,:]
    def project(pos,normal):
        px=(-pos[:,2] if profile else pos[:,0]*side)*scale+w*.5
        py=h-16-pos[:,1]*scale
        x=np.clip(np.rint(px).astype(int),0,w-1)
        y=np.clip(np.rint(py).astype(int),0,h-1)
        # Avoid projection through the forward-most surface. Slight overscan
        # lets grazing surfaces fade gradually into their neural prediction.
        t=(py-16)/(h-32)
        gap=zbuffer[y,x]-pos[:,0 if profile else 2]*side
        depth_weight=ramp(gap,.033,.004)
        facing=ramp(normal[:,2]*side,-.11,.34)
        if not profile:
            # A shallow ridge can turn a normal sideways without hiding the
            # underlying sample. Trust the depth test for visible texels.
            visible=ramp(gap,.009,.001)*ramp(normal[:,2]*side,-.09,.21)
            visible*=1-ramp(t,.205,.28)*ramp(t,.49,.43)*ramp(np.abs(pos[:,0]),.137,.181)
            facing=np.maximum(facing,visible)
        strength=depth_weight*facing
        u=px+ndi.map_coordinates(shift,[py,px],order=1,mode='nearest')
        v=np.interp(py,np.arange(h),ymap).astype('f')
        if profile:
            facing=ramp(normal[:,0]*side,.36,.82)*ramp(np.abs(normal[:,2]),.77,.43)
            strength=depth_weight*facing
            # The side painting has a second eye. Replace the view weights on
            # the head by a continuous anatomical seam behind the temples.
            # Position both ears symmetrically, with their lobes near the jaw.
            head=ramp(t,.013,.04)*ramp(t,.18,.15)
            z=pos[:,2]
            ear=ramp(z,.005,-.019)*ramp(z,-.135,-.086)*ramp(pos[:,0]*side,.034,.066)
            strength+=head*(ear-strength)
            ear_u=np.interp(z,[-.159,-.119,-.088,-.051,-.021,.006,.033],
                            [267,256,246,225,200,182,169])
            ear_v=np.interp(t,[.026,.1,.153],[32,102,152])
            u+=head*(ear_u-u)
            v+=head*(ear_v-v)
            # Do not duplicate the metal gauntlet onto the exposed arm.
            if side<0:
                strength*=np.maximum(ramp(t,.192,.14),ramp(t,.605,.667))
            else:
                # The profile painting rests the hand against the apron, but the
                # reconstructed arm is extended. Never project the wrist or fingers
                # onto the leather visible through the gap. Fit a separate cuff
                # projection around the actual forearm centerline instead.
                sleeve=ramp(t,.295,.346)*ramp(t,.635,.596)
                arm=ramp(pos[:,0],.218,.262)
                strength*=1.-sleeve*(1.-arm)
                band=arm*ramp(t,.318,.36)*ramp(t,.524,.49)
                axis=np.interp(t,[.31,.36,.4,.44,.48,.53],[-.064,-.059,-.045,-.023,.009,.046])
                cuff_u=218.-np.clip((z-axis)*568.,-30.,30.)
                cuff_v=np.interp(t,[.308,.365,.417,.485,.53],[306,354,403,463,490])
                u+=band*(cuff_u-u)
                v+=band*(cuff_v-v)
                # Place the front insignia on the curve of the mantle. The
                # rear panel has a matching, independently embroidered seal.
                theta=np.arctan2(pos[:,0]-.079,z+.071)
                arc=ramp(theta,.415,.715)*ramp(theta,2.79,2.56)
                arc*=ramp(t,.167,.205)*ramp(t,.334,.3)*ramp(pos[:,0],.128,.156)
                region=arc>0
                angle=theta[region]
                arc_u=np.interp(angle,[.4,.68,1.07,1.73,2.48,2.75],[158,191,236,283,296,302])
                arc_v=204+(t[region]-.235)*943+np.interp(angle,[.4,.68,1.25,1.9,2.48,2.75],
                                                         [10,9,0,13,37,56])
                arc_color=sample(paint,arc_u,arc_v) if region.any() else None
        color=sample(paint,u,v)
        if profile and side>0 and arc_color is not None:
            # Crossfade the colors, never the UV coordinates, at the piping.
            # Interpolating the coordinates would drag rows of the sun rays.
            w0=strength[region]*(1-arc[region])
            strength[region]=w0+arc[region]
            color[region]=(color[region]*w0[:,None]+arc_color*arc[region,None])/strength[region,None]
        if profile and side>0:
            # Preserve the entire stamped sun on the back-facing cloth.
            # A projection of the side piping here would erase its center.
            rear=ramp(-z,.104,.148)*ramp(-normal[:,2],-.18,.21)
            strength*=1.-rear*ramp(t,.134,.18)*ramp(t,.368,.31)
        return color,strength
    return project

def bake(size,name,front,back,unwrap,profile):
    src=np.load(unwrap)
    v,f,n,uv,rgb=[src[k] for k in ['xyz','f','normal','uv','rgb']]
    print('fitting the projection cameras',flush=True)
    views=[camera(path,v,f,s) for path,s in [(front,1),(back,-1)]]
    if profile:
        views.extend(camera(profile,v,f,s,True) for s in [1,-1])
    print('rasterizing texture',size,flush=True)
    xyz=np.column_stack((uv[:,0]*size-.5,(1-uv[:,1])*size-.5,np.ones(len(uv))))
    _,hit,bc=raster(xyz,f,(size,size))
    y,x=np.nonzero(hit>=0)
    texture=np.zeros((size,size,3),np.uint8)
    for k in range(0,len(y),220000):
        yy,xx=y[k:k+220000],x[k:k+220000]
        tri=f[hit[yy,xx]]
        weights=bc[yy,xx,:,None]
        def interp(buf):return (buf[tri]*weights).sum(1).astype('f')
        pos,normal,base=interp(v),interp(n),interp(rgb)
        normal/=np.maximum(.000001,np.linalg.norm(normal,axis=1)[:,None])
        for proj in views:
            dye,mix=proj(pos,normal)
            base+=(dye-base)*mix[:,None]
        texture[yy,xx]=np.clip(base,0,255).astype('uint8')
    # Preserve color across UV island boundaries for filtered mip samples.
    _,nearest=ndi.distance_transform_edt(hit<0,return_indices=True)
    image=Image.fromarray(texture[nearest[0],nearest[1]])
    image.save(ROOT/(name+'-color.png'))
    material=trimesh.visual.material.PBRMaterial(name='Borim | Painted leather',baseColorTexture=image,
        metallicFactor=0.,roughnessFactor=.72,alphaMode='OPAQUE')
    visual=trimesh.visual.TextureVisuals(uv=uv,material=material)
    mesh=trimesh.Trimesh(v,f,vertex_normals=n,visual=visual,process=False)
    mesh.metadata['units']='m'
    mesh.export(ROOT/(name+'.glb'),include_normals=True)
    print('wrote',name,len(f),mesh.extents,flush=True)
if __name__=='__main__':
    p=argparse.ArgumentParser()
    p.add_argument('--size',type=int,default=3072)
    p.add_argument('--name',default='Borim')
    p.add_argument('--front',type=Path,default=ART/'Borim-front.png')
    p.add_argument('--back',type=Path,default=ART/'Borim-back.png')
    p.add_argument('--unwrap',type=Path,default=ROOT/'Borim-uv.npz')
    p.add_argument('--profile',type=Path)
    args=p.parse_args()
    bake(args.size,args.name,args.front,args.back,args.unwrap,args.profile)
