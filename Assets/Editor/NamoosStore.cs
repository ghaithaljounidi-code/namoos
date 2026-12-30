using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Namoos.EditorTools
{
    /// Real pictures of the game for the stores, at the exact size, also when Unity is behind other windows. The world and the buttons are saved apart (x.png, x_b.png, x_w.png); tools/store/join.py puts them together.
    [InitializeOnLoad]
    public static class NamoosStore
    {
        const string On = "namoos.store", Dir = "Shots/Store"; const int W = 2868, H = 1320; static int step; static double due; static string old;
        static NamoosStore() { if (SessionState.GetBool(On, false)) Hook(); }
        static void Hook() { step = -1; Application.logMessageReceived -= Log; Application.logMessageReceived += Log; EditorApplication.update -= Tick; EditorApplication.update += Tick; }
        [MenuItem("Namoos/9 - Pictures for the stores")]
        public static void Go() { Directory.CreateDirectory(Dir); File.WriteAllText(Dir + "/log.txt", "store " + DateTime.Now + "\n"); SessionState.SetBool(On, true); Hook(); EditorSceneManager.OpenScene("Assets/Scenes/Namoos.unity"); EditorApplication.EnterPlaymode(); }
        static void Log(string m, string stack, LogType t) { if (t != LogType.Log && t != LogType.Warning) File.AppendAllText(Dir + "/log.txt", t + ": " + m + "\n" + stack + "\n"); }
        static T One<T>() where T : MonoBehaviour { return UnityEngine.Object.FindFirstObjectByType<T>(); }
        static void Place(int where) { App.Where = where; Roam.Forget(); App.Go(Mode.Roam); }
        static void Page(string p) { App.FromVillage = false; App.Go(Mode.Menu, 0, p); }
        static readonly KeyValuePair<float, Action>[] acts =
        {
            Do(1.5f, () =>
            {
                old = JsonUtility.ToJson(Save.B); Splash.Seen = true; Ui.Fake = new Vector4(152, 34, 152, 0); Ui.FakeWide = 1080f * W / H; Fly.Bot = true; Fly.BotSkill = .95f; Bag b = JsonUtility.FromJson<Bag>("{}"); JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(new Bag()), Save.B); b = Save.B; b.falcons = null;
                b.falcons = new List<Falcon> { new Falcon { name = "شيهانة", kind = "shaheen", female = true, speed = 72, stamina = 58, agility = 66, xp = 700, trust = 80, colorA = 0, colorB = 3 }, new Falcon { name = "برق", kind = "gyr", speed = 78, stamina = 72, agility = 52, xp = 420, trust = 60, colorA = 3, colorB = 3 }, new Falcon { name = "هدّاد", kind = "hur", speed = 58, stamina = 76, agility = 54, xp = 220, trust = 45, colorA = 2, colorB = 2 } };
                b.coins = 2450; b.current = 0; b.open = 5; b.taught = true; b.flights = 9; b.quest = 2; b.gear = "sadu"; b.owned = ",sand,sadu,"; b.rides = ",shadid,haiba,"; b.ride = "shadid"; b.trips = ",deira,syria,samawa,quarter,kyzyl,"; b.cloth = 1; b.wrap = 0; b.gift = DateTime.Now.ToString("yyyyMMdd"); Place(0);
            }),
            Do(5, () => Shot("01_village")), Do(.2f, () => App.Go(Mode.Race, 1)), Do(5.2f, () => Shot("02_race")), Do(1.2f, () => Shot("02b_race")), Do(.2f, () => App.Go(Mode.Race, 3)), Do(5, () => Shot("03c_race_fort")), Do(1.5f, () => Shot("03d_race_fort")), Do(.2f, () => App.Go(Mode.Race, 4)), Do(14, () => Shot("03_race_night")), Do(4, () => Shot("03b_race_night")),
            Do(.2f, () => Place(3)), Do(3, () => { Roam r = One<Roam>(); r.Drop(r.Car.p + new Vector3(2.4f, 0, 0), 0); }), Do(.6f, () => One<Roam>().Press(true)), Do(1, () => { Roam r = One<Roam>(); r.Drop(r.Land.Path[40], 0); r.Car.v = 24; }), Do(1.6f, () => { Shot("04_drive"); One<Roam>().Car.v = 24; }), Do(1.6f, () => Shot("04b_drive")),
            Do(.2f, () => Place(2)), Do(3, () => { Roam r = One<Roam>(); Prey b = null; foreach (Prey q in r.Birds) if (b == null || q.p.magnitude < b.p.magnitude) b = q; Vector3 to = b.p; to.y = 0; Vector3 from = to - to.normalized * 48; r.Drop(from, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg); }), Do(1, () => One<Roam>().Press(false)), Do(1, () => Shot("05_hunt")), Do(1, () => Shot("05b_hunt")), Do(1, () => Shot("05c_hunt")),
            Do(.2f, () => Page("falcons")), Do(4, () => Shot("06_falcons")), Do(.2f, () => Page("garage")), Do(4, () => Shot("07_garage")),
            Do(.2f, () => { Save.B.face = ManModel.Nashmi; Save.B.wrap = 1; Page("dress"); }), Do(4, () => Shot("08_dress")), Do(.2f, () => Page("hunt")), Do(4, () => Shot("09_map")), Do(.2f, () => Page("settings")), Do(4, () => Shot("10_settings")),
            Do(.2f, () => Page("home")), Do(4, () => { Shot("11_home"); Art(); }), Do(.2f, () => App.Go(Mode.Race, 1)), Do(6, Banner),
            Do(.5f, () => { Fly.Bot = false; Ui.Fake = null; App.Where = 0; if (old != null) JsonUtility.FromJsonOverwrite(old, Save.B); Save.Write(); })
        };
        static KeyValuePair<float, Action> Do(float wait, Action a) { return new KeyValuePair<float, Action>(wait, a); }
        static void Tick()
        {
            if (!EditorApplication.isPlaying) return; Application.runInBackground = true; double now = EditorApplication.timeSinceStartup; if (step < 0) { step = 0; due = now + acts[0].Key; return; } if (now < due) return;
            try { acts[step].Value(); } catch (Exception e) { File.AppendAllText(Dir + "/log.txt", "STEP " + step + ": " + e + "\n"); } step++; if (step < acts.Length) { due = now + acts[step].Key; return; }
            SessionState.SetBool(On, false); EditorApplication.update -= Tick; Application.logMessageReceived -= Log; File.AppendAllText(Dir + "/log.txt", "done\n"); EditorApplication.ExitPlaymode();
        }
        static void Look(Camera c, Vector3 from, Vector3 to, float view) { c.transform.position = from; c.transform.rotation = Quaternion.LookRotation(to - from); c.fieldOfView = view; }
        /// The head of the player's falcon for the icon, from three sides.
        static void Art()
        {
            FalconModel f = One<FalconModel>(); foreach (GameObject g in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects()) if (g.GetComponent<Canvas>() != null) g.SetActive(false); Transform head = (Transform)typeof(FalconModel).GetField("head", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(f); Vector3 p = head.position, a = f.transform.forward; a.y = 0; a = a.normalized; Vector3 s = new Vector3(a.z, 0, -a.x); Camera c = Camera.main; float k = f.transform.lossyScale.y; float[] side = { -.75f, .75f, -1.6f };
            for (int i = 0; i < 3; i++) { Look(c, p + (a * 1.0f + s * side[i]).normalized * 1.5f * k + Vector3.up * -.02f * k, p + Vector3.up * .10f * k, 32); World("icon" + i, 2048, 2048); }
        }
        /// The falcons in flight without buttons, for the banner of Google Play.
        static void Banner()
        {
            Fly y = One<Fly>(); Transform b = null; foreach (FalconModel m in UnityEngine.Object.FindObjectsByType<FalconModel>(FindObjectsSortMode.None)) if (b == null || (m.transform.position - Camera.main.transform.position).magnitude < (b.position - Camera.main.transform.position).magnitude) b = m.transform; foreach (FalconModel m in UnityEngine.Object.FindObjectsByType<FalconModel>(FindObjectsSortMode.None)) if (m.transform != b) m.gameObject.SetActive(false); Camera c = Camera.main; Vector3 p = b.position, a = b.forward, s = b.right; a.y = 0;
            Look(c, p + a * 4.2f + s * 2.4f + Vector3.up * .5f, p + s * 1.9f + Vector3.up * .3f, 40); World("banner0", 2048, 1000); Look(c, p - a * 3.6f - s * 3.4f + Vector3.up * 1.2f, p + a * 2 + s * 1.2f, 46); World("banner1", 2048, 1000);
        }
        static void Shot(string name) { World(name, W, H); Buttons(name, W, H); File.AppendAllText(Dir + "/log.txt", name + "\n"); }
        static RenderTexture Sheet(int w, int h) { RenderTexture r = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); r.antiAliasing = 4; r.Create(); return r; }
        static void Keep(RenderTexture r, string file) { RenderTexture was = RenderTexture.active; RenderTexture.active = r; Texture2D t = new Texture2D(r.width, r.height, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, r.width, r.height), 0, 0); t.Apply(); RenderTexture.active = was; File.WriteAllBytes(Dir + "/" + file + ".png", t.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(t); }
        static void World(string name, int w, int h) { Camera c = Camera.main; RenderTexture r = Sheet(w, h); int mask = c.cullingMask; c.targetTexture = r; c.Render(); c.Render(); Keep(r, name); c.targetTexture = null; c.cullingMask = mask; r.Release(); UnityEngine.Object.DestroyImmediate(r); }
        static void Layer(Transform t, int l) { t.gameObject.layer = l; foreach (Transform k in t) Layer(k, l); }
        /// The buttons twice, on black and on white: the difference tells how clear each point is.
        static void Buttons(string name, int w, int h)
        {
            RenderTexture r = Sheet(w, h); Camera c = new GameObject("StoreCamera").AddComponent<Camera>(); c.clearFlags = CameraClearFlags.SolidColor; c.cullingMask = 1 << 5; c.orthographic = true; c.nearClipPlane = .1f; c.farClipPlane = 100; c.targetTexture = r; c.transform.position = new Vector3(0, -5000, 0); UniversalAdditionalCameraData u = c.GetUniversalAdditionalCameraData(); u.renderPostProcessing = false; u.renderShadows = false;
            List<Canvas> all = new List<Canvas>(); foreach (Canvas k in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None)) if (k.isRootCanvas) { all.Add(k); Layer(k.transform, 5); k.renderMode = RenderMode.ScreenSpaceCamera; k.worldCamera = c; k.planeDistance = 10; }
            for (int i = 0; i < 3; i++) { foreach (Canvas k in all) k.GetComponent<UnityEngine.UI.CanvasScaler>().SendMessage("Handle", SendMessageOptions.DontRequireReceiver); Canvas.ForceUpdateCanvases(); c.backgroundColor = i < 2 ? Color.black : Color.white; c.Render(); if (i > 0) Keep(r, name + (i == 1 ? "_b" : "_w")); }
            foreach (Canvas k in all) { k.renderMode = RenderMode.ScreenSpaceOverlay; k.worldCamera = null; } c.targetTexture = null; UnityEngine.Object.DestroyImmediate(c.gameObject); r.Release(); UnityEngine.Object.DestroyImmediate(r);
        }
    }
}
