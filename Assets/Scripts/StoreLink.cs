using UnityEngine;

namespace Namoos
{
    /// Receives the messages of the App Store code (Plugins/iOS/NMStore.mm). Lives through scene changes, so a late purchase still arrives.
    public class StoreLink : MonoBehaviour
    {
        static StoreLink one;
        public static void Make() { if (one != null) return; GameObject g = new GameObject("NamoosStore"); DontDestroyOnLoad(g); one = g.AddComponent<StoreLink>(); }
        public void OnStoreEvent(string m) { Pay.Event(m); }
    }
}
