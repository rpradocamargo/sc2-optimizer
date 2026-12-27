<p align="center"><img src="logo.png" width="96" alt=""></p>

<h1 align="center">SC2 Optimizer</h1>

<p align="center">让 StarCraft II 始终运行在性能核上。一个开关，没有别的要学。</p>

<p align="center"><a href="../README.md">English</a> · <a href="README.es.md">Español</a> · <a href="README.pt-BR.md">Português (Brasil)</a> · <a href="README.de.md">Deutsch</a> · <a href="README.fr.md">Français</a> · <a href="README.it.md">Italiano</a> · <a href="README.ru.md">Русский</a> · <a href="README.ja.md">日本語</a> · <a href="README.ko.md">한국어</a> · <b>简体中文</b></p>

<p align="center">
  <img src="screenshots/zh-Hans/2-optimized-dark.png" width="420" alt="SC2 Optimizer 让 StarCraft II 运行在性能核上，深色主题">
  <img src="screenshots/zh-Hans/3-optimized-light.png" width="420" alt="浅色主题下的同一界面">
</p>

<p align="center">
  <a href="https://apps.microsoft.com/detail/9PCBL6F3K6W6?mode=direct"><img src="https://get.microsoft.com/images/zh-cn%20dark.svg" width="200" alt="从 Microsoft 获取"></a>
</p>

## 它做什么

第 12 代及更新的 Intel 处理器同时拥有速度快的 **性能核（P 核）** 和较小的 **能效核（E 核）**。StarCraft II 主要依赖一两个线程，当 Windows 把它们放到能效核上时，大型团战就会卡顿。

SC2 Optimizer 会等待 `SC2_x64.exe` 启动，然后把游戏固定在性能核上。这和很多人每局开始前手动执行的这条命令效果一样：

```powershell
(Get-Process SC2_x64).ProcessorAffinity = 0x0FFF   # i5-13400F：性能核是逻辑处理器 0-11
```

不同之处在于，应用会直接从 Windows 获取 **你的** 处理器的性能核（`GetSystemCpuSetInformation`），每次游戏启动时自动执行，关闭时恢复游戏原来的相关性。

在没有能效核的处理器上（大多数 AMD Ryzen 和较旧的 Intel），没有什么需要调整，应用会如实告诉你。

## 全部界面

| 选项 | 作用 |
|---|---|
| **优化** 开 / 关 | 开：StarCraft II 一启动就移到性能核上。关：游戏立即恢复原来的相关性。 |
| **随 Windows 启动** | 登录时在托盘中静默启动，在你打开游戏前就准备好。默认关闭。 |
| **StarCraft II 关闭时一起关闭** | 开：应用随游戏一起退出。关：留在托盘中，等待下一局。默认关闭。 |
| **自动更新**（GitHub 版） | 从 GitHub 安装新版本，仅在窗口已关闭且游戏未运行时重启。默认开启。Store 版由 Store 更新。 |
| **语言**（顶部栏） | English、Español、Português (Brasil)、Deutsch、Français、Italiano、Русский、日本語、한국어 和 简体中文。在你选择之前，跟随 Windows 的语言。 |
| **主题**（顶部栏） | 月亮是深色，太阳是浅色。你没有改动时，跟随 Windows。 |
| **捐赠**（顶部栏） | 如果你想支持这个项目，会打开 PayPal。 |

关闭窗口后，应用会在托盘中继续监视。右键单击托盘图标即可退出。

## 安装

- **Microsoft Store（推荐）**：[从 Microsoft 获取](https://apps.microsoft.com/detail/9PCBL6F3K6W6?mode=direct)。Store 版本由 Microsoft 签名，SmartScreen 不会发出警告，并且会自动更新。
- **GitHub**：从 [Releases](https://github.com/rpradocamargo/sc2-optimizer/releases) 下载 `SC2Optimizer.exe` 并运行。无需安装程序，也无需安装运行库（Windows 10 和 11 自带 .NET Framework 4.8）。可以用旁边的 `.sha256` 文件校验下载。

> **Windows SmartScreen 警告。** GitHub 版本还没有代码签名，所以第一次运行时 Windows 可能会显示 *“Windows 已保护你的电脑”*。点击 **更多信息**，然后点击 **仍要运行**。所有未签名的新应用都会这样，每次下载只会出现一次。Microsoft Store 版本由 Microsoft 签名，不会出现这个警告。

如果 StarCraft II 以管理员身份运行，Windows 不允许普通应用修改它。应用会提示你，并提供以管理员身份重启的选项。

## 它绝不会做的事

没有注入，没有挂钩，没有叠加层，不会触碰游戏的内存或文件。它只在一个进程上设置一项标准的 Windows 进程属性（`ProcessorAffinity`），和任务管理器中的 *设置相关性* 是同一项。没有服务，不改电源计划。唯一的网络访问是 GitHub 版的更新检查，可以关闭。它唯一会添加到 Windows 的是启动项，而且只有在你打开 *随 Windows 启动* 时才会添加。

设置保存在 `%APPDATA%\SC2Optimizer\settings.ini`。

## 支持

SC2 Optimizer 免费、无广告、无跟踪。如果它让你的游戏更流畅，你可以
[**通过 PayPal 捐赠**](https://www.paypal.com/donate/?hosted_button_id=7V8NP5HAPYMB6)。*捐赠* 按钮也在应用顶部和托盘菜单中。

## 许可证

MIT。StarCraft 是 Blizzard Entertainment, Inc. 的商标。本项目与 Blizzard 无关联，也未获得 Blizzard 的认可。
