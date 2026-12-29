using System;
using System.Collections.Generic;
using UnityEngine;

namespace Namoos
{
    public class Species { public string id, name; public int speed, stamina, agility, price; }
    public class Course
    {
        public string id, name, hint, mood; public int seed, rings, prize; public float radius, dunes, mesa, sea, green, rival; public bool fort, camp;
        public Color sandLow, sandHigh, rock;
    }
    public class Gear { public string id, name; public int price; public Color main, trim; }

    /// One falcon. Genes never change after it hatches; level and trust grow with flying.
    [Serializable]
    public class Falcon
    {
        public string name = "", kind = ""; public bool female; public int speed, stamina, agility, xp, trust = 20, colorA, colorB, gen;
        /// Colour genes: the lower number is stronger. White shows only when both parents gave it.
        public int Look { get { return Mathf.Min(colorA, colorB); } }
        public int Level { get { int l = 1; while (l < 10 && xp >= Need(l)) l++; return l; } }
        /// Total experience that ends level l.
        public static int Need(int l) { return 60 * l + 20 * l * (l - 1); }
        public string Age { get { int l = Level; return l < 4 ? "فرخ" : l < 8 ? "شاب" : "قرناس"; } }
        float Grow { get { return .80f + .03f * Level; } }
        public float Speed { get { return speed * Grow; } }
        public float Stamina { get { return stamina * Grow + trust * .10f; } }
        public float Agility { get { return agility * Grow + trust * .10f; } }
    }
    [Serializable]
    public class Bag { public int version = 1, coins = 150, current, open = 1, eggLeft, flights; public bool hasEgg, taught, mute, invert, noAssist; public string gift = "", gear = "sand", owned = ",sand,"; public Falcon egg = new Falcon(); public List<Falcon> falcons = new List<Falcon>(); public float[] best = new float[8]; public int[] stars = new int[8]; public int lureBest; }

    public static class Data
    {
        public static readonly Species[] Kinds =
        {
            new Species { id = "wakri", name = "وكري", speed = 48, stamina = 54, agility = 62, price = 300 },
            new Species { id = "hur", name = "حُر", speed = 56, stamina = 74, agility = 52, price = 600 },
            new Species { id = "shaheen", name = "شاهين", speed = 70, stamina = 52, agility = 64, price = 1000 },
            new Species { id = "gyr", name = "جير", speed = 76, stamina = 70, agility = 50, price = 1800 }
        };
        public static readonly string[] Colors = { "بني", "أشهب", "أحمر", "أبيض" };
        /// The places are "inspired by": our own ground, not copies of maps.
        public static readonly Course[] Courses =
        {
            new Course { id = "sealine", name = "كثبان سيلين", hint = "كثبان ناعمة وحلقات واسعة", mood = "day", seed = 11, rings = 14, prize = 60, radius = 270, dunes = 20, rival = -4.2f, camp = true, sandLow = Hex(0xD98E55), sandHigh = Hex(0xF3C48D), rock = Hex(0xC98A54) },
            new Course { id = "rawda", name = "روضة النخيل", hint = "نخيل وماء وهواء صاعد", mood = "day", seed = 23, rings = 16, prize = 90, radius = 290, dunes = 11, green = 1, rival = -2.9f, camp = true, sandLow = Hex(0xD39A60), sandHigh = Hex(0xEFC993), rock = Hex(0xB98757) },
            new Course { id = "tuwaiq", name = "جبال طويق", hint = "طيران بين الجروف", mood = "sunset", seed = 37, rings = 18, prize = 130, radius = 320, dunes = 9, mesa = 58, rival = -1.5f, sandLow = Hex(0xD8864F), sandHigh = Hex(0xF0B277), rock = Hex(0xB4583A) },
            new Course { id = "zubara", name = "قلعة الزبارة", hint = "انقضاض حول القلعة", mood = "sunset", seed = 52, rings = 19, prize = 180, radius = 310, dunes = 7, fort = true, camp = true, rival = .1f, sandLow = Hex(0xDCA063), sandHigh = Hex(0xF5CF97), rock = Hex(0xB88656) },
            new Course { id = "adaid", name = "خور العديد", hint = "الرمل يلاقي البحر ليلًا", mood = "night", seed = 71, rings = 21, prize = 250, radius = 340, dunes = 26, sea = 1, rival = 1.4f, sandLow = Hex(0xC58F72), sandHigh = Hex(0xE9C3A6), rock = Hex(0xA47850) }
        };
        public static readonly Gear[] Gears =
        {
            new Gear { id = "sand", name = "الرملي", price = 0, main = Hex(0x9A5B2E), trim = Hex(0xE9C27A) },
            new Gear { id = "adaam", name = "العنابي", price = 150, main = Hex(0x7A1433), trim = Hex(0xFFFFFF) },
            new Gear { id = "sea", name = "الفيروزي", price = 200, main = Hex(0x0C8C8C), trim = Hex(0xF5D679) },
            new Gear { id = "sadu", name = "السدو", price = 350, main = Hex(0xC2281E), trim = Hex(0x1C1613) },
            new Gear { id = "night", name = "الليل", price = 450, main = Hex(0x20265C), trim = Hex(0x9FD6FF) },
            new Gear { id = "gold", name = "الناموس", price = 900, main = Hex(0xE8A91C), trim = Hex(0xFFF3C4) }
        };
        public static readonly string[] Males = { "برق", "سحاب", "هملول", "سطّام", "ذيب", "عاصف", "فلاح", "لمّاح", "هدّاد", "نايف", "صارم", "وضّاح" }, Females = { "ريمة", "مزنة", "هيفاء", "عنود", "غيمة", "وضحى", "نجلاء", "سمرا", "ديمة", "لولوة", "شهلا", "جوزاء" };

        public static Color Hex(int h) { return new Color((h >> 16 & 255) / 255f, (h >> 8 & 255) / 255f, (h & 255) / 255f); }
        public static Species Kind(string id) { foreach (Species k in Kinds) if (k.id == id) return k; return Kinds[0]; }
        /// "shaheen+gyr" is a hybrid; its name carries both.
        public static string KindName(string id) { string[] p = id.Split('+'); return p.Length > 1 ? Kind(p[0]).name + " " + Kind(p[1]).name : Kind(id).name; }
        public static Gear GearOf(string id) { foreach (Gear g in Gears) if (g.id == id) return g; return Gears[0]; }
    }

    /// Mating rules. The random source is handed in, so the checks can repeat a result.
    public static class Breed
    {
        public const int Cost = 150, Wait = 3, Room = 12, MinLevel = 3;
        public static string Name(bool female, System.Random r) { string[] a = female ? Data.Females : Data.Males; return a[r.Next(a.Length)]; }
        public static Falcon Wild(string kind, bool female, System.Random r)
        {
            Species k = Data.Kind(kind); int a = Allele(r), b = Allele(r);
            return new Falcon { kind = kind, female = female, name = Name(female, r), speed = k.speed + r.Next(-5, 6), stamina = k.stamina + r.Next(-5, 6), agility = k.agility + r.Next(-5, 6), colorA = a, colorB = b };
        }
        static int Allele(System.Random r) { int n = r.Next(100); return n < 45 ? 0 : n < 70 ? 1 : n < 88 ? 2 : 3; }
        static int Gene(int a, int b, System.Random r) { int low = Mathf.Min(a, b), high = Mathf.Max(a, b); double u = r.NextDouble() * .75 + .25; return Mathf.Clamp(Mathf.RoundToInt((float)(low + (high - low) * u)) + r.Next(-2, 6), 20, 100); }
        public static Falcon Child(Falcon f, Falcon m, System.Random r)
        {
            bool girl = r.Next(2) == 0; Falcon c = new Falcon { female = girl, name = Name(girl, r), speed = Gene(f.speed, m.speed, r), stamina = Gene(f.stamina, m.stamina, r), agility = Gene(f.agility, m.agility, r), colorA = r.Next(2) == 0 ? f.colorA : f.colorB, colorB = r.Next(2) == 0 ? m.colorA : m.colorB, gen = Mathf.Max(f.gen, m.gen) + 1, trust = 30 };
            string a = Part(f.kind, r), b = Part(m.kind, r); c.kind = a == b ? a : a + "+" + b; return c;
        }
        static string Part(string k, System.Random r) { string[] p = k.Split('+'); return p[r.Next(p.Length)]; }
        /// Empty when they can mate, otherwise the reason to show.
        public static string Why(Falcon f, Falcon m)
        {
            if (f == null || m == null) return "تحتاج أنثى وذكر"; if (f.Level < MinLevel || m.Level < MinLevel) return "لازم الاثنين مستوى " + MinLevel + " أو أعلى"; if (Save.B.hasEgg) return "في بيضة بالعش الآن"; if (Save.B.falcons.Count >= Room) return "المربط ممتلئ"; if (Save.B.coins < Cost) return "تحتاج " + Cost + " عملة"; return "";
        }
        public static bool Start(Falcon f, Falcon m, System.Random r) { if (Why(f, m) != "") return false; Save.B.coins -= Cost; Save.B.egg = Child(f, m, r); Save.B.hasEgg = true; Save.B.eggLeft = Wait; Save.Write(); return true; }
        public static Falcon Hatch() { if (!Save.B.hasEgg || Save.B.eggLeft > 0 || Save.B.falcons.Count >= Room) return null; Falcon c = Save.B.egg; Save.B.falcons.Add(c); Save.B.hasEgg = false; Save.B.egg = new Falcon(); Save.Write(); return c; }
    }

    /// Everything the player owns, kept on the phone only.
    public static class Save
    {
        const string Key = "namoos"; static Bag bag;
        public static void Reset() { bag = null; }
        public static Bag B
        {
            get
            {
                if (bag != null) return bag; string s = PlayerPrefs.GetString(Key, ""); if (s != "") { try { bag = JsonUtility.FromJson<Bag>(s); } catch (Exception) { bag = null; } } if (bag == null) bag = new Bag();
                if (bag.falcons == null || bag.falcons.Count == 0) bag.falcons = new List<Falcon> { new Falcon { name = "شيهانة", kind = "shaheen", female = true, speed = 54, stamina = 50, agility = 56, trust = 25, colorA = 0, colorB = 3 } };
                if (bag.best == null || bag.best.Length < 8) bag.best = new float[8]; if (bag.stars == null || bag.stars.Length < 8) bag.stars = new int[8]; bag.current = Mathf.Clamp(bag.current, 0, bag.falcons.Count - 1); return bag;
            }
        }
        public static void Write() { PlayerPrefs.SetString(Key, JsonUtility.ToJson(B)); PlayerPrefs.Save(); }
        public static Falcon Mine { get { return B.falcons[B.current]; } }
        public static bool Mute { get { return B.mute; } }
        public static bool Pay(int n) { if (B.coins < n) return false; B.coins -= n; return true; }
        public static bool Owns(string gear) { return B.owned.Contains("," + gear + ","); }
        public static bool TakeGear(Gear g) { if (!Owns(g.id)) { if (!Pay(g.price)) return false; B.owned += g.id + ","; } B.gear = g.id; Write(); return true; }
        public static bool BuyFalcon(Species k, bool female, System.Random r) { if (B.falcons.Count >= Breed.Room || !Pay(k.price)) return false; B.falcons.Add(Breed.Wild(k.id, female, r)); B.current = B.falcons.Count - 1; Write(); return true; }
        /// Setting a falcon free. The last one always stays.
        public static bool Free(int i) { if (B.falcons.Count < 2 || i < 0 || i >= B.falcons.Count) return false; B.falcons.RemoveAt(i); B.current = Mathf.Clamp(B.current > i ? B.current - 1 : B.current, 0, B.falcons.Count - 1); Write(); return true; }
        /// Fifty coins once a day.
        public static int Gift() { string d = DateTime.Now.ToString("yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture); if (B.gift == d) return 0; B.gift = d; B.coins += 50; Write(); return 50; }
        static void Flown(int coins, int xp, int trust) { Falcon f = Mine; B.coins += coins; f.xp += xp; f.trust = Mathf.Clamp(f.trust + trust, 0, 100); B.flights++; if (B.hasEgg && B.eggLeft > 0) B.eggLeft--; B.taught = true; }
        /// Ends a race. Place counts from 0. Returns the coins won.
        public static int Raced(int c, int place, float time, int hit)
        {
            Course k = Data.Courses[c]; int coins = Mathf.RoundToInt(k.prize * new[] { 1f, .6f, .35f, .15f }[Mathf.Clamp(place, 0, 3)]) + hit; Flown(coins, new[] { 40, 28, 20, 14 }[Mathf.Clamp(place, 0, 3)], 1);
            if (place < 3) B.stars[c] = Mathf.Max(B.stars[c], 3 - place); if (B.best[c] <= 0 || time < B.best[c]) B.best[c] = time; if (place < 2 && B.open < c + 2 && c + 1 < Data.Courses.Length) B.open = c + 2; Write(); return coins;
        }
        public static int Lured(int n) { int coins = Mathf.Min(70, n * 7); Flown(coins, 10 + Mathf.Min(40, n * 5), Mathf.Min(8, 1 + n)); B.lureBest = Mathf.Max(B.lureBest, n); Write(); return coins; }
    }
}
