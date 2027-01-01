using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace Namoos.EditorTools
{
    /// The file for Google Play (AAB), signed with the owner's own key. The owner types the password here; it is never written to the project.
    /// The key lives next to the project, not inside it, so it never reaches GitHub. Lose it or its password and Google has to reset the upload key.
    public class NamoosPlay : EditorWindow
    {
        const string Alias = "namoos", File_ = "namoos.keystore";
        string pass = "", again = "", note = "";
        static string Folder { get { return Path.GetFullPath(Path.Combine(Application.dataPath, "../../namoos-key")); } }
        static string Key { get { return Path.Combine(Folder, File_); } }

        [MenuItem("Namoos/8 - Google Play file (AAB)")]
        static void Open()
        {
            // The Android-only code (no advertising ID) is compiled only when Unity is switched to Android.
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android) { bool ok = EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android); Debug.Log(ok ? "Namoos: switched to Android. Open this menu again when Unity finishes." : "Namoos: could not switch to Android. Is Android Build Support installed?"); return; }
            var w = GetWindow<NamoosPlay>(true, "Namoos - Google Play"); w.minSize = w.maxSize = new Vector2(460, 210);
        }

        void OnGUI()
        {
            bool made = File.Exists(Key);
            EditorGUILayout.HelpBox(made ? "Type the password of your key." : "First time: choose a password (6 characters or more).\nWrite it down and keep it. The key is saved in:\n" + Key, MessageType.Info);
            pass = EditorGUILayout.PasswordField("Password", pass);
            if (!made) again = EditorGUILayout.PasswordField("Repeat password", again);
            if (GUILayout.Button("Build Google Play file", GUILayout.Height(36)))
            {
                if (pass.Length < 6) note = "The password needs 6 characters or more.";
                else if (!made && pass != again) note = "The two passwords are not the same.";
                else if (!made && !Make(pass)) note = "The key was not made. See the Console.";
                else { string p = pass; pass = again = ""; Close(); EditorApplication.delayCall += () => Build(p); }
            }
            if (note.Length > 0) EditorGUILayout.HelpBox(note, MessageType.Warning);
        }

        // Java's own keytool, which comes with Unity. The password goes through the environment, not the command line.
        static bool Make(string pass)
        {
            Directory.CreateDirectory(Folder);
            string tool = Path.Combine(EditorApplication.applicationContentsPath, "PlaybackEngines/AndroidPlayer/OpenJDK/bin/keytool" + (Application.platform == RuntimePlatform.WindowsEditor ? ".exe" : ""));
            var s = new ProcessStartInfo(tool, "-genkeypair -keystore \"" + Key + "\" -alias " + Alias + " -keyalg RSA -keysize 2048 -validity 10000 -dname \"CN=Ghaith Aljonidi, C=QA\" -storepass:env NMKEY -keypass:env NMKEY") { UseShellExecute = false, CreateNoWindow = true, RedirectStandardError = true };
            s.EnvironmentVariables["NMKEY"] = pass;
            try { using (var p = Process.Start(s)) { string err = p.StandardError.ReadToEnd(); p.WaitForExit(); if (p.ExitCode != 0) Debug.LogError("Namoos: " + err); return p.ExitCode == 0; } }
            catch (System.Exception e) { Debug.LogError("Namoos: " + e.Message); return false; }
        }

        static void Build(string pass)
        {
            Directory.CreateDirectory("Builds");
            PlayerSettings.Android.useCustomKeystore = true; PlayerSettings.Android.keystoreName = Key; PlayerSettings.Android.keystorePass = pass; PlayerSettings.Android.keyaliasName = Alias; PlayerSettings.Android.keyaliasPass = pass;
            EditorUserBuildSettings.buildAppBundle = true; EditorUserBuildSettings.exportAsGoogleAndroidProject = false;
            var r = BuildPipeline.BuildPlayer(new[] { "Assets/Scenes/Namoos.unity" }, "Builds/Namoos.aab", BuildTarget.Android, BuildOptions.None);
            PlayerSettings.Android.keystorePass = ""; PlayerSettings.Android.keyaliasPass = "";
            Debug.Log("Namoos: AAB " + r.summary.result + ", errors " + r.summary.totalErrors);
        }
    }
}
