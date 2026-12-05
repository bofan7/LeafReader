using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace WRead {
    public class LeafPage {
        public string Heading, Body;
        public bool StartsChapter;
        public LeafPage(string heading, string body, bool first = true) { Heading = heading; Body = body; StartsChapter = first; }
    }
    public struct SearchHit {
        public int Page, Start;
        public bool InHeading;
    }
    // A document: its pages of text, or a PDF. PDF loading and rendering are per platform (PdfWindows.cs, and the macOS app).
    public partial class Book {
        public string Key, Title, Type;
        public List<LeafPage> Pages = new List<LeafPage>();
        public int Count { get { return IsPdf ? PdfPageCount : Pages.Count; } }
        public bool IsSample { get { return Key == "@field-notes"; } }
        public static Book Sample() {
            var book = new Book { Key = "@field-notes", Title = "草木观察手记", Type = "示例读本" };
            book.Pages.Add(new LeafPage("银杏，一枚秋天的折扇", "捡起一枚银杏叶，迎着天光看，细脉从叶柄处分开，向扇缘延伸。叶面没有一条醒目的主脉，只有许多条细线，一路分岔，一路向外生长。\n\n同一棵树上的叶子也有各自的轮廓。有的扇缘平缓，有的中央深深凹下，仿佛两片小小的翅膀。将两枚叶柄对齐，这些微小的差别便清晰起来。"));
            book.Pages.Add(new LeafPage("香樟与一阵清风", "午后的风沿街角拐进来，香樟的叶子一齐翻了个面。先看叶背，再看叶面，光泽和颜色的差别，比远望树冠时更分明。\n\n我在台阶边拾起一枚落叶，沿着叶柄向上找，在叶片下部能看见几条清晰的脉络。把它放在薄纸下面，用铅笔侧锋轻扫，纸上慢慢浮起另一枚叶子。\n\n回家翻开手记，纸页里夹着轻微的香气。那阵风早已走远，留下的轮廓却还在。"));
            book.Pages.Add(new LeafPage("竹影穿过窗台", "窗边的竹子不时碰到玻璃。抬眼去看，只是一丛寻常的绿；摊开纸，才发现每一节竹秆都给影子划下了停顿。\n\n我描下一条枝，又描下另一条。光线缓缓移动，最先描好的叶尖已经偏到铅笔线外。于是我留下两道轮廓，在旁边写下相隔的时间。\n\n原来一页观察记录也可以记住风。"));
            book.Pages.Add(new LeafPage("雨后，石阶上的苔", "雨水退去后，背阴的石阶还亮着一层绿。蹲下来，原本平滑的一片颜色变成高低不一的细小枝叶。\n\n我沿石缝画了一条线，把有水和将干的两处分别涂上颜色。手记里的绿色从来不够用，一支铅笔反而能记下更多层次。\n\n离开时我绕开那一级台阶，让这片小小的风景留在原处。"));
            return book;
        }
        public static async Task<Book> Open(string path) {
            var book = new Book { Key = Path.GetFullPath(path), Title = Path.GetFileNameWithoutExtension(path), Type = Path.GetExtension(path).TrimStart('.').ToUpperInvariant() };
            switch (book.Type) {
                case "PDF":
                    await book.OpenPdf(book.Key);
                    break;
                case "TXT": await Task.Run(() => book.ReadText(path)); break;
                case "EPUB": await Task.Run(() => book.ReadEpub(path)); break;
                default: throw new InvalidDataException(Lang.L("请选择 PDF、EPUB 或 TXT 文件。", "Please choose a PDF, EPUB or TXT file."));
            }
            if (book.Count == 0) throw new InvalidDataException(Lang.L("文档中没有可阅读的页面或文字。", "The document has no pages or text to read."));
            return book;
        }
        void ReadText(string path) {
            if (new FileInfo(path).Length > 40L * 1024 * 1024) throw new InvalidDataException(Lang.L("TXT 文件超过 40 MB。", "The TXT file is larger than 40 MB."));
            byte[] bytes = File.ReadAllBytes(path);
            string content;
            try {
                using (var reader = new StreamReader(new MemoryStream(bytes), new UTF8Encoding(false, true), true)) content = reader.ReadToEnd();
            } catch (DecoderFallbackException) { content = Encoding.GetEncoding(936).GetString(bytes); }
            foreach (var chapter in Chapters.Split(content, Title)) {
                // A heading with no text of its own (such as a volume title) still gets a page and a contents entry.
                if (chapter.Body.Length == 0) Pages.Add(new LeafPage(chapter.Heading, ""));
                else AddText(chapter.Heading, chapter.Body);
            }
        }
        void AddText(string heading, string text) {
            text = text.Replace("\r", "").Trim();
            bool first = true;
            for (int offset = 0; offset < text.Length;) {
                int end = Math.Min(text.Length, offset + 1100);
                if (end < text.Length) {
                    int line = text.LastIndexOfAny(new char[] { '\n', '。', '！', '？', '.', ' ' }, end - 1, end - offset);
                    if (line > offset + 540) end = line + 1;
                    if (char.IsHighSurrogate(text[end - 1])) --end;
                }
                Pages.Add(new LeafPage(heading, text.Substring(offset, end - offset).Trim(), first));
                first = false; offset = end;
            }
        }
        static XDocument ReadXml(ZipArchive zip, string name) {
            var entry = zip.GetEntry(name);
            if (entry == null || entry.Length > 12 * 1024 * 1024) throw new InvalidDataException(Lang.L("EPUB 缺少内容文件，或章节过大。", "The EPUB is missing a content file, or a chapter is too large."));
            using (var stream = entry.Open())
            using (var xml = XmlReader.Create(stream, new XmlReaderSettings { DtdProcessing = DtdProcessing.Ignore, XmlResolver = null, MaxCharactersInDocument = 12000000 })) return XDocument.Load(xml);
        }
        static string Attr(XElement e, string key) { return (string)e.Attribute(key) ?? ""; }
        void ReadEpub(string path) {
            using (var zip = ZipFile.OpenRead(path)) {
                var root = ReadXml(zip, "META-INF/container.xml").Descendants().FirstOrDefault(x => x.Name.LocalName == "rootfile");
                if (root == null) throw new InvalidDataException(Lang.L("无法找到 EPUB 的书籍目录。", "Cannot find the EPUB's table of contents."));
                string package = Attr(root, "full-path");
                var opf = ReadXml(zip, package);
                var title = opf.Descendants().FirstOrDefault(x => x.Name.LocalName == "title");
                if (title != null && title.Value.Trim().Length > 0) Title = title.Value.Trim();
                var items = opf.Descendants().Where(x => x.Name.LocalName == "item").ToDictionary(x => Attr(x, "id"));
                long total = 0;
                foreach (var item in opf.Descendants().Where(x => x.Name.LocalName == "itemref")) {
                    XElement entry;
                    if (!items.TryGetValue(Attr(item, "idref"), out entry) || !Attr(entry, "media-type").Contains("html")) continue;
                    var uri = new Uri(new Uri("https://book.local/" + package), Attr(entry, "href"));
                    string name = Uri.UnescapeDataString(uri.AbsolutePath.Substring(1));
                    var member = zip.GetEntry(name);
                    total += member == null ? 0 : member.Length;
                    if (total > 64L * 1024 * 1024) throw new InvalidDataException(Lang.L("EPUB 的正文超过 64 MB。", "The EPUB text is larger than 64 MB."));
                    var chapter = ReadXml(zip, name);
                    var body = chapter.Descendants().FirstOrDefault(x => x.Name.LocalName == "body");
                    if (body == null) continue;
                    var h = body.Descendants().FirstOrDefault(x => Regex.IsMatch(x.Name.LocalName, "^h[1-6]$"));
                    string heading = h == null ? Path.GetFileNameWithoutExtension(name) : h.Value.Trim();
                    if (h != null) h.Remove();
                    foreach (var el in body.Descendants().Where(x => x.Name.LocalName == "script" || x.Name.LocalName == "style").ToList()) el.Remove();
                    foreach (var el in body.Descendants().Where(x => Regex.IsMatch(x.Name.LocalName, "^(p|br|div|li|h[1-6]|tr|section|blockquote)$")).ToList()) el.AddAfterSelf(new XText("\n"));
                    var paragraphs = body.Value.Split('\n').Select(x => Regex.Replace(x.Trim(), @"\s+", " ")).Where(x => x.Length > 0);
                    string content = string.Join("\n\n", paragraphs);
                    AddText(heading, content.Length == 0 && h != null ? heading : content);
                }
            }
        }
        // Case-insensitive matches in reading order: a page's chapter title (shown on its first page) before its text.
        // PDF pages are drawn as images, so there is no text to search.
        public List<SearchHit> Find(string query, int max) {
            var hits = new List<SearchHit>();
            if (IsPdf || string.IsNullOrEmpty(query)) return hits;
            for (int n = 0; n < Pages.Count && hits.Count < max; n++) {
                if (Pages[n].StartsChapter) Scan(hits, n, true, Pages[n].Heading, query, max);
                Scan(hits, n, false, Pages[n].Body, query, max);
            }
            return hits;
        }
        static void Scan(List<SearchHit> hits, int page, bool heading, string text, string query, int max) {
            for (int i = text.IndexOf(query, StringComparison.OrdinalIgnoreCase); i >= 0 && hits.Count < max;
                 i = text.IndexOf(query, i + query.Length, StringComparison.OrdinalIgnoreCase))
                hits.Add(new SearchHit { Page = page, Start = i, InHeading = heading });
        }
    }
    public class History {
        public string Path; public string Title; public int Page; public double Offset; public List<int> Marks = new List<int>();
    }
    public class Preferences {
        public string[] PaperColors = new string[3], TextColors = new string[3];
        public int Theme, Zoom, FontSize = 18, Layout;
        public bool Serif = true, Remember = true;
        public double LineHeight = 1.85;
        public double NavWidth; // 0 = default width for the window size
        public List<History> Recent = new List<History>();
        public List<string> Tabs = new List<string>(); // open documents, in tab order
        public string ReadingDay; // yyyy-MM-dd of the reading day, which starts at 2:00
        public double ReadingSeconds; // time read on that day
        public bool RestReminder = true; // remind to rest the eyes every 30 minutes of reading
        public bool CountTime = true; // count and show today's reading time
        public bool Kai; // body text in KaiTi; overrides Serif
        public string Language = "zh"; // interface language: "zh" (default) or "en"
        static readonly string AppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        [XmlIgnore] public string DirectoryPath = Path.Combine(AppData, "WRead");
        // Settings from before the app was renamed from LeafReader. Read once; saving writes to the new folder.
        public static string LegacyDirectory = Path.Combine(AppData, "LeafReader");
        public static Preferences Read(string directory = null, string legacy = null) {
            var defaults = new Preferences();
            if (directory != null) defaults.DirectoryPath = directory;
            if (directory == null) legacy = LegacyDirectory;
            string file = Path.Combine(defaults.DirectoryPath, "reader.xml");
            if (legacy != null && !File.Exists(file)) file = Path.Combine(legacy, "reader.xml");
            try {
                using (var f = File.OpenRead(file)) {
                    var loaded = (Preferences)new XmlSerializer(typeof(Preferences)).Deserialize(f);
                    loaded.DirectoryPath = defaults.DirectoryPath;
                    return loaded;
                }
            } catch { return defaults; }
        }
        public void Save() {
            Directory.CreateDirectory(DirectoryPath);
            string filePath = Path.Combine(DirectoryPath, "reader.xml");
            var tmp = Path.Combine(DirectoryPath, Guid.NewGuid().ToString("N") + ".tmp");
            try {
                using (var f = File.Create(tmp)) new XmlSerializer(typeof(Preferences)).Serialize(f, this);
                if (File.Exists(filePath)) File.Replace(tmp, filePath, null); else File.Move(tmp, filePath);
            } finally { if (File.Exists(tmp)) File.Delete(tmp); }
        }
    }
}
