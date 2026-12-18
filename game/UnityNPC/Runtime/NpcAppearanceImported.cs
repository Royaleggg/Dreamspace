using System.Collections.Generic;
using UnityEngine;

namespace Dreamspace.Npcs
{
    public sealed partial class NpcAppearance
    {
        public enum ModelDetail { Auto, High, Balanced, Low }

        // A local preference and camera, independent of project-wide quality settings.
        ModelDetail detail;
        Camera detailViewer;
        public ModelDetail ActiveDetail => imported != null ? imported.Active : ModelDetail.Auto;

        public void SetModelDetail(ModelDetail mode, Camera viewer = null)
        {
            detail = (uint)mode <= (uint)ModelDetail.Low ? mode : ModelDetail.Auto;
            detailViewer = viewer;
            imported?.Select(RequestedDetail());
        }

        ModelDetail RequestedDetail()
        {
            if (!Application.IsPlaying(gameObject)) return ModelDetail.High; // Full Editor preview.
            if (detail != ModelDetail.Auto) return detail;
            var camera = detailViewer ? detailViewer : Camera.main;
            if (!camera) return ModelDetail.High;
            var center = transform.TransformPoint(Vector3.up * 1.15f);
            float distanceSquared = (camera.transform.position - center).sqrMagnitude;
            // Approach and retreat at different thresholds to avoid switching on small movements.
            float near = ActiveDetail == ModelDetail.High ? 3.8f : 3.2f;
            float far = ActiveDetail == ModelDetail.Low ? 7f : 8f;
            return distanceSquared <= near*near ? ModelDetail.High :
                distanceSquared >= far*far ? ModelDetail.Low : ModelDetail.Balanced;
        }

        static bool LoadSmith(ModelDetail mode, out GameObject asset, out Texture2D color)
        {
            string path = mode switch
            {
                ModelDetail.Balanced => "Characters/Borim-Medium",
                ModelDetail.Low => "Characters/Borim-Low",
                _ => "Characters/Borim"
            };
            asset = Resources.Load<GameObject>(path);
            color = Resources.Load<Texture2D>(path+"-Albedo");
            var skin = asset ? asset.GetComponentInChildren<SkinnedMeshRenderer>() : null;
            return skin && skin.sharedMesh && color;
        }

        // Bind imported skins by bone name. Apply small gestures relative to each FBX rest
        // rotation so no Animator, avatar asset, or scene dependency is required.
        sealed class Imported
        {
            public Material material;
            readonly Transform root;
            readonly SkinnedMeshRenderer renderer;
            // Cache the binding and speech shape for each mesh once. Only one renderer
            // and one set of animated transforms ever live under the character.
            sealed class Variant
            {
                public readonly ModelDetail mode;
                public readonly Mesh mesh;
                public readonly Transform[] bones;
                public readonly Texture albedo;
                public readonly int beard;

                public Variant(ModelDetail mode, Mesh mesh, Transform[] bones, Texture albedo)
                {
                    this.mode = mode;
                    this.mesh = mesh;
                    this.bones = bones;
                    this.albedo = albedo;
                    beard = mesh.GetBlendShapeIndex("Beard");
                }
            }

            readonly Dictionary<string, Transform> skeleton = new Dictionary<string, Transform>();
            readonly Variant[] variants = new Variant[4];
            readonly Variant original;
            Variant current;
            public ModelDetail Active => current.mode;
            readonly Transform[] joints = new Transform[5];
            readonly Quaternion[] rest = new Quaternion[5];

            public Imported(Transform root, SkinnedMeshRenderer skin, Material material, ModelDetail first)
            {
                this.root = root;
                this.material = material;
                renderer = skin;
                current = original = new Variant(first, skin.sharedMesh, skin.bones, material.mainTexture);
                variants[(int)first] = current;
                string[] names = {"Spine2", "Neck", "Head", "LeftArm", "RightArm"};
                foreach (var bone in current.bones)
                {
                    if (!bone) continue;
                    skeleton[bone.name] = bone;
                    for (int i=0;i<names.Length;i++)
                    {
                        if (bone.name!="mixamorig:"+names[i]) continue;
                        joints[i] = bone;
                        rest[i] = bone.localRotation;
                    }
                }
            }

            Variant LoadVariant(ModelDetail mode)
            {
                if (!LoadSmith(mode, out var asset, out var albedo)) return null;
                var source = asset.GetComponentInChildren<SkinnedMeshRenderer>();
                var order = source.bones;
                if (order.Length == 0 || order.Length != source.sharedMesh.bindposeCount) return null;
                for (int i = 0; i < order.Length; i++)
                {
                    if (!order[i] || !skeleton.TryGetValue(order[i].name, out var joint)) return null;
                    order[i] = joint;
                }
                return new Variant(mode, source.sharedMesh, order, albedo);
            }

            public void Select(ModelDetail mode)
            {
                if (mode == Active) return;
                // A locked setting only loads its own assets. Cache the original as a
                // fallback for invalid imports so we do not retry a failed load every frame.
                var next = variants[(int)mode] ??= LoadVariant(mode) ?? original;
                if (next == current) return;
                renderer.sharedMesh = next.mesh;
                renderer.bones = next.bones;
                material.mainTexture = next.albedo;
                current = next;
                if (next.beard >= 0) renderer.SetBlendShapeWeight(next.beard, speechWeight);
            }

            float speechWeight;

            void Rotate(int index, float pitch, float yaw, float roll)
            {
                var bone = joints[index];
                if (!bone) return;
                var delta = root.rotation * Quaternion.Euler(pitch,yaw,roll) * Quaternion.Inverse(root.rotation);
                bone.rotation = delta * bone.parent.rotation * rest[index];
            }

            public void Pose(float breath, float t, float gesture, Vector2 gaze)
            {
                Rotate(0, breath*.7f, 0, 0);
                Rotate(1, gaze.x*.25f, gaze.y*.25f, 0);
                Rotate(2, gaze.x*.75f + gesture*2.6f*Mathf.Sin(6*t), gaze.y*.75f, Mathf.Sin(t));
                float offer = gesture*(9f+5f*Mathf.Sin(3.4f*t));
                Rotate(3, -1f-offer, 0, 7f+breath);
                Rotate(4, -2f-offer*.35f, 0, -7f-breath);
                speechWeight = gesture*(45f+33f*Mathf.Sin(17*t)+12f*Mathf.Sin(26*t));
                if (current.beard >= 0) renderer.SetBlendShapeWeight(current.beard, speechWeight);
            }
        }

        Imported imported;
        Vector2 gazeAngles;

        bool TrySmith()
        {
            var shader = Resources.Load<Shader>("DreamspacePaint");
            if (!shader || !shader.isSupported) return false;
            var mode = RequestedDetail();
            if (!LoadSmith(mode, out var source, out var color))
            {
                if (mode == ModelDetail.High || !LoadSmith(ModelDetail.High, out source, out color)) return false;
                mode = ModelDetail.High;
            }
            var instance = Instantiate(source,transform,false);
            instance.name = "Firebeard";
            rig = instance.transform;
            foreach (var child in instance.GetComponentsInChildren<Transform>(true))
            {
                child.gameObject.layer = gameObject.layer;
                child.gameObject.hideFlags = gameObject.hideFlags;
            }
            var skin = instance.GetComponentInChildren<SkinnedMeshRenderer>();
            var material = new Material(shader)
            {
                name="Borim | Patina", hideFlags=HideFlags.HideAndDontSave, mainTexture=color
            };
            skin.sharedMaterial = material;
            skin.quality = SkinQuality.Bone4;
            imported = new Imported(rig,skin,material,mode);
            imported.Pose(0,0,0,Vector2.zero);
            return true;
        }

        void PoseSmith(float t, float breath, float blend)
        {
            imported.Select(RequestedDetail());
            var target = new Vector2(0,4f*Mathf.Sin(.7f*t));
            if (visitor)
            {
                var v = rig.InverseTransformPoint(visitor.position) - Vector3.up*1.315f;
                target.x = Mathf.Clamp(-Mathf.Atan2(v.y,v.magnitude)*Mathf.Rad2Deg,-10f,10f);
                target.y = Mathf.Clamp(Mathf.Atan2(v.x,v.z)*Mathf.Rad2Deg,-18f,18f);
            }
            gazeAngles = Vector2.Lerp(gazeAngles,target,blend);
            imported.Pose(breath,t,gesture,gazeAngles);
        }
    }
}
