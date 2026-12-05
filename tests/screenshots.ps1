# Regenerates the Windows screenshots used in README.md (docs/images/windows-*.png) from WRead.exe.
# Run after build.ps1:  powershell -STA -File tests\screenshots.ps1
param([string]$Out = (Join-Path (Split-Path $PSScriptRoot) 'docs\images'))
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName PresentationFramework, PresentationCore, WindowsBase, System.Xaml
$root = Split-Path $PSScriptRoot
[void][Reflection.Assembly]::LoadFrom((Join-Path $root 'WRead.exe'))
New-Item -Type Directory $Out -Force | Out-Null
$dir = Join-Path $env:TEMP ("WReadShots-" + [guid]::NewGuid().ToString("N")); New-Item -Type Directory $dir | Out-Null
$utf8 = New-Object Text.UTF8Encoding $false

# Two demo books built from the sample book's own text, so no outside text is needed.
$sample = [WRead.Book]::Sample()
$notes = New-Object Text.StringBuilder
$chapter = 1
foreach ($p in $sample.Pages) {
    [void]$notes.Append("第" + "一二三四"[$chapter - 1] + "章 " + $p.Heading + "`n")
    for ($k = 0; $k -lt 3; $k++) { [void]$notes.Append($p.Body + "`n`n") }
    $chapter++
}
[IO.File]::WriteAllText((Join-Path $dir '草木观察手记.txt'), $notes.ToString(), $utf8)
$walk = "Chapter 1 Morning`n" + ("The street was quiet before the shops opened, and the ginkgo leaves lay in a bright line along the kerb. " * 12) + "`n`nChapter 2 Rain`n" + ("By noon the rain had started, and every window held a small grey copy of the sky. " * 12)
[IO.File]::WriteAllText((Join-Path $dir 'City Walks.txt'), $walk, $utf8)

[System.Threading.SynchronizationContext]::SetSynchronizationContext((New-Object System.Windows.Threading.DispatcherSynchronizationContext))
function Pump($ms) {
    $end = [DateTime]::Now.AddMilliseconds($ms)
    while ([DateTime]::Now -lt $end) {
        $f = New-Object System.Windows.Threading.DispatcherFrame
        [void][System.Windows.Threading.Dispatcher]::CurrentDispatcher.BeginInvoke([System.Windows.Threading.DispatcherPriority]::Background, [Action]{ $f.Continue = $false })
        [System.Windows.Threading.Dispatcher]::PushFrame($f); Start-Sleep -Milliseconds 10
    }
}
function Shot($r, $name) {
    $visual = [System.Windows.Media.VisualTreeHelper]::GetChild($r.Window, 0)
    $b = New-Object System.Windows.Media.Imaging.RenderTargetBitmap ([int]$visual.ActualWidth), ([int]$visual.ActualHeight), 96, 96, ([System.Windows.Media.PixelFormats]::Pbgra32)
    $b.Render($visual)
    $png = New-Object System.Windows.Media.Imaging.PngBitmapEncoder
    $png.Frames.Add([System.Windows.Media.Imaging.BitmapFrame]::Create([System.Windows.Media.Imaging.BitmapSource]$b))
    $fs = [IO.File]::Create((Join-Path $Out "$name.png")); $png.Save($fs); $fs.Close()
    "saved $name.png"
}
function Click($button) { $button.RaiseEvent((New-Object System.Windows.RoutedEventArgs ([System.Windows.Controls.Primitives.ButtonBase]::ClickEvent), $button)) }

$prefs = [WRead.Preferences]::Read((Join-Path $dir 'settings'))
$r = New-Object WRead.Reader $prefs
$r.Window.Width = 1320; $r.Window.Height = 820; $r.Window.Show()
$t = $r.Open([string[]]@((Join-Path $dir '草木观察手记.txt'), (Join-Path $dir 'City Walks.txt'))); while (-not $t.IsCompleted) { Pump 50 }
# The sample book, with its drawing, as a third tab.
$open = [WRead.Reader].GetMethod('OpenTab', [Reflection.BindingFlags]'NonPublic,Instance')
[void]$open.Invoke($r, @($sample, $true)); Pump 600
Shot $r 'windows-day'
$r.ActivateTab(0); Pump 300; $r.Go(1); Pump 300
$r.OpenSearch(); $r.Window.FindName('SearchBox').Text = '叶柄'; Pump 900
Shot $r 'windows-search'
$r.CloseSearch(); Pump 200
$r.Timer.SinceBreak = [WRead.Reader]::RestEvery; $r.ShowRest(); Pump 700
Shot $r 'windows-rest'
$r.CloseRest($true); Pump 400
Click $r.Window.FindName('Themes').Children[2]; Pump 500
Shot $r 'windows-night'
Click $r.Window.FindName('Themes').Children[0]; Pump 300
$r.ActivateTab(1); Pump 300; $r.SetLanguage($true); Pump 500
Shot $r 'windows-english'
$r.SetLanguage($false); Pump 200
$r.Window.Close()
Remove-Item $dir -Recurse -Force
