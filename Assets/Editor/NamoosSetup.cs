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
        static NamoosSetup() { EditorApplication.delayCall += () => { if ((!File.Exists(Scene) || !File.Exists(MatDir + "Leaf.mat")) && !EditorApplication.isPlayingOrWillChangePlaymode) Prepare(); }; }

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

        // Real heights of the hunting grounds from the open Terrain Tiles on AWS (Mapzen, sources: SRTM, GMTED and others). About 6 km of real land for each map. Needs the internet once.
        [MenuItem("Namoos/7 - Import real ground heights")]
        public static void RealGround()
        {
            const int n = 181, zoom = 12; Directory.CreateDirectory("Assets/Resources/Ground"); int done = 0;
            foreach (Course c in Data.Grounds)
            {
                if (!c.hunt) continue; try
                {
                    double size = 1 << zoom, la = c.lat * System.Math.PI / 180, u = (c.lon + 180) / 360 * size, v = (1 - System.Math.Log(System.Math.Tan(la) + 1 / System.Math.Cos(la)) / System.Math.PI) / 2 * size; float[] h = new float[n * n]; float low = 1e9f; var tiles = new System.Collections.Generic.Dictionary<string, Texture2D>();
                    for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
                    {
                        double x = u * 256 + (i - n / 2), y = v * 256 - (j - n / 2); int tx = (int)(x / 256), ty = (int)(y / 256); string k = tx + "/" + ty; Texture2D t; if (!tiles.TryGetValue(k, out t)) { using (var web = new System.Net.WebClient()) { byte[] png = web.DownloadData("https://s3.amazonaws.com/elevation-tiles-prod/terrarium/" + zoom + "/" + k + ".png"); t = new Texture2D(2, 2, TextureFormat.RGBA32, false, true); t.LoadImage(png); tiles[k] = t; } }
                        Color32 p = t.GetPixel((int)(x - tx * 256.0), 255 - (int)(y - ty * 256.0)); float m = p.r * 256f + p.g + p.b / 256f - 32768; h[j * n + i] = m; low = Mathf.Min(low, m);
                    }
                    float top = 0; foreach (float m in h) top = Mathf.Max(top, m - low); float scale = Mathf.Min(.5f, 70 / Mathf.Max(1, top)); byte[] raw = new byte[n * n * 2]; for (int i = 0; i < h.Length; i++) { int q = Mathf.Clamp(Mathf.RoundToInt((h[i] - low) * scale * 10), 0, 65535); raw[i * 2] = (byte)(q & 255); raw[i * 2 + 1] = (byte)(q >> 8); } File.WriteAllBytes("Assets/Resources/Ground/" + c.id + ".bytes", raw); foreach (Texture2D t in tiles.Values) Object.DestroyImmediate(t); done++; Debug.Log("Namoos: " + c.id + " real relief " + Mathf.RoundToInt(top) + " m");
                }
                catch (System.Exception e) { Debug.LogWarning("Namoos: no real heights for " + c.id + " (" + e.Message + "). The game keeps its own ground."); }
            }
            AssetDatabase.Refresh(); Debug.Log("Namoos: real ground for " + done + " places.");
        }

#if UNITY_IOS
        // The shop code needs StoreKit.
        [UnityEditor.Callbacks.PostProcessBuild(100)]
        public static void AddStoreKit(BuildTarget t, string path) { if (t != BuildTarget.iOS) return; string p = UnityEditor.iOS.Xcode.PBXProject.GetPBXProjectPath(path); var x = new UnityEditor.iOS.Xcode.PBXProject(); x.ReadFromFile(p); x.AddFrameworkToProject(x.GetUnityFrameworkTargetGuid(), "StoreKit.framework", false); x.WriteToFile(p); }
#endif

        static Material Make(string name, Shader s)
        {
            Directory.CreateDirectory(MatDir); string p = MatDir + name + ".mat"; Material m = AssetDatabase.LoadAssetAtPath<Material>(p); if (m == null) { m = new Material(s); AssetDatabase.CreateAsset(m, p); } m.shader = s; EditorUtility.SetDirty(m); return m;
        }
        static void Materials()
        {
            Shader t = Shader.Find("Namoos/Real"); if (t == null || ShaderUtil.ShaderHasError(t)) { Debug.LogError("Namoos: the Real shader did not compile here."); if (t == null) return; }
            Material solid = Make("Solid", t); solid.enableInstancing = true; Make("Cut", t).SetFloat("_Cutoff", .45f); Make("Sand", t).SetFloat("_Sand", 1); Make("Sway", t).SetFloat("_Sway", 1); Make("Wall", t).SetFloat("_Wall", 1); Material leaf = Make("Leaf", t); leaf.SetFloat("_Cutoff", .42f); leaf.SetFloat("_Leaf", 1); leaf.SetFloat("_Sway", .6f); Make("Flame", Shader.Find("Namoos/Flame")); AssetDatabase.DeleteAsset(MatDir + "Toon.mat"); AssetDatabase.DeleteAsset("Assets/Shaders/NamoosToon.shader");
            Material m = Make("Glow", Shader.Find("Universal Render Pipeline/Particles/Unlit")); m.SetFloat("_Surface", 1); m.SetFloat("_Blend", 0); m.SetFloat("_Cull", 0); m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha); m.SetFloat("_SrcBlendAlpha", (float)BlendMode.One); m.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha); m.SetFloat("_ZWrite", 0); m.SetOverrideTag("RenderType", "Transparent"); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.renderQueue = (int)RenderQueue.Transparent; m.SetColor("_BaseColor", Color.white);
Sky("day", 0x2B62A6, 0x7FB0D8, 0xDCDCD2, 0xFFE7C0, 0, .45f); Sky("sunset", 0x35568C, 0xB59A9C, 0xF0B27C, 0xFFA04E, 0, .8f); Sky("night", 0x050915, 0x0E1730, 0x26304C, 0x8FA6D8, 1, .22f); Sky("winter", 0x5D86B4, 0xA9C1D6, 0xDDE2E6, 0xFFF1DA, 0, .9f); Sky("haze", 0x8E9A98, 0xC4B894, 0xDCC8A0, 0xFFE0A8, 0, .25f);
        }
        static void Sky(string n, int top, int mid, int low, int glow, float stars, float cloud) { Material m = Make("Sky_" + n, Shader.Find("Namoos/Sky")); m.SetColor("_Top", Data.Hex(top)); m.SetColor("_Mid", Data.Hex(mid)); m.SetColor("_Low", Data.Hex(low)); m.SetColor("_Glow", Data.Hex(glow)); m.SetFloat("_Stars", stars); m.SetFloat("_Cloud", cloud); }

        static void MakeScene()
        {
            Directory.CreateDirectory("Assets/Scenes"); UnityEngine.SceneManagement.Scene s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); new GameObject("Game").AddComponent<App>(); EditorSceneManager.SaveScene(s, Scene); EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(Scene, true) };
        }
        static void Quality()
        {
            foreach (string n in new[] { "Mobile", "PC" })
            {
                RenderPipelineAsset a = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>("Assets/Settings/" + n + "_RPAsset.asset"); if (a == null) continue; SerializedObject o = new SerializedObject(a); bool pc = n == "PC";
                SetF(o, "m_ShadowDistance", pc ? 130 : 55); Set(o, "m_ShadowCascadeCount", pc ? 2 : 1); SetF(o, "m_Cascade2Split", .22f); Set(o, "m_MainLightShadowmapResolution", 2048); SetB(o, "m_SoftShadowsSupported", true); Set(o, "m_MSAA", pc ? 4 : 2); SetF(o, "m_RenderScale", 1); o.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(a);
            }
        }
        static void Set(SerializedObject so, string n, int v) { SerializedProperty p = so.FindProperty(n); if (p != null) p.intValue = v; }
        static void SetF(SerializedObject so, string n, float v) { SerializedProperty p = so.FindProperty(n); if (p != null) p.floatValue = v; }
        static void SetB(SerializedObject so, string n, bool v) { SerializedProperty p = so.FindProperty(n); if (p != null) p.boolValue = v; }
        // Unity itself sends no statistics (Google's advertisements have their own rules).
        static void NoStatistics() { SerializedObject o = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]); SetB(o, "submitAnalytics", false); o.ApplyModifiedPropertiesWithoutUndo(); }
        // Glow and colours are switched on from code, so Unity must not strip them from the phone build.
        static void KeepPost()
        {
            Object g = AssetDatabase.LoadMainAssetAtPath("Assets/Settings/UniversalRenderPipelineGlobalSettings.asset"); if (g == null) return; SerializedObject o = new SerializedObject(g); SerializedProperty p = o.GetIterator(); while (p.Next(true)) if (p.name == "m_StripUnusedPostProcessingVariants" || p.name == "m_StripUnusedPostProcessingVariantsAndResources") p.boolValue = false; o.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(g);
        }
        static void Player()
        {
            PlayerSettings.companyName = "Ghaith Aljonidi"; PlayerSettings.productName = "Namoos"; PlayerSettings.bundleVersion = "0.4.0"; PlayerSettings.iOS.buildNumber = "1"; PlayerSettings.iOS.targetOSVersionString = "15.0"; PlayerSettings.iOS.sdkVersion = iOSSdkVersion.DeviceSDK; PlayerSettings.colorSpace = ColorSpace.Linear; PlayerSettings.runInBackground = false; PlayerSettings.SplashScreen.show = false; PlayerSettings.SplashScreen.showUnityLogo = false; PlayerSettings.SplashScreen.backgroundColor = new Color(.02f, .015f, .03f); NoStatistics(); KeepPost();
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, "com.ghaithaljonidi.namoos"); PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.ghaithaljonidi.namoos"); PlayerSettings.iOS.deferSystemGesturesMode = UnityEngine.iOS.SystemGestureDeferMode.All;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation; PlayerSettings.allowedAutorotateToPortrait = false; PlayerSettings.allowedAutorotateToPortraitUpsideDown = false; PlayerSettings.allowedAutorotateToLandscapeLeft = true; PlayerSettings.allowedAutorotateToLandscapeRight = true;
            SerializedObject so = new SerializedObject(GraphicsSettings.GetGraphicsSettings()); Set(so, "m_FogStripping", 1); foreach (string k in new[] { "m_FogKeepLinear", "m_FogKeepExp", "m_FogKeepExp2" }) SetB(so, k, true); so.ApplyModifiedPropertiesWithoutUndo();
            Texture2D icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Icon/icon-1024.png"); if (icon != null) PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
        }
    }
}
