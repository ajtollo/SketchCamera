using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SketchCamera.Demo
{
    /// A seaside photo booth: take a picture of the real 3D model and get a postcard that draws itself.
    public class PostcardBooth : MonoBehaviour, ITour
    {
        public SketchLens Lens; public SketchView View; public Transform Model, Beam; public Button Snap, Live, Look; public TMP_Text LiveName, LookName, Stamp; public Image Card; RenderTexture shot; int look, count; Vector2 card; float drop;
        static Color Hex(string s) { ColorUtility.TryParseHtmlString("#" + s, out var c); return c; }
        static readonly (string card, string ink)[] looks = { ("FBF3DF", "1C1830"), ("F4F2EC", "3A3A40"), ("FFFDF6", "3B2440"), ("1E4FA3", "E6F1FF"), ("FFFFFF", "0B0B10") };
        void Start() { card = Card.rectTransform.anchoredPosition; Snap.onClick.AddListener(() => Take()); Live.onClick.AddListener(() => SetLive(!Lens.Live)); Look.onClick.AddListener(() => SetLook((look + 1) % looks.Length)); SetLook(0); Take(); }
        public void SetLook(int k) { look = k; View.Style = (SketchStyle)k; Card.color = Hex(looks[k].card); View.color = Stamp.color = Hex(looks[k].ink); LookName.text = "Look: " + (SketchStyle)k; View.SetVerticesDirty(); }
        public void Take() { SetLive(false); if (shot) shot.Release(); shot = Lens.Capture(); View.Live = null; View.Picture = shot; View.Draw(); drop = 1; Stamp.text = "Postcard no. " + ++count; }
        public void SetLive(bool on) { Lens.Live = on; View.Live = on ? Lens : null; if (on) Stamp.text = "Drawing live"; LiveName.text = on ? "Stop" : "Draw live"; }
        void Update()
        {
            Model.Rotate(0, 22 * Time.deltaTime, 0); if (Beam) Beam.Rotate(0, 90 * Time.deltaTime, 0); drop = Mathf.MoveTowards(drop, 0, Time.deltaTime * 3); float e = drop * drop;
            Card.rectTransform.anchoredPosition = card + Vector2.up * 300 * e; Card.rectTransform.localEulerAngles = new Vector3(0, 0, -3 + 14 * e);
        }
        public IEnumerator Tour(Func<string, IEnumerator> shot)
        {
            Take(); yield return new WaitForSecondsRealtime(0.75f); yield return shot("SketchCamera-1-drawing"); yield return new WaitForSecondsRealtime(1.2f); yield return shot("SketchCamera-2-postcard");
            for (int k = 1; k < looks.Length; k++) { SetLook(k); Take(); yield return new WaitForSecondsRealtime(1.7f); yield return shot("SketchCamera-look-" + (SketchStyle)k); }
            SetLive(true); yield return new WaitForSecondsRealtime(1); yield return shot("SketchCamera-3-live");
        }
    }
}
