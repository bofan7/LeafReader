using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace WRead {
    // A place in the book's text: a page, its chapter title (Part 0) or body (Part 1), and a character offset.
    public struct TextSpot : IComparable<TextSpot> {
        public int Page, Part, Index;
        public TextSpot(int page, int part, int index) { Page = page; Part = part; Index = index; }
        public int CompareTo(TextSpot o) {
            return Page != o.Page ? Page.CompareTo(o.Page) : Part != o.Part ? Part.CompareTo(o.Part) : Index.CompareTo(o.Index);
        }
        public bool SameBox(TextSpot o) { return Page == o.Page && Part == o.Part; }
    }

    // Lets a mouse selection run across pages. Each page is its own text box, so a drag starts as the box's
    // normal selection; once the pointer moves to another page this class takes over, paints the selected
    // part of every page, scrolls when the pointer is held above or below the reading area, and copies the
    // text from the book itself, so pages that have scrolled out of view are still included.
    public sealed class PageSelection {
        readonly FrameworkElement host;
        readonly ScrollViewer viewer;
        readonly Func<Book> book;
        readonly Func<IEnumerable<TextBox>> boxes;
        readonly Func<Brush> accent;
        readonly DispatcherTimer scroll = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(30) };
        TextSpot anchor, focus;
        TextBox anchorBox;
        bool dragging;
        public bool Active { get; private set; }

        public PageSelection(FrameworkElement host, ScrollViewer viewer, Func<Book> book, Func<IEnumerable<TextBox>> boxes, Func<Brush> accent) {
            this.host = host; this.viewer = viewer; this.book = book; this.boxes = boxes; this.accent = accent;
            // Runs after the text box has placed its caret, which is where the drag starts.
            host.AddHandler(UIElement.MouseLeftButtonDownEvent, new MouseButtonEventHandler(Down), true);
            host.PreviewMouseMove += (s, e) => { if (dragging && Update()) e.Handled = true; };
            scroll.Tick += delegate { Tick(); };
        }

        // The page and part a page text box shows, from the tags set when the page is built.
        public static bool SpotOf(TextBox box, int index, out TextSpot spot) {
            spot = new TextSpot();
            var tag = box.Tag as string;
            var content = box.Parent as FrameworkElement;
            var paper = content == null ? null : content.Parent as FrameworkElement;
            if (tag == null || paper == null || !(paper.Tag is int)) return false;
            spot = new TextSpot((int)paper.Tag, tag == "heading" ? 0 : 1, index);
            return true;
        }

        void Down(object sender, MouseButtonEventArgs e) {
            Clear();
            dragging = false;
            if (e.ClickCount != 1 || Keyboard.Modifiers != ModifierKeys.None) return;
            var box = Ancestor<TextBox>(e.OriginalSource as DependencyObject);
            if (box == null || !SpotOf(box, box.CaretIndex, out anchor)) return;
            anchorBox = box; focus = anchor; dragging = true;
            scroll.Start();
        }

        void Tick() {
            if (Mouse.LeftButton != MouseButtonState.Pressed) { dragging = false; scroll.Stop(); return; }
            // Holding the pointer above or below the reading area scrolls it, faster the further out it is.
            double y = Mouse.GetPosition(viewer).Y, h = viewer.ViewportHeight;
            double over = y < 0 ? y : y > h ? y - h : 0;
            if (over == 0 || !Active) return;
            viewer.ScrollToVerticalOffset(viewer.VerticalOffset + Math.Sign(over) * Math.Min(48, 4 + Math.Abs(over) * .4));
            viewer.UpdateLayout();
            Update();
        }

        // Follows the pointer. Returns true once the selection has left its first page and is handled here.
        bool Update() {
            TextBox box; int index;
            if (!Locate(out box, out index)) return Active;
            TextSpot spot;
            if (!SpotOf(box, index, out spot)) return Active;
            if (!Active) {
                if (spot.SameBox(anchor)) return false; // still inside the first page: the text box handles it
                Active = true;
                // The painted selection replaces the box's own one, so both ends look the same.
                if (anchorBox != null && anchorBox.IsVisible) anchorBox.Select(anchor.Index, 0);
            }
            if (spot.CompareTo(focus) != 0) { focus = spot; Paint(); }
            return true;
        }

        // The page text nearest the pointer, and the caret position there.
        bool Locate(out TextBox nearest, out int index) {
            nearest = null; index = 0;
            double best = double.MaxValue;
            Point at = new Point();
            foreach (var b in boxes()) {
                if (!b.IsVisible || b.ActualHeight <= 0) continue;
                Point p = Mouse.GetPosition(b);
                double dy = p.Y < 0 ? -p.Y : Math.Max(0, p.Y - b.ActualHeight);
                double dx = p.X < 0 ? -p.X : Math.Max(0, p.X - b.ActualWidth);
                double d = dy + dx * .5;
                if (d < best) { best = d; nearest = b; at = p; }
            }
            if (nearest == null) return false;
            if (at.Y < 0) index = 0;
            else if (at.Y > nearest.ActualHeight) index = nearest.Text.Length;
            else index = CaretAt(nearest, at);
            return true;
        }

        static int CaretAt(TextBox box, Point p) {
            int i = box.GetCharacterIndexFromPoint(p, true);
            if (i < 0) return 0;
            Rect lead = box.GetRectFromCharacterIndex(i), trail = box.GetRectFromCharacterIndex(i, true);
            // Past the middle of a character, the caret goes after it.
            if (Math.Abs(trail.Top - lead.Top) < 1 && p.X > (lead.Left + trail.Left) / 2) i++;
            if (Math.Abs(trail.Top - lead.Top) >= 1 && p.X > lead.Left) i++;
            return Math.Min(i, box.Text.Length);
        }

        // Sets the selection directly, for example from tests.
        public void Select(TextSpot from, TextSpot to) {
            anchor = from; focus = to; Active = true; dragging = false; anchorBox = null; Paint();
        }
        public void Clear() {
            if (!Active) return;
            Active = false; Paint();
        }

        TextSpot Start { get { return anchor.CompareTo(focus) <= 0 ? anchor : focus; } }
        TextSpot End { get { return anchor.CompareTo(focus) <= 0 ? focus : anchor; } }

        public void Paint() { foreach (var b in boxes()) Mark(b); }
        // Paints this box's share of the selection, or clears it.
        public void Mark(TextBox box) {
            TextSpot here;
            if (!SpotOf(box, 0, out here)) return;
            int from = 0, to = 0;
            if (Active) Range(here, box.Text.Length, out from, out to);
            SelectionMarks.Set(box, from, to, accent());
        }
        void Range(TextSpot part, int length, out int from, out int to) {
            TextSpot s = Start, e = End;
            from = to = 0;
            var first = new TextSpot(part.Page, part.Part, 0);
            if (first.CompareTo(new TextSpot(e.Page, e.Part, 0)) > 0 || first.CompareTo(new TextSpot(s.Page, s.Part, 0)) < 0) return;
            from = part.SameBox(s) ? Math.Min(s.Index, length) : 0;
            to = part.SameBox(e) ? Math.Min(e.Index, length) : length;
        }

        // The selected text, taken from the book: each page title and page body on its own line.
        public string Text { get {
            var b = book();
            if (!Active || b == null || b.Pdf != null) return "";
            TextSpot s = Start, e = End;
            var parts = new List<string>();
            for (int n = Math.Max(0, s.Page); n <= e.Page && n < b.Pages.Count; n++) {
                for (int part = 0; part < 2; part++) {
                    if (part == 0 && !b.Pages[n].StartsChapter) continue;
                    string text = part == 0 ? b.Pages[n].Heading : b.Pages[n].Body;
                    int from, to;
                    Range(new TextSpot(n, part, 0), text.Length, out from, out to);
                    var first = new TextSpot(n, part, 0);
                    if (first.CompareTo(new TextSpot(s.Page, s.Part, 0)) < 0 || first.CompareTo(new TextSpot(e.Page, e.Part, 0)) > 0) continue;
                    if (to > from) parts.Add(text.Substring(from, to - from));
                }
            }
            return string.Join("\n", parts);
        } }

        static T Ancestor<T>(DependencyObject d) where T : DependencyObject {
            while (d != null && !(d is T)) d = d is Visual ? VisualTreeHelper.GetParent(d) : LogicalTreeHelper.GetParent(d);
            return d as T;
        }
    }
}
