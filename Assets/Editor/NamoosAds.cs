using System;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace Namoos.EditorTools
{
    /// Switches the advertisement code on when Google's package is there, and writes the app numbers into its settings.
    [InitializeOnLoad]
    public static class NamoosAds
    {
        const string Flag = "NAMOOS_ADS", Android = "ca-app-pub-3940256099942544~3347511713", Ios = "ca-app-pub-3940256099942544~1458002511";
        static NamoosAds() { EditorApplication.delayCall += Check; }
        static Type Find(string n) { return AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType(n)).FirstOrDefault(t => t != null); }
        static void Check()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return; bool there = Find("GoogleMobileAds.Api.MobileAds") != null;
            foreach (NamedBuildTarget t in new[] { NamedBuildTarget.Standalone, NamedBuildTarget.Android, NamedBuildTarget.iOS }) { var l = PlayerSettings.GetScriptingDefineSymbols(t).Split(';').Where(x => x != "").ToList(); if (l.Contains(Flag) == there) continue; if (there) l.Add(Flag); else l.Remove(Flag); PlayerSettings.SetScriptingDefineSymbols(t, string.Join(";", l)); }
            if (!there) return; Type s = Find("GoogleMobileAds.Editor.GoogleMobileAdsSettings"); BindingFlags all = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic; MethodInfo load = s == null ? null : s.GetMethod("LoadInstance", all); PropertyInfo a = s == null ? null : s.GetProperty("GoogleMobileAdsAndroidAppId", all), i = s == null ? null : s.GetProperty("GoogleMobileAdsIOSAppId", all);
            if (load == null || a == null || i == null) { Debug.LogWarning("Namoos: write the AdMob app numbers by hand in Assets > Google Mobile Ads > Settings."); return; }
            UnityEngine.Object o = (UnityEngine.Object)load.Invoke(null, null); if (o == null || (string)a.GetValue(o) == Android && (string)i.GetValue(o) == Ios) return; a.SetValue(o, Android); i.SetValue(o, Ios); EditorUtility.SetDirty(o); AssetDatabase.SaveAssets(); Debug.Log("Namoos: AdMob test numbers are set.");
        }
    }
}
