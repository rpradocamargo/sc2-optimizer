<p align="center"><img src="logo.png" width="96" alt=""></p>

<h1 align="center">SC2 Optimizer</h1>

<p align="center">StarCraft II を P コアで動かし続けます。スイッチひとつ、覚えることはほかにありません。</p>

<p align="center"><a href="../README.md">English</a> · <a href="README.es.md">Español</a> · <a href="README.pt-BR.md">Português (Brasil)</a> · <a href="README.de.md">Deutsch</a> · <a href="README.fr.md">Français</a> · <a href="README.it.md">Italiano</a> · <a href="README.ru.md">Русский</a> · <b>日本語</b> · <a href="README.ko.md">한국어</a> · <a href="README.zh-Hans.md">简体中文</a></p>

<p align="center">
  <img src="screenshots/ja/2-optimized-dark.png" width="420" alt="StarCraft II を P コアで実行中の SC2 Optimizer（ダークテーマ）">
  <img src="screenshots/ja/3-optimized-light.png" width="420" alt="同じ画面のライトテーマ">
</p>

<p align="center">
  <a href="https://apps.microsoft.com/detail/9PCBL6F3K6W6?mode=direct"><img src="https://get.microsoft.com/images/ja%20dark.svg" width="200" alt="Microsoft から入手"></a>
</p>

## 何をするアプリか

第 12 世代以降の Intel CPU は、高速な **P コア** と小さな **E コア** を組み合わせています。StarCraft II は 1～2 本のスレッドに大きく依存しており、Windows がそれを E コアに割り当てると、大規模な戦闘でカクつきます。

SC2 Optimizer は `SC2_x64.exe` の起動を待ち、ゲームを P コアに固定します。多くの人が毎試合の前に手で実行している、次のコマンドと同じことです。

```powershell
(Get-Process SC2_x64).ProcessorAffinity = 0x0FFF   # i5-13400F: P コアは論理プロセッサ 0-11
```

違いは、アプリが **あなたの** CPU の P コアを Windows から直接調べ（`GetSystemCpuSetInformation`）、ゲームを起動するたびに適用し、オフにすると元の割り当てに戻すことです。

E コアのない CPU（ほとんどの AMD Ryzen や古い Intel）では移すものがないので、アプリはそのことをそのまま伝えます。

## インターフェイスのすべて

| 設定 | 内容 |
|---|---|
| **最適化** オン / オフ | オン: StarCraft II は起動した瞬間に P コアへ移ります。オフ: ゲームはすぐに元の割り当てに戻ります。 |
| **Windows と同時に起動** | サインイン時にトレイで静かに起動し、ゲームを開く前から準備しておきます。既定はオフです。 |
| **StarCraft II の終了時に閉じる** | オン: ゲームと一緒にアプリも終了します。オフ: トレイで次の試合を待ちます。既定はオフです。 |
| **自動的に更新**（GitHub 版） | 新しいバージョンを GitHub からインストールし、ウィンドウが閉じていてゲームが実行中でないときだけ再起動します。既定はオンです。Store 版は Store が更新します。 |
| **言語**（上部バー） | English、Español、Português (Brasil)、Deutsch、Français、Italiano、Русский、日本語、한국어、简体中文。選ぶまでは Windows の言語に従います。 |
| **テーマ**（上部バー） | 月はダーク、太陽はライト。触らなければ Windows の設定に従います。 |
| **寄付**（上部バー） | プロジェクトを応援したい場合は PayPal が開きます。 |

ウィンドウを閉じても、アプリはトレイで監視を続けます。終了するにはトレイアイコンを右クリックしてください。

## インストール

- **Microsoft Store（おすすめ）**: [Microsoft から入手](https://apps.microsoft.com/detail/9PCBL6F3K6W6?mode=direct)。Store 版は Microsoft の署名付きなので SmartScreen の警告が出ず、自動で更新されます。
- **GitHub**: [Releases](https://github.com/rpradocamargo/sc2-optimizer/releases) から `SC2Optimizer.exe` をダウンロードして実行します。インストーラーも追加のランタイムも不要です（.NET Framework 4.8 は Windows 10 と 11 に含まれています）。隣の `.sha256` ファイルでダウンロードを確認できます。

> **Windows SmartScreen の警告について。** GitHub 版はまだコード署名されていないため、初回起動時に *「Windows によって PC が保護されました」* と表示されることがあります。**詳細情報** をクリックし、**実行** を選んでください。署名のない新しいアプリでは必ず起こることで、ダウンロードごとに 1 回だけです。Microsoft Store 版は Microsoft が署名しているので、この警告は出ません。

StarCraft II が管理者として実行されている場合、Windows は通常のアプリからの操作を許可しません。アプリがそれを知らせ、管理者として再起動するよう提案します。

## 絶対にしないこと

インジェクション、フック、オーバーレイは一切なく、ゲームのメモリやファイルにも触れません。変更するのは 1 つのプロセスの標準的な Windows プロパティ（`ProcessorAffinity`）だけで、タスク マネージャーの *関係の設定* と同じものです。サービスや電源プランの変更もありません。ネットワーク通信は GitHub 版の更新確認だけで、オフにできます。Windows に追加するのはスタートアップの登録だけで、それも *Windows と同時に起動* をオンにしたときだけです。

設定は `%APPDATA%\SC2Optimizer\settings.ini` に保存されます。

## 応援する

SC2 Optimizer は無料で、広告もトラッキングもありません。ゲームが快適になったら、
[**PayPal で寄付**](https://www.paypal.com/donate/?hosted_button_id=7V8NP5HAPYMB6) していただけるとうれしいです。*寄付* ボタンはアプリの上部とトレイメニューにもあります。

## ライセンス

MIT。StarCraft は Blizzard Entertainment, Inc. の商標です。このプロジェクトは Blizzard と提携しておらず、Blizzard の承認も受けていません。
