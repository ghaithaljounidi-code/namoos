using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Namoos
{
    /// A falcon in the air: rules, model and progress.
    public class Flyer { public BirdSim sim; public FalconModel model; public string name; public int next, hit, missed; public float done, wander, nerve; public Vector3 off; public bool mine; }

    /// The flying part of the game: races through rings and the lure training.
    public class Fly : MonoBehaviour
    {
        Course C; Mode mode; World W; Hud hud; Camera cam; readonly List<Flyer> all = new List<Flyer>(); Flyer me; float clock = -3.4f, left = 75, orbit, flapSound, tipTime; bool over, paused; int count = 9, caught, lastRank; Transform lure, shade, panel; float lureTurn, lureRadius = 78, snap; Vector3 camPos, camAim; System.Random rnd;
        /// The checks and the picture tour let the computer hold the controls.
        public static bool Bot; public static float BotSkill = .7f;
        public bool Over { get { return over; } } public int Caught { get { return caught; } } public int Place { get; private set; } public float Clock { get { return clock; } } public World Land { get { return W; } } public Flyer Me { get { return me; } }

        public void Begin(Course c, Mode m)
        {
            C = c; mode = m; rnd = new System.Random(c.seed * 7 + Save.B.flights); W = new World(c); cam = Look.Apply(transform, c.mood); W.Draw(transform); Sfx.Begin(gameObject, true); Falcon f = Save.Mine; Gear g = Data.GearOf(Save.B.gear);
            me = Add(f, g, new BirdSim(f.Speed, f.Stamina, f.Agility), 1); me.mine = true; Trail(me.model.transform, g.trim);
            if (mode == Mode.Race)
            {
                string[] kinds = { "hur", "gyr", "shaheen" }, names = { "الأدعم", "طويق", "شاهين" }; float[] plus = { -1.4f, -.3f, .9f }; for (int i = 0; i < 3; i++) { Falcon r = new Falcon { kind = kinds[i], colorA = i == 0 ? 2 : i == 1 ? 3 : 1, colorB = 3 }; Flyer q = Add(r, Data.Gears[1 + i], new BirdSim(50, 45, 78), i == 0 ? 0 : i + 1); q.sim.cruise = 24.4f + C.rival + plus[i]; q.name = names[i]; q.nerve = .30f + i * .06f; q.off = Wander(); }
                W.Light(0);
            }
            else { foreach (Gate t in W.Gates) t.go.SetActive(false); foreach (Transform t in transform) if (t.name == "Flag") t.gameObject.SetActive(false); me.sim.p = new Vector3(0, W.Ground(0, -60) + 16, -60); me.sim.yaw = 20; lure = MakeLure(); GameObject man = Props.Man(1, true, transform, 4, W.Ground(4, -8), -8, 180, 1.3f); man.name = "Falconer"; lureTurn = 200; Lure(0); }
            shade = Disc(transform); hud = Hud.Make(Pause); hud.Map(W, mode == Mode.Race ? all.Count - 1 : 1, mode == Mode.Race ? new Color(.86f, .22f, .26f) : new Color(1, .35f, .25f)); camPos = me.sim.p - me.sim.Forward * 8 + Vector3.up * 3; camAim = me.sim.p; Step(0); Show(0); Sfx.Cry();
        }
        Flyer Add(Falcon f, Gear g, BirdSim s, int lane) { Flyer y = new Flyer { sim = s, model = FalconModel.Make(f, g, transform, 1.7f), name = f.name }; s.p = W.Start(lane); s.yaw = W.StartYaw; all.Add(y); return y; }
        Vector3 Wander() { float a = (float)rnd.NextDouble() * 6.28f, r = (float)rnd.NextDouble() * 5.2f; return new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r * .8f, 0); }
        static void Trail(Transform bird, Color c) { for (int s = -1; s <= 1; s += 2) { GameObject g = new GameObject("Trail"); g.transform.SetParent(bird, false); g.transform.localPosition = new Vector3(s * .95f, .06f, -.30f); TrailRenderer t = g.AddComponent<TrailRenderer>(); t.sharedMaterial = Kit.Glow; t.time = .55f; t.startWidth = .09f; t.endWidth = 0; c.a = .55f; t.startColor = c; c.a = 0; t.endColor = c; t.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; } }
        static Transform Disc(Transform root) { return new Kit().Sheet(17, 2, (x, z) => { float a = -x * Mathf.PI / 8; return new Vector3(Mathf.Cos(a) * z, 0, Mathf.Sin(a) * z); }, (x, z) => new Color(.12f, .06f, .10f, z == 0 ? .55f : 0)).Make("Shade", root, Kit.Glow, false).transform; }
        /// Bundle of feathers under a small drone, as falconers train today.
        Transform MakeLure()
        {
            Kit k = new Kit(); Color red = Data.Hex(0xD23A2E), white = Color.white, dark = Data.Hex(0x2A2A32); k.Ball(.35f, .30f, .6f, red, 10); for (int s = -1; s <= 1; s += 2) for (int i = 0; i < 4; i++) { float a = (40 + i * 28) * Mathf.Deg2Rad; k.Leaf(new Vector3(s * .2f, .05f, .1f), new Vector3(s * Mathf.Sin(a), .15f, -Mathf.Cos(a)).normalized, new Vector3(Mathf.Cos(a), 0, s * Mathf.Sin(a)), 1.5f, .42f, (t, u) => (int)(t * 5) % 2 == 0 ? white : red); }
            k.At(0, .2f, 0).Post(.025f, .025f, 4.2f, dark, 5); k.At(0, 4.4f, 0).Box(.8f, .25f, .8f, white, .8f); for (int i = 0; i < 4; i++) { float x = i < 2 ? -.8f : .8f, z = i % 2 == 0 ? -.8f : .8f; k.At(x / 2, 4.5f, z / 2).Ball(.45f, .06f, .10f, dark, 6); k.At(x, 4.6f, z).Post(.55f, .55f, .04f, Data.Hex(0x9FD6E8), 12); } return k.Make("Lure", transform).transform;
        }
        void Lure(float dt) { float v = 14.5f + Mathf.Min(7, caught * .5f); lureTurn += v / lureRadius * Mathf.Rad2Deg * dt; float a = lureTurn * Mathf.Deg2Rad, r = lureRadius + Mathf.Sin(a * 3) * 14, x = Mathf.Sin(a) * r, z = Mathf.Cos(a) * r; lure.localPosition = new Vector3(x, W.Ground(x, z) + 13 + Mathf.Sin(a * 2.3f + caught) * 8, z); lure.localRotation = Quaternion.Euler(0, lureTurn + 90, Mathf.Sin(clock * 5) * 10); }

        void Update() { if (paused) return; if (Input.GetKeyDown(KeyCode.Escape) && !over) { Pause(); return; } float dt = Mathf.Min(.05f, Time.deltaTime); Step(dt); Show(dt); }

        /// Rules of one moment, in small equal parts so slow phones play the same race.
        public void Step(float dt)
        {
            clock += dt; if (clock < 0) return; int n = Mathf.Max(1, Mathf.CeilToInt(dt / .017f)); Wish mine = Player(); for (int i = 0; i < n; i++) { float d = dt / n; foreach (Flyer y in all) { Vector3 old = y.sim.p; y.sim.Step(d, y.mine ? mine : Rival(y), W); if (mode == Mode.Race) Pass(y, old); } if (lure != null && !over) Lure(d); }
            if (over) return; if (mode == Mode.Race) { lastRank = Rank(me); if (me.done > 0) Finish(); } else { left -= dt; if ((lure.localPosition - me.sim.p).magnitude < 4.6f) { caught++; snap = .5f; Sfx.Ding(); Sfx.Flap(); hud.Big("مسكته!", .8f); lureTurn += 58; me.sim.stamina = Mathf.Min(1, me.sim.stamina + .25f); Lure(0); } if (left <= 0) Finish(); }
        }
        Vector3 Target(Flyer y) { if (mode == Mode.Lure) return lure.localPosition; Gate g = W.Gates[Mathf.Min(y.next, W.Gates.Count - 1)]; if (y.next >= W.Gates.Count) return g.p + g.n * 400 + Vector3.up * 20; Vector3 side = new Vector3(g.n.z, 0, -g.n.x); return g.p + side * y.off.x + Vector3.up * y.off.y; }
        Wish Player()
        {
            if (Bot || over) { Wish b = me.sim.Aim(Target(me) + (over ? Vector3.zero : new Vector3(Mathf.Sin(clock * 1.7f), Mathf.Sin(clock * 1.1f), 0) * (6 * (1 - BotSkill))), .25f + (1 - BotSkill) * .5f); if (over) b.flap = b.dive = false; return b; }
            Wish w = hud.Read(); if (Save.B.noAssist) return w; Wish a = me.sim.Aim(Target(me), 1); // a light pull towards the target, unless the player steers away from it
            if (w.x * a.x >= 0) w.x = Mathf.Clamp(w.x + a.x * .34f, -1, 1); if (!w.dive && w.y * a.y >= 0) w.y = Mathf.Clamp(w.y + a.y * .34f, -1, 1); return w;
        }
        Wish Rival(Flyer y) { return y.done > 0 ? new Wish { y = .2f } : y.sim.Aim(Target(y), y.nerve); }
        void Pass(Flyer y, Vector3 old)
        {
            if (y.next >= W.Gates.Count) return; Gate g = W.Gates[y.next]; if (Vector3.Dot(y.sim.p - g.p, g.n) < 0) return; Vector3 d = y.sim.p - g.p; d = d - g.n * Vector3.Dot(d, g.n); bool ok = d.magnitude < World.RingR + .8f; y.next++; y.off = Wander();
            if (ok) { y.hit++; y.sim.v = Mathf.Min(60, y.sim.v + 2.2f); if (y.mine) { Sfx.Ding(); snap = .25f; y.sim.stamina = Mathf.Min(1, y.sim.stamina + .08f); } } else { y.missed++; y.sim.slow = 1.8f; if (y.mine) { Sfx.Miss(); hud.Big("فاتتك الحلقة!", 1.1f, 130); } }
            if (y.next >= W.Gates.Count) y.done = Mathf.Max(.01f, clock); if (y.mine) W.Light(y.next);
        }
        float Way(Flyer y) { if (y.done > 0) return 1e6f - y.done; Gate g = W.Gates[y.next]; return y.next * 1000 - Mathf.Min(990, (g.p - y.sim.p).magnitude); }
        int Rank(Flyer a) { int r = 0; foreach (Flyer y in all) if (y != a && Way(y) > Way(a)) r++; return r; }

        void Show(float dt)
        {
            W.Move(Time.time); int c = clock < 0 ? Mathf.CeilToInt(-clock) : 0; if (c != count) { count = c; if (c > 0 && c < 4) { hud.Big(c.ToString(), 1, 260); Sfx.Tap(); } else if (c == 0) { hud.Big("انطلق!", 1); Sfx.Cry(); } }
            foreach (Flyer y in all) { BirdSim s = y.sim; y.model.transform.localPosition = s.p; y.model.transform.localRotation = Quaternion.Euler(-s.pitch, s.yaw, -s.roll); y.model.Fly(dt, clock < 0 ? .75f : s.flapping ? 1 : s.pitch > 14 ? .75f : s.v < s.cruise * .97f ? .55f : .12f, s.diving, s.roll / 62, s.pitch / 45); }
            BirdSim m = me.sim; float g = W.Ground(m.p.x, m.p.z), up = m.p.y - g; shade.localPosition = new Vector3(m.p.x, g + .25f, m.p.z); shade.localScale = Vector3.one * Mathf.Lerp(1.6f, 4.5f, up / 70);
            if (m.flapping) { flapSound -= dt; if (flapSound <= 0) { flapSound = .37f; Sfx.Flap(); } } Sfx.Wind(m.v); snap = Mathf.Max(0, snap - dt);
            // camera: behind and above, wider when fast
            Vector3 f = Quaternion.Euler(-m.pitch * .62f, m.yaw, 0) * new Vector3(0, 0, 1); float ease = dt <= 0 ? 1 : 1 - Mathf.Exp(-dt * 7); Vector3 want = m.p - f * (5.3f + m.v * .03f) + Vector3.up * 1.85f; if (over) { orbit += dt * 26; want = m.p + Quaternion.Euler(0, m.yaw + 150 + orbit, 0) * new Vector3(0, 1.4f, 6); }
            camPos = Vector3.Lerp(camPos, want, over ? 1 - Mathf.Exp(-dt * 3) : ease); camPos.y = Mathf.Max(camPos.y, W.Ground(camPos.x, camPos.z) + 1.1f); camAim = Vector3.Lerp(camAim, m.p + (over ? Vector3.zero : f * 9 + Vector3.up * .4f), over ? ease : dt <= 0 ? 1 : 1 - Mathf.Exp(-dt * 11)); cam.transform.position = camPos; cam.transform.rotation = Quaternion.LookRotation(camAim - camPos) * Quaternion.Euler(0, 0, over ? 0 : -m.roll * .22f); cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, Mathf.Lerp(58, 84, Mathf.InverseLerp(18, 52, m.v)) + snap * 10, dt <= 0 ? 1 : 1 - Mathf.Exp(-dt * 4));
            if (over) return; Vector3 to = Target(me) - m.p; float turn = Mathf.DeltaAngle(m.yaw, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg); hud.Show(m.v * 3.6f, m.stamina, m.tired, turn, Mathf.Abs(turn) > 30 && clock > 0);
            hud.MeOnMap(m.p, m.yaw); if (mode == Mode.Race) for (int i = 1; i < all.Count; i++) hud.OnMap(i - 1, all[i].sim.p); else hud.OnMap(0, lure.localPosition);
            if (mode == Mode.Race) { hud.Left("المركز " + (lastRank + 1) + "/" + all.Count); hud.Right("الحلقة " + Mathf.Min(me.next + 1, W.Gates.Count) + "/" + W.Gates.Count); } else { hud.Left("الصيد " + caught); hud.Right("الوقت " + Mathf.CeilToInt(Mathf.Max(0, left))); }
            if (!Save.B.taught) { tipTime += dt; hud.Tip(tipTime < 7 ? "اسحب بإبهامك اليسار عشان توجّه الصقر" : tipTime < 14 ? "اضغط رفرف للسرعة، والدائرة البيضاء هي لياقته" : tipTime < 22 ? "انزل بزر انقضاض، بتوصل أعلى سرعة" : tipTime < 29 ? "الهواء الصاعد فوق الرمل بيرفعك وبيريّح صقرك" : ""); }
        }

        void Finish()
        {
            over = true; hud.gameObject.SetActive(false); if (Bot && NoSave) { Place = mode == Mode.Race ? Rank(me) : 0; return; } bool egg = Save.B.hasEgg && Save.B.eggLeft == 1; int level = Save.Mine.Level, open = Save.B.open; Transform root, b; Vector2 top = new Vector2(.5f, 1); Color sand = Ui.Sand; int won; bool extra = Ads.Ready; float tall = extra ? 660 : 520;
            if (mode == Mode.Race)
            {
                Place = Rank(me); int coins = won = Save.Raced(System.Array.IndexOf(Data.Courses, C), Place, me.done, me.hit); if (Place < 2) Sfx.Win(); else Sfx.Cry(); string[] t = { "الناموس لك!", "المركز الثاني", "المركز الثالث", "المركز الرابع" };
                b = Ui.Dialog(t[Place], tall, out root); Ui.Medals(b, top, new Vector2(0, -170), 3 - Place, 110); Ui.Label(b, top, new Vector2(0, -300), new Vector2(1000, 70), 54, "الوقت " + Ui.Clock(me.done) + "     الحلقات " + me.hit + "/" + W.Gates.Count, Color.white); Ui.Label(b, top, new Vector2(0, -372), new Vector2(1000, 80), 62, "ربحت " + coins + " عملة", sand);
            }
            else { int coins = won = Save.Lured(caught); if (caught > 2) Sfx.Win(); b = Ui.Dialog("انتهى التلواح", tall, out root); Ui.Label(b, top, new Vector2(0, -190), new Vector2(1000, 100), 82, "الصيد " + caught, Color.white); Ui.Label(b, top, new Vector2(0, -300), new Vector2(1000, 70), 54, "الثقة " + Save.Mine.trust + "/100     أفضل رقم " + Save.B.lureBest, Color.white); Ui.Label(b, top, new Vector2(0, -372), new Vector2(1000, 80), 62, "ربحت " + coins + " عملة", sand); }
            panel = root; string note = Save.Mine.Level > level ? Save.Mine.name + " وصل مستوى " + Save.Mine.Level + "!" : Save.B.open > open ? "انفتحت " + Data.Courses[Save.B.open - 1].name + "!" : egg ? "البيضة جاهزة تفقس!" : mode == Mode.Race && Place > 1 ? "درّب صقرك بالتلواح وارجع أقوى" : ""; Ui.Label(b, top, new Vector2(0, -452), new Vector2(1080, 70), 48, note, new Color(1, .78f, .36f));
            int i = Mathf.Max(0, System.Array.IndexOf(Data.Courses, C)); Vector2 low = new Vector2(.5f, 0); Ui.Btn(b, low, new Vector2(250, 40), new Vector2(460, 120), "مرة ثانية", 60, Ui.Gold, Ui.Ink, () => Ads.Break(() => App.Go(mode, i))); if (extra && won > 0) { Button twice = null; twice = Ui.Btn(b, low, new Vector2(0, 184), new Vector2(960, 104), "شاهد إعلان وضاعف الجائزة: +" + won, 48, Ui.Green, Color.white, () => { twice.gameObject.SetActive(false); Ads.Watch(ok => { if (!ok) return; Save.B.coins += won; Save.Write(); Sfx.Win(); if (b != null) Ui.Label(b, low, new Vector2(0, 184), new Vector2(960, 104), 52, "مبروك، وصلتك " + won + " عملة زيادة", sand); }); }); } Ui.Btn(b, low, new Vector2(-250, 40), new Vector2(460, 120), App.FromVillage ? "رجوع" : "القائمة", 60, Ui.Faint, Color.white, () => Ads.Break(() => { if (App.FromVillage) App.Go(Mode.Roam); else App.Go(Mode.Menu, 0, mode == Mode.Race ? "races" : "home"); }));
        }
        public static bool NoSave;
        void Pause()
        {
            if (over || paused) return; paused = true; Time.timeScale = 0; Transform b = Ui.Dialog("إيقاف", 440, out panel); Vector2 top = new Vector2(.5f, 1); int i = Mathf.Max(0, System.Array.IndexOf(Data.Courses, C));
            Ui.Btn(b, top, new Vector2(0, -180), new Vector2(620, 110), "كمّل", 60, Ui.Gold, Ui.Ink, () => { Destroy(panel.gameObject); paused = false; Time.timeScale = 1; }); Ui.Btn(b, top, new Vector2(0, -306), new Vector2(620, 110), "من البداية", 56, Ui.Faint, Color.white, () => App.Go(mode, i)); Ui.Btn(b, top, new Vector2(0, -432), new Vector2(620, 110), "القائمة", 56, Ui.Faint, Color.white, () => App.Go(Mode.Menu));
        }
        /// A phone call or another app stops the race.
        void OnApplicationPause(bool away) { if (away && clock > 0) Pause(); }
    }
}
