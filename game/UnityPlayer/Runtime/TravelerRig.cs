using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Dreamspace.Player
{
    // Every ring is authored in metres around the rest pose. The bind poses keep the
    // eyes, arms, knees and cloak independent while submitting one skinned mesh.
    public sealed class TravelerRig : MonoBehaviour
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
        int joint;
        float phase, stride;
        float ratio;

        public static Color ColorOf(int c) => new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,255);
        static int Shade(int c,float f)
        {
            int Ch(int v) => Mathf.Min(255,(int)((v&255)*f));
            return (Ch(c>>16)<<16) | (Ch(c>>8)<<8) | Ch(c);
        }
        void Ring(int c,Vector3 from,Vector3 to,float radius,float end,float depth=1,int sides=10,bool cap=true)
        {
            if(!inks.TryGetValue(c,out var uv))
            {
                int i=inks.Count;
                colors.SetPixel(i,0,ColorOf(c));
                uv=new Vector2((i+.5f)/128,.5f); inks.Add(c,uv);
            }
            var q=Quaternion.FromToRotation(Vector3.up,to-from);
            var b=new BoneWeight {boneIndex0=joint,weight0=1};
            int start=verts.Count;
            for(int j=0;j<2;j++)
            {
                float r=j==0?radius:end;
                for(int n=0;n<sides;n++)
                {
                    float a=Mathf.PI*2*n/sides;
                    verts.Add((j==0?from:to)+q*V(Mathf.Cos(a)*r,0,Mathf.Sin(a)*r*depth));
                    bones.Add(b);coords.Add(uv);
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
            var center=V(x,y,z);
            var shift=Vector3.up*h;
            Ring(c,center-shift,center-shift*.6f,w*.01f,w*.81f,d/w,12,false);
            Ring(c,center-shift*.6f,center,w*.81f,w,d/w,12,false);
            Ring(c,center,center+shift*.6f,w,w*.81f,d/w,12,false);
            Ring(c,center+shift*.6f,center+shift,w*.81f,w*.01f,d/w,12,false);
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
                var pivots=new[]{Vector3.zero,V(0,.8f,0),V(0,1.37f,0),V(0,1.51f,.15f),
                    V(-.21f,1.23f,0),V(.21f,1.23f,0),V(-.252f,.966f,0),V(.252f,.966f,0),
                    V(-.1f,.81f,0),V(.1f,.81f,0),V(-.1f,.45f,0),V(.1f,.45f,0),V(0,1.28f,-.13f)};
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
                colors=new Texture2D(128,1,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};
                var pipeline=GraphicsSettings.currentRenderPipeline;
                var shader=pipeline?pipeline.defaultMaterial.shader:Shader.Find("Standard");
                fabric=new Material(shader){mainTexture=colors};
                if(fabric.HasProperty("_Smoothness"))fabric.SetFloat("_Smoothness",.15f);
                if(fabric.HasProperty("_EmissionMap"))
                {
                    fabric.EnableKeyword("_EMISSION");
                    fabric.SetTexture("_EmissionMap",colors);
                    fabric.SetColor("_EmissionColor",Color.white*.36f);
                }
                r.sharedMaterial=fabric;r.bones=joints;r.rootBone=joints[0];r.sharedMesh=mesh;
                r.localBounds=new Bounds(Vector3.up,Vector3.one*2.8f);
            }
            verts.Clear();coords.Clear();bones.Clear();faces.Clear();inks.Clear();
            int skin=Shade(Traveler.Tones[a.skin],.65f+.7f*a.tone),hair=Traveler.Dyes[a.hair],iris=Traveler.Irises[a.iris],
                coat=Traveler.Cloth[a.coat],gold=Traveler.Metal[a.trim],hem=Shade(coat,.58f),
                shadow=Shade(skin,.74f),ink=0x241b2d,leather=0x59352c,linen=0xffedcc;
            float waist=a.frame==1?.126f:.158f;
            joint=0;
            Band(ink,.72f,.19f,.15f,.156f);
            joint=1;
            Band(hem,.69f,.213f,.023f,.21f);
            Band(gold,.713f,.21f,.012f,.206f);
            Band(coat,.725f,.206f,.227f,waist);
            Band(coat,.95f,waist,.29f,.218f);
            Band(leather,.87f,.187f,.072f,.182f);
            Band(skin,1.22f,.085f,.18f,.078f);
            Band(hem,1.224f,.234f,.056f,.19f);
            Band(coat,1.277f,.193f,.066f,.149f);
            Band(gold,1.302f,.18f,.009f,.18f);
            Orb(gold,0,.91f,.143f,.046f,.042f,.017f);
            Orb(leather,-.169f,.854f,.08f,.067f,.083f,.056f);
            Orb(gold,-.169f,.867f,.136f,.016f,.016f,.009f);
            Ring(leather,V(-.157f,1.25f,.119f),V(.139f,.93f,.114f),.032f,.022f);
            joint=12;
            for(int k=-4;k<=4;k++)
            {
                var p=V(.039f*k,1.263f,-.114f);
                var e=V(.063f*k,.39f+.018f*Mathf.Abs(k),-.266f-.012f*(k%2));
                Ring(k%2==0?coat:Shade(coat,.91f),e,p,.05f,.035f,.47f);
                Ring(gold,e,e+Vector3.up*.022f,.05f,.05f,.53f);
            }
            int team = a.school;
            int jewel=Traveler.Irises[(team+2)%10];
            joint=1;
            Orb(gold,0,1.249f,.169f,.058f,.062f,.018f);
            Orb(jewel,0,1.249f,.182f,.043f,.045f,.013f);
            bool armored=a.outfit==2||(a.outfit==0&&(team==3||team==6||team==8));
            for(int i=0;i<2;i++)
            {
                float s=2*i-1;
                joint=8+i;
                Ring(ink,V(.10f*s,.453f,.012f),V(.1f*s,.79f,0),.08f,.10f);
                joint=10+i;
                Ring(leather,V(.1f*s,.081f,0),V(.1f*s,.46f,0),.06f,.081f);
                Ring(gold,V(.1f*s,.366f,0),V(.1f*s,.39f,0),.087f,.088f);
                Orb(leather,.1f*s,.085f,.059f,.077f,.071f,.144f);
                Orb(ink,.1f*s,.036f,.06f,.084f,.034f,.146f);
                joint=4+i;
                var shoulder=V(.20f*s,1.226f,0);
                var elbow=V(.258f*s,.966f,0);
                Ring(armored?hem:linen,elbow,shoulder,.059f,.10f);
                Orb(armored?0x697285:coat,shoulder.x,1.22f,0,.117f,.099f,.121f);
                if(a.outfit==3)
                {
                    for(int k=0;k<3;k++)
                    {
                        float x=s*(.24f+.02f*k);
                        Ring(k==1?gold:hem,V(x,1.2f,-.08f+.075f*k),V(x+s*.095f,1.36f-.044f*k,-.145f+.07f*k),.052f,.004f);
                    }
                }
                Ring(gold,V(.224f*s,1.16f,0),V(.224f*s,1.18f,0),.109f,.112f);
                joint=6+i;
                var wrist=V(.272f*s,.755f,.048f);
                Ring(skin,wrist,elbow,.041f,.061f);
                Ring(leather,wrist,Vector3.Lerp(wrist,elbow,.77f),.054f,.067f);
                Ring(gold,wrist,wrist+Vector3.up*.026f,.058f,.059f);
                Orb(skin,wrist.x,.712f,.059f,.049f,.068f,.048f);
                Orb(skin,wrist.x-s*.03f,.716f,.095f,.022f,.034f,.026f);
                joint=1;
                Ring(gold,V(.192f*s,1.252f,.095f),V(0,1.04f,.154f),.009f,.011f);
            }
            joint=2;
            float face=(a.frame==1?.166f:.176f)+(a.shape==1?.015f:a.shape==3?.009f:0);
            float jaw=a.shape switch{1=>.146f,2=>.17f,3=>.10f,_=>.125f};
            float chin=(a.shape==2?.11f:.059f)+.055f*a.chin;
            Ring(skin,V(0,1.321f,.034f),V(0,1.38f,.034f),chin,jaw,.108f/jaw,16,false);
            Ring(skin,V(0,1.38f,.034f),V(0,1.462f,.034f),jaw,face,.135f/face,16,false);
            Ring(skin,V(0,1.462f,.034f),V(0,1.635f,.034f),face,.182f,.136f/face,16,false);
            Orb(skin,0,1.347f,.06f,.079f+.045f*a.chin,.04f,.086f);
            Orb(skin,0,1.602f,0,.185f,.15f,.178f);
            bool reptile=a.race==3||a.race==4;
            float muzzle=reptile?.091f:0;
            if(reptile)Orb(skin,0,1.417f,.137f,.128f,.082f,.115f);
            Orb(Shade(skin,.93f),0,1.46f,.167f+muzzle,.014f+.019f*a.nose,.027f,.019f);
            float lip=.029f+a.mouth*.039f;
            for(int i=0;i<2;i++)
            {
                float s=i==0?-1:1;
                float x=(.057f+.028f*a.span)*s;
                float eye=.032f+.017f*a.eyes;
                joint=3;
                Orb(ink,x,1.508f,.151f,eye,.031f+.012f*a.eyes,.028f);
                Orb(0xfff9ea,x,1.503f,.158f,eye*.91f,eye*.76f,.026f);
                Orb(iris,x,1.504f,.178f,eye*.64f,eye*.74f,.016f);
                Orb(ink,x,1.504f,.19f,reptile?.006f:.012f,eye*.54f,.009f);
                Orb(0xffffff,x-.009f,1.515f,.198f,.008f,.009f,.004f);
                joint=2;
                Ring(Shade(hair,.7f),V(x-.035f*s,1.558f+.02f*a.brow,.177f),V(x+.046f*s,1.58f-.02f*a.brow,.142f),.009f,.006f);
                Ring(0x632937,V(0,1.402f,.166f+muzzle),V(lip*s,1.405f+.012f*a.mouth,.155f+muzzle),.006f,.004f);
                if(a.race==6||a.race==3)Ring(linen,V(.061f*s,1.374f,reptile?.207f:.14f),V(.071f*s,1.437f,reptile?.259f:.18f),.017f,.002f);
                if(a.race==1||a.race==5||reptile)
                    Ring(skin,V(.145f*s,1.482f,0),V(s*(.217f+a.ears*(a.race==5?.05f:.142f)),1.535f+.062f*a.ears,-.043f),.062f,.003f);
                else Orb(skin,.174f*s,1.481f,.01f,.028f,.038f+a.ears*.025f,.031f);
                Orb(gold,.184f*s,1.442f,.03f,.013f,.02f,.013f);
                if(a.style>0)Ring(hair,V(.156f*s,1.626f,.052f),V(.169f*s,a.style==2?1.16f:1.444f,.019f),.066f,.012f);
                if(a.race==3)
                {
                    var tip=V(.24f*s,1.81f,-.03f);
                    Ring(Traveler.Scales[a.element],V(.115f*s,1.645f,0),tip,.068f,.039f);
                    Ring(gold,tip-V(.008f*s,.013f,0),tip,.044f,.044f);
                    Ring(linen,tip,V(.22f*s,1.86f+.118f*a.ears,-.15f),.04f,.002f);
                    for(int k=0;k<3;k++)
                        Orb(Traveler.Scales[a.element],(.149f-k*.013f)*s,1.565f+.038f*k,.114f+.012f*k,.022f,.026f,.021f);
                }
                int paint=Traveler.Metal[a.pigment];
                if(a.paint==1||a.paint==3)
                {
                    for(int k=0;k<(a.paint==1?2:3);k++)
                    {
                        float y=1.461f-.016f*k;
                        float dy=(a.paint==1?.015f:.024f-.021f*k);
                        Ring(paint,V(.096f*s,y,reptile?.21f:.157f),V(.15f*s,y+dy,.117f),.006f,.004f);
                    }
                }
                if(a.paint==2)
                    for(int k=0;k<3;k++)
                        Orb(paint,s*(.089f+k*.012f),1.458f-k*.012f,(reptile?.198f:.15f)-k*(reptile?.009f:.012f),.009f,.01f,.012f);
                if(a.scar==i+1||a.scar==3)
                    Ring(0x9e4942,V(.088f*s,1.467f,reptile?.215f:.165f),V(.114f*s,1.402f,reptile?.185f:.136f),.007f,.004f);
            }
            if(a.style>0)
            {
                Orb(hair,0,1.643f,-.028f,.202f,.139f,.212f);
                Orb(hair,0,1.528f,-.114f,.186f,a.style==2?.386f:.168f,.114f);
                for(int i=-3;i<=3;i++)
                {
                    float x=i*.047f;
                    Ring(i%2==0?hair:Shade(hair,1.18f),V(x,1.682f,.119f),V(x+.028f,1.579f+.024f*Mathf.Sin(i*7),.178f-Mathf.Abs(x)*.17f),.06f,.006f);
                    if(a.style==4)Ring(hair,V(x,1.713f,.001f),V(x*1.38f,1.85f-.032f*Mathf.Abs(i),-.072f),.066f,.004f);
                }
                if(a.style==3)Orb(hair,0,1.775f,-.104f,.105f,.102f,.106f);
            }
            if(a.beard>0)Ring(hair,V(0,1.374f,.05f),V(0,1.315f-.078f*(a.beard-1),.108f),.143f,.041f,.9f);
            mesh.Clear(); mesh.SetVertices(verts);mesh.SetTriangles(faces,0);mesh.SetUVs(0,coords);mesh.bindposes=poses;mesh.boneWeights=bones.ToArray();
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
