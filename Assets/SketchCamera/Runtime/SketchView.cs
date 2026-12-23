using UnityEngine;
using UnityEngine.UI;

namespace SketchCamera
{
    public enum SketchStyle { Pen, Pencil, Crayon, Blueprint, Manga }

    /// Shows a picture as if it was drawn by hand. Works with a SketchLens or any texture that has a clear background.
    [AddComponentMenu("UI/Effects/Sketch View")]
    public class SketchView : FxGraphic
    {
        [SerializeField] Texture picture; public SketchLens Live; public SketchStyle Style;
        [Range(0, 1)] public float Reveal = 1; public float DrawSeconds = 1.4f;
        [Tooltip("Redraws per second. 0 = still.")] [Range(0, 12)] public float Boil = 6; [Range(20, 160)] public float Hatching = 70;
        float goal = -1;
        public Texture Picture { get => picture; set { picture = value; SetMaterialDirty(); SetVerticesDirty(); } }
        public override Texture mainTexture => picture ? picture : Texture2D.blackTexture;
        /// Draws itself from nothing.
        public void Draw() { Reveal = 0; goal = 1; }
        protected override void Tick(float dt)
        {
            if (Live && Live.LiveTexture && picture != Live.LiveTexture) Picture = Live.LiveTexture;
            if (goal < 0 || Reveal >= 1) return; Reveal = Mathf.MoveTowards(Reveal, 1, dt / DrawSeconds); SetVerticesDirty();
        }
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear(); if (!picture) return; var r = GetPixelAdjustedRect(); float have = r.width / r.height, want = (float)picture.width / picture.height;
            if (have > want) { float w = r.height * want; r = new Rect(r.center.x - w / 2, r.y, w, r.height); } else { float h = r.width / want; r = new Rect(r.x, r.center.y - h / 2, r.width, h); }
            Quad(vh, r, color, new Vector4(Mathf.SmoothStep(0, 1, Reveal), (int)Style, Boil, Hatching), new Vector4(want, 0, 0, 0));
        }
    }
}
