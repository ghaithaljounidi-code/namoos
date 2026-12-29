using UnityEngine;

namespace Namoos
{
    /// Cartoon desert vehicles of our own design: thick arches, a chevron nose and a woven band. No badges.
    public class CarModel : MonoBehaviour
    {
        readonly Transform[] wheel = new Transform[4], hub = new Transform[4]; Transform shell; float spin; public Transform Seat;
        static Color H(int h) { return Data.Hex(h); }
        public static CarModel Make(Ride r, Tune t, Transform parent) { GameObject g = new GameObject("Car"); g.transform.SetParent(parent, false); CarModel m = g.AddComponent<CarModel>(); m.Build(r, t); return m; }

        void Build(Ride r, Tune t)
        {
            Color c = Data.Paints[Mathf.Clamp(t.color, 0, Data.Paints.Length - 1)], low = Kit.Mix(c, Color.black, .18f), glass = H(0x1D3038), shine = H(0x4F7480), trim = H(0x2A2523), red = H(0xB02A22), cream = H(0xF1E6CF), steel = H(0xB9B4AA), lamp = H(0xFFF3C0); bool suv = r.shape == 1, two = r.shape == 2; float up = .62f + t.springs * .03f + t.lift * .09f + r.shape / 2 * .06f, big = .47f + t.tyres * .035f + (two ? .05f : 0);
            Kit k = new Kit(); k.At(0, up, 0);
            // floor and lower body with a turned-up nose
            k.Hull(low, -2.35f, .10f, .92f, -2.42f, .42f, .96f, 2.10f, .42f, .96f, 2.30f, .30f, .90f, 2.05f, .02f, .86f, -2.05f, 0, .86f);
            k.Hull(c, 2.18f, .40f, .93f, 2.22f, .72f, .88f, 1.98f, .93f, .84f, .78f, 1.02f, .86f, .70f, .40f, .95f); // bonnet
            k.Hull(low, 1.70f, .95f, .34f, 1.50f, 1.07f, .28f, .95f, 1.10f, .28f, .85f, .98f, .34f); // air scoop
            float rear = suv ? -2.30f : two ? -.98f : -.42f, roof = suv ? 1.78f : 1.70f; k.Hull(c, .80f, .40f, .95f, .80f, 1.02f, .92f, rear, 1.02f, .92f, rear, .40f, .95f); // doors
            k.Hull(c, .74f, 1.00f, .90f, .18f, roof - .06f, .76f, .02f, roof, .74f, rear + .22f, roof, .74f, rear + .04f, roof - .10f, .77f, rear, 1.00f, .90f);; if (t.roof >= 0) k.Hull(Data.Paints[Mathf.Min(t.roof, Data.Paints.Length - 1)], .06f, roof - .015f, .745f, .02f, roof + .018f, .735f, rear + .22f, roof + .018f, .735f, rear + .18f, roof - .015f, .745f); // cabin and roof colour
            k.Hull(glass, .765f, 1.05f, .76f, .225f, roof - .11f, .64f, .17f, roof - .12f, .64f, .66f, 1.04f, .76f); // windscreen
            Side(k, glass, .52f, 1.07f, .06f, roof - .13f, rear + (suv ? 1.45f : two ? .86f : .22f)); if (suv || two) Side(k, glass, suv ? -.92f : -.20f, 1.07f, suv ? -.92f : -.20f, roof - .13f, suv ? -1.50f : rear + .20f); if (suv) Side(k, glass, -1.60f, 1.07f, -1.60f, roof - .13f, -2.10f); k.Hull(glass, rear - .012f, 1.08f, .70f, rear + .05f, roof - .16f, .64f, rear + .10f, roof - .16f, .64f, rear + .06f, 1.08f, .70f);
            if (suv && t.rack == 0) { k.At(0, up + .72f, -2.42f); Tyre(k, big * .86f, .24f); k.Turn(Quaternion.identity); }
            else if (suv) { k.At(0, up + roof, -1.1f).Box(1.30f, .05f, 1.9f, trim); for (int s = -1; s <= 1; s += 2) k.At(s * .66f, up + roof, -1.1f).Box(.06f, .15f, 2.0f, steel); k.At(.12f, up + roof + .05f, -1.45f).Box(.8f, .24f, .7f, red, .9f); k.At(-.28f, up + roof + .05f, -.75f).Box(.55f, .30f, .5f, cream, .9f); k.At(0, up + .72f, -2.42f).Turn(Quaternion.Euler(0, 0, 0)); Tyre(k, big * .86f, .24f); k.Turn(Quaternion.identity); }
            else { float bed = rear - .06f, mid = (bed - 2.36f) / 2, len = bed + 2.36f; k.At(0, up + .40f, mid).Box(1.76f, .05f, len, trim); for (int s = -1; s <= 1; s += 2) { k.At(s * .92f, up + .40f, mid).Box(.10f, .46f, len, c); k.At(s * .92f, up + .86f, mid).Box(.14f, .05f, len, trim); } k.At(0, up + .40f, -2.36f).Box(1.90f, .46f, .10f, c); k.At(0, up + .40f, bed).Box(1.86f, .50f, .08f, c); k.At(0, up + .52f, -2.425f).Box(1.3f, .16f, .03f, red); // bed
                if (t.rack == 2) { for (int s = -1; s <= 1; s += 2) { for (int i = 0; i < 3; i++) k.At(s * .92f, up + .88f, Mathf.Lerp(bed - .1f, -2.28f, i / 2f)).Post(.035f, .035f, .62f, trim, 6); k.At(s * .92f, up + 1.48f, mid).Box(.07f, .07f, len, trim); k.At(s * .92f, up + 1.18f, mid).Box(.05f, .05f, len, trim); } k.At(0, up + 1.48f, -2.30f).Box(1.84f, .07f, .07f, trim); }
                if (t.rack > 0) for (int s = -1; s <= 1; s += 2) { k.At(s * .78f, up + .86f, bed - .12f).Turn(Quaternion.Euler(-14, 0, s * 5)).Post(.045f, .045f, .92f, trim, 8); } k.Turn(Quaternion.identity); if (t.rack > 0) k.At(0, up + 1.72f, bed - .33f).Box(1.52f, .08f, .09f, trim); k.At(-.35f, up + .45f, -1.75f).Box(.75f, .28f, .6f, red, .95f); k.At(.42f, up + .45f, -1.85f).Box(.55f, .40f, .45f, cream, .9f); }
            // face: a wide V with slanted eyes, like a falcon looking at you
            k.At(0, up, 0); k.Hull(trim, 2.225f, .44f, .62f, 2.245f, .70f, .74f, 2.10f, .72f, .74f, 2.10f, .42f, .62f); for (int s = -1; s <= 1; s += 2) { for (int i = 0; i < 2; i++) k.At(s * .20f, up + .50f + i * .10f, 2.25f).Turn(Quaternion.Euler(0, 0, s * 16)).Box(.40f, .035f, .04f, steel); k.At(s * .74f, up + .56f, 2.17f).Turn(Quaternion.Euler(0, s * 10, s * 14)).Box(.27f, .13f, .10f, lamp); k.At(s * .80f, up + .45f, -2.42f).Turn(Quaternion.identity).Box(.13f, .30f, .06f, red); }
            k.Turn(Quaternion.identity).At(0, up - .06f, 2.32f).Box(1.86f, .26f, .20f, trim, .94f); k.At(0, up - .04f, -2.46f).Box(1.80f, .18f, .16f, trim); for (int s = -1; s <= 1; s += 2) { if (t.front == 0) k.At(s * .42f, up + .20f, 2.40f).Post(.03f, .03f, .40f, trim, 6); if (t.front == 2) { k.At(s * .62f, up + .18f, 2.40f).Box(.16f, .46f, .10f, trim, .8f); k.At(s * .78f, up + .20f, 2.44f).Ball(.10f, .10f, .05f, lamp, 9); } if (t.pipes) k.At(s * .90f, up - .02f, -.55f).Turn(Quaternion.Euler(0, 180 - s * 14, 0)).Loft(8, steel, new Kit.Ring(-.5f, 0, .06f, .06f), new Kit.Ring(.9f, 0, .06f, .06f), new Kit.Ring(1.0f, 0, .085f, .085f)); k.Turn(Quaternion.identity); k.At(s * 1.09f, up + 1.02f, .62f).Box(.20f, .20f, .10f, trim); k.At(s * .98f, up - .10f, .1f).Box(.16f, .07f, 1.9f, trim); } if (t.front == 0) k.At(0, up + .58f, 2.40f).Box(.90f, .06f, .06f, trim); if (t.front == 2) { k.At(0, up + .60f, 2.40f).Box(1.40f, .09f, .10f, trim); k.At(-.30f, up + .28f, 2.40f).Turn(Quaternion.Euler(0, 90, 0)).Loft(10, steel, new Kit.Ring(0, 0, .11f, .11f), new Kit.Ring(.6f, 0, .11f, .11f)); k.Turn(Quaternion.identity).At(0, up + .16f, 2.46f).Ball(.06f, .08f, .04f, red, 7); } if (t.snorkel) { k.At(.97f, up + .92f, .86f).Turn(Quaternion.Euler(-24, 0, 6)).Post(.055f, .055f, roof - .80f, trim, 8); k.Turn(Quaternion.identity).At(.90f, up + roof + .02f, .50f).Box(.17f, .20f, .17f, trim); }
            if (!t.noLights) k.At(0, up + roof, .05f).Box(1.12f, .13f, .14f, trim); if (!t.noLights) for (int i = -2; i <= 2; i++) k.At(i * .21f, up + roof + .02f, .10f).Box(.15f, .09f, .10f, lamp); // roof lights
            // woven band on the doors
            if (t.stripe > 1) for (int s = -1; s <= 1; s += 2) { if (t.stripe == 2) { k.At(s * .962f, up + .60f, (rear + 1.7f) / 2 - .5f).Box(.02f, .05f, 2.0f - rear, red); k.At(s * .962f, up + .70f, (rear + 1.7f) / 2 - .5f).Box(.02f, .09f, 2.0f - rear, trim); } else if (t.stripe == 3) for (int i = 0; i < 5; i++) k.At(s * .958f, up + .52f, .60f - i * .22f).Turn(Quaternion.Euler(32, 0, 0)).Box(.02f, .34f, .09f, i % 2 == 0 ? H(0xE8A91C) : trim); else for (int i = 0; i < 12; i++) { float z = .62f - i * .10f; if (z < rear + .1f) break; k.At(s * .958f, up + .56f + Mathf.Sin(i * .9f) * .06f, z).Turn(Quaternion.identity).Box(.02f, .13f, .11f, H(0xD98E55)); } k.Turn(Quaternion.identity); }
            if (t.stripe == 1) for (int s = -1; s <= 1; s += 2) for (int i = 0; i < 9; i++) { float z = .62f - i * .13f; if (z < rear + .1f) break; k.At(s * .955f, up + .66f, z).Box(.02f, .10f, .13f, i % 2 == 0 ? red : cream); }
            float[] az = { 1.42f, -1.48f }; foreach (float z in az) for (int s = -1; s <= 1; s += 2) Arch(k, s, up, z, big, trim);
            shell = k.Make("Shell", transform).transform; Seat = new GameObject("CarPerch").transform; Seat.SetParent(shell, false); Seat.localPosition = suv ? new Vector3(-.28f, up + roof + .38f, -.75f) : new Vector3(.42f, up + .86f, -1.85f);
            for (int i = 0; i < 4; i++) { hub[i] = new GameObject("Hub").transform; hub[i].SetParent(transform, false); hub[i].localPosition = new Vector3((i % 2 == 0 ? -1 : 1) * .86f, big, az[i / 2]); Kit w = new Kit(); w.Turn(Quaternion.Euler(0, 90, 0)); Tyre(w, big, .34f, t.rims); wheel[i] = w.Make("Wheel", hub[i]).transform; }
        }
        static void Side(Kit k, Color g, float z0, float y0, float z1, float y1, float back) { k.Hull(g, z0, y0, .912f, z1, y1, .80f, back, y1, .80f, back, y0, .912f); }
        static void Arch(Kit k, int s, float up, float z, float r, Color c) { Vector3 o = k.O; for (int i = 0; i <= 6; i++) { float a = i * 30 * Mathf.Deg2Rad; k.At(s * .97f, r + Mathf.Sin(a) * (r + .13f) - .05f, z + Mathf.Cos(a) * (r + .13f)).Turn(Quaternion.Euler(-(i * 30 - 90), 0, 0)).Box(.17f, .08f, r * .62f, c); } k.Turn(Quaternion.identity); k.O = o; }
        /// Wheel with its axle along z.
        static void Tyre(Kit k, float r, float w, int style = 0)
        {
            Color rub = H(0x25211F), rim = style == 1 ? H(0x3A3A40) : style == 2 ? H(0xE8B53C) : style == 3 ? H(0xF4F1EA) : H(0xD8D2C4), dark = style == 1 ? H(0x17171A) : style == 2 ? H(0x9A6A1C) : style == 3 ? H(0xB02A22) : H(0x6D675E); float cut = style == 1 ? 60.01f : style == 3 ? 45.01f : 30.01f; k.Loft(18, (a, t) => (int)(a / 20.01f) % 2 == 0 ? rub : H(0x37312E), new Kit.Ring(-w / 2, 0, r * .86f, r * .86f), new Kit.Ring(-w * .36f, 0, r, r), new Kit.Ring(w * .36f, 0, r, r), new Kit.Ring(w / 2, 0, r * .86f, r * .86f)); k.Loft(12, (a, t) => (int)(a / cut) % 2 == 0 ? rim : dark, new Kit.Ring(-w * .54f, 0, r * .54f, r * .54f), new Kit.Ring(w * .54f, 0, r * .54f, r * .54f)); k.Loft(8, rub, new Kit.Ring(-w * .60f, 0, r * .16f, r * .16f), new Kit.Ring(w * .60f, 0, r * .16f, r * .16f));
        }
        public void Show(CarSim s, float dt)
        {
            transform.localPosition = s.p; transform.localRotation = Quaternion.Euler(-s.pitch, s.h, 0) * Quaternion.Euler(0, 0, s.roll); spin += s.v * dt * 125; for (int i = 0; i < 4; i++) { hub[i].localRotation = Quaternion.Euler(0, i < 2 ? s.steer * 26 : 0, 0); wheel[i].localRotation = Quaternion.Euler(spin, 0, 0); } shell.localPosition = new Vector3(0, s.air ? .10f : Mathf.Sin(Time.time * 31) * .008f * Mathf.Min(1, Mathf.Abs(s.v) * .2f), 0);
        }
    }
}
