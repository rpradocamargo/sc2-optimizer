using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SC2Optimizer.Core;

/// <summary>
/// System tray icon. Green when optimized, grey when waiting, amber when
/// failed. Single click shows the flyout, double click opens the main
/// window. No installer, no service, no network.
/// </summary>
public sealed class TrayIconManager : IDisposable
{
    private readonly NotifyIcon _icon;
    private Icon? _currentIcon;

    public event EventHandler? OpenRequested;
    public event EventHandler? FlyoutRequested;
    public event EventHandler? RefreshRequested;
    public event EventHandler? QuitRequested;

    public TrayIconManager()
    {
        _icon = new NotifyIcon { Visible = true, Text = "SC2 Optimizer" };
        var menu = new ContextMenuStrip();
        menu.Items.Add("Open SC2 Optimizer", null, (_, _) => OpenRequested?.Invoke(this, EventArgs.Empty));
        menu.Items.Add("Refresh", null, (_, _) => RefreshRequested?.Invoke(this, EventArgs.Empty));
        menu.Items.Add("Quit", null, (_, _) => QuitRequested?.Invoke(this, EventArgs.Empty));
        _icon.ContextMenuStrip = menu;
        _icon.MouseClick += (_, e) =>
        {
            if (e.Button == MouseButtons.Left)
                FlyoutRequested?.Invoke(this, EventArgs.Empty);
        };
        _icon.MouseDoubleClick += (_, e) =>
        {
            if (e.Button == MouseButtons.Left)
                OpenRequested?.Invoke(this, EventArgs.Empty);
        };
        SetStatus(AppStatus.Waiting);
    }

    public void SetStatus(AppStatus status)
    {
        Color color = status switch
        {
            AppStatus.Optimized or AppStatus.Detected => Color.FromArgb(0x16, 0xA3, 0x4A),
            AppStatus.Failed => Color.FromArgb(0xD9, 0x77, 0x06),
            _ => Color.FromArgb(0x8A, 0x8A, 0x8A),
        };
        var icon = CreateIcon(color);
        _icon.Icon = icon;
        _currentIcon?.Dispose();
        _currentIcon = icon;
        _icon.Text = $"SC2 Optimizer - {AppStatusText.Text(status)}";
    }

    private static Icon CreateIcon(Color color)
    {
        var bitmap = new Bitmap(32, 32);
        using (var g = Graphics.FromImage(bitmap))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);
            using var brush = new SolidBrush(color);
            g.FillEllipse(brush, 2, 2, 28, 28);
            using var font = new Font("Segoe UI", 9, FontStyle.Bold);
            using var textBrush = new SolidBrush(Color.White);
            var format = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
            };
            g.DrawString("S2", font, textBrush, new RectangleF(0, 0, 32, 32), format);
        }
        return Icon.FromHandle(bitmap.GetHicon());
    }

    public void Dispose()
    {
        _icon.Visible = false;
        _icon.Dispose();
        _currentIcon?.Dispose();
    }
}
