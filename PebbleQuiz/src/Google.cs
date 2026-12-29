using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace PebbleQuiz
{
    /// <summary>Gets translations made by Google Translate, through the script in the google-translate folder.
    /// Each language is downloaded once and kept on this computer, so it also works offline afterwards.</summary>
    public class Google
    {
        public const string SettingsFile = "google-translate.txt";
        const int DaysBeforeUpdate = 14;
        public static string Address = "";
        public static string Folder;                // where downloaded languages are kept
        public static bool Ready { get { return Address != "" && Folder != null; } }

        static string version; static string[] texts;
        static void ReadTexts()
        {
            if (texts != null) return;
            using (StreamReader r = new StreamReader(Res.Open("data.google.texts.txt")))
            {
                string[] l = r.ReadToEnd().Replace("\r", "").TrimEnd('\n').Split('\n');
                version = l[0]; string[] t = new string[l.Length - 1]; Array.Copy(l, 1, t, 0, t.Length); texts = t;
            }
        }
        public static string[] Texts { get { ReadTexts(); return texts; } }

        /// <summary>Reads the script address from the settings file next to the game.</summary>
        public static void Setup(string gameFolder, string saveFolder)
        {
            Address = ""; Folder = Path.Combine(saveFolder, "languages");
            try
            {
                string f = Path.Combine(gameFolder, SettingsFile);
                if (File.Exists(f)) foreach (string line in File.ReadAllLines(f)) if (Allowed(line.Trim())) { Address = line.Trim(); return; }
            }
            catch (Exception) { }
        }

        /// <summary>Only Google's own script address is accepted (or this computer, for tests).</summary>
        public static bool Allowed(string s)
        {
            Uri u;
            if (s.StartsWith("#") || !Uri.TryCreate(s, UriKind.Absolute, out u)) return false;
            return (u.Scheme == "https" && u.Host == "script.google.com" && u.AbsolutePath.EndsWith("/exec")) || (u.Scheme == "http" && u.IsLoopback);
        }

        static string FileFor(string code) { return Path.Combine(Folder, code + ".txt"); }

        /// <summary>English text -> translation, or null if this language has not been downloaded.</summary>
        public static Dictionary<string, string> Saved(string code)
        {
            if (Folder == null) return null;
            try
            {
                ReadTexts();
                string f = FileFor(code);
                if (!File.Exists(f)) return null;
                string[] l = File.ReadAllLines(f);
                if (l.Length != texts.Length + 1 || l[0] != version) return null;
                Dictionary<string, string> d = new Dictionary<string, string>();
                for (int i = 0; i < texts.Length; i++) d[texts[i]] = Fits(texts[i], l[i + 1]) ? l[i + 1] : texts[i];
                return d;
            }
            catch (Exception) { return null; }
        }

        public static bool IsFresh(string code)
        {
            try { return Saved(code) != null && (DateTime.UtcNow - File.GetLastWriteTimeUtc(FileFor(code))).TotalDays < DaysBeforeUpdate; }
            catch (Exception) { return false; }
        }

        /// <summary>A usable translation is not empty and keeps the same {0} blanks.</summary>
        public static bool Fits(string english, string s)
        {
            if (s.Trim().Length == 0 || s.IndexOf('|') >= 0) return false;
            for (int i = 0; i < 4; i++) if (english.Contains("{" + i + "}") != s.Contains("{" + i + "}")) return false;
            return true;
        }

        // ---- one download ----
        public enum State { Working, Done, Failed }
        readonly string code, askFor;
        volatile State state = State.Working;
        volatile bool stop;
        volatile int have, total = 1;
        public string Error = "";
        public State Now { get { return state; } }
        public float Progress { get { return have / (float)total; } }
        public void Cancel() { stop = true; }

        public Google(string language)
        {
            code = language; askFor = language == "zh" ? "zh-CN" : language;
            Thread t = new Thread(Run); t.IsBackground = true; t.Start();
        }

        void Run()
        {
            try
            {
                ReadTexts();
                try { ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072; } catch (Exception) { }     // TLS 1.2
                List<string> all = new List<string>(); all.Add(version);
                for (int p = 0; p < total; p++)
                {
                    string[] l = Ask(p);
                    string[] h = l[0].Split(' ');
                    if (h.Length != 4 || h[0] != "PEBBLE" || h[1] != version || h[2] != p.ToString()) throw new InvalidDataException(l[0]);
                    total = Math.Max(1, Math.Min(500, int.Parse(h[3])));
                    for (int i = 1; i < l.Length; i++) all.Add(l[i]);
                    have = p + 1;
                }
                if (all.Count != texts.Length + 1) throw new InvalidDataException("The translation is not complete.");
                if (stop) return;
                Directory.CreateDirectory(Folder);
                string f = FileFor(code), tmp = f + ".new";
                File.WriteAllLines(tmp, all.ToArray(), new UTF8Encoding(false));
                if (File.Exists(f)) File.Delete(f);
                File.Move(tmp, f);
                state = State.Done;
            }
            catch (Exception e) { Error = e.Message; state = State.Failed; }
        }

        string[] Ask(int part)
        {
            string url = Address + "?lang=" + askFor + "&v=" + version + "&part=" + part;
            for (int attempt = 1; ; attempt++)
            {
                if (stop) throw new OperationCanceledException();
                try
                {
                    HttpWebRequest q = (HttpWebRequest)WebRequest.Create(url);
                    q.Timeout = q.ReadWriteTimeout = 120000;       // the very first translation of a language is slow
                    q.UserAgent = "PebbleQuizGarden/" + Program.Version;
                    using (WebResponse a = q.GetResponse()) using (StreamReader r = new StreamReader(a.GetResponseStream(), Encoding.UTF8))
                    {
                        string s = r.ReadToEnd().Replace("\r", "");
                        if (!s.StartsWith("PEBBLE ")) throw new InvalidDataException(s.StartsWith("ERROR") ? s : "This address did not answer like the Pebble script.");
                        return s.Split('\n');
                    }
                }
                catch (Exception) { if (attempt == 3 || stop) throw; Thread.Sleep(1200 * attempt); }
            }
        }
    }
}
