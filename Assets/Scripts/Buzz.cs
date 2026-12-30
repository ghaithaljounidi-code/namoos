using UnityEngine;
#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace Namoos
{
    /// Short vibrations of the phone. The player can switch them off in the settings.
    public static class Buzz
    {
        /// For the checks: how many of each kind were asked for.
        public static readonly int[] Count = new int[3];
        public static void Soft() { Do(0); } public static void Light() { Do(1); } public static void Strong() { Do(2); }
        static void Do(int kind)
        {
            if (Save.B.noBuzz) return; Count[kind]++;
#if UNITY_IOS && !UNITY_EDITOR
            NMBuzz(kind);
#elif UNITY_ANDROID && !UNITY_EDITOR
            try { using (AndroidJavaClass p = new AndroidJavaClass("com.unity3d.player.UnityPlayer")) using (AndroidJavaObject a = p.GetStatic<AndroidJavaObject>("currentActivity")) using (AndroidJavaObject v = a.Call<AndroidJavaObject>("getSystemService", "vibrator")) using (AndroidJavaClass e = new AndroidJavaClass("android.os.VibrationEffect")) using (AndroidJavaObject s = e.CallStatic<AndroidJavaObject>("createOneShot", kind == 2 ? 180L : kind == 1 ? 25L : 45L, kind == 2 ? 255 : kind == 1 ? 90 : 130)) v.Call("vibrate", s); } catch (System.Exception) { }
            if (Count[kind] < 0) Handheld.Vibrate(); // never runs; it makes Unity ask for the vibration permission
#endif
        }
#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void NMBuzz(int kind);
#endif
    }
}
