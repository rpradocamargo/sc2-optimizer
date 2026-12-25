# Microsoft Store listing text in every language the package declares.
# Partner Center: Store listings > (language). Screenshots: store/screenshots/<code>/*.png (1920x1080).
# The English master copy with the non-translated fields (category, URLs, capability note) is store/listing.md.

TRADEMARK = {
    "en": "StarCraft is a trademark of Blizzard Entertainment, Inc. This app is not affiliated with or endorsed by Blizzard.",
    "es": "StarCraft es una marca comercial de Blizzard Entertainment, Inc. Esta aplicación no está afiliada ni respaldada por Blizzard.",
    "pt-BR": "StarCraft é uma marca registrada da Blizzard Entertainment, Inc. Este app não é afiliado nem endossado pela Blizzard.",
    "de": "StarCraft ist eine Marke von Blizzard Entertainment, Inc. Diese App steht in keiner Verbindung zu Blizzard und wird nicht von Blizzard unterstützt.",
    "fr": "StarCraft est une marque de Blizzard Entertainment, Inc. Cette application n'est ni affiliée à Blizzard ni approuvée par Blizzard.",
    "it": "StarCraft è un marchio di Blizzard Entertainment, Inc. Questa app non è affiliata né approvata da Blizzard.",
    "ru": "StarCraft — товарный знак Blizzard Entertainment, Inc. Приложение не связано с Blizzard и не одобрено ею.",
    "ja": "StarCraft は Blizzard Entertainment, Inc. の商標です。このアプリは Blizzard と提携しておらず、Blizzard の承認も受けていません。",
    "ko": "StarCraft는 Blizzard Entertainment, Inc.의 상표입니다. 이 앱은 Blizzard와 제휴하거나 Blizzard의 보증을 받지 않았습니다.",
    "zh-Hans": "StarCraft 是 Blizzard Entertainment, Inc. 的商标。本应用与 Blizzard 无关联，也未获得 Blizzard 的认可。",
}

LISTINGS = {
    "en": dict(
        short="Keeps StarCraft II on your performance cores, away from the E-cores. One switch.",
        description="""Intel 12th-gen and newer processors mix fast performance cores (P-cores) with smaller efficiency cores (E-cores). StarCraft II depends heavily on one or two threads, and when Windows schedules them on an E-core, big fights can stutter.

SC2 Optimizer waits for StarCraft II to start and keeps it on your P-cores. It reads your processor's real core layout from Windows, so it works on any hybrid Intel CPU without setup.

- One switch: on, and every match starts on the P-cores. Off, and the game gets its original setting back immediately.
- Optionally starts with Windows, quietly in the tray, so it's ready before you launch the game.
- Choose whether the app stays ready in the tray after the game closes, or closes with it.
- In 10 languages, following your Windows language. Light and dark themes.
- No injection, no overlay, nothing touches the game's files or memory. It changes the same setting as Task Manager's "Set affinity".
- No network access, no telemetry, no accounts. Free and open source (MIT).

On processors without E-cores (most AMD Ryzen and older Intel), Windows already uses the best cores, and the app tells you so.""",
        features=[
            "Moves StarCraft II to the P-cores automatically",
            "Detects your CPU's P-cores and E-cores from Windows",
            "Fully reversible with one switch",
            "Optional start with Windows, quietly in the tray",
            "10 languages, light and dark themes",
            "No network access, no telemetry",
        ],
        keywords=["StarCraft II", "SC2", "P-cores", "CPU affinity", "gaming performance", "hybrid CPU", "E-cores"],
        whatsnew="A simpler window: the status and its switch side by side, fewer words, and details in tooltips. Closing the app with the game is now a single switch.",
    ),
    "es": dict(
        short="Mantiene StarCraft II en tus núcleos de rendimiento, lejos de los núcleos E. Un interruptor.",
        description="""Los procesadores Intel de 12.ª generación y posteriores combinan núcleos de rendimiento (núcleos P) rápidos con núcleos de eficiencia (núcleos E) más pequeños. StarCraft II depende mucho de uno o dos hilos, y cuando Windows los coloca en un núcleo E, las batallas grandes pueden ir a tirones.

SC2 Optimizer espera a que arranque StarCraft II y lo mantiene en tus núcleos P. Lee la distribución real de núcleos de tu procesador desde Windows, así que funciona en cualquier CPU Intel híbrida sin configurar nada.

- Un interruptor: activado, y cada partida empieza en los núcleos P. Desactivado, y el juego recupera al instante su configuración original.
- Opcionalmente se inicia con Windows, en silencio en la bandeja, para estar listo antes de abrir el juego.
- Elige si la aplicación sigue lista en la bandeja al cerrar el juego o se cierra con él.
- En 10 idiomas, siguiendo el idioma de Windows. Temas claro y oscuro.
- Sin inyección ni overlay; nada toca los archivos ni la memoria del juego. Cambia el mismo ajuste que "Establecer afinidad" del Administrador de tareas.
- Sin acceso a la red, sin telemetría, sin cuentas. Gratis y de código abierto (MIT).

En procesadores sin núcleos E (la mayoría de AMD Ryzen e Intel antiguos), Windows ya usa los mejores núcleos, y la aplicación te lo dice.""",
        features=[
            "Pasa StarCraft II a los núcleos P automáticamente",
            "Detecta los núcleos P y E de tu CPU desde Windows",
            "Totalmente reversible con un interruptor",
            "Inicio opcional con Windows, en silencio en la bandeja",
            "10 idiomas, temas claro y oscuro",
            "Sin acceso a la red, sin telemetría",
        ],
        keywords=["StarCraft II", "SC2", "núcleos P", "afinidad de CPU", "rendimiento en juegos", "CPU híbrida", "núcleos E"],
        whatsnew="Una ventana más sencilla: el estado y su interruptor juntos, menos texto y los detalles en la información emergente. Cerrar la aplicación con el juego es ahora un solo interruptor.",
    ),
    "pt-BR": dict(
        short="Mantém o StarCraft II nos seus núcleos de desempenho, longe dos núcleos E. Um botão.",
        description="""Processadores Intel de 12ª geração em diante misturam núcleos de desempenho (núcleos P) rápidos com núcleos de eficiência (núcleos E) menores. O StarCraft II depende muito de uma ou duas threads, e quando o Windows as coloca num núcleo E, as lutas grandes podem engasgar.

O SC2 Optimizer espera o StarCraft II abrir e mantém o jogo nos seus núcleos P. Ele lê a organização real dos núcleos do seu processador pelo Windows, então funciona em qualquer CPU Intel híbrida sem configuração.

- Um botão: ligado, e toda partida começa nos núcleos P. Desligado, e o jogo volta na hora para a configuração original.
- Pode iniciar com o Windows, discretamente na bandeja, pronto antes de você abrir o jogo.
- Escolha se o app fica a postos na bandeja depois que o jogo fecha, ou se fecha junto.
- Em 10 idiomas, seguindo o idioma do Windows. Temas claro e escuro.
- Sem injeção, sem overlay, nada mexe nos arquivos ou na memória do jogo. Ele altera a mesma configuração que o "Definir afinidade" do Gerenciador de Tarefas.
- Sem acesso à rede, sem telemetria, sem contas. Gratuito e de código aberto (MIT).

Em processadores sem núcleos E (a maioria dos AMD Ryzen e Intel mais antigos), o Windows já usa os melhores núcleos, e o app avisa.""",
        features=[
            "Move o StarCraft II para os núcleos P automaticamente",
            "Detecta os núcleos P e E do seu processador pelo Windows",
            "Totalmente reversível com um botão",
            "Início opcional com o Windows, discreto na bandeja",
            "10 idiomas, temas claro e escuro",
            "Sem acesso à rede, sem telemetria",
        ],
        keywords=["StarCraft II", "SC2", "núcleos P", "afinidade de CPU", "desempenho em jogos", "CPU híbrida", "núcleos E"],
        whatsnew="Uma janela mais simples: o status e o botão lado a lado, menos texto e os detalhes nas dicas ao passar o mouse. Fechar o app junto com o jogo agora é um único botão.",
    ),
    "de": dict(
        short="Hält StarCraft II auf deinen Performance-Kernen, weg von den E-Kernen. Ein Schalter.",
        description="""Intel-Prozessoren ab der 12. Generation kombinieren schnelle Performance-Kerne (P-Kerne) mit kleineren Effizienz-Kernen (E-Kerne). StarCraft II hängt stark an ein oder zwei Threads, und wenn Windows diese auf einen E-Kern legt, können große Gefechte ruckeln.

SC2 Optimizer wartet auf den Start von StarCraft II und hält das Spiel auf deinen P-Kernen. Es liest den tatsächlichen Kernaufbau deines Prozessors aus Windows, funktioniert also mit jeder hybriden Intel-CPU ohne Einrichtung.

- Ein Schalter: ein, und jedes Match startet auf den P-Kernen. Aus, und das Spiel bekommt sofort seine ursprüngliche Einstellung zurück.
- Startet auf Wunsch mit Windows, unauffällig im Infobereich, damit es bereit ist, bevor du das Spiel öffnest.
- Wähle, ob die App nach dem Spiel im Infobereich bereit bleibt oder sich mit ihm beendet.
- In 10 Sprachen, passend zu deiner Windows-Sprache. Helles und dunkles Design.
- Keine Injection, kein Overlay, nichts berührt die Dateien oder den Speicher des Spiels. Es ändert dieselbe Einstellung wie „Zugehörigkeit festlegen“ im Task-Manager.
- Kein Netzwerkzugriff, keine Telemetrie, keine Konten. Kostenlos und quelloffen (MIT).

Auf Prozessoren ohne E-Kerne (die meisten AMD Ryzen und ältere Intel) nutzt Windows bereits die besten Kerne, und die App sagt dir das.""",
        features=[
            "Verschiebt StarCraft II automatisch auf die P-Kerne",
            "Erkennt P-Kerne und E-Kerne deiner CPU über Windows",
            "Mit einem Schalter vollständig rückgängig zu machen",
            "Optionaler Start mit Windows, unauffällig im Infobereich",
            "10 Sprachen, helles und dunkles Design",
            "Kein Netzwerkzugriff, keine Telemetrie",
        ],
        keywords=["StarCraft II", "SC2", "P-Kerne", "CPU-Affinität", "Gaming-Leistung", "Hybrid-CPU", "E-Kerne"],
        whatsnew="Ein einfacheres Fenster: Status und Schalter nebeneinander, weniger Text, Details in Tooltips. Das Schließen mit dem Spiel ist jetzt ein einziger Schalter.",
    ),
    "fr": dict(
        short="Garde StarCraft II sur vos cœurs performance, loin des cœurs E. Un seul interrupteur.",
        description="""Les processeurs Intel de 12e génération et plus récents associent des cœurs performance (cœurs P) rapides à des cœurs efficacité (cœurs E) plus petits. StarCraft II repose surtout sur un ou deux threads, et quand Windows les place sur un cœur E, les grosses batailles peuvent saccader.

SC2 Optimizer attend le lancement de StarCraft II et le garde sur vos cœurs P. Il lit la vraie disposition des cœurs de votre processeur auprès de Windows, il fonctionne donc sur tout processeur Intel hybride sans configuration.

- Un interrupteur : activé, chaque partie démarre sur les cœurs P. Désactivé, le jeu retrouve immédiatement son réglage d'origine.
- Peut se lancer avec Windows, discrètement dans la zone de notification, pour être prêt avant le jeu.
- Choisissez si l'application reste prête dans la zone de notification après la fermeture du jeu, ou se ferme avec lui.
- En 10 langues, selon la langue de Windows. Thèmes clair et sombre.
- Pas d'injection, pas d'overlay, rien ne touche aux fichiers ni à la mémoire du jeu. Il modifie le même réglage que « Définir l'affinité » dans le Gestionnaire des tâches.
- Aucun accès réseau, aucune télémétrie, aucun compte. Gratuit et open source (MIT).

Sur les processeurs sans cœurs E (la plupart des AMD Ryzen et les Intel plus anciens), Windows utilise déjà les meilleurs cœurs, et l'application vous le dit.""",
        features=[
            "Place automatiquement StarCraft II sur les cœurs P",
            "Détecte les cœurs P et E de votre processeur via Windows",
            "Entièrement réversible d'un seul interrupteur",
            "Lancement optionnel avec Windows, dans la zone de notification",
            "10 langues, thèmes clair et sombre",
            "Aucun accès réseau, aucune télémétrie",
        ],
        keywords=["StarCraft II", "SC2", "cœurs P", "affinité processeur", "performances en jeu", "processeur hybride", "cœurs E"],
        whatsnew="Une fenêtre plus simple : l'état et son interrupteur côte à côte, moins de texte et les détails dans les info-bulles. Fermer l'application avec le jeu se fait maintenant avec un seul interrupteur.",
    ),
    "it": dict(
        short="Tiene StarCraft II sui core ad alte prestazioni, lontano dai core E. Un interruttore.",
        description="""I processori Intel dalla 12ª generazione in poi uniscono core ad alte prestazioni (core P) veloci a core ad alta efficienza (core E) più piccoli. StarCraft II si appoggia molto a uno o due thread, e quando Windows li mette su un core E, le battaglie grandi possono scattare.

SC2 Optimizer aspetta l'avvio di StarCraft II e lo tiene sui tuoi core P. Legge la vera disposizione dei core del tuo processore da Windows, quindi funziona su qualsiasi CPU Intel ibrida senza configurazione.

- Un interruttore: attivato, e ogni partita parte sui core P. Disattivato, e il gioco riprende subito l'impostazione originale.
- Può avviarsi con Windows, in silenzio nell'area di notifica, così è pronto prima del gioco.
- Scegli se l'app resta pronta nell'area di notifica dopo la chiusura del gioco o si chiude con lui.
- In 10 lingue, seguendo la lingua di Windows. Temi chiaro e scuro.
- Nessuna injection, nessun overlay, niente tocca i file o la memoria del gioco. Cambia la stessa impostazione di "Imposta affinità" in Gestione attività.
- Nessun accesso alla rete, nessuna telemetria, nessun account. Gratuito e open source (MIT).

Sui processori senza core E (la maggior parte degli AMD Ryzen e Intel più vecchi), Windows usa già i core migliori, e l'app te lo dice.""",
        features=[
            "Sposta StarCraft II sui core P automaticamente",
            "Rileva i core P ed E della tua CPU da Windows",
            "Completamente reversibile con un interruttore",
            "Avvio opzionale con Windows, in silenzio nell'area di notifica",
            "10 lingue, temi chiaro e scuro",
            "Nessun accesso alla rete, nessuna telemetria",
        ],
        keywords=["StarCraft II", "SC2", "core P", "affinità CPU", "prestazioni di gioco", "CPU ibrida", "core E"],
        whatsnew="Una finestra più semplice: lo stato e il suo interruttore affiancati, meno testo e i dettagli nei suggerimenti. Chiudere l'app insieme al gioco ora è un solo interruttore.",
    ),
    "ru": dict(
        short="Держит StarCraft II на производительных ядрах, подальше от E-ядер. Один переключатель.",
        description="""Процессоры Intel 12-го поколения и новее сочетают быстрые производительные ядра (P-ядра) и небольшие энергоэффективные ядра (E-ядра). StarCraft II сильно зависит от одного-двух потоков, и когда Windows отправляет их на E-ядро, в больших боях возможны подтормаживания.

SC2 Optimizer ждёт запуска StarCraft II и держит игру на P-ядрах. Он получает реальную схему ядер процессора от Windows, поэтому работает на любом гибридном процессоре Intel без настройки.

- Один переключатель: включено — каждый матч начинается на P-ядрах. Выключено — игра сразу получает исходную настройку.
- По желанию запускается вместе с Windows, тихо в трее, чтобы быть готовым до запуска игры.
- Выберите, оставаться ли приложению в трее после закрытия игры или завершаться вместе с ней.
- 10 языков, в соответствии с языком Windows. Светлая и тёмная темы.
- Никаких инъекций и оверлеев, файлы и память игры не затрагиваются. Меняется та же настройка, что и «Задать сходство» в Диспетчере задач.
- Без доступа к сети, без телеметрии, без учётных записей. Бесплатно и с открытым кодом (MIT).

На процессорах без E-ядер (большинство AMD Ryzen и старые Intel) Windows и так использует лучшие ядра, и приложение об этом сообщит.""",
        features=[
            "Автоматически переводит StarCraft II на P-ядра",
            "Определяет P- и E-ядра процессора через Windows",
            "Полностью отменяется одним переключателем",
            "Запуск вместе с Windows по желанию, тихо в трее",
            "10 языков, светлая и тёмная темы",
            "Без доступа к сети и телеметрии",
        ],
        keywords=["StarCraft II", "SC2", "P-ядра", "привязка к ЦП", "производительность в играх", "гибридный процессор", "E-ядра"],
        whatsnew="Более простое окно: состояние и переключатель рядом, меньше текста, подробности во всплывающих подсказках. Закрытие вместе с игрой теперь включается одним переключателем.",
    ),
    "ja": dict(
        short="StarCraft II を P コアで動かし、E コアから遠ざけます。スイッチひとつで。",
        description="""第 12 世代以降の Intel プロセッサーは、高速なパフォーマンス コア（P コア）と小さな高効率コア（E コア）を組み合わせています。StarCraft II は 1～2 本のスレッドに大きく依存しており、Windows がそれを E コアに割り当てると、大規模な戦闘でカクつくことがあります。

SC2 Optimizer は StarCraft II の起動を待ち、ゲームを P コアで動かし続けます。プロセッサーの実際のコア構成を Windows から読み取るので、どのハイブリッド Intel CPU でも設定なしで使えます。

- スイッチひとつ。オンなら毎試合 P コアでスタート。オフにすれば、ゲームはすぐに元の設定に戻ります。
- Windows と同時にトレイで静かに起動することもでき、ゲームを開く前から準備完了です。
- ゲーム終了後もトレイで待機するか、一緒に終了するかを選べます。
- 10 言語に対応し、Windows の言語に合わせて表示。ライトとダークのテーマ。
- インジェクションもオーバーレイもなく、ゲームのファイルやメモリには一切触れません。タスク マネージャーの「関係の設定」と同じ設定を変更します。
- ネットワーク通信、テレメトリ、アカウントは一切なし。無料のオープンソース（MIT）です。

E コアのないプロセッサー（ほとんどの AMD Ryzen や古い Intel）では、Windows がすでに最適なコアを使っているので、アプリがそう伝えます。""",
        features=[
            "StarCraft II を自動で P コアへ移動",
            "CPU の P コアと E コアを Windows から検出",
            "スイッチひとつで完全に元に戻せる",
            "Windows と同時にトレイで起動（任意）",
            "10 言語、ライトとダークのテーマ",
            "ネットワーク通信なし、テレメトリなし",
        ],
        keywords=["StarCraft II", "SC2", "P コア", "CPU アフィニティ", "ゲーム パフォーマンス", "ハイブリッド CPU", "E コア"],
        whatsnew="ウィンドウがシンプルになりました。状態とスイッチを並べ、文字を減らし、詳細はツールチップに移しました。ゲームと一緒にアプリを閉じる設定も、スイッチひとつになりました。",
    ),
    "ko": dict(
        short="StarCraft II를 성능 코어에서 실행하고 E 코어는 피합니다. 스위치 하나로.",
        description="""12세대 이후 Intel 프로세서는 빠른 성능 코어(P 코어)와 작은 효율 코어(E 코어)를 함께 씁니다. StarCraft II는 한두 개의 스레드에 크게 의존하는데, Windows가 이를 E 코어에 배치하면 큰 교전에서 끊김이 생길 수 있습니다.

SC2 Optimizer는 StarCraft II가 시작되기를 기다렸다가 게임을 P 코어에서 실행합니다. Windows에서 프로세서의 실제 코어 구성을 읽어 오기 때문에, 어떤 하이브리드 Intel CPU에서도 설정 없이 동작합니다.

- 스위치 하나: 켜면 모든 게임이 P 코어에서 시작합니다. 끄면 게임이 곧바로 원래 설정으로 돌아갑니다.
- 원하면 Windows 시작 시 트레이에서 조용히 실행되어, 게임을 켜기 전에 준비를 마칩니다.
- 게임을 종료한 뒤 트레이에서 대기할지, 함께 종료할지 고를 수 있습니다.
- 10개 언어 지원, Windows 언어를 따릅니다. 라이트 및 다크 테마.
- 인젝션도 오버레이도 없고, 게임의 파일이나 메모리를 건드리지 않습니다. 작업 관리자의 "선호도 설정"과 같은 설정을 바꿉니다.
- 네트워크 접근, 원격 분석, 계정이 없습니다. 무료 오픈 소스(MIT)입니다.

E 코어가 없는 프로세서(대부분의 AMD Ryzen과 구형 Intel)에서는 Windows가 이미 가장 좋은 코어를 쓰고 있으며, 앱이 그렇다고 알려 줍니다.""",
        features=[
            "StarCraft II를 자동으로 P 코어로 이동",
            "Windows에서 CPU의 P 코어와 E 코어 감지",
            "스위치 하나로 완전히 되돌리기",
            "선택 사항: Windows 시작 시 트레이에서 실행",
            "10개 언어, 라이트 및 다크 테마",
            "네트워크 접근 없음, 원격 분석 없음",
        ],
        keywords=["StarCraft II", "SC2", "P 코어", "CPU 선호도", "게임 성능", "하이브리드 CPU", "E 코어"],
        whatsnew="창이 더 단순해졌습니다. 상태와 스위치를 나란히 두고, 글을 줄이고, 자세한 내용은 도구 설명으로 옮겼습니다. 게임과 함께 앱을 닫는 설정도 스위치 하나로 바뀌었습니다.",
    ),
    "zh-Hans": dict(
        short="让 StarCraft II 始终运行在性能核上，远离能效核。一个开关就够了。",
        description="""第 12 代及更新的 Intel 处理器同时拥有速度快的性能核（P 核）和较小的能效核（E 核）。StarCraft II 主要依赖一两个线程，当 Windows 把它们调度到能效核上时，大型团战可能会卡顿。

SC2 Optimizer 会等待 StarCraft II 启动，并让它始终运行在性能核上。它从 Windows 读取处理器真实的核心布局，因此在任何混合架构的 Intel 处理器上都无需设置即可使用。

- 一个开关：打开后，每一局都在性能核上开始。关闭后，游戏立即恢复原来的设置。
- 可选随 Windows 启动，在托盘中静默运行，在你打开游戏前就准备好。
- 可以选择游戏关闭后应用留在托盘待命，还是一起退出。
- 支持 10 种语言，自动跟随 Windows 语言。浅色和深色主题。
- 没有注入，没有叠加层，不触碰游戏的文件或内存。它修改的设置和任务管理器中的“设置相关性”相同。
- 不访问网络，没有遥测，无需账户。免费且开源（MIT）。

在没有能效核的处理器上（大多数 AMD Ryzen 和较旧的 Intel），Windows 已经在使用最好的核心，应用会如实告诉你。""",
        features=[
            "自动把 StarCraft II 移到性能核上",
            "通过 Windows 识别处理器的性能核和能效核",
            "一个开关即可完全还原",
            "可选随 Windows 启动，在托盘中静默运行",
            "10 种语言，浅色和深色主题",
            "不访问网络，没有遥测",
        ],
        keywords=["StarCraft II", "SC2", "性能核", "CPU 相关性", "游戏性能", "混合架构 CPU", "能效核"],
        whatsnew="窗口更简洁：状态和开关并排显示，文字更少，详细信息移到工具提示中。随游戏一起关闭应用现在只需一个开关。",
    ),
}

if __name__ == "__main__":
    for code, l in LISTINGS.items():
        assert len(l["short"]) <= 100, (code, len(l["short"]))
        assert len(l["features"]) <= 20 and all(len(f) <= 200 for f in l["features"])
        assert len(l["keywords"]) <= 7 and all(len(k) <= 30 for k in l["keywords"]), code
        assert len(l["description"]) + len(TRADEMARK[code]) < 10000
        print(code, "ok", len(l["short"]))
