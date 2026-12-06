# SC2 Optimizer

A tiny, lightweight Windows 11 utility that detects StarCraft II, reads the
real processor topology with native Windows APIs, and applies reversible CPU
scheduling optimizations to improve frame-time consistency in large battles.

The interface is deliberately minimal, modelled on Better Redragon King
Pro 4K: a tray icon with a small flyout, and a main window with a sidebar
and exactly three pages (Overview, Benchmark, Settings). No extra pages,
no extra options. A selector dropdown and a small technical display are
all the interface there is.

- **Stack:** C# / .NET Framework 4.8, WPF with Windows 11 styling, P/Invoke only.
  No Electron, no Chromium, no third-party native wrappers. The exe is
  90 KB: .NET Framework 4.8 ships with Windows 10/11, so no runtime is
  bundled and none needs to be installed. The old .NET 10 self-contained
  165 MB build is gone.
- **Idle cost:** a 2-second process check timer; virtually no CPU or memory
  while waiting for the game.
- **Safety first:** only the StarCraft II process is ever modified, every
  change is restored when the game exits, and no system-wide setting,
  service, power plan, or security feature is touched. The one registry
  write the app ever makes is the per-user Run key, and only when the
  user turns on "Start with Windows" in Settings; turning it off removes
  the value.

## What it does

1. On startup it detects the CPU with `GetSystemCpuSetInformation`
   (fallback: `GetLogicalProcessorInformationEx`, then
   `Environment.ProcessorCount`). P-cores are the cores carrying the
   highest `EfficiencyClass` present on the machine; E-cores the lowest.
   No CPU model or core count is hardcoded anywhere.
2. It watches for `SC2_x64.exe` (validating the executable path so
   Battle.net and lookalike processes are ignored), including a game that
   is already running when the optimizer starts.
3. When the game is detected it applies the selected profile:
   - **Automatic (recommended):** on a hybrid CPU with at least 4 P-core
     logical processors, the process default CPU sets are restricted to
     P-cores via `SetProcessDefaultCpuSets` (affinity-mask fallback); on a
     homogeneous CPU, or a hybrid CPU with too few P-cores, Windows 11
     scheduling is left alone and the UI says so.
   - **Performance cores prioritized:** always P-core CPU sets when a
     hybrid CPU is detected.
   - **Windows default scheduling:** no CPU set or affinity change.
4. Process priority defaults to **Above Normal**. **High** is opt-in.
   **Real-time is never used.**
5. The busiest thread at apply time (by total processor time, usually the
   simulation thread) gets a P-core CPU set preference via
   `SetThreadSelectedCpuSets`. No thread is pinned to a single core.
6. When the game exits or crashes, the original priority, affinity, and
   CPU sets are restored. The optimizer then waits for the next session or
   closes itself, per the "After StarCraft II closes" setting.

## Reference topology (example, not a hardcoded value)

On an Intel Core i5-13400F the detector is expected to report:

```
CPU: Intel Core i5-13400F
Topology: 6P + 4E / 16 Threads
```

That string is computed from the live `EfficiencyClass` data on whatever
machine runs the app. Any other Intel or AMD CPU produces its own values.

## Build (Windows 11)

Requirements: .NET SDK (any recent version; it builds the `net48` target
with reference assemblies from NuGet). No runtime install is needed on
the target machine: .NET Framework 4.8 ships with Windows 10/11.

```powershell
.\build.ps1
```

Or manually:

```powershell
dotnet run --project tests\TopologyTests\TopologyTests.csproj -c Release
dotnet build src\SC2Optimizer\SC2Optimizer.csproj -c Release
```

The executable is `src\SC2Optimizer\bin\Release\net48\SC2Optimizer.exe`
(90 KB). Copy it anywhere and run it; no installer is required.
Settings are stored in `%LocalAppData%\SC2Optimizer\settings.txt`
(one key=value line per setting; an old `settings.json` from the .NET 10
build is ignored and defaults are used), logs in
`%LocalAppData%\SC2Optimizer\logs\optimizer.log`.

## Usage

1. Launch `SC2Optimizer.exe`. It lives in the tray: green when optimized,
   grey when waiting, amber when an optimization failed. Single-click the
   tray icon for a small flyout (status, topology, priority, last seen,
   Open / Refresh / Quit); double-click to open the main window.
   Closing the main window hides it to the tray and keeps it running.
   Quit from the tray or the flyout restores any applied optimization
   first, then exits.
2. The Overview page shows one small technical display: CPU model,
   topology, status, process PID, active profile, and priority, plus a
   ring showing the P-core logical share (for example 12 of 16 logical
   processors on an i5-13400F is 75%) and four tiles: P-cores, E-cores,
   Threads, Priority. One green button, "Optimize now", applies the
   selected profile when the game is running.
3. Launch StarCraft II normally through Battle.net. With automatic
   optimization on, the status changes to "Optimizations applied" and
   the display shows the exact profile, CPU sets, and priority applied.
4. Play. When the game closes, settings are restored automatically.

Command-line switches: `--tray` starts hidden in the tray,
`--portable` skips the Start with Windows registry behaviour.

If priority changes are denied (access denied in the log), run
`SC2Optimizer.exe` as administrator. CPU set changes usually do not
require elevation for a process you own.

## Settings (all of them)

Settings has exactly six items, and nothing else:

- Automatic optimization (on by default)
- CPU scheduling: Automatic / Performance cores prioritized / Windows default
- Process priority: Windows default / Above Normal / High (advanced)
- After StarCraft II closes: Keep open / Automatically close
- Start with Windows (off by default)
- Appearance: System (follow Windows) / Light / Dark

Plus Restore defaults and an Open log folder link. Settings are saved
automatically. Light and dark follow the same layout, with a green
accent in both themes.

## No in-game overlay

This app has **no in-game overlay**. It does not hook, inject into, or
draw over StarCraft II, and it contains no overlay, hook, injection, or
DLL code of any kind. The only overlay involved is StarCraft II's own
(Ctrl+Alt+F): the benchmark FPS values are read from that overlay by the
user and typed into the app by hand. See the benchmark section below.

## A/B benchmark

The benchmark compares Windows default scheduling against the optimized
configuration using real measurements, and it never claims an improvement
it did not measure.

1. Start StarCraft II and open StarCraft II's own in-game FPS overlay with **Ctrl+Alt+F**. This app has no overlay of its own; the values below come from that overlay, typed in by you.
2. In the optimizer, click **Start A/B benchmark**. Leg 1 runs with
   Windows default scheduling. Play the same heavy scene for both legs
   (for example, the same large co-op battle or replay segment) for at
   least 60 seconds per leg.
3. Click **Stop leg**, note the average FPS and 1% low FPS from the
   overlay, type them into the avg FPS / 1% low FPS fields.
4. Click **Start optimized leg**, play the same scene, stop the leg, and
   enter the FPS values again.
5. The app shows both legs side by side and states the verdict. If the
   optimized leg is slower, it says so and recommends Windows default
   scheduling for that scene.

Samples (process CPU %, system CPU %, working set, every 500 ms) are
written to CSV in `%LocalAppData%\SC2Optimizer\diagnostics\`.

### Known limitation: FPS is entered manually

StarCraft II exposes no public API for frame times, and the optimizer
does not hook, inject into, or read the game's memory, and it draws
nothing over the game. FPS therefore cannot be captured automatically.
Any tool that reports "measured FPS" for StarCraft II without an
overlay, capture integration, or manual entry is inventing the number.
The CPU samples are automatic and real; the FPS comparison is only as
good as the values entered from StarCraft II's own overlay, using the
same scene for both legs.

## Safety limits

- Never modifies system-wide CPU configuration, power plans, services,
  or Windows Defender. The only registry write is the per-user Run key
  for "Start with Windows", only when the user enables it.
- Never disables SMT / Hyper-Threading, never touches BIOS settings.
- Never uses `REALTIME_PRIORITY_CLASS`, never installs a kernel driver.
- Never terminates unrelated processes.
- Never forces an affinity configuration without topology validation.
- All process changes are restored on game exit and on optimizer exit.

## Troubleshooting

| Symptom | Cause / fix |
|---|---|
| Status stays "Waiting for StarCraft II" | The game must be the 64-bit `SC2_x64.exe`. Check the log for detection lines. |
| "Optimization failed" / access denied | Run `SC2Optimizer.exe` as administrator and try again. |
| Topology shows the fallback line | `GetSystemCpuSetInformation` is unavailable (older Windows). The app still works; it uses `Environment.ProcessorCount` and leaves scheduling at Windows default. |
| Benchmark says "No FPS values were entered" | Enter avg FPS and 1% low FPS from the Ctrl+Alt+F overlay before stopping each leg. |

## Project layout

```
SC2Optimizer.sln
src/SC2Optimizer/
  App.xaml / App.xaml.cs            Startup, System/Light/Dark theme, --tray/--portable
  MainWindow.xaml / MainWindow.xaml.cs   Sidebar UI (Overview/Benchmark/Settings), state machine, A/B benchmark flow
  Views/TrayFlyout.xaml(.cs)        Tray flyout: status, three stats, Open/Refresh/Quit
  Core/TrayIconManager.cs           NotifyIcon, drawn status icon, tray menu
  Core/StartupManager.cs            Start with Windows (per-user Run key)
  Core/AppStatus.cs                 Shared status enum
  Native/NativeMethods.cs           All P/Invoke, no Vanara dependency
  Topology/CpuTopologyClassifier.cs Pure classifier (shared with tests)
  Topology/CpuTopology.cs           Topology model
  Topology/CpuTopologyDetector.cs   GetSystemCpuSetInformation + fallbacks
  Detection/Sc2Detector.cs          SC2_x64.exe detection, path validation
  Optimization/OptimizerEngine.cs   CPU sets, affinity, priority, restore
  Diagnostics/BenchmarkRunner.cs    500 ms CPU sampling, CSV, A/B legs
  Diagnostics/DiagnosticsLogger.cs  Log file
  Settings/AppSettings.cs           Settings model (six settings)
  Settings/SettingsStore.cs         Key=value persistence (settings.txt)
tests/TopologyTests/                Linux-runnable classifier tests
build.ps1 / build.sh                Build scripts (net48 Release, no publish)
```
