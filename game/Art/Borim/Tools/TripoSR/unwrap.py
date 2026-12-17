"""Clean the inferred density isosurface and unwrap a meter-scale Y-up mesh."""
from pathlib import Path
import numpy as np
import trimesh, xatlas, argparse
from scipy import ndimage as ndi
from skimage.measure import marching_cubes

ROOT=Path(__file__).resolve().parent
def unwrap(path,height,size,level,budget,output):
    source=np.load(path)
    field=source['field']
    base=source['base']
    pitch=source['pitch'].item()
    mask=ndi.binary_fill_holes(ndi.binary_closing(field>level,iterations=max(1,round(.0115*max(field.shape)))))
    labels,count=ndi.label(mask)
    mask=labels==np.argmax(np.bincount(labels.ravel())[1:])+1
    print('retained principal volume out of',count,flush=True)
    distance=ndi.distance_transform_edt(mask)-ndi.distance_transform_edt(~mask)
    # Retain sub-voxel offsets while closing isolated internal voids.
    detail=np.clip(np.log(np.maximum(field,.001)/level),-1,1)
    smooth=ndi.gaussian_filter(distance+.45*detail,sigma=max(.82,max(field.shape)/205.))
    v,f,_,_=marching_cubes(smooth,0,allow_degenerate=False)
    xyz=base+v*pitch
    mesh=trimesh.Trimesh(xyz[:,[1,2,0]],f,process=False)
    if mesh.volume<0:mesh.invert()
    mesh.apply_translation([-mesh.bounds[:,0].mean(),-mesh.bounds[0,1],-mesh.bounds[:,2].mean()])
    mesh.apply_scale(height/mesh.extents[1])
    if budget and len(mesh.faces)>budget:
        mesh=mesh.simplify_quadric_decimation(face_count=budget)
        mesh.apply_translation([0,-mesh.bounds[0,1],0])
        mesh.apply_scale(height/mesh.extents[1])
    print('surface',mesh.extents,'triangles',len(mesh.faces),'euler',mesh.euler_number,'watertight',mesh.is_watertight,flush=True)
    raw=trimesh.load(path.with_name(path.name.replace('density.npz',str(level)+'.glb')),force='mesh',process=False)
    from scipy.spatial import cKDTree
    _,idx=cKDTree(raw.vertices).query(mesh.vertices)
    rgb=raw.visual.vertex_colors[idx,:3]
    atlas=xatlas.Atlas()
    atlas.add_mesh(mesh.vertices.astype('f'),mesh.faces.astype('uint32'),mesh.vertex_normals.astype('f'))
    co=xatlas.ChartOptions()
    co.max_iterations=1
    po=xatlas.PackOptions()
    po.resolution=size
    po.padding=max(5,size//380)
    atlas.generate(chart_options=co,pack_options=po)
    index,triangles,uv=atlas[0]
    print('UV',atlas.width,atlas.height,atlas.chart_count,atlas.utilization,flush=True)
    np.savez(output,xyz=mesh.vertices[index],normal=mesh.vertex_normals[index],f=triangles,uv=uv,rgb=rgb[index])
if __name__=='__main__':
    p=argparse.ArgumentParser()
    p.add_argument('path',type=Path)
    p.add_argument('--height',default=1.43,type=float)
    p.add_argument('--size',default=3072,type=int)
    p.add_argument('--level',default=25,type=int)
    p.add_argument('--budget',default=0,type=int)
    p.add_argument('--output',type=Path,default=ROOT/'Borim-uv.npz')
    a=p.parse_args()
    unwrap(a.path,a.height,a.size,a.level,a.budget,a.output)
