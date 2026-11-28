using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace LeafReader {
    // Draw the sample's botanical plate at device resolution, including its leaf venation.
    public sealed class Botany : FrameworkElement {
        readonly bool cover, night;
        public Botany(bool miniature = false,bool nightMode = false) { cover = miniature; night=nightMode; SnapsToDevicePixels = false; }
        static SolidColorBrush Paint(string hex) { return new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex)); }
        static void Caption(DrawingContext dc, string text, double x, double y, double size, string font, string color, bool italic = false) {
            var face = new Typeface(new FontFamily(font), italic ? FontStyles.Italic : FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
            dc.DrawText(new FormattedText(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, face, size, Paint(color), 1.0), new Point(x,y));
        }
        static Point Vein(double angle, double fraction) {
            double a = angle * Math.PI / 180;
            double notch = Math.Exp(-Math.Abs(angle - 3) * .12) * 21;
            double radius = 77 + 5 * Math.Sin(a * 3) - 10 * Math.Pow(Math.Abs(angle / 76), 2) - notch;
            radius += 1.5 * Math.Sin(angle * .44) + .9 * Math.Cos(angle * .88);
            return new Point(Math.Sin(a) * radius * fraction * (.55 + .55 * fraction), -Math.Cos(a) * radius * fraction - 7 * Math.Sin(a * 2) * fraction);
        }
        static void Leaf(DrawingContext dc, double x, double y, double scale, double rotation, string light, string dark) {
            dc.PushTransform(new TranslateTransform(x,y)); dc.PushTransform(new RotateTransform(rotation)); dc.PushTransform(new ScaleTransform(scale,scale));
            var shape = new StreamGeometry();
            using (var g = shape.Open()) {
                g.BeginFigure(new Point(0,0), true, true);
                for (int a = -78; a <= 78; a++) g.LineTo(Vein(a,1), true, false);
            }
            dc.DrawGeometry(new LinearGradientBrush(Paint(light).Color,Paint(dark).Color,72), new Pen(Paint("#68734A"), .65),shape);
            var pen = new Pen(Paint("#85607139"), .63);
            for (int a = -76; a <= 76; a += 4) {
                var vein = new StreamGeometry();
                using (var g = vein.Open()) {
                    g.BeginFigure(new Point(0,0),false,false);
                    for (int k = 1; k<=10; k++) g.LineTo(Vein(a, k/10.0),true,false);
                }
                dc.DrawGeometry(null,pen,vein);
                dc.DrawLine(new Pen(Paint("#77F4EEBE"), .55),Vein(a,.58),Vein(a+1.6,1));
            }
            dc.Pop(); dc.Pop(); dc.Pop();
        }
        protected override void OnRender(DrawingContext dc) {
            base.OnRender(dc);
            if (ActualWidth <= 0 || ActualHeight <= 0) return;
            dc.PushClip(new RectangleGeometry(new Rect(0,0,ActualWidth,ActualHeight)));
            if (cover) {
                dc.PushTransform(new ScaleTransform(ActualWidth/44, ActualHeight/59));
                dc.DrawRectangle(Paint("#2D5142"),null,new Rect(0,0,44,59));
                dc.DrawRectangle(Paint("#65806B"),null,new Rect(3,0,1,59));
                Caption(dc,"草木",9,6,11,"SimSun","#F3EBCD");
                Leaf(dc,28,48,.25,18,"#DAC983","#9FA869");
                dc.DrawLine(new Pen(Paint("#CCBA81"),.8),new Point(28,48),new Point(23,57)); dc.Pop();
            } else {
                dc.DrawRectangle(Paint(night?"#353D33":"#F1EFDF"),null,new Rect(0,0,ActualWidth,ActualHeight));
                dc.PushTransform(new ScaleTransform(ActualWidth/580,ActualHeight/186));
                var random = new Random(21); var speck = Paint("#296F7657");
                for (int i=0;i<950;i++) dc.DrawEllipse(speck,null,new Point(random.NextDouble()*580,random.NextDouble()*186),.45,.32);
                Caption(dc,"Ginkgo",23,26,29,"Georgia",night?"#D3D7BA":"#47533F",true);
                Caption(dc,"biloba",24,57,29,"Georgia",night?"#D3D7BA":"#47533F",true);
                Caption(dc,"银杏科  ·  银杏属",25,106,11,"Microsoft YaHei UI",night?"#BBCAAE":"#58654F");
                dc.DrawLine(new Pen(Paint("#8F967F"),.8),new Point(25,151),new Point(69,151));
                for(int i=0;i<5;i++) dc.DrawLine(new Pen(Paint("#8F967F"),.8),new Point(25+i*11,146),new Point(25+i*11,151));
                var stem = new Pen(Paint("#827553"),2.1);
                dc.DrawGeometry(null,stem,Geometry.Parse("M 325,192 Q 355,164 379,141 Q 404,110 430,75 M 377,145 Q 350,117 327,104 M 365,157 Q 405,153 449,132 M 349,172 Q 309,152 282,144"));
                Leaf(dc,327,104,.91,-34,"#BFBC79","#909D60");
                Leaf(dc,430,76,.84,27,"#CDD08E","#92A76D");
                Leaf(dc,449,132,.94,68,"#B9C58A","#889F69");
                Leaf(dc,282,144,.61,-66,"#DACA83","#ABA662");
                Caption(dc,"Fig. 01",507,156,12,"Georgia",night?"#BBCAAE":"#72765A",true); dc.Pop();
            }
            dc.Pop();
        }
    }
}
