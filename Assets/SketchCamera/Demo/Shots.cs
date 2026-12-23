using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

namespace SketchCamera.Demo
{
    /// Demos implement this so the build can show itself: Demo.exe -shots <folder>, or -film <file> for raw 800x450 video at 30 pictures a second.
    public interface ITour { IEnumerator Tour(Func<string, IEnumerator> shot); }

    public static class Shots
    {
        class Runner : MonoBehaviour { }
        public static bool On { get; private set; }
        [RuntimeInitializeOnLoadMethod]
        static void Boot()
        {
            var a = Environment.GetCommandLineArgs(); bool film = Array.IndexOf(a, "-film") >= 0; int i = Array.IndexOf(a, film ? "-film" : "-shots"); if (i < 0 || i + 1 >= a.Length) return;
            On = true; bool filming = false; Application.runInBackground = true; int errors = 0;
            Application.logMessageReceived += (m, s, t) => { if (t == LogType.Error || t == LogType.Exception || t == LogType.Assert) { errors++; Debug.Log("TOUR ERROR " + m + "\n" + s); } };
            var r = new GameObject("tour").AddComponent<Runner>(); if (film) r.StartCoroutine(Film(a[i + 1])); r.StartCoroutine(Go()); r.StartCoroutine(Limit());
            IEnumerator Shot(string n) { if (film) yield break; yield return new WaitForEndOfFrame(); ScreenCapture.CaptureScreenshot(Path.Combine(a[i + 1], n + ".png")); yield return null; }
            IEnumerator Film(string file)
            {
                filming = true; var full = new RenderTexture(Screen.width, Screen.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); var small = new RenderTexture(800, 450, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); int done = 0; yield return new WaitForSecondsRealtime(0.6f); float start = Time.unscaledTime;
                using (var o = File.Create(file))
                {
                    while (filming) { yield return new WaitForEndOfFrame(); int due = (int)((Time.unscaledTime - start) * 30) + 1 - done; if (due < 1) continue; done += due; ScreenCapture.CaptureScreenshotIntoRenderTexture(full); Graphics.Blit(full, small); AsyncGPUReadback.Request(small, 0, TextureFormat.RGBA32, q => { if (q.hasError) return; var d = q.GetData<byte>().ToArray(); for (int k = 0; k < due; k++) o.Write(d, 0, d.Length); }); }
                    AsyncGPUReadback.WaitAllRequests();
                }
            }
            IEnumerator Limit() { yield return new WaitForSecondsRealtime(50); Debug.Log("TOUR TOO LONG"); Application.Quit(); }
            IEnumerator Go()
            {
                if (!film) Directory.CreateDirectory(a[i + 1]); yield return new WaitForSecondsRealtime(0.8f);
                foreach (var b in UnityEngine.Object.FindObjectsByType<MonoBehaviour>()) if (b is ITour t) yield return t.Tour(Shot);
                filming = false; int f = Time.frameCount; float at = Time.realtimeSinceStartup; int v = QualitySettings.vSyncCount; QualitySettings.vSyncCount = 0; yield return new WaitForSecondsRealtime(2);
                Debug.Log($"TOUR DONE errors {errors}, {(Time.realtimeSinceStartup - at) * 1000 / (Time.frameCount - f):0.00} ms a frame"); yield return new WaitForSecondsRealtime(0.3f); Application.Quit();
            }
        }
    }
}
