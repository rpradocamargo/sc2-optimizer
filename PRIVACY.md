# Privacy

SC2 Optimizer does not collect, store or send any personal data.

- It has no network code: no telemetry, no analytics, no update check, no accounts.
- It reads the list of running processes only to find StarCraft II (`SC2_x64.exe`), and reads the CPU name and core layout from Windows.
- Its only file is `%APPDATA%\SC2Optimizer\settings.ini`, which holds your choices (on/off, what to do when the game closes, theme, language).
- If you turn on *Start with Windows*, the app adds itself to Windows' startup apps (the Store version through its package startup task, the GitHub version through the `HKCU\...\Run` registry entry). Turning it off removes it.
- The GitHub link and the Donate button open a web page in your browser only when you click them. Those sites have their own privacy policies.

Questions: open an issue at https://github.com/rpradocamargo/sc2-optimizer/issues
