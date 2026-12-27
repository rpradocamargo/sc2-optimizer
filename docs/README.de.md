<p align="center"><img src="logo.png" width="96" alt=""></p>

<h1 align="center">SC2 Optimizer</h1>

<p align="center">Hält StarCraft II auf deinen Performance-Kernen. Ein Schalter, sonst nichts zu lernen.</p>

<p align="center"><a href="../README.md">English</a> · <a href="README.es.md">Español</a> · <a href="README.pt-BR.md">Português (Brasil)</a> · <b>Deutsch</b> · <a href="README.fr.md">Français</a> · <a href="README.it.md">Italiano</a> · <a href="README.ru.md">Русский</a> · <a href="README.ja.md">日本語</a> · <a href="README.ko.md">한국어</a> · <a href="README.zh-Hans.md">简体中文</a></p>

<p align="center">
  <img src="screenshots/de/2-optimized-dark.png" width="420" alt="SC2 Optimizer mit StarCraft II auf den P-Kernen, dunkles Design">
  <img src="screenshots/de/3-optimized-light.png" width="420" alt="Derselbe Bildschirm im hellen Design">
</p>

<p align="center">
  <a href="https://apps.microsoft.com/detail/9PCBL6F3K6W6?mode=direct"><img src="https://get.microsoft.com/images/de%20dark.svg" width="200" alt="Bei Microsoft herunterladen"></a>
</p>

## Was es macht

Intel-CPUs ab der 12. Generation kombinieren schnelle **P-Kerne** mit kleineren **E-Kernen**. StarCraft II hängt stark an ein oder zwei Threads, und wenn Windows diese auf einen E-Kern legt, ruckeln große Gefechte.

SC2 Optimizer wartet auf `SC2_x64.exe` und hält das Spiel auf den P-Kernen. Das ist dasselbe wie dieser Einzeiler, den viele vor jedem Match von Hand ausführen:

```powershell
(Get-Process SC2_x64).ProcessorAffinity = 0x0FFF   # i5-13400F: P-Kerne sind die logischen Prozessoren 0-11
```

Der Unterschied: Die App ermittelt die P-Kerne **deiner** CPU direkt über Windows (`GetSystemCpuSetInformation`), macht das bei jedem Spielstart und stellt die ursprüngliche Affinität wieder her, wenn du sie ausschaltest.

Auf einer CPU ohne E-Kerne (die meisten AMD Ryzen, ältere Intel) gibt es nichts zu verschieben, und die App sagt das, statt so zu tun als ob.

## Die ganze Oberfläche

| Einstellung | Was sie macht |
|---|---|
| **Optimierer** ein / aus | Ein: StarCraft II wechselt beim Start sofort auf die P-Kerne. Aus: Das Spiel bekommt sofort seine ursprüngliche Affinität zurück. |
| **Mit Windows starten** | Startet beim Anmelden unauffällig im Infobereich, damit es bereit ist, bevor du das Spiel öffnest. Standardmäßig aus. |
| **Schließen, wenn StarCraft II beendet wird** | Ein: Die App beendet sich mit dem Spiel. Aus: Sie bleibt im Infobereich, bereit fürs nächste Match. Standardmäßig aus. |
| **Automatisch aktualisieren** (GitHub-Version) | Installiert neue Versionen von GitHub und startet nur neu, wenn das Fenster geschlossen ist und das Spiel nicht läuft. Standardmäßig ein. Die Store-Version wird vom Store aktualisiert. |
| **Sprache** (obere Leiste) | English, Español, Português (Brasil), Deutsch, Français, Italiano, Русский, 日本語, 한국어 und 简体中文. Folgt der Windows-Sprache, bis du eine auswählst. |
| **Design** (obere Leiste) | Mond für dunkel, Sonne für hell. Solange du nichts änderst, folgt es Windows. |
| **Spenden** (obere Leiste) | Öffnet PayPal, falls du das Projekt unterstützen möchtest. |

Wenn du das Fenster schließt, wacht die App im Infobereich weiter. Zum Beenden mit der rechten Maustaste auf das Symbol klicken.

## Installation

- **Microsoft Store (empfohlen)**: [Bei Microsoft herunterladen](https://apps.microsoft.com/detail/9PCBL6F3K6W6?mode=direct). Die Store-Version ist von Microsoft signiert, SmartScreen warnt also nicht, und sie aktualisiert sich selbst.
- **GitHub**: Lade `SC2Optimizer.exe` unter [Releases](https://github.com/rpradocamargo/sc2-optimizer/releases) herunter und starte sie. Kein Installer, keine Laufzeit nötig (.NET Framework 4.8 ist in Windows 10 und 11 enthalten). Prüfe den Download mit der `.sha256`-Datei daneben.

> **Windows-SmartScreen-Warnung.** Der GitHub-Download ist noch nicht signiert, daher zeigt Windows beim ersten Start eventuell *„Der Computer wurde durch Windows geschützt“*. Klicke auf **Weitere Informationen** und dann auf **Trotzdem ausführen**. Das passiert bei jeder neuen unsignierten App und nur einmal pro Download. Die Microsoft-Store-Version ist von Microsoft signiert und zeigt die Warnung nicht.

Läuft StarCraft II als Administrator, lässt Windows eine normale App nicht heran. Die App sagt dir das und bietet an, sich als Administrator neu zu starten.

## Was es nie macht

Keine Injection, keine Hooks, kein Overlay, nichts, was Speicher oder Dateien des Spiels anfasst. Es setzt eine Standard-Prozesseigenschaft von Windows (`ProcessorAffinity`) bei einem einzigen Prozess, dieselbe, die *Zugehörigkeit festlegen* im Task-Manager ändert. Keine Dienste, keine Energieplan-Änderungen. Der einzige Netzwerkzugriff ist die Update-Prüfung der GitHub-Version, die du ausschalten kannst. Das Einzige, was es Windows hinzufügt, ist sein Autostart-Eintrag, und nur, wenn du *Mit Windows starten* einschaltest.

Die Einstellungen liegen in `%APPDATA%\SC2Optimizer\settings.ini`.

## Unterstützen

SC2 Optimizer ist kostenlos, ohne Werbung und ohne Tracking. Wenn deine Spiele dadurch flüssiger liefen, kannst du
[**per PayPal spenden**](https://www.paypal.com/donate/?hosted_button_id=7V8NP5HAPYMB6). Der *Spenden*-Knopf ist auch oben in der App und im Menü des Infobereichs.

## Lizenz

MIT. StarCraft ist eine Marke von Blizzard Entertainment, Inc. Dieses Projekt steht in keiner Verbindung zu Blizzard und wird nicht von Blizzard unterstützt.
