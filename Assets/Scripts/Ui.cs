using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Namoos
{
    public static class Ui
    {
        public static readonly Color Night = new Color(.17f, .10f, .20f, .94f), Maroon = new Color(.52f, .09f, .20f), Clay = new Color(.86f, .36f, .16f), Cream = new Color(.99f, .95f, .86f), Ink = new Color(.20f, .12f, .13f), Gold = new Color(.95f, .67f, .16f), Green = new Color(.24f, .53f, .30f), Faint = new Color(1, 1, 1, .10f), Sand = new Color(1, .90f, .66f);
        static Font font; static Sprite round, disc, ring, arrow; public static void Reset() { font = null; round = disc = ring = arrow = null; }
        public static Font F { get { if (font == null) font = Resources.Load<Font>("Fonts/NamoosUI"); if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); return font; } }
        public static Sprite Round
        {
            get
            {
                if (round != null) return round; const int n = 64, r = 22; Texture2D t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; Color[] c = new Color[n * n];
                for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) { float dx = Mathf.Max(0, Mathf.Max(r - x - .5f, x + .5f - (n - r))), dy = Mathf.Max(0, Mathf.Max(r - y - .5f, y + .5f - (n - r))); c[y * n + x] = new Color(1, 1, 1, Mathf.Clamp01(r - Mathf.Sqrt(dx * dx + dy * dy) + .5f)); }
                t.SetPixels(c); t.Apply(); return round = Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(.5f, .5f), 100, 0, SpriteMeshType.FullRect, new Vector4(r, r, r, r));
            }
        }
        static Sprite Draw(int n, Func<float, float, float> f) { Texture2D t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; Color[] c = new Color[n * n]; for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) c[y * n + x] = new Color(1, 1, 1, Mathf.Clamp01(f(x + .5f - n / 2f, y + .5f - n / 2f))); t.SetPixels(c); t.Apply(); return Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(.5f, .5f), 100, 0, SpriteMeshType.FullRect, Vector4.zero); }
        public static Sprite Disc { get { if (disc == null) disc = Draw(256, (x, y) => 127 - Mathf.Sqrt(x * x + y * y)); return disc; } }
        public static Sprite RingArt { get { if (ring == null) ring = Draw(256, (x, y) => 7 - Mathf.Abs(Mathf.Sqrt(x * x + y * y) - 118)); return ring; } }
        /// Arrow head that points up.
        public static Sprite Arrow { get { if (arrow == null) arrow = Draw(128, (x, y) => Mathf.Min((52 - y) * .5f - Mathf.Abs(x), y + 44 - Mathf.Max(0, 26 - Mathf.Abs(x)))); return arrow; } }
        public static Transform Screen(string name)
        {
            GameObject g = new GameObject(name); Canvas c = g.AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; CanvasScaler s = g.AddComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1920, 1080); s.matchWidthOrHeight = 1; g.AddComponent<GraphicRaycaster>();
            if (EventSystem.current == null) { GameObject es = new GameObject("EventSystem"); es.AddComponent<EventSystem>(); es.AddComponent<StandaloneInputModule>(); }
            return g.transform;
        }
        /// Safe margins of the phone (notch) in canvas units: left, bottom, right, top.
        public static Vector4? Fake; public static float FakeWide; /* width of the screen in canvas units */ public static float Wide { get { return Fake != null ? FakeWide : 1080f * UnityEngine.Screen.width / Mathf.Max(1, UnityEngine.Screen.height); } } public static Vector4 Safe { get { if (Fake != null) return Fake.Value; Rect a = UnityEngine.Screen.safeArea; float k = 1080f / Mathf.Max(1, UnityEngine.Screen.height); return new Vector4(a.xMin * k, a.yMin * k, (UnityEngine.Screen.width - a.xMax) * k, (UnityEngine.Screen.height - a.yMax) * k); } }
        public static RectTransform Box(string n, Transform p, Vector2 anchor, Vector2 pos, Vector2 size) { GameObject g = new GameObject(n, typeof(RectTransform)); RectTransform r = (RectTransform)g.transform; r.SetParent(p, false); r.anchorMin = r.anchorMax = r.pivot = anchor; r.anchoredPosition = pos; r.sizeDelta = size; return r; }
        public static Image Pic(RectTransform r, Sprite s, Color c, bool ray) { Image i = r.gameObject.AddComponent<Image>(); i.sprite = s; i.color = c; i.raycastTarget = ray; if (s == Round) i.type = Image.Type.Sliced; return i; }
        public static Image Panel(string n, Transform p, Vector2 a, Vector2 pos, Vector2 size, Color c) { return Pic(Box(n, p, a, pos, size), Round, c, true); }
        public static Text Label(Transform p, Vector2 a, Vector2 pos, Vector2 size, int fs, string t, Color c, TextAnchor al = TextAnchor.MiddleCenter, bool shadow = false)
        {
            Text x = Box("Text", p, a, pos, size).gameObject.AddComponent<Text>(); x.font = F; x.fontSize = fs; x.alignment = al; x.text = Ar.Fix(t); x.color = c; x.raycastTarget = false; x.horizontalOverflow = HorizontalWrapMode.Overflow; x.verticalOverflow = VerticalWrapMode.Overflow;
            if (shadow) { Shadow o = x.gameObject.AddComponent<Shadow>(); o.effectDistance = new Vector2(3, -4); o.effectColor = new Color(0, 0, 0, .55f); } return x;
        }
        public static Button Btn(Transform p, Vector2 a, Vector2 pos, Vector2 size, string t, int fs, Color bg, Color fg, Action go)
        {
            Image i = Panel("Button", p, a, pos, size, bg); Button b = i.gameObject.AddComponent<Button>(); b.targetGraphic = i; b.onClick.AddListener(() => { Sfx.Tap(); go(); }); Label(i.transform, new Vector2(.5f, .5f), Vector2.zero, size, fs, t, fg); return b;
        }
        /// Dark window with a title, used by pause and results.
        public static Transform Dialog(string title, float h, out Transform root)
        {
            root = Screen("Panel"); root.GetComponent<Canvas>().sortingOrder = 5; RectTransform d = Box("Dim", root, new Vector2(.5f, .5f), Vector2.zero, Vector2.zero); d.anchorMin = Vector2.zero; d.anchorMax = Vector2.one; Pic(d, null, new Color(.08f, .04f, .10f, .55f), true);
            Transform b = Panel("Box", root, new Vector2(.5f, .5f), Vector2.zero, new Vector2(1180, h + 160), Night).transform; Label(b, new Vector2(.5f, 1), new Vector2(0, -34), new Vector2(1100, 120), 92, title, new Color(1, .89f, .63f)); return b;
        }
        /// Round window for a small map; what is put inside is cut to the circle.
        public static RectTransform MapDisc(Transform p, Vector2 a, Vector2 pos, float size, Sprite land, float scale, out RectTransform ground)
        {
            RectTransform r = Box("Map", p, a, pos, new Vector2(size, size)); Pic(r, Disc, Color.white, true); r.gameObject.AddComponent<Mask>().showMaskGraphic = true; ground = Box("Land", r, new Vector2(.5f, .5f), Vector2.zero, new Vector2(World.Half * 2 * scale, World.Half * 2 * scale)); Pic(ground, land, Color.white, false); RectTransform e = Box("Edge", p, a, pos, new Vector2(size + 14, size + 14)); e.anchoredPosition = pos + new Vector2(a.x < .5f ? -7 : 7, a.y < .5f ? -7 : 7); Pic(e, RingArt, new Color(.17f, .10f, .20f, 1), false); return r;
        }
        /// Name, value and a bar, from right to left.
        public static void Bar(Transform p, Vector2 a, Vector2 pos, float w, string name, float v, Color c, string show = null)
        {
            RectTransform b = Box("Bar", p, a, pos, new Vector2(w, 62)); Label(b, new Vector2(1, .5f), Vector2.zero, new Vector2(150, 60), 40, name, Cream, TextAnchor.MiddleRight); Image back = Panel("Back", b, new Vector2(0, .5f), new Vector2(90, 0), new Vector2(w - 260, 28), new Color(0, 0, 0, .35f)); back.raycastTarget = false;
            float k = Mathf.Clamp01(v / 100) * (w - 260); if (k > 28) { Image f = Panel("Fill", back.transform, new Vector2(1, .5f), Vector2.zero, new Vector2(k, 28), c); f.raycastTarget = false; } Label(b, new Vector2(0, .5f), Vector2.zero, new Vector2(80, 60), 38, show ?? Mathf.RoundToInt(v).ToString(), Color.white, TextAnchor.MiddleLeft);
        }
        /// Three medals: filled ones are won.
        public static void Medals(Transform p, Vector2 a, Vector2 pos, int n, float size) { for (int i = 0; i < 3; i++) { Image o = Pic(Box("Medal", p, a, pos + new Vector2((i - 1) * size * 1.2f, 0), new Vector2(size, size)), Disc, i < n ? Gold : new Color(1, 1, 1, .16f), false); if (i < n) Pic(Box("In", o.transform, new Vector2(.5f, .5f), Vector2.zero, new Vector2(size * .72f, size * .72f)), RingArt, new Color(1, .95f, .7f), false); } }
        public static string Clock(float t) { return Mathf.FloorToInt(t / 60) + ":" + (t % 60).ToString("00.0", System.Globalization.CultureInfo.InvariantCulture); }
        public static string Num(int n) { return n.ToString("N0", System.Globalization.CultureInfo.InvariantCulture); }
    }
}
