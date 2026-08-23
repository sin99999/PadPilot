# 利用者向けフォルダを dist\PadPilot に出します（フレームワーク依存・win-x64）。
$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
Set-Location $root

$out = Join-Path $root "dist\PadPilot"
if (Test-Path $out) {
    Remove-Item -Recurse -Force $out
}

dotnet publish (Join-Path $root "PadPilot.csproj") `
    -c Release `
    -r win-x64 `
    --self-contained false `
    -o $out

Write-Host "出力: $out"
Write-Host "利用には .NET 10 Desktop Runtime (x64) が必要です。"
