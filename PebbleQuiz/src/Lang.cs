using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace PebbleQuiz
{
    /// <summary>All words on the screen come from here. Each language is one file in the lang folder.</summary>
    public static class L
    {
        public class Info { public string Code, Name, English; public int[] Voices; public Info(string c, string n, string e, params int[] v) { Code = c; Name = n; English = e; Voices = v; } }

        // The numbers are Windows language ids. They are used to find a voice.
        public static readonly Info[] All =
        {
            new Info("en", "English",          "English",             0x409, 0x809, 0xC09, 0x4409, 0x4009, 0x1009, 0x1409),
            new Info("ms", "Bahasa Melayu",    "Malay",               0x43E, 0x83E),
            new Info("id", "Bahasa Indonesia", "Indonesian",          0x421),
            new Info("zh", "简体中文",          "Chinese (Simplified)", 0x804, 0x1004),
            new Info("th", "ไทย",              "Thai",                0x41E),
            new Info("hi", "हिन्दी",             "Hindi",               0x439),
            new Info("ta", "தமிழ்",             "Tamil",               0x449, 0x849),
            // From here on, the words come only from Google Translate.
            new Info("vi", "Tiếng Việt", "Vietnamese", 0x42A),
            new Info("tl", "Filipino", "Filipino", 0x464),
            new Info("jw", "Basa Jawa", "Javanese"),
            new Info("su", "Basa Sunda", "Sundanese"),
            new Info("zh-TW", "繁體中文", "Chinese (Traditional)", 0x404, 0xC04),
            new Info("ja", "日本語", "Japanese", 0x411),
            new Info("ko", "한국어", "Korean", 0x412),
            new Info("lo", "ລາວ", "Lao", 0x454),
            new Info("bn", "বাংলা", "Bengali", 0x445, 0x845),
            new Info("te", "తెలుగు", "Telugu", 0x44A),
            new Info("ml", "മലയാളം", "Malayalam", 0x44C),
            new Info("kn", "ಕನ್ನಡ", "Kannada", 0x44B),
            new Info("mr", "मराठी", "Marathi", 0x44E),
            new Info("gu", "ગુજરાતી", "Gujarati", 0x447),
            new Info("pa", "ਪੰਜਾਬੀ", "Punjabi", 0x446),
            new Info("ne", "नेपाली", "Nepali", 0x461),
            new Info("si", "සිංහල", "Sinhala", 0x45B),
            new Info("es", "Español", "Spanish", 0xC0A, 0x40A, 0x80A),
            new Info("fr", "Français", "French", 0x40C, 0xC0C),
            new Info("de", "Deutsch", "German", 0x407, 0x807, 0xC07),
            new Info("pt", "Português", "Portuguese", 0x416, 0x816),
            new Info("it", "Italiano", "Italian", 0x410),
            new Info("nl", "Nederlands", "Dutch", 0x413, 0x813),
            new Info("pl", "Polski", "Polish", 0x415),
            new Info("ru", "Русский", "Russian", 0x419),
            new Info("uk", "Українська", "Ukrainian", 0x422),
            new Info("tr", "Türkçe", "Turkish", 0x41F),
            new Info("cs", "Čeština", "Czech", 0x405),
            new Info("ro", "Română", "Romanian", 0x418),
            new Info("hu", "Magyar", "Hungarian", 0x40E),
            new Info("el", "Ελληνικά", "Greek", 0x408),
            new Info("sv", "Svenska", "Swedish", 0x41D),
            new Info("da", "Dansk", "Danish", 0x406),
            new Info("no", "Norsk", "Norwegian", 0x414),
            new Info("fi", "Suomi", "Finnish", 0x40B),
            new Info("sw", "Kiswahili", "Swahili", 0x441),
        };

        /// <summary>How many languages at the start of the list have a translation inside the game.</summary>
        public const int BuiltIn = 7;
        public static bool IsBuiltIn(string code) { for (int i = 0; i < BuiltIn; i++) if (All[i].Code == code) return true; return false; }

        /// <summary>Google Translate text for the current language, or null when the game's own words are used.</summary>
        public static Dictionary<string, string> FromGoogle;
        public static string Translate(string english) { string s; return FromGoogle != null && FromGoogle.TryGetValue(english, out s) ? s : english; }

        static Dictionary<string, string> words = Read("lang.en.txt");
        static readonly Dictionary<string, string> english = Read("lang.en.txt");
        public static string Code = "en";

        public static Info Find(string code) { foreach (Info i in All) if (i.Code == code) return i; return All[0]; }
        public static bool Known(string code) { return Find(code).Code == code; }

        /// <summary>The Windows language if the game has it, otherwise English.</summary>
        public static string Guess() { string c = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName; return Known(c) && IsBuiltIn(c) ? c : "en"; }

        public static void Load(string code)
        {
            Code = Known(code) ? code : "en";
            FromGoogle = Code == "en" || !Google.Ready ? null : Google.Saved(Code);
            if (FromGoogle == null) { if (!IsBuiltIn(Code)) Code = "en"; words = Read("lang." + Code + ".txt"); return; }
            words = Read("data.google.ui.txt");
            foreach (string k in new List<string>(words.Keys))
            {
                string[] p = words[k].Split('|');
                for (int i = 0; i < p.Length; i++) p[i] = Translate(p[i]);
                words[k] = string.Join("|", p);
            }
            words["name"] = Find(Code).Name;
        }

        static Dictionary<string, string> Read(string file)
        {
            Dictionary<string, string> d = new Dictionary<string, string>();
            using (StreamReader r = new StreamReader(Res.Open(file)))
            {
                string s;
                while ((s = r.ReadLine()) != null) { int e = s.IndexOf('='); if (e > 0) d[s.Substring(0, e)] = s.Substring(e + 1); }
            }
            return d;
        }

        public static IEnumerable<string> Keys { get { return english.Keys; } }
        public static string T(string key) { string s; return words.TryGetValue(key, out s) || english.TryGetValue(key, out s) ? s : key; }
        public static string[] List(string key) { return T(key).Split('|'); }

        /// <summary>Puts values into {0}, {1} and so on. The invisible marks keep joined scripts from sticking to the value.</summary>
        public static string F(string key, params object[] a)
        {
            string s = T(key);
            for (int i = 0; i < a.Length; i++) s = s.Replace("{" + i + "}", Code == "en" ? a[i].ToString() : "\u200B" + a[i] + "\u200B");
            return s;
        }
    }
}
