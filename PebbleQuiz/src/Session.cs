using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace PebbleQuiz
{
    /// <summary>The rules of one round. Has no drawing code, so it is easy to test.</summary>
    public class QuizSession
    {
        public readonly Topic Topic;
        public readonly int Level;          // 1 to 3
        public readonly List<Question> Questions;
        public readonly bool?[] Results;    // null = not answered yet
        public bool[] Removed = new bool[4];
        public int Index, Score, Streak, BestStreak, Hints = 3, Chosen = -1, LastPoints;
        public bool Answered;

        public QuizSession(Topic topic, int level, List<Question> questions)
        { Topic = topic; Level = level; Questions = questions; Results = new bool?[questions.Count]; }

        public Question Current { get { return Questions[Index]; } }
        public bool IsLast { get { return Index == Questions.Count - 1; } }
        public bool Finished { get { return Answered && IsLast; } }

        public int CorrectCount
        {
            get { int n = 0; foreach (bool? r in Results) if (r == true) n++; return n; }
        }

        /// <summary>Pass -1 when time runs out.</summary>
        public bool Answer(int option)
        {
            if (Answered || (option >= 0 && Removed[option])) return false;
            Answered = true;
            Chosen = option;
            bool ok = option == Current.Correct;
            Results[Index] = ok;
            LastPoints = 0;
            if (ok)
            {
                Streak++;
                BestStreak = Math.Max(BestStreak, Streak);
                LastPoints = 100 + Math.Min(Streak - 1, 5) * 10;
                Score += LastPoints;
            }
            else Streak = 0;
            return ok;
        }

        public bool UseHint(Random r)
        {
            if (Answered || Hints <= 0 || Array.IndexOf(Removed, true) >= 0) return false;
            Hints--;
            int left = 2;
            while (left > 0)
            {
                int i = r.Next(4);
                if (i != Current.Correct && !Removed[i]) { Removed[i] = true; left--; }
            }
            return true;
        }

        public bool Next()
        {
            if (!Answered || IsLast) return false;
            Index++;
            Answered = false; Chosen = -1; Removed = new bool[4];
            return true;
        }

        public int Stars { get { return StarsFor(CorrectCount, Questions.Count); } }
        public static int StarsFor(int right, int total)
        { return right * 10 >= total * 9 ? 3 : right * 10 >= total * 7 ? 2 : right * 10 >= total * 4 ? 1 : 0; }
    }

    /// <summary>Progress and settings, kept in a small text file on this computer only.</summary>
    public class SaveData
    {
        public const int StarsPerSticker = 3;
        public static readonly string[] Stickers = {
            "teddy-bear","cupcake","rocket","unicorn","t-rex","rainbow","racing-car","parrot",
            "robot","crown","mermaid","ghost","castle","violin","peacock","magic-wand",
            "flying-saucer","dragon-face","carousel-horse","gem-stone","desert-island","fairy","ferris-wheel","trophy" };

        public bool Music = true, Sounds = true, ReadAloud = true, Timer = false, FullScreen = false;
        public string Language = "";      // empty until the player picks one
        readonly Dictionary<string, int> stars = new Dictionary<string, int>();
        readonly Dictionary<string, int> best = new Dictionary<string, int>();
        readonly string path;

        public SaveData(string file) { path = file; Load(); }

        public static string DefaultPath()
        {
            return Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PebbleQuizGarden"), "save.txt");
        }

        static string Key(string topic, int level) { return topic + "." + level; }
        static int Get(Dictionary<string, int> d, string k) { int v; return d.TryGetValue(k, out v) ? v : 0; }
        public int StarsFor(string topic, int level) { return Get(stars, Key(topic, level)); }
        public int BestFor(string topic, int level) { return Get(best, Key(topic, level)); }
        public int StarsFor(string topic) { return StarsFor(topic, 1) + StarsFor(topic, 2) + StarsFor(topic, 3); }

        public int TotalStars { get { int n = 0; foreach (int v in stars.Values) n += v; return n; } }
        public int StickerCount { get { return Math.Min(Stickers.Length, TotalStars / StarsPerSticker); } }

        /// <summary>Stores a finished round. Returns true for a new best score.</summary>
        public bool Record(string topic, int level, int gotStars, int score)
        {
            string k = Key(topic, level);
            bool isBest = score > Get(best, k);
            if (isBest) best[k] = score;
            stars[k] = Math.Max(Get(stars, k), gotStars);
            Save();
            return isBest;
        }

        public void ResetProgress() { stars.Clear(); best.Clear(); Save(); }

        void Load()
        {
            try
            {
                if (path == null || !File.Exists(path)) return;
                foreach (string line in File.ReadAllLines(path))
                {
                    int eq = line.IndexOf('='), v;
                    if (line.StartsWith("language=") && L.Known(line.Substring(9))) { Language = line.Substring(9); continue; }
                    if (eq < 1 || !int.TryParse(line.Substring(eq + 1), NumberStyles.Integer, CultureInfo.InvariantCulture, out v)) continue;
                    string k = line.Substring(0, eq);
                    if (k == "music") Music = v != 0;
                    else if (k == "sounds") Sounds = v != 0;
                    else if (k == "readaloud") ReadAloud = v != 0;
                    else if (k == "timer") Timer = v != 0;
                    else if (k == "fullscreen") FullScreen = v != 0;
                    else if (k.StartsWith("stars.") && Known(k.Substring(6))) stars[k.Substring(6)] = Math.Max(0, Math.Min(3, v));
                    else if (k.StartsWith("best.") && Known(k.Substring(5))) best[k.Substring(5)] = Math.Max(0, v);
                }
            }
            catch (Exception) { /* A damaged or locked file must never stop the game. */ }
        }

        static bool Known(string k)
        {
            foreach (Topic t in Topic.All) for (int l = 1; l <= 3; l++) if (k == Key(t.Id, l)) return true;
            return false;
        }

        public void Save()
        {
            if (path == null) return;
            try
            {
                List<string> o = new List<string>();
                o.Add("music=" + (Music ? 1 : 0)); o.Add("sounds=" + (Sounds ? 1 : 0));
                o.Add("readaloud=" + (ReadAloud ? 1 : 0)); o.Add("timer=" + (Timer ? 1 : 0));
                if (Language != "") o.Add("language=" + Language);
                o.Add("fullscreen=" + (FullScreen ? 1 : 0));
                foreach (KeyValuePair<string, int> p in stars) o.Add("stars." + p.Key + "=" + p.Value);
                foreach (KeyValuePair<string, int> p in best) o.Add("best." + p.Key + "=" + p.Value);
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                string tmp = path + ".new";
                File.WriteAllLines(tmp, o.ToArray());
                if (File.Exists(path)) File.Delete(path);
                File.Move(tmp, path);
            }
            catch (Exception) { }
        }
    }
}
