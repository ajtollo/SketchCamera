using System.Collections.Generic;
using UnityEngine;

namespace SketchCamera
{
    /// Films chosen 3D objects on a clear background, once or live, for a SketchView to redraw by hand.
    [AddComponentMenu("Effects/Sketch Camera")]
    public class SketchLens : MonoBehaviour
    {
        [Tooltip("Copies the position and lens of this camera")] public Camera Source; public GameObject[] Subjects;
        [Tooltip("A layer nothing else uses")] public int SpareLayer = 31; public Vector2Int Size = new Vector2Int(900, 900);
        [Tooltip("Keep filming, so the drawing moves")] public bool Live; [Tooltip("Pictures per second while live. Low looks hand-drawn.")] public float LiveRate = 12;
        public RenderTexture LiveTexture { get; private set; } Camera cam; float next;

        /// Takes one picture. You own the texture: call Release() on it when you no longer need it.
        public RenderTexture Capture() { var rt = Make(); Film(rt); return rt; }
        RenderTexture Make() => new RenderTexture(Size.x, Size.y, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { wrapMode = TextureWrapMode.Clamp };
        void Film(RenderTexture rt)
        {
            if (!cam) { cam = new GameObject("sketch lens").AddComponent<Camera>(); cam.transform.SetParent(transform); cam.enabled = false; }
            cam.CopyFrom(Source); cam.targetTexture = rt; cam.aspect = (float)rt.width / rt.height; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.clear; cam.cullingMask = 1 << SpareLayer; cam.allowHDR = false; cam.rect = new Rect(0, 0, 1, 1); cam.enabled = false;
            var old = new List<(GameObject, int)>(); foreach (var s in Subjects) if (s) foreach (var t in s.GetComponentsInChildren<Transform>()) { old.Add((t.gameObject, t.gameObject.layer)); t.gameObject.layer = SpareLayer; }
            cam.Render(); foreach (var (g, l) in old) g.layer = l; cam.targetTexture = null;
        }
        void LateUpdate()
        {
            if (!Live) return; if (!LiveTexture) LiveTexture = Make();
            if (Time.unscaledTime < next) return; next = Time.unscaledTime + 1 / Mathf.Max(1, LiveRate); Film(LiveTexture);
        }
        void OnDestroy() { if (LiveTexture) LiveTexture.Release(); }
    }
}
