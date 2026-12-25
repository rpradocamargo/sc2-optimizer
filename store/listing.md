# Microsoft Store listing (paste into Partner Center)

English master copy. Every language the package declares needs its own listing: the translated text is in `store/listings.py`, the screenshots in `store/screenshots/<language>/`.

**Name:** SC2 Optimizer
**Category:** Utilities & tools (subcategory: none)
**Pricing:** Free
**Privacy policy URL:** https://github.com/rpradocamargo/sc2-optimizer/blob/main/PRIVACY.md
**Website:** https://github.com/rpradocamargo/sc2-optimizer
**Support contact:** https://github.com/rpradocamargo/sc2-optimizer/issues

## Short description
Keeps StarCraft II on your performance cores, away from the E-cores. One switch.

## Description
Intel 12th-gen and newer processors mix fast performance cores (P-cores) with smaller efficiency cores (E-cores). StarCraft II depends heavily on one or two threads, and when Windows schedules them on an E-core, big fights can stutter.

SC2 Optimizer waits for StarCraft II to start and keeps it on your P-cores. It reads your processor's real core layout from Windows, so it works on any hybrid Intel CPU without setup.

- One switch: on, and every match starts on the P-cores. Off, and the game gets its original setting back immediately.
- Optionally starts with Windows, quietly in the tray, so it's ready before you launch the game.
- Choose whether the app stays ready in the tray after the game closes, or closes with it.
- In 10 languages, following your Windows language. Light and dark themes.
- No injection, no overlay, nothing touches the game's files or memory. It changes the same setting as Task Manager's "Set affinity".
- No network access, no telemetry, no accounts. Free and open source (MIT).

On processors without E-cores (most AMD Ryzen and older Intel), Windows already uses the best cores, and the app tells you so.

StarCraft is a trademark of Blizzard Entertainment, Inc. This app is not affiliated with or endorsed by Blizzard.

## Features (one per line)
Moves StarCraft II to the P-cores automatically
Detects your CPU's P-cores and E-cores from Windows
Fully reversible with one switch
Optional start with Windows, quietly in the tray
10 languages, light and dark themes
No network access, no telemetry

## Search terms
StarCraft II, SC2, P-cores, CPU affinity, gaming performance, hybrid CPU, E-cores

## Screenshots
store/screenshots/<language>/*.png (1920x1080)

## Store logo
store/StoreIcon-300.png

## What's new in this version
A simpler window: the status and its switch side by side, fewer words, and details in tooltips. Closing the app with the game is now a single switch.

## Restricted capability justification (runFullTrust)
SC2 Optimizer is a desktop (WPF) app. It needs full trust to find the StarCraft II process and set its processor affinity with the standard Windows process API, the same setting Task Manager's "Set affinity" changes.
