using System;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Dreamspace.Npcs.Editor
{
    /// <summary>Owns its preview scene, the generated actor and the last returned texture.</summary>
    public sealed class NpcPreview : IDisposable
    {
        PreviewRenderUtility studio;
        GameObject actor;
        Mesh posed;
        SkinnedMeshRenderer skin;
        Texture2D portrait;
        string current;
        int lastWidth, lastHeight;
        float lastYaw;
        bool disposed;

        // Static preview works from inspector callbacks as well as editor batch jobs.
        // The texture is borrowed. It is valid until a different render or Dispose.
        public Texture Render(string id, int width, int height, float yaw = 0f)
        {
            if (disposed) throw new ObjectDisposedException(nameof(NpcPreview));
            if (string.IsNullOrEmpty(id)) throw new ArgumentException("An NPC ID is required.", nameof(id));
            if (width < 1 || height < 1) throw new ArgumentException("Portrait width and height must be positive.");
            if (portrait && current == id && width == lastWidth && height == lastHeight && lastYaw == yaw)
                return portrait;

            if (studio == null)
            {
                studio = new PreviewRenderUtility();
                studio.ambientColor = new Color(.31f,.39f,.46f);
                var key = studio.lights[0];
                key.color = new Color(1f,.9f,.77f);
                key.intensity = 1.25f;
                key.transform.rotation = Quaternion.Euler(31f,147f,0f);
                var rim = studio.lights[1];
                rim.color = new Color(.46f,.9f,1f);
                rim.intensity = 1.4f;
                rim.transform.rotation = Quaternion.Euler(19f,-38f,0f);
            }

            var camera = studio.camera;
            if (portrait) Object.DestroyImmediate(portrait);
            if (current != id || !actor)
            {
                FreeActor();
                current = null;
                actor = ObjectFactory.CreateGameObject(camera.scene,
                    HideFlags.HideAndDontSave, "Portrait of " + id);
                actor.AddComponent<NpcAppearance>().Build(id);
                // A static inspector preview has no animation update before camera culling.
                skin = actor.GetComponentInChildren<SkinnedMeshRenderer>();
                posed = new Mesh { hideFlags = HideFlags.HideAndDontSave };
                skin.BakeMesh(posed, false);
                skin.enabled = false;
                current = id;
            }
            actor.transform.rotation = Quaternion.Euler(0f,yaw-12f,0f);
            float top = id switch
            {
                "bor" => 1.42f, "iss" or "pip" or "mara" => 1.73f,
                "sera" or "sorel" or "king" or "cook" or "alch" or "guide" or "chronus" => 2.08f, _ => 1.92f
            };
            float aspect = width / (float)height;
            float halfHeight = Mathf.Max(top * .55f, (id=="bor"?.66f:.565f) / aspect);
            var target = new Vector3(0f,top*.5f,.025f);
            camera.orthographic = true;
            camera.orthographicSize = halfHeight;
            camera.nearClipPlane = .05f;
            camera.farClipPlane = 12f;
            camera.transform.position = target + new Vector3(0f,.31f,4f);
            camera.transform.LookAt(target);
            studio.BeginStaticPreview(new Rect(0,0,width,height));
            try
            {
                camera.aspect = aspect;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(.022f,.094f,.108f);
                studio.DrawMesh(posed, skin.transform.localToWorldMatrix, skin.sharedMaterial, 0);
                studio.Render(true,false);
            }
            finally
            {
                portrait = studio.EndStaticPreview();
            }
            lastWidth = width;
            lastHeight = height;
            lastYaw = yaw;
            return portrait;
        }

        void FreeActor()
        {
            if (actor)
            {
                actor.GetComponent<NpcAppearance>().ReleaseResources();
                Object.DestroyImmediate(actor);
            }
            if (posed) Object.DestroyImmediate(posed);
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            if (portrait) Object.DestroyImmediate(portrait);
            FreeActor();
            studio?.Cleanup();
            studio = null;
        }
    }
}
