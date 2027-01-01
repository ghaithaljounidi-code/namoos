using System;
using UnityEngine;
#if NAMOOS_ADS
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
#endif

namespace Namoos
{
    /// Family-safe advertisements. Every request asks for general audience content (G) and for treatment as a child, so there is no personal targeting.
    /// Never during a flight, a drive or on the first flights. The full version shows none that open by themselves.
    /// NAMOOS_ADS is switched on by the editor when Google's package is installed.
    public static class Ads
    {
        public const int Coins = 50, PerDay = 10; const float Gap = 90; static bool begun; static float last = -999; static int flights;
        // Unity and development builds use Google's public test numbers: pressing our own real advertisements can close the AdMob account.
#if UNITY_IOS && (UNITY_EDITOR || DEVELOPMENT_BUILD)
        public const string Reward = "ca-app-pub-3940256099942544/1712485313", Between = "ca-app-pub-3940256099942544/4411468910", Strip = "ca-app-pub-3940256099942544/2934735716";
#elif UNITY_EDITOR || DEVELOPMENT_BUILD || UNITY_STANDALONE
        public const string Reward = "ca-app-pub-3940256099942544/5224354917", Between = "ca-app-pub-3940256099942544/1033173712", Strip = "ca-app-pub-3940256099942544/6300978111";
#elif UNITY_IOS
        public const string Reward = "ca-app-pub-9282932024603879/1175773146", Between = "ca-app-pub-9282932024603879/1223874605", Strip = "";
#else
        public const string Reward = "ca-app-pub-9282932024603879/7048771720", Between = "ca-app-pub-9282932024603879/5735690053", Strip = "ca-app-pub-9282932024603879/8799609737";
#endif
        static string Today { get { return "ads_" + DateTime.Now.ToString("yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture); } }
        public static int LeftToday { get { return Mathf.Max(0, PerDay - PlayerPrefs.GetInt(Today, 0)); } }
        /// The player asked for free coins and watched to the end.
        public static void Free(Action<string> done) { if (LeftToday == 0) { done("خلصت إعلانات اليوم، ارجع بكرة"); return; } Watch(ok => { if (ok) { PlayerPrefs.SetInt(Today, PlayerPrefs.GetInt(Today, 0) + 1); Save.B.coins += Coins; Save.Write(); } done(ok ? "وصلتك " + Coins + " عملة" : "ما اكتمل الإعلان"); }); }
        /// After a flight, on the way out. Calls "then" at once when no advertisement is due.
        public static void Break(Action then) { flights++; if (Save.B.full || Save.B.flights < 2 || flights % 2 != 0 || Time.realtimeSinceStartup - last < Gap) { then(); return; } Interrupt(then); }
        static void Quiet(bool on) { AudioListener.pause = on; if (on) last = Time.realtimeSinceStartup; }

#if NAMOOS_ADS
        static RewardedAd reward; static InterstitialAd between; static BannerView strip;
        public static void Reset() { begun = false; reward = null; between = null; strip = null; last = -999; flights = 0; }
        public static bool Ready { get { return reward != null && reward.CanShowAd(); } }
        public static void Begin()
        {
            if (begun) return; begun = true; MobileAds.SetRequestConfiguration(new RequestConfiguration { MaxAdContentRating = MaxAdContentRating.G, AgeRestrictedTreatment = AgeRestrictedTreatment.Child });
            MobileAds.Initialize(s => Main(() => { if (s == null) { Debug.LogWarning("Namoos: advertisements did not start."); return; } LoadReward(); LoadBetween(); }));
        }
        /// A small banner at the bottom, between the two side columns of the home page only. "half" is the free width on each side of the middle,
        /// in pixels: on a screen too narrow for it nothing is shown, so it never covers a button.
        public static void Banner(bool show, float half = 0)
        {
            if (!show || Save.B.full || Strip.Length == 0 || half < 160 * MobileAds.Utils.GetDeviceScale()) { if (strip != null) strip.Hide(); return; }
            if (strip != null) { strip.Show(); return; }
            strip = new BannerView(Strip, AdSize.Banner, AdPosition.Bottom); strip.LoadAd(new AdRequest());
        }
        static void Main(Action a) { MobileAdsEventExecutor.ExecuteInUpdate(a); }
        static void LoadReward() { RewardedAd.Load(Reward, new AdRequest(), (ad, e) => Main(() => { reward = e == null ? ad : null; })); }
        static void LoadBetween() { InterstitialAd.Load(Between, new AdRequest(), (ad, e) => Main(() => { between = e == null ? ad : null; })); }
        public static void Watch(Action<bool> done)
        {
            if (!Ready) { done(false); LoadReward(); return; } bool won = false, ended = false; RewardedAd ad = reward; reward = null; Action end = () => { if (ended) return; ended = true; Quiet(false); ad.Destroy(); LoadReward(); done(won); };
            ad.OnAdFullScreenContentClosed += () => Main(end); ad.OnAdFullScreenContentFailed += e => Main(end); Quiet(true); ad.Show(r => won = true);
        }
        static void Interrupt(Action then)
        {
            if (between == null || !between.CanShowAd()) { then(); LoadBetween(); return; } bool ended = false; InterstitialAd ad = between; between = null; Action end = () => { if (ended) return; ended = true; Quiet(false); ad.Destroy(); LoadBetween(); then(); };
            ad.OnAdFullScreenContentClosed += () => Main(end); ad.OnAdFullScreenContentFailed += e => Main(end); Quiet(true); ad.Show();
        }
#else
        public static void Reset() { begun = false; last = -999; flights = 0; }
        public static bool Ready { get { return false; } }
        public static void Begin() { begun = true; }
        public static void Watch(Action<bool> done) { done(false); }
        public static void Banner(bool show, float half = 0) { }
        static void Interrupt(Action then) { then(); }
#endif
    }
}
