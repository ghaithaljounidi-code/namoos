using UnityEngine;

namespace Namoos
{
    /// Driving on sand without graphics: climbs cost speed, crests throw the car up, weak tyres slide.
    public class CarSim
    {
        public Vector3 p; public float h, v, steer, vy, pitch, roll, slip, way, top, push, grip, soft; public bool air, bump; public float hang;
        public CarSim(Ride r, Tune t) { float power = r.power + t.engine * 11, tyre = r.grip + t.tyres * 11, s = r.springs + t.springs * 11; top = 15.5f + power * .19f; push = 4.2f + power * .068f; grip = 6 + tyre * .085f; soft = Mathf.Lerp(5, 11, s / 105); }
        public static float Kmh(Ride r, Tune t) { return new CarSim(r, t).top * 3.6f; }
        public Vector3 Forward { get { return new Vector3(Mathf.Sin(h * Mathf.Deg2Rad), 0, Mathf.Cos(h * Mathf.Deg2Rad)); } }

        public void Step(float dt, float turn, bool gas, bool brake, World w)
        {
            Vector3 f = Forward; Vector3 side = new Vector3(f.z, 0, -f.x); float ahead = w.Sand(p.x + f.x * 1.7f, p.z + f.z * 1.7f), back = w.Sand(p.x - f.x * 1.7f, p.z - f.z * 1.7f), hill = (ahead - back) / 3.4f, lean = (w.Sand(p.x + side.x, p.z + side.z) - w.Sand(p.x - side.x, p.z - side.z)) / 2;
            steer = Mathf.MoveTowards(steer, Mathf.Clamp(turn, -1, 1), dt * (Mathf.Abs(turn) < .05f ? 5 : 3.4f)); bump = false;
            if (!air)
            {
                float a = 0; if (gas) a += push * Mathf.Clamp01(1.15f - Mathf.Max(0, v) / top * 1.15f + .0f); if (brake) a -= v > .4f ? 15 : 5 * Mathf.Clamp01(1 + v / 7); a -= 9.8f * hill / Mathf.Sqrt(1 + hill * hill) * .62f; float drag = (gas || brake ? .25f : 2.6f) + Mathf.Abs(v) * .02f; a -= Mathf.Clamp(v / .4f, -1, 1) * drag; if (!gas && !brake && Mathf.Abs(v) < .7f && Mathf.Abs(hill) < .35f) { v = 0; a = 0; }
                v = Mathf.Clamp(v + a * dt, -8, top * 1.25f); float yaw = v * Mathf.Sin(steer * Mathf.Lerp(34, 13, Mathf.Abs(v) / 32) * Mathf.Deg2Rad) / 2.7f, most = grip / Mathf.Max(3, Mathf.Abs(v)); yaw = Mathf.Clamp(yaw, -most, most); h += yaw * Mathf.Rad2Deg * dt;
            }
            // the wheels point one way, the car still slides the other
            float gone = Mathf.DeltaAngle(way, h); way += gone * (1 - Mathf.Exp(-dt * (air ? .3f : grip * .62f))); slip = Mathf.Abs(gone) * Mathf.Abs(v) / 90; Vector3 d = new Vector3(Mathf.Sin(way * Mathf.Deg2Rad), 0, Mathf.Cos(way * Mathf.Deg2Rad)); float x = p.x + d.x * v * dt, z = p.z + d.z * v * dt; if (w.Push(ref x, ref z, 1.35f)) { bump = Mathf.Abs(v) > 6; v *= Mathf.Exp(-dt * 9); }
            float far = Mathf.Sqrt(x * x + z * z), edge = World.Half * .80f; if (far > edge) { x *= edge / far; z *= edge / far; v *= Mathf.Exp(-dt * 3); }
            float g = (w.Sand(x + f.x * 1.4f, z + f.z * 1.4f) + w.Sand(x - f.x * 1.4f, z - f.z * 1.4f)) / 2, fly = p.y + vy * dt - 8 * dt * dt; if (fly > g + .03f && (air || Mathf.Abs(v) > 9)) { air = true; hang += dt; vy -= 16 * dt; p = new Vector3(x, fly, z); } else { float climb = dt > 0 ? (g - p.y) / dt : 0; if (air && vy < -6) { bump = true; v *= .93f; } air = false; hang = 0; vy = Mathf.Lerp(vy, Mathf.Clamp(climb, -14, 10), 1 - Mathf.Exp(-dt * 20)); p = new Vector3(x, g, z); }
            float k = 1 - Mathf.Exp(-dt * soft * (air ? .15f : 1)); pitch = Mathf.Lerp(pitch, Mathf.Atan2(hill, 1) * Mathf.Rad2Deg, k); roll = Mathf.Lerp(roll, Mathf.Atan2(lean, 1) * Mathf.Rad2Deg + steer * Mathf.Min(6, Mathf.Abs(v) * .3f) * Mathf.Lerp(1.2f, .5f, (soft - 5) / 6), k);
        }
    }
}
