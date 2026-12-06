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
        private readonly Forms.ToolStripMenuItem _toggle;

        public Tray()
        {
            var menu = new Forms.ContextMenuStrip { ShowImageMargin = false };
            var open = new Forms.ToolStripMenuItem("Open SC2 Optimizer");
            open.Font = new Font(open.Font, System.Drawing.FontStyle.Bold);
            open.Click += delegate { App.Current.ShowMain(); };
            _toggle = new Forms.ToolStripMenuItem("Optimizer on") { CheckOnClick = false };
            _toggle.Click += delegate { App.Current.SetEnabled(!App.Current.Settings.Enabled); };
            var donate = new Forms.ToolStripMenuItem("Donate…");
            donate.Click += delegate { MainWindow.OpenUrl(App.DonateUrl); };
            var quit = new Forms.ToolStripMenuItem("Quit");
            quit.Click += delegate { App.Current.Quit(); };
            menu.Items.Add(open);
            menu.Items.Add(_toggle);
            menu.Items.Add(new Forms.ToolStripSeparator());
            menu.Items.Add(donate);
            menu.Items.Add(quit);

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
            _toggle.Text = App.Current.Settings.Enabled ? "Turn optimizer off" : "Turn optimizer on";
            string status;
            switch (o.State)
            {
                case OptState.Optimized: status = "StarCraft II on P-cores"; break;
                case OptState.Waiting: status = "Waiting for StarCraft II"; break;
                case OptState.Paused: status = "Paused"; break;
                case OptState.NothingToTune: status = "Nothing to tune on this CPU"; break;
                default: status = "Needs administrator"; break;
            }
            _icon.Text = "SC2 Optimizer · " + status;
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
