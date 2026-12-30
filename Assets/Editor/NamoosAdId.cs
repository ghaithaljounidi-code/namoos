#if UNITY_ANDROID
using System.IO;
using System.Xml;
using UnityEditor.Android;

namespace Namoos.EditorTools
{
    /// Takes the advertising ID permission out of the Android game: our advertisements are never personal, so the game must not be able to read it.
    public class NamoosAdId : IPostGenerateGradleAndroidProject
    {
        const string A = "http://schemas.android.com/apk/res/android", T = "http://schemas.android.com/tools"; public int callbackOrder { get { return 100; } }
        public void OnPostGenerateGradleAndroidProject(string path)
        {
            string f = Path.Combine(path, "src/main/AndroidManifest.xml"); XmlDocument d = new XmlDocument(); d.Load(f); XmlElement m = d.DocumentElement; m.SetAttribute("xmlns:tools", T);
            foreach (string n in new[] { "com.google.android.gms.permission.AD_ID", "android.permission.ACCESS_ADSERVICES_AD_ID" }) { XmlElement p = d.CreateElement("uses-permission"); p.SetAttribute("name", A, n); p.SetAttribute("node", T, "remove"); m.AppendChild(p); } d.Save(f);
        }
    }
}
#endif
