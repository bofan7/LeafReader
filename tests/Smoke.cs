using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using LeafReader;

class Smoke {
    static void Check(bool ok,string name) {
        if(!ok)throw new Exception(name);
        Console.WriteLine("PASS "+name);
    }
    static void Add(ZipArchive zip,string path,string xml) {
        using(var output=new StreamWriter(zip.CreateEntry(path).Open(),new UTF8Encoding(false)))output.Write(xml);
    }
    static void Fixtures(string dir) {
        File.WriteAllText(Path.Combine(dir,"book.txt"),"第一章 天色\n"+string.Concat(Enumerable.Repeat("银杏树旁的风。",400))+"\n第二章 雨后\n正文",Encoding.GetEncoding(936));
        using(var zip=ZipFile.Open(Path.Combine(dir,"book.epub"),ZipArchiveMode.Create)) {
            Add(zip,"META-INF/container.xml","<container><rootfile full-path='OPS/book.opf'/></container>");
            Add(zip,"OPS/book.opf","<package><metadata><title>测试书</title></metadata><manifest><item id='b' href='b.xhtml' media-type='application/xhtml+xml'/><item id='a' href='a.xhtml' media-type='application/xhtml+xml'/></manifest><spine><itemref idref='a'/><itemref idref='b'/></spine></package>");
            Add(zip,"OPS/a.xhtml","<html><body><h1>第一章</h1><p>第一段文字</p></body></html>");
            Add(zip,"OPS/b.xhtml","<html><body><h1>第二章</h1><p>第二段文字</p></body></html>");
        }
        var pdf=new StringBuilder("%PDF-1.4\n");
        var draw="0.1 0.5 0.2 rg 30 30 160 210 re f";
        string[] blocks={"<< /Type /Catalog /Pages 2 0 R >>","<< /Type /Pages /Kids [3 0 R 4 0 R] /Count 2 >>",
            "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 300 420] /Contents 5 0 R /Resources << >> >>",
            "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 420 300] /Contents 5 0 R /Resources << >> >>",
            "<< /Length "+draw.Length+" >>\nstream\n"+draw+"\nendstream"};
        var offsets=new StringBuilder("0000000000 65535 f \n");
        for(int i=0;i<blocks.Length;i++){offsets.Append(pdf.Length.ToString("D10")+" 00000 n \n");pdf.Append((i+1)+" 0 obj\n"+blocks[i]+"\nendobj\n");}
        int pos=pdf.Length;pdf.Append("xref\n0 6\n"+offsets+"trailer\n<< /Size 6 /Root 1 0 R >>\nstartxref\n"+pos+"\n%%EOF");
        File.WriteAllText(Path.Combine(dir,"book.pdf"),pdf.ToString(),Encoding.ASCII);
    }
    static System.Collections.Generic.IEnumerable<DependencyObject> Descendants(DependencyObject d) {
        yield return d;
        foreach(var child in LogicalTreeHelper.GetChildren(d).OfType<DependencyObject>())
            foreach(var x in Descendants(child)) yield return x;
    }
    static void Fire(ButtonBase b) { b.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent,b)); }
    static void Layout(Grid root,int width,int height) {
        root.Measure(new Size(width,height));root.Arrange(new Rect(0,0,width,height));root.UpdateLayout();
    }
    static void Screenshot(Grid root,string path) {
        var b=new RenderTargetBitmap((int)root.ActualWidth,(int)root.ActualHeight,96,96,PixelFormats.Pbgra32);
        b.Render(root);
        var png=new PngBitmapEncoder(); png.Frames.Add(BitmapFrame.Create(b));
        using(var f=File.Create(path))png.Save(f);
    }
    static string Long(string s) { return string.Concat(Enumerable.Repeat(s,40)); }
    static string Headings(string text) { return string.Join(" | ",Chapters.Split(text,"书名").Select(c=>c.Heading)); }
    static void ChapterChecks() {
        string[][] yes={
            new[]{"第一章 天色","第一章 天色"},new[]{"第12章：雨后","第12章：雨后"},new[]{"第 3 章 风","第 3 章 风"},
            new[]{"第一百二十三章","第一百二十三章"},new[]{"第壹章 起","第壹章 起"},new[]{"第十二回 宝玉","第十二回 宝玉"},
            new[]{"第二卷 风起","第二卷 风起"},new[]{"第一部分 总论","第一部分 总论"},new[]{"第三节","第三节"},
            new[]{"第１２章 全角","第１２章 全角"},new[]{"第一章天色","第一章天色"},new[]{"第二卷 风起 第一章 少年","第二卷 风起 第一章 少年"},
            new[]{"　　第五章　归来","第五章 归来"},new[]{"【第六章】夜行","第六章 夜行"},new[]{"===第七章 风===","第七章 风"},
            new[]{"★ 第八章 ★","第八章"},new[]{"\uFEFF第一章 开头","第一章 开头"},
            new[]{"卷三 江湖","卷三 江湖"},new[]{"上卷","上卷"},new[]{"序章 少年","序章 少年"},new[]{"楔子","楔子"},
            new[]{"番外一 春","番外一 春"},new[]{"后记","后记"},new[]{"尾声","尾声"},new[]{"目 录","目 录"},
            new[]{"Chapter 1","Chapter 1"},new[]{"CHAPTER 12: The End","CHAPTER 12: The End"},new[]{"Chapter Twenty-One","Chapter Twenty-One"},
            new[]{"Chapter 3 The Storm","Chapter 3 The Storm"},new[]{"Part IV","Part IV"},new[]{"Book One","Book One"},
            new[]{"Prologue","Prologue"},new[]{"Epilogue: Home","Epilogue: Home"}};
        foreach(var c in yes)Check(Chapters.Heading(c[0])==c[1],"heading "+c[0].Trim()+" -> "+Chapters.Heading(c[0]));
        string[] no={"第二天他醒了。","第一次见面，她笑了","第三回合下来，他已经喘不过气","第一章写得很好，我觉得",
            "前言不搭后语","后记得他说过的话","序号：1","上部分是红色","chapter 3 explains this","Part of the problem",
            "Book I was reading","Introduction to algorithms","第一章 "+new string('长',70),"一、准备材料","1. 打开文件"};
        foreach(var s in no)Check(Chapters.Heading(s)==null,"not a heading: "+s);

        Check(Headings("一\n"+Long("风吹过。")+"\n二\n"+Long("雨落下。")+"\n三\n"+Long("天晴了。"))=="一 | 二 | 三",
            "bare Chinese numbers in order become chapters");
        Check(Headings("001 初遇\n"+Long("风吹过。")+"\n002 重逢\n"+Long("雨落下。")+"\n003 离别\n"+Long("天晴了。"))=="001 初遇 | 002 重逢 | 003 离别",
            "zero-padded numbered chapters");
        Check(Headings("开头"+Long("字。")+"\n1. 打开\n2. 关闭\n3. 退出\n"+Long("字。"))=="书名","short numbered list stays in the text");
        Check(Headings("一、甲\n"+Long("风吹过。")+"\n三、乙\n"+Long("风吹过。")+"\n一、丙\n"+Long("风吹过。")+"\n二、丁\n"+Long("风吹过。"))=="书名",
            "numbering that keeps restarting is not chapters");
        Check(Headings("第一章 开始\n"+Long("字。")+"\n一、甲\n短\n二、乙\n短\n三、丙\n短")=="第一章 开始","sections inside a chapter stay in the text");
        var toc=Chapters.Split("书名\n目录\n第一章 甲\n第二章 乙\n\n第三章 丙\n第一章 甲\n正文甲\n第二章 乙\n正文乙\n第三章 丙\n正文丙","书名");
        Check(toc.Count==5 && toc[1].Heading=="目录" && toc[1].Body=="第一章 甲\n第二章 乙\n第三章 丙" && toc[2].Body=="正文甲",
            "table of contents folded into one page: "+string.Join(" | ",toc.Select(c=>c.Heading)));
        var volume=Chapters.Split("第一卷 风起\n第一章 少年\n正文","书名");
        Check(volume.Count==2 && volume[0].Heading=="第一卷 风起" && volume[0].Body=="" && volume[1].Body=="正文","volume title page");
        var twice=Chapters.Split("第一章 天色\n\n第一章 天色\n正文","书名");
        Check(twice.Count==1 && twice[0].Body=="正文","heading repeated on the next line is kept once");
        var front=Chapters.Split("作者：某人\n第一章 甲\n正文","书名");
        Check(front.Count==2 && front[0].Heading=="书名" && !front[0].Detected && front[1].Detected,"text before the first chapter");
    }
    static async Task Run(string[] args) {
        ChapterChecks();
        var dir=Path.Combine(Path.GetTempPath(),"LeafReader-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        Fixtures(dir);var prefs=Preferences.Read(dir);
        var txt=await Book.Open(Path.Combine(dir,"book.txt"));
        Check(txt.Count>=3 && txt.Pages[0].Body.StartsWith("银杏") && txt.Pages.Last().Heading=="第二章 雨后","GBK TXT chapters and pagination");
        Check(txt.Pages[0].StartsChapter && !txt.Pages[1].StartsChapter,"long chapter continues on pages without a new start");
        var epub=await Book.Open(Path.Combine(dir,"book.epub"));
        Check(epub.Title=="测试书" && epub.Count==2 && epub.Pages[0].Body=="第一段文字","EPUB spine order and paragraphs");
        var pdf=await Book.Open(Path.Combine(dir,"book.pdf"));var img=await pdf.RenderPdf(0,320);
        Check(pdf.Count==2 && img.PixelWidth>=320 && Math.Abs(img.PixelHeight/(double)img.PixelWidth-1.4)<.01,"system PDF renderer with mixed page sizes");
        foreach(string ext in new[]{"txt","epub"}) {
            string path=Path.Combine(dir,"拖放 测试."+ext);
            File.Copy(Path.Combine(dir,"book."+ext),path);
            var launch=Program.Startup(new[]{path},Preferences.Read(dir));
            launch.Window.RaiseEvent(new RoutedEventArgs(FrameworkElement.LoadedEvent,launch.Window));
            var wait=Stopwatch.StartNew();
            while(!launch.Window.Title.StartsWith(ext=="txt"?"拖放 测试":"测试书") && wait.ElapsedMilliseconds<4000)await Task.Delay(20);
            Check(wait.ElapsedMilliseconds<4000,"Explorer startup argument with spaces and Chinese: "+ext);
            launch.Window.Close();
        }
        var r=new Reader(prefs);
        r.Window.Width=1320;
        var root=r.UI<Grid>("Root");
        Fire(r.UI<Button>("SettingsToggle"));
        if(r.UI<Border>("Settings").Visibility!=Visibility.Visible) Fire(r.UI<Button>("SettingsToggle"));
        if(r.UI<Border>("Nav").Visibility!=Visibility.Visible) Fire(r.UI<Button>("NavToggle"));
        Layout(root,1320,775);
        await Task.Delay(350);Layout(root,1320,775);
        var view=r.UI<ScrollViewer>("Viewport");var pages=r.UI<StackPanel>("Pages");
        Check(pages.Children.Count==1 && pages.Children[0] is Canvas && view.ScrollableHeight>0,"continuous layout on startup");
        if(args.Length>0)Screenshot(root,Path.Combine(args[0],"day.png"));
        var strip=(Canvas)pages.Children[0];
        Check(strip.Children.Count>=2,"adjacent pages available while scrolling");
        var wheel=new System.Windows.Input.MouseWheelEventArgs(System.Windows.Input.Mouse.PrimaryDevice,Environment.TickCount,-120);
        wheel.RoutedEvent=UIElement.PreviewMouseWheelEvent;view.RaiseEvent(wheel);
        for(int i=0;i<20;i++){await Task.Delay(20);Layout(root,1320,775);}
        Check(wheel.Handled && view.VerticalOffset>0,"wheel moves the continuous reading surface");
        double second=Canvas.GetTop(strip.Children[1])+60;
        view.ScrollToVerticalOffset(second); Layout(root,1320,775);await Task.Delay(100);
        Check(r.UI<TextBox>("PageEntry").Text=="2","scroll across page boundary updates current page");
        double offset=view.VerticalOffset;
        view.ScrollToVerticalOffset(offset-30);Layout(root,1320,775);await Task.Delay(60);
        Check(view.VerticalOffset<offset,"reverse scroll");
        // Selectable page text
        Func<TextBox> bodyBox=()=>((Canvas)pages.Children[0]).Children.OfType<FrameworkElement>()
            .SelectMany(p=>Descendants(p)).OfType<TextBox>().OrderByDescending(t=>t.Text.Length).First();
        var body=bodyBox();
        Check(body.IsReadOnly && body.Text.Length>20,"page text is a read-only selectable box");
        body.Focus();body.Select(0,6);body.Copy();
        string copied=null;
        // Clipboard managers can hold the clipboard briefly right after a copy.
        for(int i=0;i<20 && copied==null;i++){
            try{copied=Clipboard.GetText();}catch(System.Runtime.InteropServices.COMException){}
            if(copied==null)await Task.Delay(50);
        }
        Check(copied==body.Text.Substring(0,6),"copy selected text to clipboard");
        Check(body.ContextMenu!=null && body.ContextMenu.Items.Count==2,"right-click copy menu");
        Fire((Button)r.UI<UniformGrid>("Spacing").Children[0]);Layout(root,1320,775);await Task.Delay(50);Layout(root,1320,775);
        double tight=bodyBox().ActualHeight;
        Fire((Button)r.UI<UniformGrid>("Spacing").Children[2]);Layout(root,1320,775);await Task.Delay(50);Layout(root,1320,775);
        Check(bodyBox().ActualHeight>tight*1.2,"line spacing applies to selectable text");
        Check(bodyBox().FontFamily.Source==(prefs.Serif?Reader.SerifFonts:Reader.SansFonts),"body uses the paired Latin + Chinese font list");
        Fire((Button)r.UI<UniformGrid>("Fonts").Children[1]);Layout(root,1320,775);
        Check(!prefs.Serif && bodyBox().FontFamily.Source==Reader.SansFonts,"sans option switches the body font");
        Fire((Button)r.UI<UniformGrid>("Fonts").Children[0]);Layout(root,1320,775);
        Check(prefs.Serif && bodyBox().FontFamily.Source==Reader.SerifFonts,"serif option switches back");
        Fire((Button)r.UI<UniformGrid>("Spacing").Children[1]);
        // Word-style zoom
        r.ChangeZoom(10);int z1=prefs.Zoom;
        Check(z1%10==0 && z1>0,"zoom step snaps to 10%: "+z1);
        var slider=r.UI<Slider>("ZoomSlider");
        slider.Value=50;Check(prefs.Zoom==100,"slider centre is 100%");
        slider.Value=100;Check(prefs.Zoom==Reader.MaxZoom,"slider right end is max zoom");
        slider.Value=0;Check(prefs.Zoom==Reader.MinZoom,"slider left end is min zoom");
        await Task.Delay(300);Layout(root,1320,775);
        Check((string)r.UI<Button>("ZoomPercent").Content==Reader.MinZoom+"%","zoom readout");
        for(int i=0;i<40;i++)r.ChangeZoom(10);
        Check(prefs.Zoom==Reader.MaxZoom,"zoom in clamps at max");
        for(int i=0;i<8;i++){await Task.Delay(60);Layout(root,1320,775);}
        Check(view.ScrollableWidth>0 && Math.Abs(view.HorizontalOffset-view.ScrollableWidth/2)<view.ScrollableWidth*.1+2,
            "zoomed-in page stays centred horizontally");
        r.ChangeZoom(-1000);Check(prefs.Zoom==Reader.MinZoom,"zoom out clamps at min");
        prefs.Zoom=0;Fire((Button)r.UI<UniformGrid>("Spacing").Children[1]);Layout(root,1320,775);
        // Full screen
        bool settingsShown=r.UI<Border>("Settings").Visibility==Visibility.Visible;
        r.ToggleFullScreen();Layout(root,1320,775);
        Check(r.IsFullScreen && r.Window.WindowStyle==WindowStyle.None && r.Window.WindowState==WindowState.Maximized
            && r.UI<Border>("TopBar").Visibility==Visibility.Collapsed && r.UI<Border>("Nav").Visibility==Visibility.Collapsed
            && r.UI<Border>("Settings").Visibility==Visibility.Collapsed,"full screen hides window chrome and panels");
        r.ToggleFullScreen();Layout(root,1320,775);
        Check(!r.IsFullScreen && r.Window.WindowStyle==WindowStyle.SingleBorderWindow && r.UI<Border>("TopBar").Visibility==Visibility.Visible
            && (r.UI<Border>("Settings").Visibility==Visibility.Visible)==settingsShown,"leaving full screen restores layout");
        r.Window.WindowState=WindowState.Normal;
        // Dragging the navigation edge
        r.UI<Thumb>("NavSplitter").RaiseEvent(new DragStartedEventArgs(0,0));
        r.ResizeNav(300);r.EndNavResize();Layout(root,1320,775);
        Check(r.UI<Border>("Nav").ActualWidth==300 && prefs.NavWidth==300,"drag widens navigation");
        r.ResizeNav(50);Layout(root,1320,775);
        Check(r.UI<Border>("Nav").Visibility==Visibility.Collapsed && r.NavWidth==0,"drag past the edge hides navigation");
        r.ResizeNav(130);Layout(root,1320,775);
        Check(r.UI<Border>("Nav").Visibility==Visibility.Visible && r.NavWidth==Reader.NavMin,"drag back out shows navigation at minimum width");
        r.ResizeNav(5000);Check(r.NavWidth==Reader.NavMax,"navigation width clamps at maximum");
        r.ResizeNav(240);r.EndNavResize();
        r.UI<Thumb>("NavSplitter").RaiseEvent(new DragStartedEventArgs(0,0));
        r.ResizeNav(20);r.EndNavResize();Layout(root,1320,775);
        Check(r.NavWidth==0 && r.UI<Border>("Nav").Visibility==Visibility.Collapsed,"drag ending hidden leaves navigation hidden");
        Fire(r.UI<Button>("NavToggle"));Layout(root,1320,775);
        Check(r.NavWidth==240,"toggle restores the width from before hiding");
        r.ResizeNav(260);r.EndNavResize();
        for(int i=0;i<60 && Preferences.Read(dir).NavWidth!=260;i++)await Task.Delay(50);
        Check(Preferences.Read(dir).NavWidth==260,"navigation width is saved");
        Fire(r.UI<Button>("Mark")); Fire(r.UI<Button>("MarksTab"));
        Check(r.UI<ListBox>("Navigation").Items.Count==1,"bookmark under cursor page");
        r.Go(0);Fire(r.UI<Button>("ContentsTab"));
        Fire((Button)r.UI<UniformGrid>("Themes").Children[2]);Layout(root,1320,775);
        if(args.Length>0)Screenshot(root,Path.Combine(args[0],"night.png"));
        Check(prefs.Theme==2,"night palette");
        r.UI<TextBox>("PaperHex").Text="#1a1B1c";r.UI<TextBox>("InkHex").Text="fFFFFF";
        Fire(r.UI<Button>("ApplyColors"));
        // Saving is debounced and any queued re-render restarts the timer, so poll instead of a fixed wait.
        for(int i=0;i<60 && Preferences.Read(dir).TextColors[2]!="#FFFFFF";i++)await Task.Delay(50);
        Check(Preferences.Read(dir).TextColors[2]=="#FFFFFF" && prefs.PaperColors[2]=="#1A1B1C","saved custom reading colors");
        r.UI<TextBox>("InkHex").Text="oops";Fire(r.UI<Button>("ApplyColors"));
        Check(r.UI<TextBlock>("ColorError").Visibility==Visibility.Visible && prefs.TextColors[2]=="#FFFFFF","invalid color preserves saved value");
        await r.Load(Path.Combine(dir,"book.pdf"));Layout(root,1320,775);
        Func<Image> pdfImage=()=>((Canvas)pages.Children[0]).Children.OfType<Border>().Select(x=>x.Child as Image).FirstOrDefault(x=>x!=null);
        var timer=Stopwatch.StartNew();
        while(pdfImage()==null && timer.ElapsedMilliseconds<8000){await Task.Delay(60);Layout(root,1320,775);}
        Check(pdfImage()!=null,"PDF visible in continuous reader");
        var bitmap=(BitmapSource)pdfImage().Source;var pix=new byte[4];
        bitmap.CopyPixels(new Int32Rect(0,0,1,1),pix,4,0);
        Check(pix[0]==28 && pix[1]==27 && pix[2]==26,"PDF white paper remapped for night reading");
        Fire((Button)r.UI<UniformGrid>("Layouts").Children[2]);Layout(root,1320,775);
        Check(pages.Children.Count==2,"two-page layout");
        Fire((Button)r.UI<UniformGrid>("Layouts").Children[0]);await r.Load(Path.Combine(dir,"book.txt"));Layout(root,1320,775);
        r.Go(2);Fire(r.UI<Button>("Mark"));
        Func<bool> savedMark=()=>{var h=Preferences.Read(dir).Recent.FirstOrDefault(x=>x.Path.EndsWith(".txt"));return h!=null && h.Page==2 && h.Marks.Contains(2);};
        for(int i=0;i<60 && !savedMark();i++)await Task.Delay(50);
        var restored=Preferences.Read(dir);
        var last=restored.Recent.First(x=>x.Path.EndsWith(".txt"));
        Check(last.Page==2 && last.Marks.Contains(2) && restored.Theme==2,"persistent progress bookmarks and theme");
        await r.Load(Path.Combine(dir,"book.epub"));await r.Load(Path.Combine(dir,"book.txt"));Layout(root,1320,775);
        Check(r.UI<TextBox>("PageEntry").Text=="3","reopen resumes current page");
        var titles=((Canvas)pages.Children[0]).Children.OfType<FrameworkElement>().SelectMany(p=>Descendants(p)).OfType<TextBox>()
            .Where(t=>t.FontWeight==FontWeights.Bold).Select(t=>t.Text).ToList();
        Check(titles.Count==titles.Distinct().Count() && titles.Count<((Canvas)pages.Children[0]).Children.Count,
            "chapter title only on its first page: "+string.Join(" | ",titles));
        // Contents list scrolls in proportion to the wheel distance
        File.WriteAllText(Path.Combine(dir,"many.txt"),string.Concat(Enumerable.Range(1,80).Select(i=>"第"+i+"章 标题\n正文。\n")),Encoding.UTF8);
        await r.Load(Path.Combine(dir,"many.txt"));Layout(root,1320,775);
        var nav=r.UI<ListBox>("Navigation");Func<DependencyObject,ScrollViewer> findView=null;findView=d=>{for(int i=0;i<VisualTreeHelper.GetChildrenCount(d);i++){var c=VisualTreeHelper.GetChild(d,i);var v=c as ScrollViewer??findView(c);if(v!=null)return v;}return null;};var navView=findView(nav);
        Func<int,double> spin=delta=>{
            double before=navView.VerticalOffset;
            var e=new System.Windows.Input.MouseWheelEventArgs(System.Windows.Input.Mouse.PrimaryDevice,Environment.TickCount,delta);
            e.RoutedEvent=UIElement.PreviewMouseWheelEvent;nav.RaiseEvent(e);Layout(root,1320,775);
            return navView.VerticalOffset-before;
        };
        double notch=spin(-120),nudge=spin(-12);
        int wheelLines=SystemParameters.WheelScrollLines;
        Check(navView.ScrollableHeight>notch*2 && (wheelLines<0 || Math.Abs(notch-wheelLines*Reader.NavWheelLine)<.5)
            && Math.Abs(nudge-notch/10)<.5,"contents list wheel scroll is proportional: "+notch+" / "+nudge);
        // Search (Ctrl+F)
        var manyBook=await Book.Open(Path.Combine(dir,"many.txt"));
        var found=manyBook.Find("第50章",100);
        Check(found.Count==1 && found[0].Page==49 && found[0].InHeading && found[0].Start==0,"search finds a chapter title");
        Check(manyBook.Find("标题",100).Count==80 && manyBook.Find("正文",10).Count==10 && manyBook.Find("",10).Count==0
            && Book.Sample().Find("银杏",100).Count>0 && txt.Find("天色",100).Count==1,"search counts, limit and empty term");
        Check(Book.Sample().Find("ABC",9).Count==0 && pdf.Find("a",9).Count==0,"no matches and PDF");
        File.WriteAllText(Path.Combine(dir,"case.txt"),"Chapter 1\nThe Leaf and the leaf.\n",Encoding.UTF8);
        Check((await Book.Open(Path.Combine(dir,"case.txt"))).Find("LEAF",9).Count==2,"search ignores letter case");
        var searchBox=r.UI<TextBox>("SearchBox");var searchCount=r.UI<TextBlock>("SearchCount");
        Func<string,Task> waitCount=async prefix=>{for(int i=0;i<100 && !searchCount.Text.StartsWith(prefix);i++){await Task.Delay(30);Layout(root,1320,775);}};
        r.Go(0);r.OpenSearch();Layout(root,1320,775);
        Check(r.SearchOpen && r.UI<Border>("SearchBar").ActualWidth>0,"Ctrl+F opens the search bar");
        searchBox.Text="第50章";await waitCount("1 / 1");
        Func<IEnumerable<TextBox>> pageBoxes=()=>pages.Children.OfType<FrameworkElement>().SelectMany(p=>Descendants(p)).OfType<TextBox>();
        // The text box holding the current match, and the matched text.
        Func<TextBox> selectedBox=()=>pageBoxes().FirstOrDefault(t=>MatchMarks.Of(t)!=null && MatchMarks.Of(t).Current>=0);
        Func<TextBox,string> marked=b=>b.Text.Substring(MatchMarks.Of(b).Current,MatchMarks.Of(b).Length);
        var hitBox=selectedBox();
        Check(searchCount.Text=="1 / 1" && r.UI<TextBox>("PageEntry").Text=="50" && hitBox!=null && marked(hitBox)=="第50章",
            "typing jumps to and highlights the match: "+searchCount.Text+" page "+r.UI<TextBox>("PageEntry").Text);
        var hitRect=hitBox.TransformToAncestor(view).TransformBounds(hitBox.GetRectFromCharacterIndex(MatchMarks.Of(hitBox).Current));
        Check(hitRect.Top>=0 && hitRect.Bottom<=view.ViewportHeight,"match is scrolled into view: "+hitRect.Top);
        searchBox.Text="标题";await waitCount("50 / 80");
        Check(searchCount.Text=="50 / 80","new term starts from the reading position: "+searchCount.Text);
        // Page index holding the highlighted match, if it is on screen.
        Func<int> hitPage=()=>{
            var b=selectedBox(); if(b==null)return -1;
            var paper=((Canvas)pages.Children[0]).Children.OfType<FrameworkElement>().First(p=>Descendants(p).Contains(b));
            var at=b.TransformToAncestor(view).TransformBounds(b.GetRectFromCharacterIndex(MatchMarks.Of(b).Current));
            return at.Top>=0 && at.Bottom<=view.ViewportHeight && marked(b)=="标题"?(int)paper.Tag:-2;
        };
        await Task.Delay(50);
        var others=pageBoxes().Where(b=>MatchMarks.Of(b)!=null && MatchMarks.Of(b).Current<0).ToList();
        Check(others.Count>=1 && others.All(b=>MatchMarks.Of(b).Starts.Count==1 && b.Text.Substring(MatchMarks.Of(b).Starts[0],2)=="标题"),
            "other matches on screen are marked too: "+others.Count);
        r.FindNext(1);Layout(root,1320,775);
        Check(searchCount.Text=="51 / 80" && hitPage()==50,"next match: "+searchCount.Text+" on page index "+hitPage());
        for(int i=0;i<30;i++)r.FindNext(1);
        Layout(root,1320,775);
        Check(searchCount.Text=="1 / 80" && hitPage()==0 && r.UI<TextBox>("PageEntry").Text=="1","search wraps past the end: "+searchCount.Text+" "+hitPage());
        r.FindNext(-1);Layout(root,1320,775);
        Check(searchCount.Text=="80 / 80" && hitPage()==79,"previous wraps to the last match: "+hitPage());
        searchBox.Text="找不到的词";await waitCount("无结果");
        Check(searchCount.Text=="无结果" && !r.UI<Button>("SearchNext").IsEnabled,"no match message");
        searchBox.Text="第3章";await waitCount("1 /");
        Fire((Button)r.UI<UniformGrid>("Layouts").Children[1]);Layout(root,1320,775);await Task.Delay(50);
        Check(r.UI<TextBox>("PageEntry").Text=="3" && selectedBox()!=null && marked(selectedBox())=="第3章","search in single-page layout keeps the highlight after re-rendering");
        Fire((Button)r.UI<UniformGrid>("Layouts").Children[0]);Layout(root,1320,775);
        r.CloseSearch();Layout(root,1320,775);
        Check(!r.SearchOpen && pageBoxes().All(b=>MatchMarks.Of(b)==null),"closing search clears the highlight");
        Fire(r.UI<Button>("NavToggle"));Fire(r.UI<Button>("CloseSettings"));
        Layout(root,660,480);await Task.Delay(260);Layout(root,660,480);
        Check(view.ViewportWidth>500 && view.ScrollableWidth<2,"compact window fits text without horizontal scrolling");
        // Keyboard focus needs a window on screen.
        var shown=new Reader(Preferences.Read(dir));shown.Window.Show();await Task.Delay(200);
        shown.OpenSearch();await Task.Delay(50);
        Check(shown.UI<TextBox>("SearchBox").IsKeyboardFocused,"search box takes the cursor when opened");
        shown.Window.Close();
    }
    [STAThread] static int Main(string[] args) {
        var app=new Application { ShutdownMode=ShutdownMode.OnExplicitShutdown };
        int result=0;
        app.Dispatcher.BeginInvoke(new Action(async delegate {
            try {await Run(args);}catch(Exception ex){Console.Error.WriteLine(ex); result=1;}finally{app.Shutdown();}
        }));
        app.Run();return result;
    }
}
