using System;
using UnityEngine;
using UnityEngine.UI;

namespace Namoos
{
    /// The camp: the chosen falcon on its perch, and all the pages around it.
    public class Menu : MonoBehaviour
    {
        static readonly Vector2 Mid = new Vector2(.5f, .5f), Top = new Vector2(.5f, 1), TL = new Vector2(0, 1), TR = Vector2.one, BL = Vector2.zero, BR = new Vector2(1, 0), ML = new Vector2(0, .5f), MR = new Vector2(1, .5f);
        World W; Camera cam; Transform ui, spot; FalconModel bird; GameObject perch; CarModel car; Transform stand; Ride shown; ManModel model; bool looks; int spot3 = -1; float spinCar; string page; int at, mom, dad; bool girl = true, sure; float time; System.Random rnd = new System.Random(); Vector4 m;
        public string Page { get { return page; } }

        public void Begin(string p)
        {
            W = new World(Data.Courses[0]); cam = Look.Apply(transform, "sunset"); W.Draw(transform); foreach (Gate g in W.Gates) g.go.SetActive(false); Sfx.Begin(gameObject, false);
            spot = new GameObject("Spot").transform; spot.SetParent(transform, false); spot.localPosition = new Vector3(1.5f, W.Sand(1.5f, -8), -8); Props.Man(1, true, transform, 3.1f, W.Sand(3, -6.6f), -6.4f, 196, 1.12f);
            stand = new GameObject("Stand").transform; stand.SetParent(transform, false); stand.localPosition = new Vector3(20, W.Sand(20, -10), -10); shown = Data.RideOf(Save.B.ride);
            m = Ui.Safe + new Vector4(56, 44, 56, 36); mom = Next(true, -1, 1); dad = Next(false, -1, 1); int gift = Save.Gift(); Go(p); if (gift > 0) Say("هدية اليوم", gift + " عملة هدية لك"); View(1);
        }
        void Go(string p)
        {
            page = p; sure = false; if (ui != null) { ui.gameObject.SetActive(false); Destroy(ui.gameObject); } ui = Ui.Screen("Menu"); at = Mathf.Clamp(at, 0, Save.B.falcons.Count - 1); if (p == "falcons") at = Save.B.current;
            switch (p) { case "races": Races(); break; case "falcons": Falcons(); break; case "breed": Mating(); break; case "market": Market(); break; case "gear": Gears(); break; case "garage": Garage(); break; case "hunt": Hunt(); break; case "dress": Dress(); break; case "shop": Shop(); break; case "settings": Settings(); break; case "how": How(); break; default: Home(); break; } Perched();
            // the home page keeps 560 units for the falcon card on the left and 556 for the buttons on the right
            Ads.Banner(p == "home", (Mathf.Min(Ui.Wide / 2 - (m.x + 576), Ui.Wide / 2 - (m.z + 572))) * Screen.height / 1080f);
        }
        Falcon Shown { get { return page == "falcons" ? Save.B.falcons[at] : Save.Mine; } }
        void Perched()
        {
            if (bird != null) Destroy(bird.gameObject); if (perch != null) Destroy(perch); if (car != null) { Destroy(car.gameObject); car = null; } if (model != null) { Destroy(model.gameObject); model = null; } if (page == "dress") { model = ManModel.Make(stand, Save.B.robe, Save.B.cloth, 1.15f, Save.B.wrap, !Save.B.noAgal, Save.B.face); model.transform.localRotation = Quaternion.Euler(0, 200, 0); } if (page == "garage") car = CarModel.Make(shown, Save.TuneOf(shown.id), stand); Gear g = Data.GearOf(Save.B.gear); perch = Kit.Put(Props.Perch(g), "Perch", spot); Transform hold = new GameObject("Seat").transform; hold.SetParent(perch.transform, false); hold.localPosition = new Vector3(0, 1.16f + FalconModel.SitHeight, 0); hold.localRotation = Quaternion.Euler(0, 198, 0); bird = FalconModel.Make(Shown, g, hold, 1); bird.Sit(time, page == "gear");
        }
        void View(float k)
        {
            if (page == "dress") { Vector3 c = stand.localPosition + new Vector3(0, 1.62f, 0), o = c + new Vector3(-.35f, .10f, -2.9f); cam.transform.position = Vector3.Lerp(cam.transform.position, o, k); cam.transform.rotation = Quaternion.Slerp(cam.transform.rotation, Quaternion.LookRotation(c + new Vector3(.62f, -.16f, 0) - o), k); cam.fieldOfView = 46; return; }
            if (page == "garage") { Vector3 c = stand.localPosition + new Vector3(0, 1.1f, 0), o = c + new Vector3(-1.2f, 1.5f, -8.2f); cam.transform.position = Vector3.Lerp(cam.transform.position, o, k); cam.transform.rotation = Quaternion.Slerp(cam.transform.rotation, Quaternion.LookRotation(c + new Vector3(1.5f, -.25f, 0) - o), k); cam.fieldOfView = 46; return; }
            // the falcon stands in the free part of the screen of each page
            bool near = page == "falcons" || page == "gear"; Vector3 a = spot.localPosition + new Vector3(0, near ? 1.72f : 1.60f, 0), from = a + new Vector3(near ? -.7f : -1.0f, .22f, near ? -2.7f : -4.1f) + new Vector3(Mathf.Sin(time * .3f) * .12f, 0, 0); Quaternion q = Quaternion.LookRotation(a + new Vector3(near ? .72f : .10f, near ? -.10f : .12f, 0) - from); cam.transform.position = Vector3.Lerp(cam.transform.position, from, k); cam.transform.rotation = Quaternion.Slerp(cam.transform.rotation, q, k); cam.fieldOfView = 46;
        }
        void Update() { time += Time.deltaTime; if (bird != null) bird.Sit(time, page == "gear"); if (model != null) { model.Walk(0, Time.deltaTime); model.transform.localRotation = Quaternion.Euler(0, 200 + Mathf.Sin(time * .7f) * 38, 0); } if (car != null) { spinCar += Time.deltaTime * 16; car.transform.localRotation = Quaternion.Euler(0, 205 + Mathf.Sin(spinCar * .05f) * 40, 0); } View(1 - Mathf.Exp(-Time.deltaTime * 4)); W.Move(time); if (Input.GetKeyDown(KeyCode.Escape) && page != "home") Leave(); }

        // ---- shared parts --------------------------------------------------------------------------------------------
        void Coins() { if (Pay.Selling && page != "shop") Ui.Btn(ui, TL, new Vector2(m.x + 304, -m.w), new Vector2(150, 92), "شراء", 46, Ui.Gold, Ui.Ink, () => Go("shop")); Image k = Ui.Panel("Coins", ui, TL, new Vector2(m.x, -m.w), new Vector2(290, 92), Ui.Night); k.raycastTarget = false; Ui.Pic(Ui.Box("Coin", k.transform, ML, new Vector2(22, 0), new Vector2(54, 54)), Ui.Disc, Ui.Gold, false); Ui.Pic(Ui.Box("CoinIn", k.transform, ML, new Vector2(29, 0), new Vector2(40, 40)), Ui.RingArt, new Color(1, .95f, .7f), false); Ui.Label(k.transform, ML, new Vector2(92, 0), new Vector2(190, 86), 54, Ui.Num(Save.B.coins), Ui.Sand, TextAnchor.MiddleLeft); }
        void Head(string t) { Coins(); Ui.Label(ui, Top, new Vector2(0, -m.w + 8), new Vector2(900, 110), 92, t, Ui.Cream, TextAnchor.MiddleCenter, true); Ui.Btn(ui, TR, new Vector2(-m.z, -m.w), new Vector2(230, 92), "رجوع", 50, Ui.Night, Color.white, Leave); }
        void Leave() { if (App.FromVillage) App.Go(Mode.Roam); else Go("home"); }
        void Say(string title, string text, Action after = null) { Transform root; Transform b = Ui.Dialog(title, 330, out root); Ui.Label(b, Mid, new Vector2(0, 20), new Vector2(1100, 170), 58, text, Color.white); Ui.Btn(b, new Vector2(.5f, 0), new Vector2(0, 36), new Vector2(420, 112), "تمام", 60, Ui.Gold, Ui.Ink, () => { Destroy(root.gameObject); if (after != null) after(); }); }
        static string Sex(bool f) { return f ? "أنثى" : "ذكر"; }

        void Home()
        {
            Coins(); Ui.Label(ui, Top, new Vector2(0, -m.w + 26), new Vector2(900, 220), 210, "ناموس", new Color(1, .84f, .38f), TextAnchor.MiddleCenter, true); Ui.Btn(ui, TR, new Vector2(-m.z, -m.w), new Vector2(250, 92), "الإعدادات", 46, Ui.Night, Color.white, () => Go("settings")); Ui.Btn(ui, TR, new Vector2(-m.z - 268, -m.w), new Vector2(250, 92), "كيف ألعب", 46, Ui.Maroon, Color.white, () => Go("how"));
            Falcon f = Save.Mine; Image c = Ui.Panel("Card", ui, BL, new Vector2(m.x, m.y), new Vector2(560, 520), Ui.Night); c.raycastTarget = false; Card(c.transform, f, 560);
            float w = 268, y = m.y; Vector2 wide = new Vector2(w * 2 + 20, 104);
            for (int i = 0; i < 6; i++) { string g = new[] { "falcons", "breed", "market", "gear", "garage", "dress" }[i]; Ui.Btn(ui, BR, new Vector2(-m.z - i % 2 * (w + 20), y + 236 - i / 2 * 118), new Vector2(w, 104), new[] { "صقوري", "التهجين", "السوق", "العدّة", "الكراج", "لبسي" }[i], 54, Ui.Night, Color.white, () => Go(g)); }
            Ui.Btn(ui, BR, new Vector2(-m.z, y + 354), new Vector2(w, 110), "سباق", 60, Ui.Maroon, Color.white, () => Go("races")); Ui.Btn(ui, BR, new Vector2(-m.z - w - 20, y + 354), new Vector2(w, 110), "تلواح", 60, Ui.Maroon, Color.white, () => App.Go(Mode.Lure, 0)); Ui.Btn(ui, BR, new Vector2(-m.z, y + 478), wide, "المقانيص", 60, new Color(.12f, .45f, .50f), Color.white, () => Go("hunt")); Ui.Btn(ui, BR, new Vector2(-m.z, y + 596), new Vector2(w * 2 + 20, 150), "ادخل الديرة", 84, Ui.Gold, Ui.Ink, () => { App.FromVillage = true; App.Where = 0; App.Go(Mode.Roam); });
            if (Save.B.hasEgg) { Image e = Ui.Panel("Egg", ui, BR, new Vector2(-m.z, y + 760), new Vector2(w * 2 + 20, 66), Ui.Night); e.raycastTarget = false; Ui.Label(e.transform, Mid, Vector2.zero, new Vector2(540, 66), 40, Save.B.eggLeft > 0 ? "البيضة تفقس بعد " + Save.B.eggLeft + " طلعات" : "البيضة جاهزة تفقس!", Ui.Sand); }
        }
        void Power(Transform p, Ride r, Tune t, bool own)
        {
            string[] n = { "المكينة", "التواير", "المساعدات" }, bar = { "القوة", "السيطرة", "الثبات" }; float[] v = { r.power + t.engine * 11, r.grip + t.tyres * 11, r.springs + t.springs * 11 }; Color[] k = { Ui.Clay, Ui.Gold, new Color(.30f, .66f, .72f) }; for (int i = 0; i < 3; i++) { int q = i, l = Save.Level(t, i); float y = -262 - i * 126; Ui.Bar(p, Top, new Vector2(0, y), 690, bar[i], Mathf.Min(100, v[i]), k[i]); bool top = l > 2, can = own && !top && Save.B.coins >= Data.TuneCost[l]; Ui.Medals(p, TL, new Vector2(120, y - 66), l, 38); Ui.Btn(p, TR, new Vector2(-34, y - 58), new Vector2(430, 60), top ? n[i] + " كاملة" : "طوّر " + n[i] + "  " + Data.TuneCost[l], 34, can ? Ui.Gold : Ui.Faint, can ? Ui.Ink : Color.white, () => { if (!own) Say("السيارة مش إلك", "اشتريها أول"); else if (!top && !Save.Upgrade(r.id, q)) Say("العملات ما بتكفي", "العب سباق أو مقناص واجمع أكثر"); else Go("garage"); }); }
        }
        /// Everything that only changes how the car looks is free.
        void Looks(Transform p, Tune t)
        {
            bool suv = shown.shape == 1; string[] n = { "الرفعة", "الجنوط", "الخطوط", "الصدّام", suv ? "الشبك فوق" : "الحوض" }; string[][] o = { new[] { "أصلي", "شوي", "وسط", "عالي" }, new[] { "حديد", "أسود", "ذهبي", "أبيض أحمر" }, new[] { "بدون", "سدو", "خطين", "سهام", "كثبان" }, new[] { "دعامية", "عادي", "ونش" }, suv ? new[] { "إستبنة", "عفش", "عفش" } : new[] { "مكشوف", "رول بار", "شبك عالي" } }; int[] v = { t.lift, t.rims, t.stripe, t.front, t.rack };
            for (int i = 0; i < 5; i++) { int q = i, c = suv && i == 4 ? 2 : o[i].Length; Ui.Btn(p, TR, new Vector2(-34 - i % 2 * 350, -250 - i / 2 * 80), new Vector2(340, 70), n[i] + ": " + o[i][Mathf.Clamp(v[i], 0, o[i].Length - 1)], 34, Ui.Faint, Color.white, () => { int x = (Mathf.Clamp(v[q], 0, c - 1) + 1) % c; if (q == 0) t.lift = x; else if (q == 1) t.rims = x; else if (q == 2) t.stripe = x; else if (q == 3) t.front = x; else t.rack = x; Save.Write(); Go("garage"); }); }
            string[] e = { "كشافات", "سنوركل", "مواسير" }; bool[] on = { !t.noLights, t.snorkel, t.pipes }; Ui.Btn(p, TR, new Vector2(-384, -410), new Vector2(340, 70), (on[0] ? "شيل " : "ركّب ") + e[0], 34, on[0] ? Ui.Green : Ui.Faint, Color.white, () => { t.noLights = !t.noLights; Save.Write(); Go("garage"); }); for (int i = 1; i < 3; i++) { int q = i; Ui.Btn(p, TR, new Vector2(-34 - (i - 1) * 350, -490), new Vector2(340, 70), (on[i] ? "شيل " : "ركّب ") + e[i], 34, on[i] ? Ui.Green : Ui.Faint, Color.white, () => { if (q == 1) t.snorkel = !t.snorkel; else t.pipes = !t.pipes; Save.Write(); Go("garage"); }); }
            Swatches(p, "اللون", -572, t.color, false, q => { t.color = q; Save.Write(); Go("garage"); }); Swatches(p, "السقف", -634, t.roof, true, q => { t.roof = q; Save.Write(); Go("garage"); });
        }
        void Swatches(Transform p, string name, float y, int now, bool none, Action<int> pick)
        {
            Ui.Label(p, TR, new Vector2(-34, y), new Vector2(110, 52), 34, name, Ui.Cream, TextAnchor.MiddleRight); int n = Data.Paints.Length + (none ? 1 : 0); for (int i = 0; i < n; i++) { int q = none ? i - 1 : i; Button b = Ui.Btn(p, TR, new Vector2(-150 - i * 44, y), new Vector2(40, 52), q < 0 ? "×" : "", 34, q < 0 ? Ui.Faint : Data.Paints[q], Color.white, () => pick(q)); if (q == now) Ui.Pic(Ui.Box("Pick", b.transform, Mid, Vector2.zero, new Vector2(20, 20)), Ui.Disc, q == 8 ? Ui.Maroon : Ui.Gold, false); }
        }
        void Garage()
        {
            Head("الكراج"); Ride r = shown; Tune t = Save.TuneOf(r.id); bool own = Save.HasRide(r.id); Image c = Ui.Panel("Card", ui, MR, new Vector2(-m.z, -50), new Vector2(760, 820), Ui.Night); c.raycastTarget = false; Transform p = c.transform; Ui.Label(p, TR, new Vector2(-34, -14), new Vector2(690, 90), 76, r.name, Ui.Sand, TextAnchor.MiddleRight); Ui.Label(p, TR, new Vector2(-34, -100), new Vector2(690, 54), 38, r.hint, Ui.Cream, TextAnchor.MiddleRight); Ui.Label(p, TL, new Vector2(34, -24), new Vector2(300, 80), 44, Mathf.RoundToInt(CarSim.Kmh(r, t)) + " كم/س", new Color(1, .74f, .36f), TextAnchor.MiddleLeft);
            for (int i = 0; i < 2; i++) { bool l = i == 1; Ui.Btn(p, TR, new Vector2(-34 - i * 350, -160), new Vector2(340, 74), l ? "الشكل" : "الأداء", 42, looks == l ? Ui.Clay : Ui.Faint, Color.white, () => { looks = l; Go("garage"); }); }
            if (looks) Looks(p, t); else Power(p, r, t, own);
            bool on = Save.B.ride == r.id; Ui.Btn(p, new Vector2(.5f, 0), new Vector2(0, 22), new Vector2(690, 96), on ? "سيارتك الحالية" : own ? "اختارها" : "اشتري " + Ui.Num(r.price), 54, on ? Ui.Green : own || Save.B.coins >= r.price ? Ui.Gold : Ui.Faint, on || !own && Save.B.coins < r.price ? Color.white : Ui.Ink, () => { if (Save.TakeRide(r)) Go("garage"); else Say("العملات ما بتكفي", "العب سباق أو مقناص واجمع أكثر"); });
            for (int i = 0; i < Data.Rides.Length; i++) { Ride x = Data.Rides[i]; Ui.Btn(ui, BL, new Vector2(m.x + i * 262, m.y), new Vector2(246, 104), x.name, 52, x == r ? Ui.Gold : Ui.Night, x == r ? Ui.Ink : Color.white, () => { shown = x; Go("garage"); }); }
        }
        void Card(Transform p, Falcon f, float w)
        {
            Ui.Label(p, TR, new Vector2(-34, -18), new Vector2(w - 60, 92), 80, f.name, Ui.Sand, TextAnchor.MiddleRight); Ui.Label(p, TR, new Vector2(-34, -108), new Vector2(w - 60, 56), 42, Data.KindName(f.kind) + "  " + Sex(f.female) + "  " + Data.Colors[f.Look], Ui.Cream, TextAnchor.MiddleRight); Ui.Label(p, TR, new Vector2(-34, -164), new Vector2(w - 60, 56), 42, f.Age + "  مستوى " + f.Level, new Color(1, .74f, .36f), TextAnchor.MiddleRight);
            Color[] c = { Ui.Clay, Ui.Gold, new Color(.30f, .66f, .72f), new Color(.45f, .72f, .38f) }; string[] n = { "السرعة", "اللياقة", "الرشاقة", "الثقة" }; float[] v = { f.Speed, f.Stamina, f.Agility, f.trust }; for (int i = 0; i < 4; i++) Ui.Bar(p, Top, new Vector2(0, -236 - i * 66), w - 68, n[i], v[i], c[i]);
        }

        void Races()
        {
            Head("السباقات"); int n = Data.Courses.Length; float w = Mathf.Min(340, (Ui.Wide - m.x - m.z - 24 * (n - 1)) / n);
            for (int i = 0; i < n; i++)
            {
                Course c = Data.Courses[i]; bool open = i < Save.B.open; int k = i; float x = (n - 1) / 2f * (w + 24) - i * (w + 24); Image p = Ui.Panel("Course", ui, Mid, new Vector2(x, -50), new Vector2(w, 640), Ui.Night); p.raycastTarget = false; Image sky = Ui.Panel("Sky", p.transform, Top, new Vector2(0, -16), new Vector2(w - 32, 200), Look.Fog(c.mood)); sky.raycastTarget = false; Picture(sky.transform, c, w - 32);
                Ui.Label(p.transform, Top, new Vector2(0, -226), new Vector2(w, 70), 48, c.name, Ui.Sand); Ui.Label(p.transform, Top, new Vector2(0, -290), new Vector2(w, 50), 29, c.hint, Ui.Cream); Ui.Medals(p.transform, Top, new Vector2(0, -352), Save.B.stars[i], 52); Ui.Label(p.transform, Top, new Vector2(0, -416), new Vector2(w, 50), 34, Save.B.best[i] > 0 ? "أفضل وقت " + Ui.Clock(Save.B.best[i]) : c.rings + " حلقة", Color.white); Ui.Label(p.transform, Top, new Vector2(0, -462), new Vector2(w, 50), 34, "الجائزة " + c.prize, Ui.Sand);
                if (open) Ui.Btn(p.transform, new Vector2(.5f, 0), new Vector2(0, 22), new Vector2(w - 44, 96), "انطلق", 54, Ui.Gold, Ui.Ink, () => App.Go(Mode.Race, k)); else { Image q = Ui.Panel("Shut", p.transform, new Vector2(.5f, 0), new Vector2(0, 22), new Vector2(w - 44, 96), Ui.Faint); q.raycastTarget = false; Ui.Label(q.transform, Mid, Vector2.zero, new Vector2(w - 50, 90), 28, "احصل على أول مركزين\nبالسباق السابق", Ui.Cream); }
            }
        }
        /// Small drawing of a place: sun, far hills, near dune.
        static void Picture(Transform p, Course c, float w)
        {
            Ui.Pic(Ui.Box("Sun", p, new Vector2(.7f, .72f), Vector2.zero, new Vector2(54, 54)), Ui.Disc, c.mood == "night" ? Ui.Cream : new Color(1, .86f, .45f), false); RectTransform clip = Ui.Box("Clip", p, new Vector2(.5f, 0), Vector2.zero, new Vector2(w, 200)); clip.gameObject.AddComponent<RectMask2D>();
            if (c.mesa > 0) for (int i = 0; i < 3; i++) Ui.Pic(Ui.Box("Rock", clip, new Vector2(.14f + i * .34f, 0), new Vector2(0, 30), new Vector2(w * .24f, 70 + i % 2 * 44)), null, Kit.Mix(c.rock, c.sandLow, i * .2f), false); if (c.fort) { Ui.Pic(Ui.Box("Fort", clip, new Vector2(.42f, 0), new Vector2(0, 40), new Vector2(w * .5f, 62)), null, c.rock, false); for (int i = 0; i < 2; i++) Ui.Pic(Ui.Box("Tower", clip, new Vector2(.16f + i * .52f, 0), new Vector2(0, 40), new Vector2(40, 92)), null, Kit.Mix(c.rock, Color.black, .15f), false); }
            float d = w * 1.3f; Disc(clip, new Vector2(-w * .28f, -d + 84), d, c.sandLow); Disc(clip, new Vector2(w * .34f, -d + 62), d, c.sandHigh); if (c.green > 0) for (int i = 0; i < 4; i++) { float x = -w * .34f + i * w * .2f; Ui.Pic(Ui.Box("Trunk", clip, new Vector2(.5f, 0), new Vector2(x, 34), new Vector2(7, 60 + i % 2 * 16)), null, new Color(.45f, .30f, .18f), false); Disc(clip, new Vector2(x, 82 + i % 2 * 16), 50, new Color(.30f, .52f, .26f)); } if (c.sea > 0) Ui.Pic(Ui.Box("Sea", clip, new Vector2(.5f, 0), Vector2.zero, new Vector2(w, 40)), null, new Color(.13f, .45f, .56f), false);
        }
        static void Disc(Transform p, Vector2 pos, float size, Color c) { Ui.Pic(Ui.Box("Disc", p, new Vector2(.5f, 0), pos, new Vector2(size, size)), Ui.Disc, c, false); }

        void Falcons()
        {
            Head("صقوري"); int n = Save.B.falcons.Count; Falcon f = Save.B.falcons[at]; Image c = Ui.Panel("Card", ui, MR, new Vector2(-m.z, -10), new Vector2(720, 640), Ui.Night); c.raycastTarget = false; Card(c.transform, f, 720); int from = f.Level > 1 ? Falcon.Need(f.Level - 1) : 0, to = Falcon.Need(f.Level); Ui.Label(c.transform, Top, new Vector2(0, -512), new Vector2(660, 50), 36, f.Level >= 10 ? "وصل أعلى مستوى" : "الخبرة " + (f.xp - from) + "/" + (to - from) + "     الجيل " + (f.gen + 1), Ui.Cream); Ui.Label(c.transform, Top, new Vector2(0, -566), new Vector2(660, 50), 36, "جينات اللون: " + Data.Colors[f.colorA] + " + " + Data.Colors[f.colorB], Ui.Cream);
            Vector2 low = new Vector2(1, 0); if (at == Save.B.current) { Image q = Ui.Panel("Now", ui, low, new Vector2(-m.z, m.y), new Vector2(430, 112), Ui.Green); q.raycastTarget = false; Ui.Label(q.transform, Mid, Vector2.zero, new Vector2(420, 100), 52, "صقرك الحالي", Color.white); } else Ui.Btn(ui, low, new Vector2(-m.z, m.y), new Vector2(430, 112), "اختاره", 56, Ui.Gold, Ui.Ink, () => { Save.B.current = at; Save.Write(); Go("falcons"); });
            if (n > 1) Ui.Btn(ui, low, new Vector2(-m.z - 450, m.y), new Vector2(270, 112), sure ? "أكيد؟" : "أطلقه", 48, sure ? Ui.Maroon : Ui.Night, Color.white, () => { if (!sure) { sure = true; Again(); return; } string name = Save.B.falcons[at].name; Save.Free(at); Go("falcons"); Say("في أمان الله", name + " رجع لسماه حر"); });
            if (n > 1) { Ui.Btn(ui, BL, new Vector2(m.x, m.y), new Vector2(250, 112), "السابق", 52, Ui.Night, Color.white, () => Flip(-1)); Ui.Btn(ui, BL, new Vector2(m.x + 270, m.y), new Vector2(250, 112), "التالي", 52, Ui.Night, Color.white, () => Flip(1)); } Ui.Label(ui, BL, new Vector2(m.x, m.y + 126), new Vector2(520, 60), 44, (at + 1) + "/" + n, Ui.Cream, TextAnchor.MiddleCenter, true);
        }
        void Again() { bool s = sure; ui.gameObject.SetActive(false); Destroy(ui.gameObject); ui = Ui.Screen("Menu"); sure = s; Falcons(); }
        void Flip(int d) { int n = Save.B.falcons.Count; at = (at + d + n) % n; sure = false; Again(); Perched(); }

        int Next(bool female, int i, int d) { int n = Save.B.falcons.Count; for (int k = 0; k < n; k++) { i = ((i + d) % n + n) % n; if (Save.B.falcons[i].female == female) return i; } return -1; }
        void Mating()
        {
            Head("التهجين"); if (mom >= Save.B.falcons.Count || mom < 0 || !Save.B.falcons[mom].female) mom = Next(true, -1, 1); if (dad >= Save.B.falcons.Count || dad < 0 || Save.B.falcons[dad].female) dad = Next(false, -1, 1); Parent(true, mom, 1); Parent(false, dad, -1);
            Image c = Ui.Panel("Nest", ui, Mid, new Vector2(0, -20), new Vector2(480, 620), Ui.Night); c.raycastTarget = false; Transform t = c.transform; Ui.Pic(Ui.Box("Hay", t, Top, new Vector2(0, -206), new Vector2(290, 92)), Ui.Disc, new Color(.55f, .36f, .18f), false); if (Save.B.hasEgg) { Ui.Pic(Ui.Box("EggArt", t, Top, new Vector2(0, -56), new Vector2(150, 200)), Ui.Disc, new Color(.93f, .80f, .62f), false); for (int i = 0; i < 5; i++) Ui.Pic(Ui.Box("Spot", t, Top, new Vector2(-40 + i * 21, -96 - i * 53 % 120), new Vector2(18, 16)), Ui.Disc, new Color(.62f, .36f, .22f), false); } Ui.Pic(Ui.Box("Hay2", t, Top, new Vector2(0, -238), new Vector2(330, 70)), Ui.Disc, new Color(.70f, .48f, .24f), false);
            Falcon f = mom < 0 ? null : Save.B.falcons[mom], g = dad < 0 ? null : Save.B.falcons[dad]; Vector2 low = new Vector2(.5f, 0);
            if (Save.B.hasEgg) { bool ready = Save.B.eggLeft <= 0; Ui.Label(t, Top, new Vector2(0, -330), new Vector2(460, 130), 42, ready ? "الفرخ يدق القشرة!" : "تفقس بعد " + Save.B.eggLeft + " طلعات\nسباق أو تلواح", Ui.Cream); if (ready) Ui.Btn(t, low, new Vector2(0, 30), new Vector2(400, 116), "افقس البيضة", 54, Ui.Gold, Ui.Ink, Hatch); }
            else { string why = Breed.Why(f, g); Ui.Label(t, Top, new Vector2(0, -326), new Vector2(460, 140), 34, "الفرخ يورث من الأبوين\nوممكن يطلع أقوى منهم\nالأبيض لازم من الجهتين", Ui.Cream); if (why == "") Ui.Btn(t, low, new Vector2(0, 30), new Vector2(400, 116), "زاوج  " + Breed.Cost, 56, Ui.Gold, Ui.Ink, () => { if (Breed.Start(f, g, rnd)) Go("breed"); }); else Ui.Label(t, low, new Vector2(0, 36), new Vector2(450, 110), 36, why, new Color(1, .66f, .42f)); }
        }
        void Hatch() { Falcon f = Breed.Hatch(); if (f == null) { Say("المربط ممتلئ", "أطلق صقر عشان يصير في مكان"); return; } Sfx.Win(); Save.B.current = Save.B.falcons.Count - 1; Save.Write(); Go("falcons"); Say("مبروك الفرخ!", f.name + "  " + Data.KindName(f.kind) + "  " + Sex(f.female) + "  " + Data.Colors[f.Look]); }
        void Parent(bool female, int i, int side)
        {
            float w = Mathf.Min(560, (Ui.Wide - m.x - m.z - 480 - 60) / 2); Vector2 a = side > 0 ? MR : ML; Image c = Ui.Panel("Parent", ui, a, new Vector2(side > 0 ? -m.z : m.x, -20), new Vector2(w, 620), Ui.Night); c.raycastTarget = false; if (i < 0) { Ui.Label(c.transform, Mid, Vector2.zero, new Vector2(w, 200), 46, female ? "ما عندك أنثى\nاشتري من السوق" : "ما عندك ذكر\nاشتري من السوق", Ui.Cream); return; }
            Card(c.transform, Save.B.falcons[i], w); Ui.Btn(c.transform, new Vector2(.5f, 0), new Vector2(0, 26), new Vector2(w - 60, 88), female ? "غيّر الأنثى" : "غيّر الذكر", 44, Ui.Faint, Color.white, () => { if (female) mom = Next(true, mom, 1); else dad = Next(false, dad, 1); Go("breed"); });
        }

        void Market()
        {
            Head("السوق"); Ui.Btn(ui, Top, new Vector2(150, -m.w - 122), new Vector2(280, 88), "أنثى", 48, girl ? Ui.Gold : Ui.Night, girl ? Ui.Ink : Color.white, () => { girl = true; Go("market"); }); Ui.Btn(ui, Top, new Vector2(-150, -m.w - 122), new Vector2(280, 88), "ذكر", 48, girl ? Ui.Night : Ui.Gold, girl ? Color.white : Ui.Ink, () => { girl = false; Go("market"); });
            int n = Data.Kinds.Length; float w = Mathf.Min(420, (Ui.Wide - m.x - m.z - 26 * (n - 1)) / n); for (int i = 0; i < n; i++)
            {
                Species k = Data.Kinds[i]; Image p = Ui.Panel("Kind", ui, Mid, new Vector2((n - 1) / 2f * (w + 26) - i * (w + 26), -90), new Vector2(w, 560), Ui.Night); p.raycastTarget = false; Ui.Label(p.transform, Top, new Vector2(0, -16), new Vector2(w, 100), 78, k.name, Ui.Sand); Ui.Label(p.transform, Top, new Vector2(0, -118), new Vector2(w, 56), 34, new[] { "خفيف وسريع اللفة", "صبور ونَفَسه طويل", "ملك الانقضاض", "أسرع الصقور" }[i], Ui.Cream);
                Ui.Bar(p.transform, Top, new Vector2(0, -194), w - 48, "السرعة", k.speed, Ui.Clay); Ui.Bar(p.transform, Top, new Vector2(0, -260), w - 48, "اللياقة", k.stamina, Ui.Gold); Ui.Bar(p.transform, Top, new Vector2(0, -326), w - 48, "الرشاقة", k.agility, new Color(.30f, .66f, .72f)); bool can = Save.B.coins >= k.price && Save.B.falcons.Count < Breed.Room;
                Ui.Btn(p.transform, new Vector2(.5f, 0), new Vector2(0, 26), new Vector2(w - 48, 106), "اشتري " + Ui.Num(k.price), 50, can ? Ui.Gold : Ui.Faint, can ? Ui.Ink : Color.white, () => { if (Save.B.falcons.Count >= Breed.Room) Say("المربط ممتلئ", "أطلق صقر عشان يصير في مكان"); else if (Save.BuyFalcon(k, girl, rnd)) { Sfx.Cry(); Go("falcons"); } else Say("العملات ما بتكفي", "العب سباق أو تلواح واجمع أكثر"); });
            }
        }
        void Gears()
        {
            Head("العدّة"); Ui.Label(ui, BL, new Vector2(m.x, m.y), new Vector2(760, 60), 38, "برقع وسبوق ووكر، للزينة فقط", Ui.Cream, TextAnchor.MiddleCenter, true); for (int i = 0; i < Data.Gears.Length; i++)
            {
                Gear g = Data.Gears[i]; bool own = Save.Owns(g.id), on = Save.B.gear == g.id; Image p = Ui.Panel("Gear", ui, MR, new Vector2(-m.z - i % 2 * 410, 200 - i / 2 * 250), new Vector2(390, 232), Ui.Night); p.raycastTarget = false; Ui.Pic(Ui.Box("A", p.transform, TL, new Vector2(24, -22), new Vector2(84, 84)), Ui.Disc, g.main, false); Ui.Pic(Ui.Box("B", p.transform, TL, new Vector2(48, -46), new Vector2(36, 36)), Ui.Disc, g.trim, false); Ui.Label(p.transform, TR, new Vector2(-26, -24), new Vector2(240, 80), 56, g.name, Ui.Sand, TextAnchor.MiddleRight);
                Ui.Btn(p.transform, new Vector2(.5f, 0), new Vector2(0, 20), new Vector2(350, 88), on ? "ملبوس" : own ? "البسه" : "اشتري " + g.price, 46, on ? Ui.Green : own || Save.B.coins >= g.price ? Ui.Gold : Ui.Faint, on ? Color.white : own || Save.B.coins >= g.price ? Ui.Ink : Color.white, () => { if (Save.TakeGear(g)) Go("gear"); else Say("العملات ما بتكفي", "العب سباق أو تلواح واجمع أكثر"); });
            }
        }
        // ---- hunting grounds -----------------------------------------------------------------------------------------
        void Hunt()
        {
            Head("المقانيص"); if (spot3 < 0) spot3 = App.Where > 0 ? App.Where : 1; float w = Mathf.Min(1180, Ui.Wide - m.x - m.z - 580), h = w * 640 / 1360; Image f = Ui.Panel("Frame", ui, ML, new Vector2(m.x, -50), new Vector2(w + 24, h + 24), Ui.Night); f.raycastTarget = false; Texture2D t = Resources.Load<Texture2D>("Tex/map"); Sprite s = t == null ? null : Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(.5f, .5f)); if (s != null) s.name = "map"; RectTransform map = Ui.Box("Map", f.transform, Mid, Vector2.zero, new Vector2(w, h)); Ui.Pic(map, s, s == null ? new Color(.80f, .62f, .42f) : Color.white, false);
            for (int i = 0; i < Data.Grounds.Length; i++) { Course c = Data.Grounds[i]; int q = i; float lon = i == 0 ? 51.3f : c.lon, lat = i == 0 ? 25.3f : c.lat; bool on = q == spot3; float size = on ? 58 : 42; Button b = Ui.Btn(map, BL, Vector2.zero, new Vector2(size, size), "", 10, on ? Ui.Gold : Save.Been(c.id) ? Ui.Maroon : new Color(.35f, .28f, .30f), Color.white, () => { spot3 = q; Go("hunt"); }); RectTransform r = (RectTransform)b.transform; r.pivot = Mid; r.anchoredPosition = new Vector2((lon + 18) / 100 * w, (lat - 12) / 40 * h); Ui.Pic(Ui.Box("In", r, Mid, Vector2.zero, new Vector2(size * .42f, size * .42f)), Ui.Disc, Color.white, false); Ui.Label(r, new Vector2(.5f, 0), new Vector2(0, i == 1 || i == 2 || i == 5 ? size + 2 : -44), new Vector2(300, 42), 30, c.name, Color.white, TextAnchor.MiddleCenter, true); }
            Course g = Data.Grounds[spot3]; bool been = Save.Been(g.id), here = App.FromVillage && App.Where == spot3; Image k = Ui.Panel("Card", ui, MR, new Vector2(-m.z, -50), new Vector2(520, 640), Ui.Night); k.raycastTarget = false; Transform p = k.transform; Ui.Label(p, Top, new Vector2(0, -18), new Vector2(500, 90), 60, g.name, Ui.Sand); Ui.Label(p, Top, new Vector2(0, -108), new Vector2(500, 50), 38, spot3 == 0 ? "قريتك" : g.land, Ui.Cream); if (spot3 > 0) Ui.Label(p, Top, new Vector2(0, -160), new Vector2(500, 46), 34, Mathf.Abs(g.lat).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + "°N   " + Mathf.Abs(g.lon).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + (g.lon < 0 ? "°W" : "°E"), new Color(1, .74f, .36f)); Ui.Label(p, Top, new Vector2(0, -218), new Vector2(500, 50), 34, spot3 == 0 ? "البيت والسوق والكراج" : g.hint, Color.white);
            string birds = spot3 == 0 ? "p" : g.birds; int row = 0; for (int i = 0; i < 3; i++) if (birds.IndexOf("psh"[i]) >= 0) { Ui.Label(p, Top, new Vector2(0, -292 - row * 56), new Vector2(480, 50), 38, Data.Birds[i] + "  " + Save.Worth[i] + " عملة   صدت " + Save.B.caught[i], Ui.Cream); row++; }
            Ui.Btn(p, new Vector2(.5f, 0), new Vector2(0, 26), new Vector2(470, 116), here ? "ارجع لمكانك" : been ? "سافر" : "سافر  " + g.cost, 60, been || Save.B.coins >= g.cost ? Ui.Gold : Ui.Faint, been || Save.B.coins >= g.cost ? Ui.Ink : Color.white, () => { if (!Save.Travel(g)) { Say("العملات ما بتكفي", "تكاليف الرحلة " + g.cost + " عملة"); return; } App.Where = spot3; App.FromVillage = true; App.Go(Mode.Roam); });
        }
        void Dress()
        {
            Head("لبسي"); Image c = Ui.Panel("Card", ui, MR, new Vector2(-m.z, -50), new Vector2(760, 760), Ui.Night); c.raycastTarget = false; Bag b = Save.B; Pick(c.transform, -20, "لفّة الغترة", Data.Wraps, b.wrap, i => b.wrap = i); Pick(c.transform, -262, "القماش", Data.Cloths, b.cloth, i => b.cloth = i); Pick(c.transform, -414 - 90, "الثوب", Data.Robes, b.robe, i => b.robe = i); bool cord = !b.noAgal; Ui.Btn(c.transform, new Vector2(0, 0), new Vector2(30, 18), new Vector2(344, 74), b.wrap == 3 ? "بلا عقال" : cord ? "العقال ملبوس" : "بدون عقال", 42, cord && b.wrap != 3 ? Ui.Green : Ui.Faint, Color.white, () => { b.noAgal = !b.noAgal; Save.Write(); Go("dress"); }); bool nash = b.face == ManModel.Nashmi; Ui.Btn(c.transform, new Vector2(1, 0), new Vector2(-30, 18), new Vector2(344, 74), nash ? "نشمي" : "البس نشمي", 42, nash ? Ui.Maroon : Ui.Clay, Color.white, () => { if (nash) b.face = 0; else { b.face = ManModel.Nashmi; b.cloth = 1; b.wrap = 1; b.robe = 0; b.noAgal = false; } Save.Write(); Go("dress"); });
        }
        void Pick(Transform p, float y, string title, string[] o, int now, Action<int> set) { Ui.Label(p, TR, new Vector2(-34, y), new Vector2(690, 60), 46, title, Ui.Sand, TextAnchor.MiddleRight); int per = o == Data.Robes ? 4 : o.Length > 4 ? 3 : 2; float w = (700 - 12 * (per - 1)) / per; for (int i = 0; i < o.Length; i++) { int q = i; Ui.Btn(p, TR, new Vector2(-30 - i % per * (w + 12), y - 68 - i / per * 82), new Vector2(w, 72), o[i], 40, i == now ? Ui.Gold : Ui.Faint, i == now ? Ui.Ink : Color.white, () => { set(q); Save.Write(); Go("dress"); }); } }

        // ---- real purchases, always behind a question for a grown-up ---------------------------------------------------
        void Shop()
        {
            Head("الشراء"); Pay.Done = t => { if (this == null || ui == null || page != "shop") return; Go("shop"); if (t != "") Say("المتجر", t); }; int n = Pay.Packs.Length; float w = Mathf.Min(430, (Ui.Wide - m.x - m.z - 24 * (n - 1)) / n); for (int i = 0; i < n; i++)
            {
                Pack k = Pay.Packs[i]; bool full = k.coins == 0, own = full && Save.B.full; Image p = Ui.Panel("Pack", ui, Mid, new Vector2((n - 1) / 2f * (w + 24) - i * (w + 24), -30), new Vector2(w, 560), full ? Ui.Maroon : Ui.Night); p.raycastTarget = false; Transform a = p.transform; Ui.Pic(Ui.Box("Coin", a, Top, new Vector2(0, -34), new Vector2(150, 150)), Ui.Disc, Ui.Gold, false); Ui.Pic(Ui.Box("CoinIn", a, Top, new Vector2(0, -52), new Vector2(114, 114)), Ui.RingArt, new Color(1, .95f, .7f), false); Ui.Label(a, Top, new Vector2(0, -66), new Vector2(140, 86), 40, full ? "كامل" : Ui.Num(k.coins), Ui.Ink); Ui.Label(a, Top, new Vector2(0, -204), new Vector2(w, 70), 50, k.name, Ui.Sand); Ui.Label(a, Top, new Vector2(0, -282), new Vector2(w - 20, 120), 32, full ? "كل المقانيص مفتوحة\nوعدّة الناموس الذهبية\nوبدون إعلانات إجبارية، للأبد" : k.note, Ui.Cream);
                Ui.Btn(a, new Vector2(.5f, 0), new Vector2(0, 26), new Vector2(w - 44, 104), own ? "عندك" : Pay.Price(k), 52, own ? Ui.Green : Ui.Gold, own ? Color.white : Ui.Ink, () => { if (!own) Adult(() => Pay.Buy(k)); });
            }
            bool free = Ads.Ready && Ads.LeftToday > 0; if (free) Ui.Btn(ui, new Vector2(.5f, 0), new Vector2(290, m.y), new Vector2(560, 84), "شاهد إعلان: +" + Ads.Coins + " عملة", 42, Ui.Green, Color.white, () => Ads.Free(t => { if (this == null || ui == null) return; Go("shop"); Say("هدية", t); })); Ui.Btn(ui, new Vector2(.5f, 0), new Vector2(free ? -290 : 0, m.y), new Vector2(520, 84), "استرجاع المشتريات", 42, Ui.Night, Color.white, Pay.Restore); Ui.Label(ui, new Vector2(.5f, 0), new Vector2(0, m.y + 96), new Vector2(1200, 44), 32, "كل إشي باللعبة بينفتح باللعب كمان", Ui.Cream, TextAnchor.MiddleCenter, true);
        }
        void Adult(Action yes)
        {
            int a = rnd.Next(6, 10), b = rnd.Next(6, 10), right = rnd.Next(3); Transform root; Transform d = Ui.Dialog("سؤال لولي الأمر", 330, out root); Ui.Label(d, Mid, new Vector2(0, 40), new Vector2(1000, 90), 64, "كم ناتج " + a + " ضرب " + b + "؟", Color.white); for (int i = 0; i < 3; i++) { bool ok = i == right; int v = a * b + (ok ? 0 : (i - right) * 7); Ui.Btn(d, new Vector2(.5f, 0), new Vector2((i - 1) * 300, 40), new Vector2(270, 112), v.ToString(), 60, Ui.Gold, Ui.Ink, () => { Destroy(root.gameObject); if (ok) yes(); }); } Ui.Btn(d, TL, new Vector2(24, -24), new Vector2(170, 76), "إلغاء", 40, Ui.Faint, Color.white, () => Destroy(root.gameObject));
        }
        /// How to play and how to win, with the player's own progress.
        void How()
        {
            Head("كيف ألعب"); float w = Mathf.Min(900, (Ui.Wide - m.x - m.z - 40) / 2); Image r = Ui.Panel("Win", ui, Mid, new Vector2(w / 2 + 20, -60), new Vector2(w, 800), Ui.Night), l = Ui.Panel("Keys", ui, Mid, new Vector2(-w / 2 - 20, -60), new Vector2(w, 800), Ui.Night); r.raycastTarget = l.raycastTarget = false; Bag b = Save.B; Transform p = r.transform, k = l.transform;
            Ui.Label(p, Top, new Vector2(0, -18), new Vector2(w - 40, 80), 62, "طريقك للناموس", Ui.Sand); int trips = 0, won = 0, all = Data.Grounds.Length - 1; for (int i = 1; i <= all; i++) if (Save.Been(Data.Grounds[i].id)) trips++; for (int i = 0; i < Data.Courses.Length; i++) if (b.stars[i] >= 3) won++; int tasks = Mathf.Min(b.quest, Data.Quests.Length - 1), of = Data.Quests.Length - 1, level = Mathf.Min(10, Save.Mine.Level);
            string[] t = { "1. نفّذ المهام واصطد، واجمع عملات", "2. درّب صقرك وارفع مستواه", "3. افتح مقانيص جديدة وطوّر سيارتك", "4. اكسب المركز الأول بالسباقات" }, u = { "المهام", "المستوى", "المقانيص", "السباقات" }; int[] have = { tasks, level, trips, won }, need = { of, 10, all, Data.Courses.Length };
            for (int i = 0; i < 4; i++) { float y = -118 - i * 144; Ui.Label(p, TR, new Vector2(-34, y), new Vector2(w - 60, 56), 40, t[i], Color.white, TextAnchor.MiddleRight); Ui.Bar(p, Top, new Vector2(0, y - 60), w - 80, u[i], 100f * have[i] / need[i], have[i] >= need[i] ? Ui.Green : Ui.Gold, have[i] + "/" + need[i]); }
            Ui.Label(p, new Vector2(.5f, 0), new Vector2(0, 20), new Vector2(w - 40, 70), 44, won >= Data.Courses.Length ? "مبروك، أنت صاحب الناموس!" : "اكسب السباقات الخمسة وصير صاحب الناموس", new Color(1, .84f, .38f));
            Ui.Label(k, Top, new Vector2(0, -18), new Vector2(w - 40, 80), 62, "الصيد والتحكم", Ui.Sand); string[] s = { "المشي والقيادة: اسحب بإبهامك اليسار", "وقّف السيارة وانزل، وبعدها «أطلق الصقر»", "امشِ مع السهم لحد ما تشوف دائرة على الطير", "«رفرف» للسرعة، وبتخفف من لياقة الصقر", "صارت الدائرة خضرا؟ اضغط «انقضاض»", "«ارجع لإيدي» بترجّع الصقر لعندك", "العملات بتشتري صقور وسيارات ومقانيص" };
            for (int i = 0; i < s.Length; i++) Ui.Label(k, TR, new Vector2(-34, -118 - i * 80), new Vector2(w - 60, 70), 40, s[i], i == 4 ? new Color(.45f, 1, .55f) : Color.white, TextAnchor.MiddleRight); Ui.Btn(k, new Vector2(.5f, 0), new Vector2(0, 20), new Vector2(w - 80, 90), "ابدأ اللعب", 54, Ui.Gold, Ui.Ink, () => { App.FromVillage = true; App.Go(Mode.Roam); });
        }
        void Settings()
        {
            Head("الإعدادات"); Bag b = Save.B; Image p = Ui.Panel("Box", ui, Mid, new Vector2(0, -20), new Vector2(1120, 716), Ui.Night); p.raycastTarget = false; Switch(p.transform, 0, "الصوت", !b.mute, () => { b.mute = !b.mute; AudioListener.volume = b.mute ? 0 : 1; }); Switch(p.transform, 1, "المساعدة نحو الحلقات", !b.noAssist, () => b.noAssist = !b.noAssist); Switch(p.transform, 2, "عكس فوق وتحت", b.invert, () => b.invert = !b.invert); Switch(p.transform, 3, "الاهتزاز", !b.noBuzz, () => { b.noBuzz = !b.noBuzz; Buzz.Strong(); });
            Ui.Label(p.transform, new Vector2(.5f, 0), new Vector2(0, 22), new Vector2(1040, 100), 34, "الأماكن مستوحاة من بيئة الخليج\nتقدمك محفوظ على جهازك فقط. الإعلانات من Google، عائلية وغير مخصصة لك", Ui.Cream);
            Ui.Btn(ui, new Vector2(.5f, 0), new Vector2(0, m.y), new Vector2(520, 84), "سياسة الخصوصية", 42, Ui.Night, Color.white, () => Application.OpenURL(App.Privacy));
        }
        void Switch(Transform p, int i, string t, bool on, Action flip) { float y = -44 - i * 134; Ui.Label(p, TR, new Vector2(-50, y), new Vector2(760, 104), 56, t, Color.white, TextAnchor.MiddleRight); Ui.Btn(p, TL, new Vector2(50, y), new Vector2(230, 100), on ? "شغال" : "مطفي", 48, on ? Ui.Green : Ui.Faint, Color.white, () => { flip(); Save.Write(); Go("settings"); }); }
    }
}
