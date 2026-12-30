using System.IO;
using System.IO.Compression;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Namoos.EditorTools
{
    /// Exports the Xcode project and packs it as Builds/ios.zip. The workflow "Namoos iOS" of the repository builds it.
    public static class NamoosExport
    {
        const string Out = "Builds/iOS", Zip = "Builds/ios.zip", Log = "Builds/export.txt";
        static void Say(string s) { Directory.CreateDirectory("Builds"); File.AppendAllText(Log, s + "\n"); Debug.Log("Namoos: " + s); }

        static void Hear(string s, string at, LogType k) { if (k == LogType.Error || k == LogType.Exception || k == LogType.Assert) File.AppendAllText(Log, k + ": " + s + "\n" + at + "\n"); }

        [MenuItem("Namoos/6 - Xcode project for iPhone")]
        public static void Export() { Application.logMessageReceived += Hear; try { Run(); } finally { Application.logMessageReceived -= Hear; } }
        static void Run()
        {
            Directory.CreateDirectory("Builds"); File.WriteAllText(Log, ""); bool there = EditorUserBuildSettings.activeBuildTarget == BuildTarget.iOS;
            if (!there && !EditorUserBuildSettings.SwitchActiveBuildTarget(NamedBuildTarget.iOS, BuildTarget.iOS)) { Say("SWITCH FAILED: is the iOS module installed?"); return; }
            if (!there) { Say("SWITCHED, press the menu again"); return; } // the code must be compiled for the iPhone first
            NamoosSetup.Prepare(); if (Directory.Exists(Out)) Directory.Delete(Out, true); if (File.Exists(Zip)) File.Delete(Zip); Say("building");
            BuildReport r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { "Assets/Scenes/Namoos.unity" }, target = BuildTarget.iOS, targetGroup = BuildTargetGroup.iOS, locationPathName = Out });
            foreach (BuildStep s in r.steps) foreach (BuildStepMessage m in s.messages) if (m.type == LogType.Error || m.type == LogType.Exception) Say(m.content);
            if (r.summary.result != BuildResult.Succeeded) { Say("EXPORT FAILED, errors " + r.summary.totalErrors); return; }
            ZipFile.CreateFromDirectory(Out, Zip, System.IO.Compression.CompressionLevel.Optimal, false); Say("EXPORT OK, bytes " + new FileInfo(Zip).Length);
        }
#if UNITY_IOS
        /// The shop needs StoreKit. The name under the icon is Arabic. Only the usual HTTPS is used.
        [UnityEditor.Callbacks.PostProcessBuild(100)]
        public static void Finish(BuildTarget t, string path)
        {
            if (t != BuildTarget.iOS) return; string p = UnityEditor.iOS.Xcode.PBXProject.GetPBXProjectPath(path); var x = new UnityEditor.iOS.Xcode.PBXProject(); x.ReadFromFile(p); x.AddFrameworkToProject(x.GetUnityFrameworkTargetGuid(), "StoreKit.framework", false); x.WriteToFile(p);
            string f = Path.Combine(path, "Info.plist"); var d = new UnityEditor.iOS.Xcode.PlistDocument(); d.ReadFromFile(f); d.root.SetString("CFBundleDisplayName", "ناموس"); d.root.SetBoolean("ITSAppUsesNonExemptEncryption", false); d.WriteToFile(f);
        }
#endif
    }
}
