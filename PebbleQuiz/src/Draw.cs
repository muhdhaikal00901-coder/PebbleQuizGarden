using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace PebbleQuiz
{
    /// <summary>Colours, fonts and shape helpers. Everything is drawn on a 1280 x 720 page that is scaled to the window.</summary>
    public static class G
    {
        public const float W = 1280, H = 720, Soil = 648;

        public static readonly Color Ink = C(0x3B2240), InkSoft = C(0x705A76), White = Color.White,
            Leaf = C(0x2E9C5B), LeafDark = C(0x1C6F3E), Sun = C(0xFFC233), SunDark = C(0xD98A00),
            Coral = C(0xE4513F), CoralDark = C(0xA8301F), Paper = C(0xFFFFFF), PaperDark = C(0xBFD5C9),
            Mist = C(0xE8F3EC), Lilac = C(0xE7DDEB), Earth = C(0x5B3A4B), EarthLight = C(0x7A5063);

        public static Color C(uint rgb) { return Color.FromArgb(255, (int)(rgb >> 16) & 255, (int)(rgb >> 8) & 255, (int)rgb & 255); }
        public static Color Fade(Color c, float a) { return Color.FromArgb((int)(c.A * Clamp(a)), c); }
        public static Color Mix(Color a, Color b, float t)
        { t = Clamp(t); return Color.FromArgb((int)(a.R + (b.R - a.R) * t), (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t)); }
        public static float Clamp(float v) { return v < 0 ? 0 : v > 1 ? 1 : v; }
        public static float Sin(double a) { return (float)Math.Sin(a); }
        public static float Cos(double a) { return (float)Math.Cos(a); }
        public static float Ease(float t) { t = Clamp(t); return 1 - (1 - t) * (1 - t) * (1 - t); }
        /// <summary>Goes a little past the end and settles back.</summary>
        public static float Back(float t) { t = Clamp(t) - 1; return 1 + 2.7f * t * t * t + 1.7f * t * t; }

        // ---- lettering ----
        // Letters are drawn from outlines in assets/letters.bin, so text is the same on every computer and no fonts are needed.
        // Thai, Hindi and Tamil letters join and stack, so whole words of those are stored already put together.
        class Shape { public float Wide; public PointF[] Pts; public byte[] Types; }
        class Glyph1 { public Shape S; public float X, Y; }
        class Word { public List<Glyph1> Parts = new List<Glyph1>(); public float Wide; public bool Space, BreakBefore; }
        class Block { public GraphicsPath Path; public float Size; }
        static Dictionary<char, Shape> letters;
        static Dictionary<string, Word> joined;
        static readonly Dictionary<string, Block> blocks = new Dictionary<string, Block>();
        static readonly Dictionary<string, List<Word>> split = new Dictionary<string, List<Word>>();
        const float Cap = 0.70f;        // height of a capital letter, relative to the text size
        /// <summary>For tests: told about text that had to shrink (text, wanted size, used size).</summary>
        public static Action<string, float, float> Shrunk = delegate { };

        static void LoadLetters()
        {
            letters = new Dictionary<char, Shape>(); joined = new Dictionary<string, Word>();
            using (BinaryReader r = new BinaryReader(Res.Open("letters.bin")))
            {
                Shape[] all = new Shape[r.ReadUInt16()];
                for (int i = 0; i < all.Length; i++)
                {
                    Shape l = all[i] = new Shape(); l.Wide = r.ReadInt16() / 1000f;
                    int k = r.ReadUInt16(); l.Pts = new PointF[k]; l.Types = new byte[k];
                    for (int j = 0; j < k; j++) { float x = r.ReadInt16() / 1000f, y = r.ReadInt16() / 1000f; l.Pts[j] = new PointF(x, -y); l.Types[j] = r.ReadByte(); }
                }
                for (int n = r.ReadUInt16(); n > 0; n--) { char c = (char)r.ReadUInt16(); letters[c] = all[r.ReadUInt16()]; }
                for (int n = r.ReadUInt16(); n > 0; n--)
                {
                    int len = r.ReadByte(), k = r.ReadByte(); char[] c = new char[len];
                    for (int i = 0; i < len; i++) c[i] = (char)r.ReadUInt16();
                    Word w = new Word();
                    while (k-- > 0)
                    {
                        Glyph1 g = new Glyph1(); g.S = all[r.ReadUInt16()]; g.X = w.Wide + r.ReadInt16() / 1000f; g.Y = -r.ReadInt16() / 1000f;
                        w.Wide += r.ReadInt16() / 1000f; w.Parts.Add(g);
                    }
                    joined[new string(c)] = w;
                }
            }
        }

        /// <summary>0 = simple letters, 9 = Chinese and Japanese, anything else = scripts whose letters join into words.</summary>
        static int Script(char c)
        {
            if (c < 0x0900) return 0;
            if (c >= 0x0E00 && c <= 0x0E7F) return 1;
            if (c <= 0x097F) return 2;
            if (c >= 0x0B80 && c <= 0x0BFF) return 3;
            if (c <= 0x0DFF) return 20 + (c >> 7);      // Bengali, Punjabi, Gujarati, Telugu, Kannada, Malayalam, Sinhala
            if (c >= 0x0E80 && c <= 0x0EFF) return 13;  // Lao
            if (c >= 0xAC00 && c <= 0xD7A3) return 14;  // Korean
            return c >= 0x2E80 ? 9 : 0;
        }
        static bool Joins(int k) { return k != 0 && k != 9; }

        /// <summary>Letters or words that assets/letters.bin does not have. Tests use this.</summary>
        public static List<string> Missing(string s)
        {
            if (letters == null) LoadLetters();
            List<string> bad = new List<string>();
            foreach (string run in Runs(s))
                if (Joins(Script(run[0]))) { if (!joined.ContainsKey(run)) bad.Add(run); }
                else foreach (char c in run) if (c != '\u200B' && !letters.ContainsKey(c)) bad.Add(c.ToString());
            return bad;
        }

        static List<string> Runs(string s)
        {
            List<string> o = new List<string>();
            for (int i = 0; i < s.Length; )
            {
                int j = i + 1, k = Script(s[i]);
                if (Joins(k)) while (j < s.Length && (Script(s[j]) == k || s[j] == '\u200C' || s[j] == '\u200D')) j++;
                o.Add(s.Substring(i, j - i)); i = j;
            }
            return o;
        }

        static List<Word> Split(string s)
        {
            List<Word> o;
            if (split.TryGetValue(s, out o)) return o;
            if (letters == null) LoadLetters();
            if (split.Count > 2000) split.Clear();
            o = new List<Word>();
            const string noStart = ".,!?:;)-%”，。！？：；）、”」』ーっゃゅょッャュョ\u00BB\u0964", noEnd = "(“（";
            bool gap = true; char prev = ' ';
            // Google Translate uses words the game has no ready lettering for. Then the whole text is drawn with one Windows font.
            bool windows = false;
            foreach (string x in Runs(s))
                if (Joins(Script(x[0])) ? !joined.ContainsKey(x) : Script(x[0]) == 9 && !letters.ContainsKey(x[0])) windows = true;
            foreach (string run in windows ? SplitThai(Runs(s)) : Runs(s))
            {
                char c = run[0];
                if (c == '\u200B') { gap = true; continue; }
                if (windows && (c == 0x0E40 || c == 0x0E41 || c == 0x0E42 || c == 0x0E43 || c == 0x0E44 || (c >= 0x0EC0 && c <= 0x0EC4)) && Script(prev) == Script(c)) gap = true;
                bool cjk = Script(c) == 9 || Script(prev) == 9;
                Word w = new Word();
                w.Space = c == ' ';
                w.BreakBefore = !w.Space && (gap || cjk) && noStart.IndexOf(c) < 0 && noEnd.IndexOf(prev) < 0;
                Word from; Shape l;
                if (!windows && joined.TryGetValue(run, out from)) { w.Parts = from.Parts; w.Wide = from.Wide; }
                else if (run.Length == 1 && !(windows && Script(c) == 9) && letters.TryGetValue(c, out l)) { Glyph1 g = new Glyph1(); g.S = l; w.Parts.Add(g); w.Wide = l.Wide; }
                else FromWindows(w, run);
                o.Add(w); gap = w.Space; prev = run[run.Length - 1];
            }
            split[s] = o;
            return o;
        }

        /// <summary>Thai and Lao have no spaces. A line may always break before the vowels that are written first.</summary>
        static List<string> SplitThai(List<string> runs)
        {
            List<string> o = new List<string>();
            foreach (string run in runs)
            {
                int k = Script(run[0]), from = 0;
                if (k == 1 || k == 13)
                    for (int i = 1; i < run.Length; i++)
                        if ((run[i] >= 0x0E40 && run[i] <= 0x0E44) || (run[i] >= 0x0EC0 && run[i] <= 0x0EC4)) { o.Add(run.Substring(from, i - from)); from = i; }
                o.Add(run.Substring(from));
            }
            return o;
        }

        static string WindowsFont(int k)
        {
            switch (k)
            {
                case 0: return "Segoe UI";
                case 1: case 13: return "Leelawadee UI";
                case 14: return "Malgun Gothic";
                case 9: return L.Code == "ja" ? "Yu Gothic UI" : L.Code == "zh-TW" ? "Microsoft JhengHei UI" : "Microsoft YaHei";
                default: return "Nirmala UI";
            }
        }
        static FontFamily OpenFont(string name) { try { return new FontFamily(name); } catch (Exception) { return new FontFamily(System.Drawing.Text.GenericFontFamilies.SansSerif); } }

        /// <summary>For text that was added without running tools/make_languages.py: borrows the letters of a Windows font.</summary>
        static void FromWindows(Word w, string run)
        {
            try
            {
                int k = Script(run[0]);
                using (FontFamily f = OpenFont(WindowsFont(k)))
                using (GraphicsPath p = new GraphicsPath())
                {
                    p.AddString(run, f, (int)FontStyle.Bold, 1000, new PointF(0, 0), StringFormat.GenericTypographic);
                    if (p.PointCount == 0) { w.Wide = .3f; return; }
                    float up = 1000f * f.GetCellAscent(FontStyle.Bold) / f.GetEmHeight(FontStyle.Bold);
                    Glyph1 g = new Glyph1(); g.S = new Shape(); g.S.Pts = p.PathPoints; g.S.Types = p.PathTypes;
                    for (int i = 0; i < g.S.Pts.Length; i++) g.S.Pts[i] = new PointF(g.S.Pts[i].X / 1000f, (g.S.Pts[i].Y - up) / 1000f);
                    w.Parts.Add(g); w.Wide = p.GetBounds().Right / 1000f + .05f;
                }
            }
            catch (Exception) { w.Wide = .3f; }
        }

        static float Wide(List<Word> l) { float w = 0; foreach (Word x in l) w += x.Wide; return w; }
        /// <summary>Call after a language change, because the Windows font may change with it.</summary>
        public static void ForgetText() { split.Clear(); foreach (Block b in blocks.Values) b.Path.Dispose(); blocks.Clear(); }
        public static float Width(string s, float px) { return Wide(Split(s)) * px; }

        static List<List<Word>> Break(string s, float px, float width, bool wrap)
        {
            List<List<Word>> lines = new List<List<Word>>();
            List<Word> all = Split(s), line = new List<Word>();
            if (!wrap) { lines.Add(all); return lines; }
            float used = 0;
            for (int i = 0; i < all.Count; )
            {
                int j = i + 1; float w = all[i].Wide;       // words that must stay together
                while (j < all.Count && !all[j].BreakBefore && !all[j].Space) w += all[j++].Wide;
                if (line.Count > 0 && !all[i].Space && all[i].BreakBefore && (used + w) * px > width) { Trim(line); lines.Add(line); line = new List<Word>(); used = 0; }
                if (!(line.Count == 0 && all[i].Space)) { line.AddRange(all.GetRange(i, j - i)); used += w; }
                i = j;
            }
            Trim(line); lines.Add(line);
            return lines;
        }
        static void Trim(List<Word> l) { while (l.Count > 0 && l[l.Count - 1].Space) l.RemoveAt(l.Count - 1); }

        /// <summary>Draws text centred vertically in a box, making it smaller only when it does not fit.</summary>
        public static float Text(Graphics g, string s, RectangleF r, float px, Color c, int align = 0, bool wrap = true)
        {
            if (s.Length == 0) return px;
            string key = s + "|" + r.Width + "|" + r.Height + "|" + px + "|" + align + wrap;
            Block b;
            if (!blocks.TryGetValue(key, out b))
            {
                if (blocks.Count > 600) { foreach (Block o in blocks.Values) o.Path.Dispose(); blocks.Clear(); }
                b = new Block(); b.Size = px;
                int k = 0; foreach (char ch in s) { int q = Script(ch); if (Joins(q) && q != 14) { k = 1; break; } if (q == 9 || q == 14) k = 2; }
                float step = k == 1 ? 1.4f : k == 2 ? 1.28f : 1.14f, tall = k == 1 ? 1.2f : 1f;     // stacked marks need more room
                List<List<Word>> lines;
                while (true)
                {
                    lines = Break(s, b.Size, r.Width, wrap);
                    float w = 0; foreach (List<Word> l in lines) w = Math.Max(w, Wide(l) * b.Size);
                    if (b.Size <= 12 || (w <= r.Width && (lines.Count - 1) * b.Size * step + b.Size * tall <= r.Height)) break;
                    b.Size -= 1;
                }
                if (b.Size < px) Shrunk(s, px, b.Size);
                b.Path = Outline(lines, b.Size, r.Width, r.Height, align, step);
                blocks[key] = b;
            }
            GraphicsState st = g.Save();
            g.TranslateTransform(r.X, r.Y);
            using (SolidBrush q = new SolidBrush(c)) g.FillPath(q, b.Path);
            g.Restore(st);
            return b.Size;
        }

        static GraphicsPath Outline(List<List<Word>> lines, float size, float w, float h, int align, float step)
        {
            List<PointF> p = new List<PointF>(); List<byte> t = new List<byte>();
            float y = h / 2 + size * Cap / 2 - (lines.Count - 1) * size * step / 2;
            foreach (List<Word> line in lines)
            {
                float wide = Wide(line) * size, x = align < 0 ? 0 : align > 0 ? w - wide : (w - wide) / 2;
                foreach (Word word in line)
                {
                    foreach (Glyph1 l in word.Parts)
                        for (int i = 0; i < l.S.Pts.Length; i++) { p.Add(new PointF(x + (l.X + l.S.Pts[i].X) * size, y + (l.Y + l.S.Pts[i].Y) * size)); t.Add(l.S.Types[i]); }
                    x += word.Wide * size;
                }
                y += size * step;
            }
            return p.Count == 0 ? new GraphicsPath() : new GraphicsPath(p.ToArray(), t.ToArray(), FillMode.Winding);
        }

        // ---- shapes ----
        public static GraphicsPath Round(RectangleF r, float rad)
        {
            GraphicsPath p = new GraphicsPath();
            float d = Math.Min(rad * 2, Math.Min(r.Width, r.Height));
            if (d < 0.5f) { p.AddRectangle(r); return p; }
            p.AddArc(r.X, r.Y, d, d, 180, 90); p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90); p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
        public static void Fill(Graphics g, RectangleF r, float rad, Color c)
        { using (GraphicsPath p = Round(r, rad)) using (SolidBrush b = new SolidBrush(c)) g.FillPath(b, p); }
        public static void Stroke(Graphics g, RectangleF r, float rad, Color c, float w)
        { using (GraphicsPath p = Round(r, rad)) using (Pen b = new Pen(c, w)) g.DrawPath(b, p); }
        public static void Dot(Graphics g, float x, float y, float rx, float ry, Color c)
        { if (rx <= 0 || ry <= 0) return; using (SolidBrush b = new SolidBrush(c)) g.FillEllipse(b, x - rx, y - ry, rx * 2, ry * 2); }
        public static void Line(Graphics g, Color c, float w, params PointF[] p)
        {
            using (Pen n = new Pen(c, w))
            { n.StartCap = n.EndCap = LineCap.Round; n.LineJoin = LineJoin.Round; g.DrawLines(n, p); }
        }
        public static PointF P(float x, float y) { return new PointF(x, y); }
        public static void Star(Graphics g, float x, float y, float r, Color c, float turn = 0)
        {
            PointF[] p = new PointF[10];
            for (int i = 0; i < 10; i++)
            { double a = -Math.PI / 2 + i * Math.PI / 5 + turn; float q = i % 2 == 0 ? r : r * 0.52f; p[i] = P(x + q * Cos(a), y + q * Sin(a)); }
            using (SolidBrush b = new SolidBrush(c)) g.FillPolygon(b, p);
            using (Pen n = new Pen(c, r * 0.22f)) { n.LineJoin = LineJoin.Round; g.DrawPolygon(n, p); }
        }

        // ---- pictures ----
        static readonly Dictionary<string, Bitmap> icons = new Dictionary<string, Bitmap>();
        static float iconScale = 1;
        /// <summary>Tells the picture cache how big one page unit is in real pixels.</summary>
        public static void SetScale(float s)
        {
            if (Math.Abs(s - iconScale) < 0.001f) return;
            iconScale = s;
            foreach (Bitmap b in icons.Values) b.Dispose();
            icons.Clear();
        }
        public static void Icon(Graphics g, string name, float x, float y, float size, float zoom = 1)
        {
            int px = Math.Max(8, Math.Min(256, (int)Math.Round(size * iconScale)));
            string key = name + px;
            Bitmap b;
            if (!icons.TryGetValue(key, out b))
            {
                if (icons.Count > 250) { foreach (Bitmap o in icons.Values) o.Dispose(); icons.Clear(); }
                using (Stream s = Res.Open("icon." + name + ".png")) using (Bitmap full = new Bitmap(s))
                {
                    b = new Bitmap(px, px, PixelFormat.Format32bppPArgb);
                    using (Graphics t = Graphics.FromImage(b))
                    {
                        t.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        t.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        t.DrawImage(full, new Rectangle(0, 0, px, px), 0, 0, full.Width, full.Height, GraphicsUnit.Pixel);
                    }
                }
                icons[key] = b;
            }
            float d = size * zoom;
            if (d > 0.5f) g.DrawImage(b, new RectangleF(x - d / 2, y - d / 2, d, d), new RectangleF(0, 0, px, px), GraphicsUnit.Pixel);
        }

        /// <summary>Small line symbols for buttons.</summary>
        public static void Glyph(Graphics g, string n, float x, float y, float s, Color c)
        {
            float w = s * 0.2f;
            switch (n)
            {
                case "back": Line(g, c, w, P(x + s * .15f, y - s * .4f), P(x - s * .25f, y), P(x + s * .15f, y + s * .4f)); break;
                case "next": Line(g, c, w, P(x - s * .15f, y - s * .4f), P(x + s * .25f, y), P(x - s * .15f, y + s * .4f)); break;
                case "close": Line(g, c, w, P(x - s * .32f, y - s * .32f), P(x + s * .32f, y + s * .32f)); Line(g, c, w, P(x + s * .32f, y - s * .32f), P(x - s * .32f, y + s * .32f)); break;
                case "tick": Line(g, c, w, P(x - s * .36f, y), P(x - s * .08f, y + s * .3f), P(x + s * .4f, y - s * .3f)); break;
                case "play":
                    using (SolidBrush b = new SolidBrush(c)) g.FillPolygon(b, new PointF[] { P(x - s * .28f, y - s * .42f), P(x + s * .44f, y), P(x - s * .28f, y + s * .42f) });
                    using (Pen p = new Pen(c, w * .8f)) { p.LineJoin = LineJoin.Round; g.DrawPolygon(p, new PointF[] { P(x - s * .28f, y - s * .42f), P(x + s * .44f, y), P(x - s * .28f, y + s * .42f) }); }
                    break;
                case "sound":
                    using (SolidBrush b = new SolidBrush(c))
                        g.FillPolygon(b, new PointF[] { P(x - s * .5f, y - s * .16f), P(x - s * .28f, y - s * .16f), P(x, y - s * .42f), P(x, y + s * .42f), P(x - s * .28f, y + s * .16f), P(x - s * .5f, y + s * .16f) });
                    using (Pen p = new Pen(c, s * .11f))
                    { p.StartCap = p.EndCap = LineCap.Round; g.DrawArc(p, x - s * .12f, y - s * .2f, s * .4f, s * .4f, -50, 100); g.DrawArc(p, x - s * .16f, y - s * .38f, s * .76f, s * .76f, -50, 100); }
                    break;
                case "bulb":
                    Dot(g, x, y - s * .12f, s * .34f, s * .34f, c); Fill(g, new RectangleF(x - s * .17f, y + s * .08f, s * .34f, s * .22f), s * .04f, c);
                    Line(g, c, s * .1f, P(x - s * .13f, y + s * .42f), P(x + s * .13f, y + s * .42f)); break;
                case "gear":
                    for (int i = 0; i < 8; i++) { double a = i * Math.PI / 4; Line(g, c, s * .19f, P(x + s * .26f * Cos(a), y + s * .26f * Sin(a)), P(x + s * .41f * Cos(a), y + s * .41f * Sin(a))); }
                    using (Pen p = new Pen(c, s * .2f)) g.DrawEllipse(p, x - s * .24f, y - s * .24f, s * .48f, s * .48f); break;
                case "again":
                    using (Pen p = new Pen(c, s * .16f)) { p.StartCap = p.EndCap = LineCap.Round; g.DrawArc(p, x - s * .38f, y - s * .34f, s * .76f, s * .76f, 0, 265); }
                    using (SolidBrush b = new SolidBrush(c)) g.FillPolygon(b, new PointF[] { P(x, y - s * .62f), P(x + s * .36f, y - s * .34f), P(x, y - s * .06f) }); break;
                case "globe":
                    using (Pen p = new Pen(c, s * .1f))
                    { g.DrawEllipse(p, x - s * .42f, y - s * .42f, s * .84f, s * .84f); g.DrawEllipse(p, x - s * .18f, y - s * .42f, s * .36f, s * .84f); g.DrawLine(p, x - s * .42f, y, x + s * .42f, y); } break;
                case "star": Star(g, x, y + s * .03f, s * .42f, c); break;
            }
        }
    }

    /// <summary>A chunky button that squashes when pressed.</summary>
    public class Button
    {
        public RectangleF R;
        public string Label = "", Glyph;
        public Color Face = G.Leaf, Edge = G.LeafDark, Ink = G.White;
        public float Size = 34, Radius = 22, Hover, Press, Depth = 8;
        public bool Enabled = true, Visible = true;
        public Sfx Sound = Sfx.Click;
        public Action Click;
        public Action<Graphics, Button, RectangleF> Paint;      // draws custom content on the face

        public Button(float x, float y, float w, float h, string label, Action click)
        { R = new RectangleF(x, y, w, h); Label = label; Click = click; }
        public Button Colors(Color face, Color edge, Color ink) { Face = face; Edge = edge; Ink = ink; return this; }

        public void Update(float dt, bool hot, bool down)
        {
            Hover += ((hot && Enabled ? 1 : 0) - Hover) * Math.Min(1, dt * 14);
            Press += ((down && Enabled ? 1 : 0) - Press) * Math.Min(1, dt * 28);
        }

        public void Draw(Graphics g, bool focused)
        {
            if (!Visible) return;
            RectangleF f = new RectangleF(R.X, R.Y - 3 * Hover + (Depth - 2) * Press, R.Width, R.Height);
            if (focused) G.Stroke(g, RectangleF.Inflate(new RectangleF(R.X, R.Y - 2, R.Width, R.Height + Depth), 7, 7), Radius + 7, G.Ink, 5);
            if (Depth > 0) G.Fill(g, new RectangleF(R.X, R.Y + Depth, R.Width, R.Height), Radius, Edge);
            G.Fill(g, f, Radius, G.Mix(Face, G.White, 0.12f * Hover));
            if (Paint != null) { Paint(g, this, f); return; }
            if (Glyph != null && Label.Length == 0) G.Glyph(g, Glyph, f.X + f.Width / 2, f.Y + f.Height / 2, Math.Min(f.Width, f.Height) * .5f, Ink);
            else if (Glyph != null)
            {
                float s = Size * .95f, tw = Math.Min(G.Width(Label, Size), f.Width - s - 48), x = f.X + (f.Width - s - 14 - tw) / 2;
                G.Glyph(g, Glyph, x + s / 2, f.Y + f.Height / 2, s, Ink);
                G.Text(g, Label, new RectangleF(x + s + 14, f.Y, tw + 4, f.Height), Size, Ink, -1, false);
            }
            else G.Text(g, Label, RectangleF.Inflate(f, -14, -6), Size, Ink);
        }
    }
}
