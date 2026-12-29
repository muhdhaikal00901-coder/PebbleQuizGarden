using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace PebbleQuiz
{
    /// <summary>Plain checks with no test framework. Pass a folder name to also save pictures of every screen.</summary>
    public static class Tests
    {
        static int passed, failed;
        static void Check(bool ok, string what) { if (ok) passed++; else { failed++; Console.WriteLine("FAILED: " + what); } }

        public static int Main(string[] a)
        {
            Languages(); L.Load("en"); Data(); Numbers(); Rules(); Saving(); Sound();
            Check(L.IsBuiltIn("ta") && !L.IsBuiltIn("vi") && !Google.Ready, "language list");
            Check(Google.Allowed("https://script.google.com/macros/s/abc/exec") && !Google.Allowed("https://script.google.com.evil.com/exec") && !Google.Allowed("http://script.google.com/macros/s/abc/exec") && !Google.Allowed("# https://script.google.com/x/exec"), "only the real Google address is used");
            Check(Google.Fits("Score {0}", "Điểm {0}") && !Google.Fits("Score {0}", "Điểm 0") && !Google.Fits("a", " "), "broken translations are noticed");
            Screens(a.Length > 0 ? a[0] : null);
            string server = Environment.GetEnvironmentVariable("PEBBLE_TEST_SERVER");
            if (server != null) Online(server, a.Length > 0 ? a[0] : null);
            Console.WriteLine(passed + " passed, " + failed + " failed");
            return failed == 0 ? 0 : 1;
        }

        static void Valid(Question q, string where)
        {
            string w = where + ": " + q.Prompt;
            Check(q.Options.Length == 4 && new HashSet<string>(q.Options).Count == 4, "4 different options, " + w);
            int pics = 0; foreach (string o in q.Options) { Check(o.Trim().Length > 0, "no empty option, " + w); if (o[0] == ':') { pics++; Picture(o.Substring(1), w); } }
            Check(pics == 0 || pics == 4, "options are all pictures or all words, " + w);
            if (q.Picture != null) Picture(q.Picture, w);
            Letters(q.Prompt + " " + q.Fact, w); foreach (string o in q.Options) if (o[0] != ':') Letters(o, w);
            Check(q.Fact.Length > 0 && q.Prompt.Length > 0, "has text, " + w);
        }
        static void Picture(string n, string w) { try { Res.Open("icon." + n + ".png").Dispose(); Check(true, ""); } catch (Exception) { Check(false, "picture " + n + " exists, " + w); } }

        static void Data()
        {
            QuestionBank b = new QuestionBank(new Random(1));
            foreach (string s in SaveData.Stickers) Picture(s, "sticker");
            foreach (Topic t in Topic.All)
            {
                Picture(t.Icon, "topic");
                if (!NumberMaker.Handles(t.Id))
                {
                    HashSet<string> seen = new HashSet<string>(); int[] n = new int[4];
                    foreach (Question q in b.Written(t.Id)) { Valid(q, t.Id); n[q.Level]++; Check(seen.Add(q.Prompt + q.Picture + q.Level + q.Options[0]), "no repeats: " + q.Prompt); }
                    for (int l = 1; l <= 3; l++) Check(n[l] >= 10, t.Id + " level " + l + " has at least 10 questions");
                }
                for (int l = 1; l <= 3; l++) for (int k = 0; k < 20; k++)
                {
                    List<Question> r = b.MakeRound(t.Id, l);
                    Check(r.Count == 10, "a round has 10 questions, " + t.Id + l);
                    foreach (Question q in r) { Valid(q, t.Id); Check(q.Level == l, "right level"); }
                }
            }
            foreach (Question q in b.Written("animals")) if (q.Prompt == "What is a baby dog called?") Check(q.RightAnswer == "Puppy", "first option in the file is the right one");
        }

        static List<L.Info> BuiltIn() { return new List<L.Info>(L.All).GetRange(0, L.BuiltIn); }
        static void Letters(string s, string w) { foreach (string m in G.Missing(s)) Check(false, "can draw " + m + ", " + w); }

        static void Languages()
        {
            L.Load("en"); QuestionBank en = new QuestionBank(new Random(1));
            foreach (L.Info l in BuiltIn())
            {
                L.Load("en"); Dictionary<string, string> e = new Dictionary<string, string>(); foreach (string k in L.Keys) e[k] = L.T(k);
                L.Load(l.Code); Check(L.T("name") == l.Name, "name of " + l.Code); Letters(l.Name, "name");
                foreach (string k in L.Keys)
                {
                    string s = L.T(k); Check(s.Length > 0 && s.Split('|').Length == e[k].Split('|').Length, l.Code + " " + k + " has all its parts");
                    for (int i = 0; i < 3; i++) Check(s.Contains("{" + i + "}") == e[k].Contains("{" + i + "}"), l.Code + " " + k + " uses {" + i + "}");
                    Letters(L.F(k, 1, 2, 3).Replace("|", " "), l.Code + " " + k);
                }
                QuestionBank b = new QuestionBank(new Random(2));
                foreach (Topic t in Topic.All)
                {
                    if (!NumberMaker.Handles(t.Id))
                    {
                        List<Question> x = b.Written(t.Id), y = en.Written(t.Id); Check(x.Count == y.Count, l.Code + " " + t.Id + " has every question");
                        for (int i = 0; i < x.Count; i++)
                        {
                            Valid(x[i], l.Code + " " + t.Id);
                            Check(x[i].Level == y[i].Level && x[i].Picture == y[i].Picture, l.Code + " same picture and level: " + x[i].Prompt);
                            if (y[i].PictureOptions) Check(string.Join(",", x[i].Options) == string.Join(",", y[i].Options), l.Code + " same picture answers: " + x[i].Prompt);
                            if (l.Code != "en" && t.Id != "words") Check(x[i].Prompt != y[i].Prompt && x[i].Fact != y[i].Fact, l.Code + " is translated: " + y[i].Prompt);
                        }
                    }
                    for (int v = 1; v <= 3; v++) for (int k = 0; k < 10; k++) foreach (Question q in b.MakeRound(t.Id, v)) { Valid(q, l.Code + " " + t.Id); Check(!Speech.ForQuestion(q).Contains("\u200B"), "no hidden marks are spoken"); }
                }
            }
            Check(Speech.LanguageOf("409;9") == "en" && Speech.LanguageOf("41E") == "th" && Speech.LanguageOf("804") == "zh" && Speech.LanguageOf("40D") == null, "voices are matched to languages");
        }

        static void Numbers()
        {
            Random rnd = new Random(7);
            for (int k = 0; k < 400; k++) for (int l = 1; l <= 3; l++)
                foreach (Question q in new NumberMaker(rnd).MakeRound("sums", l, 10))
                {
                    string[] p = q.Prompt.Split(' '); int right = int.Parse(q.RightAnswer), x = int.Parse(p[0]);
                    int want = p[2] == "?" ? int.Parse(p[4]) - x : p[1] == "+" ? x + int.Parse(p[2]) : p[1] == "−" ? x - int.Parse(p[2]) : p[1] == "×" ? x * int.Parse(p[2]) : x / int.Parse(p[2]);
                    Check(want == right && (p[1] != "÷" || x % int.Parse(p[2]) == 0), "sum is right: " + q.Prompt + right);
                    foreach (string o in q.Options) Check(int.Parse(o) >= 0, "no answer below zero");
                    if (l == 1) Check(right <= 10, "easy sums stay within 10: " + q.Prompt);
                }
            for (int k = 0; k < 200; k++)
            {
                foreach (Question q in new NumberMaker(rnd).MakeRound("count", 1, 10)) if (q.Picture != null) Check(q.PictureCount.ToString() == q.RightAnswer, "count matches picture");
                foreach (Question q in new NumberMaker(rnd).MakeRound("count", 3, 10)) if (q.Prompt.Contains("even") || q.Prompt.Contains("odd"))
                { int n = 0, want = q.Prompt.Contains("even") ? 0 : 1; foreach (string o in q.Options) if (int.Parse(o) % 2 == want) n++; Check(n == 1 && int.Parse(q.RightAnswer) % 2 == want, "only one even or odd answer"); }
            }
        }

        static QuizSession New(int seed) { return new QuizSession(Topic.All[0], 1, new QuestionBank(new Random(seed)).MakeRound("animals", 1)); }
        static void Rules()
        {
            QuizSession s = New(3); Random r = new Random(3);
            Check(!s.Next(), "cannot skip a question");
            Check(s.Answer(s.Current.Correct) && s.Score == 100, "a right answer gives 100");
            Check(!s.Answer(0) && s.Score == 100, "cannot answer twice");
            Check(!s.UseHint(r), "no hint after answering");
            s.Next(); s.Answer(s.Current.Correct); Check(s.Score == 210 && s.Streak == 2, "a streak adds a bonus");
            s.Next(); Check(s.UseHint(r) && s.Hints == 2 && !s.Removed[s.Current.Correct], "a hint keeps the right answer");
            Check(!s.UseHint(r) && s.Hints == 2, "one hint per question");
            int gone = Array.IndexOf(s.Removed, true); s.Answer(gone); Check(!s.Answered, "cannot pick a removed answer");
            s.Answer(-1); Check(s.Answered && s.Streak == 0 && s.Results[2] == false, "time up counts as wrong");
            while (s.Next()) s.Answer(s.Current.Correct);
            Check(s.Finished && s.CorrectCount == 9 && s.Stars == 3, "9 of 10 is 3 stars");
            Check(QuizSession.StarsFor(7, 10) == 2 && QuizSession.StarsFor(4, 10) == 1 && QuizSession.StarsFor(3, 10) == 0, "star limits");
        }

        static void Saving()
        {
            string f = Path.Combine(Path.Combine(Path.GetTempPath(), "pebble" + Guid.NewGuid().ToString("N")), "save.txt");
            SaveData d = new SaveData(f);
            Check(d.TotalStars == 0 && d.Music && !d.Timer, "starts fresh");
            Check(d.Record("space", 2, 3, 900) && !d.Record("space", 2, 1, 500), "best score");
            d.Timer = true; d.Language = "ta"; d.Save();
            SaveData e = new SaveData(f);
            Check(e.StarsFor("space", 2) == 3 && e.BestFor("space", 2) == 900 && e.Timer && e.Language == "ta" && e.StickerCount == 1, "progress comes back");
            File.WriteAllText(f, "junk\nlanguage=xx\nstars.space.2=99\nstars.nothing.1=3\nmusic=x\n=5\n");
            e = new SaveData(f); Check(e.TotalStars == 3 && e.Music && e.Language == "", "a damaged file is safe");
            e.ResetProgress(); Check(new SaveData(f).TotalStars == 0, "start over erases stars");
            Check(Topic.All.Length * 3 * 3 >= SaveData.Stickers.Length * SaveData.StarsPerSticker, "every sticker can be won");
            Directory.Delete(Path.GetDirectoryName(f), true);
        }

        static void Sound()
        {
            Mixer m = new Mixer(); m.Prepare(); m.MusicOn = m.SoundsOn = true;
            short[] b = new short[Synth.Rate * 4]; m.Fill(b); m.Play(Sfx.Right); short[] c = new short[Synth.Rate]; m.Fill(c);
            int pb = 0, pc = 0; foreach (short x in b) pb = Math.Max(pb, Math.Abs((int)x)); foreach (short x in c) pc = Math.Max(pc, Math.Abs((int)x));
            Check(pb > 3000 && pb < 32000 && pc > 6000 && pc < 32000, "music and effects are heard and do not distort (" + pb + ", " + pc + ")");
            Question sp = QuestionBank.Parse("2|How do you spell this?|:frog|frog|forg|frug|frogg|x", "t")[0];
            Check(Speech.ForQuestion(sp) == "How do you spell frog?", "spelling is read properly");
            Check(Speech.Clean("7 − 2 = ?") == "7 take away 2 equals what?" && Speech.Clean("5 + ? = 12") == "5 plus what equals 12", "sums are read properly: " + Speech.Clean("5 + ? = 12"));
        }

        // ---- plays the real game with clicks ----
        static Game g; static string dir; static Bitmap page;
        static void Run(float sec) { for (float t = 0; t < sec; t += .02f) g.Update(.02f); }
        static void Click(Button b) { Point p = g.ToWindow(b.R.X + b.R.Width / 2, b.R.Y + b.R.Height / 2); g.PointerMove(p.X, p.Y); g.PointerDown(p.X, p.Y); g.Update(.02f); g.PointerUp(p.X, p.Y); }
        static void Click(string label)
        {
            foreach (Button b in (g.Popup ?? g.Scene).Buttons) if (b.Visible && b.Label == label) { Click(b); return; }
            Check(false, "button exists: " + label);
        }
        static void Shot(string n)
        {
            using (Graphics q = Graphics.FromImage(page)) g.Draw(q);
            if (dir != null) page.Save(Path.Combine(dir, n + ".png"), ImageFormat.Png);
        }
        static void StoreArt()
        {
            using (Bitmap b = new Bitmap(256, 256, PixelFormat.Format32bppArgb)) using (Graphics q = Graphics.FromImage(b))
            {
                q.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                G.Fill(q, new RectangleF(6, 6, 244, 244), 56, G.C(0x86D3E6)); G.Fill(q, new RectangleF(6, 186, 244, 64), 40, G.Leaf);
                Snail n = new Snail(); n.Place(122, 214, .84f); n.Update(.5f); n.Draw(q, new PointF(400, 60)); b.Save(Path.Combine(dir, "icon.png"), ImageFormat.Png);
            }
            using (Bitmap b = new Bitmap(1260, 1000, PixelFormat.Format32bppPArgb)) using (Graphics q = Graphics.FromImage(b))
            {
                q.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                q.TranslateTransform(-230, 230); q.ScaleTransform(1.15f, 1.15f);
                Scenery.Paint(q, new RectangleF(190, -210, 1110, 890)); q.TranslateTransform(-40, 0);
                TitleScene.Title(q, L.T("title1"), 350, -130, 120, G.Ink); TitleScene.Title(q, L.T("title2"), 350, 0, 156, G.Coral);
                float[] x = { 330, 410, 490, 1130, 1200, 1270 }; for (int i = 0; i < x.Length; i++) { Plant p = new Plant(x[i], i, true); p.Height *= 1.8f; p.Age = 5; p.Draw(q, 1); }
                Snail n = new Snail(); n.Place(810, G.Soil, 2.15f); n.Update(.5f); n.Draw(q, new PointF(1300, 200)); b.Save(Path.Combine(dir, "cover.png"), ImageFormat.Png);
            }
        }
        static void WaitForGoogle(float most) { for (float t = 0; t < most && (g.Popup is TranslatePopup || g.Busy); t += .02f) { System.Threading.Thread.Sleep(5); g.Update(.02f); } }

        /// <summary>Needs tests/fake-google.js, which runs the real Code.gs with a pretend Google.</summary>
        static void Online(string server, string folder)
        {
            dir = folder; string save = Path.Combine(Path.GetTempPath(), "pebble" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(save);
            File.WriteAllText(Path.Combine(save, Google.SettingsFile), "# address\n" + server + "\n");
            Google.Setup(save, save); Check(Google.Ready, "address is read from the settings file");
            page = new Bitmap(1280, 720, PixelFormat.Format32bppPArgb);
            SaveData d = new SaveData(Path.Combine(save, "save.txt")); d.Language = "en"; g = new Game(d, new Random(5), false); g.Resize(1280, 720);
            foreach (string code in new string[] { "vi", "ru", "ja", "ko", "bn", "th", "ms" })
            {
                Run(1); Click(L.Find(L.Code).Name); Run(1.2f); Is<LanguageScene>("language list"); if (code == "vi") Shot("G-list1");
                int turns = 0; while (!g.Scene.Buttons.Exists(delegate(Button b) { return b.Label == L.Find(code).Name; }) && turns++ < 9) { Click(g.Scene.Buttons.Find(delegate(Button b) { return b.Glyph == "next"; })); Run(.2f); }
                Shot("G-list-" + code); Click(L.Find(code).Name); Is<TranslatePopup>("asks Google for " + code); Run(.3f); Shot("G-work-" + code);
                WaitForGoogle(120); Run(1.5f); Is<TitleScene>("title after " + code); Check(L.Code == code && L.FromGoogle != null && g.Save.Language == code, code + " comes from Google"); Shot("G-" + code + "-title");
                QuestionBank b2 = new QuestionBank(new Random(1));
                foreach (Topic t in Topic.All) for (int l = 1; l <= 3; l++)
                {
                    List<Question> round = b2.MakeRound(t.Id, l); Check(round.Count == 10, "Google round has 10, " + code + " " + t.Id);
                    foreach (Question q in round) Check(new HashSet<string>(q.Options).Count == 4 && !q.Prompt.Contains("{"), "Google question is whole: " + q.Prompt);
                }
                Click(L.T("play")); Run(1.5f); Shot("G-" + code + "-topics");
                foreach (string id in new string[] { "animals", "count" })
                {
                    Click(L.T(id)); Run(.5f); Click(L.T(id == "count" ? "lv1" : "lv3")); Run(1.3f); Shot("G-" + code + "-" + id); g.KeyDown(Keys.D2, false); Run(1); Shot("G-" + code + "-" + id + "b");
                    g.KeyDown(Keys.Escape, false); Click(L.T("stop")); Run(1);
                }
                g.KeyDown(Keys.Escape, false);
            }
            // a second visit uses the saved copy, even with no internet
            string real = Google.Address; Google.Address = "http://127.0.0.1:9/exec";
            Run(1); Click(L.Find(L.Code).Name); Run(1.2f); g.ChooseLanguage("vi"); Run(1); Check(L.Code == "vi" && L.FromGoogle != null, "works offline after the first time");
            g.ChooseLanguage("fr"); WaitForFail(); Shot("G-fail"); Click(L.T("close")); Run(.3f); Check(L.Code == "vi", "stays on the old language when Google cannot be reached");
            g.ChooseLanguage("hi"); WaitForFail(); Shot("G-fail-builtin"); Click(L.T("close")); Run(1.2f); Check(L.Code == "hi" && L.FromGoogle == null && L.T("play") == "खेलो", "built-in words are the safety net");
            Google.Address = real; g.ChooseLanguage("de"); Run(.1f); Click(L.T("cancel")); Run(.3f); Check(g.Popup == null && L.Code == "hi", "cancel works");
            g.Dispose(); SaveData again = new SaveData(Path.Combine(save, "save.txt")); again.Language = "ko"; again.Save();
            g = new Game(new SaveData(Path.Combine(save, "save.txt")), new Random(5), false); Check(L.Code == "ko" && L.FromGoogle != null, "remembers a Google language after a restart"); g.Dispose();
            Directory.Delete(save, true); Google.Address = "";
        }
        static void WaitForFail() { for (int i = 0; i < 3000; i++) { System.Threading.Thread.Sleep(5); g.Update(.02f); if (g.Popup is TranslatePopup && g.Popup.Buttons[0].Label == L.T("close")) { Run(.4f); return; } } Check(false, "Google failure is shown"); }

        static void EveryLanguage()
        {
            string lang = ""; G.Shrunk = delegate(string t, float want, float got) { if (got < 17 || got < want * .55f) Console.WriteLine("small text (" + lang + ") " + want + " -> " + got + ": " + t.Replace("\u200B", "")); };
            foreach (L.Info l in BuiltIn())
            {
                lang = l.Code; Click(L.Find(L.Code).Name); Run(1); Is<LanguageScene>("title opens languages"); Click(l.Name); Run(2); Is<TitleScene>("back to title in " + lang); Check(L.Code == lang && g.Save.Language == lang, "language is " + lang);
                Shot("L-" + lang + "-1"); Click(L.T("play")); Run(1.5f); Shot("L-" + lang + "-2");
                int n = 3;
                foreach (string id in new string[] { "animals", "sums", "count", "body", "space", "food", "shapes", "words" })
                {
                    Topic t = Array.Find(Topic.All, delegate(Topic x) { return x.Id == id; }); int lv = n % 3 + 1;
                    Click(t.Name); Run(.5f); if (id == "animals") Shot("L-" + lang + "-levels"); Click(Topic.LevelName(lv)); Run(1.2f);
                    QuizSession s = ((QuizScene)g.Scene).Session;
                    for (int q = 0; q < 10; q++)
                    {
                        Shot("Lq-" + lang + "-" + id + q);
                        g.KeyDown(Keys.D1 + (q % 3 == 1 ? (s.Current.Correct + 1) % 4 : s.Current.Correct), false); Run(.6f); Shot("Lq-" + lang + "-" + id + q + "b"); g.KeyDown(Keys.Enter, false); Run(.4f);
                    }
                    Run(5); if (g.Popup is StickerPopup) { if (n < 6) Shot("L-" + lang + "-sticker"); Click(L.T("hooray")); }
                    Is<ResultScene>("results in " + lang); if (id == "animals") Shot("L-" + lang + "-result"); g.KeyDown(Keys.Escape, false); Run(1); n++;
                }
                g.KeyDown(Keys.Escape, false); Run(1); Click(L.T("stickers")); Run(2); Shot("L-" + lang + "-stickers"); g.KeyDown(Keys.Escape, false); Run(1);
                Click(L.T("settings")); Run(1.5f); Shot("L-" + lang + "-settings"); Click(L.T("about")); Run(.5f); Shot("L-" + lang + "-about"); Click(L.T("close"));
                Click(L.T("startover")); Run(.5f); Shot("L-" + lang + "-grown"); g.KeyDown(Keys.Escape, false); g.KeyDown(Keys.Escape, false); Run(1);
                g.KeyDown(Keys.Escape, false); Run(.5f); Shot("L-" + lang + "-leave"); Click(L.T("stay"));
            }
            Click(L.Find(L.Code).Name); Run(1); Click("English"); Run(1.2f); G.Shrunk = delegate { };
        }
        static void Is<T>(string w) { Check((g.Popup ?? g.Scene) is T, w + " (is " + (g.Popup ?? g.Scene).GetType().Name + ")"); }

        static void Screens(string folder)
        {
            dir = folder; if (dir != null) Directory.CreateDirectory(dir);
            page = new Bitmap(1280, 720, PixelFormat.Format32bppPArgb);
            g = new Game(new SaveData(null), new Random(11), false); g.Resize(1280, 720);
            Run(1.5f); Is<LanguageScene>("asks for a language the first time"); Shot("00-language"); Click("English"); Run(1); Is<TitleScene>("then shows the title");
            if (dir != null) StoreArt();
            bool quit = false; g.Quit += delegate { quit = true; };
            Run(2.5f); Shot("01-title");
            Click("Play"); Run(1); Is<TopicScene>("Play opens topics"); Run(1); Shot("02-topics");
            int shot = 0;
            foreach (Topic t in Topic.All)
                for (int l = 1; l <= 3; l++)
                {
                    Click(t.Name); Run(.6f); Is<LevelPopup>("packet opens levels"); if (l == 1 && t.Id == "animals") Shot("03-levels");
                    Click(Topic.LevelName(l)); Run(1.2f); Is<QuizScene>("level starts quiz");
                    QuizSession s = ((QuizScene)g.Scene).Session;
                    for (int n = 0; n < 10; n++)
                    {
                        Shot("q-" + t.Id + l + "-" + n);
                        bool wrong = n == 3 || (l == 2 && n % 2 == 1);
                        g.KeyDown(Keys.D1 + (wrong ? (s.Current.Correct + 1) % 4 : s.Current.Correct), false);
                        Check(s.Answered, "a number key answers"); Run(1.1f);
                        Shot("q-" + t.Id + l + "-" + n + "b");
                        g.KeyDown(Keys.Enter, false); Run(.5f);
                    }
                    Run(.6f); Is<ResultScene>("quiz ends with results"); Run(1.3f); if (++shot < 4) Shot("04-result" + shot);
                    Run(1.5f); if (g.Popup is StickerPopup) { if (shot < 4) Shot("05-sticker"); Click("Hooray!"); Run(.3f); }
                    g.KeyDown(Keys.Escape, false); Run(1); Is<TopicScene>("Esc goes back to topics");
                }
            Check(g.Save.TotalStars == 8 * (3 + 1 + 3), "stars add up: " + g.Save.TotalStars);
            Shot("06-topics-done");
            // mouse only, hint, and stopping early
            Click("Animals"); Run(.5f); Click("Sprout"); Run(1.2f);
            QuizSession m = ((QuizScene)g.Scene).Session;
            Click("3"); Run(.3f); Check(m.Hints == 2, "hint button works"); Shot("07-hint");
            Click(g.Scene.Buttons[m.Current.Correct]); Run(.7f); Check(m.Score == 100, "clicking an answer works");
            Click("Next"); Run(.5f); Check(m.Index == 1, "Next works");
            g.KeyDown(Keys.Escape, false); Run(.5f); Is<AskPopup>("asks before stopping"); Check(g.IsFocused(g.Popup.Buttons[0]), "the safe choice is selected first"); Shot("08-stop");
            Click("Keep playing"); Run(.3f); Is<QuizScene>("keeps playing"); g.KeyDown(Keys.Escape, false); Click("Stop"); Run(1); Is<TopicScene>("stops");
            g.KeyDown(Keys.Escape, false); Run(1); Is<TitleScene>("back to title");
            Click("Stickers"); Run(2); Shot("09-stickers"); g.KeyDown(Keys.Escape, false); Run(1);
            Click("Settings"); Run(1.6f); Click("Question timer"); Click("Music"); Run(.5f); Check(g.Save.Timer && !g.Save.Music, "switches work"); g.PointerMove(5, 700); Run(.4f); Shot("10-settings");
            Click("About this game"); Run(.5f); Shot("11-about"); Click("Close");
            Click("Start over"); Run(.5f); Shot("12-grownups");
            int tries = 0; while (g.Popup is GrownUpPopup && tries++ < 60) { Click(g.Popup.Buttons[0]); Run(.1f); }
            Is<AskPopup>("a right sum opens the last question"); Click("Erase"); Run(.2f); Check(g.Save.TotalStars == 0, "progress erased");
            g.KeyDown(Keys.Escape, false); Run(1);
            EveryLanguage();
            // timer runs out
            Click("Play"); Run(1); Click("Food"); Run(.4f); Click("Seed"); Run(3); Shot("13-timer"); Run(26);
            Check(((QuizScene)g.Scene).Session.Results[0] == false, "the timer ends the question"); Shot("14-timeup");
            // keyboard only
            g.KeyDown(Keys.Tab, false); Shot("15-focus");
            foreach (Size z in new Size[] { new Size(1920, 1080), new Size(1024, 768), new Size(1720, 720), new Size(660, 420) })
            { page = new Bitmap(z.Width, z.Height, PixelFormat.Format32bppPArgb); g.Resize(z.Width, z.Height); Run(.1f); Shot("size-" + z.Width); }
            System.Diagnostics.Stopwatch w = System.Diagnostics.Stopwatch.StartNew(); page = new Bitmap(1920, 1080, PixelFormat.Format32bppPArgb); g.Resize(1920, 1080); dir = null;
            Shot("warm"); w.Restart(); for (int i = 0; i < 60; i++) Shot("x"); Console.WriteLine("1080p frame: " + w.ElapsedMilliseconds / 60.0 + " ms");
            g.KeyDown(Keys.Escape, false); Click("Stop"); Run(1); g.KeyDown(Keys.Escape, false); Run(1); g.KeyDown(Keys.Escape, false); Click("Leave"); Check(quit, "Leave closes the game");
            g.Dispose();
        }
    }
}
