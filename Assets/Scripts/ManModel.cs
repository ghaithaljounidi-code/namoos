using System;
using UnityEngine;

namespace Namoos
{
    /// A man in thobe, ghutra and agal, with moving arms and feet. One arm can carry the falcon.
    public class ManModel : MonoBehaviour
    {
        Transform body, head; readonly Transform[] arm = new Transform[2], foot = new Transform[2]; float step, lift; public Transform Glove; public bool carry;
        static Color H(int h) { return Data.Hex(h); }
        /// robe colours: white, cream, brown, grey. cloth: 0 white ghutra, 1 red shemagh.
        public static ManModel Make(Transform parent, int robe, int cloth, float size = 1.15f, int wrap = 0, bool agal = true) { GameObject g = new GameObject("Walker"); g.transform.SetParent(parent, false); g.transform.localScale = Vector3.one * size; ManModel m = g.AddComponent<ManModel>(); m.Build(robe, cloth, wrap, agal); return m; }
        void Build(int rc, int cc, int wrap, bool agal)
        {
            Color robe = new[] { H(0xFBF8F0), H(0xEBDDC0), H(0x7B5B40), H(0x8E9299) }[rc % 4], fold = Kit.Mix(robe, Color.black, .10f), skin = new[] { H(0xC58A5C), H(0xA9714A), H(0xD29C6E) }[(rc + cc) % 3], black = H(0x1B1714), white = cc == 3 ? H(0xD9B98A) : cc == 1 ? H(0xF6ECE6) : Color.white, check = cc == 1 ? H(0xC8372D) : cc == 2 ? H(0x2A2628) : cc == 3 ? H(0xB98F5C) : H(0xEFEBE2);
            Kit b = new Kit(); b.Turn(Kit.Up).Loft(20, (a, t) => (int)(a / 18.01f) % 4 == 0 ? fold : robe, new Kit.Ring(.10f, 0, .31f, .27f), new Kit.Ring(.50f, 0, .27f, .23f), new Kit.Ring(.92f, 0, .255f, .20f), new Kit.Ring(1.22f, 0, .285f, .195f), new Kit.Ring(1.38f, 0, .235f, .165f), new Kit.Ring(1.46f, 0, .10f, .09f)); b.Turn(Quaternion.identity); b.At(0, 1.42f, .02f).Post(.085f, .075f, .12f, skin, 10); for (int i = 0; i < 3; i++) b.At(0, 1.12f + i * .09f, .196f - (i == 2 ? .012f : 0)).Ball(.014f, .014f, .010f, H(0xCDB98A), 6); body = b.Make("Body", transform).transform;
            Kit h = new Kit(); h.Ball(.150f, .185f, .160f, skin, 18); h.At(0, -.035f, .160f).Ball(.028f, .042f, .036f, skin, 8);
            for (int s = -1; s <= 1; s += 2) { h.At(s * .058f, .020f, .140f).Ball(.030f, .024f, .016f, Color.white, 10); h.At(s * .056f, .020f, .152f).Ball(.015f, .018f, .010f, black, 8); h.At(s * .060f, .066f, .146f).Turn(Quaternion.Euler(0, s * 18, s * 2)).Ball(.040f, .011f, .013f, black, 8); h.Turn(Quaternion.identity); }
            h.At(0, -.120f, .080f).Ball(.110f, .072f, .088f, black, 14); h.At(0, -.078f, .158f).Ball(.056f, .014f, .016f, black, 8); h.At(0, -.105f, .166f).Ball(.032f, .010f, .010f, H(0x8E4A3C), 7);
            // ghutra: a cap that comes down to the brow, two front falls and the back
            Func<float, float, Color> weave = (a, t) => ((int)(a / 15.01f) + (int)(t * 7.9f)) % 2 == 0 ? white : check; h.At(0, .015f, -.022f).Turn(Kit.Up).Loft(24, weave, new Kit.Ring(.085f, .0f, .176f, .184f), new Kit.Ring(.130f, 0, .184f, .190f), new Kit.Ring(.175f, 0, .172f, .178f), new Kit.Ring(.212f, 0, .120f, .126f), new Kit.Ring(.228f, 0, .040f, .042f)); h.Turn(Quaternion.identity);
            Func<float, bool, Color> hang = (t, u) => (int)(t * 11) % 2 == 0 ? white : check;
            Action<float> front = q => { h.At(q * .165f, .120f, -.02f).Leaf(Vector3.zero, new Vector3(q * .10f, -1, .10f).normalized, new Vector3(q * .05f, .03f, 1), .66f, .27f, hang, .03f); }; Action<float> behind = q => { h.At(q * .130f, .120f, -.12f).Leaf(Vector3.zero, new Vector3(q * .12f, -1, -.16f).normalized, new Vector3(1, 0, q * -.6f).normalized, .70f, .30f, hang, .03f); };
            if (wrap != 3) { behind(1); behind(-1); h.At(0, .130f, -.175f).Leaf(Vector3.zero, new Vector3(0, -1, -.14f).normalized, new Vector3(1, 0, 0), .74f, .40f, hang, .02f); }
            if (wrap == 0) { front(1); front(-1); }
            // nasfa: one end goes over the crown and falls on the other side
            else if (wrap == 1) { front(-1); h.At(.19f, .10f, -.01f).Leaf(Vector3.zero, new Vector3(-.42f, 1, -.05f).normalized, new Vector3(0, .1f, 1), .22f, .22f, hang, .1f); h.At(.13f, .245f, -.02f).Leaf(Vector3.zero, new Vector3(-1, .02f, -.05f).normalized, new Vector3(0, 0, 1), .36f, .25f, hang, .10f); h.At(-.19f, .215f, -.02f).Leaf(Vector3.zero, new Vector3(-.22f, -1, .06f).normalized, new Vector3(0, .05f, 1), .52f, .25f, hang, .05f); }
            // both ends folded up on the head
            else if (wrap == 2) for (int q = -1; q <= 1; q += 2) { h.At(q * .185f, .02f, -.02f).Leaf(Vector3.zero, new Vector3(q * .10f, 1, -.04f).normalized, new Vector3(0, .05f, 1), .30f, .26f, hang, -.1f); h.At(q * .17f, .235f, -.03f).Leaf(Vector3.zero, new Vector3(-q, .16f, -.12f).normalized, new Vector3(0, .08f, 1), .34f, .27f, hang, .22f); }
            // wound around the head, no cord
            else if (wrap == 3) { for (int q = 0; q < 5; q++) { int z = q; h.At(0, .085f + q * .034f, -.024f).Turn(Quaternion.Euler(-90 + (q % 2 * 2 - 1) * 11, 0, (q % 3 - 1) * 9)).Torus(.170f - q * .012f, .042f, f => (int)(f * 30 + z) % 3 == 0 ? check : white, 30, 8); } h.Turn(Quaternion.identity).At(.06f, .06f, -.19f).Leaf(Vector3.zero, new Vector3(.12f, -1, -.18f).normalized, new Vector3(1, 0, .1f), .46f, .17f, hang, .02f); }
            // the face covered against dust, eyes free
            else { h.At(0, -.085f, .012f).Turn(Quaternion.identity).Loft(20, (a, t) => (int)(a / 18.01f) % 2 == 0 ? white : check, new Kit.Ring(-.17f, 0, .10f, .09f), new Kit.Ring(-.08f, 0, .178f, .120f), new Kit.Ring(.05f, 0, .182f, .118f), new Kit.Ring(.14f, .004f, .130f, .098f), new Kit.Ring(.195f, .008f, .055f, .060f)); h.At(0, -.215f, 0).Turn(Kit.Up).Torus(.135f, .060f, f => (int)(f * 24) % 2 == 0 ? white : check, 24, 8); h.Turn(Quaternion.identity); front(1); }
            if (agal && wrap != 3) for (int i = 0; i < 2; i++) h.At(0, (wrap == 1 || wrap == 2 ? .152f : .148f) + i * .036f, -.022f).Turn(Kit.Up).Torus((wrap == 0 ? .186f : .196f) - i * .006f, .019f, f => black, 24, 8); head = h.Make("Head", transform).transform; head.localPosition = new Vector3(0, 1.66f, 0);
            for (int i = 0; i < 2; i++) { float s = i == 0 ? 1 : -1; Kit a = new Kit(); a.Turn(Quaternion.Euler(90, 0, 0)).Loft(12, robe, new Kit.Ring(-.04f, 0, .075f, .075f), new Kit.Ring(.06f, 0, .095f, .090f), new Kit.Ring(.30f, 0, .080f, .080f), new Kit.Ring(.55f, 0, .100f, .100f)); a.Turn(Quaternion.identity).At(0, -.60f, .01f).Ball(.050f, .080f, .055f, skin, 10); if (i == 0) { a.At(0, -.50f, 0).Turn(Quaternion.Euler(90, 0, 0)).Loft(10, H(0x7A4A22), new Kit.Ring(-.10f, 0, .108f, .108f), new Kit.Ring(.08f, 0, .080f, .080f)); a.Turn(Quaternion.identity).At(0, -.62f, .01f).Ball(.075f, .085f, .070f, H(0x7A4A22), 10); } arm[i] = a.Make("Arm", transform).transform; arm[i].localPosition = new Vector3(s * .255f, 1.33f, 0); Kit f = new Kit(); f.At(0, .05f, .05f).Ball(.065f, .05f, .14f, H(0x6B4226), 10); f.At(0, .07f, 0).Post(.05f, .05f, .20f, skin, 8); foot[i] = f.Make("Foot", transform).transform; foot[i].localPosition = new Vector3(s * .11f, 0, 0); }
            Glove = new GameObject("Glove").transform; Glove.SetParent(transform, false); Glove.localPosition = new Vector3(.40f, 1.24f, .60f); Walk(0, 0);
        }
        /// speed in metres a second.
        public void Walk(float speed, float dt)
        {
            step += dt * (3 + speed * 1.55f); float k = Mathf.Clamp01(speed / 3.2f), run = Mathf.Clamp01((speed - 3.2f) / 4), s = Mathf.Sin(step), reach = k * (24 + run * 24); lift = Mathf.Lerp(lift, carry ? 1 : 0, dt <= 0 ? 1 : 1 - Mathf.Exp(-dt * 8)); float breath = Mathf.Sin(Time.time * 1.8f) * (1 - k);
            for (int i = 0; i < 2; i++) { float q = i == 0 ? s : -s; foot[i].localPosition = new Vector3((i == 0 ? 1 : -1) * .11f, Mathf.Max(0, -Mathf.Cos(step + (i == 0 ? 0 : Mathf.PI))) * .13f * k, q * (.20f + run * .14f) * k); foot[i].localRotation = Quaternion.Euler(-q * 22 * k, 0, 0); Quaternion swing = Quaternion.Euler(q * reach, 0, (i == 0 ? 1 : -1) * (7 + breath * 1.5f)); arm[i].localRotation = i == 0 ? Quaternion.Slerp(swing, Quaternion.Euler(-88, 14, 0), lift) : swing; }
            float bob = Mathf.Abs(Mathf.Cos(step)) * .045f * k + breath * .006f; body.localPosition = new Vector3(0, bob, 0); body.localRotation = Quaternion.Euler(run * 9, s * 5 * k, 0); head.localPosition = new Vector3(0, 1.66f + bob, run * .20f); head.localRotation = Quaternion.Euler(run * 4, k < .1f ? Mathf.Sin(Time.time * .5f) * 14 : 0, s * 1.5f * k); for (int i = 0; i < 2; i++) arm[i].localPosition = new Vector3((i == 0 ? 1 : -1) * .255f, 1.33f + bob, run * .15f);
        }
    }
}
