using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;

namespace PebbleQuiz
{
    public enum Sfx { Click, Right, Wrong, Star, Cheer, Hint, Pop }

    /// <summary>All sounds are made from maths here, so there are no audio files to license.</summary>
    public static class Synth
    {
        public const int Rate = 22050;

        static void Note(float[] b, double at, double freq, double len, double vol, int voice)
        {
            int s = (int)(at * Rate), n = (int)(len * Rate);
            for (int i = 0; i < n; i++)
            {
                int k = (s + i) % b.Length;     // wraps, so the music loops without a click
                double t = (double)i / Rate, w = 2 * Math.PI * freq * t, v;
                double attack = Math.Min(1, i / 90.0), release = Math.Min(1, (n - i) / 400.0);
                if (voice == 0)      // marimba
                    v = Math.Sin(w) * Math.Exp(-5 * t) + 0.35 * Math.Sin(4 * w) * Math.Exp(-16 * t);
                else if (voice == 1) // soft bass
                    v = (Math.Sin(w) + 0.25 * Math.Sin(2 * w)) * Math.Exp(-2.2 * t);
                else                 // bell
                    v = Math.Sin(w) * Math.Exp(-3.5 * t) + 0.3 * Math.Sin(2.76 * w) * Math.Exp(-7 * t);
                b[k] += (float)(v * vol * attack * release);
            }
        }

        static double Hz(int midi) { return 440 * Math.Pow(2, (midi - 69) / 12.0); }
        static float[] Buf(double sec) { return new float[(int)(sec * Rate)]; }

        public static float[] Make(Sfx s)
        {
            float[] b;
            switch (s)
            {
                case Sfx.Click: b = Buf(0.12); Note(b, 0, Hz(76), 0.1, 0.35, 0); return b;
                case Sfx.Pop: b = Buf(0.2); Note(b, 0, Hz(67), 0.08, 0.3, 0); Note(b, 0.05, Hz(79), 0.12, 0.3, 0); return b;
                case Sfx.Right:
                    b = Buf(0.9);
                    Note(b, 0, Hz(72), 0.4, 0.35, 2); Note(b, 0.09, Hz(76), 0.4, 0.35, 2);
                    Note(b, 0.18, Hz(79), 0.5, 0.35, 2); Note(b, 0.27, Hz(84), 0.6, 0.4, 2); return b;
                case Sfx.Wrong:
                    b = Buf(0.6); Note(b, 0, Hz(60), 0.25, 0.4, 0); Note(b, 0.16, Hz(57), 0.4, 0.4, 0); return b;
                case Sfx.Star: b = Buf(0.7); Note(b, 0, Hz(84), 0.6, 0.35, 2); Note(b, 0.06, Hz(91), 0.6, 0.3, 2); return b;
                case Sfx.Hint: b = Buf(0.6); for (int i = 0; i < 4; i++) Note(b, i * 0.06, Hz(79 + i * 3), 0.3, 0.25, 2); return b;
                default:
                    b = Buf(1.8);
                    int[] f = { 67, 72, 76, 79, 76, 79, 84 };
                    double[] at = { 0, .13, .26, .39, .58, .71, .84 };
                    for (int i = 0; i < f.Length; i++) { Note(b, at[i], Hz(f[i]), 0.9, 0.3, 2); Note(b, at[i], Hz(f[i] - 12), 0.4, 0.2, 0); }
                    return b;
            }
        }

        /// <summary>An original 16 bar tune. Numbers are notes, 0 is a rest, two bars per row.</summary>
        public static float[] Music()
        {
            int[] tune = {
                76,0,79,0,81,79,76,0,  74,0,76,0,72,0,0,0,
                69,0,72,0,74,72,69,0,  67,0,69,72,74,0,0,0,
                76,0,79,0,84,81,79,0,  81,0,79,0,76,0,74,0,
                72,0,74,76,74,0,69,0,  72,0,0,0,0,0,67,69,
                72,0,72,74,76,0,74,0,  72,0,69,0,67,0,0,0,
                69,0,69,72,74,0,72,0,  76,0,74,0,74,0,0,0,
                79,0,76,0,81,0,79,76,  74,0,76,0,72,0,69,0,
                67,0,72,0,76,0,74,0,   72,0,0,0,0,0,0,0 };
            int[] bass = { 48, 45, 41, 43, 48, 45, 41, 48, 48, 45, 41, 43, 48, 45, 43, 48 };
            double step = 60.0 / 104 / 2;
            float[] b = Buf(step * tune.Length);
            for (int i = 0; i < tune.Length; i++)
                if (tune[i] > 0) Note(b, i * step, Hz(tune[i]), 0.7, 0.17, 0);
            for (int bar = 0; bar < bass.Length; bar++)
            {
                bool minor = bass[bar] == 45;
                double t = bar * 8 * step;
                Note(b, t, Hz(bass[bar]), 0.9, 0.2, 1);
                Note(b, t + 4 * step, Hz(bass[bar] + 7), 0.7, 0.13, 1);
                int third = bass[bar] + 12 + (minor ? 3 : 4);
                for (int k = 2; k < 8; k += 4)
                { Note(b, t + k * step, Hz(third), 0.3, 0.06, 0); Note(b, t + k * step, Hz(bass[bar] + 19), 0.3, 0.06, 0); }
            }
            return b;
        }
    }

    /// <summary>Mixes music and effects and plays them through Windows. Stays silent if there is no sound device.</summary>
    public class Mixer : IDisposable
    {
        class Voice { public float[] Data; public int Pos; public float Gain; }
        const int Buffers = 4, Samples = 512;

        [StructLayout(LayoutKind.Sequential)]
        struct WaveFormat { public ushort Tag, Channels; public uint Rate, BytesPerSec; public ushort Align, Bits, Extra; }
        [StructLayout(LayoutKind.Sequential)]
        struct WaveHeader { public IntPtr Data; public uint Length, Recorded; public IntPtr User; public uint Flags, Loops; public IntPtr Next, Reserved; }

        [DllImport("winmm.dll")] static extern int waveOutOpen(out IntPtr h, IntPtr device, ref WaveFormat f, IntPtr cb, IntPtr inst, int flags);
        [DllImport("winmm.dll")] static extern int waveOutPrepareHeader(IntPtr h, IntPtr hdr, int size);
        [DllImport("winmm.dll")] static extern int waveOutUnprepareHeader(IntPtr h, IntPtr hdr, int size);
        [DllImport("winmm.dll")] static extern int waveOutWrite(IntPtr h, IntPtr hdr, int size);
        [DllImport("winmm.dll")] static extern int waveOutReset(IntPtr h);
        [DllImport("winmm.dll")] static extern int waveOutClose(IntPtr h);

        readonly object gate = new object();
        readonly List<Voice> voices = new List<Voice>();
        readonly Dictionary<Sfx, float[]> effects = new Dictionary<Sfx, float[]>();
        float[] music;
        int musicPos;
        float musicGain;
        Thread thread;
        volatile bool stop;
        public volatile bool MusicOn, SoundsOn, Paused, Ducked;
        public bool Working { get; private set; }

        public void Start()
        {
            thread = new Thread(Run);
            thread.IsBackground = true;
            thread.Priority = ThreadPriority.AboveNormal;
            thread.Start();
        }

        public void Play(Sfx s)
        {
            if (!SoundsOn) return;
            lock (gate)
            {
                float[] d;
                if (!effects.TryGetValue(s, out d) || voices.Count > 8) return;
                Voice v = new Voice(); v.Data = d; v.Gain = 0.8f;
                voices.Add(v);
            }
        }

        public void Prepare()
        {
            Dictionary<Sfx, float[]> made = new Dictionary<Sfx, float[]>();
            foreach (Sfx s in Enum.GetValues(typeof(Sfx))) made[s] = Synth.Make(s);
            lock (gate) foreach (KeyValuePair<Sfx, float[]> p in made) effects[p.Key] = p.Value;
            float[] m = Synth.Music();
            lock (gate) music = m;
        }

        public void Fill(short[] buf)
        {
            lock (gate)
            {
                float target = MusicOn && !Paused ? (Ducked ? 0.25f : 0.75f) : 0f;
                for (int i = 0; i < buf.Length; i++)
                {
                    float x = 0;
                    musicGain += (target - musicGain) * 0.0004f;
                    if (music != null && musicGain > 0.001f)
                    {
                        x += music[musicPos] * musicGain;
                        if (++musicPos >= music.Length) musicPos = 0;
                    }
                    for (int v = voices.Count - 1; v >= 0; v--)
                    {
                        Voice o = voices[v];
                        x += o.Data[o.Pos] * o.Gain;
                        if (++o.Pos >= o.Data.Length) voices.RemoveAt(v);
                    }
                    x = x / (1 + Math.Abs(x) * 0.35f);      // gentle limiter
                    if (x > 1) x = 1; else if (x < -1) x = -1;
                    buf[i] = (short)(x * 32000);
                }
            }
        }

        void Run()
        {
            IntPtr dev = IntPtr.Zero;
            IntPtr[] hdr = new IntPtr[Buffers], mem = new IntPtr[Buffers];
            int size = Marshal.SizeOf(typeof(WaveHeader)), flagsAt = (int)Marshal.OffsetOf(typeof(WaveHeader), "Flags");
            short[] buf = new short[Samples];
            try
            {
                Prepare();
                WaveFormat f = new WaveFormat();
                f.Tag = 1; f.Channels = 1; f.Rate = Synth.Rate; f.Bits = 16; f.Align = 2; f.BytesPerSec = Synth.Rate * 2;
                if (waveOutOpen(out dev, new IntPtr(-1), ref f, IntPtr.Zero, IntPtr.Zero, 0) != 0) { dev = IntPtr.Zero; return; }
                Working = true;
                for (int i = 0; i < Buffers; i++)
                {
                    mem[i] = Marshal.AllocHGlobal(Samples * 2);
                    hdr[i] = Marshal.AllocHGlobal(size);
                    WaveHeader h = new WaveHeader();
                    h.Data = mem[i]; h.Length = Samples * 2;
                    Marshal.StructureToPtr(h, hdr[i], false);
                    if (waveOutPrepareHeader(dev, hdr[i], size) != 0) return;
                    Send(dev, hdr[i], mem[i], buf, size);
                }
                while (!stop)
                {
                    bool any = false;
                    for (int i = 0; i < Buffers; i++)
                        if ((Marshal.ReadInt32(hdr[i], flagsAt) & 1) != 0) // finished playing
                        { if (!Send(dev, hdr[i], mem[i], buf, size)) return; any = true; }
                    if (!any) Thread.Sleep(4);
                }
            }
            catch (Exception) { }
            finally
            {
                Working = false;
                try
                {
                    if (dev != IntPtr.Zero)
                    {
                        waveOutReset(dev);
                        for (int i = 0; i < Buffers; i++)
                            if (hdr[i] != IntPtr.Zero) { waveOutUnprepareHeader(dev, hdr[i], size); Marshal.FreeHGlobal(hdr[i]); Marshal.FreeHGlobal(mem[i]); }
                        waveOutClose(dev);
                    }
                }
                catch (Exception) { }
            }
        }

        bool Send(IntPtr dev, IntPtr hdr, IntPtr mem, short[] buf, int size)
        {
            Fill(buf);
            Marshal.Copy(buf, 0, mem, buf.Length);
            return waveOutWrite(dev, hdr, size) == 0;
        }

        public void Dispose() { stop = true; if (thread != null) thread.Join(500); }
    }

    /// <summary>Reads questions out loud with the voices built into Windows. Each language needs its own voice.</summary>
    public class Speech
    {
        readonly object voice;
        readonly Dictionary<string, object> found = new Dictionary<string, object>();   // game language -> Windows voice
        string current = "";
        public string LastText = "";
        public bool Has(string lang) { return found.ContainsKey(lang); }

        public Speech()
        {
            try
            {
                Type t = Type.GetTypeFromProgID("SAPI.SpVoice");
                if (t == null) return;
                voice = Activator.CreateInstance(t);
                Set("Rate", BindingFlags.SetProperty, -1);
            }
            catch (Exception) { voice = null; return; }
            try { Collect(Call(voice, "GetVoices", "", "")); } catch (Exception) { }
            try
            {   // Voices added in Windows Settings are kept in a second list.
                object c = Activator.CreateInstance(Type.GetTypeFromProgID("SAPI.SpObjectTokenCategory"));
                Call(c, "SetId", "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Speech_OneCore\\Voices", false);
                Collect(Call(c, "EnumerateTokens", "", ""));
            }
            catch (Exception) { }
        }

        void Collect(object list)
        {
            int n = (int)list.GetType().InvokeMember("Count", BindingFlags.GetProperty, null, list, null);
            for (int i = 0; i < n; i++)
            {
                object token = Call(list, "Item", i);
                string ids;
                try { ids = (string)Call(token, "GetAttribute", "Language"); } catch (Exception) { continue; }
                string lang = LanguageOf(ids);
                if (lang != null && !found.ContainsKey(lang)) found[lang] = token;
            }
        }

        /// <summary>Windows lists voice languages as hex ids such as "409;9".</summary>
        public static string LanguageOf(string ids)
        {
            foreach (string part in ids.Split(';'))
            {
                int id;
                if (!int.TryParse(part.Trim(), System.Globalization.NumberStyles.HexNumber, null, out id)) continue;
                foreach (L.Info l in L.All) if (Array.IndexOf(l.Voices, id) >= 0) return l.Code;
            }
            return null;
        }

        static object Call(object o, string name, params object[] args)
        { return o.GetType().InvokeMember(name, BindingFlags.InvokeMethod, null, o, args); }
        void Set(string name, BindingFlags how, object v)
        { voice.GetType().InvokeMember(name, how, null, voice, new object[] { v }); }

        /// <summary>Speaks without waiting, and cuts off anything already being said.</summary>
        public void Say(string text, string lang)
        {
            LastText = text;
            if (voice == null || !Has(lang)) return;
            try
            {
                if (current != lang) { Set("Voice", BindingFlags.PutRefDispProperty, found[lang]); current = lang; }
                Call(voice, "Speak", text, 3);
            }
            catch (Exception) { }
        }
        public void Hush() { if (current != "") Say("", current); }

        public static string ForQuestion(Question q)
        {
            // Reading out wrong spellings or lone marks would only confuse, so those answers are not spoken.
            if (q.Prompt.StartsWith("How do you spell this")) return "How do you spell " + q.RightAnswer + "?";
            string s = Clean(q.Prompt);
            if (q.PictureOptions || q.Prompt.StartsWith("Which word matches") || !char.IsLetterOrDigit(q.RightAnswer[0])) return s;
            foreach (string o in q.Options) s += " " + Clean(o) + ".";
            return s;
        }
        public static string Clean(string s)
        {
            string[] w = L.List("say");     // plus, minus, times, divided by, equals, what
            s = s.Replace("___", "blank").Replace(" = ?", " " + w[4] + " " + w[5] + "?").Replace(" ? = ", " " + w[5] + " " + w[4] + " ")
                 .Replace(" + ", " " + w[0] + " ").Replace(" +", " " + w[0]).Replace(" − ", " " + w[1] + " ").Replace(" × ", " " + w[2] + " ").Replace(" ÷ ", " " + w[3] + " ").Replace(" = ", " " + w[4] + " ");
            return s.Replace("\u200B", "").Replace("\u00A0", " ");
        }
    }
}
