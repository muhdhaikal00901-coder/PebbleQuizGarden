using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace PebbleQuiz
{
    /// <summary>One multiple choice question. Options starting with ':' are pictures.</summary>
    public class Question
    {
        public string Prompt;
        public string Picture;          // icon name or null
        public int PictureCount = 1;    // used by counting questions
        public string[] Options;
        public int Correct;
        public string Fact;
        public int Level;

        public bool PictureOptions { get { return Options[0].StartsWith(":"); } }
        public string RightAnswer { get { return Options[Correct]; } }
    }

    public class Topic
    {
        public string Id, Icon;
        public string Name { get { return L.T(Id); } }
        public uint Color, Dark;
        public Topic(string id, string icon, uint color, uint dark)
        { Id = id; Icon = icon; Color = color; Dark = dark; }

        // To add a topic: add a line here and a data/<language>/<id>.txt files with the same id.
        public static readonly Topic[] All =
        {
            new Topic("animals", "lion", 0xF08A24, 0xB85F0C),
            new Topic("shapes", "artist-palette", 0xD6437F, 0x9E2457),
            new Topic("count", "lady-beetle", 0x2E9C5B, 0x1C6F3E),
            new Topic("sums", "abacus", 0x2580C3, 0x155A8D),
            new Topic("space", "rocket", 0x5A4BB5, 0x3C3088),
            new Topic("body", "tooth", 0x16918A, 0x0B6660),
            new Topic("food", "strawberry", 0xDB4B40, 0xA02C23),
            new Topic("words", "open-book", 0x8A4FBF, 0x63338F),
        };
        public static string LevelName(int level) { return L.T("lv" + level); }
        public static string LevelAges(int level) { return L.F("ages", level * 2 + 2, level * 2 + 3); }
    }

    public static class Res
    {
        public static Stream Open(string name)
        {
            Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream(name);
            if (s == null) throw new FileNotFoundException("Missing game file: " + name);
            return s;
        }
    }

    public class QuestionBank
    {
        public const int RoundLength = 10;
        readonly Random rnd;
        readonly Dictionary<string, List<Question>> written = new Dictionary<string, List<Question>>();
        readonly Dictionary<string, HashSet<string>> seen = new Dictionary<string, HashSet<string>>();

        public QuestionBank(Random r) { rnd = r; Load(); }

        /// <summary>Reads the questions for the current language. The Words topic teaches English, so it is always English.</summary>
        public void Load()
        {
            written.Clear(); seen.Clear();
            foreach (Topic t in Topic.All)
                if (!NumberMaker.Handles(t.Id))
                {
                    bool google = L.FromGoogle != null && t.Id != "words";
                    using (StreamReader sr = new StreamReader(Res.Open("data." + (t.Id == "words" ? "en" : google ? "google" : L.Code) + "." + t.Id + ".txt")))
                        written[t.Id] = Parse(sr.ReadToEnd(), t.Id);
                    if (google) written[t.Id] = Translated(written[t.Id]);
                }
        }

        /// <summary>Google translates each text alone, so two answers can come out the same. Those questions are left out.</summary>
        static List<Question> Translated(List<Question> english)
        {
            int[] left = new int[4];
            foreach (Question q in english) left[q.Level]++;
            List<Question> good = new List<Question>();
            foreach (Question q in english)
            {
                string[] o = new string[4]; HashSet<string> different = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < 4; i++) { o[i] = L.Translate(q.Options[i]); different.Add(o[i].Trim()); }
                if (different.Count < 4) { if (left[q.Level] > RoundLength) { left[q.Level]--; continue; } o = q.Options; }
                q.Prompt = L.Translate(q.Prompt); q.Fact = L.Translate(q.Fact); q.Options = o; good.Add(q);
            }
            return good;
        }

        public List<Question> Written(string topic) { return written[topic]; }

        public static List<Question> Parse(string text, string where)
        {
            List<Question> list = new List<Question>();
            string[] lines = text.Replace("\r", "").Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.Length == 0 || line[0] == '#') continue;
                string[] p = line.Split('|');
                int level;
                if (p.Length != 8 || !int.TryParse(p[0], out level) || level < 1 || level > 3)
                    throw new InvalidDataException(where + ".txt line " + (i + 1) + " is not a valid question.");
                Question q = new Question();
                q.Level = level;
                q.Prompt = p[1];
                q.Picture = p[2].StartsWith(":") ? p[2].Substring(1) : null;
                q.Options = new string[] { p[3], p[4], p[5], p[6] };
                q.Fact = p[7];
                list.Add(q);
            }
            return list;
        }

        /// <summary>Picks a fresh round, using questions the child has not just seen first.</summary>
        public List<Question> MakeRound(string topic, int level)
        {
            List<Question> round;
            if (NumberMaker.Handles(topic)) round = new NumberMaker(rnd).MakeRound(topic, level, RoundLength);
            else
            {
                string key = topic + level;
                if (!seen.ContainsKey(key)) seen[key] = new HashSet<string>();
                HashSet<string> done = seen[key];
                List<Question> fresh = new List<Question>(), old = new List<Question>();
                foreach (Question q in written[topic])
                    if (q.Level == level) (done.Contains(Id(q)) ? old : fresh).Add(q);
                Shuffle(fresh); Shuffle(old);
                if (fresh.Count < RoundLength) done.Clear();
                fresh.AddRange(old);
                round = fresh.GetRange(0, Math.Min(RoundLength, fresh.Count));
                foreach (Question q in round) done.Add(Id(q));
                Shuffle(round);
            }
            List<Question> result = new List<Question>();
            foreach (Question q in round) result.Add(ShuffleOptions(q));
            return result;
        }

        static string Id(Question q) { return q.Prompt + q.Picture + q.Options[0]; }

        Question ShuffleOptions(Question q)
        {
            Question c = new Question();
            c.Prompt = q.Prompt; c.Picture = q.Picture; c.PictureCount = q.PictureCount; c.Fact = q.Fact; c.Level = q.Level;
            List<string> o = new List<string>(q.Options);
            Shuffle(o);
            c.Options = o.ToArray();
            c.Correct = o.IndexOf(q.Options[q.Correct]);
            return c;
        }

        void Shuffle<T>(List<T> l)
        {
            for (int i = l.Count - 1; i > 0; i--)
            {
                int j = rnd.Next(i + 1);
                T t = l[i]; l[i] = l[j]; l[j] = t;
            }
        }
    }

    /// <summary>Makes endless Counting and Sums questions.</summary>
    public class NumberMaker
    {
        static readonly string[] Things = { "red-apple", "lady-beetle", "strawberry", "star", "fish", "duck", "balloon", "cookie" };
        readonly Random r;
        public NumberMaker(Random rnd) { r = rnd; }
        public static bool Handles(string topic) { return topic == "count" || topic == "sums"; }

        public List<Question> MakeRound(string topic, int level, int n)
        {
            List<Question> list = new List<Question>();
            HashSet<string> used = new HashSet<string>();
            int guard = 0;
            while (list.Count < n && guard++ < 5000)
            {
                Question q = topic == "count" ? Counting(level, list.Count) : Sum(level, list.Count);
                q.Level = level;
                if (used.Add(q.Prompt + q.PictureCount)) list.Add(q);
            }
            return list;
        }

        int Next(int lo, int hi) { return r.Next(lo, hi + 1); }

        Question Counting(int level, int slot)
        {
            int kind = slot % 3;
            if (level == 1)
            {
                if (kind != 2) return CountThings(Next(1, 10));
                int a = Next(1, 9);
                return Num(L.F("n.after", a), a + 1, L.F("n.afterF", a, a + 1), 1, 1);
            }
            if (level == 2)
            {
                if (kind == 0) return CountThings(Next(8, 16));
                if (kind == 1)
                {
                    int a = Next(10, 49);
                    if (r.Next(2) == 0) return Num(L.F("n.before", a), a - 1, L.F("n.beforeF", a, a - 1), 1, 0);
                    return Num(L.F("n.between", a, a + 2), a + 1, a + ", " + (a + 1) + ", " + (a + 2) + ".", 2, 0);
                }
                List<int> v = new List<int>(Distinct(4, 10, 60));
                v.Sort();
                bool big = r.Next(2) == 0;
                int right = big ? v[3] : v[0];
                v.Remove(right);
                return Pick(L.T(big ? "n.big" : "n.small"), L.F(big ? "n.bigF" : "n.smallF", right), right, v[0], v[1], v[2]);
            }
            if (kind == 0)
            {
                int[] steps = { 2, 3, 4, 5, 10, 100 };
                int st = steps[r.Next(steps.Length)], from = st * Next(1, 6);
                return Num(L.T("n.next") + "  " + from + ", " + (from + st) + ", " + (from + 2 * st) + ", ...", from + 3 * st, L.F("n.nextF", st), st, 0);
            }
            if (kind == 1)
            {
                int a = Next(2, 9), b = Next(1, 9);
                if (a == b) b = b == 9 ? 1 : b + 1;
                bool tens = r.Next(2) == 0;
                int n = a * 10 + b;
                return Num(L.F(tens ? "n.tens" : "n.ones", n), tens ? a : b, L.F("n.placeF", n, a, b), 1, 0);
            }
            bool even = r.Next(2) == 0;
            int e = Next(5, 45) * 2 + (even ? 0 : 1);
            return Pick(L.T(even ? "n.even" : "n.odd"), L.T(even ? "n.evenF" : "n.oddF"), e, e + 1, e - 1, e + 3);
        }

        Question Pick(string prompt, string fact, int right, int w1, int w2, int w3)
        {
            Question q = new Question();
            q.Prompt = prompt; q.Fact = fact;
            q.PictureCount = right;     // keeps repeats of this prompt apart; no picture is shown
            q.Options = new string[] { right.ToString(), w1.ToString(), w2.ToString(), w3.ToString() };
            return q;
        }

        Question CountThings(int n)
        {
            int i = r.Next(Things.Length);
            Question q = Num(L.F("n.count", L.List("things")[i]), n, L.F("n.countF", n), 1, 1);
            q.Picture = Things[i];
            q.PictureCount = n;
            return q;
        }

        static string Sum3(int a, string op, int b, int c) { return a + " " + op + " " + b + " = " + c; }

        Question Sum(int level, int slot)
        {
            int a, b;
            if (level == 1)
            {
                if (slot % 3 != 2)
                {
                    a = Next(1, 6); b = Next(1, 10 - Math.Max(a, 5));
                    return Num(a + " + " + b + " = ?", a + b, L.F("s.add", a, b, Sum3(a, "+", b, a + b)), 1, 0);
                }
                a = Next(2, 9); b = Next(1, a - 1);
                return Num(a + " − " + b + " = ?", a - b, L.F("s.sub", a, b, Sum3(a, "−", b, a - b)), 1, 0);
            }
            if (level == 2)
            {
                if (slot % 3 == 0)
                {
                    a = Next(6, 15); b = Next(3, Math.Max(3, 20 - a));
                    return Num(a + " + " + b + " = ?", a + b, L.F("s.swap", Sum3(a, "+", b, a + b), b + " + " + a), 1, 0);
                }
                if (slot % 3 == 1)
                {
                    a = Next(11, 20); b = Next(2, 9);
                    return Num(a + " − " + b + " = ?", a - b, L.F("s.check", Sum3(a - b, "+", b, a)), 1, 0);
                }
                a = Next(2, 10); b = Next(2, 9);
                return Num(a + " + ? = " + (a + b), b, L.F("s.miss", a, a + b, b), 1, 0);
            }
            if (slot % 3 == 0)
            {
                a = Next(2, 10); b = Next(2, 10);
                return Num(a + " × " + b + " = ?", a * b, L.F("s.mul", a, b, a * b), a, 0);
            }
            if (slot % 3 == 1)
            {
                a = Next(2, 10); b = Next(2, 9);
                return Num((a * b) + " ÷ " + a + " = ?", b, L.F("s.div", Sum3(a, "×", b, a * b), Sum3(a * b, "÷", a, b)), 1, 0);
            }
            a = Next(12, 58); b = Next(11, 39);
            if (r.Next(2) == 0) return Num(a + " + " + b + " = ?", a + b, L.T("s.two"), 10, 0);
            int big2 = a + b;
            return Num(big2 + " − " + b + " = ?", a, L.F("s.check", Sum3(a, "+", b, big2)), 10, 0);
        }

        /// <summary>Right answer plus three different, believable wrong ones (never below min).</summary>
        Question Num(string prompt, int right, string fact, int step, int min)
        {
            List<string> o = new List<string>();
            o.Add(right.ToString());
            int[] off = { step, -step, 1, -1, 2, -2, 2 * step, 3, 4, 5 };
            int guard = 0;
            while (o.Count < 4)
            {
                int v = right + off[guard < 60 ? r.Next(Math.Min(off.Length, 7)) : guard % off.Length];
                guard++;
                if (v >= min && !o.Contains(v.ToString())) o.Add(v.ToString());
            }
            Question q = new Question();
            q.Prompt = prompt; q.Options = o.ToArray(); q.Fact = fact;
            return q;
        }

        int[] Distinct(int n, int lo, int hi)
        {
            List<int> l = new List<int>();
            while (l.Count < n) { int v = Next(lo, hi); if (!l.Contains(v)) l.Add(v); }
            return l.ToArray();
        }
    }
}
