<p align="center"><img src="docs/logo.png" width="96" alt=""></p>

<h1 align="center">SC2 Optimizer</h1>

<p align="center">Keeps StarCraft II on your performance cores. One switch, nothing else to learn.</p>

<p align="center">
  <img src="docs/screenshots/2-optimized-dark.png" width="420" alt="SC2 Optimizer with StarCraft II on the P-cores, dark theme">
  <img src="docs/screenshots/3-optimized-light.png" width="420" alt="The same screen in the light theme">
</p>

<p align="center">
  <a href="https://apps.microsoft.com/detail/9PCBL6F3K6W6?mode=direct"><img src="https://get.microsoft.com/images/en-us%20dark.svg" width="200" alt="Get it from Microsoft"></a>
</p>

## What it does

Intel 12th-gen and newer CPUs mix fast **P-cores** with smaller **E-cores**. StarCraft II leans hard on one or two threads, and when Windows parks those threads on an E-core, big fights stutter.

SC2 Optimizer waits for `SC2_x64.exe`, then keeps it on the P-cores. It's the same thing as this one-liner people run by hand before every match:

```powershell
(Get-Process SC2_x64).ProcessorAffinity = 0x0FFF   # i5-13400F: P-cores are logical processors 0-11
```

The difference is that the app works out the P-cores for **your** CPU from Windows itself (`GetSystemCpuSetInformation`), does it every time the game starts, and puts the game's original affinity back when you switch it off.

On a CPU without E-cores (most AMD Ryzen, older Intel) there is nothing to move, and the app says so instead of pretending.

## The whole interface

| Choice | What it does |
|---|---|
| **Optimizer** on / off | On: StarCraft II goes to the P-cores the moment it starts. Off: the game gets its original affinity back right away. |
| **When the game closes** | *Keep open*: stay in the tray, ready for the next match. *Close app*: say goodbye and exit when StarCraft II does. |
| **Theme** | System, Light or Dark. |

Closing the window keeps the app watching from the tray. Right-click the tray icon to quit.

## Install

- **Microsoft Store (recommended)**: [Get it from Microsoft](https://apps.microsoft.com/detail/9PCBL6F3K6W6?mode=direct). The Store version is signed by Microsoft, so SmartScreen doesn't warn about it, and it updates on its own.
- **GitHub**: download `SC2Optimizer.exe` from [Releases](../../releases) and run it. No installer, no runtime to install (.NET Framework 4.8 ships with Windows 10 and 11). Check the download against the `.sha256` file next to it.

> **Windows SmartScreen warning.** The GitHub download isn't code-signed yet, so the first time you run it Windows may show *"Windows protected your PC"*. Click **More info**, then **Run anyway**. This happens with any new unsigned app and only once per download. The Microsoft Store version is signed by Microsoft and doesn't show the warning.

If StarCraft II runs as administrator, Windows won't let a normal app touch it. The app will tell you and offer to restart itself as administrator.

## What it never does

No injection, no hooks, no overlay, nothing that touches the game's memory or files. It sets one standard Windows process property (`ProcessorAffinity`) on one process, the same one Task Manager's *Set affinity* changes. No services, no registry tweaks, no power-plan changes, no network access.

Settings live in `%APPDATA%\SC2Optimizer\settings.ini`.

## Build

```powershell
dotnet build src/SC2Optimizer/SC2Optimizer.csproj -c Release -o publish
```

WPF on .NET Framework 4.8, no dependencies. `packaging/build-msix.ps1` packs the Store build; `packaging/make-assets.ps1` redraws the icon and tiles. `SC2Optimizer.exe --shot file.png [light|dark]` renders the window to a PNG (that's how the screenshots are made).

The interface follows the same design language as [Better Redragon King Pro 4K](https://github.com/rpradocamargo/better-redragon-king-pro-4k).

## Support

SC2 Optimizer is free, with no ads and no tracking. If it gave you smoother games, you can
[**donate with PayPal**](https://www.paypal.com/donate/?hosted_button_id=7V8NP5HAPYMB6). The app also has a *Donate* button on its main screen and in the tray menu.

## License

MIT. StarCraft is a trademark of Blizzard Entertainment, Inc. This project is not affiliated with or endorsed by Blizzard.
