using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Media;

namespace WRead {
    // The same three reading themes as the Windows app.
    public sealed class Palette {
        public Color Surface, Ink, Muted, Line, Accent, Tint, Well, Desk, Paper;
        public bool Dark;
        static Color C(string hex) { return Color.Parse(hex); }
        // Surface, Ink, Muted, Line, Accent, Tint, Well, Desk, Paper
        static readonly string[][] Values = {
            new[] {"#FBF8F4","#2B2023","#76696B","#E7DDD8","#6F212B","#F4E4E3","#F3EDE8","#EDE6E0","#FFFDFA"},
            new[] {"#FBF4E7","#3A2A24","#7C6A5A","#E8D9C3","#7A2832","#F2DFD3","#F4EADA","#ECE1CE","#FDF3E0"},
            new[] {"#242A26","#D8D8C7","#ACB5A7","#414A40","#BCD3A9","#354837","#303830","#1C211D","#2B302B"}
        };
        public static Palette For(Preferences pref) {
            int t = Math.Max(0, Math.Min(2, pref.Theme));
            var v = Values[t];
            var p = new Palette {
                Surface = C(v[0]), Ink = C(v[1]), Muted = C(v[2]), Line = C(v[3]), Accent = C(v[4]),
                Tint = C(v[5]), Well = C(v[6]), Desk = C(v[7]), Paper = C(v[8]), Dark = t == 2
            };
            // Custom paper and text colours from the settings, as on Windows.
            Color custom;
            if (pref.PaperColors != null && pref.PaperColors.Length > t && Color.TryParse(pref.PaperColors[t] ?? "", out custom)) p.Paper = custom;
            if (pref.TextColors != null && pref.TextColors.Length > t && Color.TryParse(pref.TextColors[t] ?? "", out custom)) p.Ink = custom;
            return p;
        }
        public static Color Swatch(int theme, bool paper) { return C(Values[theme][paper ? 8 : 1]); }
        public static IBrush B(Color c) { return new SolidColorBrush(c); }
    }

    static class Fonts {
        static bool Mac { get { return OperatingSystem.IsMacOS(); } }
        static HashSet<string> installed;
        static readonly Dictionary<string, string> chosen = new Dictionary<string, string>();
        // The first of the given families that is installed and has a regular-weight face.
        // Only installed families are tried: asking macOS for one of its download-on-demand fonts
        // (Kaiti SC is one) can block, and some families answer a regular request with a medium face.
        static string Pick(string key, params string[] names) {
            string found;
            if (chosen.TryGetValue(key, out found)) return found;
            if (installed == null) installed = new HashSet<string>(FontManager.Current.SystemFonts.Select(f => f.Name));
            found = null;
            foreach (var n in names) {
                if (!installed.Contains(n)) continue;
                IGlyphTypeface face;
                if (FontManager.Current.TryGetGlyphTypeface(new Typeface(n, FontStyle.Normal, FontWeight.Normal), out face) && (int)face.Weight <= 450) { found = n; break; }
            }
            chosen[key] = found;
            return found;
        }
        static string List(params string[] names) { return string.Join(", ", names.Where(n => n != null)); }
        // On macOS the Chinese family comes first: its Latin letters are fine, and Avalonia does not
        // reliably fall back from a Latin family to the next one for Chinese characters.
        public static string Serif { get { return Mac ? List(Pick("serif", "Songti SC", "STSong", "Hiragino Mincho ProN"), "Times New Roman") : "Georgia, Noto Serif SC, SimSun"; } }
        public static string Sans { get { return Mac ? List(Pick("sans", "PingFang SC", "Hiragino Sans GB", "Heiti SC"), "Helvetica Neue") : "Segoe UI, Microsoft YaHei UI"; } }
        public static string Kai { get { return Mac ? (Pick("kai", "Kaiti SC", "STKaiti", "Kaiti TC", "BiauKai") ?? Serif) : "Georgia, KaiTi, STKaiti"; } }
        public static bool HasKai { get { return !Mac || Pick("kai", "Kaiti SC", "STKaiti", "Kaiti TC", "BiauKai") != null; } }
        public static string Interface { get { return Mac ? List(Pick("sans", "PingFang SC", "Hiragino Sans GB", "Heiti SC"), "Helvetica Neue") : "Microsoft YaHei UI, Segoe UI"; } }
        public static string Body(Preferences p) { return p.Kai ? Kai : p.Serif ? Serif : Sans; }
    }

    static class Text {
        static Dictionary<string, string[]> table;
        // Interface text by key from the table shared with the Windows app.
        public static string T(string key) {
            if (table == null) {
                table = new Dictionary<string, string[]>();
                foreach (var row in UiText.All) table[row[0]] = row;
            }
            string[] r;
            return table.TryGetValue(key, out r) ? (Lang.English ? r[2] : r[1]) : key;
        }
        public static string L(string zh, string en) { return Lang.L(zh, en); }
    }
}
