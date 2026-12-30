using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Namoos
{
    /// How one role of a model looks: colour, shine (0 to 1), metal (0 or 1).
    public struct Paint { public Color c; public float shine, metal; public Paint(Color c, float shine = 0, float metal = 0) { this.c = c; this.shine = shine; this.metal = metal; } }

    /// Reads the sculpted models (Resources/Models, made by tools/models) and paints them.
    public static class Real
    {
        public class Part { public string name; public Vector3[] p, n; public Vector2[] uv; public byte[] role, shade, bone; public int[] t; }
        static readonly Dictionary<string, Dictionary<string, Part>> files = new Dictionary<string, Dictionary<string, Part>>(); static readonly Dictionary<string, Mesh> made = new Dictionary<string, Mesh>(); static readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();
        public static void Reset() { files.Clear(); made.Clear(); mats.Clear(); }

        public static Dictionary<string, Part> File(string name)
        {
            Dictionary<string, Part> d; if (files.TryGetValue(name, out d)) return d; d = new Dictionary<string, Part>(); files[name] = d; TextAsset a = Resources.Load<TextAsset>("Models/" + name); if (a == null) { Debug.LogError("Namoos: model file is missing: " + name); return d; }
            byte[] b = a.bytes; int o = 4, count = BitConverter.ToInt32(b, o); o += 4;
            for (int k = 0; k < count; k++)
            {
                int l = b[o++]; Part q = new Part { name = Encoding.ASCII.GetString(b, o, l) }; o += l; int nv = BitConverter.ToInt32(b, o), nt = BitConverter.ToInt32(b, o + 4), flag = b[o + 8]; o += 9;
                float[] f = new float[nv * 3]; Buffer.BlockCopy(b, o, f, 0, nv * 12); o += nv * 12; q.p = new Vector3[nv]; for (int i = 0; i < nv; i++) q.p[i] = new Vector3(f[i * 3], f[i * 3 + 1], f[i * 3 + 2]);
                q.n = new Vector3[nv]; for (int i = 0; i < nv; i++) q.n[i] = new Vector3((sbyte)b[o + i * 3], (sbyte)b[o + i * 3 + 1], (sbyte)b[o + i * 3 + 2]).normalized; o += nv * 3;
                f = new float[nv * 2]; Buffer.BlockCopy(b, o, f, 0, nv * 8); o += nv * 8; q.uv = new Vector2[nv]; for (int i = 0; i < nv; i++) q.uv[i] = new Vector2(f[i * 2], f[i * 2 + 1]);
                q.role = Cut(b, ref o, nv); q.shade = Cut(b, ref o, nv); if ((flag & 1) != 0) q.bone = Cut(b, ref o, nv * 3); q.t = new int[nt * 3]; Buffer.BlockCopy(b, o, q.t, 0, nt * 12); o += nt * 12; d[q.name] = q;
            }
            return d;
        }
        static byte[] Cut(byte[] b, ref int o, int n) { byte[] r = new byte[n]; Buffer.BlockCopy(b, o, r, 0, n); o += n; return r; }

        /// One mesh from many parts. set: the material number of each role. joints: for a body that bends. Same key, same mesh.
        public static Mesh Build(string key, string file, IEnumerable<string> parts, Paint[] paint, int[] set, int sets, Vector3[] joints = null, bool mirror = false)
        {
            Mesh m; if (made.TryGetValue(key, out m) && m != null) return m; Dictionary<string, Part> d = File(file); List<Vector3> P = new List<Vector3>(), N = new List<Vector3>(); List<Vector2> U = new List<Vector2>(), M = new List<Vector2>(); List<Color> C = new List<Color>(); List<BoneWeight> W = new List<BoneWeight>(); List<int>[] T = new List<int>[sets]; for (int i = 0; i < sets; i++) T[i] = new List<int>();
            foreach (string name in parts)
            {
                Part q; if (!d.TryGetValue(name, out q)) continue; int s = P.Count; for (int i = 0; i < q.p.Length; i++)
                {
                    Vector3 p = q.p[i], n = q.n[i]; if (mirror) { p.x = -p.x; n.x = -n.x; } P.Add(p); N.Add(n); U.Add(q.uv[i]); Paint k = paint[q.role[i]]; float a = q.shade[i] / 255f; a = a * (.35f + .65f * a); Color c = k.c.linear; C.Add(new Color(c.r * a, c.g * a, c.b * a, 1 - k.shine)); M.Add(new Vector2(k.metal, 0));
                    if (joints != null) { float w = q.bone == null ? 0 : q.bone[i * 3 + 2] / 255f; W.Add(new BoneWeight { boneIndex0 = q.bone == null ? 0 : q.bone[i * 3], boneIndex1 = q.bone == null ? 0 : q.bone[i * 3 + 1], weight0 = 1 - w, weight1 = w }); }
                }
                for (int i = 0; i < q.t.Length; i += 3) { List<int> t = T[set == null ? 0 : set[q.role[q.t[i]]]]; t.Add(s + q.t[i]); t.Add(s + q.t[i + (mirror ? 2 : 1)]); t.Add(s + q.t[i + (mirror ? 1 : 2)]); }
            }
            m = new Mesh { name = key, hideFlags = HideFlags.DontUnloadUnusedAsset }; if (P.Count > 65000) m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32; m.SetVertices(P); m.SetNormals(N); m.SetColors(C); m.SetUVs(0, U); m.SetUVs(1, M); m.subMeshCount = sets; for (int i = 0; i < sets; i++) m.SetTriangles(T[i], i);
            if (joints != null) { m.boneWeights = W.ToArray(); Matrix4x4[] b = new Matrix4x4[joints.Length]; for (int i = 0; i < b.Length; i++) b[i] = Matrix4x4.Translate(joints[i] * -1); m.bindposes = b; } m.RecalculateBounds(); made[key] = m; return m;
        }
        /// Copy of a ready material with a picture. kind: Solid, Cut (holes in the picture), Sand, Cloth.
        public static Material Mat(string kind, string picture, bool mirror = false, float skin = 0)
        {
            string k = kind + "/" + picture + "/" + skin; Material m; if (mats.TryGetValue(k, out m) && m != null) return m; m = new Material(Resources.Load<Material>("Mats/" + kind)) { hideFlags = HideFlags.DontUnloadUnusedAsset }; if (picture != null) { Texture2D t = Resources.Load<Texture2D>("Art/" + picture); if (t != null) { t.wrapMode = mirror ? TextureWrapMode.Mirror : TextureWrapMode.Repeat; t.anisoLevel = 4; m.SetTexture("_BaseMap", t); } } m.SetFloat("_Skin", skin); mats[k] = m; return m;
        }
        static Paint[] tent; static Color H(int h) { return Data.Hex(h); }
        /// Tent with rugs and coffee pots, or the ring of stones with logs. One mesh, one material.
        public static Mesh Camp(string part) { if (tent == null) tent = new[] { new Paint(H(0x201A16)), new Paint(H(0x2C241E)), new Paint(H(0x96201B)), new Paint(H(0xE6DCC4)), new Paint(H(0xC9681F)), new Paint(H(0x5F3F24)), new Paint(H(0xA08A5C)), new Paint(H(0xD0A03A), .72f, 1), new Paint(H(0x9A9A9A), .6f, 1), new Paint(H(0x74695E)), new Paint(H(0x48602C)), new Paint(new Color(1, .30f, .05f)) }; return Build("camp:" + part, "tent", new[] { part }, tent, null, 1); }
    }
}
