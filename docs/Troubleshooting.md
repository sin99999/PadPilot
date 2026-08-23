# 困ったとき

## 配布 ZIP の起動

`PadPilot.exe` をダブルクリックします。起動用の bat はありません。

exe を押しても窓が出ないときは、[.NET 10 Desktop Runtime（x64）](https://dotnet.microsoft.com/download/dotnet/10.0) が入っているか確認してください。SmartScreen の警告が出ることがあります。

## ソースから動かすとき、窓が出ない

```powershell
dotnet run --project PadPilot.csproj -c Debug
```

[.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) が入っているか確認してください。

## 「PadPilot はすでに起動しています」と出る

二重起動はできません。すでに開いている窓を使ってください。タスクバーに隠れていることがあります。

## コントローラーが反応しない

- XInput 対応のコントローラーですか（Xbox コントローラーなど）
- 2 台目以降は使いません。1 台目だけです
- Steam 経由で XInput として認識されている場合は使えることがあります
- 画面右下の状態が「コントローラーがつながっていません」になっていないか見てください（始動中）

## キーが届かない

- 「始動」を押していますか
- 管理者権限で動いているゲームやツールには届かないことがあります
- オンラインゲームやチート対策のあるソフトでは、送れない／規約違反になることがあります

## キーが押されたままになる

「停止」を押すか、PadPilot の窓を普通に閉じてください。タスクマネージャーで強制終了すると、解放されないことがあります。

## 割り当てが消えた

保存先は `%AppData%\PadPilot\mapping.json` です。エクスプローラーのアドレス欄に `%AppData%\PadPilot` と入れると開けます。
