using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

[assembly: AssemblyTitle("Pebble's Quiz Garden")]
[assembly: AssemblyProduct("Pebble's Quiz Garden")]
[assembly: AssemblyVersion("1.2.0.0")]
[assembly: AssemblyFileVersion("1.2.0.0")]

namespace PebbleQuiz
{
    public static class Program
    {
        public const string Version = "1.2";
        [DllImport("user32.dll")] static extern bool SetProcessDPIAware();

        [STAThread]
        public static void Main()
        {
            try { SetProcessDPIAware(); } catch (Exception) { }     // keeps text sharp on high resolution screens
            Application.EnableVisualStyles();
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += delegate(object s, System.Threading.ThreadExceptionEventArgs e) { Crash(e.Exception); };
            try { using (GameWindow w = new GameWindow()) Application.Run(w); }
            catch (Exception e) { Crash(e); }
        }

        static void Crash(Exception e)
        {
            string file = Path.Combine(Path.GetDirectoryName(SaveData.DefaultPath()), "error.txt");
            try { Directory.CreateDirectory(Path.GetDirectoryName(file)); File.WriteAllText(file, DateTime.Now + "\r\n" + e); } catch (Exception) { }
            MessageBox.Show("Sorry, the game had a problem and needs to close.\n\nDetails were saved here:\n" + file, "Pebble's Quiz Garden");
            Environment.Exit(1);
        }
    }

    /// <summary>The Windows window. It passes mouse, touch and keys to the game and draws about 60 times a second.</summary>
    public class GameWindow : Form
    {
        readonly Game game;
        readonly Timer timer = new Timer();
        readonly Stopwatch watch = Stopwatch.StartNew();
        double last;
        Rectangle normal;

        public GameWindow()
        {
            Text = "Pebble's Quiz Garden";
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Opaque, true);
            AutoScaleMode = AutoScaleMode.None;
            StartPosition = FormStartPosition.CenterScreen;
            Rectangle area = Screen.PrimaryScreen.WorkingArea;
            float s = Math.Min(1.5f, Math.Min(area.Width * .85f / G.W, area.Height * .85f / G.H));
            ClientSize = new Size((int)(G.W * s), (int)(G.H * s));
            MinimumSize = new Size(660, 420);
            try { using (Stream i = Res.Open("game.ico")) Icon = new Icon(i); } catch (Exception) { }
            Google.Setup(AppDomain.CurrentDomain.BaseDirectory, Path.GetDirectoryName(SaveData.DefaultPath()));
            game = new Game(new SaveData(SaveData.DefaultPath()), new Random(), true);
            game.Quit += delegate { Close(); };
            game.FullScreenChanged += ApplyFullScreen;
            game.Resize(ClientSize.Width, ClientSize.Height);
            timer.Interval = 15;
            timer.Tick += delegate { Step(); };
            timer.Start();
        }

        protected override void OnLoad(EventArgs e) { base.OnLoad(e); if (game.Save.FullScreen) ApplyFullScreen(); }

        void Step()
        {
            double now = watch.Elapsed.TotalSeconds; float dt = (float)(now - last); last = now;
            if (WindowState == FormWindowState.Minimized) return;
            game.Update(dt);
            Cursor want = game.OverButton ? Cursors.Hand : Cursors.Default;
            if (Cursor != want) Cursor = want;
            Invalidate();
        }

        void ApplyFullScreen()
        {
            if (game.Save.FullScreen)
            {
                normal = WindowState == FormWindowState.Normal ? Bounds : RestoreBounds;
                Rectangle b = Screen.FromControl(this).Bounds;
                FormBorderStyle = FormBorderStyle.None; WindowState = FormWindowState.Normal; Bounds = b;
            }
            else { FormBorderStyle = FormBorderStyle.Sizable; if (normal.Width > 0) Bounds = normal; }
        }

        protected override void OnPaint(PaintEventArgs e) { game.Draw(e.Graphics); }
        protected override void OnResize(EventArgs e)
        { base.OnResize(e); if (game != null && ClientSize.Width > 0 && ClientSize.Height > 0) { game.Resize(ClientSize.Width, ClientSize.Height); Invalidate(); } }
        protected override void OnMouseMove(MouseEventArgs e) { game.PointerMove(e.X, e.Y); }
        protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) game.PointerDown(e.X, e.Y); }
        protected override void OnMouseUp(MouseEventArgs e) { if (e.Button == MouseButtons.Left) game.PointerUp(e.X, e.Y); }
        protected override void OnActivated(EventArgs e) { base.OnActivated(e); game.Mixer.Paused = false; }
        protected override void OnDeactivate(EventArgs e) { base.OnDeactivate(e); game.Mixer.Paused = true; game.CancelPointer(); }
        protected override bool ProcessCmdKey(ref Message m, Keys k)
        { return game.KeyDown(k & Keys.KeyCode, (k & Keys.Shift) != 0) || base.ProcessCmdKey(ref m, k); }
        protected override void OnFormClosed(FormClosedEventArgs e) { timer.Stop(); game.Save.Save(); game.Dispose(); base.OnFormClosed(e); }
    }
}
