using System;
using UnityEngine;
using UnityEngine.UI;

namespace Namoos
{
    /// The camp: the chosen falcon on its perch, and all the pages around it.
    public class Menu : MonoBehaviour
    {
        static readonly Vector2 Mid = new Vector2(.5f, .5f), Top = new Vector2(.5f, 1), TL = new Vector2(0, 1), TR = Vector2.one, BL = Vector2.zero, BR = new Vector2(1, 0), ML = new Vector2(0, .5f), MR = new Vector2(1, .5f);
        World W; Camera cam; Transform ui, spot; FalconModel bird; GameObject perch; string page; int at, mom, dad; bool girl = true, sure; float time; System.Random rnd = new System.Random(); Vector4 m;
        public string Page { get { return page; } }

        public void Begin(string p)
        {
            W = new World(Data.Courses[0]); cam = Look.Apply(transform, "sunset"); W.Draw(transform); foreach (Gate g in W.Gates) g.go.SetActive(false); Sfx.Begin(gameObject, false);
            spot = new GameObject("Spot").transform; spot.SetParent(transform, false); spot.localPosition = new Vector3(1.5f, W.Sand(1.5f, -8), -8); Props.Put(Props.Man(1, true), transform, 3.1f, W.Sand(3, -6.6f), -6.4f, 196, 1.12f);
            m = Ui.Safe + new Vector4(56, 44, 56, 36); mom = Next(true, -1, 1); dad = Next(false, -1, 1); int gift = Save.Gift(); Go(p); if (gift > 0) Say("هدية اليوم", gift + " عملة هدية لك"); View(1);
        }
        void Go(string p)
        {
            page = p; sure = false; if (ui != null) { ui.gameObject.SetActive(false); Destroy(ui.gameObject); } ui = Ui.Screen("Menu"); at = Mathf.Clamp(at, 0, Save.B.falcons.Count - 1); if (p == "falcons") at = Save.B.current;
            switch (p) { case "races": Races(); break; case "falcons": Falcons(); break; case "breed": Mating(); break; case "market": Market(); break; case "gear": Gears(); break; case "settings": Settings(); break; default: Home(); break; } Perched();
        }
        Falcon Shown { get { return page == "falcons" ? Save.B.falcons[at] : Save.Mine; } }
        void Perched()
        {
            if (bird != null) Destroy(bird.gameObject); if (perch != null) Destroy(perch); Gear g = Data.GearOf(Save.B.gear); perch = Kit.Put(Props.Perch(g), "Perch", spot); Transform hold = new GameObject("Seat").transform; hold.SetParent(perch.transform, false); hold.localPosition = new Vector3(0, 1.16f + FalconModel.SitHeight, 0); hold.localRotation = Quaternion.Euler(0, 198, 0); bird = FalconModel.Make(Shown, g, hold, 1); bird.Sit(time, page == "gear");
        }
        void View(float k)
        {
            // the falcon stands in the free part of the screen of each page
            bool near = page == "falcons" || page == "gear"; Vector3 a = spot.localPosition + new Vector3(0, near ? 1.72f : 1.60f, 0), from = a + new Vector3(near ? -.7f : -1.0f, .22f, near ? -2.7f : -4.1f) + new Vector3(Mathf.Sin(time * .3f) * .12f, 0, 0); Quaternion q = Quaternion.LookRotation(a + new Vector3(near ? .72f : .10f, near ? -.10f : .12f, 0) - from); cam.transform.position = Vector3.Lerp(cam.transform.position, from, k); cam.transform.rotation = Quaternion.Slerp(cam.transform.rotation, q, k); cam.fieldOfView = 46;
        }
        void Update() { time += Time.deltaTime; if (bird != null) bird.Sit(time, page == "gear"); View(1 - Mathf.Exp(-Time.deltaTime * 4)); W.Move(time); if (Input.GetKeyDown(KeyCode.Escape) && page != "home") Go("home"); }

        // ---- shared parts --------------------------------------------------------------------------------------------
        void Coins() { Image k = Ui.Panel("Coins", ui, TL, new Vector2(m.x, -m.w), new Vector2(290, 92), Ui.Night); k.raycastTarget = false; Ui.Pic(Ui.Box("Coin", k.transform, ML, new Vector2(22, 0), new Vector2(54, 54)), Ui.Disc, Ui.Gold, false); Ui.Pic(Ui.Box("CoinIn", k.transform, ML, new Vector2(29, 0), new Vector2(40, 40)), Ui.RingArt, new Color(1, .95f, .7f), false); Ui.Label(k.transform, ML, new Vector2(92, 0), new Vector2(190, 86), 54, Ui.Num(Save.B.coins), Ui.Sand, TextAnchor.MiddleLeft); }
        void Head(string t) { Coins(); Ui.Label(ui, Top, new Vector2(0, -m.w + 8), new Vector2(900, 110), 92, t, Ui.Cream, TextAnchor.MiddleCenter, true); Ui.Btn(ui, TR, new Vector2(-m.z, -m.w), new Vector2(230, 92), "رجوع", 50, Ui.Night, Color.white, () => Go("home")); }
        void Say(string title, string text, Action after = null) { Transform root; Transform b = Ui.Dialog(title, 330, out root); Ui.Label(b, Mid, new Vector2(0, 20), new Vector2(1100, 170), 58, text, Color.white); Ui.Btn(b, new Vector2(.5f, 0), new Vector2(0, 36), new Vector2(420, 112), "تمام", 60, Ui.Gold, Ui.Ink, () => { Destroy(root.gameObject); if (after != null) after(); }); }
        static string Sex(bool f) { return f ? "أنثى" : "ذكر"; }

        void Home()
        {
            Coins(); Ui.Label(ui, Top, new Vector2(0, -m.w + 26), new Vector2(900, 220), 210, "ناموس", new Color(1, .84f, .38f), TextAnchor.MiddleCenter, true); Ui.Btn(ui, TR, new Vector2(-m.z, -m.w), new Vector2(250, 92), "الإعدادات", 46, Ui.Night, Color.white, () => Go("settings"));
            Falcon f = Save.Mine; Image c = Ui.Panel("Card", ui, BL, new Vector2(m.x, m.y), new Vector2(560, 520), Ui.Night); c.raycastTarget = false; Card(c.transform, f, 560);
            Color[] bg = { Ui.Gold, Ui.Maroon, Ui.Night, Ui.Night, Ui.Night, Ui.Night }; string[] t = { "سباق", "تلواح", "صقوري", "التهجين", "السوق", "العدّة" }; string[] go = { "races", "", "falcons", "breed", "market", "gear" }; float w = 268, y = m.y;
            for (int i = 5; i >= 2; i--) { string g = go[i]; int col = (i - 2) % 2, row = 1 - (i - 2) / 2; Ui.Btn(ui, BR, new Vector2(-m.z - (1 - col) * 0 - col * (w + 20), y + row * 142), new Vector2(w, 122), t[i], 54, bg[i], Color.white, () => Go(g)); }
            Ui.Btn(ui, BR, new Vector2(-m.z, y + 294), new Vector2(w * 2 + 20, 130), "تلواح", 66, Ui.Maroon, Color.white, () => App.Go(Mode.Lure, 0)); Ui.Btn(ui, BR, new Vector2(-m.z, y + 444), new Vector2(w * 2 + 20, 160), "سباق", 90, Ui.Gold, Ui.Ink, () => Go("races"));
            if (Save.B.hasEgg) { Image e = Ui.Panel("Egg", ui, BR, new Vector2(-m.z, y + 622), new Vector2(w * 2 + 20, 70), Ui.Night); e.raycastTarget = false; Ui.Label(e.transform, Mid, Vector2.zero, new Vector2(540, 66), 40, Save.B.eggLeft > 0 ? "البيضة تفقس بعد " + Save.B.eggLeft + " طلعات" : "البيضة جاهزة تفقس!", Ui.Sand); }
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
        void Settings()
        {
            Head("الإعدادات"); Bag b = Save.B; Image p = Ui.Panel("Box", ui, Mid, new Vector2(0, -30), new Vector2(1120, 600), Ui.Night); p.raycastTarget = false; Switch(p.transform, 0, "الصوت", !b.mute, () => { b.mute = !b.mute; AudioListener.volume = b.mute ? 0 : 1; }); Switch(p.transform, 1, "المساعدة نحو الحلقات", !b.noAssist, () => b.noAssist = !b.noAssist); Switch(p.transform, 2, "عكس فوق وتحت", b.invert, () => b.invert = !b.invert);
            Ui.Label(p.transform, new Vector2(.5f, 0), new Vector2(0, 40), new Vector2(1040, 100), 34, "الأماكن مستوحاة من بيئة الخليج\nاللعبة تحفظ تقدمك على جهازك فقط ولا تجمع أي بيانات", Ui.Cream);
        }
        void Switch(Transform p, int i, string t, bool on, Action flip) { float y = -44 - i * 134; Ui.Label(p, TR, new Vector2(-50, y), new Vector2(760, 104), 56, t, Color.white, TextAnchor.MiddleRight); Ui.Btn(p, TL, new Vector2(50, y), new Vector2(230, 100), on ? "شغال" : "مطفي", 48, on ? Ui.Green : Ui.Faint, Color.white, () => { flip(); Save.Write(); Go("settings"); }); }
    }
}
