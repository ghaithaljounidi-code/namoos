using System.Collections.Generic;
using UnityEngine;

namespace Namoos
{
    public class Gate { public Vector3 p, n; public float yaw; public GameObject go; public MeshFilter mesh; }

    /// The ground, the path of rings, rising air and everything that stands on the sand.
    public class World
    {
        public const float Half = 720, Ceiling = 135, Cell = 8, RingR = 8.5f; const int N = 181;
        public readonly Course C; public readonly List<Gate> Gates = new List<Gate>(); public readonly List<Vector3> Air3 = new List<Vector3>(); public readonly Vector3[] Path = new Vector3[240]; public float Length;
        readonly float[,] h = new float[N, N]; readonly System.Random rnd; readonly List<Transform> spin = new List<Transform>(); public float Water = -99;
        public static void Reset() { ringOn = ringNext = ringOff = null; }

        public World(Course c) { C = c; rnd = new System.Random(c.seed); if (c.sea > 0) Water = 0; MakePath(); MakeGround(); MakeGates(); MakeAir(); }
        float R(float a, float b) { return a + (float)rnd.NextDouble() * (b - a); }

        // ---- numbers only: used by the checks too -------------------------------------------------------------------
        static float Hash(int x, int y, int s) { unchecked { int n = x * 374761393 + y * 668265263 + s * 1274126177; n = (n ^ (n >> 13)) * 1274126177; return ((n ^ (n >> 16)) & 0xffff) / 65535f; } }
        static float Noise(float x, float y, int s) { int a = Mathf.FloorToInt(x), b = Mathf.FloorToInt(y); float u = x - a, v = y - b; u = u * u * (3 - 2 * u); v = v * v * (3 - 2 * v); return Mathf.Lerp(Mathf.Lerp(Hash(a, b, s), Hash(a + 1, b, s), u), Mathf.Lerp(Hash(a, b + 1, s), Hash(a + 1, b + 1, s), u), v); }
        static float Smooth(float a, float b, float v) { float t = Mathf.Clamp01((v - a) / (b - a)); return t * t * (3 - 2 * t); }

        void MakePath()
        {
            const int K = 9; Vector3[] k = new Vector3[K]; float turn = R(0, 6.28f); for (int i = 0; i < K; i++) { float a = turn + i * 2 * Mathf.PI / K, r = C.radius * R(.74f, 1.22f); if (C.fort && i % 3 == 1) r = R(78, 96); k[i] = new Vector3(Mathf.Cos(a) * r, 0, Mathf.Sin(a) * r); }
            int n = Path.Length; for (int i = 0; i < n; i++) { float f = i / (float)n * K; int j = (int)f; float t = f - j; Vector3 a = k[(j + K - 1) % K], b = k[j % K], d = k[(j + 1) % K], e = k[(j + 2) % K]; Path[i] = (b * 2 + (d - a) * t + (a * 2 - b * 5 + d * 4 - e) * (t * t) + (b * 3 - a - d * 3 + e) * (t * t * t)) * .5f; }
            for (int i = 0; i < n; i++) Length += (Path[(i + 1) % n] - Path[i]).magnitude;
        }
        public float PathDistance(float x, float z) { float m = 1e9f; for (int i = 0; i < Path.Length; i += 2) { float dx = Path[i].x - x, dz = Path[i].z - z, d = dx * dx + dz * dz; if (d < m) m = d; } return Mathf.Sqrt(m); }

        void MakeGround()
        {
            for (int j = 0; j < N; j++) for (int i = 0; i < N; i++)
            {
                float x = i * Cell - Half, z = j * Cell - Half, r = Mathf.Sqrt(x * x + z * z); int s = C.seed; float wx = x + Noise(x / 90, z / 90, s) * 70, wz = z + Noise(x / 80, z / 80, s + 1) * 60;
                // long dunes: sharp crests that wander
                float a = 1 - Mathf.Abs(2 * Noise(wx / 210, wz / 95, s + 2) - 1), b = 1 - Mathf.Abs(2 * Noise(wx / 70, wz / 48, s + 3) - 1); float y = C.dunes * (a * a * .85f + b * b * .22f + Noise(x / 160, z / 160, s + 4) * .35f);
                if (C.mesa > 0) { float m = Smooth(.50f, .60f, Noise(wx / 130, wz / 130, s + 5)), m2 = Smooth(.60f, .68f, Noise(wx / 130, wz / 130, s + 5)); float clear = Smooth(16, 40, PathDistance(x, z)); y += C.mesa * (m * .55f + m2 * .45f) * clear; }
                y *= Smooth(26, 88, r); float edge = 1 - Smooth(Half * .84f, Half * .99f, Mathf.Max(Mathf.Abs(x), Mathf.Abs(z)));
                if (C.sea > 0) { float shore = Smooth(-60, 120, x + 90 + (Noise(x / 120, z / 120, s + 7) - .5f) * 240); y = Mathf.Lerp(-7, y + 1.5f, shore * edge); } else y *= edge; h[i, j] = y;
            }
        }
        /// Height of the sand, the same surface that is drawn.
        public float Sand(float x, float z) { float u = Mathf.Clamp((x + Half) / Cell, 0, N - 1.001f), v = Mathf.Clamp((z + Half) / Cell, 0, N - 1.001f); int i = (int)u, j = (int)v; u -= i; v -= j; return Mathf.Lerp(Mathf.Lerp(h[i, j], h[i + 1, j], u), Mathf.Lerp(h[i, j + 1], h[i + 1, j + 1], u), v); }
        /// Lowest place a bird can be: sand, water, or the roof of the fort.
        public float Ground(float x, float z) { float g = Mathf.Max(Sand(x, z), Water); if (C.fort && Mathf.Abs(x) < 25 && Mathf.Abs(z) < 25) g = Mathf.Max(g, Mathf.Abs(x) > 19 && Mathf.Abs(z) > 19 ? 17 : Mathf.Max(Mathf.Abs(x), Mathf.Abs(z)) > 20 ? 10 : 1); return g; }

        void MakeGates()
        {
            int n = Path.Length; float hold = 0; for (int i = 0; i < C.rings; i++)
            {
                float f = (i + 1.35f) / (C.rings + 1f) * n; int a = (int)f % n; Vector3 p = Vector3.Lerp(Path[a], Path[(a + 1) % n], f - (int)f), d = Path[(a + 3) % n] - Path[(a + n - 3) % n]; d.y = 0; d = d.normalized;
                // high, middle, low: the drop from a high ring to a low one is where a dive wins
                float top = Mathf.Max(Ground(p.x, p.z), Mathf.Max(Ground(p.x + d.x * 14, p.z + d.z * 14), Ground(p.x - d.x * 14, p.z - d.z * 14))); float[] step = { 16, 22, 34, 46, 14, 13 }; float y = top + step[i % step.Length] * (.85f + .35f * (float)rnd.NextDouble()); if (i > 0 && y - hold > 26) y = hold + 26; y = Mathf.Clamp(y, top + 11, Ceiling - 12); hold = y; p.y = y;
                Gates.Add(new Gate { p = p, n = d, yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg });
            }
        }
        public Vector3 Start(int lane) { Vector3 a = Path[0], d = Gates[0].p - a; d.y = 0; d = d.normalized; Vector3 side = new Vector3(d.z, 0, -d.x); Vector3 p = a + side * ((lane - 1.5f) * 6); p.y = Mathf.Max(Gates[0].p.y, Ground(p.x, p.z) + 10); return p; }
        public float StartYaw { get { Vector3 d = Gates[0].p - Path[0]; return Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; } }

        void MakeAir() { int n = C.id == "rawda" ? 7 : 5; for (int i = 0; i < n; i++) { Gate g = Gates[(i * C.rings / n + 1) % C.rings]; Vector3 side = new Vector3(g.n.z, 0, -g.n.x); Vector3 p = g.p + g.n * R(24, 44) + side * R(-10, 10); p.y = Ground(p.x, p.z); Air3.Add(p); } }
        /// Speed of rising warm air at a point.
        public float Air(Vector3 p) { foreach (Vector3 a in Air3) { float x = p.x - a.x, z = p.z - a.z, d = x * x + z * z; if (d < 196 && p.y < a.y + 75) return 9.5f * (1 - d / 196 * .5f); } return 0; }

        // ---- what the player sees -----------------------------------------------------------------------------------
        static Mesh ringOn, ringNext, ringOff;
        static Color Band(float f, Color a, Color b) { return (int)(f * 12) % 2 == 0 ? a : b; }
        static Mesh RingMesh(Color a, Color b, float fat) { return new Kit().Torus(RingR, fat, f => Band(f, a, b)).Mesh("Ring"); }
        public void Light(int next) { for (int i = 0; i < Gates.Count; i++) { Gates[i].mesh.sharedMesh = i == next ? ringOn : i > next ? ringNext : ringOff; Gates[i].go.transform.localScale = Vector3.one * (i == next ? 1 : i > next ? .94f : .8f); } }

        Vector3 Normal(float x, float z) { const float e = Cell; return new Vector3(Sand(x - e, z) - Sand(x + e, z), 2 * e, Sand(x, z - e) - Sand(x, z + e)).normalized; }
        Color Paint(float x, float z)
        {
            float y = Sand(x, z), up = Normal(x, z).y, n = Noise(x / 34, z / 34, 91); Color k = Kit.Mix(C.sandLow, C.sandHigh, Mathf.Clamp01(y / Mathf.Max(8, C.dunes) * .85f + n * .28f));
            if (C.mesa > 0) { float rock = Smooth(.93f, .80f, up); Color layer = ((int)(y / 5.5f)) % 2 == 0 ? C.rock : Kit.Mix(C.rock, C.sandHigh, .38f); k = Kit.Mix(k, layer, rock); if (y > C.mesa * .5f && up > .93f) k = Kit.Mix(k, C.rock, .35f); }
            if (C.green > 0) { float g = Smooth(.52f, .66f, Noise(x / 95, z / 95, C.seed + 31)); g = Mathf.Max(g, Smooth(75, 30, Mathf.Sqrt(x * x + z * z))); k = Kit.Mix(k, Kit.Mix(Data.Hex(0x7FA548), Data.Hex(0xA9C060), n), g * .85f); }
            if (C.sea > 0) k = Kit.Mix(Data.Hex(0x9C8464), k, Smooth(-.5f, 2.2f, y)); return k;
        }

        public void Draw(Transform root)
        {
            const int P = 6; int size = (N - 1) / P; for (int b = 0; b < P; b++) for (int a = 0; a < P; a++) { int x0 = a * size, z0 = b * size; new Piece(this, x0, z0, size).Make(root); }
            // the desert goes on under the haze
            Color far = C.sea > 0 ? Data.Hex(0x1F6E86) : Kit.Mix(C.sandLow, C.sandHigh, .4f); new Kit().Sheet(2, 2, (x, z) => new Vector3(x * 8000 - 4000, C.sea > 0 ? 0 : -.35f, z * 8000 - 4000), (x, z) => far).Make("Far", root, null, false);
            if (ringOn == null) { ringOn = RingMesh(Data.Hex(0xFFC928), Data.Hex(0xFFF1B8), .62f); ringNext = RingMesh(Data.Hex(0xF4F0E6), Data.Hex(0xD9583A), .38f); ringOff = RingMesh(Data.Hex(0xB9AFA0), Data.Hex(0xB9AFA0), .2f); }
            foreach (Gate g in Gates) { g.go = Kit.Put(ringNext, "Gate", root, null, false); g.go.transform.localPosition = g.p; g.go.transform.localRotation = Quaternion.Euler(0, g.yaw, 0); g.mesh = g.go.GetComponent<MeshFilter>(); }
            Mesh air = AirMesh(); foreach (Vector3 a in Air3) { GameObject o = Kit.Put(air, "Air", root, Kit.Glow, false); o.transform.localPosition = a; spin.Add(o.transform); }
            Props.Scatter(this, root, rnd); Gate end = Gates[Gates.Count - 1]; Props.Finish(this, end, root);
        }
        class Piece
        {
            readonly World w; readonly int x0, z0, n; public Piece(World w, int x0, int z0, int n) { this.w = w; this.x0 = x0; this.z0 = z0; this.n = n; }
            Vector3 At(int i, int j) { return new Vector3((x0 + i) * Cell - Half, w.h[x0 + i, z0 + j], (z0 + j) * Cell - Half); }
            public void Make(Transform root) { Mesh m = new Kit().Sheet(n + 1, n + 1, At, (i, j) => { Vector3 p = At(i, j); return w.Paint(p.x, p.z); }).Mesh("Ground", p => w.Normal(p.x, p.z)); Kit.Put(m, "Ground", root, null, false); }
        }
        static Mesh AirMesh()
        {
            Kit k = new Kit(); for (int s = 0; s < 3; s++) { const int L = 40; int q = s; k.Sheet(2, L, (x, z) => { float f = z / (L - 1f), a = f * 9 + q * 2.09f, r = 5 + f * 7; return new Vector3(Mathf.Cos(a) * r, f * 70 + x * 2.2f, Mathf.Sin(a) * r); }, (x, z) => { float f = z / (L - 1f); return new Color(1, .96f, .84f, Mathf.Sin(f * Mathf.PI) * .42f); }); } return k.Mesh("Air");
        }
        public void Move(float time) { foreach (Transform t in spin) t.localRotation = Quaternion.Euler(0, -time * 70, 0); if (Gates.Count > 0) foreach (Gate g in Gates) if (g.mesh.sharedMesh == ringOn) g.go.transform.localRotation = Quaternion.Euler(0, g.yaw, 0) * Quaternion.Euler(0, 0, time * 40); }
    }
}
