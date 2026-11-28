param([string]$PreviewDirectory)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$fx = Join-Path $env:WINDIR 'Microsoft.NET/Framework64/v4.0.30319'
$tmp = Join-Path $env:TEMP ("LeafReaderCheck-" + [guid]::NewGuid().ToString("N"))
New-Item -Type Directory -Path $tmp | Out-Null
Copy-Item "$root/LeafReader.exe" $tmp
$refs = @("$tmp/LeafReader.exe", "$fx/WPF/WindowsBase.dll", "$fx/WPF/PresentationCore.dll",
    "$fx/WPF/PresentationFramework.dll", "$fx/System.Xaml.dll", "$fx/System.IO.Compression.dll",
    "$fx/System.IO.Compression.FileSystem.dll") | ForEach-Object { "/reference:$_" }
$source = (Get-Item (Join-Path $PSScriptRoot 'Smoke.cs')).FullName
& "$fx/csc.exe" /nologo /codepage:65001 "/out:$tmp/Check.exe" @refs $source
if ($LASTEXITCODE) { exit $LASTEXITCODE }
if ($PreviewDirectory) {
    New-Item -Type Directory -Path $PreviewDirectory -Force | Out-Null
    & "$tmp/Check.exe" (Resolve-Path $PreviewDirectory).Path
} else {
    & "$tmp/Check.exe"
}
exit $LASTEXITCODE
