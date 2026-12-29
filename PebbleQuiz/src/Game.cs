using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace PebbleQuiz
{
    /// <summary>A screen or a pop-up. It owns its buttons.</summary>
    public abstract class Scene
    {
        public Game Game;
        public readonly List<Button> Buttons = new List<Button>();
        public float Age;
        protected Button Add(Button b) { Buttons.Add(b); return b; }
        public virtual void Enter() { }
        public virtual void Update(float dt) { }
        public abstract void Draw(Graphics g);
        public virtual void DrawFront(Graphics g) { }
        public virtual bool Key(Keys k) { return false; }
        public virtual void Escape() { }
        protected void DrawButtons(Graphics g) { foreach (Button b in Buttons) b.Draw(g, Game.IsFocused(b)); }
    }

    /// <summary>Holds everything the game needs. Knows nothing about windows, so tests can run it too.</summary>
    public class Game : IDisposable
    {
        public readonly SaveData Save;
        public readonly Random Rnd;
        public readonly QuestionBank Bank;
        public readonly Mixer Mixer = new Mixer();
        public readonly Speech Speech;
        public readonly Snail Snail = new Snail();
        public readonly Particles Bits = new Particles();
        public Scene Scene { get; private set; }
        public Scene Popup { get; private set; }
        public double Time;
        public PointF Pointer = new PointF(900, 300);
        public RectangleF View = new RectangleF(0, 0, G.W, G.H);
        public event Action Quit = delegate { };
        public event Action FullScreenChanged = delegate { };

        Scene next;
        float wipe = 1;             // 0..1 closes, 1..2 opens
        bool wiping;
        Button hot, pressed;
        int focus = -1;
        float scale = 1, offX, offY, speechLeft;
        int width = 1280, height = 720;
        Bitmap background;

        public Game(SaveData save, Random rnd, bool withSound)
        {
            Save = save; Rnd = rnd;
            L.Load(Save.Language == "" ? L.Guess() : Save.Language);
            Bank = new QuestionBank(rnd);
            Speech = withSound ? new Speech() : null;
            ApplySound();
            if (withSound) Mixer.Start();
            Scene = Save.Language == "" ? (Scene)new LanguageScene(true) : new TitleScene(); Scene.Game = this; Scene.Enter();
        }

        public void ApplySound() { Mixer.MusicOn = Save.Music; Mixer.SoundsOn = Save.Sounds; }
        public void SetLanguage(string code) { Save.Language = code; Save.Save(); L.Load(code); Bank.Load(); G.ForgetText(); }
        /// <summary>Uses the chosen language, asking Google Translate first when it is set up.</summary>
        public void ChooseLanguage(string code)
        {
            if (code != "en" && Google.Ready && !Google.IsFresh(code)) Open(new TranslatePopup(code));
            else { SetLanguage(code); Go(new TitleScene()); }
        }
        public bool CanSpeak(string lang) { return Speech != null && Speech.Has(lang); }
        public void Say(string s, string lang)
        {
            if (!CanSpeak(lang)) return;
            Speech.Say(s, lang); speechLeft = 1 + s.Length * (lang.StartsWith("zh") || lang == "ja" || lang == "ko" ? .25f : .075f);
        }
        public void Hush() { if (speechLeft > 0 && Speech != null) Speech.Hush(); speechLeft = 0; }
        public void Leave() { Quit(); }
        public void ToggleFullScreen() { Save.FullScreen = !Save.FullScreen; Save.Save(); FullScreenChanged(); }

        // ---- moving between screens ----
        public void Go(Scene s) { if (wiping) return; next = s; wiping = true; wipe = 0; Hush(); }
        public void Open(Scene p) { ClearInput(); Popup = p; p.Game = this; p.Enter(); }
        public void Close() { Popup = null; ClearInput(); }
        void ClearInput() { hot = pressed = null; focus = -1; }
        Scene Active { get { return Popup ?? Scene; } }
        public bool Busy { get { return wiping; } }

        public void Update(float dt)
        {
            dt = Math.Min(dt, .05f);
            Time += dt;
            if (speechLeft > 0) speechLeft -= dt;
            Mixer.Ducked = speechLeft > 0;
            if (wiping)
            {
                wipe += dt / .32f;
                if (wipe >= 1 && next != null)
                {
                    Popup = null; Bits.Clear(); ClearInput();
                    Scene = next; next = null; Scene.Game = this; Scene.Enter();
                }
                if (wipe >= 2) wiping = false;
            }
            Scene.Age += dt;
            Scene.Update(dt);
            if (Popup != null) { Popup.Age += dt; Popup.Update(dt); }
            hot = wiping ? null : Find(Pointer);
            foreach (Button b in Scene.Buttons) b.Update(dt, b == hot, b == pressed);
            if (Popup != null) foreach (Button b in Popup.Buttons) b.Update(dt, b == hot, b == pressed);
            Snail.Update(dt);
            Bits.Update(dt);
        }

        // ---- drawing ----
        public void Resize(int w, int h)
        {
            width = Math.Max(1, w); height = Math.Max(1, h);
            scale = Math.Min(width / G.W, height / G.H);
            offX = (width - G.W * scale) / 2; offY = (height - G.H * scale) / 2;
            View = new RectangleF(-offX / scale, -offY / scale, width / scale, height / scale);
            G.SetScale(scale);
            if (background != null) background.Dispose();
            background = new Bitmap(width, height, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(background)) { Setup(g); Scenery.Paint(g, View); }
        }

        void Setup(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.InterpolationMode = InterpolationMode.Bilinear;
            g.ResetTransform();
            g.TranslateTransform(offX, offY); g.ScaleTransform(scale, scale);
        }

        public void Draw(Graphics g)
        {
            if (background == null) Resize(width, height);
            g.ResetTransform();
            g.CompositingMode = CompositingMode.SourceCopy;
            g.DrawImage(background, new Rectangle(0, 0, width, height), 0, 0, width, height, GraphicsUnit.Pixel);
            g.CompositingMode = CompositingMode.SourceOver;
            Setup(g);
            Scenery.Clouds(g, View, Time);
            Scene.Draw(g);
            Scene.DrawFront(g);
            if (Popup != null)
            {
                using (SolidBrush b = new SolidBrush(G.Fade(G.Ink, .55f * G.Clamp(Popup.Age * 6)))) g.FillRectangle(b, RectangleF.Inflate(View, 2, 2));
                GraphicsState s = g.Save();
                float z = .85f + .15f * G.Back(Popup.Age / .3f);
                g.TranslateTransform(G.W / 2, G.H / 2); g.ScaleTransform(z, z); g.TranslateTransform(-G.W / 2, -G.H / 2);
                Popup.Draw(g);
                g.Restore(s);
            }
            Bits.Draw(g);
            if (wiping) DrawWipe(g);
        }

        void DrawWipe(Graphics g)
        {
            float far = (float)Math.Sqrt(View.Width * View.Width + View.Height * View.Height) / 2 + 10;
            float k = wipe < 1 ? 1 - G.Ease(wipe) : wipe < 2 ? (wipe - 1) * (wipe - 1) : 1, r = far * k;
            using (GraphicsPath p = new GraphicsPath(FillMode.Alternate))
            {
                p.AddRectangle(RectangleF.Inflate(View, 4, 4));
                if (r > 1) p.AddEllipse(G.W / 2 - r, G.H / 2 - r, r * 2, r * 2);
                using (SolidBrush b = new SolidBrush(G.LeafDark)) g.FillPath(b, p);
            }
        }

        // ---- input ----
        Button Find(PointF p)
        {
            List<Button> l = Active.Buttons;
            for (int i = l.Count - 1; i >= 0; i--)
                if (l[i].Visible && l[i].Enabled && RectangleF.Inflate(l[i].R, 4, 6).Contains(p)) return l[i];
            return null;
        }
        PointF ToPage(int x, int y) { return new PointF((x - offX) / scale, (y - offY) / scale); }
        public Point ToWindow(float x, float y) { return new Point((int)(x * scale + offX), (int)(y * scale + offY)); }
        public bool OverButton { get { return hot != null; } }
        public bool IsFocused(Button b) { List<Button> l = Active.Buttons; return focus >= 0 && focus < l.Count && l[focus] == b; }

        public void PointerMove(int x, int y) { Pointer = ToPage(x, y); }
        public void PointerDown(int x, int y) { Pointer = ToPage(x, y); focus = -1; pressed = wiping ? null : Find(Pointer); }
        public void PointerUp(int x, int y)
        {
            Pointer = ToPage(x, y);
            Button b = pressed; pressed = null;
            if (b != null && !wiping && Find(Pointer) == b) Press(b);
        }
        public void CancelPointer() { pressed = null; }

        public void Press(Button b)
        {
            if (!b.Enabled || !b.Visible || wiping) return;
            Mixer.Play(b.Sound);
            if (b.Click != null) b.Click();
        }

        public bool KeyDown(Keys k, bool shift)
        {
            if (k == Keys.F11) { ToggleFullScreen(); return true; }
            if (wiping) return true;
            if (k == Keys.Escape) { Active.Escape(); return true; }
            if (Active.Key(k)) return true;
            if (k == Keys.Tab) { Cycle(shift ? -1 : 1); return true; }
            if (k == Keys.Left || k == Keys.Right || k == Keys.Up || k == Keys.Down) { Arrow(k); return true; }
            if (k == Keys.Enter || k == Keys.Space)
            {
                List<Button> l = Active.Buttons;
                if (focus >= 0 && focus < l.Count) { Press(l[focus]); return true; }
            }
            return false;
        }

        public void Focus(Button b) { focus = Active.Buttons.IndexOf(b); }

        void Cycle(int d)
        {
            List<Button> l = Active.Buttons;
            for (int n = 0; n < l.Count; n++)
            {
                focus = focus < 0 ? (d > 0 ? 0 : l.Count - 1) : (focus + d + l.Count) % l.Count;
                if (l[focus].Enabled && l[focus].Visible) return;
            }
            focus = -1;
        }

        void Arrow(Keys k)
        {
            List<Button> l = Active.Buttons;
            if (focus < 0 || focus >= l.Count) { focus = -1; Cycle(1); return; }
            RectangleF a = l[focus].R;
            float ax = a.X + a.Width / 2, ay = a.Y + a.Height / 2, best = 1e9f; int pick = -1;
            for (int i = 0; i < l.Count; i++)
            {
                if (i == focus || !l[i].Enabled || !l[i].Visible) continue;
                float dx = l[i].R.X + l[i].R.Width / 2 - ax, dy = l[i].R.Y + l[i].R.Height / 2 - ay;
                float along = k == Keys.Left ? -dx : k == Keys.Right ? dx : k == Keys.Up ? -dy : dy;
                float side = k == Keys.Left || k == Keys.Right ? Math.Abs(dy) : Math.Abs(dx);
                if (along > 5 && along + side * 2.5f < best) { best = along + side * 2.5f; pick = i; }
            }
            if (pick >= 0) focus = pick;
        }

        public void Dispose() { Hush(); Mixer.Dispose(); if (background != null) background.Dispose(); }
    }
}
