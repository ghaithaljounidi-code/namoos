using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Namoos.EditorTools
{
    [InitializeOnLoad]
    public static class NamoosSetup
    {
        const string Scene = "Assets/Scenes/Namoos.unity", MatDir = "Assets/Resources/Mats/";

        // First opening: prepares everything alone.
        static NamoosSetup() { EditorApplication.delayCall += () => { if (!File.Exists(Scene) && !EditorApplication.isPlayingOrWillChangePlaymode) Prepare(); }; }

        [MenuItem("Namoos/1 - Prepare project")]
        public static void Prepare() { Materials(); Quality(); MakeScene(); Player(); AssetDatabase.SaveAssets(); Debug.Log("Namoos: ready. Menu Namoos > 2 - Play."); }
        [MenuItem("Namoos/2 - Play")]
        public static void Play() { if (!File.Exists(Scene)) Prepare(); EditorSceneManager.OpenScene(Scene); EditorApplication.EnterPlaymode(); }
        [MenuItem("Namoos/3 - Test coins (+5000) and open all")]
        public static void Test() { Save.Reset(); Save.B.coins += 5000; Save.B.open = Data.Courses.Length; foreach (Falcon f in Save.B.falcons) f.xp = Mathf.Max(f.xp, 400); Save.Write(); Debug.Log("Namoos: 5000 coins, all races open, falcons grown."); }
        [MenuItem("Namoos/4 - Reset progress")]
        public static void Clear() { PlayerPrefs.DeleteAll(); PlayerPrefs.Save(); Save.Reset(); Debug.Log("Namoos: progress cleared."); }
        // A file to install on Android phones by hand. No store, debug signature.
        [MenuItem("Namoos/5 - Android APK file")]
        public static void Apk()
        {
            if (!File.Exists(Scene)) Prepare(); Directory.CreateDirectory("Builds"); EditorUserBuildSettings.buildAppBundle = false; EditorUserBuildSettings.exportAsGoogleAndroidProject = false;
            var r = BuildPipeline.BuildPlayer(new[] { Scene }, "Builds/Namoos.apk", BuildTarget.Android, BuildOptions.None); Debug.Log("Namoos: APK " + r.summary.result + ", errors " + r.summary.totalErrors);
        }
        // Open the result on the Mac with Xcode.
        [MenuItem("Namoos/6 - Xcode project for iPhone")]
        public static void Xcode() { if (!File.Exists(Scene)) Prepare(); Directory.CreateDirectory("Builds"); var r = BuildPipeline.BuildPlayer(new[] { Scene }, "Builds/Namoos-iOS", BuildTarget.iOS, BuildOptions.None); Debug.Log("Namoos: Xcode project " + r.summary.result + ", errors " + r.summary.totalErrors); }

        static Material Make(string name, Shader s)
        {
            Directory.CreateDirectory(MatDir); string p = MatDir + name + ".mat"; Material m = AssetDatabase.LoadAssetAtPath<Material>(p); if (m == null) { m = new Material(s); AssetDatabase.CreateAsset(m, p); } m.shader = s; EditorUtility.SetDirty(m); return m;
        }
        static void Materials()
        {
            // if our own shader ever fails in a new Unity version, the game still shows its colours with a ready Unity shader
            Shader t = Shader.Find("Namoos/Toon"); if (t == null || ShaderUtil.ShaderHasError(t)) { Debug.LogWarning("Namoos: the cartoon shader did not compile here, using Unity's simple one."); t = Shader.Find("Universal Render Pipeline/Particles/Simple Lit"); } Material toon = Make("Toon", t); toon.enableInstancing = true;
            Material m = Make("Glow", Shader.Find("Universal Render Pipeline/Particles/Unlit")); m.SetFloat("_Surface", 1); m.SetFloat("_Blend", 0); m.SetFloat("_Cull", 0); m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha); m.SetFloat("_SrcBlendAlpha", (float)BlendMode.One); m.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha); m.SetFloat("_ZWrite", 0); m.SetOverrideTag("RenderType", "Transparent"); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.renderQueue = (int)RenderQueue.Transparent; m.SetColor("_BaseColor", Color.white);
            Sky("day", 0x3E9BDC, 0x9AD2EE, 0xF6E7C8, 0xFFE9B0, 0); Sky("sunset", 0x4A5FA8, 0xE08F8A, 0xFFC27E, 0xFFB054, 0); Sky("night", 0x0B1236, 0x27336E, 0x4A5A9A, 0x8FB2FF, 1);
        }
        static void Sky(string n, int top, int mid, int low, int glow, float stars) { Material m = Make("Sky_" + n, Shader.Find("Namoos/Sky")); m.SetColor("_Top", Data.Hex(top)); m.SetColor("_Mid", Data.Hex(mid)); m.SetColor("_Low", Data.Hex(low)); m.SetColor("_Glow", Data.Hex(glow)); m.SetFloat("_Stars", stars); }

        static void MakeScene()
        {
            Directory.CreateDirectory("Assets/Scenes"); UnityEngine.SceneManagement.Scene s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); new GameObject("Game").AddComponent<App>(); EditorSceneManager.SaveScene(s, Scene); EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(Scene, true) };
        }
        static void Quality()
        {
            foreach (string n in new[] { "Mobile", "PC" })
            {
                RenderPipelineAsset a = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>("Assets/Settings/" + n + "_RPAsset.asset"); if (a == null) continue; SerializedObject o = new SerializedObject(a); bool pc = n == "PC";
                SetF(o, "m_ShadowDistance", pc ? 130 : 90); Set(o, "m_ShadowCascadeCount", 2); SetF(o, "m_Cascade2Split", .22f); Set(o, "m_MainLightShadowmapResolution", 2048); SetB(o, "m_SoftShadowsSupported", true); Set(o, "m_MSAA", pc ? 4 : 2); SetF(o, "m_RenderScale", 1); o.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(a);
            }
        }
        static void Set(SerializedObject so, string n, int v) { SerializedProperty p = so.FindProperty(n); if (p != null) p.intValue = v; }
        static void SetF(SerializedObject so, string n, float v) { SerializedProperty p = so.FindProperty(n); if (p != null) p.floatValue = v; }
        static void SetB(SerializedObject so, string n, bool v) { SerializedProperty p = so.FindProperty(n); if (p != null) p.boolValue = v; }
        // The game sends no statistics.
        static void NoStatistics() { SerializedObject o = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]); SetB(o, "submitAnalytics", false); o.ApplyModifiedPropertiesWithoutUndo(); }
        // Glow and colours are switched on from code, so Unity must not strip them from the phone build.
        static void KeepPost()
        {
            Object g = AssetDatabase.LoadMainAssetAtPath("Assets/Settings/UniversalRenderPipelineGlobalSettings.asset"); if (g == null) return; SerializedObject o = new SerializedObject(g); SerializedProperty p = o.GetIterator(); while (p.Next(true)) if (p.name == "m_StripUnusedPostProcessingVariants" || p.name == "m_StripUnusedPostProcessingVariantsAndResources") p.boolValue = false; o.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(g);
        }
        static void Player()
        {
            PlayerSettings.companyName = "Ghaith Aljonidi"; PlayerSettings.productName = "Namoos"; PlayerSettings.bundleVersion = "0.1.0"; PlayerSettings.iOS.buildNumber = "1"; PlayerSettings.iOS.targetOSVersionString = "15.0"; PlayerSettings.iOS.sdkVersion = iOSSdkVersion.DeviceSDK; PlayerSettings.colorSpace = ColorSpace.Linear; PlayerSettings.runInBackground = false; NoStatistics(); KeepPost();
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, "com.ghaithaljonidi.namoos"); PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.ghaithaljonidi.namoos"); PlayerSettings.iOS.deferSystemGesturesMode = UnityEngine.iOS.SystemGestureDeferMode.All;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation; PlayerSettings.allowedAutorotateToPortrait = false; PlayerSettings.allowedAutorotateToPortraitUpsideDown = false; PlayerSettings.allowedAutorotateToLandscapeLeft = true; PlayerSettings.allowedAutorotateToLandscapeRight = true;
            SerializedObject so = new SerializedObject(GraphicsSettings.GetGraphicsSettings()); Set(so, "m_FogStripping", 1); foreach (string k in new[] { "m_FogKeepLinear", "m_FogKeepExp", "m_FogKeepExp2" }) SetB(so, k, true); so.ApplyModifiedPropertiesWithoutUndo();
            Texture2D icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Icon/icon-1024.png"); if (icon != null) PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
        }
    }
}
