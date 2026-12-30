using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Namoos.EditorTools
{
    /// Plays the game by itself, visits the main pages and saves pictures and every warning to the folder Shots.
    [InitializeOnLoad]
    public static class NamoosTour
    {
        const string On = "namoos.tour", Dir = "Shots"; static int step = -1; static double due; static bool shot; static string old;
        static NamoosTour() { if (SessionState.GetBool(On, false)) Hook(); }
        static void Hook() { step = -1; shot = false; Application.logMessageReceived -= Log; Application.logMessageReceived += Log; EditorApplication.update -= Tick; EditorApplication.update += Tick; }
        [MenuItem("Namoos/8 - Tour with pictures")]
        public static void Go() { Directory.CreateDirectory(Dir); File.WriteAllText(Dir + "/log.txt", "tour " + DateTime.Now + "\n"); SessionState.SetBool(On, true); Hook(); EditorSceneManager.OpenScene("Assets/Scenes/Namoos.unity"); EditorApplication.EnterPlaymode(); }
        static void Log(string m, string stack, LogType t) { if (t != LogType.Log) File.AppendAllText(Dir + "/log.txt", t + ": " + m + "\n" + stack + "\n"); }
        static void Eye(Vector3 from, Vector3 to, float view = 45) { foreach (MonoBehaviour b in UnityEngine.Object.FindObjectsByType<App>(FindObjectsSortMode.None)) { Roam r = b.GetComponent<Roam>(); if (r != null) r.enabled = false; } Camera c = Camera.main; c.transform.position = from; c.transform.rotation = Quaternion.LookRotation(to - from); c.fieldOfView = view; }
        /// The phone's settings (the level Mobile is hidden from a PC build, so its values are set by hand).
        static void Phone(bool on) { QualitySettings.lodBias = on ? 1 : 2; QualitySettings.renderPipeline = AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.RenderPipelineAsset>("Assets/Settings/" + (on ? "Mobile" : "PC") + "_RPAsset.asset"); }
        static Transform Find(string mesh) { foreach (MeshFilter m in UnityEngine.Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None)) if (m.sharedMesh != null && m.sharedMesh.name.StartsWith(mesh) && !m.sharedMesh.name.Contains("_far")) return m.transform; return null; }
        static readonly Action[] acts =
        {
            () => { }, () => { }, () => App.Go(Mode.Menu),
            () => { old = JsonUtility.ToJson(Save.B); Save.B.face = ManModel.Nashmi; Save.B.cloth = 1; Save.B.wrap = 1; Save.B.robe = 0; Save.B.noAgal = false; App.Go(Mode.Menu, 0, "dress"); },
            () => App.Go(Mode.Menu, 0, "garage"), () => App.Go(Mode.Menu, 0, "falcons"), () => App.Go(Mode.Roam),
            () => { GameObject n = GameObject.Find("Nashmi"); Vector3 p = n.transform.position, f = n.transform.forward; Eye(p + f * 2.6f + Vector3.up * 1.9f + n.transform.right * .7f, p + Vector3.up * 1.65f, 40); },
            () => { GameObject n = GameObject.Find("Car"); Vector3 p = n.transform.position; Eye(p + new Vector3(4.6f, 1.9f, 5.6f), p + Vector3.up * .95f, 42); },
            () => Eye(new Vector3(8, 2.2f, 12), new Vector3(27, 1.8f, 16), 55),
            () => { Transform n = Find("land:camel"); Vector3 p = n.position; Eye(p + n.right * 4.6f + n.forward * 3.4f + Vector3.up * 1.9f, p + Vector3.up * 1.5f, 48); }, () => { Transform n = Find("land:house0"); Vector3 p = n.position; Eye(p + n.forward * 13 + n.right * 6 + Vector3.up * 2.2f, p + Vector3.up * 3, 52); }, () => { Transform n = GameObject.Find("Pigeon").transform; Eye(n.position + n.right * 2.6f + n.forward * 2 + Vector3.up * .9f, n.position, 45); },
            () => App.Go(Mode.Race, 0), () => { Fly y = UnityEngine.Object.FindFirstObjectByType<Fly>(); typeof(Fly).GetMethod("Finish", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(y, null); }, () => App.Go(Mode.Menu, 0, "shop"), () => Ads.Free(t => File.AppendAllText(Dir + "/log.txt", "ad: " + t + "\n")), () => { App.Where = 3; App.Go(Mode.Roam); }, () => { Phone(true); App.Where = 0; App.Go(Mode.Roam); }, () => { App.Where = 3; App.Go(Mode.Roam); }, () => App.Go(Mode.Race, 0), () => { Phone(false); App.Where = 0; if (old != null) JsonUtility.FromJsonOverwrite(old, Save.B); Save.Write(); }
        };
        static readonly string[] names = { null, "00_splash_early", "01_splash", "02_home", "03_dress_nashmi", "04_garage", "05_falcons", "06_village", "07_nashmi", "08_car", "09_tent", "09b_camel", "09c_house", "09d_prey", "10_race", "11_race_end", "12_shop", "13_ad", "14_quarter", "15_phone_village", "16_phone_quarter", "17_phone_race" }; static readonly float[] wait = { 1.2f, 2.8f, 2.4f, 3, 3, 3, 3, 4, 1, 1, 1, 1, 1, 1, 5, 1.5f, 3, 2, 4, 5, 4, 5 };
        static void Tick()
        {
            if (!EditorApplication.isPlaying) return; Application.runInBackground = true; double now = EditorApplication.timeSinceStartup; if (step < 0) { step = 0; due = now + wait[0]; return; } if (now < due) return;
            if (!shot) { if (names[step] != null) ScreenCapture.CaptureScreenshot(Dir + "/" + names[step] + ".png"); if (names[step] != null) File.AppendAllText(Dir + "/log.txt", names[step] + ": " + UnityStats.triangles + " triangles, " + UnityStats.setPassCalls + " set passes, " + UnityStats.drawCalls + " draws\n"); shot = true; due = now + .5; return; }
            shot = false; try { acts[step](); } catch (Exception e) { File.AppendAllText(Dir + "/log.txt", "TOUR " + step + ": " + e + "\n"); } step++; if (step < names.Length) { due = now + wait[step]; return; }
            SessionState.SetBool(On, false); EditorApplication.update -= Tick; Application.logMessageReceived -= Log; File.AppendAllText(Dir + "/log.txt", "done\n"); EditorApplication.ExitPlaymode();
        }
    }
}
