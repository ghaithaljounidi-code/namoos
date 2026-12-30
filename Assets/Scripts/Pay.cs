using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace Namoos
{
    /// coins 0 is the full version: bought once, kept for ever.
    public class Pack { public string id, name, note; public int coins; }

    /// Real purchases straight from the App Store with no other library. Prices always come from Apple.
    /// In the editor buying is a test and nothing is paid. Android waits for its own store code.
    public static class Pay
    {
        public const string Full = "namoos_full";
        public static readonly Pack[] Packs =
        {
            new Pack { id = Full, name = "النسخة الكاملة", note = "كل المقانيص مفتوحة وعدّة الناموس الذهبية وبدون إعلانات إجبارية، مرة وحدة وللأبد" },
            new Pack { id = "namoos_coins_500", name = "صرّة عملات", coins = 500, note = "تطوير لسيارتك" }, new Pack { id = "namoos_coins_2000", name = "كيس عملات", coins = 2000, note = "صقر جير أو جيب هيبة" }, new Pack { id = "namoos_coins_5000", name = "صندوق عملات", coins = 5000, note = "صقور وسيارات" }
        };
        /// Called when a purchase ends. An empty text means the player changed his mind.
        public static Action<string> Done; static bool busy; static float since; public static bool Busy { get { return busy && Time.realtimeSinceStartup - since < 60; } }
        public static void Reset() { Done = null; busy = false; }
        static Pack Find(string id) { foreach (Pack p in Packs) if (p.id == id) return p; return null; }
        static void End(string text) { busy = false; if (Done != null) Done(text); }
        /// Adds a purchase once for each store receipt, even if the store sends it again.
        public static bool Give(string id, string receipt)
        {
            Pack p = Find(id); if (p == null) return false; if (p.coins == 0) { Save.B.full = true; if (!Save.Owns("gold")) Save.B.owned += "gold,"; Save.Write(); return true; }
            string k = "paid_" + receipt; if (!string.IsNullOrEmpty(receipt)) { if (PlayerPrefs.GetInt(k, 0) == 1) return true; PlayerPrefs.SetInt(k, 1); } Save.B.coins += p.coins; Save.Write(); return true;
        }
        /// Nothing is sold where no store is connected, so Android shows no buying yet.
#if UNITY_ANDROID && !UNITY_EDITOR
        public static readonly bool Selling = false;
#else
        public static readonly bool Selling = true;
#endif
        static readonly Dictionary<string, string> prices = new Dictionary<string, string>();
        /// A message of the store: name|product|value. The purchase is closed with the store only after it is saved.
        public static void Event(string m)
        {
            string[] a = (m + "||").Split('|'); switch (a[0])
            {
                case "price": prices[a[1]] = a[2]; break;
                case "bought": if (Give(a[1], a[2])) { PlayerPrefs.Save(); Finish(a[2]); Pack p = Find(a[1]); End(p.coins == 0 ? "مبروك! النسخة الكاملة صارت إلك" : "وصلت " + p.coins + " عملة"); } break;
                case "restored": if (a[1] == Full) { Give(a[1], ""); PlayerPrefs.Save(); } break;
                case "restoredone": End(Save.B.full ? "رجعت مشترياتك" : "ما في مشتريات سابقة على هالحساب"); break;
                case "cancel": End(""); break; case "failed": End("ما تم الدفع"); break; case "wait": End("بانتظار موافقة ولي الأمر"); break; case "off": End("الشراء مغلق من إعدادات الجهاز"); break; case "notready": End("المتجر مش متاح الآن، تأكد من الإنترنت"); break;
            }
        }
#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void NMStore_Init(string csv);
        [DllImport("__Internal")] static extern void NMStore_Buy(string id);
        [DllImport("__Internal")] static extern void NMStore_Finish(string tid);
        [DllImport("__Internal")] static extern void NMStore_Restore();
        public static void Begin() { StoreLink.Make(); string[] ids = new string[Packs.Length]; for (int i = 0; i < ids.Length; i++) ids[i] = Packs[i].id; NMStore_Init(string.Join(",", ids)); }
        static void Finish(string t) { NMStore_Finish(t); }
        public static string Price(Pack p) { string v; return prices.TryGetValue(p.id, out v) ? v : "..."; }
        public static void Buy(Pack p) { if (Busy) return; busy = true; since = Time.realtimeSinceStartup; NMStore_Buy(p.id); }
        public static void Restore() { if (Busy) return; busy = true; since = Time.realtimeSinceStartup; NMStore_Restore(); }
#else
        public static void Begin() { }
        static void Finish(string t) { }
        public static string Price(Pack p) { string v; return prices.TryGetValue(p.id, out v) ? v : "تجربة"; }
        public static void Buy(Pack p) { if (!Application.isEditor) { Event("notready"); return; } Event("bought|" + p.id + "|"); }
        public static void Restore() { Event("restoredone"); }
#endif
    }
}
