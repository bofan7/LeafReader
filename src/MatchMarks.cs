using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace LeafReader {
    // Paints search matches behind a page's text. A TextBox selection cannot do this: without keyboard
    // focus it is drawn in the system's inactive colour, which is almost invisible on the paper.
    public sealed class MatchMarks : Adorner {
        readonly TextBox box;
        readonly Brush others, current;
        readonly Pen outline;
        public IList<int> Starts { get; private set; }
        public int Length { get; private set; }
        // Start of the current match in this box, or -1.
        public int Current { get; private set; }

        MatchMarks(TextBox adorned, Brush accent) : base(adorned) {
            box = adorned; IsHitTestVisible = false;
            others = Faded(accent, .2); current = Faded(accent, .45);
            outline = new Pen(accent, 1.2); outline.Freeze();
        }
        static Brush Faded(Brush accent, double opacity) {
            var b = accent.CloneCurrentValue(); b.Opacity = opacity; b.Freeze(); return b;
        }

        // Shows the given matches on the box, or removes the marks when there are none.
        public static void Set(TextBox box, IList<int> starts, int length, int current, Brush accent) {
            var layer = AdornerLayer.GetAdornerLayer(box);
            if (layer == null) return;
            var existing = layer.GetAdorners(box);
            var marks = existing == null ? null : existing.OfType<MatchMarks>().FirstOrDefault();
            if (starts.Count == 0) { if (marks != null) layer.Remove(marks); return; }
            if (marks == null) { marks = new MatchMarks(box, accent); layer.Add(marks); }
            marks.Starts = starts; marks.Length = length; marks.Current = current;
            marks.InvalidateVisual();
        }
        public static MatchMarks Of(TextBox box) {
            var layer = AdornerLayer.GetAdornerLayer(box);
            var existing = layer == null ? null : layer.GetAdorners(box);
            return existing == null ? null : existing.OfType<MatchMarks>().FirstOrDefault();
        }

        protected override void OnRender(DrawingContext dc) {
            if (Starts == null) return;
            foreach (int start in Starts)
                foreach (var r in Runs(start)) {
                    bool now = start == Current;
                    dc.DrawRoundedRectangle(now ? current : others, now ? outline : null, r, 2, 2);
                }
        }

        // One rectangle per line the match covers, sized to the glyphs rather than the full line spacing.
        IEnumerable<Rect> Runs(int start) {
            int end = Math.Min(box.Text.Length, start + Length);
            double glyph = box.FontSize * 1.3;
            Rect run = Rect.Empty;
            for (int i = start; i < end; i++) {
                Rect lead = box.GetRectFromCharacterIndex(i), trail = box.GetRectFromCharacterIndex(i, true);
                if (lead.IsEmpty) continue;
                // The trailing edge of a line's last character can report the next line.
                double width = Math.Abs(trail.Top - lead.Top) < 1 ? trail.Left - lead.Left : box.FontSize;
                var cell = new Rect(lead.Left, lead.Top + Math.Max(0, (lead.Height - glyph) / 2), Math.Max(1, width), Math.Min(glyph, lead.Height));
                if (!run.IsEmpty && Math.Abs(run.Top - cell.Top) < 1) run.Union(cell);
                else { if (!run.IsEmpty) yield return Pad(run); run = cell; }
            }
            if (!run.IsEmpty) yield return Pad(run);
        }
        static Rect Pad(Rect r) { r.Inflate(1.5, 0); return r; }
    }
}
