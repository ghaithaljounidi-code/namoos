using System;
using UnityEngine;

namespace Namoos
{
    /// The cartoon falcon: big head and eyes, barred feathers, wings with a shoulder and an elbow.
    public class FalconModel : MonoBehaviour
    {
        Transform body, head, tail, legs; readonly Transform[] arm = new Transform[2], hand = new Transform[2]; float beat, fold, amp = 1, perch; GameObject hood, eyes;
        static Color H(int h) { return Data.Hex(h); }

        /// Back, dark marks, breast, breast marks.
        static Color[] Coat(string kind, int look)
        {
            Color[] c = look == 3 ? new[] { H(0xF2EEE4), H(0x8E867C), H(0xFFFDF6), H(0xC9C0B2) } : look == 1 ? new[] { H(0x71839A), H(0x3B4A61), H(0xF4EFE2), H(0x5D6B80) } : look == 2 ? new[] { H(0xB8602F), H(0x6B2F16), H(0xFBE3BE), H(0xB0683A) } : new[] { H(0x7A5233), H(0x46291A), H(0xF7E6C6), H(0x7D5434) };
            string k = kind.Split('+')[0]; if (k == "shaheen" && look != 3) { c[0] = Kit.Mix(c[0], H(0x34435C), .45f); c[1] = Kit.Mix(c[1], H(0x18202F), .6f); } if (k == "hur") { c[0] = Kit.Mix(c[0], H(0xD09A5C), .35f); c[2] = Kit.Mix(c[2], H(0xFFF4DD), .5f); } if (k == "gyr" && look != 3) { c[0] = Kit.Mix(c[0], H(0xA9B0B8), .35f); c[2] = H(0xFFFBF2); } return c;
        }
        static bool Stripe(string kind) { string k = kind.Split('+')[0]; return k == "shaheen" || k == "wakri"; }

        public static FalconModel Make(Falcon f, Gear gear, Transform parent, float size = 1)
        {
            GameObject g = new GameObject("Falcon"); g.transform.SetParent(parent, false); g.transform.localScale = Vector3.one * size; FalconModel m = g.AddComponent<FalconModel>(); m.Build(f, gear); return m;
        }
        void Build(Falcon f, Gear gear)
        {
            Color[] c = Coat(f.kind, f.Look); Color back = c[0], dark = c[1], front = c[2], mark = c[3], yellow = H(0xF6B91E), black = H(0x17120F); bool stripe = Stripe(f.kind);
            // body: dark above, light and barred below
            Func<float, float, Color> coat = (a, t) => { float s = Mathf.Sin(a * Mathf.Deg2Rad); if (s > -.05f) return s > .25f ? back : Kit.Mix(back, dark, .5f); return ((int)(t * 9.99f) + (int)(a / 15.01f)) % 2 == 0 && t < .74f ? Kit.Mix(front, mark, .55f) : front; };
            body = new Kit().Loft(24, coat, new Kit.Ring(-.60f, .02f, .05f, .035f), new Kit.Ring(-.48f, .01f, .11f, .08f), new Kit.Ring(-.34f, 0, .165f, .13f), new Kit.Ring(-.20f, -.01f, .21f, .18f), new Kit.Ring(-.06f, -.02f, .245f, .215f), new Kit.Ring(.08f, -.02f, .255f, .23f), new Kit.Ring(.20f, 0, .24f, .22f), new Kit.Ring(.31f, .02f, .21f, .20f), new Kit.Ring(.41f, .04f, .17f, .17f), new Kit.Ring(.47f, .05f, .12f, .12f)).Make("Body", transform).transform;
            // head
            Kit h = new Kit(); Func<float, float, Color> face = (a, t) => { float s = Mathf.Sin(a * Mathf.Deg2Rad), side = Mathf.Abs(Mathf.Cos(a * Mathf.Deg2Rad)); if (s > .30f || t < .2f && s > -.5f) return stripe ? dark : back; if (stripe && t > .42f && t < .72f && side > .55f) return dark; return front; };
            h.Loft(24, face, new Kit.Ring(-.17f, -.03f, .10f, .10f), new Kit.Ring(-.11f, -.01f, .175f, .165f), new Kit.Ring(-.03f, .01f, .222f, .205f), new Kit.Ring(.06f, .015f, .232f, .212f), new Kit.Ring(.14f, .01f, .208f, .19f), new Kit.Ring(.21f, -.005f, .155f, .145f), new Kit.Ring(.26f, -.02f, .095f, .09f));
            h.Loft(10, yellow, new Kit.Ring(.235f, -.02f, .080f, .078f), new Kit.Ring(.285f, -.022f, .066f, .064f)); h.Loft(10, (a, t) => t > .5f ? black : H(0x4A4F57), new Kit.Ring(.27f, -.02f, .060f, .060f), new Kit.Ring(.33f, -.030f, .050f, .052f), new Kit.Ring(.375f, -.058f, .034f, .040f), new Kit.Ring(.400f, -.096f, .016f, .022f), new Kit.Ring(.408f, -.122f, .004f, .006f));
            Kit e = new Kit(); for (int s = -1; s <= 1; s += 2)
            {
                Quaternion q = Quaternion.Euler(-4, s * 42, 0); Vector3 o = new Vector3(s * .138f, .055f, .150f); Func<float, float, float, Kit> at = (x, y, z) => { e.O = o + q * new Vector3(x, y, z); e.Q = q; return e; };
                at(0, 0, 0).Ball(.098f, .100f, .050f, yellow, 16); at(0, 0, .018f).Ball(.072f, .076f, .048f, black, 16); at(s * -.026f, .034f, .056f).Ball(.027f, .028f, .014f, Color.white, 10); at(s * .026f, -.032f, .058f).Ball(.012f, .012f, .008f, Color.white, 8);
                e.O = o + q * new Vector3(s * -.010f, .080f, .004f); e.Q = q * Quaternion.Euler(0, 0, s * 9); e.Ball(.100f, .026f, .058f, stripe ? dark : Kit.Mix(back, dark, .6f), 10); // brow: a serious look
            }
            head = h.Make("Head", transform).transform; head.localPosition = new Vector3(0, .115f, .49f); eyes = e.Make("Eyes", head);
            // hood, shown only on the perch
            Kit b = new Kit(); b.Loft(24, (a, t) => ((int)(a / 15.01f)) % 6 == 0 ? gear.trim : gear.main, new Kit.Ring(-.20f, -.02f, .13f, .13f), new Kit.Ring(-.11f, 0, .20f, .19f), new Kit.Ring(.02f, .015f, .252f, .232f), new Kit.Ring(.14f, .012f, .232f, .214f), new Kit.Ring(.22f, 0, .17f, .16f)); b.At(0, .21f, 0).Turn(Quaternion.identity).Post(.03f, .012f, .07f, gear.trim, 8); b.At(0, .30f, 0).Ball(.045f, .06f, .045f, gear.trim, 8); hood = b.Make("Hood", head); hood.SetActive(false);
            // tail fan
            Kit tk = new Kit(); for (int i = -3; i <= 3; i++) { float a = i * 7.5f * Mathf.Deg2Rad; tk.Leaf(new Vector3(i * .012f, -.006f * Mathf.Abs(i), 0), new Vector3(Mathf.Sin(a), 0, -Mathf.Cos(a)), new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)), .56f - Mathf.Abs(i) * .022f, .125f, Bars(back, dark, front, 5), .06f); }
            tail = tk.Make("Tail", transform).transform; tail.localPosition = new Vector3(0, .025f, -.50f);
            for (int i = 0; i < 2; i++) Wing(i, back, dark, front, mark);
            // legs with the coloured straps
            Kit l = new Kit(); for (int s = -1; s <= 1; s += 2)
            {
                l.At(s * .10f, 0, 0).Turn(Quaternion.identity); l.At(s * .10f, -.20f, 0).Post(.075f, .10f, .20f, front, 10); l.At(s * .10f, -.40f, 0).Post(.034f, .036f, .22f, yellow, 8); l.At(s * .10f, -.335f, 0).Post(.050f, .050f, .055f, gear.main, 10); l.At(s * .10f, -.29f, 0).Post(.052f, .052f, .014f, gear.trim, 10);
                for (int k = -1; k <= 2; k++) { float a = k == 2 ? 180 : k * 32; l.At(s * .10f, -.40f, 0).Turn(Quaternion.Euler(0, a, 0)).Loft(7, (q, t) => t > .72f ? black : yellow, new Kit.Ring(0, 0, .034f, .034f), new Kit.Ring(.09f, .004f, .028f, .028f), new Kit.Ring(.125f, -.012f, .018f, .020f), new Kit.Ring(.150f, -.045f, .004f, .005f)); }
                l.At(s * .13f, -.33f, -.03f).Turn(Quaternion.Euler(0, 0, s * 8)).Leaf(Vector3.zero, new Vector3(0, -1, -.2f), new Vector3(1, 0, 0), .34f, .035f, (t, u) => t > .6f ? gear.trim : gear.main);
            }
            legs = l.Make("Legs", transform).transform; legs.localPosition = new Vector3(0, -.10f, -.10f); Pose(0, 0, 0, 0);
        }
        static Func<float, bool, Color> Bars(Color back, Color dark, Color front, int n) { return (t, top) => t > .9f ? Kit.Mix(dark, front, .15f) : (int)(t * n) % 2 == 1 ? (top ? dark : Kit.Mix(front, dark, .45f)) : (top ? back : front); }

        void Wing(int i, Color back, Color dark, Color front, Color mark)
        {
            float s = i == 0 ? 1 : -1; Func<float, float, Color> cover = (a, t) => Mathf.Sin(a * Mathf.Deg2Rad) > -.1f ? ((int)(t * 6) % 2 == 0 ? back : Kit.Mix(back, dark, .35f)) : front; Vector3 X = new Vector3(s, 0, 0), B = new Vector3(0, 0, -1);
            Quaternion side = Quaternion.Euler(0, s * 90, 0); Kit k = new Kit(); k.Q = side; k.Loft(10, cover, new Kit.Ring(-.05f, 0, .13f, .075f), new Kit.Ring(.10f, .004f, .155f, .062f), new Kit.Ring(.28f, .006f, .135f, .046f), new Kit.Ring(.46f, .004f, .115f, .036f), new Kit.Ring(.56f, 0, .070f, .026f)); k.Q = Quaternion.identity;
            for (int j = 0; j < 6; j++) { float f = j / 5f; Vector3 d = (B + X * (.02f + f * .20f)).normalized, w = new Vector3(d.z, 0, -d.x) * -1; k.Leaf(X * (.02f + f * .50f) + new Vector3(0, -.008f - j * .002f, -.03f), d, w, .43f - f * .02f, .165f, Bars(back, dark, front, 5), .05f); }
            for (int j = 0; j < 5; j++) { float f = j / 4f; k.Leaf(X * (.04f + f * .48f) + new Vector3(0, .032f - f * .012f, -.02f), B, X, .22f, .15f, (t, u) => t > .7f ? Kit.Mix(back, front, .35f) : back, .10f); }
            Transform a0 = new GameObject("Arm").transform; a0.SetParent(transform, false); a0.localPosition = new Vector3(s * .17f, .085f, .20f); Kit.Put(k.Mesh("ArmMesh"), "ArmMesh", a0); arm[i] = a0;
            Kit o = new Kit(); o.Q = side; o.Loft(10, cover, new Kit.Ring(-.05f, 0, .085f, .034f), new Kit.Ring(.08f, .002f, .090f, .030f), new Kit.Ring(.24f, 0, .060f, .022f), new Kit.Ring(.38f, 0, .025f, .012f)); o.Q = Quaternion.identity;
            for (int j = 0; j < 8; j++) { float f = j / 7f, q = Mathf.Lerp(12, 80, f) * Mathf.Deg2Rad; Vector3 d = new Vector3(s * Mathf.Sin(q), 0, -Mathf.Cos(q)), w = new Vector3(d.z, 0, -d.x) * -1; o.Leaf(X * (.02f + f * .30f) + new Vector3(0, -.006f - j * .0025f, -.02f), d, w, Mathf.Lerp(.44f, .66f, f), Mathf.Lerp(.15f, .095f, f), Bars(back, dark, front, 6), .05f); }
            for (int j = 0; j < 4; j++) { float f = j / 3f; Vector3 d = (B + X * (.25f + f * .7f)).normalized; o.Leaf(X * (.02f + f * .24f) + new Vector3(0, .022f, -.01f), d, new Vector3(d.z, 0, -d.x) * -1, .21f, .11f, (t, u) => t > .7f ? Kit.Mix(back, front, .3f) : back, .08f); }
            Transform h0 = new GameObject("Hand").transform; h0.SetParent(a0, false); h0.localPosition = new Vector3(s * .52f, 0, .02f); Kit.Put(o.Mesh("HandMesh"), "HandMesh", h0); hand[i] = h0;
        }

        /// up: shoulder angle, tip: elbow lag, shut: 0 open 1 closed, twist: difference between the wings in a turn.
        void Pose(float up, float tip, float shut, float twist)
        {
            for (int i = 0; i < 2; i++) { float s = i == 0 ? 1 : -1; arm[i].localRotation = Quaternion.Euler(0, s * shut * 74, s * (up * (1 - shut) + twist * s - shut * 6)); hand[i].localRotation = Quaternion.Euler(0, s * shut * 16, s * tip * (1 - shut)); arm[i].localScale = new Vector3(1 - shut * .12f, 1, 1); }
        }
        /// Flying. power: 0 glide, 1 full beat. dive: wings closed.
        public void Fly(float dt, float power, bool dive, float turn, float climb)
        {
            if (perch != 0) for (int i = 0; i < 2; i++) hand[i].localScale = Vector3.one; body.localScale = Vector3.one; head.localPosition = new Vector3(0, .115f, .49f); if (hood.activeSelf) { hood.SetActive(false); eyes.SetActive(true); }
            perch = 0; if (legs.gameObject.activeSelf) legs.gameObject.SetActive(false); fold = Mathf.Lerp(fold, dive ? .92f : 0, 1 - Mathf.Exp(-dt * 7)); amp = Mathf.Lerp(amp, power, 1 - Mathf.Exp(-dt * 5)); beat += dt * Mathf.Lerp(5.5f, 17, amp);
            Pose(8 + Mathf.Sin(beat) * Mathf.Lerp(4, 38, amp), Mathf.Sin(beat - 1.1f) * Mathf.Lerp(4, 30, amp), fold, turn * 7); body.localRotation = head.localRotation = Quaternion.identity; body.localPosition = new Vector3(0, -Mathf.Sin(beat) * .03f * amp, 0); head.localRotation = Quaternion.Euler(-climb * 8, turn * 16, -turn * 10); tail.localRotation = Quaternion.Euler(climb * 12, 0, turn * 14); tail.localScale = new Vector3(Mathf.Lerp(1.15f, .55f, fold), 1, 1);
        }
        /// Sitting: the body stands up, wings closed, the head looks around.
        public void Sit(float time, bool hooded)
        {
            if (perch == 0) { perch = 1; legs.gameObject.SetActive(true); } if (hood.activeSelf != hooded) { hood.SetActive(hooded); eyes.SetActive(!hooded); } float br = Mathf.Sin(time * 2.1f), ruffle = Mathf.Max(0, Mathf.Sin(time * .7f) - .93f) * 14; const float tilt = 56;
            transform.localRotation = Quaternion.Euler(-tilt, 0, 0); body.localScale = new Vector3(1.04f + br * .012f, 1.04f + br * .015f, 1); for (int i = 0; i < 2; i++) { float s = i == 0 ? 1 : -1; arm[i].localRotation = Quaternion.Euler(4, s * 80, s * (-10 + ruffle * Mathf.Sin(time * 30) * 14)); arm[i].localScale = new Vector3(.80f, 1, .92f); hand[i].localRotation = Quaternion.Euler(0, s * 10, 0); hand[i].localScale = new Vector3(.8f, 1, .9f); }
            float look = Mathf.Sin(time * .6f) * 22 + Mathf.Sin(time * 1.7f) * 8; head.localRotation = Quaternion.Euler(tilt, 0, 0) * Quaternion.Euler(0, hooded ? look * .3f : look, 0); head.localPosition = new Vector3(0, .13f, .47f); tail.localRotation = Quaternion.Euler(12, 0, 0); tail.localScale = new Vector3(.6f, 1, .9f); legs.localRotation = Quaternion.Euler(tilt, 0, 0); legs.localPosition = new Vector3(0, -.14f, -.16f);
        }
        /// From the middle of the body down to the feet while sitting.
        public const float SitHeight = .605f;
    }
}
