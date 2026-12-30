using UnityEngine;

namespace Namoos
{
    /// People, animals, tents, palms and buildings, all of our own design.
    public static class Props
    {
        static Color H(int h) { return Data.Hex(h); }
        /// Things of the land from Resources/Models/nature (tools/models/nature.py).
        static Paint[] Tints(Color rock, Color grass, Color door)
        {
            // bark, bark2, leafA, leafB, dry, date, rock, rock2, fur, fur2, hoof, black, saddle, saddle2, mud, gyps, wood, door, teal, dark, brass, then the birds
            Color[] c = { H(0x7D6650), H(0x8D7252), Kit.Mix(H(0x76805A), grass, .4f), Kit.Mix(H(0x929A66), grass, .3f), H(0xB59463), H(0xA8481A), rock, Kit.Mix(rock, H(0xE6D6B8), .4f), H(0xC79A66), H(0x9A6C3F), H(0x3C2C20), H(0x0C0A09), H(0x8E1C17), H(0xE6DCC4), H(0xCFA97F), H(0xE9D8BA), H(0x6B4A2C), door, H(0x2E7F86), H(0x231A14), H(0xC9962F) };
            Paint[] p = new Paint[29]; for (int i = 0; i < p.Length; i++) p[i] = new Paint(i < c.Length ? c[i] : Color.white, i == 11 ? .9f : i == 17 || i == 18 ? .25f : i == 2 || i == 3 ? .18f : i == 20 ? .65f : 0, i == 20 ? 1 : 0); return p;
        }
        static readonly int[] Sets = { 0, 0, 1, 1, 1, 0, 2, 2, 0, 0, 0, 0, 0, 0, 2, 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        static readonly Color Green = new Color(.45f, .50f, .30f);
        static Mesh Land(string part, Color rock, Color grass, Color door) { return Real.Build("land:" + part + rock + grass + door, "nature", new[] { part }, Tints(rock, grass, door), Sets, 3); }
        static Mesh Land(string part) { return Land(part, H(0xA08A6C), Green, H(0x2B6F74)); }
        static int palms, shrubs;
        public static Mesh Palm(System.Random r) { return Land("palm" + palms++ % 3); }
        /// Desert acacia: a flat green roof.
        public static Mesh Samr(System.Random r) { return Land("samr" + r.Next(2)); }
        public static Mesh Bush(System.Random r) { return Land("bush" + shrubs++ % 2, Color.gray, H(0x8C9150), Color.gray); }
        /// Haloxylon, the leafless desert shrub: grey stems and thin green brushes.
        public static Mesh Ghada(System.Random r) { return Land("ghada" + shrubs++ % 2, Color.gray, H(0x8A9468), Color.gray); }
        /// A clump of steppe grass.
        public static Mesh Grass(System.Random r, Color a, Color b) { return Land("grass", Color.gray, Kit.Mix(a, b, .5f) * 1.25f, Color.gray); }
        public static Mesh Stone(System.Random r, Color c) { return Land("stone" + r.Next(2), c, Green, Color.gray); }
        /// Mud houses of the village: size number 0 to 7, colour of the door.
        public static Mesh House(int i, Color door) { Mesh m = Land("house" + i, Color.gray, Green, door); doors[m] = door; return m; }
        static readonly System.Collections.Generic.Dictionary<Mesh, Color> doors = new System.Collections.Generic.Dictionary<Mesh, Color>();
        /// Body and right or left wing of a prey bird: 0 dove, 1 sandgrouse, 2 houbara.
        public static GameObject Bird(int kind, int wing, Color back, Color dark, Color belly, Transform root)
        {
            Paint[] p = new Paint[29]; Paint b = new Paint(back, .1f), d = new Paint(dark, .1f), w = new Paint(belly); for (int i = 0; i < 29; i++) p[i] = b; p[11] = new Paint(H(0x0C0A09), .9f); p[22] = p[26] = d; p[23] = p[27] = w; p[24] = new Paint(kind == 0 ? H(0xB5533C) : H(0xC9B26A), .2f); p[28] = new Paint(H(0x2B2A2C), .4f);
            int[] set = new int[29]; set[21] = set[22] = set[23] = 1; set[25] = set[26] = set[27] = 2; string part = "prey" + kind + (wing == 0 ? "" : "_wing"); GameObject g = Kit.Put(Real.Build("prey:" + kind + wing, "nature", new[] { part }, p, set, 3, null, wing == 2), wing == 0 ? "Pigeon" : "PigeonWing", root); g.GetComponent<MeshRenderer>().sharedMaterials = new[] { Kit.Solid, Real.Mat("Cut", "feather"), Real.Mat("Solid", "plume") }; return g;
        }

        /// Black goat-hair tent with a woven band.
        public static Mesh Tent() { return Real.Camp("tent"); }
        public static Mesh Fire() { return Real.Camp("fire"); }
        /// Round goblet perch.
        public static Mesh Perch(Gear g) { Kit k = new Kit(); k.Post(.05f, .05f, .95f, H(0x7A4F2B), 8); k.At(0, 0, 0).Post(.24f, .06f, .14f, H(0x7A4F2B), 10); k.At(0, .85f, 0).Post(.10f, .27f, .22f, g.main, 14); k.At(0, 1.07f, 0).Post(.28f, .28f, .07f, g.trim, 14); k.At(0, 1.14f, 0).Post(.24f, .24f, .035f, H(0x5F8A46), 14); return k.Mesh("Perch"); }

        /// A man who stands there; red: shemagh, arm: ready for a falcon.
        public static GameObject Man(int red, bool arm, Transform root, float x, float y, float z, float yaw, float size) { ManModel m = ManModel.Make(root, red == 1 ? 0 : 1, red, size, red == 1 ? 1 : 0, true, red == 1 ? ManModel.Nashmi : 0, arm); m.carry = arm; m.Walk(0, 0); m.transform.localPosition = new Vector3(x, y, z); m.transform.localRotation = Quaternion.Euler(0, yaw, 0); return m.gameObject; }
        public static Mesh Camel() { return Land("camel"); }
        /// Square coastal fort: four walls, round and square towers, a gate and a flat yard.
        public static Mesh Fort()
        {
            Kit k = new Kit(); Color w = H(0xD9B283), l = H(0xEBCFA2), d = H(0x8A5F38); for (int i = 0; i < 4; i++) { Quaternion q = Quaternion.Euler(0, i * 90, 0); k.O = q * new Vector3(0, -1, 22); k.Turn(q).Box(40, 10, 3, w, .985f); for (int m = -9; m <= 9; m++) { k.O = q * new Vector3(m * 2, 8.9f, 22.6f); k.Box(1.15f, 1.3f, .9f, l, .72f); } for (int m = -3; m <= 3; m++) if (i != 2 || m != 0) { k.O = q * new Vector3(m * 5, 4.8f, 23.5f); k.Box(.6f, 1.1f, .15f, d); } }
            for (int i = 0; i < 4; i++) { float x = i < 2 ? -22 : 22, z = i % 2 == 0 ? -22 : 22; k.Turn(Quaternion.identity).At(x, -1, z); if (i != 3) k.Post(5.2f, 4.5f, 15, w, 16); else k.Box(9.5f, 15, 9.5f, w, .92f); for (int m = 0; m < 10; m++) { float a = m * .628f; k.Turn(Quaternion.Euler(0, -m * 36, 0)); k.O = new Vector3(x + Mathf.Cos(a) * 4.1f, 13.8f, z + Mathf.Sin(a) * 4.1f); k.Box(.9f, 1.5f, 1.3f, l, .72f); } }
            k.Turn(Quaternion.identity).At(0, -1, -23.6f).Box(6, 8.2f, 1.2f, l); k.At(0, -1, -24.3f).Box(3.6f, 6, .4f, d); for (int i = -1; i <= 1; i += 2) k.At(i * .9f, 1.6f, -24.6f).Ball(.16f, .16f, .1f, H(0xE8B53C), 7); return k.Mesh("Fort");
        }
        static Mesh Flag(Color a, Color b) { Kit k = new Kit(); k.Post(.14f, .10f, 13, H(0xE9E2D2), 7); for (int f = 0; f < 2; f++) { k.At(0, 0, f * .03f); if (f == 1) k.Turn(Quaternion.Euler(0, 180, 0)); int q = f; k.Sheet(5, 7, (x, y) => new Vector3((q == 0 ? 1 : -1) * (q == 0 ? x : 4 - x) * .75f, 6 + y, Mathf.Sin(x * 1.3f) * .25f * (q == 0 ? 1 : -1)), (x, y) => y % 2 == 0 ? a : b); } return k.Mesh("Flag"); }

        public static GameObject Put(Mesh m, Transform root, float x, float y, float z, float yaw, float size = 1, bool shadow = true)
        {
            bool land = m.name.StartsWith("land:"); GameObject g = Kit.Put(m, land ? "Land" : m.name, root, null, shadow); g.transform.localPosition = new Vector3(x, y, z); g.transform.localRotation = Quaternion.Euler(0, yaw, 0); g.transform.localScale = Vector3.one * size;
            if (land) Dress(g, m); else if (m.name == "camp:tent") Kit.Far(g.GetComponent<MeshRenderer>(), Real.Camp("tent_far"), .75f); else if (System.Array.IndexOf(Plaster, m.name) >= 0) g.GetComponent<MeshRenderer>().sharedMaterial = Kit.Wall; return g;
        }
        static readonly string[] Plaster = { "Fort", "Garage", "RaceGate", "Domes", "Kasbah", "Well" }; static readonly string[] Light = { "palm", "samr", "camel" };
        /// Materials by kind, a light copy far away, and nothing at all when it is only a few points on the screen.
        static void Dress(GameObject g, Mesh m)
        {
            Material[] mats = { Kit.Solid, Real.Mat("Leaf", "plants"), Kit.Wall }; MeshRenderer near = g.GetComponent<MeshRenderer>(); near.sharedMaterials = mats; string part = m.name.Substring(5); if (part.StartsWith("house")) { Kit.Far(near, Land(part.Substring(0, 6) + "_far", Color.gray, Green, doors[m]), .60f); return; } LODGroup l = g.AddComponent<LODGroup>(); foreach (string k in Light) if (part.StartsWith(k)) { string name = (k == "camel" ? "camel" : part.Substring(0, 5)) + "_far"; GameObject f = Kit.Put(Land(name), "Far", g.transform); MeshRenderer far = f.GetComponent<MeshRenderer>(); far.sharedMaterials = mats; l.SetLODs(new[] { new LOD(k == "camel" ? .16f : .36f, new Renderer[] { near }), new LOD(.008f, new Renderer[] { far }) }); l.RecalculateBounds(); return; }
            l.SetLODs(new[] { new LOD(.014f, new Renderer[] { near }) }); l.RecalculateBounds();
        }
        public static void Camp(World w, Transform root, bool pool)
        {
            Mesh camel = Camel(); Put(Tent(), root, -9, w.Sand(-9, 9), 9, 160, 1.25f); Put(Fire(), root, -2, w.Sand(-2, 2), 2, 0, 1.2f); Man(1, false, root, -4.4f, w.Sand(-4, 3), 3.4f, 118, 1.15f); Man(0, false, root, -.6f, w.Sand(0, 4), 4.6f, 205, 1.15f); Put(camel, root, 12, w.Sand(12, 14), 14, 215); Put(camel, root, 17, w.Sand(17, 10), 11, 250, .92f); if (!pool) return;
            Color a = H(0x2FA3B5), b = H(0x7FD6D3); GameObject p = new Kit().Sheet(2, 2, (x, z) => new Vector3(x * 34 - 17, 0, z * 24 - 12), (x, z) => z == 0 ? a : b).Make("Pool", root, null, false); p.transform.localPosition = new Vector3(26, .14f, -22);
        }
        public static void Scatter(World w, Transform root, System.Random r)
        {
            Course c = w.C; Mesh[] palm = { Palm(r), Palm(r), Palm(r) }, stone = { Stone(r, c.rock), Stone(r, c.rock) }; Mesh samr = Samr(r), bush = Bush(r), camel = Camel();
            if (c.village || c.hunt) { } else if (c.fort) Put(Fort(), root, 0, 0, 0, 0); else if (c.camp || c.sea > 0 || c.mesa > 0) Camp(w, root, c.green > 0); if (c.fort) { Put(Tent(), root, 44, w.Sand(44, -30), -30, 200, 1.2f); Put(camel, root, 38, w.Sand(38, -44), -44, 120); }
            if (c.hunt) { Wild(w, root, r, palm, samr, stone, camel); return; }
            int trees = c.green > 0 ? 130 : c.sea > 0 ? 30 : 46, count = c.green > 0 ? 290 : 230; for (int i = 0, placed = 0; i < 2600 && placed < count; i++)
            {
                float a = (float)r.NextDouble() * 6.283f, q = Mathf.Sqrt((float)r.NextDouble()) * 640; float x = Mathf.Cos(a) * q, z = Mathf.Sin(a) * q; if (i % 4 != 0) { Vector3 n = w.Path[r.Next(w.Path.Length)]; x = n.x + (float)(r.NextDouble() - .5) * 150; z = n.z + (float)(r.NextDouble() - .5) * 150; q = Mathf.Sqrt(x * x + z * z); } float y = w.Sand(x, z); if (y < w.Water + 1.2f || q < (c.village ? 104 : c.fort ? 48 : 34) || w.PathDistance(x, z) < 15 || Mathf.Abs(w.Sand(x + 4, z) - w.Sand(x - 4, z)) > 3.4f || Mathf.Abs(w.Sand(x, z + 4) - w.Sand(x, z - 4)) > 3.4f) continue;
                float turn = (float)r.NextDouble() * 360, size = 1.15f + (float)r.NextDouble() * .7f; Mesh m; if (placed < trees) m = c.green > 0 || c.sea > 0 ? palm[r.Next(3)] : r.Next(3) == 0 ? palm[r.Next(3)] : samr; else { int k = r.Next(10); m = k < 5 ? bush : k < 9 ? stone[r.Next(2)] : camel; if (m == camel) size = 1.25f; else if (m != bush) size *= 1.4f; } Put(m, root, x, y - .1f, z, turn, size, m != bush); if (m != bush) w.Round(x, z, m == stone[0] || m == stone[1] ? 1.5f * size : m == camel ? 1.3f : .5f); placed++;
            }
        }
        /// Plants and stones of the hunting grounds, thicker near the track where the player drives.
        static void Wild(World w, Transform root, System.Random r, Mesh[] palm, Mesh samr, Mesh[] stone, Mesh camel)
        {
            Course c = w.C; Mesh[] soft = c.plants == 1 ? new[] { Ghada(r), Ghada(r), Bush(r) } : c.plants == 2 ? new[] { Grass(r, H(0x8E8A4C), H(0xD9C982)), Grass(r, H(0x7F8B4A), H(0xC9C27A)), Bush(r) } : new[] { Bush(r) }; int all = c.plants == 0 ? 60 : 330, put = 0; float reach = c.peaks > 0 ? 440 : 600;
            for (int i = 0; i < 4000 && put < all; i++) { float a = (float)r.NextDouble() * 6.283f, q = Mathf.Sqrt((float)r.NextDouble()) * reach, x = Mathf.Cos(a) * q, z = Mathf.Sin(a) * q; if (i % 3 != 0) { Vector3 n = w.Path[r.Next(w.Path.Length)]; x = n.x + (float)(r.NextDouble() - .5) * 130; z = n.z + (float)(r.NextDouble() - .5) * 130; q = Mathf.Sqrt(x * x + z * z); } if (q < 52 || w.PathDistance(x, z) < 8 || Mathf.Abs(w.Sand(x + 4, z) - w.Sand(x - 4, z)) > 3.6f || Mathf.Abs(w.Sand(x, z + 4) - w.Sand(x, z - 4)) > 3.6f) continue; float s = 1.1f + (float)r.NextDouble() * .9f; int k = r.Next(12); bool rock = k > 9, animal = k == 9 && put % 5 == 0; if (rock && c.plants == 0) continue; Mesh m = rock ? stone[r.Next(2)] : animal ? camel : soft[r.Next(soft.Length)]; if (c.plants == 1 && k == 0) m = samr; Put(m, root, x, w.Sand(x, z) - .08f, z, (float)r.NextDouble() * 360, animal ? 1.2f : s, rock || animal || m == samr); if (rock) w.Round(x, z, 1.4f * s); else if (animal) w.Round(x, z, 1.3f); else if (m == samr) w.Round(x, z, .5f); put++; }
        }
        /// Flags and spectators under the last ring.
        public static void Finish(World w, Gate g, Transform root)
        {
            Vector3 side = new Vector3(g.n.z, 0, -g.n.x); Mesh f = Flag(H(0x7A1433), Color.white); for (int i = 0; i < 6; i++) { float s = i % 2 == 0 ? 1 : -1; Vector3 p = g.p + side * (s * 13) - g.n * (i / 2 * 9); float y = w.Ground(p.x, p.z); if (y <= w.Water + .01f) continue; Put(f, root, p.x, y, p.z, g.yaw); p = p + side * (s * 3); Man(i % 4 < 2 ? 1 : 0, i % 4 >= 2, root, p.x, w.Ground(p.x, p.z), p.z, g.yaw + 180 + s * -40, 1.3f); }
        }
    }
}
