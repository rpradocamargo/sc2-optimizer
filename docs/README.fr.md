<p align="center"><img src="logo.png" width="96" alt=""></p>

<h1 align="center">SC2 Optimizer</h1>

<p align="center">Garde StarCraft II sur vos cœurs performance. Un interrupteur, rien d'autre à apprendre.</p>

<p align="center"><a href="../README.md">English</a> · <a href="README.es.md">Español</a> · <a href="README.pt-BR.md">Português (Brasil)</a> · <a href="README.de.md">Deutsch</a> · <b>Français</b> · <a href="README.it.md">Italiano</a> · <a href="README.ru.md">Русский</a> · <a href="README.ja.md">日本語</a> · <a href="README.ko.md">한국어</a> · <a href="README.zh-Hans.md">简体中文</a></p>

<p align="center">
  <img src="screenshots/fr/2-optimized-dark.png" width="420" alt="SC2 Optimizer avec StarCraft II sur les cœurs P, thème sombre">
  <img src="screenshots/fr/3-optimized-light.png" width="420" alt="Le même écran avec le thème clair">
</p>

<p align="center">
  <a href="https://apps.microsoft.com/detail/9PCBL6F3K6W6?mode=direct"><img src="https://get.microsoft.com/images/fr%20dark.svg" width="200" alt="Obtenir sur Microsoft"></a>
</p>

## Ce qu'il fait

Les processeurs Intel de 12e génération et plus récents associent des **cœurs P** rapides à des **cœurs E** plus petits. StarCraft II repose surtout sur un ou deux threads, et quand Windows les place sur un cœur E, les grosses batailles saccadent.

SC2 Optimizer attend `SC2_x64.exe`, puis le garde sur les cœurs P. C'est la même chose que cette commande que beaucoup lancent à la main avant chaque partie :

```powershell
(Get-Process SC2_x64).ProcessorAffinity = 0x0FFF   # i5-13400F : les cœurs P sont les processeurs logiques 0-11
```

La différence, c'est que l'application détermine les cœurs P de **votre** processeur auprès de Windows (`GetSystemCpuSetInformation`), le fait à chaque lancement du jeu et rend l'affinité d'origine quand vous la désactivez.

Sur un processeur sans cœurs E (la plupart des AMD Ryzen, les Intel plus anciens), il n'y a rien à déplacer, et l'application le dit au lieu de faire semblant.

## Toute l'interface

| Option | Ce qu'elle fait |
|---|---|
| **Optimiseur** activé / désactivé | Activé : StarCraft II passe sur les cœurs P dès son lancement. Désactivé : le jeu retrouve immédiatement son affinité d'origine. |
| **Lancer avec Windows** | S'ouvre discrètement dans la zone de notification à la connexion, prêt avant que vous lanciez le jeu. Désactivé par défaut. |
| **Fermer quand StarCraft II se ferme** | Activé : l'application se ferme avec le jeu. Désactivé : elle reste dans la zone de notification, prête pour la prochaine partie. Désactivé par défaut. |
| **Mettre à jour automatiquement** (version GitHub) | Installe les nouvelles versions depuis GitHub et ne redémarre que si la fenêtre est fermée et que le jeu n'est pas lancé. Activé par défaut. La version du Store est mise à jour par le Store. |
| **Langue** (barre du haut) | English, Español, Português (Brasil), Deutsch, Français, Italiano, Русский, 日本語, 한국어 et 简体中文. Suit la langue de Windows tant que vous n'en choisissez pas une. |
| **Thème** (barre du haut) | Lune pour sombre, soleil pour clair. Tant que vous n'y touchez pas, il suit Windows. |
| **Faire un don** (barre du haut) | Ouvre PayPal, si vous souhaitez soutenir le projet. |

Fermer la fenêtre laisse l'application veiller depuis la zone de notification. Clic droit sur l'icône pour quitter.

## Installation

- **Microsoft Store (recommandé)** : [Obtenir sur Microsoft](https://apps.microsoft.com/detail/9PCBL6F3K6W6?mode=direct). La version du Store est signée par Microsoft, SmartScreen ne l'avertit donc pas, et elle se met à jour toute seule.
- **GitHub** : téléchargez `SC2Optimizer.exe` depuis [Releases](https://github.com/rpradocamargo/sc2-optimizer/releases) et lancez-le. Pas d'installateur, pas de runtime à installer (.NET Framework 4.8 est inclus dans Windows 10 et 11). Vérifiez le téléchargement avec le fichier `.sha256` à côté.

> **Avertissement Windows SmartScreen.** Le téléchargement GitHub n'est pas encore signé, donc au premier lancement Windows peut afficher *« Windows a protégé votre ordinateur »*. Cliquez sur **Informations complémentaires**, puis sur **Exécuter quand même**. Cela arrive avec toute nouvelle application non signée, une seule fois par téléchargement. La version du Microsoft Store est signée par Microsoft et n'affiche pas cet avertissement.

Si StarCraft II tourne en administrateur, Windows empêche une application normale d'y toucher. L'application vous le dira et proposera de redémarrer en administrateur.

## Ce qu'il ne fait jamais

Pas d'injection, pas de hooks, pas d'overlay, rien qui touche la mémoire ou les fichiers du jeu. Il modifie une propriété standard de Windows (`ProcessorAffinity`) sur un seul processus, la même que *Définir l'affinité* dans le Gestionnaire des tâches. Pas de services, pas de changement de mode d'alimentation. Le seul accès réseau est la recherche de mises à jour de la version GitHub, que vous pouvez désactiver. La seule chose qu'il ajoute à Windows est son entrée de démarrage, et seulement si vous activez *Lancer avec Windows*.

Les paramètres sont dans `%APPDATA%\SC2Optimizer\settings.ini`.

## Soutenir

SC2 Optimizer est gratuit, sans publicité ni pistage. S'il a rendu vos parties plus fluides, vous pouvez
[**faire un don avec PayPal**](https://www.paypal.com/donate/?hosted_button_id=7V8NP5HAPYMB6). Le bouton *Faire un don* se trouve aussi en haut de l'application et dans le menu de la zone de notification.

## Licence

MIT. StarCraft est une marque de Blizzard Entertainment, Inc. Ce projet n'est ni affilié à Blizzard ni approuvé par Blizzard.
