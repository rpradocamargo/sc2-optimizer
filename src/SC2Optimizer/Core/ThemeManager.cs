using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using Microsoft.Win32;

namespace SC2Optimizer.Core
{
    /// <summary>Light / dark palette switching (follows Windows when set to System) and the matching window frame.</summary>
    public static class ThemeManager
    {
        public static ThemeMode Mode { get; private set; }
        public static bool IsDark { get; private set; }
        private static bool _hooked;
        public static event Action Changed;

        public static void Apply(ThemeMode mode)
        {
            Mode = mode;
            if (!_hooked)
            {
                _hooked = true;
                SystemEvents.UserPreferenceChanged += (s, e) =>
                {
                    if (Mode == ThemeMode.System && Application.Current != null)
                        Application.Current.Dispatcher.BeginInvoke(new Action(() => Refresh(false)));
                };
            }
            Refresh(true);
        }

        private static void Refresh(bool force)
        {
            bool dark = Mode == ThemeMode.Dark || (Mode == ThemeMode.System && SystemPrefersDark());
            if (!force && dark == IsDark) return;
            IsDark = dark;
            var app = Application.Current;
            if (app == null) return;
            var dicts = app.Resources.MergedDictionaries;
            var palette = new ResourceDictionary { Source = new Uri("pack://application:,,,/SC2Optimizer;component/Themes/" + (dark ? "Dark" : "Light") + ".xaml") };
            if (dicts.Count > 0) dicts[0] = palette; else dicts.Insert(0, palette);
            foreach (Window w in app.Windows) ApplyFrame(w);
            var h = Changed;
            if (h != null) h();
        }

        public static bool SystemPrefersDark()
        {
            try
            {
                using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    object v = k == null ? null : k.GetValue("AppsUseLightTheme");
                    return !(v is int && (int)v == 1);
                }
            }
            catch { return true; }
        }

        /// <summary>Dark or light window frame and Windows 11 rounded corners.</summary>
        public static void ApplyFrame(Window w)
        {
            try
            {
                var hwnd = new WindowInteropHelper(w).Handle;
                if (hwnd == IntPtr.Zero) return;
                int dark = IsDark ? 1 : 0;
                DwmSetWindowAttribute(hwnd, 20 /* DWMWA_USE_IMMERSIVE_DARK_MODE */, ref dark, sizeof(int));
                int round = 2; /* DWMWCP_ROUND */
                DwmSetWindowAttribute(hwnd, 33 /* DWMWA_WINDOW_CORNER_PREFERENCE */, ref round, sizeof(int));
            }
            catch { }
        }

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);
    }
}
