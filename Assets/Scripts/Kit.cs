using System;
using System.Collections.Generic;
using UnityEngine;

namespace Namoos
{
    /// Builds every model of the game from code. Colours sit on the vertices, so all solid things share one material.
    public class Kit
    {
        readonly List<Vector3> v = new List<Vector3>(); readonly List<Color> c = new List<Color>(); readonly List<int> t = new List<int>();
        /// Place and turn of what is added next.
        public Vector3 O = Vector3.zero; public Quaternion Q = Quaternion.identity; public float S = 1;
        public static readonly Quaternion Up = Quaternion.Euler(-90, 0, 0);
        public Kit At(float x, float y, float z) { O = new Vector3(x, y, z); return this; }
        public Kit Turn(Quaternion q) { Q = q; return this; }
        public int Count { get { return v.Count; } }

        int Add(Vector3 p, Color k) { v.Add(O + Q * (p * S)); c.Add(k.linear); return v.Count - 1; }
        /// Triangle that looks away from a point inside the shape.
        void Out(int a, int b, int d, Vector3 inside) { Vector3 n = Vector3.Cross(v[b] - v[a], v[d] - v[a]); bool ok = Vector3.Dot(n, v[a] + v[b] + v[d] - inside * 3) >= 0; t.Add(a); t.Add(ok ? b : d); t.Add(ok ? d : b); }

        public struct Ring { public float z, y, rx, ry; public Ring(float z, float y, float rx, float ry) { this.z = z; this.y = y; this.rx = rx; this.ry = ry; } }
        /// Soft tube along z. The colour function gets the angle (90 is the top) and the part of the length.
        public Kit Loft(int seg, Func<float, float, Color> col, params Ring[] r)
        {
            int start = v.Count; for (int i = 0; i < r.Length; i++) for (int k = 0; k < seg; k++) { float a = k * 360f / seg; Add(new Vector3(Mathf.Cos(a * Mathf.Deg2Rad) * r[i].rx, r[i].y + Mathf.Sin(a * Mathf.Deg2Rad) * r[i].ry, r[i].z), col(a, i / (float)(r.Length - 1))); }
            for (int i = 0; i + 1 < r.Length; i++) { Vector3 mid = O + Q * (new Vector3(0, (r[i].y + r[i + 1].y) / 2, (r[i].z + r[i + 1].z) / 2) * S); for (int k = 0; k < seg; k++) { int a = start + i * seg + k, b = start + i * seg + (k + 1) % seg; Out(a, b, a + seg, mid); Out(b, b + seg, a + seg, mid); } }
            for (int e = 0; e < 2; e++) { int i = e == 0 ? 0 : r.Length - 1, j = e == 0 ? 1 : r.Length - 2; int m = Add(new Vector3(0, r[i].y, r[i].z), col(90, e)); Vector3 mid = O + Q * (new Vector3(0, r[j].y, r[j].z) * S); for (int k = 0; k < seg; k++) Out(m, start + i * seg + k, start + i * seg + (k + 1) % seg, mid); }
            return this;
        }
        public Kit Loft(int seg, Color k, params Ring[] r) { return Loft(seg, (a, f) => k, r); }
        public Kit Ball(float rx, float ry, float rz, Color k, int seg = 10)
        {
            int n = Mathf.Max(4, seg / 2 + 1); Ring[] r = new Ring[n + 1]; for (int i = 0; i <= n; i++) { float a = Mathf.PI * Mathf.Clamp(i / (float)n, .04f, .96f); r[i] = new Ring(-Mathf.Cos(a) * rz, 0, Mathf.Sin(a) * rx, Mathf.Sin(a) * ry); } return Loft(seg, k, r);
        }
        /// Upright round post.
        public Kit Post(float r0, float r1, float h, Color k, int seg = 8) { Quaternion q = Q; Q = q * Up; Loft(seg, k, new Ring(0, 0, r0, r0), new Ring(h, 0, r1, r1)); Q = q; return this; }
        /// Box with flat faces, standing on its base.
        public Kit Box(float w, float h, float d, Color k, float top = 1)
        {
            Vector3 mid = O + Q * (new Vector3(0, h / 2, 0) * S); Vector3[] p = new Vector3[8]; for (int i = 0; i < 8; i++) { bool u = (i & 2) != 0; float s = u ? top : 1; p[i] = new Vector3(((i & 1) != 0 ? w : -w) / 2 * s, u ? h : 0, ((i & 4) != 0 ? d : -d) / 2 * s); }
            int[] f = { 0, 1, 3, 2, 4, 5, 7, 6, 0, 1, 5, 4, 2, 3, 7, 6, 0, 2, 6, 4, 1, 3, 7, 5 }; for (int i = 0; i < 24; i += 4) { int a = Add(p[f[i]], k); Add(p[f[i + 1]], k); Add(p[f[i + 2]], k); Add(p[f[i + 3]], k); Out(a, a + 1, a + 2, mid); Out(a, a + 2, a + 3, mid); } return this;
        }
        /// Side outline (z, y) pulled across x, with flat faces. Each point has its own half width, so roofs can be narrower than doors.
        public Kit Hull(Color k, params float[] zyw)
        {
            int n = zyw.Length / 3; Vector3 mid = Vector3.zero; Vector3[] l = new Vector3[n], r = new Vector3[n]; for (int i = 0; i < n; i++) { l[i] = new Vector3(-zyw[i * 3 + 2], zyw[i * 3 + 1], zyw[i * 3]); r[i] = new Vector3(zyw[i * 3 + 2], l[i].y, l[i].z); mid += new Vector3(0, l[i].y, l[i].z) / n; } Vector3 q = O + Q * (mid * S);
            for (int i = 0; i < n; i++) { int j = (i + 1) % n, a = Add(l[i], k); Add(r[i], k); Add(r[j], k); Add(l[j], k); Out(a, a + 1, a + 2, q); Out(a, a + 2, a + 3, q); } foreach (Vector3[] s in new[] { l, r }) { Vector3 c = Vector3.zero; foreach (Vector3 p in s) c += p / n; int m = Add(c, k); foreach (Vector3 p in s) Add(p, k); for (int i = 0; i < n; i++) Out(m, m + 1 + i, m + 1 + (i + 1) % n, q); } return this;
        }
        /// Feather or leaf: a thin pointed oval with two faces. "dir" is its length, "side" its width.
        public Kit Leaf(Vector3 root, Vector3 dir, Vector3 side, float len, float wide, Func<float, bool, Color> col, float bend = 0)
        {
            float[] at = { 0, .18f, .42f, .66f, .86f, .97f }, w = { .30f, .78f, 1, .98f, .74f, .30f }; Vector3 up = Vector3.Cross(dir, side).normalized; if (up.y < 0) up = up * -1;
            for (int face = 0; face < 2; face++)
            {
                int start = v.Count; for (int i = 0; i < at.Length; i++) { Vector3 m = root + dir * (len * at[i]) + up * (-bend * at[i] * at[i] * len + (face == 0 ? .004f : -.004f)); Color k = col(at[i], face == 0); Add(m + side * (wide * w[i] / 2), k); Add(m - side * (wide * w[i] / 2), k); }
                Vector3 inside = O + Q * ((root + dir * (len * .5f) + up * (face == 0 ? -50 : 50)) * S); for (int i = 0; i + 1 < at.Length; i++) { int a = start + i * 2; Out(a, a + 1, a + 2, inside); Out(a + 1, a + 3, a + 2, inside); }
            }
            return this;
        }
        /// Ring standing up, its hole looks along z.
        public Kit Torus(float R, float r, Func<float, Color> col, int seg = 36, int tube = 8)
        {
            int start = v.Count; for (int i = 0; i < seg; i++) for (int k = 0; k < tube; k++) { float a = i * 2 * Mathf.PI / seg, b = k * 2 * Mathf.PI / tube, q = R + Mathf.Cos(b) * r; Add(new Vector3(Mathf.Cos(a) * q, Mathf.Sin(a) * q, Mathf.Sin(b) * r), col(i / (float)seg)); }
            for (int i = 0; i < seg; i++) { float a = (i + .5f) * 2 * Mathf.PI / seg; Vector3 mid = O + Q * (new Vector3(Mathf.Cos(a) * R, Mathf.Sin(a) * R, 0) * S); for (int k = 0; k < tube; k++) { int A = start + i * tube + k, B = start + (i + 1) % seg * tube + k, C = start + i * tube + (k + 1) % tube, D = start + (i + 1) % seg * tube + (k + 1) % tube; Out(A, B, C, mid); Out(B, D, C, mid); } }
            return this;
        }
        /// Rock: a rough ball with flat faces.
        public Kit Rock(float rx, float ry, float rz, Color low, Color high, System.Random rnd)
        {
            const int s = 8, n = 4; Vector3[,] g = new Vector3[n + 1, s]; for (int i = 0; i <= n; i++) for (int k = 0; k < s; k++) { float a = Mathf.PI / 2 * i / n, b = (k + (i & 1) * .5f) * 2 * Mathf.PI / s, q = .8f + (float)rnd.NextDouble() * .38f; g[i, k] = new Vector3(Mathf.Cos(b) * Mathf.Cos(a) * rx * q, Mathf.Sin(a) * ry * (.86f + q * .14f) - (i == 0 ? ry * .15f : 0), Mathf.Sin(b) * Mathf.Cos(a) * rz * q); }
            Vector3 mid = O; for (int i = 0; i < n; i++) for (int k = 0; k < s; k++) { int j = (k + 1) % s; Flat(g[i, k], g[i, j], g[i + 1, k], mid, low, high, ry); if (i < n - 1) Flat(g[i, j], g[i + 1, j], g[i + 1, k], mid, low, high, ry); } return this;
        }
        void Flat(Vector3 a, Vector3 b, Vector3 d, Vector3 mid, Color low, Color high, float h) { Color k = Color.Lerp(low, high, Mathf.Clamp01((a.y + b.y + d.y) / 3 / h)); int i = Add(a, k); Add(b, k); Add(d, k); Out(i, i + 1, i + 2, mid); }
        /// Rows of points that already lie in order: the ground.
        public Kit Sheet(int nx, int nz, Func<int, int, Vector3> pos, Func<int, int, Color> col)
        {
            int s = v.Count; for (int z = 0; z < nz; z++) for (int x = 0; x < nx; x++) Add(pos(x, z), col(x, z)); for (int z = 0; z + 1 < nz; z++) for (int x = 0; x + 1 < nx; x++) { int a = s + z * nx + x, b = a + 1, d = a + nx, e = d + 1; if (((x + z) & 1) == 0) { t.Add(a); t.Add(d); t.Add(e); t.Add(a); t.Add(e); t.Add(b); } else { t.Add(a); t.Add(d); t.Add(b); t.Add(b); t.Add(d); t.Add(e); } } return this;
        }
        /// normals: given for the ground, so that its pieces meet without a line.
        public Mesh Mesh(string name, Func<Vector3, Vector3> normals = null)
        {
            Vector3[] n = new Vector3[v.Count]; if (normals != null) for (int i = 0; i < n.Length; i++) n[i] = normals(v[i]); else { for (int i = 0; i < t.Count; i += 3) { Vector3 q = Vector3.Cross(v[t[i + 1]] - v[t[i]], v[t[i + 2]] - v[t[i]]); n[t[i]] += q; n[t[i + 1]] += q; n[t[i + 2]] += q; } for (int i = 0; i < n.Length; i++) n[i] = n[i].normalized; }
            Mesh m = new Mesh { name = name }; if (v.Count > 65000) m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32; m.SetVertices(v); m.SetNormals(new List<Vector3>(n)); m.SetColors(c); m.SetTriangles(t, 0); m.RecalculateBounds(); return m;
        }
        public GameObject Make(string name, Transform parent, Material mat = null, bool shadow = true) { return Put(Mesh(name), name, parent, mat, shadow); }

        // ---- shared things -------------------------------------------------------------------------------------------
        static Material solid, ground, wall, glow; public static void Reset() { solid = ground = wall = glow = null; }
        /// Solid material, the sand, and the see-through one for wind, trails and shadows. Made by the menu Namoos > 1.
        public static Material Solid { get { if (solid == null) solid = Resources.Load<Material>("Mats/Solid"); return solid; } }
        public static Material Wall { get { if (wall == null) wall = Resources.Load<Material>("Mats/Wall"); return wall; } }
        public static Material Ground { get { if (ground == null) ground = Resources.Load<Material>("Mats/Sand"); return ground; } }
        public static Material Glow { get { if (glow == null) glow = Resources.Load<Material>("Mats/Glow"); return glow; } }
        /// Shows a light copy when the thing is smaller than this share of the screen height.
        public static void Far(MeshRenderer near, Mesh light, float share) { MeshRenderer f = Put(light, "Far", near.transform).GetComponent<MeshRenderer>(); f.sharedMaterials = near.sharedMaterials; LODGroup l = near.gameObject.AddComponent<LODGroup>(); l.SetLODs(new[] { new LOD(share, new Renderer[] { near }), new LOD(.004f, new Renderer[] { f }) }); l.RecalculateBounds(); }
        public static GameObject Put(Mesh m, string name, Transform parent, Material mat = null, bool shadow = true)
        {
            GameObject g = new GameObject(name); g.transform.SetParent(parent, false); g.AddComponent<MeshFilter>().sharedMesh = m; MeshRenderer r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = mat == null ? Solid : mat; r.shadowCastingMode = shadow ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off; return g;
        }
        public static Color Mix(Color a, Color b, float f) { return Color.Lerp(a, b, f); }
    }
}
