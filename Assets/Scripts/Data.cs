using System;
using System.Collections.Generic;
using UnityEngine;

namespace Namoos
{
    public class Species { public string id, name; public int speed, stamina, agility, price; }
    public class Course
    {
        public string id, name, hint, mood; public int seed, rings, prize; public float radius, dunes, mesa, sea, green, rival; public bool fort, camp, village, hunt; public string land, camp3, birds; public float wide = 1, grit, snow, peaks, lat, lon; public int plants, cost;
        public Color sandLow, sandHigh, rock;
    }
    public class Gear { public string id, name; public int price; public Color main, trim; }

    /// Our own vehicles; no real maker, model or badge.
    public class Ride { public string id, name, hint; public int price, power, grip, springs, shape; }
    [Serializable] public class Tune { public string id = ""; public int engine, tyres, springs, color, lift, rims, stripe = 1, front, rack = 1, roof = -1; public bool noLights, snorkel, pipes; }
    public class Quest { public string text, on; public int need, coins; }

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
    public class Bag { public int version = 1, coins = 150, current, open = 1, eggLeft, flights; public bool hasEgg, taught, mute, invert, noAssist, noBuzz, met; public string gift = "", gear = "sand", owned = ",sand,"; public Falcon egg = new Falcon(); public List<Falcon> falcons = new List<Falcon>(); public float[] best = new float[8]; public int[] stars = new int[8]; public int lureBest, quest, questDone; public string ride = "shadid", rides = ",shadid,"; public List<Tune> tunes = new List<Tune>(); public string trips = ",deira,syria,"; public int wrap, cloth, robe, face; public bool noAgal, full; public int[] caught = new int[3]; }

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
        /// The open village and the dunes around it.
        public static readonly Course Deira = new Course { id = "deira", name = "الديرة", hint = "", mood = "day", seed = 64, rings = 0, radius = 330, dunes = 21, village = true, sandLow = Hex(0xD98E55), sandHigh = Hex(0xF3C48D), rock = Hex(0xBE845A) };
        /// Hunting grounds that falconers really travel to. Coordinates are the middle of the area, to about half a degree; the ground is ours unless real heights were imported (menu Namoos > 7).
        /// birds: p pigeon, s sandgrouse, h houbara raised on farms, one letter for each flock.
        public static readonly Course[] Grounds =
        {
            Deira,
            new Course { id = "syria", name = "الجزيرة السورية", land = "شمال شرق سوريا", hint = "سهوب خضرا وقباب طين", lat = 36.3f, lon = 40.4f, mood = "day", seed = 101, radius = 330, dunes = 13, wide = 1.7f, grit = .5f, green = .7f, plants = 2, hunt = true, camp3 = "domes", birds = "spsp", cost = 0, sandLow = Hex(0xB98F5E), sandHigh = Hex(0xD9BE88), rock = Hex(0x9C7F62) },
            new Course { id = "samawa", name = "بادية السماوة", land = "جنوب العراق", hint = "أرض حصى مفتوحة وعجاج", lat = 30.4f, lon = 44.6f, mood = "haze", seed = 113, radius = 340, dunes = 9, wide = 1.5f, grit = 1, plants = 1, hunt = true, camp3 = "tents", birds = "hsps", cost = 100, sandLow = Hex(0xC79E70), sandHigh = Hex(0xE4CBA0), rock = Hex(0xA58B6E) },
            new Course { id = "quarter", name = "الربع الخالي", land = "الجزيرة العربية", hint = "أعلى كثبان وأصعب تطعيس", lat = 20.0f, lon = 50.0f, mood = "sunset", seed = 127, radius = 350, dunes = 62, wide = 2.3f, plants = 0, hunt = true, camp3 = "tents", birds = "hsss", cost = 150, sandLow = Hex(0xCB6D3A), sandHigh = Hex(0xF0A565), rock = Hex(0xB0623C) },
            new Course { id = "kyzyl", name = "صحراء قزلقوم", land = "أوزبكستان", hint = "رمل أحمر وشجيرات غضا", lat = 41.8f, lon = 64.5f, mood = "day", seed = 139, radius = 330, dunes = 17, wide = 1.2f, grit = .3f, plants = 1, hunt = true, camp3 = "yurts", birds = "hhsp", cost = 250, sandLow = Hex(0xB96F49), sandHigh = Hex(0xDDA06D), rock = Hex(0x8F6A58) },
            new Course { id = "betpak", name = "بتباك دالا", land = "كازاخستان", hint = "سهوب باردة وبقايا ثلج", lat = 46.0f, lon = 70.0f, mood = "winter", seed = 151, radius = 350, dunes = 10, wide = 2, grit = .6f, snow = 1, plants = 2, peaks = .4f, hunt = true, camp3 = "yurts", birds = "hhss", cost = 350, sandLow = Hex(0xA58C63), sandHigh = Hex(0xCDB98A), rock = Hex(0x857866) },
            new Course { id = "kharan", name = "صحراء خاران", land = "بلوشستان، باكستان", hint = "رمل تحت جبال عالية", lat = 28.6f, lon = 65.4f, mood = "haze", seed = 163, radius = 320, dunes = 22, wide = 1.3f, grit = .5f, plants = 1, peaks = 1, hunt = true, camp3 = "mud", birds = "hsph", cost = 350, sandLow = Hex(0xBF9566), sandHigh = Hex(0xE2C190), rock = Hex(0x7F6552) },
            new Course { id = "missour", name = "هضاب ميسور", land = "شرق المغرب", hint = "هضاب صخرية وحلفا وقصبة", lat = 33.0f, lon = -4.0f, mood = "sunset", seed = 177, radius = 330, dunes = 9, wide = 1.6f, mesa = 46, grit = .7f, plants = 2, peaks = .7f, hunt = true, camp3 = "kasbah", birds = "shps", cost = 450, sandLow = Hex(0xB9794E), sandHigh = Hex(0xDDAA78), rock = Hex(0x9E5B3F) }
        };
        public static readonly string[] Birds = { "حمام", "قطا", "حبارى إكثار" }, Wraps = { "رسمية", "نسفة", "مرفوعة", "عصابة", "لثام" }, Cloths = { "بيضا", "شماغ أحمر", "شماغ أسود", "صحراوي" }, Robes = { "أبيض", "بيج", "بني", "رمادي" };
        public static readonly Ride[] Rides =
        {
            new Ride { id = "shadid", name = "شديد", hint = "شاص بر، غمارة وحدة", price = 0, power = 50, grip = 52, springs = 56, shape = 0 },
            new Ride { id = "haiba", name = "هيبة", hint = "جيب كبير وثابت", price = 700, power = 66, grip = 60, springs = 50, shape = 1 },
            new Ride { id = "rahhal", name = "رحّال", hint = "شاص غمارتين للتطعيس", price = 1300, power = 78, grip = 66, springs = 72, shape = 2 }
        };
        public static readonly int[] TuneCost = { 120, 260, 480 };
        public static readonly Color[] Paints = { Hex(0xF4EFE3), Hex(0xCFB083), Hex(0x7A1433), Hex(0x2C5D73), Hex(0x3C4B34), Hex(0x24242A), Hex(0xB8BCC0), Hex(0xC2281E), Hex(0xE8A91C), Hex(0x8FB3C4), Hex(0x7C5A3A), Hex(0x5B6B4A) };
        public static readonly Quest[] Quests =
        {
            new Quest { text = "امشِ لسيارتك واركبها", on = "car", need = 1, coins = 30 }, new Quest { text = "طعّس على الكثبان", on = "drive", need = 350, coins = 40 }, new Quest { text = "انزل وأطلق صقرك من إيدك", on = "release", need = 1, coins = 30 }, new Quest { text = "المقناص: صيد 3 طيور", on = "catch", need = 3, coins = 80 }, new Quest { text = "رجّع صقرك لإيدك", on = "back", need = 1, coins = 40 },
            new Quest { text = "زور سوق الصقور", on = "market", need = 1, coins = 40 }, new Quest { text = "طوّر سيارتك بالكراج", on = "tune", need = 1, coins = 60 }, new Quest { text = "سافر لمقناص خارج الديرة", on = "travel", need = 1, coins = 60 }, new Quest { text = "احصل على الناموس بأي سباق", on = "win", need = 1, coins = 100 }, new Quest { text = "المقناص: صيد 5 طيور", on = "catch", need = 5, coins = 60 }
        };
        public static Ride RideOf(string id) { foreach (Ride r in Rides) if (r.id == id) return r; return Rides[0]; }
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
                if (bag.best == null || bag.best.Length < 8) bag.best = new float[8]; if (bag.stars == null || bag.stars.Length < 8) bag.stars = new int[8]; if (bag.tunes == null) bag.tunes = new List<Tune>(); if (string.IsNullOrEmpty(bag.ride)) bag.ride = "shadid"; if (string.IsNullOrEmpty(bag.rides)) bag.rides = ",shadid,"; if (string.IsNullOrEmpty(bag.trips)) bag.trips = ",deira,syria,"; if (bag.caught == null || bag.caught.Length < 3) bag.caught = new int[3]; bag.current = Mathf.Clamp(bag.current, 0, bag.falcons.Count - 1); return bag;
            }
        }
        public static void Write() { PlayerPrefs.SetString(Key, JsonUtility.ToJson(B)); PlayerPrefs.Save(); }
        public static Falcon Mine { get { return B.falcons[B.current]; } }
        public static bool Mute { get { return B.mute; } }
        public static bool Pay(int n) { if (B.coins < n) return false; B.coins -= n; return true; }
        public static bool Owns(string gear) { return B.owned.Contains("," + gear + ","); }
        public static bool TakeGear(Gear g) { if (!Owns(g.id)) { if (!Pay(g.price)) return false; B.owned += g.id + ","; } B.gear = g.id; Write(); return true; }
        public static bool BuyFalcon(Species k, bool female, System.Random r) { if (B.falcons.Count >= Breed.Room || !Pay(k.price)) return false; B.falcons.Add(Breed.Wild(k.id, female, r)); B.current = B.falcons.Count - 1; Write(); return true; }
        public static bool HasRide(string id) { return B.rides.Contains("," + id + ","); }
        public static Tune TuneOf(string id) { foreach (Tune t in B.tunes) if (t.id == id) return t; Tune n = new Tune { id = id, color = id == "haiba" ? 3 : id == "rahhal" ? 1 : 0 }; B.tunes.Add(n); return n; }
        public static bool TakeRide(Ride r) { if (!HasRide(r.id)) { if (!Pay(r.price)) return false; B.rides += r.id + ","; } B.ride = r.id; Write(); return true; }
        /// part: 0 engine, 1 tyres, 2 springs. Three steps each.
        public static int Level(Tune t, int part) { return part == 0 ? t.engine : part == 1 ? t.tyres : t.springs; }
        public static bool Upgrade(string ride, int part) { Tune t = TuneOf(ride); int l = Level(t, part); if (l > 2 || !HasRide(ride) || !Pay(Data.TuneCost[l])) return false; if (part == 0) t.engine++; else if (part == 1) t.tyres++; else t.springs++; Happen("tune"); Write(); return true; }
        /// Something happened that a task may be waiting for. Returns the coins when the task ends, otherwise 0. The last task repeats.
        public static int Happen(string what, int n = 1) { Quest q = Data.Quests[Mathf.Clamp(B.quest, 0, Data.Quests.Length - 1)]; if (q.on != what) return 0; B.questDone += n; if (B.questDone < q.need) return 0; B.questDone = 0; B.coins += q.coins; if (B.quest < Data.Quests.Length - 1) B.quest++; Write(); return q.coins; }
        public static bool Been(string id) { return B.full || B.trips.Contains("," + id + ","); }
        public static bool Travel(Course c) { if (!Been(c.id)) { if (!Pay(c.cost)) return false; B.trips += c.id + ","; } if (c.hunt) Happen("travel"); Write(); return true; }
        public static readonly int[] Worth = { 6, 10, 20 };
        public static void Caught(int kind) { B.coins += Worth[kind]; B.caught[kind]++; Falcon f = Mine; f.xp += 5 + kind * 4; f.trust = Mathf.Min(100, f.trust + 1); Write(); }
        /// Setting a falcon free. The last one always stays.
        public static bool Free(int i) { if (B.falcons.Count < 2 || i < 0 || i >= B.falcons.Count) return false; B.falcons.RemoveAt(i); B.current = Mathf.Clamp(B.current > i ? B.current - 1 : B.current, 0, B.falcons.Count - 1); Write(); return true; }
        /// Fifty coins once a day.
        public static int Gift() { string d = DateTime.Now.ToString("yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture); if (B.gift == d) return 0; B.gift = d; B.coins += 50; Write(); return 50; }
        static void Flown(int coins, int xp, int trust) { Falcon f = Mine; B.coins += coins; f.xp += xp; f.trust = Mathf.Clamp(f.trust + trust, 0, 100); B.flights++; if (B.hasEgg && B.eggLeft > 0) B.eggLeft--; B.taught = true; }
        /// Ends a race. Place counts from 0. Returns the coins won.
        public static int Raced(int c, int place, float time, int hit)
        {
            Course k = Data.Courses[c]; int coins = Mathf.RoundToInt(k.prize * new[] { 1f, .6f, .35f, .15f }[Mathf.Clamp(place, 0, 3)]) + hit; Flown(coins, new[] { 40, 28, 20, 14 }[Mathf.Clamp(place, 0, 3)], 1);
            if (place == 0) Happen("win"); if (place < 3) B.stars[c] = Mathf.Max(B.stars[c], 3 - place); if (B.best[c] <= 0 || time < B.best[c]) B.best[c] = time; if (place < 2 && B.open < c + 2 && c + 1 < Data.Courses.Length) B.open = c + 2; Write(); return coins;
        }
        public static int Lured(int n) { int coins = Mathf.Min(70, n * 7); Flown(coins, 10 + Mathf.Min(40, n * 5), Mathf.Min(8, 1 + n)); B.lureBest = Mathf.Max(B.lureBest, n); Write(); return coins; }
    }
}
