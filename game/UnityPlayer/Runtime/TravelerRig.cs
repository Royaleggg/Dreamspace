using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Dreamspace.Player
{
    // Every ring is authored in metres around the rest pose. The bind poses keep the
    // eyes, arms, knees and cloak independent while submitting one skinned mesh.
    public sealed partial class TravelerRig : MonoBehaviour
    {
        readonly List<Vector3> verts = new();
        readonly List<int> faces = new();
        readonly List<Vector2> coords = new();
        readonly List<BoneWeight> bones = new();
        readonly Dictionary<int,Vector2> inks = new();
        readonly Transform[] joints = new Transform[13];
        Vector3 V(float x,float y,float z) => new Vector3(x,y,z);
        Mesh mesh;
        Matrix4x4[] poses;
        Texture2D colors;
        Material fabric;
        int joint,surface;
        readonly List<Vector4> binding = new();
        float phase, stride;
        float ratio;

        public static Color ColorOf(int c) => new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,255);
        static int Shade(int c,float f)
        {
            int Ch(int v) => Mathf.Min(255,(int)((v&255)*f));
            return (Ch(c>>16)<<16) | (Ch(c>>8)<<8) | Ch(c);
        }
        int AddPoint(Vector3 p,int color)
        {
            if(!inks.TryGetValue(color,out var uv))
            {
                int i=inks.Count;
                colors.SetPixel(i,0,ColorOf(color));
                uv=new Vector2((i+.5f)/1024,.5f);
                inks.Add(color,uv);
            }
            int idx=verts.Count;
            verts.Add(p);
            binding.Add(new Vector4(p.x,p.y,p.z,surface));
            bones.Add(new BoneWeight{boneIndex0=joint,weight0=1});
            coords.Add(uv);
            return idx;
        }

        void Ring(int c,Vector3 from,Vector3 to,float radius,float end,float depth=1,int sides=16,bool cap=true)
        {
            var q=Quaternion.FromToRotation(Vector3.up,to-from);
            int start=verts.Count;
            for(int j=0;j<2;j++)
            {
                float r=j==0?radius:end;
                for(int n=0;n<sides;n++)
                {
                    float a=Mathf.PI*2*n/sides;
                    AddPoint((j==0?from:to)+q*V(Mathf.Cos(a)*r,0,Mathf.Sin(a)*r*depth),c);
                }
            }
            for(int i=0;i<sides;i++)
            {
                int k=start+i,l=start+(i+1)%sides;
                Tri(k,k+sides,l); Tri(l,k+sides,l+sides);
                if(cap && i>0&&i<sides-1) {Tri(start,k,l);Tri(start+sides,l+sides,k+sides);}
            }
        }
        void Tri(int a,int b,int c){ faces.Add(a);faces.Add(b);faces.Add(c); }
        void Orb(int c,float x,float y,float z,float w,float h,float d)
        {
            const int count=16;
            for(int i=0;i<=10;i++)
            {
                float lat=Mathf.PI*(i*.1f-.5f),r=Mathf.Max(.001f,Mathf.Cos(lat));
                int first=verts.Count;
                for(int k=0;k<count;k++)
                {
                    float t=k*(2*Mathf.PI/count);
                    AddPoint(V(x+Mathf.Cos(t)*w*r,y+h*Mathf.Sin(lat),z+Mathf.Sin(t)*d*r),c);
                }
                if(i>0)JoinRings(first,count);
            }
        }
        void JoinRings(int first,int count)
        {
            for(int k=0;k<count;k++)
            {
                int a=first+k,b=first+(k+1)%count;
                Tri(a-count,a,b-count);Tri(b-count,a,b);
            }
        }
        void Band(int c,float y,float r,float t,float r2) => Ring(c,V(0,y,0),V(0,y+t,0),r,r2,.74f,14);

        public void Dress(Traveler a)
        {
            a.ValidateAppearance();
            float w=a.Width;
            ratio = a.Height/1.78f;
            transform.localScale=V(w*ratio,ratio,ratio);
            if(!mesh)
            {
                var pivots=new[]{Vector3.zero,V(0,.91f,0),V(0,1.485f,0),V(0,1.594f,.098f),
                    V(-.194f,1.37f,0),V(.194f,1.37f,0),V(-.249f,1.081f,0),V(.249f,1.081f,0),
                    V(-.09f,.91f,0),V(.09f,.91f,0),V(-.09f,.485f,0),V(.09f,.485f,0),V(0,1.414f,-.116f)};
                var parents=new[]{-1,0,1,2,1,1,4,5,0,0,8,9,1};
                poses=new Matrix4x4[pivots.Length];
                for(int i=0;i<joints.Length;i++)
                {
                    int p=parents[i];
                    var t=joints[i]=new GameObject("Joint "+i).transform;
                    t.SetParent(p<0?transform:joints[p],false);
                    t.localPosition=pivots[i]-(p<0?Vector3.zero:pivots[p]);
                    poses[i]=Matrix4x4.Translate(-pivots[i]);
                }
                var r=gameObject.AddComponent<SkinnedMeshRenderer>();
                mesh=new Mesh{name="Guardian"};
                mesh.bindposes=poses;
                colors=new Texture2D(1024,1,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};
                var shader=Dreamspace.Npcs.NpcAppearance.CharacterShader();
                fabric=new Material(shader){mainTexture=colors};
                if(fabric.HasProperty("_BaseMap"))fabric.SetTexture("_BaseMap",colors);
                r.sharedMaterial=fabric;r.bones=joints;r.rootBone=joints[0];r.sharedMesh=mesh;
                r.localBounds=new Bounds(Vector3.up,Vector3.one*2.8f);
            }
            binding.Clear();verts.Clear();coords.Clear();bones.Clear();faces.Clear();inks.Clear();
            int skin=Shade(Traveler.Tones[a.skin],.65f+.7f*a.tone),hair=Traveler.Dyes[a.hair],iris=Traveler.Irises[a.iris],
                coat=Traveler.Cloth[a.coat],gold=Traveler.Metal[a.trim],hem=Shade(coat,.58f),
                ink=0x241b2d,leather=0x59352c,linen=0xffedcc;
            joint=0;surface=0;
            Attire(a,skin,coat,gold,hem,ink,leather,linen);
            // Preserve skull proportions when the user increases shoulder breadth.
            int headStart=verts.Count;
            Portrait(a,skin,hair,iris,gold);
            float skullWidth=Mathf.Lerp(1f,w,.23f)/w;
            for(int i=headStart;i<verts.Count;i++)
            {
                var p=verts[i];p.x*=skullWidth;verts[i]=p;
            }
            mesh.Clear();
            mesh.indexFormat=verts.Count>65534?IndexFormat.UInt32:IndexFormat.UInt16;
            mesh.SetVertices(verts);mesh.SetTriangles(faces,0);mesh.SetUVs(0,coords);
            mesh.SetUVs(1,binding);mesh.bindposes=poses;mesh.boneWeights=bones.ToArray();
            colors.Apply();mesh.RecalculateNormals();mesh.RecalculateBounds();
        }

        public void Animate(float speed,bool air,float duck)
        {
            if(!mesh)return;
            float dt=Time.deltaTime;
            stride=Mathf.MoveTowards(stride,Mathf.Clamp01(speed/3f),dt*7);
            phase+=dt*(4+speed*1.42f);
            float t=Time.time, swing=Mathf.Sin(phase)*stride;
            float bend=duck*40;
            joints[0].localPosition=V(0,.038f*Mathf.Abs(swing)-duck*.19f,0);
            joints[1].localRotation=Quaternion.Euler(3*stride+duck*24+Mathf.Sin(t*2),swing*6,0);
            joints[2].localRotation=Quaternion.Euler(-duck*16,Mathf.Sin(t)*3,0);
            joints[3].localScale=V(1,Mathf.Clamp(Mathf.Abs(Mathf.Repeat(t,3.7f)-.14f)*12,.08f,1),1);
            for(int i=0;i<2;i++)
            {
                float sign=i==0?1:-1,walk=swing*sign;
                joints[i+4].localRotation=Quaternion.Euler(36*walk-6*duck,0,-sign*(air?47:3));
                joints[i+6].localRotation=Quaternion.Euler(-12-23*stride,0,0);
                joints[i+8].localRotation=Quaternion.Euler(-31*walk-bend-(air?22:0),0,0);
                joints[i+10].localRotation=Quaternion.Euler(2*bend+Mathf.Max(0,-Mathf.Cos(phase)*sign)*stride*35+(air?40:0),0,0);
            }
            joints[12].localRotation=Quaternion.Euler(6+23*stride+Mathf.Sin(t*2.6f)*3,0,0);
        }
        void OnDestroy(){if(mesh)Destroy(mesh);if(fabric)Destroy(fabric);if(colors)Destroy(colors);}
    }
}
