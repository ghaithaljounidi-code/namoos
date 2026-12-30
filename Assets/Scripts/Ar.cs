namespace Namoos
{
    /// Joins Arabic letters and puts them in drawing order, because the old Text component does not.
    public static class Ar
    {
        const string L = "ءآأؤإئابةتثجحخدذرزسشصضطظعغفقكلمنهوىي", NoNext = "ءآأؤإاةدذرزوى";
        static readonly int[] F = { 0xFE80, 0xFE81, 0xFE83, 0xFE85, 0xFE87, 0xFE89, 0xFE8D, 0xFE8F, 0xFE93, 0xFE95, 0xFE99, 0xFE9D, 0xFEA1, 0xFEA5, 0xFEA9, 0xFEAB, 0xFEAD, 0xFEAF, 0xFEB1, 0xFEB5, 0xFEB9, 0xFEBD, 0xFEC1, 0xFEC5, 0xFEC9, 0xFECD, 0xFED1, 0xFED5, 0xFED9, 0xFEDD, 0xFEE1, 0xFEE5, 0xFEE9, 0xFEED, 0xFEEF, 0xFEF1 };
        static bool Is(char c) { return L.IndexOf(c) >= 0; }
        static bool Joins(char c) { return Is(c) && NoNext.IndexOf(c) < 0; }
        static bool Latin(char c) { return c >= '0' && c <= '9' || c >= 'A' && c <= 'Z' || c >= 'a' && c <= 'z'; }

        public static string Fix(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            bool any = false; foreach (char c in s) if (Is(c)) any = true; if (!any) return s;
            string[] lines = s.Split('\n'); for (int i = 0; i < lines.Length; i++) lines[i] = Line(lines[i]); return string.Join("\n", lines);
        }
        static string Line(string s)
        {
            System.Text.StringBuilder a = new System.Text.StringBuilder(), o = new System.Text.StringBuilder();
            foreach (char c in s) if (c < 0x64B || c > 0x652) a.Append(c); s = a.ToString();
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i]; if (!Is(c)) { o.Append(c); continue; }
                bool prev = i > 0 && Joins(s[i - 1]);
                if (c == 'ل' && i + 1 < s.Length) { int k = "آأإا".IndexOf(s[i + 1]); if (k >= 0) { o.Append((char)(new[] { 0xFEF5, 0xFEF7, 0xFEF9, 0xFEFB }[k] + (prev ? 1 : 0))); i++; continue; } }
                bool next = Joins(c) && i + 1 < s.Length && Is(s[i + 1]) && s[i + 1] != 'ء'; if (c == 'ء') prev = false;
                o.Append((char)(F[L.IndexOf(c)] + (prev ? (next ? 3 : 1) : (next ? 2 : 0))));
            }
            // reverse the line, but keep numbers and Latin words in reading order
            s = o.ToString(); o.Length = 0; int e = s.Length;
            while (e > 0)
            {
                int b = e - 1;
                if (Latin(s[b])) { while (b > 0 && (Latin(s[b - 1]) || b > 1 && ".,:/+-@".IndexOf(s[b - 1]) >= 0 && Latin(s[b - 2]))) b--; o.Append(s, b, e - b); }
                else { char c = s[b]; o.Append(c == '(' ? ')' : c == ')' ? '(' : c == '«' ? '»' : c == '»' ? '«' : c); }
                e = b;
            }
            return o.ToString();
        }
    }
}
