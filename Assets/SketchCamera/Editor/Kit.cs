using System;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace SketchCamera.EditorTools
{
    /// Builds the demo scene from code, then the playable demo and the .unitypackage. See the "Sketch Camera" menu.
    public static class Kit
    {
        public const string Root = "Assets/SketchCamera/", ScenePath = Root + "Demo/Demo.unity";
        public static Transform UI; public static Camera Cam; static TMP_FontAsset font;
        public static TMP_FontAsset Face => font ? font : font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(Root + "Demo/Font/Bangers SDF.asset");
        public static Color Hex(string s) { ColorUtility.TryParseHtmlString("#" + s, out var c); return c; }

        [MenuItem("Sketch Camera/Rebuild the demo scene (overwrites it)")]
        public static void Everything()
        {
            foreach (var d in new[] { "Runtime/Resources", "Demo/Art" }) Directory.CreateDirectory(Root + d); AssetDatabase.Refresh();
            // The font makes its letters on demand, so it has to know this project's copy of the .ttf.
            string ttf = Root + "Demo/Font/Bangers.ttf"; var so = new SerializedObject(Face); so.FindProperty("m_SourceFontFile").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Font>(ttf); var id = so.FindProperty("m_SourceFontFileGUID"); if (id != null) id.stringValue = AssetDatabase.AssetPathToGUID(ttf); so.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(Face); AssetDatabase.SaveAssets();
            if (!Face.sourceFontFile || !Face.HasCharacter('A', false, true)) Debug.LogError("PACK FONT MISSING");
            var sh = Shader.Find("SketchCamera/SketchCamera"); if (sh && !AssetDatabase.LoadMainAssetAtPath(Root + "Runtime/Resources/SketchCamera.mat")) AssetDatabase.CreateAsset(new Material(sh), Root + "Runtime/Resources/SketchCamera.mat");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Cam = new GameObject("Camera").AddComponent<Camera>(); Cam.tag = "MainCamera"; Cam.gameObject.AddComponent<AudioListener>(); Cam.transform.position = new Vector3(0, 0, -10); Cam.clearFlags = CameraClearFlags.SolidColor;
            var c = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)); UI = c.transform; c.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var cs = c.GetComponent<CanvasScaler>(); cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; cs.referenceResolution = new Vector2(1920, 1080); cs.matchWidthOrHeight = 0.5f;
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            Maker.Make();
            EditorSceneManager.SaveScene(scene, ScenePath); EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            PlayerSettings.SplashScreen.show = false; PlayerSettings.productName = "Sketch Camera"; PlayerSettings.companyName = "Tech Art Packs"; PlayerSettings.defaultScreenWidth = 1600; PlayerSettings.defaultScreenHeight = 900; PlayerSettings.fullScreenMode = FullScreenMode.Windowed; PlayerSettings.resizableWindow = true;
            AssetDatabase.SaveAssets(); Debug.Log("PACK REBUILD OK");
        }
        [MenuItem("Sketch Camera/Build the demo")]
        public static void Build()
        {
            var r = BuildPipeline.BuildPlayer(new[] { ScenePath }, "Builds/SketchCamera/SketchCamera.exe", BuildTarget.StandaloneWindows64, BuildOptions.None);
            Debug.Log("PACK BUILD " + r.summary.result); if (Application.isBatchMode && r.summary.result != BuildResult.Succeeded) EditorApplication.Exit(1);
        }
        [MenuItem("Sketch Camera/Export the .unitypackage")]
        public static void Export()
        {
            // The pack may only use its own folder, Unity's packages and TextMesh Pro's standard files.
            var mine = AssetDatabase.FindAssets("", new[] { Root.TrimEnd('/') }).Select(AssetDatabase.GUIDToAssetPath).Distinct().ToArray();
            var outside = AssetDatabase.GetDependencies(mine, true).Where(p => p.StartsWith("Assets/") && !p.StartsWith(Root) && !p.StartsWith("Assets/TextMesh Pro/")).ToArray();
            if (outside.Length > 0) Debug.LogError("PACK DEPENDS ON " + string.Join(", ", outside)); else Debug.Log("PACK STANDS ALONE");
            Directory.CreateDirectory("Export"); AssetDatabase.ExportPackage(Root.TrimEnd('/'), "Export/SketchCamera.unitypackage", ExportPackageOptions.Recurse); Debug.Log("PACK EXPORT OK");
        }
        public static void All() { Everything(); Export(); Build(); }

        // ---- small helpers for the demo scene; positions are from the canvas centre, at 1920x1080 ----

        public static T Add<T>(Transform p, string n, float x, float y, float w, float h) where T : Component
        {
            var g = new GameObject(n, typeof(RectTransform)); g.layer = 5; var r = (RectTransform)g.transform; r.SetParent(p, false); r.anchoredPosition = new Vector2(x, y); r.sizeDelta = new Vector2(w, h);
            return typeof(T) == typeof(RectTransform) ? r as T : g.AddComponent<T>();
        }
        public static Image Box(Transform p, string n, float x, float y, float w, float h, Color c, Sprite s = null, bool sliced = false)
        {
            var i = Add<Image>(p, n, x, y, w, h); i.color = c; i.sprite = s; i.raycastTarget = false; if (sliced) { i.type = Image.Type.Sliced; i.pixelsPerUnitMultiplier = 1; } return i;
        }
        public static TextMeshProUGUI Label(Transform p, string s, float x, float y, float w, float h, float size, Color c, TextAlignmentOptions a = TextAlignmentOptions.Center)
        {
            var t = Add<TextMeshProUGUI>(p, s.Length > 24 ? "label" : s, x, y, w, h); t.font = Face; t.text = s; t.fontSize = size; t.color = c; t.alignment = a; t.raycastTarget = false; return t;
        }
        public static Button Btn(Transform p, string s, float x, float y, float w, float h, Color back, Color ink, float size = 38)
        {
            var i = Box(p, s + " button", x, y, w, h, back, Round, true); i.raycastTarget = true; var b = i.gameObject.AddComponent<Button>(); b.targetGraphic = i;
            var cb = b.colors; cb.highlightedColor = new Color(0.88f, 0.88f, 0.88f); cb.selectedColor = Color.white; cb.pressedColor = new Color(0.7f, 0.7f, 0.7f); b.colors = cb; Label(i.transform, s, 0, 0, w, h, size, ink); return b;
        }
        public static void Stretch(Graphic g) { var r = g.rectTransform; r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero; }
        public static Sprite Round => Pic("round", 64, 64, (x, y) => Solid(-Rounded(x, y, 32, 32, 20)), 24);
        public static Sprite Disc => Pic("disc", 256, 256, (x, y) => Solid(-(new Vector2(x, y).magnitude - 126)));
        public static Color Solid(float inside) => new Color(1, 1, 1, Mathf.Clamp01(inside + 0.5f));
        public static float Rounded(float x, float y, float hw, float hh, float r) { float a = Mathf.Abs(x) - hw + r, b = Mathf.Abs(y) - hh + r; return new Vector2(Mathf.Max(a, 0), Mathf.Max(b, 0)).magnitude + Mathf.Min(Mathf.Max(a, b), 0) - r; }
        /// Draws a picture from a function of the pixel position (measured from the centre) and saves it as a sprite.
        public static Sprite Pic(string n, int w, int h, Func<float, float, Color> f, int border = 0)
        {
            string p = Root + "Demo/Art/" + n + ".png";
            if (!File.Exists(p))
            {
                var t = new Texture2D(w, h, TextureFormat.RGBA32, false); for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) t.SetPixel(x, y, f(x + 0.5f - w / 2f, y + 0.5f - h / 2f));
                File.WriteAllBytes(p, t.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(t); AssetDatabase.ImportAsset(p);
                var im = (TextureImporter)AssetImporter.GetAtPath(p); im.textureType = TextureImporterType.Sprite; im.spriteImportMode = SpriteImportMode.Single; im.spriteBorder = Vector4.one * border; im.alphaIsTransparency = true; im.mipmapEnabled = true; im.wrapMode = TextureWrapMode.Clamp; im.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(p);
        }
    }
}
