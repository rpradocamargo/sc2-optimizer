using System.Reflection;
using System.Windows;
using System.Windows.Media;
using SC2Optimizer.Core;

namespace SC2Optimizer.Views;

/// <summary>
/// Small tray flyout, styled like the Better Redragon flyout: header with
/// version, gear and close, game name and status, three stats, a status
/// bar, and Open / Refresh / Quit. It shows the app's own window; it
/// never draws over StarCraft II. This app has no in-game overlay.
/// </summary>
public partial class TrayFlyout : Window
{
    private readonly Action _openMain;
    private readonly Action _refresh;
    private readonly Action _quit;
    private readonly Action _openSettings;

    public TrayFlyout(Action openMain, Action refresh, Action quit, Action openSettings)
    {
        InitializeComponent();
        _openMain = openMain;
        _refresh = refresh;
        _quit = quit;
        _openSettings = openSettings;

        string version = Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "1.0.0";
        VersionText.Text = "v" + version;
        Deactivated += (_, _) => Hide();
    }

    public void Update(AppStatus status, string topology, string priority, string lastSeen, string processText)
    {
        StatusText.Text = AppStatusText.Text(status);
        ProcessText.Text = processText;
        TopologyValue.Text = topology;
        PriorityValue.Text = priority;
        LastSeenValue.Text = lastSeen;

        string brushKey = status switch
        {
            AppStatus.Optimized or AppStatus.Detected => "StatusOkBrush",
            AppStatus.Failed => "StatusWarnBrush",
            _ => "StatusWaitingBrush",
        };
        var brush = (System.Windows.Media.Brush)System.Windows.Application.Current.Resources[brushKey];
        StatusDot.Fill = brush;
        StatusBar.Background = brush;
    }

    public void ShowFlyout()
    {
        var work = SystemParameters.WorkArea;
        Left = work.Right - Width - 12;
        Top = work.Bottom - Height - 12;
        Show();
        Activate();
    }

    private void OpenButton_Click(object sender, RoutedEventArgs e) => _openMain();
    private void RefreshButton_Click(object sender, RoutedEventArgs e) => _refresh();
    private void QuitButton_Click(object sender, RoutedEventArgs e) => _quit();
    private void SettingsButton_Click(object sender, RoutedEventArgs e) => _openSettings();
    private void CloseButton_Click(object sender, RoutedEventArgs e) => Hide();
}
