using System;
using System.Drawing;
using System.Windows;
using Forms = System.Windows.Forms;

namespace SC2Optimizer.Core
{
    /// <summary>Notification-area icon: double-click to open, right-click for on/off and quit.</summary>
    public sealed class Tray : IDisposable
    {
        private readonly Forms.NotifyIcon _icon;
        private readonly Forms.ToolStripMenuItem _toggle, _open, _donate, _quit;

        public Tray()
        {
            var menu = new Forms.ContextMenuStrip { ShowImageMargin = false };
            _open = new Forms.ToolStripMenuItem();
            _open.Font = new Font(_open.Font, System.Drawing.FontStyle.Bold);
            _open.Click += delegate { App.Current.ShowMain(); };
            _toggle = new Forms.ToolStripMenuItem { CheckOnClick = false };
            _toggle.Click += delegate { App.Current.SetEnabled(!App.Current.Settings.Enabled); };
            _donate = new Forms.ToolStripMenuItem();
            _donate.Click += delegate { MainWindow.OpenUrl(App.DonateUrl); };
            _quit = new Forms.ToolStripMenuItem();
            _quit.Click += delegate { App.Current.Quit(); };
            menu.Items.Add(_open);
            menu.Items.Add(_toggle);
            menu.Items.Add(new Forms.ToolStripSeparator());
            menu.Items.Add(_donate);
            menu.Items.Add(_quit);

            _icon = new Forms.NotifyIcon { ContextMenuStrip = menu, Visible = true, Text = "SC2 Optimizer" };
            try
            {
                var s = Application.GetResourceStream(new Uri("pack://application:,,,/SC2Optimizer;component/Assets/app.ico"));
                if (s != null) using (s.Stream) _icon.Icon = new Icon(s.Stream, Forms.SystemInformation.SmallIconSize);
            }
            catch { _icon.Icon = SystemIcons.Application; }
            _icon.MouseClick += (s, e) => { if (e.Button == Forms.MouseButtons.Left) App.Current.ShowMain(); };
        }

        public void Render()
        {
            var o = App.Current.Optimizer;
            _open.Text = Loc.T("TrayOpen");
            _donate.Text = Loc.T("TrayDonate");
            _quit.Text = Loc.T("TrayQuit");
            _toggle.Text = Loc.T(App.Current.Settings.Enabled ? "TrayOff" : "TrayOn");
            string status;
            switch (o.State)
            {
                case OptState.Optimized: status = Loc.T("TrayOptimized"); break;
                case OptState.Waiting: status = Loc.T("TrayWaiting"); break;
                case OptState.Paused: status = Loc.T("Paused"); break;
                case OptState.NothingToTune: status = Loc.T("TrayNothing"); break;
                default: status = Loc.T("TrayAdmin"); break;
            }
            string tip = "SC2 Optimizer · " + status;
            _icon.Text = tip.Length > 63 ? tip.Substring(0, 63) : tip;  // Windows limit for tray tooltips
        }

        public void Notify(string title, string text)
        {
            try { _icon.ShowBalloonTip(4000, title, text, Forms.ToolTipIcon.None); } catch { }
        }

        public void Dispose()
        {
            _icon.Visible = false;
            _icon.Dispose();
        }
    }
}
