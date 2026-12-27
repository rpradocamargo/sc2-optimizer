# Privacy

SC2 Optimizer does not collect, store or send any personal data.

- No telemetry, no analytics, no accounts.
- The Microsoft Store version makes no network connections. The Store updates it.
- The GitHub version connects to github.com when it starts and every 6 hours to look for a new version, and downloads it if there is one. GitHub sees your IP address, as with any download, and the app sends nothing about you or your PC. Turn off *Update automatically* and it makes no connections.
- It reads the list of running processes only to find StarCraft II (`SC2_x64.exe`), and reads the CPU name and core layout from Windows.
- Its only file is `%APPDATA%\SC2Optimizer\settings.ini`, which holds your choices (on/off, what to do when the game closes, automatic updates, theme, language).
- If you turn on *Start with Windows*, the app adds itself to Windows' startup apps (the Store version through its package startup task, the GitHub version through the `HKCU\...\Run` registry entry). Turning it off removes it.
- The GitHub link and the Donate button open a web page in your browser only when you click them. Those sites have their own privacy policies.

Questions: open an issue at https://github.com/rpradocamargo/sc2-optimizer/issues
