"""Offline CPU TripoSR reconstruction. Input is the artist's transparent PNG."""
from pathlib import Path
import sys, os, time, hashlib, argparse, types
ROOT = Path(__file__).resolve().parent
DATA = Path(os.environ.get('TRIPOSR_HOME',Path.home()/'AppData'/'Local'/'DreamspaceTools'/'TripoSR'))
SRC = DATA/'TripoSR-107cefdc244c39106fa830359024f6a2f1c78871'
os.environ.update(TRANSFORMERS_OFFLINE='1',HF_HUB_OFFLINE='1',HF_HUB_DISABLE_TELEMETRY='1')
sys.path.insert(0,str(SRC))
# The two optional extensions are never used here. The PNG already has an alpha
# channel, and scikit-image extracts the isosurface from our sampled density grid.
sys.modules['rembg'] = types.ModuleType('rembg')
sys.modules['torchmcubes'] = types.ModuleType('torchmcubes')
def unused(*a,**k): raise RuntimeError('Use the CPU density extractor')
sys.modules['torchmcubes'].marching_cubes = unused
t0=time.monotonic()
def log(*args): print('[%5.1fs]'%(time.monotonic()-t0),*args,flush=True)
import numpy as np
from PIL import Image
import torch, trimesh
from skimage.measure import marching_cubes
from scipy import ndimage as ndi
from tsr.system import TSR
from tsr.models.tokenizers import image as dino
from omegaconf import OmegaConf
torch.set_num_threads(7)
def local_config(repo_id,filename):
    assert repo_id=='facebook/dino-vitb16' and filename=='config.json'
    return str(DATA/'dino_config.json')
dino.hf_hub_download=local_config

def foreground(path,ratio):
    rgba=np.array(Image.open(path).convert('RGBA'))
    a=rgba[:,:,3]
    y,x=np.nonzero(a>120)
    rgb=rgba[y.min():y.max()+1,x.min():x.max()+1]
    a=np.clip((rgb[:,:,3:4].astype('f')-8)/240,0,1)
    fg=(rgb[:,:,:3]*a+127.5*(1-a)).astype('uint8')
    side=int(round(max(fg.shape[:2])/ratio))
    background=Image.new('RGB',(side,side),(128,128,128))
    background.paste(Image.fromarray(fg),((side-fg.shape[1])//2,(side-fg.shape[0])//2))
    return background.resize((512,512),Image.Resampling.LANCZOS)

def sample(net,scene,p,key):
    values=[]
    for start in range(0,len(p),49152):
        pts=torch.as_tensor(np.ascontiguousarray(p[start:start+49152],dtype=np.float32))
        result=net.renderer.query_triplane(net.decoder,pts,scene)[key]
        values.append(result.numpy())
    return np.concatenate(values,axis=0)

def volume(net,scene,res):
    # First find the occupied region, then query a narrow band near the
    # surface. Keep all grid coordinates in TripoSR's native X,Y,Z frame.
    n=96
    radius=net.renderer.cfg.radius
    line=np.linspace(-radius,radius,n,dtype='f')
    xyz=np.stack(np.meshgrid(line,line,line,indexing='ij'),-1)
    low=sample(net,scene,xyz.reshape(-1,3),'density_act').reshape(n,n,n)
    log('coarse density',low.min(),low.max())
    occupied=low>5
    region=ndi.find_objects(occupied)[0]
    start=np.array([max(0,s.start-3) for s in region])
    end=np.array([min(n,s.stop+3) for s in region])
    cropped=low[tuple(slice(x,y) for x,y in zip(start,end))]
    step=(end-start-1).max()/(res-1)
    size=np.ceil((end-start-1)/step).astype(int)+1
    log('bounds',start,end,'fine dimensions',size)
    field=np.zeros(size,dtype='f')
    base=line[start]
    pitch=step*2*radius/(n-1)
    # Evaluate where the coarse grid is within one voxel of the surface.
    active=(ndi.maximum_filter(cropped,5)>4)&(ndi.minimum_filter(cropped,3)<75)
    deep=ndi.minimum_filter(cropped,3)>=75
    axes=[np.arange(i,dtype=int) for i in size]
    coarse=[np.minimum(np.rint(ax*step).astype(int),n-1) for ax,n in zip(axes,cropped.shape)]
    field[deep[np.ix_(*coarse)]]=125
    indices=np.transpose(np.nonzero(active[np.ix_(*coarse)]))
    log('active queries',len(indices))
    for k in range(0,len(indices),300000):
        ijk=indices[k:k+300000]
        field[tuple(ijk.T)]=sample(net,scene,base+pitch*ijk,'density_act')[:,0]
        if k%1200000==0: log(k,'of',len(indices))
    return field,base,pitch

@torch.inference_mode()
def run(args):
    image=foreground(args.input,args.ratio)
    weights=DATA/'model.ckpt'
    log('checking checkpoint')
    with weights.open('rb') as f:
        if hashlib.file_digest(f,'sha256').hexdigest()!='429e2c6b22a0923967459de24d67f05962b235f79cde6b032aa7ed2ffcd970ee':
            raise ValueError('Checkpoint SHA-256 mismatch')
    cfg=OmegaConf.load(DATA/'config.yaml')
    OmegaConf.resolve(cfg)
    log('loading transformer')
    net=TSR(cfg).eval()
    state=torch.load(weights,map_location='cpu',weights_only=True,mmap=True)
    net.load_state_dict(state,strict=True,assign=True)
    log('predicting')
    scene=net([image],device='cpu')[0]
    np.save(ROOT/(args.name+'-triplane.npy'),scene.numpy())
    log('extracting density',scene.shape)
    field,base,pitch=volume(net,scene,args.res)
    np.savez(ROOT/(args.name+'-density.npz'),field=field,base=base,pitch=pitch)
    for level in args.threshold:
        name=args.name+'-'+str(level)
        v,f,_,_=marching_cubes(field,level,allow_degenerate=False)
        xyz=base+v*pitch
        rgb=sample(net,scene,xyz,'color')
        # TripoSR faces +X and uses +Z up. glTF faces +Z and uses +Y up.
        mesh=trimesh.Trimesh(xyz[:,[1,2,0]],f,vertex_colors=rgb,process=False)
        if mesh.volume<0:mesh.invert()
        mesh.apply_translation([-mesh.bounds[:,0].mean(),-mesh.bounds[0,1],-mesh.bounds[:,2].mean()])
        mesh.apply_scale(args.height/mesh.extents[1])
        mesh.export(ROOT/(name+'.glb'),include_normals=True)
        log(name,len(mesh.faces),'triangles',mesh.extents,mesh.is_watertight)
if __name__=='__main__':
    p=argparse.ArgumentParser()
    p.add_argument('--input',type=Path,default=ROOT.parents[1]/'Concept/Borim-front.png')
    p.add_argument('--ratio',default=.85,type=float)
    p.add_argument('--height',default=1.43,type=float)
    p.add_argument('--res',default=256,type=int)
    p.add_argument('--name',default='Borim')
    p.add_argument('--threshold',type=int,nargs='+',default=[25])
    run(p.parse_args())
