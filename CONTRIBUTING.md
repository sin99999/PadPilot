# Contributing

PadPilot への関心ありがとうございます。

**改変・fork・プルリクエストは事前の許可なしで構いません。** issue や PR をそのまま送ってください。

ソースコードの著作権は PadPilot Project に帰属します（[LICENSE](LICENSE) / MIT License）。利用・改変の条件は LICENSE に従ってください。

## 報告

再現手順・OS・コントローラーの種類を書いていただけると助かります。起動しないときは [docs/Troubleshooting.md](docs/Troubleshooting.md) もご覧ください。

## 開発

```powershell
dotnet build PadPilot.slnx -c Debug
dotnet test PadPilot.Tests\PadPilot.Tests.csproj -c Debug
dotnet run --project PadPilot.csproj -c Debug
```

- 実行には Windows と [.NET 10 Desktop Runtime（x64）](https://dotnet.microsoft.com/download/dotnet/10.0) が必要です
- `bin/`・`obj/`・`dist/`・個人の割り当てファイルはコミットしないでください
- UI 文言・README は利用者向け（です・ます）でお願いします

## プルリクエスト

小さな差分を歓迎します。事前連絡は不要です。

## 配布について

- **git push** はソースを GitHub に送ることです。exe は自動では更新されません
- **GitHub Releases** に zip を置くと、利用者がダウンロードできます
- このツールに Web へのデプロイはありません
- 利用向け zip を作るときは `scripts\publish.ps1` を使います。ZIP の起動は `PadPilot.exe` です
