using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace PebbleQuiz
{
    public enum Mood { Calm, Happy, Oops }

    /// <summary>Pebble the snail. Drawn with shapes, so it stays sharp at any size.</summary>
    public class Snail
    {
        public float X, Y, Scale = 1, TargetX, Hop;
        public Mood Mood;
        double t, blinkAt = 2;
        float moving;

        public void Place(float x, float y, float scale) { X = TargetX = x; Y = y; Scale = scale; Mood = Mood.Calm; }
        public void Cheer() { Mood = Mood.Happy; Hop = 1; }

        public void Update(float dt)
        {
            t += dt;
            if (t > blinkAt + .14) blinkAt = t + 2.2 + (t * 7 % 2);
            float d = TargetX - X;
            float step = Math.Sign(d) * Math.Min(Math.Abs(d), dt * Math.Max(60, Math.Abs(d) * 2.2f));
            X += step;
            moving += ((Math.Abs(d) > 1 ? 1 : 0) - moving) * Math.Min(1, dt * 8);
            Hop = Math.Max(0, Hop - dt * 1.6f);
        }

        public void Draw(Graphics g, PointF look)
        {
            GraphicsState st = g.Save();
            float hop = Math.Abs(G.Sin(Hop * Math.PI * 2)) * Hop * 60;
            float stretch = 1 + .05f * moving * G.Sin(t * 9);
            Color body = G.C(0xFFD48A), shade = G.C(0xEFB45C), shell = G.C(0xF2694F), swirl = G.C(0xB83F2C);
            G.Dot(g, X + 5 * Scale, Y + 2 * Scale, 120 * Scale * (1 - hop / 200), 9 * Scale, G.Fade(G.Ink, .18f));
            g.TranslateTransform(X, Y - hop * Scale);
            g.ScaleTransform(Scale * stretch, Scale / stretch);

            // eye stalks (behind the head)
            float sway = 3 * G.Sin(t * 1.7), drop = Mood == Mood.Oops ? 16 : 0;
            PointF e1 = G.P(82 + sway - drop * .4f, -164 + drop), e2 = G.P(126 + sway + drop * .4f, -158 + drop);
            G.Line(g, shade, 11, G.P(88, -104), e1); G.Line(g, body, 11, G.P(108, -104), e2);

            // body
            using (GraphicsPath p = new GraphicsPath())
            {
                p.AddBezier(-132, 0, -90, -8, -60, -34, 0, -34);
                p.AddBezier(0, -34, 40, -34, 52, -60, 56, -90);
                p.AddBezier(56, -90, 60, -138, 140, -138, 142, -88);
                p.AddBezier(142, -88, 142, -40, 128, 0, 84, 0);
                p.CloseFigure();
                using (SolidBrush b = new SolidBrush(body)) g.FillPath(b, p);
            }
            using (GraphicsPath p = new GraphicsPath())
            {
                p.AddBezier(-132, 0, -90, -6, -40, -12, 20, -12); p.AddBezier(20, -12, 60, -12, 100, -14, 112, -8);
                p.AddLine(112, -8, 84, 0); p.CloseFigure();
                using (SolidBrush b = new SolidBrush(shade)) g.FillPath(b, p);
            }

            // shell with a sprout on top
            float wob = 2.5f * G.Sin(t * 2.1) + 5 * moving * G.Sin(t * 9);
            GraphicsState s2 = g.Save();
            g.TranslateTransform(-20, -76); g.RotateTransform(wob);
            G.Line(g, G.LeafDark, 6, G.P(-4, -64), G.P(-2, -88));
            Leaf(g, -2, -86, 30, -30 + 6 * G.Sin(t * 2.6)); Leaf(g, -2, -86, 30, -150 - 6 * G.Sin(t * 2.6));
            G.Dot(g, 0, 0, 70, 68, swirl); G.Dot(g, 0, -3, 66, 63, shell);
            PointF[] sp = new PointF[40];
            for (int i = 0; i < sp.Length; i++)
            { double a = i * .31 + .4; float r = 5 + i * 1.22f; sp[i] = G.P(4 + r * G.Cos(a), -1 + r * G.Sin(a)); }
            using (Pen n = new Pen(swirl, 9)) { n.StartCap = n.EndCap = LineCap.Round; g.DrawCurve(n, sp); }
            using (Pen n = new Pen(G.Fade(G.White, .45f), 8)) { n.StartCap = n.EndCap = LineCap.Round; g.DrawArc(n, -56, -56, 104, 104, 205, 38); }
            g.Restore(s2);

            // eyes follow the pointer
            bool blink = t > blinkAt;
            foreach (PointF e in new PointF[] { e1, e2 })
            {
                G.Dot(g, e.X, e.Y, 21, 21, G.White);
                if (Mood == Mood.Happy || blink)
                    using (Pen n = new Pen(G.Ink, 5)) { n.StartCap = n.EndCap = LineCap.Round; if (Mood == Mood.Happy) g.DrawArc(n, e.X - 11, e.Y - 6, 22, 20, 200, 140); else g.DrawLine(n, e.X - 10, e.Y + 2, e.X + 10, e.Y + 2); }
                else
                {
                    float dx = (look.X - X) / Scale - e.X, dy = (look.Y - Y) / Scale - e.Y, len = Math.Max(1, (float)Math.Sqrt(dx * dx + dy * dy));
                    float px = e.X + dx / len * 8, py = e.Y + dy / len * 8;
                    G.Dot(g, px, py, 11, 11, G.Ink); G.Dot(g, px + 3, py - 4, 3.5f, 3.5f, G.White);
                }
            }
            // face
            G.Dot(g, 78, -72, 10, 7, G.C(0xFF9C7A)); G.Dot(g, 128, -72, 9, 7, G.C(0xFF9C7A));
            if (Mood == Mood.Oops) G.Dot(g, 105, -66, 7, 8, G.Ink);
            else if (Mood == Mood.Happy)
                using (GraphicsPath p = new GraphicsPath())
                { p.AddArc(88, -92, 32, 36, 0, 180); p.CloseFigure(); using (SolidBrush b = new SolidBrush(G.C(0x8E2B34))) g.FillPath(b, p); }
            else using (Pen n = new Pen(G.Ink, 5)) { n.StartCap = n.EndCap = LineCap.Round; g.DrawArc(n, 90, -90, 28, 24, 20, 140); }
            g.Restore(st);
        }

        public static void Leaf(Graphics g, float x, float y, float len, float angle)
        {
            GraphicsState s = g.Save();
            g.TranslateTransform(x, y); g.RotateTransform(angle);
            using (GraphicsPath p = new GraphicsPath())
            {
                p.AddBezier(0, 0, len * .25f, -len * .45f, len * .75f, -len * .4f, len, 0);
                p.AddBezier(len, 0, len * .75f, len * .3f, len * .25f, len * .3f, 0, 0);
                using (SolidBrush b = new SolidBrush(G.C(0x43B96F))) g.FillPath(b, p);
            }
            g.Restore(s);
        }
    }

    /// <summary>One plant in the flower bed. A right answer blooms, a wrong one still grows a sprout.</summary>
    public class Plant
    {
        public float X, Y, Height, Age, Delay;
        public int Kind;
        public bool Bloom;
        public Plant(float x, int kind, bool bloom) { X = x; Y = G.Soil + 4; Kind = kind; Bloom = bloom; Height = bloom ? 62 + kind * 37 % 26 : 24; }

        public void Draw(Graphics g, double t)
        {
            float a = Age - Delay;
            if (a <= 0) return;
            float grow = G.Back(a / .55f), open = G.Back((a - .3f) / .5f);
            float sway = 4 * G.Sin(t * 1.5 + X * .02), h = Height * Math.Max(0, grow);
            PointF top = G.P(X + sway, Y - h);
            using (Pen n = new Pen(G.LeafDark, 6)) { n.StartCap = n.EndCap = LineCap.Round; g.DrawBezier(n, G.P(X, Y), G.P(X, Y - h * .5f), G.P(X + sway * .5f, Y - h * .7f), top); }
            if (!Bloom)
            {
                Snail.Leaf(g, top.X, top.Y, 24 * G.Clamp(grow), -25); Snail.Leaf(g, top.X, top.Y, 24 * G.Clamp(grow), -155);
                return;
            }
            Snail.Leaf(g, X, Y - h * .3f, 22 * G.Clamp(grow), -30); Snail.Leaf(g, X, Y - h * .42f, 22 * G.Clamp(grow), -150);
            if (a > .3f) Flower(g, top.X, top.Y, 1 * open, Kind);
        }

        public static void Flower(Graphics g, float x, float y, float s, int kind)
        {
            if (s <= .02f) return;
            GraphicsState st = g.Save();
            g.TranslateTransform(x, y); g.ScaleTransform(s, s);
            Color[] c = { G.C(0xFFFFFF), G.C(0xFF6FA5), G.C(0xFFC233), G.C(0x9B6BE0), G.C(0xFF7A5C) };
            Color col = c[kind % 5];
            switch (kind % 5)
            {
                case 1: case 3:     // five round petals
                    for (int i = 0; i < 5; i++) { double a = i * Math.PI * .4 - Math.PI / 2; G.Dot(g, 14 * G.Cos(a), 14 * G.Sin(a), 12, 12, col); }
                    G.Dot(g, 0, 0, 9, 9, G.C(0xFFE27A)); break;
                case 4:             // tulip
                    using (GraphicsPath p = new GraphicsPath())
                    {
                        p.AddBezier(-19, -24, -24, 10, -8, 14, 0, 14); p.AddBezier(0, 14, 8, 14, 24, 10, 19, -24);
                        p.AddLine(19, -24, 9, -10); p.AddLine(9, -10, 0, -28); p.AddLine(0, -28, -9, -10); p.CloseFigure();
                        using (SolidBrush b = new SolidBrush(col)) g.FillPath(b, p);
                    }
                    break;
                default:            // daisy and sunflower
                    for (int i = 0; i < 10; i++)
                    { GraphicsState q = g.Save(); g.RotateTransform(i * 36); G.Dot(g, 0, -17, 6.2f, 11, col); g.Restore(q); }
                    G.Dot(g, 0, 0, 11, 11, kind % 5 == 0 ? G.C(0xFFC233) : G.C(0x7A4A22)); break;
            }
            g.Restore(st);
        }
    }

    public class Particles
    {
        class Bit { public float X, Y, Vx, Vy, Life, Max, Size, Spin; public Color C; public bool Star; }
        readonly List<Bit> bits = new List<Bit>();
        readonly Random r = new Random();
        static readonly Color[] Colors = { G.C(0xFFC233), G.C(0xFF6FA5), G.C(0x43B96F), G.C(0x4AA8E8), G.C(0xFF7A5C), G.C(0x9B6BE0) };

        public void Burst(float x, float y, int n, float power)
        {
            for (int i = 0; i < n && bits.Count < 220; i++)
            {
                Bit b = new Bit(); double a = r.NextDouble() * Math.PI * 2; float v = power * (.4f + .6f * (float)r.NextDouble());
                b.X = x; b.Y = y; b.Vx = v * G.Cos(a); b.Vy = v * G.Sin(a) - power * .5f;
                b.Max = b.Life = .7f + .8f * (float)r.NextDouble(); b.Size = 5 + 7 * (float)r.NextDouble();
                b.C = Colors[r.Next(Colors.Length)]; b.Star = r.Next(3) == 0; b.Spin = (float)r.NextDouble() * 8 - 4; bits.Add(b);
            }
        }
        public void Rain()
        {
            for (int i = 0; i < 90 && bits.Count < 220; i++)
            {
                Bit b = new Bit(); b.X = (float)r.NextDouble() * G.W; b.Y = -20 - (float)r.NextDouble() * 400;
                b.Vx = (float)r.NextDouble() * 60 - 30; b.Vy = 60 + 120 * (float)r.NextDouble(); b.Max = b.Life = 3.6f;
                b.Size = 6 + 7 * (float)r.NextDouble(); b.C = Colors[r.Next(Colors.Length)]; b.Star = r.Next(4) == 0; b.Spin = (float)r.NextDouble() * 8 - 4; bits.Add(b);
            }
        }
        public void Clear() { bits.Clear(); }
        public void Update(float dt)
        {
            for (int i = bits.Count - 1; i >= 0; i--)
            { Bit b = bits[i]; b.Life -= dt; b.Vy += 420 * dt * (b.Max > 3 ? .2f : 1); b.X += b.Vx * dt; b.Y += b.Vy * dt; if (b.Life <= 0) bits.RemoveAt(i); }
        }
        public void Draw(Graphics g)
        {
            foreach (Bit b in bits)
            {
                float k = Math.Min(1, b.Life * 3); double a = b.Life * b.Spin;
                if (b.Star) G.Star(g, b.X, b.Y, b.Size * k, b.C, (float)a);
                else
                {
                    float w = b.Size * k, h = w * .55f * Math.Abs(G.Cos(a * 1.7)) + 1, c = G.Cos(a), s = G.Sin(a);
                    using (SolidBrush q = new SolidBrush(b.C)) g.FillPolygon(q, new PointF[] { G.P(b.X - w * c + h * s, b.Y - w * s - h * c), G.P(b.X + w * c + h * s, b.Y + w * s - h * c), G.P(b.X + w * c - h * s, b.Y + w * s + h * c), G.P(b.X - w * c - h * s, b.Y - w * s + h * c) });
                }
            }
        }
    }

    public static class Scenery
    {
        /// <summary>The still part of the garden. It is painted once per window size and reused.</summary>
        public static void Paint(Graphics g, RectangleF v)
        {
            RectangleF sky = RectangleF.FromLTRB(v.Left - 1, v.Top - 1, v.Right + 1, v.Bottom + 1);
            using (LinearGradientBrush b = new LinearGradientBrush(sky, G.C(0x86D3E6), G.C(0xE3F6DC), 90f)) g.FillRectangle(b, sky);
            G.Dot(g, 1120, 120, 120, 120, G.Fade(G.C(0xFFF3B8), .35f)); G.Dot(g, 1120, 120, 84, 84, G.C(0xFFE27A));
            Hill(g, v, G.C(0xA9DDB0), 470, 46, .0052, .6); Hill(g, v, G.C(0x7FCB93), 530, 36, .0071, 2.2); Hill(g, v, G.C(0x58B878), 590, 22, .0093, 4.1);
            // bushes along the back of the bed
            for (int i = -6; i < 40; i++)
            {
                float x = i * 47 + (i * 53 % 17), r = 24 + (i * i * 31 % 19);
                G.Dot(g, x, 652, r * 1.25f, r, i % 2 == 0 ? G.C(0x3FA565) : G.C(0x4BB171));
            }
            float s = G.Soil;
            using (SolidBrush b = new SolidBrush(G.Earth)) g.FillRectangle(b, v.Left - 2, s + 8, v.Width + 4, v.Bottom - s + 4);
            G.Fill(g, new RectangleF(v.Left - 20, s - 2, v.Width + 40, 20), 10, G.EarthLight);
            Random r2 = new Random(5);
            for (int i = 0; i < 70; i++)
                G.Dot(g, -300 + r2.Next(1900), s + 28 + r2.Next(40), 3 + r2.Next(7), 2 + r2.Next(4), r2.Next(2) == 0 ? G.EarthLight : G.C(0x49303D));
        }
        static void Hill(Graphics g, RectangleF v, Color c, float y, float amp, double f, double ph)
        {
            List<PointF> p = new List<PointF>();
            for (float x = v.Left - 10; x <= v.Right + 20; x += 14) p.Add(G.P(x, y + amp * G.Sin(x * f + ph)));
            p.Add(G.P(v.Right + 20, v.Bottom + 4)); p.Add(G.P(v.Left - 10, v.Bottom + 4));
            using (SolidBrush b = new SolidBrush(c)) g.FillPolygon(b, p.ToArray());
        }
        public static void Clouds(Graphics g, RectangleF v, double t)
        {
            float span = v.Width + 400;
            for (int i = 0; i < 3; i++)
            {
                float x = v.Left - 200 + (float)((i * 520 + 180 + t * (7 + i * 3)) % span), y = 70 + i * 62 % 130, s = 1 - i * .18f;
                Color c = G.C(0xDDF4F6);
                G.Dot(g, x, y + 2 * s, 70 * s, 22 * s, c); G.Dot(g, x - 13 * s, y - 16 * s, 31 * s, 30 * s, c); G.Dot(g, x + 23 * s, y - 10 * s, 27 * s, 26 * s, c);
            }
        }
    }
}
