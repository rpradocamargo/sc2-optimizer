<p align="center"><img src="logo.png" width="96" alt=""></p>

<h1 align="center">SC2 Optimizer</h1>

<p align="center">Tiene StarCraft II sui tuoi core ad alte prestazioni. Un interruttore, nient'altro da imparare.</p>

<p align="center"><a href="../README.md">English</a> · <a href="README.es.md">Español</a> · <a href="README.pt-BR.md">Português (Brasil)</a> · <a href="README.de.md">Deutsch</a> · <a href="README.fr.md">Français</a> · <b>Italiano</b> · <a href="README.ru.md">Русский</a> · <a href="README.ja.md">日本語</a> · <a href="README.ko.md">한국어</a> · <a href="README.zh-Hans.md">简体中文</a></p>

<p align="center">
  <img src="screenshots/it/2-optimized-dark.png" width="420" alt="SC2 Optimizer con StarCraft II sui core P, tema scuro">
  <img src="screenshots/it/3-optimized-light.png" width="420" alt="La stessa schermata con il tema chiaro">
</p>

<p align="center">
  <a href="https://apps.microsoft.com/detail/9PCBL6F3K6W6?mode=direct"><img src="https://get.microsoft.com/images/it%20dark.svg" width="200" alt="Scarica da Microsoft"></a>
</p>

## Cosa fa

Le CPU Intel dalla 12ª generazione in poi uniscono **core P** veloci a **core E** più piccoli. StarCraft II si appoggia molto a uno o due thread, e quando Windows li mette su un core E, le battaglie grandi scattano.

SC2 Optimizer aspetta `SC2_x64.exe` e lo tiene sui core P. È la stessa cosa di questo comando che molti lanciano a mano prima di ogni partita:

```powershell
(Get-Process SC2_x64).ProcessorAffinity = 0x0FFF   # i5-13400F: i core P sono i processori logici 0-11
```

La differenza è che l'app ricava i core P della **tua** CPU direttamente da Windows (`GetSystemCpuSetInformation`), lo fa a ogni avvio del gioco e ripristina l'affinità originale quando lo disattivi.

Su una CPU senza core E (la maggior parte degli AMD Ryzen, Intel più vecchi) non c'è niente da spostare, e l'app lo dice invece di fingere.

## Tutta l'interfaccia

| Opzione | Cosa fa |
|---|---|
| **Ottimizzatore** attivato / disattivato | Attivato: StarCraft II passa ai core P appena parte. Disattivato: il gioco riprende subito la sua affinità originale. |
| **Avvia con Windows** | Si apre in silenzio nell'area di notifica all'accesso, così è pronto prima che avvii il gioco. Disattivato di default. |
| **Chiudi quando si chiude StarCraft II** | Attivato: l'app si chiude insieme al gioco. Disattivato: resta nell'area di notifica, pronta per la prossima partita. Disattivato di default. |
| **Aggiorna automaticamente** (versione GitHub) | Installa le nuove versioni da GitHub e si riavvia solo con la finestra chiusa e il gioco non in esecuzione. Attivato di default. La versione dello Store è aggiornata dallo Store. |
| **Lingua** (barra in alto) | English, Español, Português (Brasil), Deutsch, Français, Italiano, Русский, 日本語, 한국어 e 简体中文. Segue la lingua di Windows finché non ne scegli una. |
| **Tema** (barra in alto) | Luna per scuro, sole per chiaro. Finché non lo tocchi, segue Windows. |
| **Dona** (barra in alto) | Apre PayPal, se vuoi sostenere il progetto. |

Chiudendo la finestra l'app continua a controllare dall'area di notifica. Fai clic destro sull'icona per uscire.

## Installazione

- **Microsoft Store (consigliato)**: [Scarica da Microsoft](https://apps.microsoft.com/detail/9PCBL6F3K6W6?mode=direct). La versione dello Store è firmata da Microsoft, quindi SmartScreen non avvisa, e si aggiorna da sola.
- **GitHub**: scarica `SC2Optimizer.exe` da [Releases](https://github.com/rpradocamargo/sc2-optimizer/releases) e avvialo. Nessun installer, nessun runtime da installare (.NET Framework 4.8 è incluso in Windows 10 e 11). Verifica il download con il file `.sha256` accanto.

> **Avviso di Windows SmartScreen.** Il download da GitHub non è ancora firmato, quindi al primo avvio Windows potrebbe mostrare *"PC protetto da Windows"*. Fai clic su **Ulteriori informazioni** e poi su **Esegui comunque**. Succede con qualsiasi nuova app non firmata, una sola volta per download. La versione del Microsoft Store è firmata da Microsoft e non mostra l'avviso.

Se StarCraft II è avviato come amministratore, Windows non lascia che un'app normale lo tocchi. L'app te lo dirà e proporrà di riavviarsi come amministratore.

## Cosa non fa mai

Nessuna injection, nessun hook, nessun overlay, niente che tocchi la memoria o i file del gioco. Imposta una proprietà standard di Windows (`ProcessorAffinity`) su un solo processo, la stessa che cambia *Imposta affinità* in Gestione attività. Nessun servizio, nessuna modifica alla combinazione di risparmio energia. L'unico accesso alla rete è il controllo degli aggiornamenti della versione GitHub, che puoi disattivare. L'unica cosa che aggiunge a Windows è la sua voce di avvio, e solo se attivi *Avvia con Windows*.

Le impostazioni sono in `%APPDATA%\SC2Optimizer\settings.ini`.

## Sostieni

SC2 Optimizer è gratuito, senza pubblicità e senza tracciamento. Se ti ha dato partite più fluide, puoi
[**donare con PayPal**](https://www.paypal.com/donate/?hosted_button_id=7V8NP5HAPYMB6). Il pulsante *Dona* è anche in alto nell'app e nel menu dell'area di notifica.

## Licenza

MIT. StarCraft è un marchio di Blizzard Entertainment, Inc. Questo progetto non è affiliato né approvato da Blizzard.
