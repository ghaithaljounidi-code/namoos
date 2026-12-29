using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Namoos
{
    /// Left thumb: touch anywhere on the left half and pull. The knob appears under the thumb.
    public class Stick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public RectTransform ring, knob; public Vector2 v; public Vector2 home; int id = int.MinValue; Vector2 from; const float Reach = 125;
        Vector2 At(PointerEventData e) { RectTransform r = (RectTransform)transform; Vector2 p; RectTransformUtility.ScreenPointToLocalPointInRectangle(r, e.position, e.pressEventCamera, out p); return p - new Vector2(r.rect.xMin, r.rect.yMin); }
        public void OnPointerDown(PointerEventData e) { if (id != int.MinValue) return; id = e.pointerId; from = At(e); ring.anchoredPosition = from; Pull(from); }
        public void OnDrag(PointerEventData e) { if (e.pointerId == id) Pull(At(e)); }
        public void OnPointerUp(PointerEventData e) { if (e.pointerId == id) Drop(); }
        void OnDisable() { Drop(); }
        void Drop() { id = int.MinValue; v = Vector2.zero; if (ring != null) { ring.anchoredPosition = home; knob.anchoredPosition = Vector2.zero; } }
        void Pull(Vector2 p) { Vector2 d = p - from; float m = d.magnitude; if (m > Reach) d = d * (Reach / m); knob.anchoredPosition = d; v = d / Reach; if (v.magnitude < .1f) v = Vector2.zero; }
    }
    /// A button that works while it is pressed.
    public class Hold : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public bool held; public Image face; public Color off, on; public void OnPointerDown(PointerEventData e) { held = true; } public void OnPointerUp(PointerEventData e) { held = false; } void OnDisable() { held = false; }
        void Update() { face.color = held ? on : off; transform.localScale = Vector3.one * Mathf.MoveTowards(transform.localScale.x, held ? .94f : 1, Time.unscaledDeltaTime * 1.4f); }
    }

    public class Hud : MonoBehaviour
    {
        public Stick stick; public Hold flap, dive; Text speed, left, right, big, tip; Image tank; RectTransform way; GameObject tipBox; string lastL, lastR, lastB, lastT; int lastS = -1; float bigTime; static readonly Color Dark = new Color(.10f, .07f, .12f, .55f), Sand = new Color(1, .92f, .72f);
        static readonly Vector2 Mid = new Vector2(.5f, .5f);

        public static Hud Make(Action pause)
        {
            Transform c = Ui.Screen("HUD"); Hud h = c.gameObject.AddComponent<Hud>(); Vector4 m = Ui.Safe + new Vector4(50, 40, 50, 30);
            RectTransform pad = Ui.Box("StickArea", c, Vector2.zero, Vector2.zero, new Vector2(Ui.Wide * .5f, 860)); Ui.Pic(pad, null, new Color(0, 0, 0, 0), true); h.stick = pad.gameObject.AddComponent<Stick>(); h.stick.home = new Vector2(m.x + 190, m.y + 190);
            RectTransform ring = Ui.Box("Ring", pad, Vector2.zero, h.stick.home, new Vector2(330, 330)); ring.pivot = Mid; Ui.Pic(ring, Ui.Disc, new Color(.10f, .07f, .12f, .38f), false); RectTransform inner = Ui.Box("Inner", ring, Mid, Vector2.zero, new Vector2(300, 300)); Ui.Pic(inner, Ui.Disc, new Color(1, 1, 1, .10f), false); RectTransform knob = Ui.Box("Knob", ring, Mid, Vector2.zero, new Vector2(140, 140)); Ui.Pic(knob, Ui.Disc, new Color(1, .93f, .76f, .92f), false); h.stick.ring = ring; h.stick.knob = knob;
            h.flap = h.Round("Flap", "رفرف", new Vector2(-m.z, m.y), 290, new Color(.93f, .60f, .12f, .92f), new Color(1, .76f, .26f, 1)); h.dive = h.Round("Dive", "انقضاض", new Vector2(-m.z - 310, m.y), 220, new Color(.62f, .12f, .22f, .90f), new Color(.85f, .22f, .30f, 1));
            RectTransform t = Ui.Box("Tank", h.flap.transform, Mid, Vector2.zero, new Vector2(262, 262)); h.tank = Ui.Pic(t, Ui.RingArt, Color.white, false); h.tank.type = Image.Type.Filled; h.tank.fillMethod = Image.FillMethod.Radial360; h.tank.fillOrigin = 2;
            h.left = h.Chip(new Vector2(.5f, 1), new Vector2(-172, -m.w), 330); h.right = h.Chip(new Vector2(.5f, 1), new Vector2(172, -m.w), 330);
            h.speed = Ui.Label(c, new Vector2(.5f, 0), new Vector2(0, m.y + 40), new Vector2(400, 110), 100, "0", Color.white, TextAnchor.MiddleCenter, true); Ui.Label(c, new Vector2(.5f, 0), new Vector2(0, m.y), new Vector2(300, 46), 36, "كم/س", Sand, TextAnchor.MiddleCenter, true);
            h.big = Ui.Label(c, Mid, new Vector2(0, 190), new Vector2(1500, 240), 180, "", new Color(1, .86f, .40f), TextAnchor.MiddleCenter, true);
            Image tb = Ui.Panel("Tip", c, new Vector2(.5f, 1), new Vector2(0, -m.w - 120), new Vector2(1120, 96), Dark); tb.raycastTarget = false; h.tipBox = tb.gameObject; h.tip = Ui.Label(tb.transform, Mid, Vector2.zero, new Vector2(1080, 90), 50, "", Color.white); h.tipBox.SetActive(false);
            h.way = Ui.Box("Way", c, Mid, Vector2.zero, new Vector2(120, 120)); Ui.Pic(h.way, Ui.Arrow, new Color(1, .80f, .22f, .95f), false);
            Ui.Btn(c, new Vector2(0, 1), new Vector2(m.x, -m.w), new Vector2(200, 92), "إيقاف", 46, Dark, Color.white, pause); return h;
        }
        RectTransform map, meDot; readonly System.Collections.Generic.List<RectTransform> birds = new System.Collections.Generic.List<RectTransform>(); const float Zoom = .27f;
        /// Map of the whole course in the corner: the rings, the rivals and the player.
        public void Map(World w, int others, Color other)
        {
            Vector4 m = Ui.Safe + new Vector4(50, 40, 50, 30); RectTransform land; map = Ui.MapDisc(transform, Vector2.one, new Vector2(-m.z, -m.w), 270, w.Land, Zoom, out land); foreach (Gate g in w.Gates) if (g.go.activeSelf) Ui.Pic(Ui.Box("Gate", map, Mid, new Vector2(g.p.x, g.p.z) * Zoom, new Vector2(11, 11)), Ui.Disc, new Color(1, .82f, .28f), false); for (int i = 0; i < others; i++) { RectTransform r = Ui.Box("Other", map, Mid, Vector2.zero, new Vector2(19, 19)); Ui.Pic(r, Ui.Disc, other, false); birds.Add(r); } meDot = Ui.Box("Me", map, Mid, Vector2.zero, new Vector2(40, 40)); Ui.Pic(meDot, Ui.Arrow, Ui.Night, false);
        }
        public void OnMap(int i, Vector3 p) { birds[i].anchoredPosition = new Vector2(p.x, p.z) * Zoom; }
        public void MeOnMap(Vector3 p, float yaw) { meDot.anchoredPosition = new Vector2(p.x, p.z) * Zoom; meDot.localRotation = Quaternion.Euler(0, 0, -yaw); }
        Text Chip(Vector2 a, Vector2 pos, float w) { Image i = Ui.Panel("Chip", transform, a, pos, new Vector2(w, 92), Dark); i.raycastTarget = false; return Ui.Label(i.transform, Mid, Vector2.zero, new Vector2(w, 86), 50, "", Color.white); }
        Hold Round(string n, string t, Vector2 pos, float size, Color off, Color on) { RectTransform r = Ui.Box(n, transform, new Vector2(1, 0), pos, new Vector2(size, size)); Image f = Ui.Pic(r, Ui.Disc, off, true); f.raycastPadding = new Vector4(-14, -30, -14, -14); Hold k = r.gameObject.AddComponent<Hold>(); k.face = f; k.off = off; k.on = on; Ui.Label(r, Mid, Vector2.zero, new Vector2(size, 100), size > 250 ? 66 : 50, t, Color.white, TextAnchor.MiddleCenter, true); return k; }
        public void Left(string t) { if (t != lastL) { lastL = t; left.text = Ar.Fix(t); } }
        public void Right(string t) { if (t != lastR) { lastR = t; right.text = Ar.Fix(t); } }
        public void Tip(string t) { if (t == lastT) return; lastT = t; tip.text = Ar.Fix(t); tipBox.SetActive(t != ""); }
        /// Large word in the middle. sec 0 keeps it.
        public void Big(string t, float sec = 1.1f, int size = 180) { bigTime = sec; if (t == lastB) return; lastB = t; big.fontSize = size; big.text = Ar.Fix(t); }
        public void Show(float kmh, float stamina, bool tired, float turn, bool wayOn)
        {
            int s = Mathf.RoundToInt(kmh); if (s != lastS) { lastS = s; speed.text = s.ToString(); } tank.fillAmount = stamina; tank.color = tired ? new Color(1, .32f, .28f) : Color.white; if (way.gameObject.activeSelf != wayOn) way.gameObject.SetActive(wayOn);
            if (wayOn) { float r = turn * Mathf.Deg2Rad; way.anchoredPosition = new Vector2(Mathf.Sin(r) * 330, Mathf.Cos(r) * 230); way.localRotation = Quaternion.Euler(0, 0, -turn); } if (bigTime > 0) { bigTime -= Time.deltaTime; if (bigTime <= 0) Big("", 0); }
        }
        static bool Key(KeyCode a, KeyCode b) { return Input.GetKey(a) || Input.GetKey(b); }
        public Wish Read()
        {
            Vector2 k = new Vector2((Key(KeyCode.RightArrow, KeyCode.D) ? 1 : 0) - (Key(KeyCode.LeftArrow, KeyCode.A) ? 1 : 0), (Key(KeyCode.UpArrow, KeyCode.W) ? 1 : 0) - (Key(KeyCode.DownArrow, KeyCode.S) ? 1 : 0)); if (k.x == 0 && k.y == 0) k = stick.v; if (Save.B.invert) k.y = -k.y;
            return new Wish { x = k.x, y = k.y, flap = flap.held || Key(KeyCode.LeftShift, KeyCode.N), dive = dive.held || Input.GetKey(KeyCode.Space) };
        }
    }
}
