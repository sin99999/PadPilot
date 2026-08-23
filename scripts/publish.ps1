# 利用者向けフォルダと ZIP を dist に出します（フレームワーク依存・win-x64・未設定）。
$ErrorActionPreference = "Stop"
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8
$root = Split-Path -Parent $PSScriptRoot
Set-Location $root

$csprojXml = [xml](Get-Content (Join-Path $root "PadPilot.csproj") -Raw)
$version = ($csprojXml.Project.PropertyGroup | ForEach-Object { $_.Version } | Where-Object { $_ }) | Select-Object -First 1
if (-not $version) { $version = "0.0.0" }

$out = Join-Path $root "dist\PadPilot"
$zip = Join-Path $root "dist\PadPilot-$version.zip"
if (Test-Path $out) {
    Remove-Item -Recurse -Force $out
}

dotnet publish (Join-Path $root "PadPilot.csproj") `
    -c Release `
    -r win-x64 `
    --self-contained false `
    -p:DebugType=None `
    -p:DebugSymbols=false `
    -o $out
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

Get-ChildItem -Path $out -Filter *.pdb -Recurse -ErrorAction SilentlyContinue | Remove-Item -Force
Copy-Item (Join-Path $root "LICENSE") $out
Copy-Item (Join-Path $root "THIRD-PARTY-NOTICES.txt") $out
Copy-Item (Join-Path $root "docs\Troubleshooting.md") (Join-Path $out "困ったとき.md")

$readFirst = @"
PadPilot のはじめに
====================

1. このフォルダの PadPilot.exe をダブルクリックして起動します。
2. .NET 10 Desktop Runtime（x64）が必要です。
   https://dotnet.microsoft.com/download/dotnet/10.0
3. 起動用の bat はありません。
4. 割り当てはまだ空です。使い始めると %AppData%\PadPilot\ に保存されます。
5. 詳しくは 困ったとき.md を見てください。
"@
Set-Content -Path (Join-Path $out "はじめにお読みください.txt") -Value $readFirst -Encoding UTF8

$required = @("PadPilot.exe", "LICENSE", "THIRD-PARTY-NOTICES.txt", "はじめにお読みください.txt")
foreach ($name in $required) {
    if (-not (Test-Path (Join-Path $out $name))) {
        throw "配布フォルダに必要なファイルがありません: $name"
    }
}

$forbidden = @(
    "起動.bat",
    "mapping.json",
    "settings.json",
    "AGENTS.md",
    ".cursor"
)
foreach ($name in $forbidden) {
    if (Test-Path (Join-Path $out $name)) {
        throw "配布フォルダに入れてはいけないファイルがあります: $name"
    }
}

if (Test-Path $zip) {
    Remove-Item $zip -Force
}
Compress-Archive -Path $out -DestinationPath $zip -Force

$sizeMb = [math]::Round((Get-Item $zip).Length / 1MB, 1)
Write-Host "出力フォルダ: $out"
Write-Host "ZIP: $zip (${sizeMb} MB)"
Write-Host "起動は PadPilot.exe です。.NET 10 Desktop Runtime (x64) が必要です。"
