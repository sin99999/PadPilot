<div id="top"></div>

<h1>PadPilot</h1>

<p align="center"><strong>XInput 対応コントローラーの入力を、キーボードとマウスに割り当てる Windows 向けツールです（Microsoft / Xbox 非公式）</strong></p>

<p align="center">
  <a href="https://github.com/sin99999/PadPilot/actions/workflows/ci.yml"><img src="https://github.com/sin99999/PadPilot/actions/workflows/ci.yml/badge.svg" alt="CI"></a>
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-blue.svg" alt="License"></a>
  <a href="https://github.com/sin99999/PadPilot/releases"><img src="https://img.shields.io/github/v/release/sin99999/PadPilot?label=release" alt="Release"></a>
</p>

<p align="center">
  <a href="https://github.com/sin99999/PadPilot/releases">ダウンロード（Releases）</a> ·
  <a href="docs/Troubleshooting.md">トラブルシューティング</a> ·
  <a href="CONTRIBUTING.md">Contributing</a>
</p>

## 使用技術一覧

<p>
  <img src="https://img.shields.io/badge/-C%23-239120.svg?logo=csharp&style=for-the-badge&logoColor=white" alt="C#">
  <img src="https://img.shields.io/badge/-.NET_10-512BD4.svg?logo=dotnet&style=for-the-badge" alt=".NET 10">
  <img src="https://img.shields.io/badge/-WPF-0078D4.svg?logo=windows&style=for-the-badge" alt="WPF">
</p>

## 目次

1. [PadPilot とは](#padpilot-とは)
2. [動作条件](#動作条件)
3. [フォルダ構成（配布 ZIP）](#フォルダ構成配布-zip)
4. [起動と終了](#起動と終了)
5. [機能](#機能)
6. [データの保存場所](#データの保存場所)
7. [制限事項](#制限事項)
8. [困ったとき](#困ったとき)
9. [免責・商標](#免責商標)
10. [ライセンス](#ライセンス)
11. [ソースから動かす](#ソースから動かす)
12. [English](#english)

## PadPilot とは

手元のゲームパッドを読んで、Windows にキーとマウス操作を送る小さなツールです。仮想コントローラー（ViGEm など）は使いません。

ソースの改変・fork は [LICENSE](LICENSE)（MIT）の範囲で自由です。著作権は PadPilot Project に帰属します。

<p align="right">(<a href="#top">トップへ</a>)</p>

## 動作条件

| 項目 | 要件 |
|------|------|
| OS | Windows 10 以降 |
| ランタイム | [.NET 10 Desktop Runtime（x64）](https://dotnet.microsoft.com/download/dotnet/10.0)（未導入の場合は 1 回インストール） |
| コントローラー | XInput 対応の 1 台目（Microsoft Xbox コントローラーなど） |
| ネットワーク | 不要です。割り当て内容をネットに送りません |

<p align="right">(<a href="#top">トップへ</a>)</p>

## フォルダ構成（配布 ZIP）

GitHub Releases の Assets から **`PadPilot-{バージョン}.zip`**（例: `PadPilot-0.1.0.zip`）をダウンロードして展開します。

| パス | 内容 |
|------|------|
| `PadPilot.exe` | アプリ本体。これをダブルクリックして起動します |
| `はじめにお読みください.txt` | 短い案内 |
| `LICENSE` | MIT ライセンス |
| `THIRD-PARTY-NOTICES.txt` | 利用している第三者ソフトウェア |
| `困ったとき.md` | 起動や送信で困ったとき |

起動用の `起動.bat` は ZIP に含みません。`起動.bat` はソースから開発するとき用です。

<p align="right">(<a href="#top">トップへ</a>)</p>

## 起動と終了

1. ZIP を任意のフォルダに展開します。
2. `PadPilot.exe` をダブルクリックします。
3. 割り当て欄をクリックし、キーを押すか、特殊な割り当てを選びます。空にするときは右クリックです。中央の丸は、機種によってはホームボタンに相当します。
4. 「始動」で送信を開始します。「停止」で終了します。窓を閉じても送信は止まります。
5. 画面下の言語から English を選べます。選んだ言語は次回も使われます。

配布 ZIP は未設定です。割り当ては使い始めてから `%AppData%\PadPilot\` に保存されます。

<p align="right">(<a href="#top">トップへ</a>)</p>

## 機能

- ボタン、スティック、十字キー、トリガーごとにキーを割り当てます
- マウスボタン、ホイール、カーソル（アナログ）の特殊割り当てに対応します
- 同時押し（例: Alt+Tab）を割り当てられます
- 割り当ては次回起動時に復元されます
- 日本語と English の画面を切り替えられます

<p align="right">(<a href="#top">トップへ</a>)</p>

## データの保存場所

| 内容 | 場所 |
|------|------|
| 割り当て | `%AppData%\PadPilot\mapping.json` |
| 言語 | `%AppData%\PadPilot\settings.json` |

エクスプローラーのアドレス欄に `%AppData%\PadPilot` と入れると開けます。ZIP の中には入れません。

<p align="right">(<a href="#top">トップへ</a>)</p>

## 制限事項

- XInput 非対応のコントローラーは使えません
- 接続されている 1 台目だけを対象にします
- 同時に 2 つは起動できません（2 回目は案内して終了します。既存の窓は前面に出ません）
- 割り当て欄のキー名は英語表記です（Space、Ctrl など）
- 管理者権限で動いているアプリには、キーが届かないことがあります
- 強制終了すると、キーが押されたままになることがあります。「停止」するか、窓を普通に閉じてください
- コード署名はしていません。exe を配ると SmartScreen の警告が出ることがあります

<p align="right">(<a href="#top">トップへ</a>)</p>

## 困ったとき

[docs/Troubleshooting.md](docs/Troubleshooting.md) を見てください。

<p align="right">(<a href="#top">トップへ</a>)</p>

## 免責・商標

PadPilot は趣味の非公式ツールです。保証はありません。ご自身の責任で使ってください。

キーボードとマウス操作を Windows に送ります。オンラインゲームやチート対策のあるソフトでは、利用規約に反したり、利用を止められたりすることがあります。

Microsoft、Xbox、Steam、その他の商標は各権利者に帰属します。本ツールは Microsoft、Xbox、Valve の公式製品ではなく、提携・承認もありません。

<p align="right">(<a href="#top">トップへ</a>)</p>

## ライセンス

[MIT License](LICENSE) です。著作権は PadPilot Project に帰属します。利用している第三者ソフトウェアは [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt) を見てください。

開発への参加は [CONTRIBUTING.md](CONTRIBUTING.md) を見てください。変更履歴は [CHANGELOG.md](CHANGELOG.md) です。

<p align="right">(<a href="#top">トップへ</a>)</p>

## ソースから動かす

[.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) が必要です。こちらは開発者向けです。利用者は Releases の ZIP から `PadPilot.exe` を起動してください。

```powershell
dotnet build PadPilot.slnx -c Debug
.\起動.bat
```

テスト:

```powershell
dotnet test PadPilot.Tests\PadPilot.Tests.csproj -c Debug
```

配布 ZIP を出すとき:

```powershell
.\scripts\publish.ps1
```

出力は `dist\PadPilot\` と `dist\PadPilot-{バージョン}.zip` です。

<p align="right">(<a href="#top">トップへ</a>)</p>

---

## English

PadPilot maps an XInput gamepad to keyboard keys and mouse actions on Windows. It is unofficial software and is not affiliated with Microsoft or Xbox.

It does not create a virtual controller. It reads your physical pad and sends keys and mouse input.

### Quick start (release ZIP)

1. Download `PadPilot-{version}.zip` from [Releases](https://github.com/sin99999/PadPilot/releases).
2. Extract it, then double-click `PadPilot.exe`.
3. Click a field, then press a key or choose a special assignment. Right-click to clear.
4. Click **Start** to send input. Click **Stop** (or close the window) to end.

The ZIP is unset. Mappings are stored later under `%AppData%\PadPilot\`. See [SECURITY.md](SECURITY.md) before using it with online games.
