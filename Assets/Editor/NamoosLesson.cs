using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Namoos.EditorTools
{
    /// Plays the first minutes by itself (welcome, hunt, return, help page) and saves pictures to Shots/Lesson. The player's save is put back at the end.
    [InitializeOnLoad]
    public static class NamoosLesson
    {
        const string On = "namoos.lesson", Dir = "Shots/Lesson"; static int step; static double due, limit; static string old; const BindingFlags B = BindingFlags.NonPublic | BindingFlags.Instance;
        static NamoosLesson() { if (SessionState.GetBool(On, false)) Hook(); }
        static void Hook() { step = 0; due = 0; Application.logMessageReceived -= Log; Application.logMessageReceived += Log; EditorApplication.update -= Tick; EditorApplication.update += Tick; }
        [MenuItem("Namoos/10 - Pictures of the first lesson")]
        public static void Go() { Directory.CreateDirectory(Dir); File.WriteAllText(Dir + "/log.txt", "lesson " + DateTime.Now + "\n"); SessionState.SetBool(On, true); Hook(); EditorSceneManager.OpenScene("Assets/Scenes/Namoos.unity"); EditorApplication.EnterPlaymode(); }
        static void Note(string s) { File.AppendAllText(Dir + "/log.txt", s + "\n"); }
        static void Log(string m, string stack, LogType t) { if (t != LogType.Log) Note(t + ": " + m + "\n" + stack); }
        static void Shot(string n) { ScreenCapture.CaptureScreenshot(Dir + "/" + n + ".png"); Note(n); }
        static Roam R { get { return UnityEngine.Object.FindFirstObjectByType<Roam>(); } }
        static void Hold(Roam r, bool dive) { ((Hold)typeof(Roam).GetField("b", B).GetValue(r)).held = dive; }
        static void Wait(double s) { due = EditorApplication.timeSinceStartup + s; step++; limit = 0; }
        static void Tick()
        {
            if (!EditorApplication.isPlaying) return; Application.runInBackground = true; double now = EditorApplication.timeSinceStartup; if (now < due) return; if (limit == 0) limit = now + 25;
            try
            {
                Roam r = R; switch (step)
                {
                    case 0: PlayModeWindow.SetCustomRenderingResolution(2622, 1206, "Namoos phone"); Wait(1.5); break;
                    case 1: old = JsonUtility.ToJson(Save.B); PlayerPrefs.DeleteKey("namoos"); Save.Reset(); Save.Gift(); App.FromVillage = true; App.Where = 0; App.Go(Mode.Roam); Wait(3); break;
                    case 2: Shot("1_welcome"); Wait(.6); break;
                    case 3: foreach (Canvas c in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None)) if (c.name != "RoamHud") UnityEngine.Object.Destroy(c.gameObject); Wait(.6); break;
                    case 4: Shot("2_start"); Wait(.6); break;
                    case 5: Save.B.quest = 3; r.Press(false); Prey p = r.Close(r.Bird.p, 9999); Vector3 f = Quaternion.Euler(0, p.turn, 0) * Vector3.forward; r.Bird.p = p.p - f * 90 + Vector3.up * 6; r.Bird.yaw = p.turn; r.Bird.v = 24; Wait(.7); break;
                    case 6: Shot("3_far"); Wait(.3); break;
                    case 7: if (r.Target != null) { Vector3 d = r.Target.p - r.Bird.p; r.Bird.p = r.Target.p - d.normalized * 40; r.Bird.yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; r.Bird.pitch = 0; } Wait(.25); break;
                    case 8: Shot("4_ready"); Wait(.1); Hold(r, true); break;
                    case 9: Hold(r, true); if (r.Carried != null) { Hold(r, false); Note("caught"); Wait(.45); } else if (now > limit) { Note("NOT CAUGHT"); Wait(0); } break;
                    case 10: Shot("5_caught"); Wait(.8); break;
                    case 11: Vector3 h = r.Man; r.Bird.p = h + new Vector3(30, 12, 40); r.Press(true); Wait(.8); break;
                    case 12: Shot("6_return"); Wait(.2); break;
                    case 13: if (r.State == "Foot") { Note("back in the hand"); Wait(.8); } else if (now > limit) { Note("NOT BACK"); Wait(0); } break;
                    case 14: Shot("7_hand"); Wait(.6); break;
                    case 15: App.Go(Mode.Menu, 0, "how"); Wait(3); break;
                    case 16: Shot("8_how"); Wait(.6); break;
                    case 17: App.Go(Mode.Menu, 0, "settings"); Wait(3); break;
                    case 18: Shot("9_settings"); Wait(.6); break;
                    case 19: App.Go(Mode.Menu); Wait(3); break;
                    case 20: Shot("10_home"); Wait(.8); break;
                    case 21: string[] usd = { "9.99", "0.99", "2.99", "6.99" }; for (int i = 0; i < 4; i++) Pay.Event("price|" + Pay.Packs[i].id + "|" + usd[i] + " $"); App.Go(Mode.Menu, 0, "shop"); Wait(3); break; // the prices of the store
                    case 22: Shot("11_shop"); Wait(.8); break;
                    default: if (old != null) JsonUtility.FromJsonOverwrite(old, Save.B); Save.Write(); SessionState.SetBool(On, false); EditorApplication.update -= Tick; Application.logMessageReceived -= Log; Note("done"); EditorApplication.ExitPlaymode(); break;
                }
            }
            catch (Exception e) { Note("STEP " + step + ": " + e); step++; }
        }
    }
}
