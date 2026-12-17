"""Software orthographic proof renders of the actual exported triangles."""
import numpy as np
from PIL import Image
import trimesh, sys
from pathlib import Path
def raster(xyz,triangles,pixels):
    h,w=pixels
    out=np.zeros((h,w,4),np.float32)
    out[...,0]=-np.inf
    hit=np.full((h,w),-1,np.int32)
    p=xyz[triangles].astype('f')
    for begin in range(0,len(p),15000):
        chunk=p[begin:begin+15000]
        v0=chunk[:,0]
        a,b=chunk[:,1]-v0,chunk[:,2]-v0
        det=a[:,0]*b[:,1]-a[:,1]*b[:,0]
        lo=np.clip(np.ceil(chunk[:,:,:2].min(1)).astype(int),0,[w-1,h-1])
        hi=np.clip(np.floor(chunk[:,:,:2].max(1)).astype(int),0,[w-1,h-1])
        size=np.maximum(0,hi-lo+1)
        count=size.prod(axis=1)
        count[abs(det)<1.e-9]=0
        ids=np.repeat(np.arange(len(chunk)),count)
        if not len(ids): continue
        idx=np.arange(len(ids))-(count.cumsum()-count)[ids]
        y=idx//size[ids,0]+lo[ids,1]
        x=idx%size[ids,0]+lo[ids,0]
        dx=x-v0[ids,0]
        dy=y-v0[ids,1]
        u=(dx*b[ids,1]-dy*b[ids,0])/det[ids]
        v=(dy*a[ids,0]-dx*a[ids,1])/det[ids]
        z=(v0[ids,2]+u*a[ids,2]+v*b[ids,2]).astype('f')
        ok=(u>=-1e-6)&(v>=-1e-6)&(u+v<=1.000001)
        np.maximum.at(out[:,:,0],(y[ok],x[ok]),z[ok])
        keep=ok&(z==out[y,x,0])
        out[y[keep],x[keep],1:]=np.stack((1-u-v,u,v),1)[keep]
        hit[y[keep],x[keep]]=begin+ids[keep]
    return out[...,0],hit,out[...,1:]
def render(m,angle,h=620,w=464):
    a=np.deg2rad(angle)
    rot=np.array([[np.cos(a),0,np.sin(a)],[0,1,0],[-np.sin(a),0,np.cos(a)]])
    xyz=(m.vertices-m.bounds.mean(0))@rot
    xyz[:,:2]=xyz[:,:2]*np.array([1,-1])*h*.95/m.extents[1]+[w*.5,h*.5]
    z,hit,weights=raster(xyz,m.faces,(h,w))
    pix=hit>=0
    f=m.faces[hit[pix]]
    bc=weights[pix,:,None]
    if m.visual.kind=='texture':
        uv=(bc*m.visual.uv[f]).sum(1)
        tex=np.array(m.visual.material.baseColorTexture.convert('RGB'))/255.
        i=np.clip((uv[:,0]*tex.shape[1]).astype(int),0,tex.shape[1]-1)
        j=np.clip(((1-uv[:,1])*tex.shape[0]).astype(int),0,tex.shape[0]-1)
        rgb=tex[j,i]
    else: rgb=(m.visual.vertex_colors[f][:,:,:3]*bc).sum(1)/255.
    normal=((m.vertex_normals@rot)[f]*bc).sum(1)
    light=(.75+.34*(normal@[-.45,.66,.60]))[:,None]
    proof=np.full((h,w,3),[22,31,37],np.uint8)
    proof[pix]=np.clip(255*rgb*light,0,255).astype('uint8')
    return proof
if __name__=='__main__':
    for path in sys.argv[1:]:
        m=trimesh.load(path,force='mesh',process=False)
        welded=trimesh.Trimesh(m.vertices.copy(),m.faces.copy(),process=True)
        print(path,len(m.faces),'bounds',m.bounds,'closed after UV seam welding',
              welded.is_watertight,'Euler number',welded.euler_number,'volume',welded.volume,flush=True)
        views=[render(m,a) for a in [0,-45,90,180]]
        Image.fromarray(np.concatenate(views,axis=1)).save(Path(path).with_suffix('.png'))
