# Builds the app icon (src/WRead.ico) and the in-app logo (src/Logo.png) from wu-folio.png.
# Run again after editing the artwork, then run build.ps1.
param([string]$Source = (Join-Path $PSScriptRoot 'wu-folio.png'))
$ErrorActionPreference = 'Stop'
$src = Join-Path (Split-Path (Split-Path $PSScriptRoot)) 'src'
Add-Type -ReferencedAssemblies PresentationCore,WindowsBase,System.Xaml -TypeDefinition @'
using System; using System.IO; using System.Windows; using System.Windows.Media; using System.Windows.Media.Imaging;
public static class IconMaker {
    // A rounded square cut from the artwork. Small icons zoom in so the letter stays readable.
    public static byte[] Png(string path, int size) {
        var art = new BitmapImage(); art.BeginInit(); art.UriSource = new Uri(path); art.CacheOption = BitmapCacheOption.OnLoad; art.EndInit();
        double zoom = size <= 24 ? 1.3 : size <= 48 ? 1.15 : 1.0;
        var visual = new DrawingVisual();
        RenderOptions.SetBitmapScalingMode(visual, BitmapScalingMode.HighQuality);
        using (var dc = visual.RenderOpen()) {
            double r = size * 0.22;
            dc.PushClip(new RectangleGeometry(new Rect(0, 0, size, size), r, r));
            double s = size * zoom, o = (size - s) / 2;
            dc.DrawImage(art, new Rect(o, o, s, s));
        }
        var bmp = new RenderTargetBitmap(size, size, 96, 96, PixelFormats.Pbgra32); bmp.Render(visual);
        var enc = new PngBitmapEncoder(); enc.Frames.Add(BitmapFrame.Create(bmp));
        using (var m = new MemoryStream()) { enc.Save(m); return m.ToArray(); }
    }
    public static byte[] MacPng(string path) {
        var art = new BitmapImage(); art.BeginInit(); art.UriSource = new Uri(path); art.CacheOption = BitmapCacheOption.OnLoad; art.EndInit();
        var visual = new DrawingVisual();
        RenderOptions.SetBitmapScalingMode(visual, BitmapScalingMode.HighQuality);
        using (var dc = visual.RenderOpen()) {
            var tile = new Rect(100, 100, 824, 824);
            // A soft shadow under the tile, as on other Mac app icons.
            for (int i = 6; i >= 1; i--) dc.DrawRoundedRectangle(new SolidColorBrush(Color.FromArgb((byte)(9 - i), 0, 0, 0)), null, new Rect(tile.X - i * 2, tile.Y - i + 10, tile.Width + i * 4, tile.Height + i * 2), 185 + i * 2, 185 + i * 2);
            dc.PushClip(new RectangleGeometry(tile, 185, 185));
            dc.DrawImage(art, tile);
        }
        var bmp = new RenderTargetBitmap(1024, 1024, 96, 96, PixelFormats.Pbgra32); bmp.Render(visual);
        var enc = new PngBitmapEncoder(); enc.Frames.Add(BitmapFrame.Create(bmp));
        using (var m = new MemoryStream()) { enc.Save(m); return m.ToArray(); }
    }
    // An .ico holding PNG images, which Windows Vista and later read directly.
    public static void Ico(string path, string output, int[] sizes) {
        var images = new byte[sizes.Length][];
        for (int i = 0; i < sizes.Length; i++) images[i] = Png(path, sizes[i]);
        using (var f = new BinaryWriter(File.Create(output))) {
            f.Write((short)0); f.Write((short)1); f.Write((short)sizes.Length);
            int offset = 6 + 16 * sizes.Length;
            for (int i = 0; i < sizes.Length; i++) {
                f.Write((byte)(sizes[i] >= 256 ? 0 : sizes[i])); f.Write((byte)(sizes[i] >= 256 ? 0 : sizes[i]));
                f.Write((byte)0); f.Write((byte)0); f.Write((short)1); f.Write((short)32);
                f.Write(images[i].Length); f.Write(offset); offset += images[i].Length;
            }
            foreach (var image in images) f.Write(image);
        }
    }
}
'@
$art = (Resolve-Path $Source).Path
[IconMaker]::Ico($art, (Join-Path $src 'WRead.ico'), @(16, 24, 32, 48, 64, 128, 256))
[IO.File]::WriteAllBytes((Join-Path $src 'Logo.png'), [IconMaker]::Png($art, 128))
# macOS icon: Apple's grid puts an 824 px rounded square inside the 1024 px canvas.
$mac = Join-Path (Split-Path $src) 'mac\AppIcon.png'
[IO.File]::WriteAllBytes($mac, [IconMaker]::MacPng($art))
Get-Item (Join-Path $src 'WRead.ico'), (Join-Path $src 'Logo.png'), $mac | Select-Object Name, Length
