using UnityEngine;

namespace Namoos
{
    public struct Wish { public float x, y; public bool flap, dive; }

    /// Flight without any graphics. The player and the rivals use the same rules, so a rival never cheats.
    public class BirdSim
    {
        public Vector3 p; public float yaw, pitch, roll, v = 20, stamina = 1, slow, lift; public bool flapping, diving, touched, tired;
        public float cruise, tank, agility;
        const float G = 9.8f, Drag = .0125f;

        public BirdSim(float speed, float stam, float agi) { cruise = 18.5f + speed * .095f; tank = 3.2f + stam * .055f; agility = 58 + agi * .55f; }
        public Vector3 Forward { get { return Quaternion.Euler(-pitch, yaw, 0) * new Vector3(0, 0, 1); } }

        public void Step(float dt, Wish w, World world)
        {
            slow = Mathf.Max(0, slow - dt); if (stamina <= 0) tired = true; if (stamina > .22f) tired = false;
            diving = w.dive; flapping = w.flap && !w.dive && !tired; float calm = 1 - Mathf.Exp(-dt * 6), quick = 1 - Mathf.Exp(-dt * 3.4f);
            roll = Mathf.Lerp(roll, Mathf.Clamp(w.x, -1, 1) * 62, calm); yaw += roll / 62 * agility * Mathf.Lerp(1.12f, .72f, Mathf.InverseLerp(14, 46, v)) * dt;
            // a dive drops the nose alone; pulling back brings it up
            float want = diving ? -48 + Mathf.Clamp(w.y, -1, 1) * 22 : Mathf.Clamp(w.y, -1, 1) * 44; if (v < 11) want = Mathf.Min(want, -12); pitch = Mathf.Lerp(pitch, want, quick);
            // speed: gravity gives it in a dive and takes it in a climb
            float thrust = Drag * cruise * cruise * (diving ? 0 : flapping ? 1.95f : 1), drag = Drag * (diving ? .34f : 1) * v * v; v += (thrust - drag - G * Mathf.Sin(pitch * Mathf.Deg2Rad) * .92f) * dt; if (slow > 0) v = Mathf.Lerp(v, 13.5f, 1 - Mathf.Exp(-dt * 2.6f)); v = Mathf.Clamp(v, 8, 62);
            stamina = Mathf.Clamp01(stamina + (flapping ? -1 / tank : diving ? .16f : .095f) * dt);
            float air = world == null ? 0 : world.Air(p); if (air > 0) stamina = Mathf.Clamp01(stamina + .25f * dt); lift = Mathf.Lerp(lift, air, 1 - Mathf.Exp(-dt * 2.5f));
            p += Forward * (v * dt); p.y += lift * dt; touched = false; if (world == null) return;
            float g = world.Ground(p.x, p.z) + 1.3f; if (p.y < g) { p.y = g; touched = v > 16 && pitch < -8; if (touched) v *= .72f; if (pitch < 6) pitch = 6; } if (p.y > World.Ceiling) { p.y = World.Ceiling; pitch = Mathf.Min(pitch, 0); }
            // soft wall: far from the course the bird turns home by itself
            float far = Mathf.Sqrt(p.x * p.x + p.z * p.z); if (far > World.Half * .82f) yaw += Mathf.Clamp(Mathf.DeltaAngle(yaw, Mathf.Atan2(-p.x, -p.z) * Mathf.Rad2Deg), -1, 1) * 110 * dt;
        }

        /// Steering towards a point; the rivals and the "help me" option use it.
        public Wish Aim(Vector3 to, float nerve)
        {
            Vector3 d = to - p; float flat = Mathf.Sqrt(d.x * d.x + d.z * d.z), a = Mathf.DeltaAngle(yaw, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg), up = Mathf.Atan2(d.y, Mathf.Max(4, flat)) * Mathf.Rad2Deg;
            Wish w = new Wish { x = Mathf.Clamp(a / 26, -1, 1), y = Mathf.Clamp(up / 40, -1, 1) }; w.dive = up < -20 && Mathf.Abs(a) < 30 && d.y < -14; if (w.dive) w.y = Mathf.Clamp((up + 48) / 22, -1, 1); w.flap = !w.dive && Mathf.Abs(a) < 40 && stamina > nerve; return w;
        }
    }
}
