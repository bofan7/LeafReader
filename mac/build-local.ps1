# Builds the macOS app's code on Windows for development. The real macOS packages are built by
# .github/workflows/release.yml on a Mac. Output: errors and warnings only, then "BUILD OK" or "BUILD FAILED".
param([string]$Configuration = 'Debug')
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'; $env:DOTNET_NOLOGO = '1'; $env:DOTNET_CLI_UI_LANGUAGE = 'en'
$dotnet = Get-Command dotnet -ErrorAction SilentlyContinue
$local = Join-Path $env:LOCALAPPDATA 'Microsoft\dotnet\dotnet.exe'
if (Test-Path $local) { $dotnet = $local } elseif ($dotnet) { $dotnet = $dotnet.Source } else { throw 'Install the .NET 8 SDK first.' }
$out = & $dotnet build (Join-Path $PSScriptRoot 'WRead.Mac.csproj') -c $Configuration -nologo 2>&1
$out | Where-Object { $_ -match ': (error|warning) ' -and $_ -notmatch 'CS0618' } | ForEach-Object { ($_ -replace '\s*\[.*\]$', '') -replace '^.*\\mac\\', '' } | Sort-Object -Unique
if ($LASTEXITCODE -eq 0) { 'BUILD OK' } else { 'BUILD FAILED' }
