using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;

namespace SC2Optimizer.Core
{
    /// <summary>
    /// Every user-facing string, in ten languages. XAML reads them as {DynamicResource L.Key},
    /// code reads them with Loc.T / Loc.F, and switching language swaps them all at once.
    /// Order of each array follows <see cref="Codes"/>.
    /// </summary>
    public static class Loc
    {
        public static readonly string[] Codes = { "en", "es", "pt-BR", "de", "fr", "it", "ru", "ja", "ko", "zh-Hans" };
        public static readonly string[] Names = { "English", "Español", "Português (Brasil)", "Deutsch", "Français", "Italiano", "Русский", "日本語", "한국어", "简体中文" };

        public static int Index { get; private set; }
        public static string Code { get { return Codes[Index]; } }
        public static event Action Changed;

        /// <summary>Picks the closest supported language for a culture name such as "pt-PT" or "zh-TW".</summary>
        public static int Resolve(string name)
        {
            if (string.IsNullOrEmpty(name)) return 0;
            for (int i = 0; i < Codes.Length; i++)
                if (string.Equals(Codes[i], name, StringComparison.OrdinalIgnoreCase)) return i;
            string two = name.Split('-')[0].ToLowerInvariant();
            if (two == "zh") return Array.IndexOf(Codes, "zh-Hans");
            if (two == "pt") return Array.IndexOf(Codes, "pt-BR");
            for (int i = 0; i < Codes.Length; i++)
                if (Codes[i].Split('-')[0] == two) return i;
            return 0;
        }

        /// <summary>The Windows display language, mapped to one we have.</summary>
        public static string SystemCode()
        {
            return Codes[Resolve(CultureInfo.CurrentUICulture.Name)];
        }

        public static void Apply(string code)
        {
            Index = Resolve(code);
            var app = Application.Current;
            if (app != null)
            {
                var d = new ResourceDictionary();
                foreach (var kv in S) d["L." + kv.Key] = T(kv.Key);
                var dicts = app.Resources.MergedDictionaries;
                if (dicts.Count > 1 && dicts[1].Contains("L.Donate")) dicts[1] = d;
                else dicts.Insert(Math.Min(1, dicts.Count), d);
            }
            var h = Changed;
            if (h != null) h();
        }

        public static string T(string key)
        {
            string[] v;
            if (!S.TryGetValue(key, out v)) return key;
            string s = Index < v.Length ? v[Index] : null;
            return string.IsNullOrEmpty(s) ? v[0] : s;
        }

        public static string F(string key, params object[] args)
        {
            return string.Format(T(key), args);
        }

        //                                     en, es, pt-BR, de, fr, it, ru, ja, ko, zh-Hans
        private static readonly Dictionary<string, string[]> S = new Dictionary<string, string[]>
        {
            // ---------------------------------------------------------------- window chrome and top bar
            { "Minimize", new[] { "Minimize", "Minimizar", "Minimizar", "Minimieren", "Réduire", "Riduci a icona", "Свернуть", "最小化", "최소화", "最小化" } },
            { "CloseTip", new[] {
                "Close to the tray (keeps watching)",
                "Cerrar a la bandeja (sigue vigilando)",
                "Fechar para a bandeja (continua de olho)",
                "In den Infobereich schließen (läuft weiter)",
                "Fermer dans la zone de notification (continue de surveiller)",
                "Chiudi nell'area di notifica (continua a controllare)",
                "Свернуть в трей (продолжит следить)",
                "トレイに閉じる（監視は続きます）",
                "트레이로 닫기 (계속 감시합니다)",
                "关闭到托盘（继续监视）" } },
            { "Language", new[] { "Language", "Idioma", "Idioma", "Sprache", "Langue", "Lingua", "Язык", "言語", "언어", "语言" } },
            { "DarkTheme", new[] { "Dark theme", "Tema oscuro", "Tema escuro", "Dunkles Design", "Thème sombre", "Tema scuro", "Тёмная тема", "ダークテーマ", "다크 테마", "深色主题" } },
            { "LightTheme", new[] { "Light theme", "Tema claro", "Tema claro", "Helles Design", "Thème clair", "Tema chiaro", "Светлая тема", "ライトテーマ", "라이트 테마", "浅色主题" } },
            { "ThemeTip", new[] {
                "Switch between light and dark",
                "Cambiar entre claro y oscuro",
                "Alternar entre claro e escuro",
                "Zwischen hell und dunkel wechseln",
                "Basculer entre clair et sombre",
                "Passa da chiaro a scuro",
                "Переключить светлую и тёмную тему",
                "ライトとダークを切り替え",
                "라이트/다크 전환",
                "在浅色和深色之间切换" } },
            { "Donate", new[] { "Donate", "Donar", "Doar", "Spenden", "Faire un don", "Dona", "Поддержать", "寄付", "후원하기", "捐赠" } },
            { "DonateTip", new[] {
                "Support development with a PayPal donation",
                "Apoya el desarrollo con una donación por PayPal",
                "Apoie o desenvolvimento com uma doação pelo PayPal",
                "Unterstütze die Entwicklung mit einer PayPal-Spende",
                "Soutenez le développement avec un don PayPal",
                "Sostieni lo sviluppo con una donazione PayPal",
                "Поддержите разработку пожертвованием через PayPal",
                "PayPal での寄付で開発を支援",
                "PayPal 후원으로 개발을 응원해 주세요",
                "通过 PayPal 捐赠支持开发" } },

            // ---------------------------------------------------------------- hero card
            { "RestartAdmin", new[] { "Restart as administrator", "Reiniciar como administrador", "Reiniciar como administrador", "Als Administrator neu starten", "Redémarrer en administrateur", "Riavvia come amministratore", "Перезапустить от имени администратора", "管理者として再起動", "관리자 권한으로 다시 시작", "以管理员身份重启" } },
            { "TryAgain", new[] { "Try again", "Reintentar", "Tentar de novo", "Erneut versuchen", "Réessayer", "Riprova", "Повторить", "再試行", "다시 시도", "重试" } },
            { "PCoresTip", new[] {
                "The logical processors StarCraft II is kept on",
                "Los procesadores lógicos en los que se mantiene StarCraft II",
                "Os processadores lógicos em que o StarCraft II fica",
                "Die logischen Prozessoren, auf denen StarCraft II bleibt",
                "Les processeurs logiques sur lesquels reste StarCraft II",
                "I processori logici su cui resta StarCraft II",
                "Логические процессоры, на которых работает StarCraft II",
                "StarCraft II を割り当てる論理プロセッサ",
                "StarCraft II가 사용하는 논리 프로세서",
                "StarCraft II 运行所在的逻辑处理器" } },
            { "PCores", new[] { "P-cores {0}", "Núcleos P {0}", "Núcleos P {0}", "P-Kerne {0}", "Cœurs P {0}", "Core P {0}", "P-ядра {0}", "P コア {0}", "P 코어 {0}", "性能核 {0}" } },
            { "NoECores", new[] { "No E-cores", "Sin núcleos E", "Sem núcleos E", "Keine E-Kerne", "Aucun cœur E", "Nessun core E", "Нет E-ядер", "E コアなし", "E 코어 없음", "无能效核" } },
            { "CpuHybrid", new[] {
                "{0} P-cores · {1} E-cores · {2} threads",
                "{0} núcleos P · {1} núcleos E · {2} hilos",
                "{0} núcleos P · {1} núcleos E · {2} threads",
                "{0} P-Kerne · {1} E-Kerne · {2} Threads",
                "{0} cœurs P · {1} cœurs E · {2} threads",
                "{0} core P · {1} core E · {2} thread",
                "P-ядер: {0} · E-ядер: {1} · потоков: {2}",
                "P コア {0} · E コア {1} · {2} スレッド",
                "P 코어 {0}개 · E 코어 {1}개 · {2}스레드",
                "{0} 个性能核 · {1} 个能效核 · {2} 线程" } },
            { "CpuPlain", new[] { "{0} cores · {1} threads", "{0} núcleos · {1} hilos", "{0} núcleos · {1} threads", "{0} Kerne · {1} Threads", "{0} cœurs · {1} threads", "{0} core · {1} thread", "ядер: {0} · потоков: {1}", "{0} コア · {1} スレッド", "코어 {0}개 · {1}스레드", "{0} 核 · {1} 线程" } },
            { "YourCpu", new[] { "Your processor", "Tu procesador", "Seu processador", "Dein Prozessor", "Votre processeur", "Il tuo processore", "Ваш процессор", "お使いのプロセッサー", "사용 중인 프로세서", "你的处理器" } },

            // ---------------------------------------------------------------- status
            { "OptTitle", new[] { "On your performance cores", "En tus núcleos de rendimiento", "Nos seus núcleos de desempenho", "Auf deinen Performance-Kernen", "Sur vos cœurs performance", "Sui tuoi core ad alte prestazioni", "На производительных ядрах", "P コアで実行中", "성능 코어에서 실행 중", "正在性能核上运行" } },
            { "OptDetail", new[] {
                "StarCraft II is running on {0} P-cores ({1} threads), clear of the E-cores. GL HF.",
                "StarCraft II se ejecuta en {0} núcleos P ({1} hilos), lejos de los núcleos E. GL HF.",
                "O StarCraft II está rodando em {0} núcleos P ({1} threads), longe dos núcleos E. GL HF.",
                "StarCraft II läuft auf {0} P-Kernen ({1} Threads), weg von den E-Kernen. GL HF.",
                "StarCraft II tourne sur {0} cœurs P ({1} threads), à l'écart des cœurs E. GL HF.",
                "StarCraft II gira su {0} core P ({1} thread), lontano dai core E. GL HF.",
                "StarCraft II работает на P-ядрах (ядер: {0}, потоков: {1}) и не использует E-ядра. GL HF.",
                "StarCraft II は {0} 個の P コア（{1} スレッド）で動作中。E コアは使っていません。GL HF.",
                "StarCraft II가 P 코어 {0}개({1}스레드)에서 실행 중이며 E 코어는 쓰지 않습니다. GL HF.",
                "StarCraft II 正在 {0} 个性能核（{1} 线程）上运行，避开了能效核。GL HF." } },
            { "Since", new[] { "Since {0}  ·  PID {1}", "Desde las {0}  ·  PID {1}", "Desde {0}  ·  PID {1}", "Seit {0}  ·  PID {1}", "Depuis {0}  ·  PID {1}", "Dalle {0}  ·  PID {1}", "С {0}  ·  PID {1}", "{0} から  ·  PID {1}", "{0}부터  ·  PID {1}", "自 {0} 起  ·  PID {1}" } },
            { "GG", new[] { "Good game", "Buena partida", "Boa partida", "Gutes Spiel", "Bien joué", "Bella partita", "Хорошая игра", "ナイスゲーム", "좋은 게임이었어요", "打得不错" } },
            { "GGDetail", new[] {
                "Ready for the next one. Launch StarCraft II again and it goes straight to your P-cores.",
                "Listo para la siguiente. Abre StarCraft II de nuevo y va directo a tus núcleos P.",
                "Pronto para a próxima. Abra o StarCraft II de novo e ele vai direto para os núcleos P.",
                "Bereit für die nächste Runde. Starte StarCraft II erneut, und es landet direkt auf deinen P-Kernen.",
                "Prêt pour la suivante. Relancez StarCraft II et il ira directement sur vos cœurs P.",
                "Pronto per la prossima. Riavvia StarCraft II e andrà subito sui core P.",
                "Готово к следующей. Запустите StarCraft II снова — он сразу перейдёт на P-ядра.",
                "次の試合も準備OK。StarCraft II を起動すると、すぐに P コアで動きます。",
                "다음 게임도 준비됐어요. StarCraft II를 다시 실행하면 바로 P 코어로 옮겨집니다.",
                "已为下一局做好准备。再次启动 StarCraft II，它会直接运行在性能核上。" } },
            { "GGLeaving", new[] {
                "StarCraft II closed, so the optimizer is stepping out too. See you next match.",
                "StarCraft II se cerró, así que el optimizador también se va. Nos vemos en la próxima partida.",
                "O StarCraft II fechou, então o otimizador também vai sair. Até a próxima partida.",
                "StarCraft II wurde beendet, also verabschiedet sich auch der Optimierer. Bis zum nächsten Match.",
                "StarCraft II est fermé, l'optimiseur s'en va aussi. À la prochaine partie.",
                "StarCraft II è stato chiuso, quindi anche l'ottimizzatore esce. Alla prossima partita.",
                "StarCraft II закрыт, поэтому оптимизатор тоже завершает работу. До следующего матча.",
                "StarCraft II が終了したので、最適化ツールも終了します。また次の試合で。",
                "StarCraft II가 종료되어 최적화 도구도 함께 종료합니다. 다음 게임에서 만나요.",
                "StarCraft II 已关闭，优化器也随之退出。下一局见。" } },
            { "GGNotify", new[] {
                "StarCraft II closed, so SC2 Optimizer closed too. See you next match.",
                "StarCraft II se cerró y SC2 Optimizer también. Nos vemos en la próxima partida.",
                "O StarCraft II fechou e o SC2 Optimizer também. Até a próxima partida.",
                "StarCraft II wurde beendet, SC2 Optimizer auch. Bis zum nächsten Match.",
                "StarCraft II est fermé, SC2 Optimizer aussi. À la prochaine partie.",
                "StarCraft II è stato chiuso e anche SC2 Optimizer. Alla prossima partita.",
                "StarCraft II закрыт, SC2 Optimizer тоже. До следующего матча.",
                "StarCraft II が終了したので、SC2 Optimizer も終了しました。また次の試合で。",
                "StarCraft II가 종료되어 SC2 Optimizer도 종료했습니다. 다음 게임에서 만나요.",
                "StarCraft II 已关闭，SC2 Optimizer 也已退出。下一局见。" } },
            { "Ready", new[] { "Ready when you are", "Listo cuando tú lo estés", "Pronto quando você estiver", "Bereit, wenn du es bist", "Prêt quand vous l'êtes", "Pronto quando lo sei tu", "Готово к запуску", "準備完了", "준비 완료", "随时就绪" } },
            { "ReadyDetail", new[] {
                "Launch StarCraft II and it moves to your performance cores the moment it starts.",
                "Abre StarCraft II y pasará a tus núcleos de rendimiento en cuanto arranque.",
                "Abra o StarCraft II e ele vai para os núcleos de desempenho assim que iniciar.",
                "Starte StarCraft II, und es wechselt beim Start sofort auf deine Performance-Kerne.",
                "Lancez StarCraft II : il passe sur vos cœurs performance dès son démarrage.",
                "Avvia StarCraft II e passerà ai core ad alte prestazioni appena parte.",
                "Запустите StarCraft II — он сразу перейдёт на производительные ядра.",
                "StarCraft II を起動すると、その瞬間に P コアへ移動します。",
                "StarCraft II를 실행하면 시작하는 즉시 성능 코어로 옮겨집니다.",
                "启动 StarCraft II，它一开始运行就会移到性能核上。" } },
            { "Watching", new[] { "Watching for SC2_x64.exe", "Esperando SC2_x64.exe", "Aguardando SC2_x64.exe", "Wartet auf SC2_x64.exe", "En attente de SC2_x64.exe", "In attesa di SC2_x64.exe", "Ожидание SC2_x64.exe", "SC2_x64.exe を待機中", "SC2_x64.exe 대기 중", "正在等待 SC2_x64.exe" } },
            { "NoneTitle", new[] { "Nothing to tune here", "Nada que ajustar aquí", "Nada para ajustar aqui", "Hier gibt es nichts zu optimieren", "Rien à régler ici", "Niente da ottimizzare qui", "Здесь нечего настраивать", "調整は不要です", "조정할 것이 없어요", "无需调整" } },
            { "NoneDetail", new[] {
                "Every core in this processor is a performance core, so Windows already gives StarCraft II the best ones. We're leaving it alone.",
                "Todos los núcleos de este procesador son de rendimiento, así que Windows ya le da a StarCraft II los mejores. No tocamos nada.",
                "Todos os núcleos deste processador são de desempenho, então o Windows já dá os melhores ao StarCraft II. Não vamos mexer em nada.",
                "Alle Kerne dieses Prozessors sind Performance-Kerne, Windows gibt StarCraft II also schon die besten. Wir lassen alles, wie es ist.",
                "Tous les cœurs de ce processeur sont des cœurs performance : Windows donne déjà les meilleurs à StarCraft II. On n'y touche pas.",
                "Tutti i core di questo processore sono ad alte prestazioni, quindi Windows dà già i migliori a StarCraft II. Non tocchiamo nulla.",
                "Все ядра этого процессора производительные, так что Windows уже даёт StarCraft II лучшие. Ничего не меняем.",
                "このプロセッサーのコアはすべて P コアなので、Windows がすでに最適なコアを StarCraft II に割り当てています。何も変更しません。",
                "이 프로세서의 모든 코어가 성능 코어라서 Windows가 이미 StarCraft II에 가장 좋은 코어를 주고 있어요. 그대로 둡니다.",
                "这颗处理器的所有核心都是性能核，Windows 已经把最好的核心分给了 StarCraft II。我们不做任何改动。" } },
            { "BlockedTitle", new[] { "Windows didn't let us in", "Windows no nos dejó entrar", "O Windows não deixou a gente entrar", "Windows hat uns nicht reingelassen", "Windows ne nous a pas laissés faire", "Windows non ci ha fatto entrare", "Windows не дал доступа", "Windows にブロックされました", "Windows가 접근을 막았어요", "Windows 拒绝了访问" } },
            { "BlockedDetail", new[] {
                "StarCraft II seems to run as administrator and the optimizer doesn't. That's a permissions mismatch, not something you did. Restart as administrator and it'll pick the game up right away.",
                "Parece que StarCraft II se ejecuta como administrador y el optimizador no. Es un problema de permisos, no algo que hayas hecho tú. Reinicia como administrador y detectará el juego al instante.",
                "Parece que o StarCraft II está rodando como administrador e o otimizador não. É uma diferença de permissões, não algo que você fez. Reinicie como administrador e ele pega o jogo na hora.",
                "StarCraft II läuft anscheinend als Administrator, der Optimierer aber nicht. Das ist ein Rechteproblem, nicht dein Fehler. Starte als Administrator neu, dann übernimmt er das Spiel sofort.",
                "StarCraft II semble tourner en administrateur, mais pas l'optimiseur. C'est une différence de droits, pas une erreur de votre part. Redémarrez en administrateur et il prendra le jeu en charge aussitôt.",
                "Sembra che StarCraft II sia avviato come amministratore e l'ottimizzatore no. È una differenza di permessi, non un tuo errore. Riavvia come amministratore e prenderà subito il gioco.",
                "Похоже, StarCraft II запущен от имени администратора, а оптимизатор — нет. Это разница в правах, вы ничего не сделали не так. Перезапустите от имени администратора, и он сразу подхватит игру.",
                "StarCraft II が管理者として実行されていて、最適化ツールはそうではないようです。権限の違いによるもので、あなたの操作のせいではありません。管理者として再起動すれば、すぐにゲームを検出します。",
                "StarCraft II는 관리자 권한으로, 최적화 도구는 일반 권한으로 실행 중인 것 같아요. 권한 차이 때문이지 사용자 잘못이 아닙니다. 관리자 권한으로 다시 시작하면 바로 게임을 잡아냅니다.",
                "StarCraft II 似乎以管理员身份运行，而优化器没有。这是权限不一致，不是你的操作问题。以管理员身份重启后，它会立即接管游戏。" } },
            { "Paused", new[] { "Paused", "En pausa", "Pausado", "Pausiert", "En pause", "In pausa", "Приостановлено", "一時停止中", "일시 중지됨", "已暂停" } },
            { "PausedRunning", new[] {
                "StarCraft II is running with Windows' default scheduling. Switch the optimizer on to move it to your P-cores now.",
                "StarCraft II usa la planificación predeterminada de Windows. Activa el optimizador para pasarlo ahora a tus núcleos P.",
                "O StarCraft II está usando o agendamento padrão do Windows. Ligue o otimizador para levá-lo agora aos núcleos P.",
                "StarCraft II läuft mit der Standardplanung von Windows. Schalte den Optimierer ein, um es jetzt auf deine P-Kerne zu holen.",
                "StarCraft II utilise la planification par défaut de Windows. Activez l'optimiseur pour le placer maintenant sur vos cœurs P.",
                "StarCraft II usa la pianificazione predefinita di Windows. Attiva l'ottimizzatore per spostarlo ora sui core P.",
                "StarCraft II работает с планированием Windows по умолчанию. Включите оптимизатор, чтобы перевести его на P-ядра прямо сейчас.",
                "StarCraft II は Windows の標準スケジューリングで動作中です。最適化をオンにすると、今すぐ P コアへ移します。",
                "StarCraft II가 Windows 기본 스케줄링으로 실행 중입니다. 최적화를 켜면 지금 바로 P 코어로 옮깁니다.",
                "StarCraft II 正在使用 Windows 默认调度。打开优化即可立即把它移到性能核上。" } },
            { "PausedIdle", new[] {
                "StarCraft II will use Windows' default scheduling. Switch the optimizer on whenever you want your P-cores back.",
                "StarCraft II usará la planificación predeterminada de Windows. Activa el optimizador cuando quieras volver a tus núcleos P.",
                "O StarCraft II vai usar o agendamento padrão do Windows. Ligue o otimizador quando quiser os núcleos P de volta.",
                "StarCraft II nutzt die Standardplanung von Windows. Schalte den Optimierer ein, wann immer du deine P-Kerne zurückwillst.",
                "StarCraft II utilisera la planification par défaut de Windows. Activez l'optimiseur quand vous voulez retrouver vos cœurs P.",
                "StarCraft II userà la pianificazione predefinita di Windows. Attiva l'ottimizzatore quando vuoi tornare ai core P.",
                "StarCraft II будет использовать планирование Windows по умолчанию. Включите оптимизатор, когда захотите вернуть P-ядра.",
                "StarCraft II は Windows の標準スケジューリングを使います。P コアに戻したいときは最適化をオンにしてください。",
                "StarCraft II는 Windows 기본 스케줄링을 사용합니다. P 코어로 돌아가고 싶을 때 최적화를 켜세요.",
                "StarCraft II 将使用 Windows 默认调度。想回到性能核时，随时打开优化即可。" } },

            // ---------------------------------------------------------------- settings card
            { "Optimizer", new[] { "Optimizer", "Optimizador", "Otimizador", "Optimierer", "Optimiseur", "Ottimizzatore", "Оптимизатор", "最適化", "최적화", "优化" } },
            { "OptimizerSub", new[] {
                "Keep StarCraft II on the performance cores",
                "Mantén StarCraft II en los núcleos de rendimiento",
                "Mantém o StarCraft II nos núcleos de desempenho",
                "Hält StarCraft II auf den Performance-Kernen",
                "Garde StarCraft II sur les cœurs performance",
                "Tiene StarCraft II sui core ad alte prestazioni",
                "Держит StarCraft II на производительных ядрах",
                "StarCraft II を P コアで実行し続けます",
                "StarCraft II를 성능 코어에서 실행합니다",
                "让 StarCraft II 始终运行在性能核上" } },
            { "On", new[] { "On", "Activado", "Ativado", "Ein", "Activé", "Attivato", "Вкл.", "オン", "켬", "开" } },
            { "Off", new[] { "Off", "Desactivado", "Desativado", "Aus", "Désactivé", "Disattivato", "Выкл.", "オフ", "끔", "关" } },
            { "AfterTitle", new[] { "When the game closes", "Al cerrar el juego", "Quando o jogo fechar", "Wenn das Spiel endet", "À la fermeture du jeu", "Alla chiusura del gioco", "Когда игра закрыта", "ゲーム終了時", "게임을 종료하면", "游戏关闭时" } },
            { "AfterSub", new[] { "Stay ready, or step out", "Seguir listo o salir", "Ficar a postos ou sair", "Bereit bleiben oder beenden", "Rester prêt ou partir", "Resta pronto o esci", "Остаться наготове или выйти", "待機を続けるか終了するか", "대기하거나 함께 종료", "继续待命或一起退出" } },
            { "KeepOpen", new[] { "Keep open", "Mantener", "Manter aberto", "Geöffnet lassen", "Rester ouvert", "Resta aperto", "Оставить", "開いたまま", "유지", "保持打开" } },
            { "CloseApp", new[] { "Close app", "Cerrar app", "Fechar app", "App beenden", "Fermer l'app", "Chiudi app", "Закрыть", "アプリを閉じる", "앱 종료", "关闭应用" } },
            { "StartTitle", new[] { "Start with Windows", "Iniciar con Windows", "Iniciar com o Windows", "Mit Windows starten", "Lancer avec Windows", "Avvia con Windows", "Запускать вместе с Windows", "Windows と同時に起動", "Windows 시작 시 실행", "随 Windows 启动" } },
            { "StartSub", new[] {
                "Opens quietly in the tray when you sign in",
                "Se abre en silencio en la bandeja al iniciar sesión",
                "Abre discretamente na bandeja quando você entra",
                "Startet unauffällig im Infobereich, wenn du dich anmeldest",
                "S'ouvre discrètement dans la zone de notification à la connexion",
                "Si apre in silenzio nell'area di notifica all'accesso",
                "Тихо запускается в трее при входе в систему",
                "サインイン時にトレイで静かに起動します",
                "로그인하면 트레이에서 조용히 실행됩니다",
                "登录时在托盘中静默启动" } },
            { "StartBlocked", new[] {
                "Turned off in Settings › Apps › Startup. Switch it on there first.",
                "Desactivado en Configuración › Aplicaciones › Inicio. Actívalo allí primero.",
                "Desativado em Configurações › Aplicativos › Inicialização. Ative por lá primeiro.",
                "In Einstellungen › Apps › Autostart deaktiviert. Schalte es zuerst dort ein.",
                "Désactivé dans Paramètres › Applications › Démarrage. Activez-le d'abord là-bas.",
                "Disattivato in Impostazioni › App › Avvio. Attivalo prima da lì.",
                "Отключено в Параметры › Приложения › Автозагрузка. Сначала включите его там.",
                "設定 › アプリ › スタートアップでオフになっています。先にそちらでオンにしてください。",
                "설정 › 앱 › 시작 프로그램에서 꺼져 있어요. 먼저 그곳에서 켜 주세요.",
                "已在“设置 › 应用 › 启动”中关闭。请先在那里打开。" } },
            { "StartPolicy", new[] {
                "Your organization manages this setting.",
                "Tu organización administra esta opción.",
                "Sua organização gerencia esta configuração.",
                "Diese Einstellung wird von deiner Organisation verwaltet.",
                "Ce paramètre est géré par votre organisation.",
                "Questa impostazione è gestita dalla tua organizzazione.",
                "Этим параметром управляет ваша организация.",
                "この設定は組織によって管理されています。",
                "이 설정은 조직에서 관리합니다.",
                "此设置由你的组织管理。" } },

            // ---------------------------------------------------------------- footer
            { "FreeOss", new[] { "Free and open source", "Gratis y de código abierto", "Gratuito e de código aberto", "Kostenlos und quelloffen", "Gratuit et open source", "Gratuito e open source", "Бесплатно и с открытым кодом", "無料・オープンソース", "무료 오픈 소스", "免费且开源" } },
            { "GitHubTip", new[] { "Source code, releases and issues", "Código fuente, versiones e incidencias", "Código-fonte, versões e problemas", "Quellcode, Versionen und Issues", "Code source, versions et tickets", "Codice sorgente, versioni e segnalazioni", "Исходный код, релизы и задачи", "ソースコード、リリース、Issue", "소스 코드, 릴리스, 이슈", "源代码、版本和问题反馈" } },

            // ---------------------------------------------------------------- tray
            { "TrayOpen", new[] { "Open SC2 Optimizer", "Abrir SC2 Optimizer", "Abrir o SC2 Optimizer", "SC2 Optimizer öffnen", "Ouvrir SC2 Optimizer", "Apri SC2 Optimizer", "Открыть SC2 Optimizer", "SC2 Optimizer を開く", "SC2 Optimizer 열기", "打开 SC2 Optimizer" } },
            { "TrayDonate", new[] { "Donate…", "Donar…", "Doar…", "Spenden…", "Faire un don…", "Dona…", "Поддержать…", "寄付…", "후원하기…", "捐赠…" } },
            { "TrayQuit", new[] { "Quit", "Salir", "Sair", "Beenden", "Quitter", "Esci", "Выйти", "終了", "종료", "退出" } },
            { "TrayOff", new[] { "Turn optimizer off", "Desactivar optimizador", "Desligar otimizador", "Optimierer ausschalten", "Désactiver l'optimiseur", "Disattiva ottimizzatore", "Выключить оптимизатор", "最適化をオフ", "최적화 끄기", "关闭优化" } },
            { "TrayOn", new[] { "Turn optimizer on", "Activar optimizador", "Ligar otimizador", "Optimierer einschalten", "Activer l'optimiseur", "Attiva ottimizzatore", "Включить оптимизатор", "最適化をオン", "최적화 켜기", "打开优化" } },
            { "TrayOptimized", new[] { "StarCraft II on P-cores", "StarCraft II en núcleos P", "StarCraft II nos núcleos P", "StarCraft II auf P-Kernen", "StarCraft II sur cœurs P", "StarCraft II sui core P", "StarCraft II на P-ядрах", "StarCraft II は P コアで実行中", "StarCraft II: P 코어에서 실행 중", "StarCraft II 在性能核上" } },
            { "TrayWaiting", new[] { "Waiting for StarCraft II", "Esperando StarCraft II", "Aguardando o StarCraft II", "Wartet auf StarCraft II", "En attente de StarCraft II", "In attesa di StarCraft II", "Ожидание StarCraft II", "StarCraft II を待機中", "StarCraft II 대기 중", "正在等待 StarCraft II" } },
            { "TrayNothing", new[] { "Nothing to tune on this CPU", "Nada que ajustar en esta CPU", "Nada para ajustar nesta CPU", "Bei dieser CPU nichts zu tun", "Rien à régler sur ce CPU", "Niente da ottimizzare su questa CPU", "Для этого ЦП настройка не нужна", "この CPU では調整不要", "이 CPU는 조정이 필요 없음", "此 CPU 无需调整" } },
            { "TrayAdmin", new[] { "Needs administrator", "Requiere administrador", "Precisa de administrador", "Administratorrechte nötig", "Droits administrateur requis", "Servono i permessi di amministratore", "Нужны права администратора", "管理者権限が必要", "관리자 권한 필요", "需要管理员权限" } },
            { "HintTitle", new[] { "Still on watch", "Sigo vigilando", "Continuo de olho", "Weiter im Dienst", "Toujours en veille", "Sempre all'erta", "Продолжаю следить", "監視を続けます", "계속 지켜보는 중", "仍在值守" } },
            { "HintText", new[] {
                "SC2 Optimizer keeps looking after StarCraft II from here. Right-click the icon to quit.",
                "SC2 Optimizer sigue cuidando de StarCraft II desde aquí. Haz clic derecho en el icono para salir.",
                "O SC2 Optimizer continua cuidando do StarCraft II daqui. Clique com o botão direito no ícone para sair.",
                "SC2 Optimizer kümmert sich von hier aus weiter um StarCraft II. Zum Beenden mit der rechten Maustaste auf das Symbol klicken.",
                "SC2 Optimizer continue de veiller sur StarCraft II depuis ici. Clic droit sur l'icône pour quitter.",
                "SC2 Optimizer continua a occuparsi di StarCraft II da qui. Fai clic destro sull'icona per uscire.",
                "SC2 Optimizer продолжает следить за StarCraft II отсюда. Чтобы выйти, щёлкните значок правой кнопкой.",
                "SC2 Optimizer はここから StarCraft II を見守り続けます。終了するにはアイコンを右クリックしてください。",
                "SC2 Optimizer가 여기서 계속 StarCraft II를 관리합니다. 종료하려면 아이콘을 마우스 오른쪽 버튼으로 클릭하세요.",
                "SC2 Optimizer 会在这里继续照看 StarCraft II。右键单击图标即可退出。" } },
        };
    }
}
