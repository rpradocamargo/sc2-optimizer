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
    /// The only window. A change of state fades its words in; moving the game to the performance cores
    /// lands with a small spring. Nothing moves while nothing happens.
    /// Every animation is skipped when Windows animations are turned off.
    /// </summary>
    public partial class MainWindow : Window
    {
        private const string RepoUrl = "https://github.com/rpradocamargo/sc2-optimizer";

        private bool _loading = true;
        private OptState? _shown;
        private bool _shownGame;

        public MainWindow(bool showUpdates)
        {
            InitializeComponent();
            AppName.ToolTip = App.Version;
            SourceInitialized += (s, e) => ThemeManager.ApplyFrame(this);

            var settings = App.Current.Settings;
            EnabledSwitch.IsChecked = settings.Enabled;
            ExitSwitch.IsChecked = settings.ExitWithGame;
            UpdateSwitch.IsChecked = settings.AutoUpdate;
            UpdateSwitch.Visibility = showUpdates ? Visibility.Visible : Visibility.Collapsed;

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
                bool blocked = r == Startup.Result.BlockedByUser || r == Startup.Result.BlockedByPolicy;
                StartNote.Visibility = blocked ? Visibility.Visible : Visibility.Collapsed;
                if (blocked) StartNote.SetResourceReference(TextBlock.TextProperty, r == Startup.Result.BlockedByUser ? "L.StartBlocked" : "L.StartPolicy");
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
            DarkLabel.Visibility = dark ? Visibility.Visible : Visibility.Hidden;
            LightLabel.Visibility = dark ? Visibility.Hidden : Visibility.Visible;
            MoonIcon.SetResourceReference(TextBlock.ForegroundProperty, dark ? "Accent" : "Faint");
            SunIcon.SetResourceReference(TextBlock.ForegroundProperty, dark ? "Faint" : "Accent");
        }

        private static bool Motion { get { return SystemParameters.ClientAreaAnimation; } }

        // ------------------------------------------------------------------ state → screen

        public void Render()
        {
            var o = App.Current.Optimizer;
            var cpu = o.Cpu;

            Language = System.Windows.Markup.XmlLanguage.GetLanguage(Loc.Code);  // right CJK glyphs and date formats
            if (LanguageBox.SelectedIndex != Loc.Index) { _loading = true; LanguageBox.SelectedIndex = Loc.Index; _loading = false; }
            SyncTheme();

            string title, detail = "", icon, tone = "Calm";
            switch (o.State)
            {
                case OptState.Optimized:
                    title = Loc.T("OptTitle");
                    icon = "\uE73E"; tone = "Accent";
                    break;

                case OptState.Waiting:
                    title = Loc.T("Waiting");
                    icon = "\uE823";
                    break;

                case OptState.NothingToTune:
                    title = Loc.T("NoneTitle");
                    detail = Loc.T("NoneDetail");
                    icon = "\uE73E";
                    break;

                case OptState.Blocked:
                    title = Loc.T("BlockedTitle");
                    detail = Loc.T("BlockedDetail");
                    icon = "\uE7BA"; tone = "Warn";
                    break;

                default: // Paused
                    title = Loc.T("Paused");
                    icon = "\uE769";
                    break;
            }

            RenderUpdate();

            bool changed = _shown != o.State || _shownGame != o.GameRunning;
            StatusTitle.Text = title;
            StatusDetail.Text = detail;
            StatusDetail.Visibility = detail.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
            StatusDetail.ToolTip = o.State == OptState.Blocked ? o.Error : null;
            RestartButton.Visibility = o.State == OptState.Blocked ? Visibility.Visible : Visibility.Collapsed;

            string cores = cpu.IsHybrid ? Loc.F("Cores", cpu.PerformanceCores, cpu.EfficiencyCores) : "";
            string about = (cpu.Model + "\n" + cores).Trim();
            Orb.ToolTip = about.Length == 0 ? null : about;

            OrbIcon.Text = icon;
            OrbIcon.SetResourceReference(ForegroundProperty, tone);
            OrbRing.SetResourceReference(Shape_Stroke, tone);
            OrbFill.Opacity = o.State == OptState.Optimized ? 1 : 0;

            if (EnabledSwitch.IsChecked != App.Current.Settings.Enabled)
            {
                _loading = true;
                EnabledSwitch.IsChecked = App.Current.Settings.Enabled;
                _loading = false;
            }

            if (changed && _shown != null) Animate(o.State);
            _shown = o.State;
            _shownGame = o.GameRunning;
        }

        /// <summary>Only speaks up when a new version can't be installed.</summary>
        public void RenderUpdate()
        {
            string version = App.Current.Updater == null ? null : App.Current.Updater.BlockedVersion;
            UpdateNote.Visibility = version == null ? Visibility.Collapsed : Visibility.Visible;
            if (version != null) UpdateNote.Text = Loc.F("UpdateReadOnly", version);
        }

        private static readonly DependencyProperty Shape_Stroke = System.Windows.Shapes.Shape.StrokeProperty;

        private void Animate(OptState state)
        {
            if (!Motion) return;
            FadeText(state == OptState.Blocked ? 350 : 0);
            if (state != OptState.Optimized) return;

            var pop = new DoubleAnimation(0.86, 1.0, TimeSpan.FromMilliseconds(460))
            {
                EasingFunction = new BackEase { EasingMode = EasingMode.EaseOut, Amplitude = 0.45 },
            };
            OrbScale.BeginAnimation(ScaleTransform.ScaleXProperty, pop);
            OrbScale.BeginAnimation(ScaleTransform.ScaleYProperty, pop);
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
            RestartButton.BeginAnimation(OpacityProperty, detailFade);
            TextShift.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(4, 0, TimeSpan.FromMilliseconds(240)) { EasingFunction = ease });
        }

        // ------------------------------------------------------------------ choices

        private void OnEnabledChanged(object sender, RoutedEventArgs e)
        {
            if (_loading) return;
            App.Current.SetEnabled(EnabledSwitch.IsChecked == true);
        }

        private void OnExitChanged(object sender, RoutedEventArgs e)
        {
            if (_loading) return;
            App.Current.Settings.ExitWithGame = ExitSwitch.IsChecked == true;
            App.Current.Settings.Save();
        }

        private void OnUpdateChanged(object sender, RoutedEventArgs e)
        {
            if (_loading) return;
            App.Current.Settings.AutoUpdate = UpdateSwitch.IsChecked == true;
            App.Current.Settings.Save();
            if (App.Current.Updater != null) App.Current.Updater.Reset();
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
            const double scale = 3.0;
            var rtb = new RenderTargetBitmap((int)(root.ActualWidth * scale), (int)(root.ActualHeight * scale), 96 * scale, 96 * scale, PixelFormats.Pbgra32);
            var dv = new DrawingVisual();
            using (var dc = dv.RenderOpen())
            {
                dc.DrawRectangle((Brush)FindResource("Bg"), null, new Rect(0, 0, root.ActualWidth, root.ActualHeight));
                dc.DrawRectangle(new VisualBrush(root) { ViewboxUnits = BrushMappingMode.Absolute, Viewbox = new Rect(0, 0, root.ActualWidth, root.ActualHeight) }, null, new Rect(0, 0, root.ActualWidth, root.ActualHeight));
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
