using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Dreamspace.Npcs
{
    /// <summary>One skinned draw per figure. Local forward is +Z. Never moves the gameplay root.</summary>
#if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    [DisallowMultipleComponent]
    public sealed partial class NpcAppearance : MonoBehaviour
    {
        enum Joint { Feet, Chest, Head, Eyes, Mouth, Left, Right }
        static readonly Vector3[] Pivot =
        {
            Vector3.zero, new Vector3(0,.84f,0), new Vector3(0,1.5f,0),
            new Vector3(0,1.594f,.105f), new Vector3(0,1.539f,.105f),
            new Vector3(.19f,1.36f,0), new Vector3(-.19f,1.36f,0)
        };

        sealed class Model
        {
            internal Mesh mesh;
            internal int users;
        }

        static readonly Dictionary<string,Model> Models = new Dictionary<string,Model>();
        static readonly Dictionary<int,Vector2> Colors = new Dictionary<int,Vector2>();
        static Texture2D atlas;
        static Material cloth;
        readonly Transform[] bones = new Transform[Pivot.Length];
        Transform visitor;
        string who;
        Transform rig;
        float phase, gesture;
        bool speaking;
        const int Size = 64;
        static readonly int[] Pigment = new int[Size*Size];

        public static Shader CharacterShader()
        {
            var shader=Resources.Load<Shader>("DreamspaceWeave");
            if(shader && shader.isSupported)return shader;
            var pipeline=GraphicsSettings.currentRenderPipeline;
            return pipeline ? pipeline.defaultMaterial.shader : Shader.Find("Standard");
        }

        static void MakePalette()
        {
            if (cloth) return;
            atlas = new Texture2D(Size, Size, TextureFormat.RGBA32, false) {
                name = "Nytherra | Palette", filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave
            };
            var shader = CharacterShader();
            cloth = new Material(shader) { name = "Nytherra | Fabric", hideFlags = HideFlags.DontSave };
            cloth.mainTexture = atlas;
            if (cloth.HasProperty("_BaseMap")) cloth.SetTexture("_BaseMap",atlas);
            if (cloth.HasProperty("_Smoothness")) cloth.SetFloat("_Smoothness", .14f);
            if (cloth.HasProperty("_Glossiness")) cloth.SetFloat("_Glossiness", .14f);
            if (cloth.HasProperty("_EmissionMap") && cloth.HasProperty("_EmissionColor"))
            {
                cloth.EnableKeyword("_EMISSION");
                cloth.SetTexture("_EmissionMap",atlas);
                cloth.SetColor("_EmissionColor",Color.white * .16f);
            }
        }

        static Vector2 Swatch(int rgb)
        {
            if (Colors.TryGetValue(rgb, out var uv)) return uv;
            int x = Colors.Count % Size, y = Colors.Count / Size;
            Pigment[Colors.Count]=rgb;
            atlas.SetPixel(x,y,new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255));
            uv = new Vector2((x+.5f)/Size,(y+.5f)/Size);
            Colors.Add(rgb,uv);
            return uv;
        }

        Transform Child(string label, Transform parent, Vector3 p)
        {
#if UNITY_EDITOR
            var item = UnityEditor.SceneManagement.EditorSceneManager.IsPreviewScene(parent.gameObject.scene)
                ? UnityEditor.ObjectFactory.CreateGameObject(parent.gameObject.scene, HideFlags.HideAndDontSave, label)
                : new GameObject(label);
#else
            var item = new GameObject(label);
#endif
            item.layer = gameObject.layer;
            var t = item.transform;
            t.SetParent(parent,false);
            t.localPosition = p;
            return t;
        }

        public void Build(string id)
        {
            if (rig) return;
            who = id ?? "";
            phase = (who.GetHashCode() % 541) * .105f;
            if (who == "bor" && TrySmith()) return;
            rig = Child("Character rig",transform,Vector3.zero);
            float height = who switch {
                "bor" => .825f, "pip" => .93f, "king" => 1.045f,
                "kleen" => 1.04f, "mara" => .935f, "iss" => .94f, _ => 1f
            };
            float breadth = who switch {
                "bor" => 1.04f, "king" => 1.11f, "kleen" => 1.08f,
                "less" => .94f, "iss" => .85f, _ => height
            };
            rig.localScale = new Vector3(breadth,height,breadth);
            for (int i = 0; i < bones.Length; ++i)
            {
                int parent = (Joint)i switch {
                    Joint.Feet => -1, Joint.Chest => 0,
                    Joint.Eyes or Joint.Mouth => (int)Joint.Head, _ => (int)Joint.Chest
                };
                bones[i] = Child(((Joint)i).ToString(),parent < 0 ? rig : bones[parent],
                    parent < 0 ? Pivot[i] : Pivot[i] - Pivot[parent]);
            }
            MakePalette();
            if (!Models.TryGetValue(who, out var model))
            {
                model = new Model { mesh = new Tailor(who).Create() };
                Models.Add(who,model);
                atlas.Apply(false,false);
            }
            model.users++;
            var skin = rig.gameObject.AddComponent<SkinnedMeshRenderer>();
            skin.sharedMaterial = cloth;
            skin.bones = bones;
            skin.rootBone = bones[0];
            skin.quality = SkinQuality.Bone1;
            skin.sharedMesh = model.mesh;
            skin.localBounds = new Bounds(new Vector3(0,1f,.08f),new Vector3(1.7f,2.35f,1.8f));
            if (who == "iss" || who == "less") skin.shadowCastingMode = ShadowCastingMode.Off;
        }

        public void LookAt(Transform visitor, bool talking)
        {
            this.visitor = visitor;
            speaking = talking;
        }

        void LateUpdate()
        {
            if (!rig) return;
            float t = Time.time + phase, breath = Mathf.Sin(t * 2.05f);
            float blend = 1f - Mathf.Exp(-9f * Time.deltaTime);
            gesture = Mathf.Lerp(gesture, speaking ? 1 : 0, blend);
            if (imported != null) { PoseSmith(t,breath,blend); return; }
            bool spirit = who == "less" || who == "iss";
            rig.localPosition = Vector3.up * (spirit ? .07f + .045f * Mathf.Sin(t*1.5f) : 0f);
            bones[(int)Joint.Chest].localPosition = Pivot[1] + Vector3.up * (.005f*breath);
            float yaw = 4f * Mathf.Sin(.7f*t), pitch = 0;
            if (visitor)
            {
                var v = rig.InverseTransformDirection(visitor.position - bones[2].position);
                yaw = Mathf.Clamp(Mathf.Atan2(v.x,v.z) * Mathf.Rad2Deg, -56f,56f);
                pitch = Mathf.Clamp(-Mathf.Atan2(v.y-.125f, new Vector2(v.x,v.z).magnitude) * Mathf.Rad2Deg, -18f,22f);
            }
            if (who == "less") pitch = Mathf.Lerp(17f,pitch,gesture);
            var gaze = Quaternion.Euler(pitch + breath + gesture*3.8f*Mathf.Sin(6f*t),yaw,2f*Mathf.Sin(t));
            bones[2].localRotation = Quaternion.Slerp(bones[2].localRotation,gaze,blend);
            float blink = Mathf.Clamp(Mathf.Abs(Mathf.Repeat(t,4.7f)-.15f)*14f,.07f,1f);
            bones[3].localScale = new Vector3(1,who=="iss" ? .12f : blink,1);
            float syllable=who is "silens" or "iss" or "vesper" ? 0 :
                gesture*.68f*(1+Mathf.Sin(t*19f))*(.75f+.25f*Mathf.Sin(t*7));
            bones[4].localScale = new Vector3(1,1+syllable,1);
            float wave = gesture * (12f + 10f*Mathf.Sin(t*3.4f));
            bones[5].localRotation = Quaternion.Euler(-breath-wave,0,2f+breath);
            bones[6].localRotation = Quaternion.Euler(breath-wave*.3f,0,-2f-breath);
        }

        static void Release(Object obj)
        {
            if (!obj) return;
            if (Application.isPlaying) Destroy(obj);
            else DestroyImmediate(obj);
        }

        void OnDestroy() => ReleaseResources();

        public void ReleaseResources()
        {
            if (rig) Release(rig.gameObject);
            if (imported != null)
            {
                Release(imported.material);
                imported = null;
                who = null;
                return;
            }
            if (who == null || !Models.TryGetValue(who,out var model)) return;
            string key = who;
            who = null;
            if (--model.users > 0) return;
            Release(model.mesh);
            Models.Remove(key);
            if (Models.Count == 0)
            {
                Release(cloth);
                Release(atlas);
                Colors.Clear();
                cloth = null;
                atlas = null;
            }
        }

        // Profiles use absolute, resting-pose coordinates. Each vertex follows one articulated joint.
        partial class Tailor
        {
            readonly List<Vector3> vertices = new List<Vector3>();
            readonly List<int> triangles = new List<int>();
            readonly List<Vector2> uv = new List<Vector2>();
            readonly List<BoneWeight> weights = new List<BoneWeight>();
            Joint joint;

            static Vector3 V(float x,float y,float z) => new Vector3(x,y,z);

            void Rings(int color, Vector3 origin, Quaternion rotation, int sides, params Vector3[] profile)
            {
                Vector2 pixel = Swatch(color);
                var bone = new BoneWeight { boneIndex0 = (int)joint, weight0 = 1 };
                int first = vertices.Count;
                for (int row = 0; row < profile.Length; ++row)
                {
                    var r = profile[row];
                    for (int i = 0; i < sides; ++i)
                    {
                        float a = Mathf.PI*2f*i/sides;
                        vertices.Add(origin + rotation * V(Mathf.Cos(a)*r.x,r.y,Mathf.Sin(a)*r.z));
                        uv.Add(pixel);
                        weights.Add(bone);
                        if (row == 0) continue;
                        int c = first + row*sides + i;
                        int d = first + row*sides + (i+1)%sides;
                        triangles.Add(c-sides); triangles.Add(c); triangles.Add(d-sides);
                        triangles.Add(d-sides); triangles.Add(c); triangles.Add(d);
                    }
                }
                int top = vertices.Count - sides;
                for (int i=1; i<sides-1; i++)
                {
                    triangles.Add(first); triangles.Add(first+i); triangles.Add(first+i+1);
                    triangles.Add(top); triangles.Add(top+i+1); triangles.Add(top+i);
                }
            }

            void Bead(int color,float x,float y,float z,float w,float h,float d,float tilt=0, int n=12)
            {
                Rings(color,V(x,y,z),Quaternion.Euler(0,0,tilt),n,
                    V(.16f*w,-h,.16f*d),V(.81f*w,-.62f*h,.81f*d),V(w,0,d),
                    V(.81f*w,.62f*h,.81f*d),V(.16f*w,h,.16f*d));
            }

            void Rod(int color,Vector3 a,Vector3 b,float r,float tip=-1f,int n=10)
            {
                if (tip<0) tip = r;
                Rings(color,a,Quaternion.FromToRotation(Vector3.up,b-a),n,
                    V(r,0,r),V(tip,(b-a).magnitude,tip));
            }

            void Band(int color,float y,float radius,float depth,float h,float slope=0)
            {
                Rings(color,Vector3.zero,Quaternion.identity,24,
                    V(radius,y,depth),V(radius+slope,y+h,depth+slope*.7f));
            }

            void Gem(int color,float x,float y,float z,float r)
            {
                Rings(color,V(x,y,z),Quaternion.identity,4,V(.001f,-r*1.5f,.001f),
                    V(r,0,.65f*r),V(.001f,r*1.5f,.001f));
            }

            internal Mesh Create()
            {
                Outfit();
                Face();
                var poses = new Matrix4x4[Pivot.Length];
                for(int i=0;i<poses.Length;++i) poses[i] = Matrix4x4.Translate(-Pivot[i]);
                var mesh = new Mesh { name = "Nytherra | " + id, hideFlags = HideFlags.DontSave };
                if(vertices.Count>65534) mesh.indexFormat=IndexFormat.UInt32;
                mesh.SetVertices(vertices);
                mesh.SetTriangles(triangles,0);
                mesh.SetUVs(0,uv);
                // Bind coordinates hold the cloth pattern steady when bones turn.
                var details=new List<Vector4>(vertices.Count);
                for(int i=0;i<vertices.Count;++i)
                {
                    var p=vertices[i];
                    var swatch=uv[i];
                    int c=Pigment[(int)(swatch.y*Size)*Size+(int)(swatch.x*Size)];
                    int material=weights[i].boneIndex0==(int)Joint.Eyes ? 6 :
                        c==skin||c==shade ? 3 :
                        c==hair||c==Tint(hair,.88f)||c==Tint(hair,1.16f) ? 4 :
                        c==stone||c==Aqua||c==Violet ? 5 :
                        c==Gold||c==Brass||c==Silver||c==Steel||c==trim ? 2 :
                        c==Leather ? 1 : p.y>1.48f ? 4 : 0;
                    details.Add(new Vector4(p.x,p.y,p.z,material));
                }
                mesh.SetUVs(1,details);
                mesh.bindposes = poses;
                mesh.boneWeights = weights.ToArray();
                mesh.RecalculateNormals();
                mesh.RecalculateBounds();
                mesh.UploadMeshData(true);
                return mesh;
            }
        }
    }
}
