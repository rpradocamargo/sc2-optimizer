using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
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
            (settings.Theme == ThemeMode.Light ? ThemeLight : settings.Theme == ThemeMode.Dark ? ThemeDark : ThemeSystem).IsChecked = true;

            var cpu = App.Current.Optimizer.Cpu;
            CpuModel.Text = cpu.Model;
            CpuSummary.Text = cpu.Summary;
            CpuPCores.Text = cpu.IsHybrid ? "P-cores " + cpu.PerformanceRange : "No E-cores";
            _loading = false;
        }

        private static bool Motion { get { return SystemParameters.ClientAreaAnimation; } }

        // ------------------------------------------------------------------ state → screen

        public void Render()
        {
            var o = App.Current.Optimizer;
            var cpu = o.Cpu;
            if (o.State != OptState.Waiting) _goodGame = false;

            string title, detail, meta = "", icon;
            string ring = "Accent";
            bool filled = false, breathe = false;

            switch (o.State)
            {
                case OptState.Optimized:
                    title = "On your performance cores";
                    detail = string.Format("StarCraft II is running on {0} P-cores ({1} threads), clear of the E-cores. GL HF.",
                        cpu.PerformanceCores, cpu.PerformanceLogical.Count);
                    meta = "Since " + o.Since.ToString("t") + "  ·  PID " + o.GamePid;
                    icon = ""; filled = true;
                    break;

                case OptState.Waiting:
                    if (_goodGame)
                    {
                        title = "Good game";
                        detail = "Ready for the next one. Launch StarCraft II again and it goes straight to your P-cores.";
                    }
                    else
                    {
                        title = "Ready when you are";
                        detail = "Launch StarCraft II and it moves to your performance cores the moment it starts.";
                    }
                    meta = "Watching for SC2_x64.exe";
                    icon = ""; breathe = true;
                    break;

                case OptState.NothingToTune:
                    title = "Nothing to tune here";
                    detail = "Every core in this processor is a performance core, so Windows already gives StarCraft II the best ones. We're leaving it alone.";
                    icon = ""; ring = "Calm";
                    break;

                case OptState.Blocked:
                    title = "Windows didn't let us in";
                    detail = "StarCraft II seems to run as administrator and the optimizer doesn't. That's a permissions mismatch, not something you did. Restart as administrator and it'll pick the game up right away.";
                    meta = o.Error;
                    icon = ""; ring = "Warn";
                    break;

                default: // Paused
                    title = "Paused";
                    detail = o.GameRunning
                        ? "StarCraft II is running with Windows' default scheduling. Switch the optimizer on to move it to your P-cores now."
                        : "StarCraft II will use Windows' default scheduling. Switch the optimizer on whenever you want your P-cores back.";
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
                StatusTitle.Text = "Good game";
                StatusDetail.Text = "StarCraft II closed, so the optimizer is stepping out too. See you next match.";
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

        private void OnThemeChanged(object sender, RoutedEventArgs e)
        {
            if (_loading) return;
            var mode = ThemeLight.IsChecked == true ? ThemeMode.Light : ThemeDark.IsChecked == true ? ThemeMode.Dark : ThemeMode.System;
            App.Current.Settings.Theme = mode;
            App.Current.Settings.Save();
            ThemeManager.Apply(mode);
            Render();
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
                App.Current.Tray.Notify("Still on watch", "SC2 Optimizer keeps looking after StarCraft II from here. Right-click the icon to quit.");
            }
        }
    }
}
