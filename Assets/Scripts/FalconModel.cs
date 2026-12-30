using UnityEngine;

namespace Namoos
{
    /// The falcon (tools/models/falcon.py): real separate feathers, wings with a shoulder and an elbow, and a closed wing for sitting and diving.
    public class FalconModel : MonoBehaviour
    {
        Transform body, head, tail, legs; readonly Transform[] arm = new Transform[2], hand = new Transform[2], shut = new Transform[2]; float beat, fold, amp = 1, perch; GameObject hood, eyes;
        static Color H(int h) { return Data.Hex(h); }

        /// Back, dark marks, breast, breast marks.
        static Color[] Coat(string kind, int look)
        {
            Color[] c = look == 3 ? new[] { H(0xE6E1D6), H(0x9A9288), H(0xF7F3EA), H(0xB9AF9F) } : look == 1 ? new[] { H(0x66737F), H(0x343E4A), H(0xEDE6D8), H(0x4F5863) } : look == 2 ? new[] { H(0x9A5A34), H(0x5A2D1A), H(0xF0D9B4), H(0x8A5434) } : new[] { H(0x6D4A30), H(0x3A2417), H(0xEFE0C4), H(0x6B4A30) };
            string k = kind.Split('+')[0]; if (k == "shaheen" && look != 3) { c[0] = Kit.Mix(c[0], H(0x36414E), .5f); c[1] = Kit.Mix(c[1], H(0x15191F), .65f); } if (k == "hur") { c[0] = Kit.Mix(c[0], H(0xB48A58), .35f); c[2] = Kit.Mix(c[2], H(0xFBF1DD), .5f); } if (k == "gyr" && look != 3) { c[0] = Kit.Mix(c[0], H(0x9CA2A8), .35f); c[2] = H(0xF6F1E6); } return c;
        }
        static bool Stripe(string kind) { string k = kind.Split('+')[0]; return k == "shaheen" || k == "wakri"; }

        public static FalconModel Make(Falcon f, Gear gear, Transform parent, float size = 1)
        {
            GameObject g = new GameObject("Falcon"); g.transform.SetParent(parent, false); g.transform.localScale = Vector3.one * size; FalconModel m = g.AddComponent<FalconModel>(); m.Build(f, gear); return m;
        }
        void Build(Falcon f, Gear gear)
        {
            Color[] c = Coat(f.kind, f.Look); bool stripe = Stripe(f.kind); Color cap = stripe ? c[1] : Kit.Mix(c[0], c[2], .18f), cheek = stripe ? c[1] : Kit.Mix(c[2], c[0], .35f);
            // back, dark, front, mark, yellow, black, eye, white, beak, main, trim, flight, under, cheek, streak, cback, cfront
            Paint[] p = { new Paint(c[0], .1f), new Paint(cap, .1f), new Paint(c[2]), new Paint(c[3]), new Paint(H(0xE3A917), .4f), new Paint(H(0x0C0A09), .4f), new Paint(H(0x140C07), .95f), new Paint(Color.white, .5f), new Paint(H(0x2A2D31), .62f), new Paint(gear.main, .3f), new Paint(gear.trim, .4f), new Paint(c[0], .15f), new Paint(Kit.Mix(c[2], c[0], .15f)), new Paint(cheek, .1f), new Paint(c[2]), new Paint(c[0], .12f), new Paint(c[2]) }; int[] set = { 0, 0, 0, 0, 3, 3, 3, 3, 3, 3, 3, 2, 2, 0, 1, 2, 2 };
            Material[] mats = { Real.Mat("Solid", "plume"), Real.Mat("Solid", "streak"), Real.Mat("Cut", "feather"), Kit.Solid }; string key = "bird:" + f.kind.Split('+')[0] + f.Look + "/" + gear.main + gear.trim + "/";
            body = Put("body", transform, key, p, set, mats, false); head = Put("head", transform, key, p, set, mats, false); eyes = Put("eyes", head, key, p, set, mats, false).gameObject; hood = Put("hood", head, key, p, set, mats, false).gameObject; hood.SetActive(false); tail = Put("tail", transform, key, p, set, mats, false); legs = Put("legs", transform, key, p, set, mats, false); tail.localPosition = new Vector3(0, .025f, -.50f); legs.localPosition = new Vector3(0, -.10f, -.10f);
            for (int i = 0; i < 2; i++) { float s = i == 0 ? 1 : -1; arm[i] = Put("arm", transform, key, p, set, mats, i == 1); arm[i].localPosition = new Vector3(s * .13f, .085f, .22f); hand[i] = Put("hand", arm[i], key, p, set, mats, i == 1); hand[i].localPosition = new Vector3(s * .52f, 0, .02f); shut[i] = Put("closed", body, key, p, set, mats, i == 1); } Wings(false); Pose(0, 0, 0, 0);
        }
        static Transform Put(string part, Transform parent, string key, Paint[] p, int[] set, Material[] mats, bool mirror) { GameObject g = Kit.Put(Real.Build(key + part + (mirror ? "L" : ""), "falcon", new[] { part }, p, set, 4, null, mirror), part, parent); g.GetComponent<MeshRenderer>().sharedMaterials = mats; return g.transform; }
        bool closed; void Wings(bool on) { closed = on; for (int i = 0; i < 2; i++) { if (shut[i].gameObject.activeSelf != on) shut[i].gameObject.SetActive(on); if (arm[i].gameObject.activeSelf == on) arm[i].gameObject.SetActive(!on); } }

        /// up: shoulder angle, tip: elbow lag, shut: 0 open 1 closed, twist: difference between the wings in a turn.
        void Pose(float up, float tip, float shut, float twist)
        {
            for (int i = 0; i < 2; i++) { float s = i == 0 ? 1 : -1; arm[i].localRotation = Quaternion.Euler(0, s * shut * 74, s * (up * (1 - shut) + twist * s - shut * 6)); hand[i].localRotation = Quaternion.Euler(0, s * shut * 16, s * tip * (1 - shut)); arm[i].localScale = new Vector3(1 - shut * .12f, 1, 1); }
        }
        /// Flying. power: 0 glide, 1 full beat. dive: wings closed.
        public void Fly(float dt, float power, bool dive, float turn, float climb)
        {
            body.localScale = Vector3.one; head.localPosition = new Vector3(0, .095f, .60f); if (hood.activeSelf) { hood.SetActive(false); eyes.SetActive(true); }
            perch = 0; if (legs.gameObject.activeSelf) legs.gameObject.SetActive(false); fold = Mathf.Lerp(fold, dive ? .92f : 0, 1 - Mathf.Exp(-dt * 7)); if (closed ? fold < .70f : fold > .78f) Wings(!closed); amp = Mathf.Lerp(amp, power, 1 - Mathf.Exp(-dt * 5)); beat += dt * Mathf.Lerp(5.5f, 17, amp);
            Pose(8 + Mathf.Sin(beat) * Mathf.Lerp(4, 38, amp), Mathf.Sin(beat - 1.1f) * Mathf.Lerp(4, 30, amp), fold, turn * 7); body.localRotation = Quaternion.identity; body.localPosition = new Vector3(0, -Mathf.Sin(beat) * .03f * amp, 0); head.localRotation = Quaternion.Euler(-climb * 8, turn * 16, -turn * 10); tail.localRotation = Quaternion.Euler(climb * 12, 0, turn * 14); tail.localScale = new Vector3(Mathf.Lerp(1.25f, .55f, fold), 1, 1);
        }
        /// Sitting: the body stands up, wings closed, the head looks around.
        public void Sit(float time, bool hooded)
        {
            if (perch == 0) { perch = 1; legs.gameObject.SetActive(true); body.localPosition = Vector3.zero; body.localRotation = Quaternion.identity; } if (!closed) Wings(true); if (hood.activeSelf != hooded) { hood.SetActive(hooded); eyes.SetActive(!hooded); } float br = Mathf.Sin(time * 2.1f), ruffle = Mathf.Max(0, Mathf.Sin(time * .7f) - .93f) * 14; const float tilt = 56;
            transform.localRotation = Quaternion.Euler(-tilt, 0, 0); float puff = 1 + br * .010f + ruffle * .05f; body.localScale = new Vector3(puff, puff, 1); for (int i = 0; i < 2; i++) shut[i].localRotation = Quaternion.Euler(0, 0, (i == 0 ? 1 : -1) * ruffle * (3 + Mathf.Sin(time * 34) * 5));
            float look = Mathf.Sin(time * .6f) * 22 + Mathf.Sin(time * 1.7f) * 8; head.localRotation = Quaternion.Euler(tilt, 0, 0) * Quaternion.Euler(0, hooded ? look * .3f : look, 0); head.localPosition = new Vector3(0, .115f, .57f); tail.localRotation = Quaternion.Euler(12, 0, 0); tail.localScale = new Vector3(.6f, 1, .9f); legs.localRotation = Quaternion.Euler(tilt, 0, 0); legs.localPosition = new Vector3(0, -.14f, -.16f);
        }
        /// From the middle of the body down to the feet while sitting.
        public const float SitHeight = .605f;
    }
}
