using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using SC2Optimizer.Core;

namespace SC2Optimizer
{
    /// <summary>
    /// The only window. Motion follows the state the player is in:
    /// waiting breathes slowly (calm, nothing to do), success lands with a small spring (good news is instant),
    /// a problem arrives still and its explanation follows a beat later (room to read, no alarm).
    /// Every animation is skipped when Windows animations are turned off.
    /// </summary>
    public partial class MainWindow : Window
    {
        private const string RepoUrl = "https://github.com/rpradocamargo/sc2-optimizer";

        private bool _loading = true;
        private OptState? _shown;
        private bool _shownGame;
        private bool _goodGame;

        public MainWindow()
        {
            InitializeComponent();
            VersionText.Text = "v" + App.Version;
            SourceInitialized += (s, e) => ThemeManager.ApplyFrame(this);

            var settings = App.Current.Settings;
            EnabledSwitch.IsChecked = settings.Enabled;
            (settings.ExitWithGame ? CloseApp : KeepOpen).IsChecked = true;

            foreach (var name in Loc.Names) LanguageBox.Items.Add(name);
            LanguageBox.SelectedIndex = Loc.Index;

            ThemeManager.Changed += SyncTheme;
            _loading = false;
            SyncTheme();
            SyncStartup(Startup.GetAsync());
        }

        /// <summary>Shows what Windows says about "Start with Windows" once it answers.</summary>
        private void SyncStartup(System.Threading.Tasks.Task<Startup.Result> pending)
        {
            StartupSwitch.IsEnabled = false;
            pending.ContinueWith(t => Dispatcher.BeginInvoke(new Action(() =>
            {
                var r = t.IsFaulted ? Startup.Result.Off : t.Result;
                _loading = true;
                StartupSwitch.IsChecked = r == Startup.Result.On;
                _loading = false;
                StartupSwitch.IsEnabled = r != Startup.Result.BlockedByPolicy;
                if (r == Startup.Result.BlockedByUser) StartSub.SetResourceReference(TextBlock.TextProperty, "L.StartBlocked");
                else if (r == Startup.Result.BlockedByPolicy) StartSub.SetResourceReference(TextBlock.TextProperty, "L.StartPolicy");
                else StartSub.SetResourceReference(TextBlock.TextProperty, "L.StartSub");
            })));
        }

        private void OnStartupChanged(object sender, RoutedEventArgs e)
        {
            if (_loading) return;
            SyncStartup(Startup.SetAsync(StartupSwitch.IsChecked == true));
        }

        /// <summary>The top-bar switch mirrors the palette in use, including when it follows Windows.</summary>
        private void SyncTheme()
        {
            bool dark = ThemeManager.IsDark;
            _loading = true;
            ThemeToggle.IsChecked = dark;
            _loading = false;
            ThemeLabel.Text = Loc.T(dark ? "DarkTheme" : "LightTheme");
            MoonIcon.SetResourceReference(TextBlock.ForegroundProperty, dark ? "Accent" : "Faint");
            SunIcon.SetResourceReference(TextBlock.ForegroundProperty, dark ? "Faint" : "Accent");
        }

        private static bool Motion { get { return SystemParameters.ClientAreaAnimation; } }

        // ------------------------------------------------------------------ state → screen

        public void Render()
        {
            var o = App.Current.Optimizer;
            var cpu = o.Cpu;
            if (o.State != OptState.Waiting) _goodGame = false;

            Language = System.Windows.Markup.XmlLanguage.GetLanguage(Loc.Code);  // right CJK glyphs and date formats
            if (LanguageBox.SelectedIndex != Loc.Index) { _loading = true; LanguageBox.SelectedIndex = Loc.Index; _loading = false; }
            CpuModel.Text = string.IsNullOrEmpty(cpu.Model) ? Loc.T("YourCpu") : cpu.Model;
            CpuSummary.Text = cpu.Summary;
            CpuPCores.Text = cpu.IsHybrid ? Loc.F("PCores", cpu.PerformanceRange) : Loc.T("NoECores");
            SyncTheme();

            string title, detail, meta = "", icon;
            string ring = "Accent";
            bool filled = false, breathe = false;

            switch (o.State)
            {
                case OptState.Optimized:
                    title = Loc.T("OptTitle");
                    detail = Loc.F("OptDetail", cpu.PerformanceCores, cpu.PerformanceLogical.Count);
                    meta = Loc.F("Since", o.Since.ToString("t", Culture), o.GamePid);
                    icon = ""; filled = true;
                    break;

                case OptState.Waiting:
                    if (_goodGame)
                    {
                        title = Loc.T("GG");
                        detail = Loc.T("GGDetail");
                    }
                    else
                    {
                        title = Loc.T("Ready");
                        detail = Loc.T("ReadyDetail");
                    }
                    meta = Loc.T("Watching");
                    icon = ""; breathe = true;
                    break;

                case OptState.NothingToTune:
                    title = Loc.T("NoneTitle");
                    detail = Loc.T("NoneDetail");
                    icon = ""; ring = "Calm";
                    break;

                case OptState.Blocked:
                    title = Loc.T("BlockedTitle");
                    detail = Loc.T("BlockedDetail");
                    meta = o.Error;
                    icon = ""; ring = "Warn";
                    break;

                default: // Paused
                    title = Loc.T("Paused");
                    detail = Loc.T(o.GameRunning ? "PausedRunning" : "PausedIdle");
                    icon = ""; ring = "Faint";
                    break;
            }

            bool changed = _shown != o.State || _shownGame != o.GameRunning;
            StatusTitle.Text = title;
            StatusDetail.Text = detail;
            StatusMeta.Text = meta ?? "";
            StatusMeta.Visibility = string.IsNullOrEmpty(meta) ? Visibility.Collapsed : Visibility.Visible;
            BlockedActions.Visibility = o.State == OptState.Blocked ? Visibility.Visible : Visibility.Collapsed;

            OrbIcon.Text = icon;
            OrbIcon.SetResourceReference(ForegroundProperty, ring);
            OrbRing.SetResourceReference(Shape_Stroke, ring);
            OrbFill.Opacity = filled ? 1 : 0;

            if (EnabledSwitch.IsChecked != App.Current.Settings.Enabled)
            {
                _loading = true;
                EnabledSwitch.IsChecked = App.Current.Settings.Enabled;
                _loading = false;
            }

            if (changed) Animate(o.State, breathe, filled, _shown == null);
            _shown = o.State;
            _shownGame = o.GameRunning;
        }

        private static readonly DependencyProperty Shape_Stroke = System.Windows.Shapes.Shape.StrokeProperty;

        /// <summary>The game just closed and we're staying open (or about to leave).</summary>
        public void ShowGoodGame(bool leaving)
        {
            _goodGame = !leaving;
            if (leaving)
            {
                StatusTitle.Text = Loc.T("GG");
                StatusDetail.Text = Loc.T("GGLeaving");
                StatusMeta.Visibility = Visibility.Collapsed;
                OrbIcon.Text = "";
                OrbRing.BeginAnimation(OpacityProperty, null);
                FadeText();
                return;
            }
            Render();
            FadeText();
        }

        private void Animate(OptState state, bool breathe, bool success, bool first)
        {
            // stop whatever the previous state was doing
            OrbRing.BeginAnimation(OpacityProperty, null);
            OrbRing.Opacity = 1;
            OrbGlow.BeginAnimation(OpacityProperty, null);
            OrbGlow.Opacity = success ? 1 : 0;
            OrbScale.BeginAnimation(ScaleTransform.ScaleXProperty, null);
            OrbScale.BeginAnimation(ScaleTransform.ScaleYProperty, null);

            if (!Motion || first && !breathe) return;

            if (!first) FadeText(state == OptState.Blocked ? 350 : 0);

            if (breathe)
            {
                // slow, even breathing: present, not busy
                var b = new DoubleAnimation(1.0, 0.35, TimeSpan.FromMilliseconds(1600))
                {
                    AutoReverse = true,
                    RepeatBehavior = RepeatBehavior.Forever,
                    EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut },
                };
                OrbRing.BeginAnimation(OpacityProperty, b);
            }
            else if (success && !first)
            {
                // the "locked in" moment: a small, confident spring and a glow that settles
                var pop = new DoubleAnimation(0.86, 1.0, TimeSpan.FromMilliseconds(460))
                {
                    EasingFunction = new BackEase { EasingMode = EasingMode.EaseOut, Amplitude = 0.45 },
                };
                OrbScale.BeginAnimation(ScaleTransform.ScaleXProperty, pop);
                OrbScale.BeginAnimation(ScaleTransform.ScaleYProperty, pop);
                OrbGlow.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(600))
                {
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
                });
            }
        }

        /// <summary>New words settle in with a short fade and a 4 px rise. A delay gives bad news a beat before the explanation.</summary>
        private void FadeText(int delayMs = 0)
        {
            if (!Motion) return;
            var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
            var begin = TimeSpan.FromMilliseconds(delayMs);
            var detailFade = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(220)) { EasingFunction = ease, BeginTime = begin };
            StatusTitle.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(180)) { EasingFunction = ease });
            StatusDetail.BeginAnimation(OpacityProperty, detailFade);
            BlockedActions.BeginAnimation(OpacityProperty, detailFade);
            TextShift.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(4, 0, TimeSpan.FromMilliseconds(240)) { EasingFunction = ease });
        }

        // ------------------------------------------------------------------ choices

        private void OnEnabledChanged(object sender, RoutedEventArgs e)
        {
            if (_loading) return;
            App.Current.SetEnabled(EnabledSwitch.IsChecked == true);
        }

        private void OnAfterChanged(object sender, RoutedEventArgs e)
        {
            if (_loading) return;
            App.Current.Settings.ExitWithGame = CloseApp.IsChecked == true;
            App.Current.Settings.Save();
        }

        private void OnThemeToggled(object sender, RoutedEventArgs e)
        {
            if (_loading) return;
            SetTheme(ThemeToggle.IsChecked == true ? ThemeMode.Dark : ThemeMode.Light);
        }

        private void OnThemeIconDark(object sender, System.Windows.Input.MouseButtonEventArgs e) { SetTheme(ThemeMode.Dark); }
        private void OnThemeIconLight(object sender, System.Windows.Input.MouseButtonEventArgs e) { SetTheme(ThemeMode.Light); }

        private void SetTheme(ThemeMode mode)
        {
            App.Current.Settings.Theme = mode;
            App.Current.Settings.Save();
            ThemeManager.Apply(mode);
        }

        private void OnLanguageChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (_loading || LanguageBox.SelectedIndex < 0) return;
            string code = Loc.Codes[LanguageBox.SelectedIndex];
            if (code == Loc.Code) return;
            App.Current.Settings.Language = code;
            App.Current.Settings.Save();
            Loc.Apply(code);
            FadeText();
        }

        private static System.Globalization.CultureInfo Culture
        {
            get
            {
                try { return System.Globalization.CultureInfo.GetCultureInfo(Loc.Code); }
                catch { return System.Globalization.CultureInfo.CurrentCulture; }
            }
        }

        private void OnRetry(object sender, RoutedEventArgs e) { App.Current.Optimizer.Retry(); }
        private void OnRestartAdmin(object sender, RoutedEventArgs e) { App.Current.RestartAsAdmin(); }

        private void OnGitHub(object sender, RoutedEventArgs e) { OpenUrl(RepoUrl); }
        private void OnDonate(object sender, RoutedEventArgs e) { OpenUrl(App.DonateUrl); }

        public static void OpenUrl(string url)
        {
            try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); } catch { }
        }

        // ------------------------------------------------------------------ screenshots

        public void SaveShot(string file)
        {
            var root = (FrameworkElement)Content;
            const double scale = 2.0;
            var rtb = new RenderTargetBitmap((int)(root.ActualWidth * scale), (int)(root.ActualHeight * scale), 96 * scale, 96 * scale, PixelFormats.Pbgra32);
            var dv = new DrawingVisual();
            using (var dc = dv.RenderOpen())
            {
                dc.DrawRectangle((Brush)FindResource("Bg"), null, new Rect(0, 0, root.ActualWidth, root.ActualHeight));
                dc.DrawRectangle(new VisualBrush(root), null, new Rect(0, 0, root.ActualWidth, root.ActualHeight));
            }
            rtb.Render(dv);
            var enc = new PngBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(rtb));
            using (var fs = System.IO.File.Create(file)) enc.Save(fs);
        }

        // ------------------------------------------------------------------ window

        private void OnMinimize(object sender, RoutedEventArgs e) { WindowState = WindowState.Minimized; }
        private void OnClose(object sender, RoutedEventArgs e) { Close(); }

        /// <summary>Closing hides to the tray, so the game is still looked after. Quit lives in the tray menu.</summary>
        protected override void OnClosing(CancelEventArgs e)
        {
            if (App.Quitting) return;
            e.Cancel = true;
            Hide();
            var s = App.Current.Settings;
            if (!s.TrayHintShown)
            {
                s.TrayHintShown = true;
                s.Save();
                App.Current.Tray.Notify(Loc.T("HintTitle"), Loc.T("HintText"));
            }
        }
    }
}
