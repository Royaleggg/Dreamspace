"""Fetch public model files only. No source art or project content is read."""
import os,hashlib,subprocess,zipfile
from pathlib import Path
DATA=Path(os.environ.get('TRIPOSR_HOME',Path.home()/'AppData'/'Local'/'DreamspaceTools'/'TripoSR'))
SRC='107cefdc244c39106fa830359024f6a2f1c78871'
MODEL='https://huggingface.co/stabilityai/TripoSR/resolve/5b521936b01fbe1890f6f9baed0254ab6351c04a/'
def fetch(name,url,digest):
    path=DATA/name
    if not path.exists():
        tmp=path.with_name(name+'.download')
        subprocess.run(['curl','--fail','--location','--retry','2','--output',str(tmp),url],check=True)
    else:
        tmp=path
    with tmp.open('rb') as f:
        actual=hashlib.file_digest(f,'sha256').hexdigest()
    if actual!=digest:
        raise RuntimeError('SHA-256 mismatch for '+name)
    if path!=tmp: tmp.replace(path)
    print('verified',name,flush=True)

if __name__=='__main__':
    DATA.mkdir(parents=True,exist_ok=True)
    fetch('source.zip','https://codeload.github.com/VAST-AI-Research/TripoSR/zip/'+SRC,
          'a7b3871a1b4377bef96cbfb99bdc952bdd4f5df9f65fea4208d978a343fd1162')
    fetch('config.yaml',MODEL+'config.yaml','74ca708ce086bf68e97709ea6b3d91f14717921c04691e84043f0eb8fcc68e62')
    fetch('model.ckpt',MODEL+'model.ckpt','429e2c6b22a0923967459de24d67f05962b235f79cde6b032aa7ed2ffcd970ee')
    fetch('dino_config.json','https://huggingface.co/facebook/dino-vitb16/resolve/main/config.json',
          'b87c0270b97db085fd82cf114a761fd0f62ae7914fbd407c752a2260646b689c')
    if not (DATA/('TripoSR-'+SRC)/'tsr/system.py').is_file():
        with zipfile.ZipFile(DATA/'source.zip') as src:
            for member in src.infolist():
                if not (DATA/member.filename).resolve().is_relative_to(DATA.resolve()):
                    raise ValueError('Unsafe archive path')
            src.extractall(DATA)
