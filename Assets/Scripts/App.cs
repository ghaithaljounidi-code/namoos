using UnityEngine;
using UnityEngine.SceneManagement;

namespace Namoos
{
    public enum Mode { Menu, Race, Lure }

    // Must stay in App.cs: Unity links the scene object to a script by its file name.
    /// The only object in the scene. Shows the menu, a race or the lure training.
    public class App : MonoBehaviour
    {
        public static Mode Now = Mode.Menu; public static int Course; public static string Page = "home";
        // Needed when Unity enters Play mode without reloading the scripts.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Clean() { Now = Mode.Menu; Course = 0; Page = "home"; Save.Reset(); Ui.Reset(); Kit.Reset(); Sfx.Reset(); World.Reset(); }
        void Awake()
        {
            Application.targetFrameRate = 60; Screen.sleepTimeout = SleepTimeout.NeverSleep; AudioListener.volume = Save.Mute ? 0 : 1;
            if (Now == Mode.Menu) gameObject.AddComponent<Menu>().Begin(Page); else gameObject.AddComponent<Fly>().Begin(Data.Courses[Course], Now);
        }
        public static void Go(Mode m, int course = 0, string page = "home") { Now = m; Course = course; Page = page; Time.timeScale = 1; SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); }
    }
}
