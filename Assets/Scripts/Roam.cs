using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Namoos
{
    /// Free part of the screen: drag to look around.
    public class LookPad : MonoBehaviour, IDragHandler { public Vector2 delta; public void OnDrag(PointerEventData e) { delta += e.delta * (1080f / Mathf.Max(1, Screen.height)); } }
    /// A tap on the large map gives the point that was touched.
    public class MapTap : MonoBehaviour, IPointerClickHandler { public System.Action<Vector2> go; public void OnPointerClick(PointerEventData e) { RectTransform r = (RectTransform)transform; Vector2 p; RectTransformUtility.ScreenPointToLocalPointInRectangle(r, e.position, e.pressEventCamera, out p); go(p - r.rect.center); } }
    public class Prey { public Transform go; public Vector3 p, home; public float turn, speed, back, beat, low; public int kind; public bool gone; public Transform[] wing = new Transform[2]; }

    /// The open village: walk, drive over the dunes, send the falcon from the glove, visit every place.
    public class Roam : MonoBehaviour
    {
        enum As { Foot, Car, Falcon }
        Course ground; static int knownAt; static bool known, wasCar; static Vector3 lastMan, lastCar; static float lastYaw, lastCarYaw; public static void Forget() { known = false; }
        As now = As.Foot; World W; Camera cam; List<Place> places; Place near; Transform ui, panel; ManModel man; Vector3 mp; float myaw, pace, camYaw, camPitch = 14, lookIdle, flapSound, bigTime, tip, engine, driven, cold; CarSim car; CarModel body; BirdSim sim; FalconModel bird; Transform seat, shade; bool home, paused, wasAir; readonly List<Prey> prey = new List<Prey>(); readonly List<Stroller> folk = new List<Stroller>(); Stroller nash; float hello; Vector3 camPos, camAim; System.Random rnd = new System.Random(3);
        Stick stick; Hold a, b; Image face, tank, ringArt, road; RectTransform seek; Text ringText, tipText; GameObject tipBox;  Button act, send; Text actText, sendText, aText, bText, speed, unit, task, big, coins; RectTransform map; readonly List<RectTransform> dots = new List<RectTransform>(); readonly List<Vector3> spots = new List<Vector3>(); RectTransform carDot; readonly Transform[] puff = new Transform[18]; readonly float[] puffAge = new float[18]; readonly float[] puffSize = new float[18]; int nextPuff; float puffTime; LookPad look;
        static readonly Color Dark = new Color(.10f, .07f, .12f, .58f); static readonly Vector2 Mid = new Vector2(.5f, .5f);
        public string State { get { return now.ToString(); } } public CarSim Car { get { return car; } } public Vector3 Man { get { return mp; } } public BirdSim Bird { get { return sim; } } public World Land { get { return W; } } public List<Place> Places { get { return places; } } public string Near { get { return near == null ? "" : near.go; } } public List<Prey> Birds { get { return prey; } }

        public void Begin()
        {
            ground = Data.Grounds[Mathf.Clamp(App.Where, 0, Data.Grounds.Length - 1)]; if (known && knownAt != App.Where) known = false; knownAt = App.Where; W = new World(ground); cam = Look.Apply(transform, ground.mood); W.Draw(transform); places = Village.Build(W, transform); Sfx.Begin(gameObject, false); Ride r = Data.RideOf(Save.B.ride); Tune t = Save.TuneOf(r.id); car = new CarSim(r, t); body = CarModel.Make(r, t, transform);
            mp = known ? lastMan : new Vector3(2.5f, 0, ground.hunt ? -4 : -6); myaw = known ? lastYaw : 0; car.p = known ? lastCar : new Vector3(-5.5f, 0, 6); car.h = car.way = known ? lastCarYaw : 0; car.p.y = W.Sand(car.p.x, car.p.z); mp.y = W.Sand(mp.x, mp.z); car.Step(0, 0, false, false, W);
            man = ManModel.Make(transform, Save.B.robe, Save.B.cloth, 1.15f, Save.B.wrap, !Save.B.noAgal, Save.B.face, true); man.carry = true; man.gameObject.name = "Player"; seat = new GameObject("Seat").transform; bird = FalconModel.Make(Save.Mine, Data.GearOf(Save.B.gear), seat, .62f); Hold2(man.Glove, false); shade = new Kit().Sheet(17, 2, (x, z) => { float q = -x * Mathf.PI / 8; return new Vector3(Mathf.Cos(q) * z, 0, Mathf.Sin(q) * z); }, (x, z) => new Color(.12f, .06f, .10f, z == 0 ? .5f : 0)).Make("Shade", transform, Kit.Glow, false).transform; shade.gameObject.SetActive(false);
            Color dust = Kit.Mix(W.C.sandHigh, Color.white, .25f); float[] thick = { .42f, .36f, .24f, .10f, 0 }; Mesh ball = new Kit().Sheet(17, 5, (x, z) => { float a = -x * Mathf.PI / 8; float h = Mathf.Sin(a) * z * .3f; return new Vector3(Mathf.Cos(a) * z * .3f, h < 0 ? h * .35f : h, 0); }, (x, z) => new Color(dust.r, dust.g, dust.b, thick[(int)z])).Mesh("Puff"); /* soft round cloud that always faces the eye */ for (int i = 0; i < puff.Length; i++) { puff[i] = Kit.Put(ball, "Puff", transform, Kit.Glow, false).transform; puff[i].gameObject.SetActive(false); }
            foreach (Place p in places) { p.at.y = W.Sand(p.at.x, p.at.z); Color c = p.dot; GameObject g = new Kit().Torus(1.6f, .10f, f => (int)(f * 12) % 2 == 0 ? c : Color.white, 28, 6).Make("Marker", transform, null, false); g.transform.localPosition = p.at + new Vector3(0, .12f, 0); g.transform.localRotation = Quaternion.Euler(90, 0, 0); }
            People(); Flocks(); Screen2(); camYaw = myaw; camPos = mp - Dir(camYaw) * 6 + Vector3.up * 3; camAim = mp + Vector3.up * 1.6f; if (known && wasCar) Swap(As.Car); else Swap(As.Foot); Show(0); if (ground.hunt && !known) Big(ground.name, 3); Welcome();
        }
        static Vector3 Dir(float yaw) { return new Vector3(Mathf.Sin(yaw * Mathf.Deg2Rad), 0, Mathf.Cos(yaw * Mathf.Deg2Rad)); }
        static float Yaw(Vector3 d) { return Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; }
        void Hold2(Transform at, bool calm) { home = true; seat.SetParent(at, false); seat.localPosition = new Vector3(0, FalconModel.SitHeight * .62f, 0); seat.localRotation = Quaternion.Euler(0, calm ? 0 : -8, 0); bird.transform.localPosition = Vector3.zero; bird.transform.localScale = Vector3.one * .62f; }

        void People()
        {
            if (ground.hunt) { float[] hx = { -5.6f, -2.2f, 7 }, hz = { 11.4f, 14.6f, 9 }, hy = { 45, 230, 200 }; for (int i = 0; i < 3; i++) { Stroller s = new Stroller { p = new Vector3(hx[i], 0, hz[i]), yaw = hy[i], man = ManModel.Make(transform, i, 1 + i, 1.12f, i == 1 ? 3 : i == 2 ? 4 : 1) }; s.man.Walk(0, i); folk.Add(s); } return; }
            nash = new Stroller { p = new Vector3(6.2f, 0, 2.5f), yaw = 225, man = ManModel.Make(transform, 0, 1, 1.15f, 1, true, ManModel.Nashmi) }; nash.man.gameObject.name = "Nashmi"; nash.man.Walk(0, 2); folk.Add(nash);
            float[] ax = { -8, 7, -7.5f, 8, 3, -3 }, az = { 52, 50, -20, -34, 64, -44 }, bz = { 6, -2, 36, 8, 34, -4 }; for (int i = 0; i < 6; i++) { Stroller s = new Stroller { a = new Vector3(ax[i], 0, az[i]), b = new Vector3(ax[i], 0, bz[i]), speed = 1.2f + i % 3 * .2f, man = ManModel.Make(transform, i + 1, i % 4, 1.1f + i % 2 * .06f, i % 3) }; s.p = Vector3.Lerp(s.a, s.b, .15f + i * .13f); s.man.Walk(0, i * 1.3f); folk.Add(s); }
            float[] sx = { 16.4f, 15.6f, 22.6f, 22.6f }, sz = { 23, 17, -13.5f, -28.5f }, yw = { 225, 320, -90, -90 }; for (int i = 0; i < 4; i++) { Stroller s = new Stroller { p = new Vector3(sx[i], 0, sz[i]), yaw = yw[i], man = ManModel.Make(transform, i, 1 - i % 2, 1.12f) }; s.man.Walk(0, i); folk.Add(s); }
        }
        void Flocks()
        {
            // pigeon, sandgrouse, farm-raised houbara: back, dark, belly, size, speed, height
            Color[,] c = { { Data.Hex(0x8FA0B2), Data.Hex(0x56677C), Data.Hex(0xE9EDF0) }, { Data.Hex(0xC99A5B), Data.Hex(0x6E4A2C), Data.Hex(0xF0D9A8) }, { Data.Hex(0xB98F5F), Data.Hex(0x3A2C24), Data.Hex(0xF7F1E4) } }; float[] size = { 1.9f, 1.9f, 3.1f }, fast = { 9, 12, 10.5f }, low = { 12, 9, 4.5f };
            string plan = ground.hunt ? ground.birds : "pppp"; float[] hx = { 0, 210, -230, 60 }, hz = { 165, 90, -120, -250 }; for (int f = 0; f < 4; f++)
            {
                int k = plan[f] == 'h' ? 2 : plan[f] == 's' ? 1 : 0, many = k == 2 ? 3 : 5;
                for (int i = 0; i < many; i++) { Prey p = new Prey { kind = k, low = low[k], home = new Vector3(hx[f], 0, hz[f]), turn = i * 72 + f * 20, speed = fast[k] + (float)rnd.NextDouble() * 3, beat = i }; GameObject o = Props.Bird(k, 0, c[k, 0], c[k, 1], c[k, 2], transform); o.transform.localScale = Vector3.one * size[k]; for (int q = 0; q < 2; q++) { p.wing[q] = Props.Bird(k, q + 1, c[k, 0], c[k, 1], c[k, 2], o.transform).transform; p.wing[q].localPosition = new Vector3((q == 0 ? 1 : -1) * .10f, .06f, .10f); } p.go = o.transform; Fresh(p); prey.Add(p); }
            }
        }
        void Fresh(Prey p) { float q = p.turn * Mathf.Deg2Rad, d = 16 + (float)rnd.NextDouble() * 22; p.p = p.home + new Vector3(Mathf.Sin(q) * d, 0, Mathf.Cos(q) * d); p.p.y = W.Ground(p.p.x, p.p.z) + p.low + (float)rnd.NextDouble() * p.low * .6f; p.gone = false; p.go.gameObject.SetActive(true); }

        // ---- screen ---------------------------------------------------------------------------------------------------
        void Screen2()
        {
            ui = Ui.Screen("RoamHud"); Vector4 m = Ui.Safe + new Vector4(50, 40, 50, 30); RectTransform lr = Ui.Box("Look", ui, Vector2.zero, Vector2.zero, new Vector2(Ui.Wide, 1080)); Ui.Pic(lr, null, new Color(0, 0, 0, 0), true); look = lr.gameObject.AddComponent<LookPad>();
            RectTransform pad = Ui.Box("StickArea", ui, Vector2.zero, Vector2.zero, new Vector2(Ui.Wide * .42f, 640)); Ui.Pic(pad, null, new Color(0, 0, 0, 0), true); stick = pad.gameObject.AddComponent<Stick>(); stick.home = new Vector2(m.x + 180, m.y + 180); RectTransform ring = Ui.Box("Ring", pad, Vector2.zero, stick.home, new Vector2(310, 310)); ring.pivot = Mid; Ui.Pic(ring, Ui.Disc, new Color(.10f, .07f, .12f, .38f), false); RectTransform knob = Ui.Box("Knob", ring, Mid, Vector2.zero, new Vector2(132, 132)); Ui.Pic(knob, Ui.Disc, new Color(1, .93f, .76f, .92f), false); stick.ring = ring; stick.knob = knob;
            a = Round("A", new Vector2(-m.z, m.y), 270, new Color(.93f, .60f, .12f, .92f), out aText); b = Round("B", new Vector2(-m.z - 290, m.y), 200, new Color(.62f, .12f, .22f, .90f), out bText); RectTransform t = Ui.Box("Tank", a.transform, Mid, Vector2.zero, new Vector2(244, 244)); tank = Ui.Pic(t, Ui.RingArt, Color.white, false); tank.type = Image.Type.Filled; tank.fillMethod = Image.FillMethod.Radial360; tank.fillOrigin = 2;
            act = Ui.Btn(ui, new Vector2(1, 0), new Vector2(-m.z, m.y + 296), new Vector2(490, 116), "", 54, Ui.Gold, Ui.Ink, Act); actText = act.transform.GetComponentInChildren<Text>(); send = Ui.Btn(ui, new Vector2(1, 0), new Vector2(-m.z, m.y + 430), new Vector2(490, 104), "", 50, new Color(.12f, .45f, .50f, .95f), Color.white, Send); sendText = send.transform.GetComponentInChildren<Text>();
            speed = Ui.Label(ui, new Vector2(.5f, 0), new Vector2(0, m.y + 40), new Vector2(400, 110), 100, "", Color.white, TextAnchor.MiddleCenter, true); unit = Ui.Label(ui, new Vector2(.5f, 0), new Vector2(0, m.y), new Vector2(300, 46), 36, "كم/س", Ui.Sand, TextAnchor.MiddleCenter, true); big = Ui.Label(ui, Mid, new Vector2(0, 210), new Vector2(1500, 200), 120, "", new Color(1, .86f, .40f), TextAnchor.MiddleCenter, true);
            Image q = Ui.Panel("Task", ui, new Vector2(.5f, 1), new Vector2(0, -m.w), new Vector2(780, 92), Dark); q.raycastTarget = false; task = Ui.Label(q.transform, Mid, new Vector2(0, 6), new Vector2(760, 80), 46, "", Color.white); RectTransform rr = Ui.Box("RoadBack", q.transform, new Vector2(.5f, 0), new Vector2(0, 8), new Vector2(700, 8)); Ui.Pic(rr, null, new Color(1, 1, 1, .18f), false); RectTransform rf = Ui.Box("Road", rr, Mid, Vector2.zero, new Vector2(700, 8)); road = Ui.Pic(rf, Ui.Round, Ui.Gold, false); road.type = Image.Type.Filled; road.fillMethod = Image.FillMethod.Horizontal; road.fillOrigin = 1;
            Image c = Ui.Panel("Coins", ui, new Vector2(1, 1), new Vector2(-m.z, -m.w), new Vector2(270, 92), Dark); c.raycastTarget = false; Ui.Pic(Ui.Box("Coin", c.transform, new Vector2(0, .5f), new Vector2(20, 0), new Vector2(50, 50)), Ui.Disc, Ui.Gold, false); coins = Ui.Label(c.transform, new Vector2(0, .5f), new Vector2(84, 0), new Vector2(180, 86), 50, "", Ui.Sand, TextAnchor.MiddleLeft);
            Ui.Btn(ui, new Vector2(1, 1), new Vector2(-m.z, -m.w - 106), new Vector2(270, 84), "القائمة", 44, Dark, Color.white, Pause);
            // small map: the player is always in the middle and looks up
            map = Ui.MapDisc(ui, new Vector2(0, 1), new Vector2(m.x, -m.w), 290, W.Land, Zoom, out land); Button open = map.gameObject.AddComponent<Button>(); open.targetGraphic = map.gameObject.GetComponent<Image>(); open.onClick.AddListener(BigMap); Ui.Label(ui, new Vector2(0, 1), new Vector2(m.x, -m.w - 296), new Vector2(290, 40), 30, "اكبس للخريطة", Color.white, TextAnchor.MiddleCenter, true);
            RectTransform wr = Ui.Box("Way", ui, new Vector2(.5f, 1), new Vector2(0, -m.w - 104), new Vector2(420, 70)); wayBox = wr.gameObject; Image wi = Ui.Pic(wr, Ui.Round, Dark, false); wayText = Ui.Label(wr, Mid, new Vector2(-24, 0), new Vector2(340, 66), 38, "", Ui.Sand); wayArrow = Ui.Box("Arrow", wr, new Vector2(1, .5f), new Vector2(-10, 0), new Vector2(54, 54)); wayArrow.pivot = Mid; wayArrow.anchoredPosition = new Vector2(-40, 0); Ui.Pic(wayArrow, Ui.Arrow, Ui.Gold, false); goalDot = Dot(Vector3.zero, new Color(1, .25f, .75f), 26); goalAt = dots.Count - 1; wayBox.SetActive(false); goalDot.gameObject.SetActive(false);
            Image tb = Ui.Panel("Tip", ui, new Vector2(.5f, 1), new Vector2(0, -m.w - 186), new Vector2(1020, 84), new Color(.42f, .06f, .18f, .86f)); tb.raycastTarget = false; tipBox = tb.gameObject; tipText = Ui.Label(tb.transform, Mid, Vector2.zero, new Vector2(1000, 80), 42, "", Color.white); tipBox.SetActive(false);
            seek = Ui.Box("Target", ui, Mid, Vector2.zero, new Vector2(150, 150)); seek.pivot = Mid; ringArt = Ui.Pic(seek, Ui.RingArt, Ui.Gold, false); ringText = Ui.Label(seek, new Vector2(.5f, 0), new Vector2(0, -52), new Vector2(260, 50), 40, "", Color.white, TextAnchor.MiddleCenter, true); seek.gameObject.SetActive(false);
            foreach (Place p in places) Dot(p.at, p.dot, 24); Vector3 lastHome = new Vector3(9999, 0, 0); foreach (Prey q0 in prey) if ((q0.home - lastHome).magnitude > 1) { lastHome = q0.home; Dot(q0.home, new Color(.55f, .75f, .95f), 20); } carDot = Dot(car.p, Color.white, 22); Ui.Pic(Ui.Box("Me", map, Mid, Vector2.zero, new Vector2(46, 46)), Ui.Arrow, Ui.Night, false);
        }
        const float Zoom = .62f; RectTransform land, goalDot, wayArrow; GameObject wayBox, pillar; Text wayText; int goalAt; bool hasGoal; Vector3 goal; string goalName = "";
        /// Sets where the player wants to go: a dot on the map, an arrow at the top and a pillar of light on the sand.
        public void Goal(Vector3 at, string name)
        {
            at.y = W.Ground(at.x, at.z); goal = at; goalName = name; hasGoal = true; spots[goalAt] = at; goalDot.gameObject.SetActive(true); wayBox.SetActive(true); if (pillar == null) pillar = new Kit().Sheet(17, 2, (x, z) => { float q = x * Mathf.PI / 8; return new Vector3(Mathf.Cos(q) * 1.6f, z * 70, Mathf.Sin(q) * 1.6f); }, (x, z) => new Color(1, .45f, .80f, z == 0 ? .55f : 0)).Make("Pillar", transform, Kit.Glow, false); pillar.transform.localPosition = at; pillar.SetActive(true);
        }
        void NoGoal() { hasGoal = false; goalDot.gameObject.SetActive(false); wayBox.SetActive(false); if (pillar != null) pillar.SetActive(false); }
        public bool HasGoal { get { return hasGoal; } }
        /// The whole land on one page. The game waits while it is open.
        public void BigMap()
        {
            if (paused) return; paused = true; Time.timeScale = 0; Sfx.Engine(gameObject, 0, 0); panel = Ui.Screen("BigMap"); panel.GetComponent<Canvas>().sortingOrder = 5; RectTransform dim = Ui.Box("Dim", panel, Mid, Vector2.zero, Vector2.zero); dim.anchorMin = Vector2.zero; dim.anchorMax = Vector2.one; Ui.Pic(dim, null, new Color(.10f, .06f, .12f, .86f), true); Vector4 m = Ui.Safe + new Vector4(56, 44, 56, 36);
            const float size = 940, k = size / (World.Half * 2); RectTransform f = Ui.Box("Frame", panel, Mid, new Vector2(-170, 0), new Vector2(size + 24, size + 24)); Ui.Pic(f, Ui.Round, Ui.Night, false); RectTransform b = Ui.Box("BigLand", f, Mid, Vector2.zero, new Vector2(size, size)); Ui.Pic(b, W.Land, Color.white, true); b.gameObject.AddComponent<MapTap>().go = p => { Goal(new Vector3(p.x / k, 0, p.y / k), "وجهتك"); CloseMap(); };
            Vector3 last = new Vector3(9999, 0, 0); foreach (Prey q in prey) if ((q.home - last).magnitude > 1) { last = q.home; RectTransform r = Mark(b, q.home, k, 30, new Color(.35f, .62f, .92f)); Ui.Label(r, new Vector2(.5f, 0), new Vector2(0, -40), new Vector2(200, 38), 28, Data.Birds[q.kind], Color.white, TextAnchor.MiddleCenter, true); }
            foreach (Place p in places) Mark(b, p.at, k, 20, p.dot); if (hasGoal) Mark(b, goal, k, 34, new Color(1, .25f, .75f)); if (now != As.Car) Mark(b, car.p, k, 24, Color.white); Vector3 me = now == As.Car ? car.p : now == As.Falcon ? sim.p : mp; RectTransform you = Ui.Box("You", b, Mid, new Vector2(me.x, me.z) * k, new Vector2(54, 54)); Ui.Pic(you, Ui.Arrow, new Color(.80f, .10f, .16f), false); you.localRotation = Quaternion.Euler(0, 0, -(now == As.Car ? car.h : now == As.Falcon ? sim.yaw : myaw));
            Vector2 tr = Vector2.one; Ui.Btn(panel, tr, new Vector2(-m.z, -m.w), new Vector2(400, 96), "إغلاق", 50, Ui.Gold, Ui.Ink, CloseMap); Ui.Label(panel, tr, new Vector2(-m.z, -m.w - 104), new Vector2(400, 60), 36, "وين رايح؟", Ui.Sand); float y = -m.w - 166; foreach (Place p in places) { Place q = p; Ui.Btn(panel, tr, new Vector2(-m.z, y), new Vector2(400, 70), p.name, 38, Ui.Faint, Color.white, () => { Goal(q.at, q.name); CloseMap(); }); y -= 78; } if (hasGoal) Ui.Btn(panel, tr, new Vector2(-m.z, y), new Vector2(400, 70), "امسح الوجهة", 38, Ui.Maroon, Color.white, () => { NoGoal(); CloseMap(); });
            Ui.Label(panel, BL2, new Vector2(m.x, m.y), new Vector2(380, 150), 32, "اكبس أي مكان\nعلى الخريطة\nوبتصير وجهتك", Ui.Cream);
        }
        static readonly Vector2 BL2 = Vector2.zero;
        static RectTransform Mark(Transform b, Vector3 at, float k, float s, Color c) { RectTransform r = Ui.Box("Mark", b, Mid, new Vector2(at.x, at.z) * k, new Vector2(s, s)); Ui.Pic(r, Ui.Disc, new Color(.12f, .07f, .14f), false); Ui.Pic(Ui.Box("In", r, Mid, Vector2.zero, new Vector2(s - 7, s - 7)), Ui.Disc, c, false); return r; }
        void CloseMap() { Destroy(panel.gameObject); paused = false; Time.timeScale = 1; }
        RectTransform Dot(Vector3 at, Color c, float s) { RectTransform r = Ui.Box("Dot", map, Mid, Vector2.zero, new Vector2(s, s)); Ui.Pic(r, Ui.Disc, c, false); dots.Add(r); spots.Add(at); return r; }
        Hold Round(string n, Vector2 pos, float size, Color c, out Text t) { RectTransform r = Ui.Box(n, ui, new Vector2(1, 0), pos, new Vector2(size, size)); Image f = Ui.Pic(r, Ui.Disc, c, true); f.raycastPadding = new Vector4(-12, -30, -12, -12); Hold k = r.gameObject.AddComponent<Hold>(); k.face = f; k.off = c; k.on = Kit.Mix(c, Color.white, .3f); t = Ui.Label(r, Mid, Vector2.zero, new Vector2(size, 90), size > 220 ? 60 : 46, "", Color.white, TextAnchor.MiddleCenter, true); return k; }
        static void Say(Text t, string s) { s = Ar.Fix(s); if (t.text != s) t.text = s; }
        void Big(string s, float sec = 1.6f) { Say(big, s); bigTime = sec; }
        void Happen(string on, int n = 1) { int c = Save.Happen(on, n); if (c > 0) { Sfx.Win(); Buzz.Soft(); Big("نجحت!  +" + c, 2.6f); } }

        void Swap(As to)
        {
            now = to; bool foot = to == As.Foot, ride = to == As.Car; man.gameObject.SetActive(!ride); if (home) { if (ride) Hold2(body.Seat, true); else Hold2(man.Glove, false); } man.carry = foot && home; Say(aText, foot ? "اركض" : ride ? "بنزين" : "رفرف"); Say(bText, ride ? "فرامل" : "انقضاض"); b.gameObject.SetActive(!foot); tank.gameObject.SetActive(to == As.Falcon); speed.gameObject.SetActive(!foot); unit.gameObject.SetActive(!foot); shade.gameObject.SetActive(to == As.Falcon); a.held = b.held = false; lookIdle = 9;
        }
        /// The big button: get in, get out, or enter a place.
        void Act()
        {
            if (paused) return; if (now == As.Falcon) { near = null; cold = 0; if (!returning) Call(); else if (CanStay) returning = false; return; } if (now == As.Car) { if (Mathf.Abs(car.v) > 5) return; if (near != null) { Enter(); return; } Vector3 s = new Vector3(car.Forward.z, 0, -car.Forward.x); mp = car.p - s * 2.2f; W.Push(ref mp.x, ref mp.z, .4f); mp.y = W.Sand(mp.x, mp.z); myaw = car.h; car.v = 0; Swap(As.Foot); return; }
            if (near != null) Enter(); else if (CarNear) { Swap(As.Car); Happen("car"); }
        }
        bool CarNear { get { Vector3 d = car.p - mp; d.y = 0; return d.magnitude < 4.6f; } }
        bool returning;
        void Call() { returning = true; strike = null; homeT = 0; landT = -1; Say(sendText, ""); }
        void Send()
        {
            if (paused || now != As.Foot || !home || cold > 0) return; Falcon f = Save.Mine; sim = new BirdSim(f.Speed, f.Stamina, f.Agility); sim.p = man.Glove.position + new Vector3(0, .6f, 0); sim.yaw = myaw; sim.pitch = 18; sim.v = 15; home = false; returning = false; strike = mark = null; landT = -1; seat.SetParent(transform, false); seat.localPosition = Vector3.zero; seat.localRotation = Quaternion.identity; bird.transform.localScale = Vector3.one * 1.35f; Swap(As.Falcon); Sfx.Cry(); Happen("release");
        }
        void Back() { returning = false; landT = -1; strike = mark = null; Drop(); Buzz.Soft(); cold = 1.2f; Sfx.Flap(); Hold2(man.Glove, false); Swap(As.Foot); camYaw = myaw; Happen("back"); Save.Write(); }
        void Enter() { Keep(); App.FromVillage = true; if (near.go == "market") Save.Happen("market"); Save.Write(); if (near.go == "lure") App.Go(Mode.Lure, 0); else App.Go(Mode.Menu, 0, near.go); }
        void Keep() { known = true; wasCar = now == As.Car; lastCar = car.p; lastCarYaw = car.h; lastMan = wasCar ? car.p + new Vector3(2.4f, 0, 0) : mp; lastYaw = myaw; }
        void Pause()
        {
            if (paused) return; paused = true; Time.timeScale = 0; Sfx.Engine(gameObject, 0, 0); Transform d = Ui.Dialog(ground.name, 690, out panel); Vector2 top = new Vector2(.5f, 1); Ui.Btn(d, top, new Vector2(0, -180), new Vector2(620, 110), "كمّل", 60, Ui.Gold, Ui.Ink, () => { Destroy(panel.gameObject); paused = false; Time.timeScale = 1; });
            Ui.Btn(d, top, new Vector2(0, -306), new Vector2(620, 110), ground.hunt ? "رجّعني للمخيم" : "رجّعني للقرية", 52, Ui.Faint, Color.white, () => { Forget(); App.Go(Mode.Roam); }); Ui.Btn(d, top, new Vector2(0, -432), new Vector2(620, 110), "الشاشة الرئيسية", 50, Ui.Faint, Color.white, () => { Keep(); App.FromVillage = false; Save.Write(); App.Go(Mode.Menu); }); Ui.Btn(d, top, new Vector2(0, -558), new Vector2(620, 110), "كيف ألعب", 50, Ui.Faint, Color.white, () => { Keep(); App.FromVillage = true; Save.Write(); App.Go(Mode.Menu, 0, "how"); });
        }
        void OnApplicationPause(bool away) { if (away) Pause(); }

        // ---- every moment ---------------------------------------------------------------------------------------------
        static bool Key(KeyCode x, KeyCode y) { return Input.GetKey(x) || Input.GetKey(y); }
        void Update()
        {
            if (paused) return; if (Input.GetKeyDown(KeyCode.Escape)) { Pause(); return; } if (Input.GetKeyDown(KeyCode.E)) Act(); if (Input.GetKeyDown(KeyCode.F)) Send(); if (Input.GetKeyDown(KeyCode.M)) { BigMap(); return; } float dt = Mathf.Min(.05f, Time.deltaTime); Vector2 k = new Vector2((Key(KeyCode.RightArrow, KeyCode.D) ? 1 : 0) - (Key(KeyCode.LeftArrow, KeyCode.A) ? 1 : 0), (Key(KeyCode.UpArrow, KeyCode.W) ? 1 : 0) - (Key(KeyCode.DownArrow, KeyCode.S) ? 1 : 0)); bool keys = k.x != 0 || k.y != 0; if (!keys) k = stick.v; bool A = a.held || Input.GetKey(KeyCode.LeftShift), B = b.held || Input.GetKey(KeyCode.Space);
            if (now == As.Car && keys) { A |= k.y > 0; B |= k.y < 0; } Step(dt, k, A, B); Show(dt);
        }
        public void Step(float dt, Vector2 k, bool A, bool B)
        {
            cold = Mathf.Max(0, cold - dt); int n = Mathf.Max(1, Mathf.CeilToInt(dt / .017f)); float d = dt / n;
            if (now == As.Foot) { float m = Mathf.Min(1, k.magnitude), want = m < .1f ? 0 : A ? 7.2f : 3.4f * m; pace = Mathf.Lerp(pace, want, 1 - Mathf.Exp(-dt * 9)); if (m > .1f) { float to = camYaw + Mathf.Atan2(k.x, k.y) * Mathf.Rad2Deg; myaw += Mathf.DeltaAngle(myaw, to) * (1 - Mathf.Exp(-dt * 11)); } Vector3 f = Dir(myaw) * (pace * dt); float x = mp.x + f.x, z = mp.z + f.z; W.Push(ref x, ref z, .42f); Vector3 q = new Vector3(x - car.p.x, 0, z - car.p.z); if (q.magnitude < 1.9f) { q = q.normalized * 1.9f; x = car.p.x + q.x; z = car.p.z + q.z; } float r = Mathf.Sqrt(x * x + z * z); if (r > 560) { x *= 560 / r; z *= 560 / r; } mp = new Vector3(x, W.Sand(x, z), z); } else pace = 0;
            for (int i = 0; i < n; i++)
            {
                if (now == As.Car) { Yield(); Vector3 old = car.p; car.Step(d, k.x, A, B, W); driven += (car.p - old).magnitude; } else if (car.v != 0 || car.air) car.Step(d, 0, false, false, W);
                if (now == As.Falcon) { Vector3 hand = man.Glove.position + new Vector3(0, .5f, 0); if (returning) { if (Home(d, hand)) { Back(); break; } } else { Track(d, k, B); if (strike != null) Chase(d); else sim.Step(d, Steer(k, A, B), W); Hunt(); } carryT += d; }
            }
            if (driven > 25) { int v = (int)driven; driven -= v; Happen("drive", v); } if (now == As.Falcon && !returning && (sim.p - mp).magnitude > 420) Call();
            foreach (Prey p in prey) Fly(p, dt); foreach (Stroller s in folk) Stroll(s, dt); Greet(dt); Vector3 me = now == As.Car ? car.p : mp; near = null; if (now != As.Falcon) foreach (Place p in places) if ((p.at - me).magnitude < (now == As.Car ? 5 : 3.2f)) near = p;
        }
        /// The Nashmi turns to whoever comes near and greets him once in a while.
        void Greet(float dt) { if (nash == null) return; hello -= dt; Vector3 d = mp - nash.p; d.y = 0; if (now != As.Foot || d.magnitude > 5) return; nash.yaw += Mathf.DeltaAngle(nash.yaw, Yaw(d)) * (1 - Mathf.Exp(-dt * 4)); if (hello <= 0) { hello = 45; Big("نشمي: يا هلا بالنشامى!", 3); } }
        Wish Steer(Vector2 k, bool A, bool B) { Wish w = new Wish { x = k.x, y = Save.B.invert ? -k.y : k.y, flap = A, dive = B }; if (Save.B.noAssist) return w; Prey p = mark ?? Close(sim.p, 90); if (p == null) return w; Wish q = sim.Aim(p.p, 1); if (w.x * q.x >= 0) w.x = Mathf.Clamp(w.x + q.x * .4f, -1, 1); if (!w.dive && w.y * q.y >= 0) w.y = Mathf.Clamp(w.y + q.y * .4f, -1, 1); return w; }
        public Prey Close(Vector3 to, float max) { Prey best = null; foreach (Prey p in prey) { if (p.gone) continue; float d = (p.p - to).magnitude; if (d < max) { max = d; best = p; } } return best; }
        /// A catch is a puff of feathers and coins; nothing is hurt on the screen.
        void Hunt() { if (carried != null) return; Prey p = Close(sim.p, Reach); if (p == null) return; Drop(); p.gone = true; p.back = 45; carried = p; carryT = 0; strike = mark = null; Buzz.Strong(); for (int i = 0; i < 5; i++) Puff(p.p + new Vector3((float)rnd.NextDouble() - .5f, (float)rnd.NextDouble() - .5f, (float)rnd.NextDouble() - .5f) * 1.6f, .8f); Sfx.Ding(); Sfx.Flap(); Save.Caught(p.kind); Big((p.kind == 2 ? "حبارى! ترقّمت وبتنطلق  +" : p.kind == 1 ? "قطا!  +" : "صدت حمامة!  +") + Save.Worth[p.kind], 1.6f); Happen("catch"); sim.stamina = Mathf.Min(1, sim.stamina + .3f); }
        // ---- the hunt -------------------------------------------------------------------------------------------------
        Prey mark, strike, carried; float strikeT, carryT, homeT, landT = -1; bool ready; Vector3 landFrom;
        /// The first birds are slow and easy to take; after ten catches they fly at full speed.
        static float Ease { get { int n = Catches; return n < 3 ? .55f : n < 10 ? .78f : 1; } }
        static float Reach { get { int n = Catches; return n < 3 ? 5 : n < 10 ? 4.2f : 3.4f; } }
        static int Catches { get { int n = 0; foreach (int c in Save.B.caught) n += c; return n; } }
        public Prey Target { get { return mark; } } public bool Ready { get { return ready; } } public bool Returning { get { return returning; } } public Prey Carried { get { return carried; } }
        /// Chooses the bird in front of the falcon and starts the strike when the dive button is pressed near it.
        void Track(float dt, Vector2 k, bool dive)
        {
            if (carried != null) { if (carryT > 2.4f) Drop(); mark = strike = null; ready = false; return; } if (strike != null) { strikeT += dt; if (strikeT > 4 || strike.gone) strike = null; else return; } Prey best = null; float low = 9999; foreach (Prey p in prey) { if (p.gone) continue; Vector3 d = p.p - sim.p; float far = d.magnitude; if (far > 260) continue; float s = far + Vector3.Angle(sim.Forward, d) * 1.2f - (p == mark ? 14 : 0); if (s < low) { low = s; best = p; } }
            mark = best; bool now2 = false; if (best != null) { Vector3 d = best.p - sim.p; now2 = d.magnitude < 48 && Vector3.Angle(sim.Forward, d) < 42; } if (now2 && !ready) Buzz.Light(); ready = now2; if (ready && dive && !Save.B.noAssist) { strike = best; strikeT = 0; Sfx.Cry(); }
        }
        /// The strike: the falcon follows the bird by itself, fast and with wide open turns.
        void Chase(float dt)
        {
            Vector3 d = strike.p + Dir(strike.turn) * Mathf.Min(6, (strike.p - sim.p).magnitude * .25f) - sim.p; float flat = Mathf.Sqrt(d.x * d.x + d.z * d.z); sim.diving = true; sim.flapping = false; float turn = Mathf.DeltaAngle(sim.yaw, Yaw(d)); sim.yaw += Mathf.Clamp(turn, -260 * dt, 260 * dt); sim.roll = Mathf.Lerp(sim.roll, Mathf.Clamp(turn, -40, 40), 1 - Mathf.Exp(-dt * 6)); sim.pitch = Mathf.Lerp(sim.pitch, Mathf.Clamp(Mathf.Atan2(d.y, Mathf.Max(.5f, flat)) * Mathf.Rad2Deg, -75, 60), 1 - Mathf.Exp(-dt * 12)); sim.v = Mathf.MoveTowards(sim.v, 31, 26 * dt); sim.p += sim.Forward * (sim.v * dt); float g = W.Ground(sim.p.x, sim.p.z) + 1.2f; if (sim.p.y < g) sim.p.y = g;
        }
        bool CanStay { get { return landT < 0 && (sim.p - mp).magnitude < 380; } }
        /// The way back. Near the glove the falcon glides in; it can never circle for ever. True when it sits.
        bool Home(float dt, Vector3 hand)
        {
            homeT += dt; Vector3 d = hand - sim.p; if (landT < 0)
            {
                if (d.magnitude < 16 || homeT > 9 && d.magnitude < 60) { landT = 0; landFrom = sim.p; } else if (homeT > 9) { Vector3 o = -d; o.y = 0; o = o.magnitude < 1 ? Vector3.back : o.normalized; sim.p = hand + o * 34 + Vector3.up * 9; sim.yaw = Yaw(-o); sim.pitch = -8; sim.v = 18; camPos = sim.p + o * 5 + Vector3.up * 2; homeT = 5; return false; } else { sim.Step(dt, sim.Aim(hand, .2f), W); return false; }
            }
            landT += dt / Mathf.Clamp((landFrom - hand).magnitude / 15, .7f, 2.2f); float t = Mathf.Clamp01(landT), s = t * t * (3 - 2 * t); sim.p = Vector3.Lerp(landFrom, hand, s) + Vector3.up * (Mathf.Sin(t * Mathf.PI) * 1.1f); if (d.magnitude > .8f) sim.yaw += Mathf.DeltaAngle(sim.yaw, Yaw(d)) * (1 - Mathf.Exp(-dt * 7)); sim.roll = Mathf.Lerp(sim.roll, 0, 1 - Mathf.Exp(-dt * 6)); sim.pitch = Mathf.Lerp(sim.pitch, 24 * t, 1 - Mathf.Exp(-dt * 6)); sim.v = Mathf.Lerp(sim.v, 5, 1 - Mathf.Exp(-dt * 3)); sim.flapping = true; sim.diving = false; return landT >= 1;
        }
        /// The bird leaves the claws again in a puff of feathers.
        void Drop() { if (carried == null) return; Puff(carried.go.localPosition, .9f); carried.go.gameObject.SetActive(false); carried = null; }
        void Carry(float dt) { if (carried == null) return; if (carryT > 2.4f) { Drop(); return; } carried.go.localPosition = sim.p - Quaternion.Euler(-sim.pitch, sim.yaw, 0) * new Vector3(0, .62f, .05f); carried.go.localRotation = Quaternion.Euler(0, sim.yaw, 0); for (int i = 0; i < 2; i++) carried.wing[i].localRotation = Quaternion.Euler(0, 0, (i == 0 ? 1 : -1) * -62); }

        // ---- the teacher ----------------------------------------------------------------------------------------------
        Transform pulse; float beat;
        static Quest Task { get { return Data.Quests[Mathf.Clamp(Save.B.quest, 0, Data.Quests.Length - 1)]; } }
        /// One short sentence: what to do now. Also chooses the button that beats.
        string Teach(out Transform press)
        {
            press = null; if (now == As.Falcon && returning) return landT >= 0 ? "" : "الصقر راجع لإيدك"; string on = Task.on; bool foot = now == As.Foot, ride = now == As.Car;
            if (on == "car") { if (ride) return ""; if (foot && CarNear) { press = act.transform; return "اضغط «اركب السيارة»"; } return foot ? "اسحب بإبهامك اليسار وامشِ للسيارة مع السهم" : ""; }
            if (on == "drive") { if (ride) { press = a.transform; return "اضغط بنزين، ووجّه السيارة بإبهامك اليسار"; } if (foot && CarNear) press = act.transform; return foot ? "ارجع لسيارتك واركبها" : ""; }
            if (on == "release" || on == "catch" && now != As.Falcon || on == "back" && now != As.Falcon) { if (ride) { bool slow = Mathf.Abs(car.v) < 5; press = slow ? act.transform : b.transform; return slow ? "اضغط «انزل»" : "اضغط فرامل ووقّف السيارة"; } press = send.transform; return "اضغط «أطلق الصقر»"; }
            if (on == "catch") { if (strike != null) return "الصقر لاحق الطير"; if (carried != null) return "صدت! دوّر على الطير الثاني"; if (mark == null) return "وجّه الصقر بإبهامك اليسار ودوّر على الطيور"; if (ready) { press = b.transform; return "هلأ! اضغط «انقضاض»"; } press = a.transform; return "خلي الدائرة قدامك، واضغط «رفرف» وقرّب"; }
            if (on == "back") { press = act.transform; return "اضغط «ارجع لإيدي»"; } return "";
        }
        /// Where the task wants the player, when he did not choose a place himself.
        bool Lead(out Vector3 at, out string name)
        {
            at = Vector3.zero; name = ""; string on = Task.on; if (now == As.Falcon && (returning || on == "back")) { at = mp; name = "إيدك"; return true; } if (now == As.Foot && (on == "car" || on == "drive")) { at = car.p; name = "سيارتك"; return true; }
            if (on == "catch" && now == As.Falcon) { Prey p = mark ?? Close(sim.p, 9999); if (p == null) return false; at = p.p; name = Data.Birds[p.kind]; return true; }
            string go = on == "market" ? "market" : on == "tune" ? "garage" : on == "travel" ? "hunt" : on == "win" ? "races" : ""; if (go != "" && now != As.Falcon) foreach (Place p in places) if (p.go == go) { at = p.at; name = p.name; return true; } return false;
        }
        void Guide(float dt, Vector3 me, float yaw)
        {
            Transform press; string s = Teach(out press); if (tipBox.activeSelf != (s != "")) tipBox.SetActive(s != ""); if (s != "") Say(tipText, s); if (pulse != press) { if (pulse != null) pulse.localScale = Vector3.one; pulse = press; } beat += dt; if (pulse != null) pulse.localScale = Vector3.one * (1.04f + Mathf.Sin(beat * 7) * .05f);
            Vector3 at; string name; bool lead = !hasGoal && Lead(out at, out name); if (hasGoal) { at = goal; name = goalName; } else if (!lead) { at = Vector3.zero; name = ""; } else Lead(out at, out name); bool on = hasGoal || lead; if (wayBox.activeSelf != on) { wayBox.SetActive(on); goalDot.gameObject.SetActive(on); }
            if (on) { spots[goalAt] = at; Vector3 g = at - me; g.y = 0; wayArrow.localRotation = Quaternion.Euler(0, 0, -Mathf.DeltaAngle(yaw, Yaw(g))); Say(wayText, name + "  " + Mathf.RoundToInt(g.magnitude) + " م"); if (hasGoal && g.magnitude < (now == As.Car ? 7 : 3.5f) && now != As.Falcon) { NoGoal(); Big("وصلت", 1.2f); } } road.fillAmount = (Mathf.Min(Save.B.quest, Data.Quests.Length - 1) + (Task.need > 1 ? Save.B.questDone / (float)Task.need : 0)) / (Data.Quests.Length - 1);
            Prey m = strike ?? mark; bool see = now == As.Falcon && !returning && m != null && carried == null; Vector2 p = Vector2.zero; if (see) { Vector3 l = Quaternion.Inverse(cam.transform.rotation) * (m.p - cam.transform.position); if (l.z < 1) see = false; else { float h = Mathf.Tan(cam.fieldOfView * .5f * Mathf.Deg2Rad) * l.z; p = new Vector2(l.x, l.y) / h * 540; if (Mathf.Abs(p.x) > Ui.Wide * .5f - 60 || Mathf.Abs(p.y) > 480) see = false; } } if (seek.gameObject.activeSelf != see) seek.gameObject.SetActive(see); if (!see) return;
            float far = (m.p - sim.p).magnitude; bool hot = strike != null || ready; seek.anchoredPosition = p; seek.localScale = Vector3.one * (Mathf.Clamp(46 / far, .55f, 1.5f) * (hot ? 1 + Mathf.Sin(beat * 14) * .06f : 1)); ringArt.color = hot ? new Color(.35f, 1, .45f) : new Color(1, .84f, .38f); Say(ringText, hot ? "انقض!" : Mathf.RoundToInt(far) + " م");
        }
        /// The first visit: who you are and how you win.
        void Welcome()
        {
            if (Save.B.met || ground.hunt) return; Save.B.met = true; Save.Write(); Transform root; Transform d = Ui.Dialog("حيّاك في الديرة", 470, out root); Ui.Label(d, new Vector2(.5f, 1), new Vector2(0, -130), new Vector2(1160, 210), 46, "هدفك تصير صاحب الناموس\nاصطد ونفّذ المهام، وقوّي صقرك\nوبعدها اكسب السباقات الخمسة", Color.white); Ui.Btn(d, new Vector2(.5f, 0), new Vector2(0, 34), new Vector2(460, 112), "يلا نبدأ", 60, Ui.Gold, Ui.Ink, () => Destroy(root.gameObject));
        }
        void Fly(Prey p, float dt)
        {
            if (p.gone) { p.back -= dt; if (p.back <= 0 && p != carried) Fresh(p); return; } Vector3 to = p.home - p.p; to.y = 0; float want = Yaw(to) + (to.magnitude > 34 ? 0 : 88), v = p.speed; if (now == As.Falcon && !returning) { Vector3 d = p.p - sim.p; if (d.magnitude < 34) { want = Yaw(d) + Mathf.Sin(Time.time * 2 + p.beat) * 35; v = (p.kind == 0 ? 15.5f : 17) * Ease * (strike == p ? .7f : 1); } } if (to.magnitude > 120) want = Yaw(to);
            p.turn += Mathf.Clamp(Mathf.DeltaAngle(p.turn, want), -1, 1) * 95 * dt * Mathf.Clamp01(Mathf.Abs(Mathf.DeltaAngle(p.turn, want)) / 20); p.p += Dir(p.turn) * (v * dt); float high = W.Ground(p.p.x, p.p.z) + p.low + Mathf.Sin(Time.time * .6f + p.beat * 2) * p.low * .4f; p.p.y = Mathf.Lerp(p.p.y, high, 1 - Mathf.Exp(-dt * 1.4f)); p.beat += dt * 2; p.go.localPosition = p.p; p.go.localRotation = Quaternion.Euler(0, p.turn, 0); float w = Mathf.Sin(Time.time * 19 + p.home.x + p.speed * 7) * 44; for (int i = 0; i < 2; i++) p.wing[i].localRotation = Quaternion.Euler(0, 0, (i == 0 ? 1 : -1) * (w + 8));
        }
        /// The car always stops before people; they also step aside.
        void Yield() { Vector3 f = car.Forward * (car.v < 0 ? -1 : 1); foreach (Stroller s in folk) { Vector3 d = s.p - car.p; d.y = 0; float ahead = Vector3.Dot(d, f), side = (d - f * ahead).magnitude, stop = 3.2f + car.v * car.v / 34; if (ahead > -1 && ahead < stop && side < 2) car.v = Mathf.MoveTowards(car.v, 0, Mathf.Max(.35f, Mathf.Abs(car.v) * .05f)); if (d.magnitude < 2.5f) { Vector3 o = d.magnitude < .1f ? new Vector3(1, 0, 0) : d.normalized; s.p = new Vector3(car.p.x, 0, car.p.z) + o * 2.5f; } } }
        void Stroll(Stroller s, float dt)
        {
            float v = 0; if (s.speed > 0) { Vector3 to = (s.back ? s.a : s.b) - s.p; to.y = 0; Vector3 c = s.p - car.p; c.y = 0; bool wary = now == As.Car && c.magnitude < 9 && Mathf.Abs(car.v) > 1.5f; if (wary) { Vector3 f = car.Forward, away = c - f * Vector3.Dot(c, f); to = away.magnitude < .1f ? new Vector3(f.z, 0, -f.x) : away.normalized; v = 3.4f; } else if (s.wait > 0) s.wait -= dt; else if (to.magnitude < .6f) { s.back = !s.back; s.wait = 2.5f; } else { Vector3 m = mp - s.p; m.y = 0; if (now == As.Foot && m.magnitude < 2.4f) { to = m; v = 0; } else v = s.speed; } if (s.wait <= 0 || wary) s.yaw += Mathf.DeltaAngle(s.yaw, Yaw(to)) * (1 - Mathf.Exp(-dt * 6)); if (v > 0) { Vector3 g = to.normalized * (v * dt); float x = s.p.x + g.x, z = s.p.z + g.z; W.Push(ref x, ref z, .4f); s.p = new Vector3(x, 0, z); } }
            s.p.y = W.Sand(s.p.x, s.p.z); s.man.transform.localPosition = s.p; s.man.transform.localRotation = Quaternion.Euler(0, s.yaw, 0); s.man.Walk(v, dt);
        }
        void Puff(Vector3 at, float size) { int i = nextPuff++ % puff.Length; puff[i].gameObject.SetActive(true); puff[i].localPosition = at; puffAge[i] = 0; puffSize[i] = size; }

        void Show(float dt)
        {
            Vector2 drag = look.delta; look.delta = Vector2.zero; if (drag.magnitude > .5f) { lookIdle = 0; camYaw += drag.x * .16f; camPitch = Mathf.Clamp(camPitch - drag.y * .10f, -8, 55); } else lookIdle += dt;
            man.transform.localPosition = mp; man.transform.localRotation = Quaternion.Euler(0, myaw, 0); man.Walk(pace, dt); body.Show(car, dt); if (home) bird.Sit(Time.time, now == As.Car); Vector3 want, aim; float fov = 58;
            if (now == As.Foot) { if (lookIdle > 1.4f && pace > 1) camYaw += Mathf.DeltaAngle(camYaw, myaw) * (1 - Mathf.Exp(-dt * 1.3f)); Vector3 back = Quaternion.Euler(camPitch, camYaw, 0) * new Vector3(0, 0, 1); aim = mp + new Vector3(0, 1.75f, 0) + new Vector3(back.z, 0, -back.x) * .55f; want = aim - back * 5.2f; if (pace > 5) fov = 64; Sfx.Engine(gameObject, 0, 0); }
            else if (now == As.Car)
            {
                if (lookIdle > 1.2f) { camYaw += Mathf.DeltaAngle(camYaw, car.v < -1 ? car.h : Mathf.Lerp(car.h, car.h + Mathf.DeltaAngle(car.h, car.way), .5f)) * (1 - Mathf.Exp(-dt * 3.2f)); camPitch = Mathf.Lerp(camPitch, 15, 1 - Mathf.Exp(-dt * 2)); } Vector3 back = Quaternion.Euler(camPitch, camYaw, 0) * new Vector3(0, 0, 1); aim = car.p + new Vector3(0, 1.7f, 0) + back * 1.5f; want = car.p + new Vector3(0, 1.8f, 0) - back * (8.2f + Mathf.Abs(car.v) * .05f); fov = Mathf.Lerp(58, 76, Mathf.Abs(car.v) / 34);
                bool gas = a.held || Key(KeyCode.UpArrow, KeyCode.W); engine = Mathf.Lerp(engine, Mathf.Clamp01(Mathf.Repeat(Mathf.Abs(car.v), 10) / 10 * .55f + Mathf.Abs(car.v) / car.top * .35f + (gas ? .12f : 0)), 1 - Mathf.Exp(-dt * 7)); Sfx.Engine(gameObject, engine, gas ? .42f : .26f); puffTime -= dt; if (!car.air && puffTime <= 0 && Mathf.Abs(car.v) > 5) { puffTime = car.slip > 1.2f ? .045f : .07f; Vector3 s = new Vector3(car.Forward.z, 0, -car.Forward.x); Puff(car.p - car.Forward * 1.9f + s * (nextPuff % 2 == 0 ? .9f : -.9f) + new Vector3(0, .25f, 0), .45f + Mathf.Abs(car.v) * .018f + Mathf.Min(.6f, car.slip * .15f)); } if (car.bump) { Sfx.Miss(); for (int i = 0; i < 4; i++) Puff(car.p + new Vector3(i % 2 * 2 - 1, .3f, i / 2 * 3 - 1.5f), 1.4f); } if (wasAir && !car.air) Sfx.Flap(); wasAir = car.air;
            }
            else
            {
                Sfx.Engine(gameObject, 0, 0); Vector3 f = Quaternion.Euler(-sim.pitch * .62f, sim.yaw, 0) * new Vector3(0, 0, 1); want = sim.p - f * (4.6f + sim.v * .03f) + new Vector3(0, 1.6f, 0); aim = sim.p + f * 9; fov = Mathf.Lerp(58, 82, Mathf.InverseLerp(18, 52, sim.v)); bird.transform.localPosition = sim.p; bird.transform.localRotation = Quaternion.Euler(-sim.pitch, sim.yaw, -sim.roll); bird.Fly(dt, sim.flapping ? 1 : sim.pitch > 14 ? .75f : sim.v < sim.cruise * .97f ? .55f : .12f, sim.diving, sim.roll / 62, sim.pitch / 45); float g = W.Ground(sim.p.x, sim.p.z); shade.localPosition = new Vector3(sim.p.x, g + .25f, sim.p.z); shade.localScale = Vector3.one * Mathf.Lerp(1.3f, 4, (sim.p.y - g) / 70); if (sim.flapping) { flapSound -= dt; if (flapSound <= 0) { flapSound = .37f; Sfx.Flap(); } } tank.fillAmount = sim.stamina; tank.color = sim.tired ? new Color(1, .32f, .28f) : Color.white;
            }
            Sfx.Wind(now == As.Falcon ? sim.v : 8 + Mathf.Abs(car.v) * (now == As.Car ? .5f : 0)); float ease = dt <= 0 ? 1 : 1 - Mathf.Exp(-dt * (now == As.Foot ? 12 : 8)); camPos = Vector3.Lerp(camPos, want, ease); float cx = camPos.x, cz = camPos.z; W.Push(ref cx, ref cz, .35f); if (now != As.Falcon) { camPos.x = cx; camPos.z = cz; } camPos.y = Mathf.Max(camPos.y, W.Sand(camPos.x, camPos.z) + .7f); camAim = Vector3.Lerp(camAim, aim, dt <= 0 ? 1 : 1 - Mathf.Exp(-dt * 16)); cam.transform.position = camPos; cam.transform.rotation = Quaternion.LookRotation(camAim - camPos); cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, fov, dt <= 0 ? 1 : 1 - Mathf.Exp(-dt * 4));
            for (int i = 0; i < puff.Length; i++) if (puff[i].gameObject.activeSelf) { puffAge[i] += dt; float t = puffAge[i] / .8f; if (t >= 1) puff[i].gameObject.SetActive(false); else { puff[i].localScale = Vector3.one * (puffSize[i] * Mathf.Sin(Mathf.Sqrt(t) * Mathf.PI)); Vector3 up = puff[i].localPosition + new Vector3(0, dt * .9f, 0); up.y = Mathf.Max(up.y, W.Ground(up.x, up.z) + puff[i].localScale.x * .48f); /* the sand must not cut the cloud */ puff[i].localPosition = up; puff[i].rotation = cam.transform.rotation; } }
            // screen
            Vector3 me = now == As.Car ? car.p : now == As.Falcon ? sim.p : mp; float yaw = now == As.Car ? car.h : now == As.Falcon ? sim.yaw : camYaw; spots[spots.Count - 1] = now == As.Falcon ? mp : car.p; for (int i = 0; i < dots.Count; i++) { Vector3 d = Quaternion.Euler(0, -yaw, 0) * (spots[i] - me); Vector2 p = new Vector2(d.x, d.z) * Zoom; if (p.magnitude > 124) p = p * (124 / p.magnitude); dots[i].anchoredPosition = p; } if (carDot.gameObject.activeSelf != (now != As.Car)) carDot.gameObject.SetActive(now != As.Car);
            Vector3 from = Quaternion.Euler(0, -yaw, 0) * (Vector3.zero - me); land.anchoredPosition = new Vector2(from.x, from.z) * Zoom; land.localRotation = Quaternion.Euler(0, 0, yaw); if (now == As.Falcon) Carry(dt); Guide(dt, me, yaw);
            string say = now == As.Falcon ? returning ? CanStay ? "كمّل طيران" : "" : "ارجع لإيدي" : near != null ? near.name : now == As.Car ? Mathf.Abs(car.v) < 5 ? "انزل" : "" : CarNear ? "اركب السيارة" : ""; Toggle(act, actText, say); Toggle(send, sendText, now == As.Foot && home ? "أطلق الصقر" : ""); if (now != As.Foot) Say(speed, Mathf.RoundToInt(Mathf.Abs(now == As.Car ? car.v : sim.v) * 3.6f).ToString()); Say(coins, Ui.Num(Save.B.coins)); Quest q = Task; Say(task, q.text + (q.need > 1 ? "  " + Save.B.questDone + "/" + q.need : "")); if (bigTime > 0) { bigTime -= dt; if (bigTime <= 0) Say(big, ""); }
        }
        static void Toggle(Button b, Text t, string s) { bool on = s != ""; if (b.gameObject.activeSelf != on) b.gameObject.SetActive(on); if (on) Say(t, s); }
        /// For the checks: presses the two buttons.
        public void Press(bool main) { if (main) Act(); else Send(); }
        public void Drop(Vector3 at, float yaw) { if (now == As.Car) { car.p = at; car.h = car.way = yaw; car.v = 0; } else { mp = at; myaw = yaw; } camYaw = yaw; }
    }
}
