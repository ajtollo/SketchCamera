using SketchCamera.Demo;
using TMPro;
using UnityEditor;
using UnityEngine;
using static SketchCamera.EditorTools.Kit;

namespace SketchCamera.EditorTools
{
    static class Maker
    {
        static Material Paint(string hex) { string p = Root + "Demo/Art/paint_" + hex + ".mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(p); if (!m) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); m.SetColor("_BaseColor", Hex(hex)); m.SetFloat("_Smoothness", 0.1f); AssetDatabase.CreateAsset(m, p); } return m; }
        static Transform Part(Transform p, PrimitiveType t, Vector3 at, Vector3 size, string hex, Vector3 turn = default) { var g = GameObject.CreatePrimitive(t); Object.DestroyImmediate(g.GetComponent<Collider>()); g.name = t.ToString(); g.transform.SetParent(p, false); g.transform.localPosition = at; g.transform.localScale = size; g.transform.localEulerAngles = turn; g.GetComponent<Renderer>().sharedMaterial = Paint(hex); return g.transform; }
        public static void Make()
        {
            Cam.backgroundColor = Hex("8FD3E8"); Cam.transform.position = new Vector3(0, 2.6f, -9.2f); Cam.transform.LookAt(new Vector3(0, 1.75f, 0)); Cam.fieldOfView = 32; var c = UI; Color dark = Hex("17324D");
            var sun = new GameObject("Sun").AddComponent<Light>(); sun.type = LightType.Directional; sun.transform.eulerAngles = new Vector3(42, -50, 0); sun.intensity = 1.5f; sun.shadows = LightShadows.Soft; RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.30f, 0.36f, 0.46f);
            var m = new GameObject("lighthouse").transform; m.position = new Vector3(-2.75f, 0, 0); var C = PrimitiveType.Cylinder; var S = PrimitiveType.Sphere; var B = PrimitiveType.Cube;
            Part(m, S, new Vector3(0, -0.35f, 0), new Vector3(3.3f, 1.3f, 2.9f), "7C8B5A"); Part(m, S, new Vector3(1.0f, -0.25f, -0.7f), new Vector3(1.1f, 0.8f, 1), "8E8A86"); Part(m, S, new Vector3(-1.1f, -0.3f, -0.6f), new Vector3(0.9f, 0.7f, 0.9f), "77736F");
            for (int i = 0; i < 5; i++) { float w = 1.25f - i * 0.12f; Part(m, C, new Vector3(0, 0.55f + i * 0.52f, 0), new Vector3(w, 0.26f, w), i % 2 == 0 ? "F4EFE6" : "D93A32"); }
            Part(m, C, new Vector3(0, 3.0f, 0), new Vector3(1.05f, 0.06f, 1.05f), "2C3947"); Part(m, C, new Vector3(0, 3.3f, 0), new Vector3(0.5f, 0.26f, 0.5f), "FFD65A"); for (int i = 0; i < 6; i++) Part(m, C, Quaternion.Euler(0, i * 60, 0) * new Vector3(0, 3.22f, 0.46f), new Vector3(0.05f, 0.2f, 0.05f), "2C3947");
            Part(m, S, new Vector3(0, 3.56f, 0), new Vector3(0.82f, 0.55f, 0.82f), "D93A32"); Part(m, S, new Vector3(0, 3.9f, 0), Vector3.one * 0.14f, "2C3947"); Part(m, B, new Vector3(0, 0.62f, -0.6f), new Vector3(0.32f, 0.56f, 0.12f), "2C3947"); Part(m, B, new Vector3(0, 1.72f, -0.5f), new Vector3(0.18f, 0.26f, 0.1f), "2C3947");
            Part(m, B, new Vector3(1.0f, 0.62f, 0.35f), new Vector3(0.95f, 0.62f, 0.8f), "F4EFE6"); Part(m, B, new Vector3(1.0f, 1.0f, 0.35f), new Vector3(0.74f, 0.74f, 0.86f), "3F6F9E", new Vector3(0, 0, 45)); Part(m, B, new Vector3(1.0f, 0.6f, -0.06f), new Vector3(0.22f, 0.24f, 0.05f), "FFD65A");
            for (int i = 0; i < 2; i++) { var t = new Vector3(-0.95f + i * 0.2f, 0.45f, 0.35f + i * 0.5f); Part(m, C, t, new Vector3(0.1f, 0.3f, 0.1f), "6B4A33"); Part(m, S, t + Vector3.up * 0.5f, Vector3.one * (0.75f - i * 0.15f), "4F8A4C"); }
            var demo = new GameObject("Demo").AddComponent<PostcardBooth>(); demo.Model = m;
            var film = new GameObject("Film camera").AddComponent<Camera>(); film.enabled = false; film.transform.position = new Vector3(-2.75f, 3.0f, -9); film.transform.LookAt(new Vector3(-2.75f, 1.75f, 0)); film.fieldOfView = 34;
            demo.Lens = new GameObject("Sketch lens").AddComponent<SketchLens>(); demo.Lens.Source = film; demo.Lens.Subjects = new[] { m.gameObject };
            demo.Card = Box(c, "postcard", 440, 50, 820, 860, Hex("FBF3DF"), Round, true); demo.Card.transform.localEulerAngles = new Vector3(0, 0, -3); demo.View = Add<SketchView>(demo.Card.transform, "drawing", 0, 55, 700, 700); demo.View.raycastTarget = false; demo.Stamp = Label(demo.Card.transform, "Postcard no. 1", 0, -365, 700, 80, 54, dark);
            demo.Snap = Btn(c, "Take a picture", -640, -440, 400, 110, Hex("D93A32"), Color.white, 50); demo.Live = Btn(c, "Draw live", -250, -440, 320, 110, dark, Color.white, 50); demo.LiveName = demo.Live.GetComponentInChildren<TMP_Text>(); demo.Look = Btn(c, "Look: Pen", 440, -470, 420, 96, Color.white, dark, 46); demo.LookName = demo.Look.GetComponentInChildren<TMP_Text>();
        }
    }
}
