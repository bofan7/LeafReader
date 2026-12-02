using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace LeafReader {
    // Keep page positions for the entire book, but materialize only the visible neighborhood.
    sealed class PageStrip : Canvas {
        const double Gap = 14;
        readonly ScrollViewer viewer;
        readonly Func<int, FrameworkElement> create;
        readonly Action<int,double> moved;
        readonly double[] tops, heights;
        readonly Dictionary<int,FrameworkElement> live = new Dictionary<int,FrameworkElement>();
        bool placing;
        public PageStrip(int count, double columnWidth, ScrollViewer view, Func<int,FrameworkElement> make, Action<int,double> onScroll) {
            viewer=view; create=make; moved=onScroll; Width=columnWidth;
            tops=new double[count+1]; heights=Enumerable.Repeat(columnWidth*1.35,count).ToArray();
            Reindex(0);
        }
        void Reindex(int first) {
            for(int i=first;i<heights.Length;i++) tops[i+1]=tops[i]+heights[i]+Gap;
            Height=tops[heights.Length]-Gap;
        }
        int At(double y) {
            int n=Array.BinarySearch(tops,Math.Max(0,y));
            return Math.Min(heights.Length-1,n>=0?n:~n-1);
        }
        // The page's element if it is currently laid out, otherwise null.
        public FrameworkElement Live(int index) {
            FrameworkElement element;
            return live.TryGetValue(index,out element)?element:null;
        }
        public void Jump(int index,double fraction) {
            Place(index,Math.Max(0,Math.Min(.999,fraction)),true);
        }
        public void Scrolled() {
            if(placing || !IsArrangeValid || viewer.ViewportHeight<=0)return;
            double y=Math.Max(0,viewer.VerticalOffset-21);
            int anchor=At(y);
            double fraction=Math.Max(0,Math.Min(.999,(y-tops[anchor])/heights[anchor]));
            Place(anchor,fraction,false);
        }
        void Place(int anchor,double fraction,bool jump) {
            if(placing)return;
            placing=true;
            try {
                double oldY=tops[anchor]+heights[anchor]*fraction;
                int first=Math.Max(0,anchor-1),last=anchor;
                double loaded=0;
                // Measure in reading order. Short and landscape pages can expose several successors.
                for(int i=first;i<heights.Length;i++) {
                    FrameworkElement element;
                    if(!live.TryGetValue(i,out element)) {
                        element=create(i); live.Add(i,element); Children.Add(element);
                        element.Measure(new Size(double.PositiveInfinity,double.PositiveInfinity));
                        heights[i]=Math.Max(1,element.DesiredSize.Height);
                    }
                    last=i;
                    if(i>=anchor)loaded+=(i==anchor?1-fraction:1)*heights[i]+Gap;
                    if(i>anchor && loaded>viewer.ActualHeight+Math.Min(600,viewer.ActualHeight*.6))break;
                }
                foreach(int n in live.Keys.Where(n=>n<first || n>last).ToArray()) {
                    Children.Remove(live[n]);live.Remove(n);
                }
                bool changed=false;
                for(int i=first;i<=last;i++) {
                    if(Math.Abs(tops[i+1]-tops[i]-heights[i]-Gap)>.01) {changed=true;break;}
                }
                if(changed)Reindex(first);
                foreach(var item in live) {
                    Width=Math.Max(Width,item.Value.DesiredSize.Width);
                    SetLeft(item.Value,Math.Max(0,(Width-item.Value.DesiredSize.Width)/2));
                    SetTop(item.Value,tops[item.Key]);
                }
                double newY=tops[anchor]+heights[anchor]*fraction;
                if(jump || Math.Abs(newY-oldY)>.1) {
                    viewer.UpdateLayout();
                    viewer.ScrollToVerticalOffset(anchor==0 && fraction==0?0:newY+21);
                }
                if(!jump && viewer.ScrollableHeight>0 && viewer.VerticalOffset>=viewer.ScrollableHeight-1) {
                    if(last==heights.Length-1 && anchor<last) {moved(last,0);return;}
                }
                moved(anchor,fraction);
            } finally { placing=false; }
        }
    }
}
