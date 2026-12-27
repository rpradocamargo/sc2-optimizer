using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Windows;
using SC2Optimizer.Core;

namespace SC2Optimizer
{
    public partial class App : Application
    {
        private const string InstanceName = "SC2Optimizer.SingleInstance.v2";
        private Mutex _mutex;
        private EventWaitHandle _showSignal;
        private bool _closing;

        public Settings Settings { get; private set; }
        public Optimizer Optimizer { get; private set; }
        public Tray Tray { get; private set; }
        /// <summary>Null in the Store build and in screenshot runs.</summary>
        public Updater Updater { get; private set; }
        public MainWindow Ui { get; private set; }

        public static new App Current { get { return (App)Application.Current; } }

        public const string DonateUrl = "https://www.paypal.com/donate/?hosted_button_id=7V8NP5HAPYMB6";

        public static string Version
        {
            get
            {
                var v = typeof(App).Assembly.GetName().Version;
                return v.Major + "." + v.Minor + "." + v.Build;
            }
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            int shot = Array.FindIndex(e.Args, a => a.Equals("--shot", StringComparison.OrdinalIgnoreCase));

            // One copy at a time: a second launch just brings the first window forward.
            // Screenshot runs skip this so they work next to a copy that is already running.
            if (shot < 0)
            {
                bool first;
                _mutex = new Mutex(true, InstanceName, out first);
                _showSignal = new EventWaitHandle(false, EventResetMode.AutoReset, InstanceName + ".Show");
                if (!first)
                {
                    _showSignal.Set();
                    Shutdown();
                    return;
                }
                var listener = new Thread(() =>
                {
                    while (_showSignal.WaitOne())
                        Dispatcher.BeginInvoke(new Action(ShowMain));
                }) { IsBackground = true };
                listener.Start();
            }

            Settings = Settings.Load();
            ThemeManager.Apply(Settings.Theme);

            // Language: the one picked in the app, otherwise Windows' display language.
            // --lang <code> overrides it for screenshot runs.
            int langArg = Array.FindIndex(e.Args, a => a.Equals("--lang", StringComparison.OrdinalIgnoreCase));
            string lang = langArg >= 0 && langArg + 1 < e.Args.Length ? e.Args[langArg + 1]
                : string.IsNullOrEmpty(Settings.Language) ? Loc.SystemCode() : Settings.Language;
            Loc.Apply(lang);

            Optimizer = new Optimizer(CpuTopology.Detect(), Settings.Enabled);
            Optimizer.GameClosed += OnGameClosed;

            // --store: screenshots of the Store build, which has no update switch.
            bool store = !Updater.Supported || e.Args.Any(a => a.Equals("--store", StringComparison.OrdinalIgnoreCase));
            Ui = new MainWindow(showUpdates: !store);
            if (shot >= 0) Ui.IsHitTestVisible = false;  // no hover or stray clicks in screenshots
            Tray = new Tray();
            Optimizer.Changed += () => { Ui.Render(); Tray.Render(); };
            Loc.Changed += () => { Ui.Render(); Tray.Render(); };
            Optimizer.Start();
            Ui.Render();
            Tray.Render();

            if (!Core.Startup.LaunchedAtSignIn(e.Args))  // at sign-in it stays in the tray
                ShowMain();

            if (!store && shot < 0)
            {
                Updater = new Updater();
                Updater.Changed += Ui.RenderUpdate;
                Updater.Start();
            }

            // --shot <file.png> [light|dark] [--lang <code>] [--store]: render the window to a PNG and exit (README / Store screenshots).
            if (shot >= 0 && shot + 1 < e.Args.Length)
            {
                string file = e.Args[shot + 1];
                if (shot + 2 < e.Args.Length)
                {
                    ThemeMode m;
                    if (Enum.TryParse(e.Args[shot + 2], true, out m)) { ThemeManager.Apply(m); Ui.Render(); }
                }
                var t = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(2.5) };
                t.Tick += (s, a) => { t.Stop(); Ui.SaveShot(file); Quit(); };
                t.Start();
            }
        }

        public void ShowMain()
        {
            if (Ui == null) return;
            Ui.Show();
            if (Ui.WindowState == WindowState.Minimized) Ui.WindowState = WindowState.Normal;
            Ui.Activate();
        }

        public void SetEnabled(bool on)
        {
            if (Settings.Enabled == on) return;
            Settings.Enabled = on;
            Settings.Save();
            Optimizer.SetEnabled(on);
            Ui.Render();
            Tray.Render();
        }

        private void OnGameClosed()
        {
            if (!Settings.ExitWithGame) return;
            _closing = true;
            // Leave the icon up long enough for Windows to show the notification.
            Ui.Hide();
            Tray.Notify(Loc.T("ExitNotify"), "SC2 Optimizer");
            var t = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(2.4) };
            t.Tick += (s, a) => { t.Stop(); Quit(); };
            t.Start();
        }

        /// <summary>Relaunch elevated, for when StarCraft II itself runs as administrator.</summary>
        public void RestartAsAdmin() { Relaunch(new ProcessStartInfo(Core.Startup.ExePath) { Verb = "runas", UseShellExecute = true }); }

        /// <summary>Moves to a freshly installed version, back in the tray. Waits while the window is open or the game is running.</summary>
        public void RestartIfIdle()
        {
            if (_closing || Ui.IsVisible || Optimizer.GameRunning) return;
            Relaunch(new ProcessStartInfo(Core.Startup.ExePath, "--tray") { UseShellExecute = false });
        }

        private void Relaunch(ProcessStartInfo next)
        {
            try
            {
                if (_mutex != null)
                {
                    _mutex.ReleaseMutex();
                    _mutex.Dispose();
                    _mutex = null;
                }
                Process.Start(next);
                Quit();
            }
            catch
            {
                // It didn't start (for example, the user said no to the UAC prompt): keep running as we were.
                bool ignored;
                if (_mutex == null) _mutex = new Mutex(true, InstanceName, out ignored);
            }
        }

        public static bool Quitting { get; private set; }

        public void Quit()
        {
            Quitting = true;
            if (Tray != null) Tray.Dispose();
            Shutdown();
        }
    }
}
