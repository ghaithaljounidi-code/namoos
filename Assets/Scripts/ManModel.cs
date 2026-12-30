using System.Collections.Generic;
using UnityEngine;

namespace Namoos
{
    /// A man in thobe, ghutra and agal with a bending body. One arm can carry the falcon.
    public class ManModel : MonoBehaviour
    {
        const int Body = 0, Head = 1, ArmR = 2, ForeR = 3, ArmL = 4, ForeL = 5, LegR = 6, ShinR = 7, LegL = 8, ShinL = 9;
        readonly Transform[] bone = new Transform[10]; Vector3[] J; float step, lift; public Transform Glove; public bool carry;
        /// Faces: 0 young, 1 Nashmi with his moustache, 2 old man with a white beard.
        public const int Nashmi = 1; static readonly int[] Up = { -1, 0, 0, 2, 0, 4, 0, 6, 0, 8 }; static Vector3[][] joints;
        static Color H(int h) { return Data.Hex(h); }
        /// robe colours: white, cream, brown, grey. cloth: 0 white ghutra, 1 red shemagh, 2 black, 3 desert. wrap: Data.Wraps.
        public static ManModel Make(Transform parent, int robe, int cloth, float size = 1.15f, int wrap = 0, bool agal = true, int face = -1, bool glove = false) { GameObject g = new GameObject("Walker"); g.transform.SetParent(parent, false); g.transform.localScale = Vector3.one * size; ManModel m = g.AddComponent<ManModel>(); m.Build(robe % 4, cloth % 4, wrap, agal, face < 0 ? (robe + cloth) % 3 : face % 3, glove); return m; }
        static Vector3[] Joints(int face)
        {
            if (joints == null) { joints = new Vector3[3][]; string[] l = Resources.Load<TextAsset>("Models/man_joints").text.Trim().Split('\n'); for (int f = 0; f < 3; f++) { string[] w = l[f].Trim().Split(' '); joints[f] = new Vector3[w.Length / 3]; for (int i = 0; i < joints[f].Length; i++) joints[f][i] = new Vector3(N(w[i * 3]), N(w[i * 3 + 1]), N(w[i * 3 + 2])); } }
            return joints[face];
        }
        static float N(string s) { return float.Parse(s, System.Globalization.CultureInfo.InvariantCulture); }
        void Build(int robe, int cloth, int wrap, bool agal, int f, bool glove)
        {
            J = Joints(f); for (int i = 0; i < 10; i++) { bone[i] = new GameObject("Bone" + i).transform; bone[i].SetParent(i == 0 ? transform : bone[Up[i]], false); bone[i].localPosition = i == 0 ? J[0] : J[i] - J[Up[i]]; }
            Color thobe = new[] { H(0xF6F3EB), H(0xDCC9A6), H(0x6E4F37), H(0x858A91) }[robe]; Paint white = new Paint(Color.white);
            // skin, hair, thobe, ghutra, agal, sole, strap, glove, button, cap
            Paint[] paint = { new Paint(Color.white, .34f), new Paint(Color.white, .12f), new Paint(thobe), white, new Paint(H(0x141210), .15f), new Paint(H(0x2A1A10)), new Paint(H(0x4A2C18), .3f), new Paint(H(0x6B4022), .35f), new Paint(H(0xDDD8CC), .5f), white }; int[] set = { 0, 1, 3, 2, 3, 3, 3, 3, 3, 3 };
            bool cord = agal && wrap != 3; string look = f + "" + wrap; List<string> near = new List<string> { "skin" + f, "eyes" + f, "hair" + f, "shoe" + f, "robe" + f, "button" + f, "cloth" + look, "fringe" + look }, far = new List<string> { "skin" + f + "_far", "hair" + f + "_far", "shoe" + f + "_far", "robe" + f + "_far", "cloth" + look + "_far" }; if (cord) { near.Add("agal" + f); far.Add("agal" + f); } if (glove) { near.Add("glove" + f); far.Add("glove" + f); }
            string key = "man:" + look + robe + (cord ? "a" : "") + (glove ? "g" : ""); Material[] mats = { Real.Mat("Solid", "face" + f, false, 1), Real.Mat("Cut", "face" + f), Real.Mat("Solid", "cloth" + cloth, true, .35f), Kit.Solid };
            Renderer a = Skin("Near", Real.Build(key, "man", near, paint, set, 4, Ten(J)), mats), b = Skin("Far", Real.Build(key + "_far", "man", far, paint, set, 4, Ten(J)), mats); LODGroup g = gameObject.AddComponent<LODGroup>(); g.SetLODs(new[] { new LOD(.16f, new[] { a }), new LOD(.006f, new[] { b }) }); g.localReferencePoint = new Vector3(0, .95f, 0); g.size = 1.9f;
            Glove = new GameObject("Glove").transform; Glove.SetParent(bone[Body], false); Glove.localPosition = new Vector3(.262f, 1.345f, .445f); Walk(0, 0);
        }
        static Vector3[] Ten(Vector3[] j) { Vector3[] r = new Vector3[10]; System.Array.Copy(j, r, 10); return r; }
        Renderer Skin(string n, Mesh m, Material[] mats) { GameObject g = new GameObject(n); g.transform.SetParent(transform, false); SkinnedMeshRenderer s = g.AddComponent<SkinnedMeshRenderer>(); s.bones = bone; s.rootBone = bone[Body]; s.sharedMesh = m; s.sharedMaterials = mats; s.localBounds = new Bounds(new Vector3(0, .95f, .1f), new Vector3(1.7f, 2.2f, 1.7f)); return s; }

        static Quaternion Aim(Vector3 rest, Vector3 to) { return Quaternion.FromToRotation(rest, to); }
        /// Turns an arm so that its two halves point along two directions of the body.
        void Arm(int i, int hand, Vector3 upper, Vector3 fore, float k) { Vector3 e = hand == 0 ? J[10] : new Vector3(-J[10].x, J[10].y, J[10].z); Quaternion a = Aim(J[i + 1] - J[i], upper), b = Aim(e - J[i + 1], fore); bone[i].localRotation = Quaternion.Slerp(bone[i].localRotation, a, k); bone[i + 1].localRotation = Quaternion.Slerp(bone[i + 1].localRotation, Quaternion.Inverse(a) * b, k); }
        /// speed in metres a second.
        public void Walk(float speed, float dt)
        {
            step += dt * (3 + speed * 1.55f); float k = Mathf.Clamp01(speed / 3.2f), run = Mathf.Clamp01((speed - 3.2f) / 4), s = Mathf.Sin(step), breath = Mathf.Sin(Time.time * 1.8f) * (1 - k); lift = Mathf.Lerp(lift, carry ? 1 : 0, dt <= 0 ? 1 : 1 - Mathf.Exp(-dt * 8));
            for (int i = 0; i < 2; i++)
            {
                float q = i == 0 ? s : -s, m = i == 0 ? 1 : -1, phase = step + (i == 0 ? 0 : Mathf.PI), swing = q * k * (20 + run * 22); Vector3 down = new Vector3(m * .20f, -1, .03f).normalized; Vector3 u = Quaternion.Euler(swing, 0, m * breath) * down, f = Quaternion.Euler(swing - 14 - run * 62 - k * 10, 0, 0) * new Vector3(m * .10f, -1, .04f).normalized; Arm(i == 0 ? ArmR : ArmL, i, u, f, 1);
                if (i == 0 && lift > .001f) Arm(ArmR, 0, new Vector3(.26f, -.86f, .42f).normalized, new Vector3(-.02f, .16f, 1).normalized, lift);
                int leg = i == 0 ? LegR : LegL; float knee = Mathf.Max(0, Mathf.Cos(phase)) * k * (38 + run * 42); bone[leg].localRotation = Quaternion.Euler(-q * k * (22 + run * 14) - knee * .35f, 0, 0) * Quaternion.Euler(0, 0, m * -3 * k); bone[leg + 1].localRotation = Quaternion.Euler(knee, 0, 0);
            }
            float bob = Mathf.Abs(Mathf.Cos(step)) * .032f * k - .02f * k + breath * .003f; bone[Body].localPosition = new Vector3(0, bob, 0); bone[Body].localRotation = Quaternion.Euler(run * 9, s * 4 * k, 0); bone[Head].localRotation = Quaternion.Euler(-run * 6, (k < .1f ? Mathf.Sin(Time.time * .5f) * 16 : 0) - s * 4 * k, 0);
        }
    }
}
