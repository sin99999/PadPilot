# PadPilot

XInput 対応コントローラーの入力を、キーボードとマウスに割り当てる Windows 向けの小さなツールです。Microsoft / Xbox の非公式ソフトウェアです。

仮想コントローラー（ViGEm など）は使いません。手元のパッドを読んで、Windows にキーとマウスを送ります。

## 目次

1. [機能](#機能)
2. [使い方](#使い方)
3. [ソースから動かす](#ソースから動かす)
4. [動作条件](#動作条件)
5. [データの保存場所](#データの保存場所)
6. [制限事項](#制限事項)
7. [困ったとき](#困ったとき)
8. [免責・商標](#免責商標)
9. [ライセンス](#ライセンス)
10. [English](#english)

## 機能

- ボタン、スティック、十字キー、トリガーごとにキーを割り当てます
- マウスボタン、ホイール、カーソル（アナログ）の特殊割り当てに対応します
- 同時押し（例: Alt+Tab）を割り当てられます
- 割り当ては次回起動時に復元されます
- 日本語と English の画面を切り替えられます

## 使い方

1. [ソースから動かす](#ソースから動かす) のあと、`起動.bat` を実行します。
2. 割り当て欄をクリックし、キーを押すか、特殊な割り当てを選びます。空にするときは右クリックです。中央の丸は、機種によってはホームボタンに相当します。
3. 「始動」で送信を開始します。「停止」で終了します。窓を閉じても送信は止まります。
4. 画面下の言語から English を選べます。選んだ言語は次回も使われます。

XInput に対応したコントローラー（Microsoft Xbox コントローラーなど）の、1 台目だけを使います。

## ソースから動かす

[.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) が必要です。

```powershell
dotnet build PadPilot.slnx -c Debug
.\起動.bat
```

テスト:

```powershell
dotnet test PadPilot.Tests\PadPilot.Tests.csproj -c Debug
```

利用者向けフォルダ（exe 一式）を出すとき:

```powershell
.\scripts\publish.ps1
```

出力は `dist\PadPilot` です。こちらも [.NET 10 Desktop Runtime（x64）](https://dotnet.microsoft.com/download/dotnet/10.0) が必要です。GitHub Releases からの配布 zip は、まだ用意していません。

## 動作条件

| 項目 | 要件 |
|------|------|
| OS | Windows 10 以降 |
| ランタイム | [.NET 10 Desktop Runtime（x64）](https://dotnet.microsoft.com/download/dotnet/10.0) |
| コントローラー | XInput 対応の 1 台目 |
| ネットワーク | 不要です。割り当て内容をネットに送りません |

## データの保存場所

| 内容 | 場所 |
|------|------|
| 割り当て | `%AppData%\PadPilot\mapping.json` |
| 言語 | `%AppData%\PadPilot\settings.json` |

エクスプローラーのアドレス欄に `%AppData%\PadPilot` と入れると開けます。

## 制限事項

- XInput 非対応のコントローラーは使えません
- 接続されている 1 台目だけを対象にします
- 同時に 2 つは起動できません（2 回目は案内して終了します。既存の窓は前面に出ません）
- 割り当て欄のキー名は英語表記です（Space、Ctrl など）
- 管理者権限で動いているアプリには、キーが届かないことがあります
- 強制終了すると、キーが押されたままになることがあります。「停止」するか、窓を普通に閉じてください
- コード署名はしていません。exe を配ると SmartScreen の警告が出ることがあります

## 困ったとき

[docs/Troubleshooting.md](docs/Troubleshooting.md) を見てください。

## 免責・商標

PadPilot は趣味の非公式ツールです。保証はありません。ご自身の責任で使ってください。

キーボードとマウス操作を Windows に送ります。オンラインゲームやチート対策のあるソフトでは、利用規約に反したり、利用を止められたりすることがあります。

Microsoft、Xbox、Steam、その他の商標は各権利者に帰属します。本ツールは Microsoft、Xbox、Valve の公式製品ではなく、提携・承認もありません。

## ライセンス

[MIT License](LICENSE) です。著作権は PadPilot Project に帰属します。利用している第三者ソフトウェアは [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt) を見てください。

開発への参加は [CONTRIBUTING.md](CONTRIBUTING.md) を見てください。

---

## English

PadPilot maps an XInput gamepad to keyboard keys and mouse actions on Windows. It is unofficial software and is not affiliated with Microsoft or Xbox.

It does not create a virtual controller. It reads your physical pad and sends keys and mouse input.

### Quick start

```powershell
dotnet build PadPilot.slnx -c Debug
.\起動.bat
```

1. Click a field, then press a key or choose a special assignment. Right-click to clear.
2. Click **Start** to send input. Click **Stop** (or close the window) to end.
3. Choose **English** at the bottom to switch the UI language.

Uses the first XInput-compatible controller only. Mappings are stored under `%AppData%\PadPilot\`. See [SECURITY.md](SECURITY.md) before using it with online games.
