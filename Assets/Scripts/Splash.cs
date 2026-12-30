using UnityEngine;
using UnityEngine.UI;

namespace Namoos
{
    /// Opening scene: a Bedouin tent at night, a camp fire that flickers, sparks in the wind, a Nashmi with his falcon, and the name of the game. A tap skips it.
    public class Splash : MonoBehaviour
    {
        public static bool Seen; const float Long = 7.2f; const int Sparks = 46;
        Camera cam; float t; bool leaving; float out0; Text name1, name2, hint; CanvasGroup black; Material[] flame; Transform[] card; Transform[] spark; Vector3[] at, go; float[] age, life; FalconModel bird; ManModel man; Transform logo; Image line; System.Random r = new System.Random(4); Vector3 fire; bool cried;
        float R(float a, float b) { return a + (float)r.NextDouble() * (b - a); }

        public void Begin()
        {
            Seen = true; cam = Look.Apply(transform, "night"); Sfx.Begin(gameObject, false); Sfx.Fire(gameObject);
            Color low = Data.Hex(0xB98A66), high = Data.Hex(0xE2BC94); new Kit().Sheet(121, 121, (x, z) => { float px = x * 2 - 120, pz = z * 2 - 60; return new Vector3(px, Dune(px, pz), pz); }, (x, z) => Kit.Mix(low, high, Mathf.PerlinNoise(x * .13f, z * .13f))).Make("Sand", transform, Kit.Ground, true);
            GameObject tent = Kit.Put(Real.Camp("tent"), "Tent", transform, Real.Mat("Sway", null)); tent.transform.localPosition = new Vector3(.6f, 0, 12); tent.transform.localRotation = Quaternion.Euler(0, 180, 0);
            fire = new Vector3(-1.9f, 0, 3.6f); Kit.Put(Real.Camp("fire"), "Fire", transform).transform.localPosition = fire;
            man = ManModel.Make(transform, 0, 1, 1, 1, true, ManModel.Nashmi, true); man.carry = true; man.transform.localPosition = new Vector3(1.75f, 0, 3.9f); man.transform.localRotation = Quaternion.Euler(0, 214, 0); Transform seat = new GameObject("Seat").transform; seat.SetParent(man.Glove, false); seat.localPosition = new Vector3(0, FalconModel.SitHeight * .54f, 0); bird = FalconModel.Make(new Falcon { kind = "shaheen", colorA = 0, colorB = 0 }, Data.Gears[0], seat, .54f);
            Material f = Resources.Load<Material>("Mats/Flame"); Mesh quad = Card(); flame = new Material[4]; card = new Transform[4]; for (int i = 0; i < 4; i++) { flame[i] = new Material(f); flame[i].SetFloat("_Seed", i * .37f); card[i] = Kit.Put(quad, "Flame", transform, flame[i], false).transform; card[i].localPosition = fire + new Vector3((i % 2 - .5f) * .22f, .06f, (i / 2 - .5f) * .18f); card[i].localScale = new Vector3(i == 0 ? .95f : .7f, i == 0 ? 1.45f : 1.05f + i * .1f, 1); }
            Mesh dot = new Kit().Sheet(2, 2, (x, z) => new Vector3(x - .5f, z - .5f, 0), (x, z) => new Color(1, .62f, .22f, 1)).Mesh("Spark"); spark = new Transform[Sparks]; at = new Vector3[Sparks]; go = new Vector3[Sparks]; age = new float[Sparks]; life = new float[Sparks]; for (int i = 0; i < Sparks; i++) { spark[i] = Kit.Put(dot, "Spark", transform, Kit.Glow, false).transform; Fresh(i); age[i] = R(0, life[i]); }
            Transform ui = Ui.Screen("Splash"); logo = Ui.Box("Logo", ui, new Vector2(.5f, 1), new Vector2(0, -70), new Vector2(1200, 330)); name1 = Ui.Label(logo, new Vector2(.5f, 1), Vector2.zero, new Vector2(1200, 230), 210, "ناموس", new Color(1, .83f, .47f), TextAnchor.MiddleCenter, true); line = Ui.Pic(Ui.Box("Line", logo, new Vector2(.5f, 0), new Vector2(0, 84), new Vector2(0, 4)), null, new Color(1, .78f, .42f, .8f), false); name2 = Ui.Label(logo, new Vector2(.5f, 0), new Vector2(0, 0), new Vector2(1200, 80), 58, "صقور ومقانيص وديرة", Ui.Cream, TextAnchor.MiddleCenter, true); hint = Ui.Label(ui, new Vector2(.5f, 0), new Vector2(0, 46), new Vector2(900, 60), 40, "المس الشاشة للدخول", new Color(1, 1, 1, .7f), TextAnchor.MiddleCenter, true);
            RectTransform b = Ui.Box("Black", ui, new Vector2(.5f, .5f), Vector2.zero, Vector2.zero); b.anchorMin = Vector2.zero; b.anchorMax = Vector2.one; Ui.Pic(b, null, new Color(.02f, .015f, .03f), false); black = b.gameObject.AddComponent<CanvasGroup>(); Show(0);
        }
        static float Dune(float x, float z) { float far = Mathf.Clamp01((z - 26) / 40), d = 1 - Mathf.Abs(2 * Mathf.PerlinNoise(x * .018f + 3.3f, z * .026f + 7.1f) - 1); return far * far * d * 17 + (Mathf.PerlinNoise(x * .16f, z * .16f) - .5f) * .16f * Mathf.Clamp01(Mathf.Abs(z - 9) / 8); }
        static Mesh Card() { Mesh m = new Mesh { name = "Card" }; m.SetVertices(new System.Collections.Generic.List<Vector3> { new Vector3(-.5f, 0, 0), new Vector3(.5f, 0, 0), new Vector3(-.5f, 1, 0), new Vector3(.5f, 1, 0) }); m.SetUVs(0, new System.Collections.Generic.List<Vector2> { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1) }); m.SetTriangles(new[] { 0, 2, 1, 1, 2, 3 }, 0); m.RecalculateBounds(); return m; }
        void Fresh(int i) { at[i] = fire + new Vector3(R(-.25f, .25f), R(.2f, .6f), R(-.2f, .2f)); go[i] = new Vector3(R(-.15f, .35f), R(.8f, 2.1f), R(-.2f, .2f)); life[i] = R(1.1f, 3.4f); age[i] = 0; }
        static float Ease(float a, float b, float v) { v = Mathf.Clamp01((v - a) / (b - a)); return v * v * (3 - 2 * v); }
        void Update()
        {
            t += Time.deltaTime; if (!leaving && t > .8f && (Input.GetMouseButtonDown(0) || Input.anyKeyDown || t > Long)) { leaving = true; out0 = t; }
            Show(Time.deltaTime); if (leaving && t - out0 > .75f) { leaving = false; t = -99; App.Go(Mode.Menu); }
        }
        void Show(float dt)
        {
            float k = Ease(0, Long, t); Vector3 eye = Vector3.Lerp(new Vector3(-3.4f, 1.15f, -5.2f), new Vector3(-.4f, 1.62f, -2.6f), k); cam.transform.position = eye; cam.transform.rotation = Quaternion.LookRotation(Vector3.Lerp(new Vector3(-.6f, 1.75f, 7), new Vector3(.35f, 1.95f, 7), k) - eye); cam.fieldOfView = Mathf.Lerp(50, 45, k);
            float glow = 1 + .16f * Mathf.Sin(t * 11.3f) + .12f * Mathf.Sin(t * 17.9f + 1) + .10f * (Mathf.PerlinNoise(t * 7, 3) - .5f), up = Ease(.2f, 1.6f, t); Look.Fire(fire + new Vector3(Mathf.Sin(t * 9) * .05f, .75f + Mathf.Sin(t * 13) * .05f, 0), 17, new Color(3.6f, 1.55f, .52f) * (glow * up)); for (int i = 0; i < 4; i++) { card[i].rotation = Quaternion.LookRotation(Flat(card[i].position - eye)); flame[i].SetFloat("_Power", up); }
            for (int i = 0; i < Sparks; i++) { age[i] += dt; if (age[i] > life[i]) Fresh(i); float a = age[i] / life[i]; go[i] += new Vector3(Mathf.Sin(t * 3 + i) * .9f + .25f, .05f, Mathf.Cos(t * 2.3f + i * 2) * .6f) * dt; at[i] += go[i] * dt; spark[i].localPosition = at[i]; spark[i].rotation = cam.transform.rotation; spark[i].localScale = Vector3.one * (.026f * (1 - a) * (.7f + .5f * Mathf.Sin(t * 21 + i * 3)) * up); }
            man.Walk(0, dt); bird.Sit(t + 2, false); if (!cried && t > 2.6f) { cried = true; Sfx.Cry(); }
            float l = Ease(1.5f, 2.8f, t); name1.color = new Color(1, .83f - .05f * Mathf.Sin(t * 5), .47f, l); logo.localScale = Vector3.one * Mathf.Lerp(1.16f, 1, l); line.rectTransform.sizeDelta = new Vector2(620 * Ease(2.2f, 3.4f, t), 4); Color c = name2.color; c.a = Ease(2.8f, 3.8f, t); name2.color = c; hint.color = new Color(1, 1, 1, Ease(3.4f, 4.2f, t) * (.45f + .25f * Mathf.Sin(t * 3))); black.alpha = Mathf.Max(1 - Ease(0, 1.1f, t), leaving ? Ease(0, .7f, t - out0) : 0);
        }
        static Vector3 Flat(Vector3 v) { v.y = 0; return v.sqrMagnitude < .001f ? Vector3.forward : v; }
    }
}
