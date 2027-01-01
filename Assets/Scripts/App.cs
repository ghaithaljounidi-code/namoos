using UnityEngine;
using UnityEngine.SceneManagement;

namespace Namoos
{
    public enum Mode { Menu, Race, Lure, Roam }

    // Must stay in App.cs: Unity links the scene object to a script by its file name.
    /// The only object in the scene. Shows the menu, a race or the lure training.
    public class App : MonoBehaviour
    {
        /// The privacy page of the game; the stores ask for a link inside the game too.
        public const string Privacy = "https://namoos-support.digtialsolutionqa.cloud/privacy.html";
        public static Mode Now = Mode.Menu; public static int Course; public static string Page = "home";
        /// The player came to a page from the village, so "back" returns there.
        public static bool FromVillage; /// Place in Data.Grounds where the player walks; 0 is the village.
        public static int Where;
        // Needed when Unity enters Play mode without reloading the scripts.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Clean() { Now = Mode.Menu; Course = 0; Page = "home"; FromVillage = false; Where = 0; Roam.Forget(); Save.Reset(); Ui.Reset(); Pay.Reset(); Ads.Reset(); Kit.Reset(); Real.Reset(); Splash.Seen = false; Sfx.Reset(); World.Reset(); }
        void Awake()
        {
            Application.targetFrameRate = 60; Pay.Begin(); Ads.Begin(); Screen.sleepTimeout = SleepTimeout.NeverSleep; AudioListener.volume = Save.Mute ? 0 : 1;
            if (Now == Mode.Menu && !Splash.Seen) gameObject.AddComponent<Splash>().Begin(); else if (Now == Mode.Menu) gameObject.AddComponent<Menu>().Begin(Page); else if (Now == Mode.Roam) gameObject.AddComponent<Roam>().Begin(); else gameObject.AddComponent<Fly>().Begin(Data.Courses[Course], Now);
        }
        public static void Go(Mode m, int course = 0, string page = "home") { Ads.Banner(false); Now = m; Course = course; Page = page; Time.timeScale = 1; SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); }
    }
}
