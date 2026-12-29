using UnityEngine;

namespace Namoos
{
    /// People, animals, tents, palms and buildings, all of our own design.
    public static class Props
    {
        static Color H(int h) { return Data.Hex(h); }
        public static Mesh Palm(System.Random r)
        {
            Kit k = new Kit(); float lean = (float)r.NextDouble() * 1.2f - .6f, tall = 6 + (float)r.NextDouble() * 3; Vector3 top = Vector3.zero; for (int i = 0; i < 6; i++) { float f = i / 6f; k.At(lean * f * f, tall * f, 0).Post(.40f - f * .12f, .32f - f * .12f, tall / 6 + .06f, i % 2 == 0 ? H(0x8A6238) : H(0x755029), 7); top = new Vector3(lean * .95f, tall, 0); }
            k.O = top; k.Ball(.5f, .5f, .5f, H(0x6B5A2A), 8); for (int i = 0; i < 11; i++) { float a = i * 2 * Mathf.PI / 11 + (float)r.NextDouble() * .3f, u = i % 3 * .28f + .05f; Vector3 d = new Vector3(Mathf.Cos(a), u, Mathf.Sin(a)).normalized; k.Leaf(Vector3.zero, d, new Vector3(-Mathf.Sin(a), 0, Mathf.Cos(a)), 3.9f, .95f, (t, s) => Kit.Mix(i % 2 == 0 ? H(0x3F7D3A) : H(0x55953F), H(0xA8BF55), t * .55f), .55f); }
            for (int i = 0; i < 4; i++) { float a = i * 1.57f + .4f; k.O = top + new Vector3(Mathf.Cos(a) * .55f, -.55f, Mathf.Sin(a) * .55f); k.Ball(.22f, .38f, .22f, H(0xB4551D), 7); } return k.Mesh("Palm");
        }
        /// Desert acacia: a flat green roof.
        public static Mesh Samr(System.Random r)
        {
            Kit k = new Kit(); k.Post(.32f, .2f, 2.6f, H(0x6B4A2C), 7); k.At(0, 2.3f, 0).Turn(Quaternion.Euler(0, 0, 38)).Post(.18f, .1f, 2.2f, H(0x6B4A2C), 6); k.Turn(Quaternion.Euler(30, 0, -36)).Post(.18f, .1f, 2.2f, H(0x6B4A2C), 6); k.Turn(Quaternion.identity); for (int i = 0; i < 5; i++) { float a = i * 1.26f; k.At(Mathf.Cos(a) * 1.7f, 4.1f + (float)r.NextDouble() * .5f, Mathf.Sin(a) * 1.7f).Ball(1.7f, .55f, 1.5f, i % 2 == 0 ? H(0x748F3C) : H(0x8BA548), 8); } k.At(0, 4.7f, 0).Ball(1.6f, .5f, 1.6f, H(0x98B152), 8); return k.Mesh("Samr");
        }
        public static Mesh Bush(System.Random r) { Kit k = new Kit(); for (int i = 0; i < 4; i++) { float a = i * 1.6f; k.At(Mathf.Cos(a) * .5f, .3f, Mathf.Sin(a) * .5f).Ball(.6f, .45f + (float)r.NextDouble() * .2f, .55f, i % 2 == 0 ? H(0x8C9A4C) : H(0xA2A95A), 7); } return k.Mesh("Bush"); }
        /// Haloxylon, the leafless desert shrub: grey stems and thin green brushes.
        public static Mesh Ghada(System.Random r) { Kit k = new Kit(); for (int i = 0; i < 6; i++) { float a = i * 1.05f, t = 22 + (float)r.NextDouble() * 24; Quaternion q = Quaternion.Euler(0, a * 57, 0) * Quaternion.Euler(t, 0, 0); k.At(0, 0, 0).Turn(q).Post(.10f, .05f, 1.5f, H(0x8B7B68), 5); for (int j = 0; j < 3; j++) { k.O = q * new Vector3(0, 1.0f + j * .35f, 0); k.Turn(q).Ball(.32f, .42f, .30f, j % 2 == 0 ? H(0x7C8B55) : H(0x93A068), 6); } } return k.Mesh("Ghada"); }
        /// A clump of steppe grass.
        public static Mesh Grass(System.Random r, Color a, Color b) { Kit k = new Kit(); for (int i = 0; i < 13; i++) { float q = i * 2.4f, d = (float)r.NextDouble() * .5f; Vector3 o = new Vector3(Mathf.Cos(q) * d, 0, Mathf.Sin(q) * d), u = new Vector3(Mathf.Cos(q) * .5f, 1, Mathf.Sin(q) * .5f).normalized; k.Leaf(o, u, new Vector3(-Mathf.Sin(q), 0, Mathf.Cos(q)), .75f + (float)r.NextDouble() * .5f, .11f, (t, s) => Kit.Mix(a, b, t), .22f); } return k.Mesh("Grass"); }
        public static Mesh Stone(System.Random r, Color c) { Kit k = new Kit(); k.Rock(1.6f, 1.5f, 1.4f, c, Kit.Mix(c, Color.white, .35f), r); k.At(1.7f, 0, .6f).Rock(.8f, .7f, .8f, c, Kit.Mix(c, Color.white, .3f), r); return k.Mesh("Stone"); }

        /// Black goat-hair tent with a woven band.
        public static Mesh Tent()
        {
            Kit k = new Kit(); Color wool = H(0x2B2320), band = H(0xF1E6CF), red = H(0xB02A22); const int n = 13; for (int face = 0; face < 2; face++) { k.At(0, face == 0 ? .05f : 0, 0); if (face == 1) k.Turn(Quaternion.Euler(0, 180, 0)); k.Sheet(n, 6, (x, z) => { float u = x / (n - 1f) * 2 - 1, w = z / 5f; float ridge = 3.4f - Mathf.Abs(Mathf.Sin(u * 4.7f)) * .55f; return new Vector3(u * 6.5f, Mathf.Lerp(ridge, .9f, w * w * .6f + w * .4f), w * 4 - .02f); }, (x, z) => z == 3 ? band : z == 4 ? red : wool); }
            k.Turn(Quaternion.identity); for (int i = -1; i <= 1; i++) { k.At(i * 4.2f, 0, 0).Post(.09f, .08f, 3.4f, H(0x9A6B3C), 6); k.At(i * 5.5f, 0, 4).Post(.07f, .07f, 1.1f, H(0x9A6B3C), 6); k.At(i * 5.5f, 0, -4).Post(.07f, .07f, 1.1f, H(0x9A6B3C), 6); }
            k.At(0, .02f, 5.6f).Box(7, .06f, 3.2f, red); k.At(0, .05f, 5.6f).Box(6.2f, .06f, 2.4f, band); k.At(0, .08f, 5.6f).Box(5.6f, .06f, 1.8f, wool); for (int i = -1; i <= 1; i++) k.At(i * 2.3f, .1f, 4.3f).Box(1.9f, .5f, .55f, i == 0 ? band : red, .92f); return k.Mesh("Tent");
        }
        public static Mesh Fire() { Kit k = new Kit(); for (int i = 0; i < 7; i++) { float a = i * .9f; k.At(Mathf.Cos(a) * .7f, .1f, Mathf.Sin(a) * .7f).Ball(.22f, .17f, .2f, H(0x7C6A5A), 6); } for (int i = 0; i < 3; i++) { float a = i * 2.1f; k.At(Mathf.Cos(a) * .15f, .12f, Mathf.Sin(a) * .15f).Post(.2f, .01f, .9f - i * .2f, i == 0 ? H(0xFFD24A) : H(0xF2731F), 6); } return k.Mesh("Fire"); }
        /// Round goblet perch.
        public static Mesh Perch(Gear g) { Kit k = new Kit(); k.Post(.05f, .05f, .95f, H(0x7A4F2B), 8); k.At(0, 0, 0).Post(.24f, .06f, .14f, H(0x7A4F2B), 10); k.At(0, .85f, 0).Post(.10f, .27f, .22f, g.main, 14); k.At(0, 1.07f, 0).Post(.28f, .28f, .07f, g.trim, 14); k.At(0, 1.14f, 0).Post(.24f, .24f, .035f, H(0x5F8A46), 14); return k.Mesh("Perch"); }

        /// A falconer. arm: the glove is lifted for the falcon.
        public static Mesh Man(int red, bool arm)
        {
            Kit k = new Kit(); Color robe = H(0xFBF8F0), fold = H(0xE6E0D2), skin = H(0xC58A5C), cloth = red == 1 ? H(0xE9DAD2) : Color.white, check = red == 1 ? H(0xC8372D) : H(0xF0EEE8), black = H(0x1B1714);
            Quaternion q = Kit.Up; k.Turn(q).Loft(14, (a, t) => (int)(a / 25.8f) % 3 == 0 ? fold : robe, new Kit.Ring(.06f, 0, .30f, .25f), new Kit.Ring(.55f, 0, .27f, .22f), new Kit.Ring(.95f, 0, .26f, .20f), new Kit.Ring(1.28f, 0, .29f, .19f), new Kit.Ring(1.42f, 0, .20f, .14f), new Kit.Ring(1.48f, 0, .09f, .09f)); k.Turn(Quaternion.identity); for (int s = -1; s <= 1; s += 2) k.At(s * .12f, .05f, .10f).Ball(.08f, .05f, .16f, H(0x6B4226), 7);
            k.At(0, 1.64f, 0).Ball(.155f, .19f, .165f, skin, 14); k.At(0, 1.60f, .165f).Ball(.03f, .035f, .035f, skin, 6); for (int s = -1; s <= 1; s += 2) { k.At(s * .06f, 1.67f, .150f).Ball(.022f, .028f, .015f, black, 7); k.At(s * .06f, 1.715f, .150f).Ball(.036f, .010f, .012f, black, 6); } k.At(0, 1.535f, .105f).Ball(.105f, .065f, .07f, black, 10); k.At(0, 1.565f, .158f).Ball(.055f, .014f, .014f, black, 7);
            k.At(0, 1.70f, -.03f).Ball(.195f, .165f, .195f, cloth, 14); for (int s = -1; s <= 1; s += 2) k.At(s * .155f, 1.86f, -.02f).Leaf(Vector3.zero, new Vector3(s * .16f, -1, .06f).normalized, new Vector3(0, .05f, 1), .66f, .30f, (t, u) => (int)(t * 9) % 2 == 0 ? cloth : check, .02f); k.At(0, 1.84f, -.14f).Leaf(Vector3.zero, new Vector3(0, -1, -.22f).normalized, new Vector3(1, 0, 0), .78f, .46f, (t, u) => (int)(t * 9) % 2 == 0 ? cloth : check, .02f);
            for (int i = 0; i < 2; i++) k.At(0, 1.775f + i * .038f, -.03f).Turn(Kit.Up).Torus(.178f, .020f, f => black, 18, 6); k.Turn(Quaternion.identity);
            k.At(-.27f, 1.32f, 0).Turn(Quaternion.Euler(82, -8, 0)).Loft(9, robe, new Kit.Ring(0, 0, .09f, .09f), new Kit.Ring(.30f, 0, .085f, .085f), new Kit.Ring(.56f, 0, .10f, .10f)); k.At(-.31f, .73f, .08f).Turn(Quaternion.identity).Ball(.055f, .075f, .055f, skin, 8);
            if (arm) { k.At(.26f, 1.30f, 0).Turn(Quaternion.Euler(28, 48, 0)).Loft(9, robe, new Kit.Ring(0, 0, .09f, .09f), new Kit.Ring(.34f, 0, .09f, .09f)); k.At(.49f, 1.14f, .20f).Turn(Quaternion.Euler(-22, 18, 0)).Loft(9, (a, t) => t > .45f ? H(0x7A4A22) : robe, new Kit.Ring(0, 0, .09f, .09f), new Kit.Ring(.14f, 0, .10f, .10f), new Kit.Ring(.15f, 0, .115f, .115f), new Kit.Ring(.40f, 0, .085f, .085f)); k.At(.62f, 1.31f, .62f).Turn(Quaternion.identity).Ball(.085f, .08f, .10f, H(0x7A4A22), 9); }
            else { k.At(.27f, 1.32f, 0).Turn(Quaternion.Euler(82, 8, 0)).Loft(9, robe, new Kit.Ring(0, 0, .09f, .09f), new Kit.Ring(.30f, 0, .085f, .085f), new Kit.Ring(.56f, 0, .10f, .10f)); k.At(.31f, .73f, .08f).Turn(Quaternion.identity).Ball(.055f, .075f, .055f, skin, 8); } return k.Mesh("Man");
        }
        public static Mesh Camel()
        {
            Kit k = new Kit(); Color a = H(0xCF9A5E), b = H(0xB37D45), d = H(0x5C3D22); k.At(0, 1.95f, 0).Loft(12, (q, t) => Mathf.Sin(q * Mathf.Deg2Rad) > .7f ? b : a, new Kit.Ring(-1.15f, 0, .18f, .22f), new Kit.Ring(-.9f, .02f, .42f, .46f), new Kit.Ring(-.4f, .08f, .50f, .58f), new Kit.Ring(.15f, .05f, .50f, .60f), new Kit.Ring(.7f, 0, .42f, .52f), new Kit.Ring(1.05f, .05f, .22f, .30f)); k.At(0, 2.62f, -.12f).Ball(.34f, .52f, .52f, b, 10);
            k.At(0, 1.95f, .95f).Turn(Quaternion.Euler(-28, 0, 0)).Loft(9, a, new Kit.Ring(0, 0, .24f, .30f), new Kit.Ring(.6f, -.10f, .17f, .21f), new Kit.Ring(1.05f, .02f, .14f, .17f)); k.At(0, 2.42f, 1.80f).Turn(Quaternion.Euler(-74, 0, 0)).Loft(9, a, new Kit.Ring(0, 0, .15f, .17f), new Kit.Ring(.7f, 0, .12f, .13f)); k.At(0, 3.18f, 1.98f).Turn(Quaternion.Euler(10, 0, 0)).Loft(9, a, new Kit.Ring(-.14f, 0, .12f, .13f), new Kit.Ring(.08f, .02f, .16f, .17f), new Kit.Ring(.40f, -.02f, .11f, .11f), new Kit.Ring(.60f, -.04f, .10f, .09f));
            for (int s = -1; s <= 1; s += 2) { k.Turn(Quaternion.identity); k.At(s * .15f, 3.26f, 2.10f).Ball(.035f, .045f, .04f, H(0x17120F), 7); k.At(s * .13f, 3.38f, 1.92f).Ball(.04f, .09f, .03f, b, 6); for (int e = -1; e <= 1; e += 2) { k.At(s * .26f, .95f, e * .75f).Post(.13f, .20f, 1.0f, a, 8); k.At(s * .26f, .08f, e * .75f).Post(.085f, .12f, .9f, a, 8); k.At(s * .26f, .0f, e * .75f + .03f).Post(.15f, .11f, .12f, d, 8); } }
            k.At(0, 2.38f, -.12f).Turn(Quaternion.identity).Box(1.12f, .10f, 1.2f, H(0xB02A22), .7f); k.At(0, 1.95f, -1.12f).Turn(Quaternion.Euler(70, 180, 0)).Loft(6, b, new Kit.Ring(0, 0, .05f, .05f), new Kit.Ring(.6f, 0, .03f, .03f), new Kit.Ring(.75f, 0, .07f, .07f)); return k.Mesh("Camel");
        }
        /// Square coastal fort: four walls, round and square towers, a gate and a flat yard.
        public static Mesh Fort()
        {
            Kit k = new Kit(); Color w = H(0xD9B283), l = H(0xEBCFA2), d = H(0x8A5F38); for (int i = 0; i < 4; i++) { Quaternion q = Quaternion.Euler(0, i * 90, 0); k.O = q * new Vector3(0, -1, 22); k.Turn(q).Box(40, 10, 3, w, .985f); for (int m = -9; m <= 9; m++) { k.O = q * new Vector3(m * 2, 8.9f, 22.6f); k.Box(1.15f, 1.3f, .9f, l, .72f); } for (int m = -3; m <= 3; m++) if (i != 2 || m != 0) { k.O = q * new Vector3(m * 5, 4.8f, 23.5f); k.Box(.6f, 1.1f, .15f, d); } }
            for (int i = 0; i < 4; i++) { float x = i < 2 ? -22 : 22, z = i % 2 == 0 ? -22 : 22; k.Turn(Quaternion.identity).At(x, -1, z); if (i != 3) k.Post(5.2f, 4.5f, 15, w, 16); else k.Box(9.5f, 15, 9.5f, w, .92f); for (int m = 0; m < 10; m++) { float a = m * .628f; k.Turn(Quaternion.Euler(0, -m * 36, 0)); k.O = new Vector3(x + Mathf.Cos(a) * 4.1f, 13.8f, z + Mathf.Sin(a) * 4.1f); k.Box(.9f, 1.5f, 1.3f, l, .72f); } }
            k.Turn(Quaternion.identity).At(0, -1, -23.6f).Box(6, 8.2f, 1.2f, l); k.At(0, -1, -24.3f).Box(3.6f, 6, .4f, d); for (int i = -1; i <= 1; i += 2) k.At(i * .9f, 1.6f, -24.6f).Ball(.16f, .16f, .1f, H(0xE8B53C), 7); return k.Mesh("Fort");
        }
        static Mesh Cloud(System.Random r) { Kit k = new Kit(); for (int i = 0; i < 6; i++) k.At((i - 2.5f) * 9, (float)r.NextDouble() * 4, (float)r.NextDouble() * 9).Ball(9 + (float)r.NextDouble() * 7, 5 + (float)r.NextDouble() * 4, 8, Color.white, 10); return k.Mesh("Cloud"); }
        static Mesh Flag(Color a, Color b) { Kit k = new Kit(); k.Post(.14f, .10f, 13, H(0xE9E2D2), 7); for (int f = 0; f < 2; f++) { k.At(0, 0, f * .03f); if (f == 1) k.Turn(Quaternion.Euler(0, 180, 0)); int q = f; k.Sheet(5, 7, (x, y) => new Vector3((q == 0 ? 1 : -1) * (q == 0 ? x : 4 - x) * .75f, 6 + y, Mathf.Sin(x * 1.3f) * .25f * (q == 0 ? 1 : -1)), (x, y) => y % 2 == 0 ? a : b); } return k.Mesh("Flag"); }

        public static GameObject Put(Mesh m, Transform root, float x, float y, float z, float yaw, float size = 1, bool shadow = true) { GameObject g = Kit.Put(m, m.name, root, null, shadow); g.transform.localPosition = new Vector3(x, y, z); g.transform.localRotation = Quaternion.Euler(0, yaw, 0); g.transform.localScale = Vector3.one * size; return g; }
        public static void Camp(World w, Transform root, bool pool)
        {
            Mesh man = Man(1, false), man2 = Man(0, false), camel = Camel(); Put(Tent(), root, -9, w.Sand(-9, 9), 9, 160, 1.25f); Put(Fire(), root, -2, w.Sand(-2, 2), 2, 0, 1.2f); Put(man, root, -4.4f, w.Sand(-4, 3), 3.4f, 118, 1.15f); Put(man2, root, -.6f, w.Sand(0, 4), 4.6f, 205, 1.15f); Put(camel, root, 12, w.Sand(12, 14), 14, 215); Put(camel, root, 17, w.Sand(17, 10), 11, 250, .92f); if (!pool) return;
            Color a = H(0x2FA3B5), b = H(0x7FD6D3); GameObject p = new Kit().Sheet(2, 2, (x, z) => new Vector3(x * 34 - 17, 0, z * 24 - 12), (x, z) => z == 0 ? a : b).Make("Pool", root, null, false); p.transform.localPosition = new Vector3(26, .14f, -22);
        }
        public static void Scatter(World w, Transform root, System.Random r)
        {
            Course c = w.C; Mesh[] palm = { Palm(r), Palm(r), Palm(r) }, stone = { Stone(r, c.rock), Stone(r, c.rock) }; Mesh samr = Samr(r), bush = Bush(r), camel = Camel(), cloud = Cloud(r);
            if (c.village || c.hunt) { } else if (c.fort) Put(Fort(), root, 0, 0, 0, 0); else if (c.camp || c.sea > 0 || c.mesa > 0) Camp(w, root, c.green > 0); if (c.fort) { Put(Tent(), root, 44, w.Sand(44, -30), -30, 200, 1.2f); Put(camel, root, 38, w.Sand(38, -44), -44, 120); }
            if (c.hunt) { Wild(w, root, r, palm, samr, stone, camel, cloud); return; }
            int trees = c.green > 0 ? 130 : c.sea > 0 ? 30 : 46, count = c.green > 0 ? 290 : 230; for (int i = 0, placed = 0; i < 2600 && placed < count; i++)
            {
                float a = (float)r.NextDouble() * 6.283f, q = Mathf.Sqrt((float)r.NextDouble()) * 640; float x = Mathf.Cos(a) * q, z = Mathf.Sin(a) * q; if (i % 4 != 0) { Vector3 n = w.Path[r.Next(w.Path.Length)]; x = n.x + (float)(r.NextDouble() - .5) * 150; z = n.z + (float)(r.NextDouble() - .5) * 150; q = Mathf.Sqrt(x * x + z * z); } float y = w.Sand(x, z); if (y < w.Water + 1.2f || q < (c.village ? 104 : c.fort ? 48 : 34) || w.PathDistance(x, z) < 15 || Mathf.Abs(w.Sand(x + 4, z) - w.Sand(x - 4, z)) > 3.4f || Mathf.Abs(w.Sand(x, z + 4) - w.Sand(x, z - 4)) > 3.4f) continue;
                float turn = (float)r.NextDouble() * 360, size = 1.15f + (float)r.NextDouble() * .7f; Mesh m; if (placed < trees) m = c.green > 0 || c.sea > 0 ? palm[r.Next(3)] : r.Next(3) == 0 ? palm[r.Next(3)] : samr; else { int k = r.Next(10); m = k < 5 ? bush : k < 9 ? stone[r.Next(2)] : camel; if (m == camel) size = 1.25f; else if (m != bush) size *= 1.4f; } Put(m, root, x, y - .1f, z, turn, size, m != bush); if (m != bush) w.Round(x, z, m == stone[0] || m == stone[1] ? 1.5f * size : m == camel ? 1.3f : .5f); placed++;
            }
            if (c.mood != "night") for (int i = 0; i < 11; i++) { float a = i * .571f + .2f, q = 420 + (float)r.NextDouble() * 330; Put(cloud, root, Mathf.Cos(a) * q, 190 + (float)r.NextDouble() * 60, Mathf.Sin(a) * q, a * 57, 1.2f + (float)r.NextDouble(), false); }
        }
        /// Plants and stones of the hunting grounds, thicker near the track where the player drives.
        static void Wild(World w, Transform root, System.Random r, Mesh[] palm, Mesh samr, Mesh[] stone, Mesh camel, Mesh cloud)
        {
            Course c = w.C; bool cold = c.snow > 0; Mesh[] soft = c.plants == 1 ? new[] { Ghada(r), Ghada(r), Bush(r) } : c.plants == 2 ? new[] { Grass(r, H(0x8E8A4C), H(0xD9C982)), Grass(r, H(0x7F8B4A), H(0xC9C27A)), Bush(r) } : new[] { Bush(r) }; int all = c.plants == 0 ? 60 : 330, put = 0; float reach = c.peaks > 0 ? 440 : 600;
            for (int i = 0; i < 4000 && put < all; i++) { float a = (float)r.NextDouble() * 6.283f, q = Mathf.Sqrt((float)r.NextDouble()) * reach, x = Mathf.Cos(a) * q, z = Mathf.Sin(a) * q; if (i % 3 != 0) { Vector3 n = w.Path[r.Next(w.Path.Length)]; x = n.x + (float)(r.NextDouble() - .5) * 130; z = n.z + (float)(r.NextDouble() - .5) * 130; q = Mathf.Sqrt(x * x + z * z); } if (q < 52 || w.PathDistance(x, z) < 8 || Mathf.Abs(w.Sand(x + 4, z) - w.Sand(x - 4, z)) > 3.6f || Mathf.Abs(w.Sand(x, z + 4) - w.Sand(x, z - 4)) > 3.6f) continue; float s = 1.1f + (float)r.NextDouble() * .9f; int k = r.Next(12); bool rock = k > 9, animal = k == 9 && put % 5 == 0; if (rock && c.plants == 0) continue; Mesh m = rock ? stone[r.Next(2)] : animal ? camel : soft[r.Next(soft.Length)]; if (c.plants == 1 && k == 0) m = samr; Put(m, root, x, w.Sand(x, z) - .08f, z, (float)r.NextDouble() * 360, animal ? 1.2f : s, rock || animal || m == samr); if (rock) w.Round(x, z, 1.4f * s); else if (animal) w.Round(x, z, 1.3f); else if (m == samr) w.Round(x, z, .5f); put++; }
            int clouds = cold ? 14 : c.mood == "haze" ? 4 : 9; for (int i = 0; i < clouds; i++) { float a = i * 6.283f / clouds + .2f, q = 420 + (float)r.NextDouble() * 330; Put(cloud, root, Mathf.Cos(a) * q, 200 + (float)r.NextDouble() * 60, Mathf.Sin(a) * q, a * 57, 1.2f + (float)r.NextDouble(), false); }
        }
        /// Flags and spectators under the last ring.
        public static void Finish(World w, Gate g, Transform root)
        {
            Vector3 side = new Vector3(g.n.z, 0, -g.n.x); Mesh f = Flag(H(0x7A1433), Color.white), m1 = Man(1, false), m2 = Man(0, true); for (int i = 0; i < 6; i++) { float s = i % 2 == 0 ? 1 : -1; Vector3 p = g.p + side * (s * 13) - g.n * (i / 2 * 9); float y = w.Ground(p.x, p.z); if (y <= w.Water + .01f) continue; Put(f, root, p.x, y, p.z, g.yaw); p = p + side * (s * 3); Put(i % 4 < 2 ? m1 : m2, root, p.x, w.Ground(p.x, p.z), p.z, g.yaw + 180 + s * -40, 1.3f); }
        }
    }
}
