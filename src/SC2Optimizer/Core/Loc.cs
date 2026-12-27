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
                "Close to the tray",
                "Cerrar a la bandeja",
                "Fechar para a bandeja",
                "In den Infobereich schließen",
                "Fermer dans la zone de notification",
                "Chiudi nell'area di notifica",
                "Свернуть в трей",
                "トレイに閉じる",
                "트레이로 닫기",
                "关闭到托盘" } },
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
                "Donate with PayPal",
                "Donar con PayPal",
                "Doar pelo PayPal",
                "Mit PayPal spenden",
                "Faire un don avec PayPal",
                "Dona con PayPal",
                "Поддержать через PayPal",
                "PayPal で寄付",
                "PayPal로 후원하기",
                "通过 PayPal 捐赠" } },

            // ---------------------------------------------------------------- hero card
            { "RestartAdmin", new[] { "Restart as administrator", "Reiniciar como administrador", "Reiniciar como administrador", "Als Administrator neu starten", "Redémarrer en administrateur", "Riavvia come amministratore", "Перезапустить от имени администратора", "管理者として再起動", "관리자 권한으로 다시 시작", "以管理员身份重启" } },
            { "Cores", new[] {
                "{0} performance cores, {1} efficiency cores",
                "{0} núcleos de rendimiento, {1} núcleos de eficiencia",
                "{0} núcleos de desempenho, {1} núcleos de eficiência",
                "{0} Performance-Kerne, {1} Effizienz-Kerne",
                "{0} cœurs performance, {1} cœurs efficacité",
                "{0} core ad alte prestazioni, {1} core ad alta efficienza",
                "Производительных ядер: {0}, энергоэффективных: {1}",
                "P コア {0} 個、E コア {1} 個",
                "성능 코어 {0}개, 효율 코어 {1}개",
                "{0} 个性能核，{1} 个能效核" } },

            // ---------------------------------------------------------------- status
            { "OptTitle", new[] {
                "StarCraft II is on the performance\u00A0cores",
                "StarCraft II está en los núcleos\u00A0de\u00A0rendimiento",
                "O StarCraft II está nos núcleos\u00A0de\u00A0desempenho",
                "StarCraft II läuft auf den Performance-Kernen",
                "StarCraft II tourne sur les cœurs\u00A0performance",
                "StarCraft II è sui core\u00A0ad\u00A0alte\u00A0prestazioni",
                "StarCraft II на производительных\u00A0ядрах",
                "StarCraft II は P コアで実行中",
                "StarCraft II가 성능 코어에서 실행 중",
                "StarCraft II 正在性能核上运行" } },
            { "ExitNotify", new[] {
                "StarCraft II closed, so SC2 Optimizer closed too.",
                "StarCraft II se cerró y SC2 Optimizer también.",
                "O StarCraft II fechou e o SC2 Optimizer também.",
                "StarCraft II wurde beendet, SC2 Optimizer auch.",
                "StarCraft II est fermé, SC2 Optimizer aussi.",
                "StarCraft II è stato chiuso e anche SC2 Optimizer.",
                "StarCraft II закрыт, SC2 Optimizer тоже.",
                "StarCraft II が終了したので、SC2 Optimizer も終了しました。",
                "StarCraft II가 종료되어 SC2 Optimizer도 종료했습니다.",
                "StarCraft II 已关闭，SC2 Optimizer 也已退出。" } },
            { "NoneTitle", new[] {
                "No changes needed",
                "No hace falta ningún cambio",
                "Nenhuma mudança necessária",
                "Keine Änderung nötig",
                "Aucun changement nécessaire",
                "Nessuna modifica necessaria",
                "Изменения не нужны",
                "変更は不要です",
                "변경할 필요 없음",
                "无需更改" } },
            { "NoneDetail", new[] {
                "Every core in this processor is a performance core.",
                "Todos los núcleos de este procesador son de rendimiento.",
                "Todos os núcleos deste processador são de desempenho.",
                "Alle Kerne dieses Prozessors sind Performance-Kerne.",
                "Tous les cœurs de ce processeur sont des cœurs performance.",
                "Tutti i core di questo processore sono ad alte prestazioni.",
                "Все ядра этого процессора производительные.",
                "このプロセッサーのコアはすべて P コアです。",
                "이 프로세서의 모든 코어가 성능 코어입니다.",
                "此处理器的所有核心都是性能核。" } },
            { "BlockedTitle", new[] {
                "Windows blocked the change",
                "Windows bloqueó el cambio",
                "O Windows bloqueou a mudança",
                "Windows hat die Änderung blockiert",
                "Windows a bloqué la modification",
                "Windows ha bloccato la modifica",
                "Windows заблокировала изменение",
                "Windows が変更をブロックしました",
                "Windows가 변경을 차단함",
                "Windows 阻止了更改" } },
            { "BlockedDetail", new[] {
                "StarCraft II may be running as administrator.",
                "Es posible que StarCraft II se ejecute como administrador.",
                "O StarCraft II pode estar rodando como administrador.",
                "StarCraft II läuft möglicherweise als Administrator.",
                "StarCraft II est peut-être lancé en administrateur.",
                "StarCraft II potrebbe essere avviato come amministratore.",
                "Возможно, StarCraft II запущен от имени администратора.",
                "StarCraft II が管理者として実行されている可能性があります。",
                "StarCraft II가 관리자 권한으로 실행 중일 수 있음",
                "StarCraft II 可能正以管理员身份运行。" } },
            { "Paused", new[] { "Paused", "En pausa", "Pausado", "Pausiert", "En pause", "In pausa", "Приостановлено", "一時停止中", "일시 중지됨", "已暂停" } },

            // ---------------------------------------------------------------- settings card
            { "Keep", new[] {
                "Keep StarCraft II on the performance cores",
                "Mantener StarCraft II en los núcleos de rendimiento",
                "Manter o StarCraft II nos núcleos de desempenho",
                "StarCraft II auf den Performance-Kernen halten",
                "Garder StarCraft II sur les cœurs performance",
                "Mantieni StarCraft II sui core ad alte prestazioni",
                "Держать StarCraft II на производительных ядрах",
                "StarCraft II を P コアで実行し続ける",
                "StarCraft II를 성능 코어에서 실행",
                "让 StarCraft II 始终运行在性能核上" } },
            { "ExitTitle", new[] {
                "Close when StarCraft II closes",
                "Cerrar cuando se cierre StarCraft II",
                "Fechar quando o StarCraft II fechar",
                "Schließen, wenn StarCraft II beendet wird",
                "Fermer quand StarCraft II se ferme",
                "Chiudi quando si chiude StarCraft II",
                "Закрывать вместе со StarCraft II",
                "StarCraft II の終了時に閉じる",
                "StarCraft II가 종료되면 닫기",
                "StarCraft II 关闭时一起关闭" } },
            { "StartTitle", new[] { "Start with Windows", "Iniciar con Windows", "Iniciar com o Windows", "Mit Windows starten", "Lancer avec Windows", "Avvia con Windows", "Запускать вместе с Windows", "Windows と同時に起動", "Windows 시작 시 실행", "随 Windows 启动" } },
            { "StartSub", new[] {
                "Opens in the tray when you sign in",
                "Se abre en la bandeja al iniciar sesión",
                "Abre na bandeja quando você entra",
                "Startet im Infobereich, wenn du dich anmeldest",
                "S'ouvre dans la zone de notification à la connexion",
                "Si apre nell'area di notifica all'accesso",
                "Запускается в трее при входе в систему",
                "サインイン時にトレイで起動します",
                "로그인하면 트레이에서 실행됩니다",
                "登录时在托盘中启动" } },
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

            // ---------------------------------------------------------------- updates (GitHub build)
            { "UpdateTitle", new[] {
                "Update automatically",
                "Actualizar automáticamente",
                "Atualizar automaticamente",
                "Automatisch aktualisieren",
                "Mettre à jour automatiquement",
                "Aggiorna automaticamente",
                "Обновлять автоматически",
                "自動的に更新",
                "자동 업데이트",
                "自动更新" } },
            { "UpdateSub", new[] {
                "Installs new versions from GitHub",
                "Instala las nuevas versiones desde GitHub",
                "Instala as novas versões do GitHub",
                "Installiert neue Versionen von GitHub",
                "Installe les nouvelles versions depuis GitHub",
                "Installa le nuove versioni da GitHub",
                "Устанавливает новые версии с GitHub",
                "新しいバージョンを GitHub からインストールします",
                "GitHub에서 새 버전을 설치합니다",
                "从 GitHub 安装新版本" } },
            { "UpdateReadOnly", new[] {
                "Version {0} can't be installed in this folder. Download it from GitHub.",
                "La versión {0} no se puede instalar en esta carpeta. Descárgala desde GitHub.",
                "A versão {0} não pode ser instalada nesta pasta. Baixe pelo GitHub.",
                "Version {0} kann in diesem Ordner nicht installiert werden. Lade sie von GitHub herunter.",
                "La version {0} ne peut pas être installée dans ce dossier. Téléchargez-la depuis GitHub.",
                "La versione {0} non può essere installata in questa cartella. Scaricala da GitHub.",
                "Версию {0} нельзя установить в эту папку. Скачайте её с GitHub.",
                "バージョン {0} はこのフォルダーにインストールできません。GitHub からダウンロードしてください。",
                "이 폴더에는 버전 {0}을(를) 설치할 수 없습니다. GitHub에서 내려받으세요.",
                "版本 {0} 无法安装到此文件夹。请从 GitHub 下载。" } },
            { "Updated", new[] {
                "Updated to version {0}",
                "Actualizado a la versión {0}",
                "Atualizado para a versão {0}",
                "Auf Version {0} aktualisiert",
                "Mis à jour vers la version {0}",
                "Aggiornato alla versione {0}",
                "Обновлено до версии {0}",
                "バージョン {0} に更新しました",
                "버전 {0}(으)로 업데이트했습니다",
                "已更新到版本 {0}" } },

            // ---------------------------------------------------------------- title bar link
            { "GitHubTip", new[] {
                "Source code on GitHub",
                "Código fuente en GitHub",
                "Código-fonte no GitHub",
                "Quellcode auf GitHub",
                "Code source sur GitHub",
                "Codice sorgente su GitHub",
                "Исходный код на GitHub",
                "GitHub のソースコード",
                "GitHub 소스 코드",
                "GitHub 上的源代码" } },

            // ---------------------------------------------------------------- tray
            { "TrayOpen", new[] { "Open SC2 Optimizer", "Abrir SC2 Optimizer", "Abrir o SC2 Optimizer", "SC2 Optimizer öffnen", "Ouvrir SC2 Optimizer", "Apri SC2 Optimizer", "Открыть SC2 Optimizer", "SC2 Optimizer を開く", "SC2 Optimizer 열기", "打开 SC2 Optimizer" } },
            { "TrayDonate", new[] { "Donate…", "Donar…", "Doar…", "Spenden…", "Faire un don…", "Dona…", "Поддержать…", "寄付…", "후원하기…", "捐赠…" } },
            { "TrayQuit", new[] { "Quit", "Salir", "Sair", "Beenden", "Quitter", "Esci", "Выйти", "終了", "종료", "退出" } },
            { "TrayOff", new[] { "Turn optimizer off", "Desactivar optimizador", "Desligar otimizador", "Optimierer ausschalten", "Désactiver l'optimiseur", "Disattiva ottimizzatore", "Выключить оптимизатор", "最適化をオフ", "최적화 끄기", "关闭优化" } },
            { "TrayOn", new[] { "Turn optimizer on", "Activar optimizador", "Ligar otimizador", "Optimierer einschalten", "Activer l'optimiseur", "Attiva ottimizzatore", "Включить оптимизатор", "最適化をオン", "최적화 켜기", "打开优化" } },
            { "Waiting", new[] { "Waiting for StarCraft II", "Esperando StarCraft II", "Aguardando o StarCraft II", "Wartet auf StarCraft II", "En attente de StarCraft II", "In attesa di StarCraft II", "Ожидание StarCraft II", "StarCraft II を待機中", "StarCraft II 대기 중", "正在等待 StarCraft II" } },
            { "HintTitle", new[] {
                "SC2 Optimizer is still running",
                "SC2 Optimizer sigue abierto",
                "O SC2 Optimizer continua aberto",
                "SC2 Optimizer läuft weiter",
                "SC2 Optimizer est toujours ouvert",
                "SC2 Optimizer è ancora in esecuzione",
                "SC2 Optimizer продолжает работать",
                "SC2 Optimizer は実行中です",
                "SC2 Optimizer가 계속 실행 중",
                "SC2 Optimizer 仍在运行" } },
            { "HintText", new[] {
                "Right-click the tray icon to quit.",
                "Haz clic derecho en el icono de la bandeja para salir.",
                "Clique com o botão direito no ícone da bandeja para sair.",
                "Zum Beenden mit der rechten Maustaste auf das Symbol im Infobereich klicken.",
                "Clic droit sur l'icône de la zone de notification pour quitter.",
                "Fai clic destro sull'icona nell'area di notifica per uscire.",
                "Чтобы выйти, щёлкните значок в трее правой кнопкой.",
                "終了するにはトレイのアイコンを右クリックします。",
                "종료하려면 트레이 아이콘을 마우스 오른쪽 버튼으로 클릭하세요.",
                "右键单击托盘图标即可退出。" } },
        };
    }
}
