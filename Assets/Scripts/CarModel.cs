using System.Collections.Generic;
using UnityEngine;

namespace Namoos
{
    /// Desert vehicles of our own design (tools/models/car.py). No badges, no real maker's shape.
    public class CarModel : MonoBehaviour
    {
        readonly Transform[] wheel = new Transform[4], hub = new Transform[4]; Transform shell; float spin, body; public Transform Seat;
        static Color H(int h) { return Data.Hex(h); }
        public static CarModel Make(Ride r, Tune t, Transform parent) { GameObject g = new GameObject("Car"); g.transform.SetParent(parent, false); CarModel m = g.AddComponent<CarModel>(); m.Build(r, t); return m; }

        void Build(Ride r, Tune t)
        {
            int s = r.shape, last = Data.Paints.Length - 1; bool suv = s == 1; Color c = Data.Paints[Mathf.Clamp(t.color, 0, last)], roof = t.roof >= 0 ? Data.Paints[Mathf.Min(t.roof, last)] : c; float up = .62f + t.springs * .03f + t.lift * .09f + s / 2 * .06f, big = .47f + t.tyres * .035f + (s == 2 ? .05f : 0), top = suv ? 1.78f : 1.70f;
            Color rim = new[] { H(0xC9C7C2), H(0x35353A), H(0xD9A441), H(0xE9E6DF) }[t.rims % 4]; Paint[] p = { new Paint(c, .74f), new Paint(roof, .74f), new Paint(H(0x1C1B1A), .38f), new Paint(H(0x0C1216), .93f), new Paint(H(0xDDDDDD), .86f, 1), new Paint(H(0x191817), .10f), new Paint(H(0xFBF3DC), .85f), new Paint(H(0xA01A12), .8f), new Paint(H(0xD9720F), .75f), new Paint(H(0x100F0E), .1f), new Paint(H(0x9B9994), .6f, 1), new Paint(rim, t.rims == 1 ? .45f : .66f, t.rims == 3 ? 0 : 1), new Paint(H(0x9C1F1A), .55f), new Paint(H(0x6B5A3C)), new Paint(H(0xE8D9B8), .4f) };
            List<string> parts = new List<string> { "shell" + s }; if (!suv) parts.Add("load" + s); if (t.rack > 0) parts.Add("rack" + s + "1"); if (t.rack == 2) parts.Add("rack" + s + "2"); if (!t.noLights) parts.Add("lights" + s); if (t.snorkel) parts.Add("snork" + s); if (t.stripe > 0) parts.Add("stripe" + s + t.stripe); if (t.front != 1) parts.Add("front" + t.front); if (t.pipes) parts.Add("pipes");
            string key = "car:" + s + "/" + t.color + "/" + t.roof + "/" + t.rack + t.front + t.stripe + (t.noLights ? "" : "l") + (t.snorkel ? "s" : "") + (t.pipes ? "p" : "");
            shell = Kit.Put(Real.Build(key, "car", parts, p, null, 1), "Shell", transform).transform; parts[0] += "_far"; Kit.Far(shell.GetComponent<MeshRenderer>(), Real.Build(key + "_far", "car", parts, p, null, 1), .36f); body = up; shell.localPosition = new Vector3(0, up, 0); Seat = new GameObject("CarPerch").transform; Seat.SetParent(shell, false); Seat.localPosition = suv ? new Vector3(-.26f, top + .33f, -.72f) : new Vector3(.40f, .92f, -1.86f);
            Mesh w = Real.Build("wheel:" + t.rims, "car", new[] { "wheel" + t.rims % 4 }, p, null, 1); Mesh wf = Real.Build("wheel_far:" + t.rims, "car", new[] { "wheel" + t.rims % 4 + "_far" }, p, null, 1); float[] az = { 1.42f, -1.48f };
            for (int i = 0; i < 4; i++) { hub[i] = new GameObject("Hub").transform; hub[i].SetParent(transform, false); hub[i].localPosition = new Vector3((i % 2 == 0 ? -1 : 1) * .86f, big, az[i / 2]); wheel[i] = new GameObject("Turn").transform; wheel[i].SetParent(hub[i], false); Transform o = Kit.Put(w, "Wheel", wheel[i]).transform; Kit.Far(o.GetComponent<MeshRenderer>(), wf, .09f); o.localScale = Vector3.one * big; o.localRotation = Quaternion.Euler(0, i % 2 == 0 ? 180 : 0, 0); }
        }
        public void Show(CarSim s, float dt)
        {
            transform.localPosition = s.p; transform.localRotation = Quaternion.Euler(-s.pitch, s.h, 0) * Quaternion.Euler(0, 0, s.roll); spin += s.v * dt * 125; for (int i = 0; i < 4; i++) { hub[i].localRotation = Quaternion.Euler(0, i < 2 ? s.steer * 26 : 0, 0); wheel[i].localRotation = Quaternion.Euler(spin, 0, 0); } shell.localPosition = new Vector3(0, body + (s.air ? .10f : Mathf.Sin(Time.time * 31) * .004f * Mathf.Min(1, Mathf.Abs(s.v) * .2f)), 0);
        }
    }
}
