using UnityEngine;
using UnityEngine.UI;

namespace SketchCamera
{
    /// Base for this pack's UI effects. Settings travel inside the mesh, so many copies share one material and still work inside a Mask.
    [RequireComponent(typeof(CanvasRenderer))]
    public abstract class FxGraphic : MaskableGraphic
    {
        static Material shared;
        public override Material defaultMaterial => shared ? shared : shared = Resources.Load<Material>("SketchCamera") ?? base.defaultMaterial;

        protected override void OnEnable() { base.OnEnable(); Channels(); }
        protected override void OnCanvasHierarchyChanged() { base.OnCanvasHierarchyChanged(); Channels(); }
        void Channels() { if (canvas) canvas.rootCanvas.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.TexCoord2 | AdditionalCanvasShaderChannels.TexCoord3; }

        /// Runs on real time, so effects keep moving in a paused menu.
        protected virtual void Update() { Shader.SetGlobalFloat("_FxTime", Time.unscaledTime % 1000); if (Application.isPlaying) Tick(Mathf.Min(Time.unscaledDeltaTime, 0.04f)); }
        protected virtual void Tick(float dt) { }

        protected static Vector4 Linear(Color c) => QualitySettings.activeColorSpace == ColorSpace.Linear ? c.linear : c;
        protected static void Quad(VertexHelper vh, Rect r, Color c, Vector4 a, Vector4 b = default, Vector4 d = default, float extra = 0, float extra2 = 0)
        {
            int n = vh.currentVertCount;
            for (int i = 0; i < 4; i++)
            {
                float u = i == 0 || i == 1 ? 0 : 1, v = i == 1 || i == 2 ? 1 : 0; var x = UIVertex.simpleVert;
                x.position = new Vector3(r.x + r.width * u, r.y + r.height * v); x.color = c; x.uv0 = new Vector4(u, v, extra, extra2); x.uv1 = a; x.uv2 = b; x.uv3 = d; vh.AddVert(x);
            }
            vh.AddTriangle(n, n + 1, n + 2); vh.AddTriangle(n, n + 2, n + 3);
        }
        protected static Rect Grow(Rect r, float by) => new Rect(r.x - by, r.y - by, r.width + 2 * by, r.height + 2 * by);
    }

    /// A value that chases a goal and overshoots a little.
    [System.Serializable]
    public struct Spring
    {
        public float Value, Goal, Speed;
        public Spring(float v) { Value = Goal = v; Speed = 0; }
        public float Step(float dt, float stiffness, float damping)
        {
            dt = Mathf.Min(dt, 0.033f) / 2;
            for (int i = 0; i < 2; i++) { Speed += ((Goal - Value) * stiffness - Speed * damping) * dt; Value += Speed * dt; }
            return Value;
        }
    }
}
