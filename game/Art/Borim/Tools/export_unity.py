"""Run in an unsaved Blender factory session. See the Borim handoff for the input convention."""
from pathlib import Path
import bpy
import sys
import shutil
import runpy

def build(source, output):
    if bpy.data.filepath:
        raise RuntimeError("Use --background --factory-startup to avoid embedding a private file path")
    here=Path(__file__).resolve().parent
    studio=runpy.run_path(str(here/'studio.py'))
    finish=runpy.run_path(str(here/'finish.py'))
    hands=runpy.run_path(str(here/'hands.py'))
    fittings=runpy.run_path(str(here/'fittings.py'))['fittings']
    def customize(body,lod):
        hands['replace_hands'](body,lod=lod)
        fittings(body,lod,hands['_palette'],hands['_paint'])
    scene=studio['setup'](here.parent)
    output.mkdir(exist_ok=True,parents=True)
    for lod,(label,name) in enumerate([('High','Borim'),('Medium','Borim-Medium'),('Low','Borim-Low')]):
        f=source/('Match-'+label+'.glb')
        body,rig=finish['finish'](f,scene,lod=lod,hands=customize)
        m=body.data
        assert len(m.materials)==1 and len(m.uv_layers)==2
        assert len(rig.data.bones)==22
        assert all(abs(sum(g.weight for g in v.groups)-1)<1e-5 for v in m.vertices)
        assert all(0<len(v.groups)<=4 for v in m.vertices)
        assert len(m.loop_triangles)<(38000,19000,7000)[lod]
        print(name,len(m.loop_triangles),'triangles',len(m.vertices),'vertices',m.uv_layers.keys())
        finish['export_body'](output,body,rig,name)
        shutil.copyfile(f.with_name(f.stem+'-color.png'),output/(name+'-Albedo.png'))
        for ob in [body,rig]:
            bpy.data.objects.remove(ob,do_unlink=True)

if __name__=='__main__':
    args=sys.argv[sys.argv.index('--')+1:]
    build(Path(args[0]).resolve(),Path(args[1]).resolve())
