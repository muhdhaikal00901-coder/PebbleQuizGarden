using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PebbleQuiz
{
    public class TitleScene : Scene
    {
        readonly List<Plant> plants = new List<Plant>();
        public override void Enter()
        {
            Button play = Add(new Button(96, 350, 340, 100, L.T("play"), delegate { Game.Go(new TopicScene()); }));
            play.Glyph = "play"; play.Size = 54; play.Radius = 30; play.Colors(G.Coral, G.CoralDark, G.White);
            Button st = Add(new Button(96, 482, 224, 70, L.T("stickers"), delegate { Game.Go(new StickerScene()); }));
            st.Glyph = "star"; st.Colors(G.Sun, G.SunDark, G.Ink); st.Size = 30;
            Button se = Add(new Button(338, 482, 212, 70, L.T("settings"), delegate { Game.Go(new SettingsScene()); }));
            se.Glyph = "gear"; se.Size = 30; se.Colors(G.White, G.PaperDark, G.Ink);
            Button q = Add(new Button(1196, 24, 60, 60, "", Escape)); q.Glyph = "close"; q.Colors(G.White, G.PaperDark, G.Ink); q.Depth = 6; q.Radius = 18;
            Button la = Add(new Button(916, 24, 264, 60, L.Find(L.Code).Name, delegate { Game.Go(new LanguageScene(false)); }));
            la.Glyph = "globe"; la.Size = 27; la.Colors(G.White, G.PaperDark, G.Ink); la.Depth = 6; la.Radius = 18;
            float[] x = { 610, 680, 744, 1130, 1186, 1242, 60 };
            for (int i = 0; i < x.Length; i++) { Plant p = new Plant(x[i], i, true); p.Delay = .4f + i * .12f; p.Height *= 1.3f; plants.Add(p); }
            Game.Snail.Place(780, G.Soil, 1.55f); Game.Snail.TargetX = 940;
        }
        public override void Escape()
        { Game.Open(new AskPopup(L.T("leave.q"), L.T("leave.note"), L.T("stay"), L.T("leave"), delegate { Game.Leave(); })); }
        public override bool Key(Keys k) { if ((k == Keys.Enter || k == Keys.Space) && Buttons.TrueForAll(delegate(Button b) { return !Game.IsFocused(b); })) { Game.Press(Buttons[0]); return true; } return false; }
        public override void Update(float dt) { foreach (Plant p in plants) p.Age += dt; }
        public override void Draw(Graphics g)
        {
            Title(g, L.T("title1"), 92, 56, 84, G.Ink);
            Title(g, L.T("title2"), 92, 146, 116, G.Coral);
            G.Text(g, L.T("tagline"), new RectangleF(96, 299, 700, 44), 30, G.Ink, -1, false);
            foreach (Plant p in plants) p.Draw(g, Game.Time);
            Game.Snail.Draw(g, Game.Pointer);
            DrawButtons(g);
        }
        public static void Title(Graphics g, string s, float x, float y, float px, Color c)
        {
            RectangleF r = new RectangleF(x, y, 760, px * 1.3f);
            for (int i = 0; i < 12; i++) { double a = i * Math.PI / 6; G.Text(g, s, new RectangleF(r.X + 7 * G.Cos(a), r.Y + 3 + 7 * G.Sin(a), r.Width, r.Height), px, G.White, -1, false); }
            G.Text(g, s, r, px, c, -1, false);
        }
    }

    /// <summary>Every language is written in its own letters, so anyone can find theirs.</summary>
    public class LanguageScene : Scene
    {
        const int PerPage = 12;
        readonly bool first; int page;
        public LanguageScene(bool firstTime) { first = firstTime; }
        static int Count { get { return Google.Ready ? L.All.Length : L.BuiltIn; } }
        static int Pages { get { return (Count + PerPage - 1) / PerPage; } }

        public override void Enter()
        {
            for (int i = 0; i < L.All.Length; i++) if (L.All[i].Code == L.Code) page = Math.Min(i / PerPage, Pages - 1);
            Fill();
            Game.Snail.Place(-60, G.Soil + 12, .5f); Game.Snail.TargetX = 110;
        }

        void Turn(int d) { page = (page + d + Pages) % Pages; Fill(); }

        void Fill()
        {
            Buttons.Clear();
            int n = Math.Min(PerPage, Count - page * PerPage); bool few = Count <= 8;
            float high = few ? 156 : 124, step = few ? 190 : 146, top = few ? 170 : 152;
            for (int i = 0; i < n; i++)
            {
                L.Info l = L.All[page * PerPage + i];
                int row = i / 4, inRow = Math.Min(4, n - row * 4);
                Button b = Add(new Button(640 - inRow * 147 + 12 + i % 4 * 294, top + row * step, 270, high, l.Name, delegate { Game.ChooseLanguage(l.Code); }));
                bool now = l.Code == L.Code;
                b.Colors(now ? G.Leaf : G.White, now ? G.LeafDark : G.PaperDark, now ? G.White : G.Ink); b.Radius = 26;
                b.Paint = delegate(Graphics g, Button self, RectangleF f)
                {
                    G.Text(g, l.Name, new RectangleF(f.X + 16, f.Y + high * .12f, f.Width - 32, high * .48f), few ? 42 : 36, self.Ink, 0, false);
                    G.Text(g, l.English, new RectangleF(f.X + 16, f.Y + high * .63f, f.Width - 32, 34), 22, now ? G.White : G.InkSoft, 0, false);
                };
            }
            if (Pages > 1)
            {
                Button prev = Add(new Button(496, 588, 68, 56, "", delegate { Turn(-1); })); prev.Glyph = "back";
                Button next = Add(new Button(716, 588, 68, 56, "", delegate { Turn(1); })); next.Glyph = "next";
                foreach (Button b in new Button[] { prev, next }) { b.Colors(G.Sun, G.SunDark, G.Ink); b.Depth = 6; b.Radius = 18; }
            }
            if (!first) { Button back = Add(new Button(24, 24, 68, 64, "", Escape)); back.Glyph = "back"; back.Colors(G.White, G.PaperDark, G.Ink); back.Depth = 6; back.Radius = 18; }
        }
        public override void Escape() { if (first) Game.Leave(); else Game.Go(new TitleScene()); }
        public override void Draw(Graphics g)
        {
            G.Text(g, L.T("choose.lang"), new RectangleF(240, 32, 800, 64), 48, G.Ink, 0, false);
            if (L.Code != "en") G.Text(g, "Choose your language", new RectangleF(240, 98, 800, 36), 26, G.InkSoft, 0, false);
            if (Pages > 1) G.Text(g, (page + 1) + " / " + Pages, new RectangleF(570, 590, 140, 56), 30, G.Ink, 0, false);
            if (Google.Ready) G.Text(g, "Translated by Google Translate", new RectangleF(850, 594, 370, 44), 22, G.Ink, 1, false);
            Game.Snail.Draw(g, Game.Pointer);
            DrawButtons(g);
        }
    }

    /// <summary>Shows progress while Google Translate works. If it fails, the game's own translation or the last download is used.</summary>
    public class TranslatePopup : Scene
    {
        readonly string code; readonly Google work; bool failed, fallback; float shown; Button button;
        public TranslatePopup(string language) { code = language; work = new Google(language); }
        public override void Enter()
        {
            button = Add(new Button(500, 452, 280, 72, L.T("cancel"), Escape)); button.Size = 28; button.Colors(G.Lilac, G.C(0xC4B3CB), G.Ink);
        }
        public override void Update(float dt)
        {
            shown += (work.Progress - shown) * Math.Min(1, dt * 5);
            if (failed) return;
            if (work.Now == Google.State.Done && !Game.Busy) { Game.SetLanguage(code); Game.Go(new TitleScene()); failed = true; button.Visible = false; }
            else if (work.Now == Google.State.Failed)
            { failed = true; fallback = L.IsBuiltIn(code) || Google.Saved(code) != null; button.Label = L.T("close"); button.Colors(G.Coral, G.CoralDark, G.White); }
        }
        public override void Escape()
        {
            work.Cancel();
            if (failed && fallback) { Game.SetLanguage(code); Game.Go(new TitleScene()); } else Game.Close();
        }
        public override bool Key(Keys k) { if (failed && (k == Keys.Enter || k == Keys.Space)) { Game.Press(button); return true; } return false; }
        public override void Draw(Graphics g)
        {
            bool bad = work.Now == Google.State.Failed;
            G.Fill(g, new RectangleF(290, 180, 700, 380), 36, G.White);
            G.Text(g, L.Find(code).Name, new RectangleF(320, 204, 640, 76), 52, G.Ink, 0, false);
            G.Text(g, L.T(bad ? "g.fail" : "g.work"), new RectangleF(330, 286, 620, 72), 29, bad ? G.CoralDark : G.InkSoft);
            if (bad) { if (fallback) G.Text(g, L.T("g.saved"), new RectangleF(330, 366, 620, 60), 26, G.Ink); }
            else
            {
                RectangleF bar = new RectangleF(380, 386, 520, 26); float w = Math.Max(26, bar.Width * shown);
                G.Fill(g, bar, 13, G.Mist); G.Fill(g, new RectangleF(bar.X, bar.Y, w, 26), 13, G.Leaf);
                G.Dot(g, bar.X + w - 13, bar.Y + 13, 7 + 2 * G.Sin(Game.Time * 6), 7 + 2 * G.Sin(Game.Time * 6), G.White);
            }
            DrawButtons(g);
        }
    }

    /// <summary>Topics are shown as seed packets.</summary>
    public class TopicScene : Scene
    {
        public override void Enter()
        {
            for (int i = 0; i < Topic.All.Length; i++)
            {
                Topic t = Topic.All[i];
                Button b = new Button(64 + i % 4 * 294, 106 + i / 4 * 238, 270, 218, t.Name, delegate { Game.Open(new LevelPopup(t)); });
                b.Colors(G.C(t.Color), G.C(t.Dark), G.White); b.Radius = 14; b.Paint = Packet; Add(b);
            }
            Button back = Add(new Button(24, 24, 68, 64, "", Escape)); back.Glyph = "back"; back.Colors(G.White, G.PaperDark, G.Ink); back.Depth = 6; back.Radius = 18;
            Game.Snail.Place(-60, G.Soil + 12, .5f); Game.Snail.TargetX = 110;
        }
        void Packet(Graphics g, Button b, RectangleF f)
        {
            int i = Buttons.IndexOf(b); Topic t = Topic.All[i];
            // folded paper top
            PointF[] z = new PointF[2 + 19]; z[0] = G.P(f.X + 14, f.Y); z[1] = G.P(f.X, f.Y + 14);
            G.Fill(g, new RectangleF(f.X, f.Y, f.Width, 34), 14, b.Edge);
            for (int k = 0; k < 19; k++) z[k + 2] = G.P(f.X + k * f.Width / 18, f.Y + 30 + (k % 2 == 0 ? 0 : 9));
            using (SolidBrush br = new SolidBrush(b.Edge)) g.FillPolygon(br, new List<PointF>(z).GetRange(2, 19).ToArray());
            using (SolidBrush br = new SolidBrush(b.Edge)) g.FillRectangle(br, f.X, f.Y + 18, f.Width, 12.5f);
            G.Dot(g, f.X + f.Width / 2, f.Y + 94, 53, 53, G.C(0xFFF9EC));
            float bob = 3 * G.Sin(Game.Time * 2 + i), zoom = 1 + .1f * b.Hover;
            if (t.Id == "count")
            {
                G.Icon(g, t.Icon, f.X + f.Width / 2 - 22, f.Y + 77 + bob, 44, zoom); G.Icon(g, t.Icon, f.X + f.Width / 2 + 24, f.Y + 86 - bob, 44, zoom);
                G.Icon(g, t.Icon, f.X + f.Width / 2 - 6, f.Y + 121 + bob, 44, zoom);
            }
            else G.Icon(g, t.Icon, f.X + f.Width / 2, f.Y + 94 + bob, 80, zoom);
            G.Text(g, t.Name, new RectangleF(f.X + 10, f.Y + 149, f.Width - 20, 36), 28, G.White, 0, false);
            int s = Game.Save.StarsFor(t.Id);
            for (int k = 0; k < 9; k++) G.Star(g, f.X + f.Width / 2 + (k - 4) * 23, f.Y + 198, 7.5f, k < s ? G.C(0xFFD75E) : G.Fade(G.C(0x20102A), .35f));
        }
        public override void Escape() { Game.Go(new TitleScene()); }
        public override void Draw(Graphics g)
        {
            G.Text(g, L.T("pick"), new RectangleF(280, 26, 720, 64), 48, G.Ink, 0, false);
            StarCount(g, Game.Save.TotalStars);
            Game.Snail.Draw(g, Game.Pointer);
            DrawButtons(g);
        }
        public static void StarCount(Graphics g, int n)
        {
            G.Fill(g, new RectangleF(1106, 26, 150, 60), 30, G.White); G.Star(g, 1140, 58, 15, G.Sun);
            G.Text(g, n.ToString(), new RectangleF(1160, 26, 86, 60), 32, G.Ink, 0, false);
        }
    }

    public class LevelPopup : Scene
    {
        readonly Topic topic;
        public LevelPopup(Topic t) { topic = t; }
        public override void Enter()
        {
            for (int i = 0; i < 3; i++)
            {
                int level = i + 1;
                Button b = Add(new Button(196 + i * 304, 246, 280, 290, Topic.LevelName(level), delegate { Game.Go(new QuizScene(topic, level)); }));
                b.Colors(G.Mist, G.PaperDark, G.Ink); b.Paint = Card;
            }
            Button c = Add(new Button(1078, 142, 60, 56, "", Escape)); c.Glyph = "close"; c.Colors(G.Lilac, G.C(0xC4B3CB), G.Ink); c.Depth = 5; c.Radius = 16;
        }
        void Card(Graphics g, Button b, RectangleF f)
        {
            int i = Buttons.IndexOf(b); float cx = f.X + f.Width / 2, by = f.Y + 130;
            G.Dot(g, cx, by + 4, 54, 13, G.Earth);
            if (i == 0) { GraphicsState s = g.Save(); g.TranslateTransform(cx, by - 14); g.RotateTransform(-20); G.Dot(g, 0, 0, 17, 25, G.C(0xA8693B)); G.Dot(g, -5, -7, 5, 9, G.C(0xD09A66)); g.Restore(s); }
            else if (i == 1) { G.Line(g, G.LeafDark, 7, G.P(cx, by), G.P(cx, by - 42)); Snail.Leaf(g, cx, by - 40, 44, -28); Snail.Leaf(g, cx, by - 40, 44, -152); }
            else { G.Line(g, G.LeafDark, 7, G.P(cx, by), G.P(cx, by - 58)); Snail.Leaf(g, cx, by - 18, 34, -28); Snail.Leaf(g, cx, by - 24, 34, -152); Plant.Flower(g, cx, by - 68, 1.35f, 1); }
            G.Text(g, b.Label, new RectangleF(f.X, f.Y + 146, f.Width, 46), 38, G.Ink, 0, false);
            G.Text(g, Topic.LevelAges(i + 1), new RectangleF(f.X, f.Y + 190, f.Width, 30), 24, G.InkSoft, 0, false);
            int st = Game.Save.StarsFor(topic.Id, i + 1);
            for (int k = 0; k < 3; k++) G.Star(g, cx + (k - 1) * 44, f.Y + 252, 15, k < st ? G.Sun : G.C(0xC5D8CD));
        }
        public override void Escape() { Game.Close(); }
        public override void Draw(Graphics g)
        {
            G.Fill(g, new RectangleF(120, 122, 1040, 456), 34, G.White);
            G.Icon(g, topic.Icon, 206, 184, 74);
            G.Text(g, L.F("choose", topic.Name), new RectangleF(256, 148, 800, 72), 42, G.Ink, -1, false);
            DrawButtons(g);
        }
    }

    public class QuizScene : Scene
    {
        const float TimePerQuestion = 25;
        readonly Topic topic; readonly int level;
        public QuizSession Session;
        readonly List<Plant> plants = new List<Plant>();
        readonly Button[] options = new Button[4];
        Button hint, speak, next;
        float qAge, answerAge, clock, shownScore;
        string voice;       // the language to read aloud in
        string praise = "";

        public QuizScene(Topic t, int l) { topic = t; level = l; }
        static float Slot(int i) { return 150 + i * 109; }

        public override void Enter()
        {
            voice = topic.Id == "words" ? "en" : L.Code;
            Session = new QuizSession(topic, level, Game.Bank.MakeRound(topic.Id, level));
            for (int i = 0; i < 4; i++)
            { int n = i; options[i] = Add(new Button(0, 0, 10, 10, "", delegate { Choose(n); })); options[i].Sound = Sfx.Pop; options[i].Paint = Option; }
            next = Add(new Button(896, 188, 214, 74, L.T("next"), Next)); next.Glyph = "next"; next.Colors(G.Coral, G.CoralDark, G.White); next.Visible = false;
            hint = Add(new Button(1004, 22, 118, 60, "3", UseHint)); hint.Glyph = "bulb"; hint.Colors(G.Sun, G.SunDark, G.Ink); hint.Depth = 6; hint.Radius = 18; hint.Sound = Sfx.Hint; hint.Size = 30;
            speak = Add(new Button(1138, 22, 118, 60, "", delegate { Read(); })); speak.Glyph = "sound"; speak.Colors(G.White, G.PaperDark, G.Ink); speak.Depth = 6; speak.Radius = 18; speak.Visible = Game.CanSpeak(voice);
            if (!speak.Visible) hint.R.X = 1138;
            Button x = Add(new Button(24, 22, 68, 60, "", Escape)); x.Glyph = "close"; x.Colors(G.White, G.PaperDark, G.Ink); x.Depth = 6; x.Radius = 18;
            Game.Snail.Place(20, G.Soil + 14, .5f);
            Show();
        }

        void Show()
        {
            Question q = Session.Current;
            bool pics = q.PictureOptions;
            for (int i = 0; i < 4; i++)
            {
                Button b = options[i];
                b.R = pics ? new RectangleF(140 + i * 256, 318, 232, 208) : new RectangleF(140 + i % 2 * 508, 318 + i / 2 * 112, 492, 92);
                b.Label = q.Options[i]; b.Enabled = true; b.Visible = true; b.Radius = pics ? 30 : 24;
                b.Colors(G.White, G.PaperDark, G.Ink); b.Hover = b.Press = 0;
            }
            next.Visible = false; hint.Enabled = Session.Hints > 0; hint.Label = Session.Hints.ToString();
            next.Label = L.T(Session.IsLast ? "finish" : "next");
            qAge = 0; answerAge = 0; clock = TimePerQuestion;
            Game.Snail.Mood = Mood.Calm; Game.Snail.TargetX = Slot(Session.Index) - 82;
            if (Game.Save.ReadAloud) Read();
        }

        void Read()
        {
            Question q = Session.Current;
            string s = !Session.Answered ? Speech.ForQuestion(q) : voice != L.Code ? (q.PictureOptions ? "" : q.RightAnswer + ". ") + q.Fact : Speech.Clean(praise + " " + Explain(q) + " " + q.Fact);
            Game.Say(s, voice);
        }

        static string Explain(Question q)
        { return q.PictureOptions ? "" : L.F("answer", q.RightAnswer); }

        void Choose(int i)
        {
            if (Session.Answered || qAge < .25f) return;
            bool ok = Session.Answer(i);
            praise = i < 0 ? L.T("timeup") : OneOf(ok ? "praise" : "kind");
            Game.Mixer.Play(ok ? Sfx.Right : Sfx.Wrong);
            Plant p = new Plant(Slot(Session.Index), Session.Index, ok); p.Delay = .15f; plants.Add(p);
            if (ok)
            {
                Game.Snail.Cheer();
                RectangleF r = options[i].R; Game.Bits.Burst(r.X + r.Width / 2, r.Y + r.Height / 2, 30, 330);
            }
            else Game.Snail.Mood = Mood.Oops;
            foreach (Button b in options) b.Enabled = false;
            hint.Enabled = false; next.Visible = true; answerAge = 0;
            if (Game.Save.ReadAloud) Read(); else Game.Hush();
        }

        string OneOf(string key) { string[] l = L.List(key); return l[Game.Rnd.Next(l.Length)]; }

        void UseHint()
        {
            if (!Session.UseHint(Game.Rnd)) return;
            for (int i = 0; i < 4; i++) if (Session.Removed[i]) options[i].Enabled = false;
            hint.Label = Session.Hints.ToString(); hint.Enabled = false;
        }

        void Next()
        {
            if (!Session.Answered) return;
            if (Session.Next()) Show();
            else Game.Go(new ResultScene(Session, plants));
        }

        public override void Update(float dt)
        {
            foreach (Plant p in plants) p.Age += dt;
            shownScore += (Session.Score - shownScore) * Math.Min(1, dt * 8);
            if (Game.Popup != null || Game.Busy) return;
            qAge += dt;
            if (Session.Answered) answerAge += dt;
            else if (Game.Save.Timer) { clock -= dt; if (clock <= 0) Choose(-1); }
        }

        public override bool Key(Keys k)
        {
            int n = k >= Keys.D1 && k <= Keys.D4 ? k - Keys.D1 : k >= Keys.NumPad1 && k <= Keys.NumPad4 ? k - Keys.NumPad1 : -1;
            if (n >= 0) { if (options[n].Enabled) Game.Press(options[n]); return true; }
            if ((k == Keys.Enter || k == Keys.Space) && Session.Answered && answerAge > .3f) { Game.Press(next); return true; }
            if (k == Keys.H) { Game.Press(hint); return true; }
            if (k == Keys.R) { Game.Press(speak); return true; }
            return false;
        }

        public override void Escape()
        { Game.Hush(); Game.Open(new AskPopup(L.T("stop.q"), L.T("stop.note"), L.T("keep"), L.T("stop"), delegate { Game.Go(new TopicScene()); })); }

        void Option(Graphics g, Button b, RectangleF f)
        {
            int i = Array.IndexOf(options, b); Question q = Session.Current;
            bool right = i == q.Correct, chosen = i == Session.Chosen, done = Session.Answered;
            bool gone = Session.Removed[i] || (done && !right && !chosen);
            if (done && right) { G.Fill(g, f, b.Radius, G.C(0xC9F2D3)); G.Stroke(g, RectangleF.Inflate(f, -3, -3), b.Radius - 3, G.Leaf, 6); }
            else if (done && chosen) { G.Fill(g, f, b.Radius, G.C(0xFFDCD5)); G.Stroke(g, RectangleF.Inflate(f, -3, -3), b.Radius - 3, G.Coral, 6); }
            Color badge = done && right ? G.Leaf : done && chosen ? G.Coral : G.C(topic.Color);
            if (q.PictureOptions)
            {
                G.Icon(g, b.Label.Substring(1), f.X + f.Width / 2, f.Y + f.Height / 2 + 4, 146, 1 + .06f * b.Hover);
                Badge(g, f.X + 34, f.Y + 34, badge, i, done && right, done && chosen);
            }
            else
            {
                Badge(g, f.X + 48, f.Y + f.Height / 2, badge, i, done && right, done && chosen);
                G.Text(g, b.Label, new RectangleF(f.X + 88, f.Y + 6, f.Width - 112, f.Height - 12), Array.TrueForAll(q.Options, delegate(string o) { return o.Length <= 5; }) ? 42 : 34, G.Ink);
            }
            if (gone) G.Fill(g, f, b.Radius, G.Fade(G.C(0xE8F3EC), .8f));
        }
        static void Badge(Graphics g, float x, float y, Color c, int i, bool tick, bool cross)
        {
            G.Dot(g, x, y, 23, 23, c);
            if (tick) G.Glyph(g, "tick", x, y, 27, G.White); else if (cross) G.Glyph(g, "close", x, y, 27, G.White);
            else G.Text(g, (i + 1).ToString(), new RectangleF(x - 23, y - 22, 46, 46), 27, G.White, 0, false);
        }

        public override void Draw(Graphics g)
        {
            Question q = Session.Current;
            // top line
            G.Fill(g, new RectangleF(112, 24, 420, 60), 30, G.C(topic.Color));
            G.Icon(g, topic.Icon, 146, 54, 42);
            G.Text(g, topic.Name + "  " + L.F("of", Session.Index + 1, Session.Questions.Count), new RectangleF(176, 24, 340, 60), 28, G.White, 0, false);
            G.Fill(g, new RectangleF(552, 24, 260, 60), 30, G.White);
            G.Text(g, L.F("score", (int)Math.Round(shownScore)), new RectangleF(562, 24, 240, 60), 30, G.Ink, 0, false);
            if (Session.Streak >= 2)
            {
                float z = Session.Answered ? .7f + .3f * G.Back(answerAge / .3f) : 1;
                G.Star(g, 850, 56, 19 * z, G.Sun); G.Text(g, L.F("row", Session.Streak), new RectangleF(876, 24, speak.Visible ? 122 : 240, 60), 26, G.Ink, -1, false);
            }
            // question card
            float slide = (1 - G.Ease(qAge / .3f)) * 26;
            RectangleF card = new RectangleF(140, 104 - slide, 1000, 186);
            G.Fill(g, new RectangleF(card.X, card.Y + 8, card.Width, card.Height), 30, G.PaperDark); G.Fill(g, card, 30, G.White);
            if (!Session.Answered)
            {
                float left = card.X + 40, w = card.Width - 80;
                if (q.Picture != null)
                {
                    bool many = NumberMaker.Handles(topic.Id);
                    float pw = many ? 440 : 170;
                    if (many) Group(g, q.Picture, q.PictureCount, new RectangleF(card.X + 24, card.Y + 14, pw, card.Height - 28));
                    else G.Icon(g, q.Picture, card.X + 114, card.Y + card.Height / 2, 142);
                    left = card.X + 24 + pw + 14; w = card.Right - 34 - left;
                }
                G.Text(g, q.Prompt, new RectangleF(left, card.Y + 16, w, card.Height - 32), 44, G.Ink);
                if (Game.Save.Timer)
                {
                    float k = G.Clamp(clock / TimePerQuestion); RectangleF bar = new RectangleF(card.X + 40, card.Bottom - 20, card.Width - 80, 10);
                    G.Fill(g, bar, 5, G.Mist); if (k > .012f) G.Fill(g, new RectangleF(bar.X, bar.Y, bar.Width * k, 10), 5, k < .25f ? G.Coral : G.Leaf);
                }
            }
            else
            {
                bool ok = Session.Results[Session.Index] == true;
                G.Text(g, praise, new RectangleF(card.X + 40, card.Y + 14, ok ? 560 : 900, 56), 44, ok ? G.LeafDark : G.CoralDark, -1, false);
                if (ok) G.Text(g, "+" + Session.LastPoints, new RectangleF(card.Right - 244, card.Y + 14, 214, 56), 40, G.SunDark, 0, false);
                string e = ok || q.PictureOptions ? "" : Explain(q) + " ";
                G.Text(g, e + q.Fact, new RectangleF(card.X + 40, card.Y + 72, 690, 104), 29, G.Ink, -1);
            }
            // flower bed
            for (int i = 0; i < Session.Questions.Count; i++) G.Dot(g, Slot(i), G.Soil + 5, 25, 9, i == Session.Index && !Session.Answered ? G.C(0x9A6A80) : G.C(0x49303D));
            foreach (Plant p in plants) p.Draw(g, Game.Time);
            Game.Snail.Draw(g, Session.Answered ? new PointF(600, 200) : Game.Pointer);
            DrawButtons(g);
        }

        static void Group(Graphics g, string icon, int n, RectangleF r)
        {
            int cols = n <= 5 ? n : (n + 1) / 2, rows = n <= 5 ? 1 : 2;
            float s = Math.Min(r.Width / cols, r.Height / rows), size = Math.Min(s, 104);
            for (int i = 0; i < n; i++)
            {
                int row = i / cols, inRow = Math.Min(cols, n - row * cols);
                float x = r.X + r.Width / 2 + (i % cols - (inRow - 1) / 2f) * size, y = r.Y + r.Height / 2 + (row - (rows - 1) / 2f) * Math.Min(r.Height / rows, size * 1.15f);
                G.Icon(g, icon, x, y, size * .88f);
            }
        }
    }

    public class ResultScene : Scene
    {
        readonly QuizSession s; readonly List<Plant> plants;
        bool best; int before, starsShown; bool popped;
        public ResultScene(QuizSession session, List<Plant> grown) { s = session; plants = grown; }
        public override void Enter()
        {
            before = Game.Save.StickerCount;
            best = Game.Save.Record(s.Topic.Id, s.Level, s.Stars, s.Score);
            Button again = Add(new Button(250, 478, 240, 78, L.T("again"), delegate { Game.Go(new QuizScene(s.Topic, s.Level)); })); again.Glyph = "again"; again.Colors(G.Sun, G.SunDark, G.Ink);
            bool up = s.Level < 3 && s.Stars >= 2;
            Button more = Add(new Button(514, 478, 516, 78, up ? L.F("try", Topic.LevelName(s.Level + 1)) : L.T("more"),
                delegate { if (up) Game.Go(new QuizScene(s.Topic, s.Level + 1)); else Game.Go(new TopicScene()); }));
            more.Glyph = "next"; more.Colors(G.Coral, G.CoralDark, G.White);
            Button back = Add(new Button(24, 24, 68, 64, "", Escape)); back.Glyph = "back"; back.Colors(G.White, G.PaperDark, G.Ink); back.Depth = 6; back.Radius = 18;
            foreach (Plant p in plants) { p.Delay = 0; p.Age = 5; p.Height *= .6f; }
            Game.Snail.Place(-60, G.Soil + 14, .5f); Game.Snail.TargetX = 62; Game.Snail.Mood = Mood.Happy;
            if (Game.Save.ReadAloud) Game.Say(Speech.Clean(Message() + " " + Count()), L.Code);
        }
        string Message() { return L.T("msg" + (s.CorrectCount == s.Questions.Count ? 4 : s.Stars)); }
        string Count() { return L.F("right", s.CorrectCount, s.Questions.Count); }
        public override void Update(float dt)
        {
            foreach (Plant p in plants) p.Age += dt;
            int want = Math.Min(s.Stars, (int)((Age - .35f) / .4f));
            if (starsShown < want)
            { starsShown++; Game.Mixer.Play(Sfx.Star); Game.Bits.Burst(640 + (starsShown - 2) * 130, 178, 18, 260); if (starsShown == s.Stars && s.Stars >= 2) { Game.Mixer.Play(Sfx.Cheer); Game.Bits.Rain(); } }
            if (!popped && Age > .8f + s.Stars * .4f + .5f)
            { popped = true; if (Game.Popup == null && Game.Save.StickerCount > before && !Game.Busy) Game.Open(new StickerPopup(Game.Save.StickerCount)); }
        }
        public override void Escape() { Game.Go(new TopicScene()); }
        public override void Draw(Graphics g)
        {
            G.Fill(g, new RectangleF(200, 108, 880, 480), 36, G.PaperDark); G.Fill(g, new RectangleF(200, 98, 880, 480), 36, G.White);
            for (int i = 0; i < 3; i++)
            {
                float x = 640 + (i - 1) * 130, y = i == 1 ? 168 : 184;
                G.Star(g, x, y, 42, G.C(0xDDE8E1));
                float a = Age - .35f - (i + 1) * .4f;
                if (i < s.Stars && a > 0) G.Star(g, x, y, 42 * Math.Max(0, G.Back(a / .4f)), G.Sun);
            }
            G.Text(g, Message(), new RectangleF(240, 244, 800, 66), 50, G.Ink, 0, false);
            G.Text(g, Count(), new RectangleF(240, 312, 800, 48), 36, G.LeafDark, 0, false);
            string line = L.F("score", s.Score) + (s.BestStreak > 1 ? "     " + L.F("run", s.BestStreak) : "");
            G.Text(g, line, new RectangleF(240, 362, 800, 40), 29, G.InkSoft, 0, false);
            if (best && s.Score > 0) { G.Fill(g, new RectangleF(520, 412, 240, 44), 22, G.C(0xFFE9AE)); G.Text(g, L.T("best.new"), new RectangleF(520, 411, 240, 44), 25, G.Ink, 0, false); }
            else G.Text(g, L.F("best", Game.Save.BestFor(s.Topic.Id, s.Level)), new RectangleF(240, 411, 800, 44), 25, G.InkSoft, 0, false);
            foreach (Plant p in plants) p.Draw(g, Game.Time);
            Game.Snail.Draw(g, Game.Pointer);
            DrawButtons(g);
        }
    }

    public class StickerPopup : Scene
    {
        readonly int to;
        public StickerPopup(int count) { to = count; }
        public override void Enter()
        {
            Button b = Add(new Button(500, 498, 280, 78, L.T("hooray"), delegate { Game.Close(); })); b.Colors(G.Coral, G.CoralDark, G.White);
            Game.Mixer.Play(Sfx.Cheer); Game.Bits.Burst(640, 330, 60, 480);
        }
        public override void Escape() { Game.Close(); }
        public override bool Key(Keys k) { if (k == Keys.Enter || k == Keys.Space) { Game.Press(Buttons[0]); return true; } return false; }
        public override void Draw(Graphics g)
        {
            G.Fill(g, new RectangleF(340, 116, 600, 496), 36, G.White);
            G.Text(g, L.T("won"), new RectangleF(370, 138, 540, 70), 44, G.Ink, 0, false);
            G.Dot(g, 640, 350, 126, 126, G.C(0xFFF0C7));
            G.Icon(g, SaveData.Stickers[to - 1], 640, 350, 180, .6f + .4f * G.Back(Age / .5f));
            DrawButtons(g);
        }
    }

    public class StickerScene : Scene
    {
        public override void Enter()
        {
            Button back = Add(new Button(24, 24, 68, 64, "", Escape)); back.Glyph = "back"; back.Colors(G.White, G.PaperDark, G.Ink); back.Depth = 6; back.Radius = 18;
            Game.Snail.Place(-60, G.Soil + 12, .5f); Game.Snail.TargetX = 110;
        }
        public override void Escape() { Game.Go(new TitleScene()); }
        public override void Draw(Graphics g)
        {
            G.Text(g, L.T("mystickers"), new RectangleF(280, 26, 720, 64), 48, G.Ink, 0, false);
            TopicScene.StarCount(g, Game.Save.TotalStars);
            int have = Game.Save.StickerCount;
            G.Fill(g, new RectangleF(84, 118, 1112, 466), 34, G.PaperDark); G.Fill(g, new RectangleF(84, 108, 1112, 466), 34, G.White);
            for (int i = 0; i < SaveData.Stickers.Length; i++)
            {
                float x = 169 + i % 8 * 134.5f, y = 192 + i / 8 * 149;
                if (i < have)
                {
                    float z = G.Back((Age - .2f - i * .03f) / .35f); if (Age < .2f + i * .03f) continue;
                    G.Dot(g, x, y, 58 * z, 58 * z, G.C(i % 3 == 0 ? 0xFFF0C7u : i % 3 == 1 ? 0xD9F1E1u : 0xFBDDE8u)); G.Icon(g, SaveData.Stickers[i], x, y, 86, z);
                }
                else
                {
                    using (Pen p = new Pen(G.C(0xB4C9BD), 4)) { p.DashStyle = DashStyle.Dash; g.DrawEllipse(p, x - 54, y - 54, 108, 108); }
                    G.Star(g, x - 19, y + 1, 12, G.C(0xB4C9BD)); G.Text(g, ((i + 1) * SaveData.StarsPerSticker).ToString(), new RectangleF(x - 4, y - 22, 46, 44), 29, G.InkSoft, 0, false);
                }
            }
            int left = (have + 1) * SaveData.StarsPerSticker - Game.Save.TotalStars;
            G.Text(g, have == SaveData.Stickers.Length ? L.T("all") : left == 1 ? L.T("need1") : L.F("need", left),
                new RectangleF(280, 590, 720, 46), 30, G.Ink, 0, false);
            Game.Snail.Draw(g, Game.Pointer);
            DrawButtons(g);
        }
    }

    public class SettingsScene : Scene
    {
        class Row { public string Name, Note; public Func<bool> Get; public Action Flip; public float Knob; }
        readonly List<Row> rows = new List<Row>();
        void AddRow(string name, string note, Func<bool> get, Action flip)
        {
            Row r = new Row(); r.Name = name; r.Note = note; r.Get = get; r.Flip = flip; r.Knob = get() ? 1 : 0;
            Button b = Add(new Button(260, 116 + rows.Count * 84, 760, 74, name, delegate { r.Flip(); Game.Save.Save(); Game.ApplySound(); }));
            b.Colors(G.White, G.PaperDark, G.Ink); b.Depth = 5; b.Paint = PaintRow; rows.Add(r);
        }
        public override void Enter()
        {
            SaveData s = Game.Save;
            AddRow(L.T("music"), "", delegate { return s.Music; }, delegate { s.Music = !s.Music; });
            AddRow(L.T("sounds"), "", delegate { return s.Sounds; }, delegate { s.Sounds = !s.Sounds; });
            AddRow(L.T("read"), Game.CanSpeak(L.Code) ? "" : L.T("note.voice"), delegate { return s.ReadAloud; }, delegate { s.ReadAloud = !s.ReadAloud; if (!s.ReadAloud) Game.Hush(); });
            AddRow(L.T("timer"), L.F("note.timer", 25), delegate { return s.Timer; }, delegate { s.Timer = !s.Timer; });
            AddRow(L.T("full"), L.T("note.full"), delegate { return s.FullScreen; }, delegate { Game.ToggleFullScreen(); });
            Button reset = Add(new Button(260, 544, 242, 66, L.T("startover"), delegate { Game.Open(new GrownUpPopup()); })); reset.Glyph = "again";
            Button lang = Add(new Button(519, 544, 242, 66, L.T("language"), delegate { Game.Go(new LanguageScene(false)); })); lang.Glyph = "globe";
            Button about = Add(new Button(778, 544, 242, 66, L.T("about"), delegate { Game.Open(new AboutPopup()); }));
            foreach (Button b in new Button[] { reset, lang, about }) { b.Size = 25; b.Depth = 6; b.Colors(G.Lilac, G.C(0xB7A3BF), G.Ink); }
            Button back = Add(new Button(24, 24, 68, 64, "", Escape)); back.Glyph = "back"; back.Colors(G.White, G.PaperDark, G.Ink); back.Depth = 6; back.Radius = 18;
            Game.Snail.Place(-60, G.Soil + 12, .5f); Game.Snail.TargetX = 110;
        }
        public override void Update(float dt) { foreach (Row r in rows) r.Knob += ((r.Get() ? 1 : 0) - r.Knob) * Math.Min(1, dt * 16); }
        void PaintRow(Graphics g, Button b, RectangleF f)
        {
            Row r = rows[Buttons.IndexOf(b)];
            G.Text(g, r.Name, new RectangleF(f.X + 30, f.Y + 4, r.Note == "" ? 580 : 330, f.Height - 8), 31, G.Ink, -1);
            if (r.Note != "") G.Text(g, r.Note, new RectangleF(f.X + 380, f.Y + 4, 250, f.Height - 8), 21, G.InkSoft, 1);
            RectangleF t = new RectangleF(f.Right - 112, f.Y + 15, 84, 44);
            G.Fill(g, t, 22, G.Mix(G.C(0x9B8AA1), G.Leaf, r.Knob)); G.Dot(g, t.X + 22 + 40 * r.Knob, t.Y + 22, 17, 17, G.White);
            if (r.Get()) G.Glyph(g, "tick", t.X + 22 + 40 * r.Knob, t.Y + 22, 18, G.Leaf);
        }
        public override void Escape() { Game.Go(new TitleScene()); }
        public override void Draw(Graphics g)
        {
            G.Text(g, L.T("settings"), new RectangleF(280, 26, 720, 64), 48, G.Ink, 0, false);
            Game.Snail.Draw(g, Game.Pointer);
            DrawButtons(g);
        }
    }

    /// <summary>A yes or no question. The safe choice is first and bigger.</summary>
    public class AskPopup : Scene
    {
        readonly string title, note, no, yes; readonly Action act;
        public AskPopup(string title, string note, string no, string yes, Action act) { this.title = title; this.note = note; this.no = no; this.yes = yes; this.act = act; }
        public override void Enter()
        {
            Button a = Add(new Button(354, 402, 320, 80, no, delegate { Game.Close(); }));
            Button b = Add(new Button(698, 402, 228, 80, yes, act)); b.Colors(G.Lilac, G.C(0xC4B3CB), G.Ink); Game.Focus(a);
        }
        public override void Escape() { Game.Close(); }
        public override void Draw(Graphics g)
        {
            G.Fill(g, new RectangleF(310, 210, 660, 312), 36, G.White);
            G.Text(g, title, new RectangleF(340, 236, 600, 66), 44, G.Ink, 0, false);
            G.Text(g, note, new RectangleF(340, 308, 600, 60), 27, G.InkSoft);
            DrawButtons(g);
        }
    }

    /// <summary>A sum that young children cannot easily guess, before progress is erased.</summary>
    public class GrownUpPopup : Scene
    {
        int a, b; string msg = L.T("ask");
        public override void Enter()
        {
            Buttons.Clear();
            a = Game.Rnd.Next(6, 10); b = Game.Rnd.Next(12, 19);
            int right = a * b, spot = Game.Rnd.Next(4);
            int[] off = { -a, a, 10, -10 };
            for (int i = 0; i < 4; i++)
            {
                bool ok = i == spot; int v = ok ? right : right + off[i];
                Button o = Add(new Button(354 + i * 146, 366, 134, 74, v.ToString(), delegate { if (ok) Confirm(); else { Enter(); msg = L.T("wrongsum"); } }));
                o.Colors(G.Mist, G.PaperDark, G.Ink);
            }
            Button c = Add(new Button(500, 474, 280, 66, L.T("cancel"), delegate { Game.Close(); })); c.Size = 28; c.Colors(G.Lilac, G.C(0xC4B3CB), G.Ink);
        }
        void Confirm()
        { Game.Open(new AskPopup(L.T("erase.q"), L.T("erase.note"), L.T("keepthem"), L.T("erase"), delegate { Game.Save.ResetProgress(); Game.Close(); })); }
        public override void Escape() { Game.Close(); }
        public override void Draw(Graphics g)
        {
            G.Fill(g, new RectangleF(310, 164, 660, 408), 36, G.White);
            G.Text(g, L.T("grown"), new RectangleF(340, 184, 600, 60), 42, G.Ink, 0, false);
            G.Text(g, msg, new RectangleF(340, 244, 600, 40), 25, G.InkSoft, 0, false);
            G.Text(g, L.F("whatis", a + " × " + b), new RectangleF(340, 290, 600, 60), 40, G.Ink, 0, false);
            DrawButtons(g);
        }
    }

    public class AboutPopup : Scene
    {
        public override void Enter() { Add(new Button(500, 510, 280, 74, L.T("close"), delegate { Game.Close(); })); }
        public override void Escape() { Game.Close(); }
        public override void Draw(Graphics g)
        {
            G.Fill(g, new RectangleF(250, 108, 780, 506), 36, G.White);
            G.Text(g, L.T("title1") + " " + L.T("title2"), new RectangleF(290, 128, 700, 62), 42, G.Ink, 0, false);
            string[] t = {
                L.T(Google.Ready ? "about1g" : "about1"), L.T("about2"),
                "Pictures: Noto Emoji by Google, Apache License 2.0. Lettering: Fredoka, Mali, Baloo 2, Baloo Thambi 2 and Noto Sans SC, SIL Open Font License." + (L.FromGoogle != null ? " Translated by Google Translate." : "") + " Version " + Program.Version + "." };
            for (int i = 0; i < 3; i++) G.Text(g, t[i], new RectangleF(290, 194 + i * 104, 700, 100), i == 2 ? 20 : 25, i == 2 ? G.InkSoft : G.Ink, -1);
            DrawButtons(g);
        }
    }
}
