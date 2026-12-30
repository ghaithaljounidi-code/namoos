using System;
using UnityEngine;

namespace Namoos
{
    /// All sounds are calculated here; the game has no sound files.
    public static class Sfx
    {
        const int Rate = 22050; static AudioClip wind, ding, flap, cry, win, miss, tap; static AudioClip engine; static AudioSource one, air, motor;
        public static void Reset() { wind = ding = flap = cry = win = miss = tap = null; engine = null; one = air = motor = null; }
        static AudioClip Clip(string n, float sec, Func<float, float> f) { int k = (int)(sec * Rate); float[] d = new float[k]; for (int i = 0; i < k; i++) d[i] = Mathf.Clamp(f(i / (float)Rate), -1, 1); AudioClip c = AudioClip.Create(n, k, 1, Rate, false); c.SetData(d, 0); return c; }
        static float Tone(float f, float t) { return Mathf.Sin(2 * Mathf.PI * f * t); }
        public static void Begin(GameObject host, bool flying)
        {
            one = host.AddComponent<AudioSource>(); one.playOnAwake = false; air = host.AddComponent<AudioSource>(); air.loop = true; air.volume = flying ? .2f : .08f;
            if (wind == null)
            {
                System.Random r = new System.Random(5); float a = 0, b = 0; int k = Rate * 4; float[] raw = new float[k + Rate / 2]; for (int i = 0; i < raw.Length; i++) { float w = (float)r.NextDouble() * 2 - 1; a += (w - a) * .09f; b += (a - b) * .20f; raw[i] = b * 2.6f; } // the end melts into the start, so the loop has no click
                int m = Rate / 2; wind = AudioClip.Create("wind", k, 1, Rate, false); float[] d = new float[k]; for (int i = 0; i < k; i++) d[i] = i < m ? raw[i] * (i / (float)m) + raw[k + i] * (1 - i / (float)m) : raw[i]; wind.SetData(d, 0);
                ding = Clip("ding", .5f, t => (Tone(1046, t) * .5f + Tone(1568, t) * .35f + Tone(2093, t) * .15f) * Mathf.Exp(-t * 9) * .6f); float n1 = 0; flap = Clip("flap", .22f, t => { n1 += ((float)r.NextDouble() * 2 - 1 - n1) * .12f; return n1 * Mathf.Sin(t / .22f * Mathf.PI) * 1.6f; });
                float ph = 0; cry = Clip("cry", .95f, t => { float f = 2500 - 1000 * t + 130 * Mathf.Sin(t * 190); ph += f / Rate; float e = Mathf.Sin(Mathf.Clamp01(t / .95f) * Mathf.PI); return (Mathf.Sin(ph * 6.283f) * .6f + Mathf.Sin(ph * 12.566f) * .25f) * e * .32f; });
                float[] tune = { 523, 659, 784, 1046, 784, 1046 }; win = Clip("win", 1.5f, t => { int i = Mathf.Min(5, (int)(t / .15f)); float q = t - i * .15f; return (Tone(tune[i], t) * .5f + Tone(tune[i] * 2, t) * .2f) * Mathf.Exp(-q * (i == 5 ? 3 : 7)) * .7f; }); miss = Clip("miss", .35f, t => Tone(240 - t * 260, t) * Mathf.Exp(-t * 7) * .5f); tap = Clip("tap", .07f, t => Tone(720, t) * Mathf.Exp(-t * 60) * .4f);
            }
            air.clip = wind; air.Play();
        }
        /// Engine note. power 0 is silence.
        public static void Engine(GameObject host, float rev, float power)
        {
            if (engine == null) { float low = 0; engine = Clip("engine", 1, t => { float s = 0; for (int i = 1; i < 9; i++) s += Tone(48 * i, t) / i * (i % 2 == 0 ? 1 : .6f); low += (s * (.75f + .25f * Tone(24, t)) - low) * .35f; return low * .34f; }); }
            if (motor == null) { motor = host.AddComponent<AudioSource>(); motor.loop = true; motor.clip = engine; motor.volume = 0; motor.Play(); } motor.volume = power; motor.pitch = Mathf.Lerp(.7f, 2.5f, rev);
        }
        /// Crackle of a camp fire, loud near the ear.
        public static void Fire(GameObject host) { System.Random r = new System.Random(8); float low = 0, pop = 0; AudioClip c = Clip("fire", 5, t => { float w = (float)r.NextDouble() * 2 - 1; low += (w - low) * .03f; if (r.NextDouble() < .0011) pop = .3f + (float)r.NextDouble() * .7f; pop *= .982f; return (low * 1.5f + w * pop * .55f) * Mathf.Min(1, Mathf.Min(t, 5 - t) * 8); }); AudioSource s = host.AddComponent<AudioSource>(); s.clip = c; s.loop = true; s.volume = .45f; s.Play(); }
        static void Play(AudioClip c, float v) { if (one != null && c != null) one.PlayOneShot(c, v); }
        public static void Wind(float v) { if (air != null) { air.volume = Mathf.Lerp(.12f, .85f, Mathf.InverseLerp(10, 55, v)); air.pitch = Mathf.Lerp(.75f, 1.7f, Mathf.InverseLerp(10, 55, v)); } }
        public static void Ding() { Play(ding, .8f); } public static void Flap() { Play(flap, .5f); } public static void Cry() { Play(cry, .7f); } public static void Win() { Play(win, .8f); } public static void Miss() { Play(miss, .7f); } public static void Tap() { Play(tap, .6f); }
    }
}
