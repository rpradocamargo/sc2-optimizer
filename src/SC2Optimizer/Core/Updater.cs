using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace SC2Optimizer.Core
{
    /// <summary>
    /// Keeps the GitHub (plain exe) build up to date. The Store updates its own build, so this never runs there.
    /// The new exe takes the old one's place as soon as it is downloaded and its checksum matches. The app then
    /// restarts by itself only while its window is closed and StarCraft II isn't running; otherwise the next launch is the new version.
    /// </summary>
    public sealed class Updater
    {
        private const string Releases = "https://github.com/rpradocamargo/sc2-optimizer/releases/";
        private const string Asset = "SC2Optimizer.exe";
        private const int MaxBytes = 50 * 1024 * 1024;
        private static readonly TimeSpan Every = TimeSpan.FromHours(6), Retry = TimeSpan.FromHours(1);

        private readonly DispatcherTimer _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(10) };
        private readonly string _exe = Startup.ExePath;
        private DateTime _next = DateTime.MinValue;
        private bool _busy, _installed;

        public static bool Supported { get { return !Startup.IsPackaged; } }

        /// <summary>A newer version that can't be saved in the app's folder, or null.</summary>
        public string BlockedVersion { get; private set; }
        public event Action Changed;

        public void Start()
        {
            RemoveOldExe();
            _timer.Tick += delegate { Tick(); };
            _timer.Start();
        }

        /// <summary>The switch was turned: forget the schedule, so turning it on checks right away.</summary>
        public void Reset()
        {
            _next = DateTime.MinValue;
            SetBlocked(null);
        }

        private void Tick()
        {
            if (_installed) { App.Current.RestartIfIdle(); return; }
            if (_busy || !App.Current.Settings.AutoUpdate || DateTime.UtcNow < _next) return;
            _busy = true;
            Task.Run(() => Update()).ContinueWith(t => App.Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                _busy = false;
                _next = DateTime.UtcNow + (t.IsFaulted ? Retry : Every);
                if (t.IsFaulted) { Debug.WriteLine(t.Exception); return; }  // offline, or a release still uploading
                SetBlocked(App.Current.Settings.AutoUpdate ? t.Result : null);
            })));
        }

        private void SetBlocked(string version)
        {
            if (BlockedVersion == version) return;
            BlockedVersion = version;
            var h = Changed;
            if (h != null) h();
        }

        /// <summary>Installs the latest release if it is newer. Returns its version when the folder is read-only.</summary>
        private string Update()
        {
            var latest = LatestVersion();
            if (latest <= Short(typeof(App).Assembly.GetName().Version)) return null;

            string url = Releases + "download/v" + latest + "/" + Asset;
            string expected = Encoding.ASCII.GetString(Download(url + ".sha256")).Trim().Split(' ')[0];
            byte[] exe = Download(url);
            using (var sha = SHA256.Create())
                if (!BitConverter.ToString(sha.ComputeHash(exe)).Replace("-", "").Equals(expected, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("Checksum mismatch");

            string fresh = _exe + ".new", old = _exe + ".old";
            try
            {
                File.WriteAllBytes(fresh, exe);
                if (Short(new Version(FileVersionInfo.GetVersionInfo(fresh).FileVersion)) != latest)
                    throw new InvalidDataException("Not version " + latest);
                if (!App.Current.Settings.AutoUpdate) return null;  // switched off during the download

                // Windows lets a running exe be renamed, not overwritten.
                File.Delete(old);
                File.Move(_exe, old);
                try { File.Move(fresh, _exe); }
                catch { File.Move(old, _exe); throw; }
                _installed = true;
                return null;
            }
            catch (UnauthorizedAccessException) { return latest.ToString(); }
            finally { try { File.Delete(fresh); } catch { } }
        }

        /// <summary>releases/latest redirects to the newest published release: .../releases/tag/v1.2.3</summary>
        private static Version LatestVersion()
        {
            var request = Request(Releases + "latest");
            request.AllowAutoRedirect = false;
            using (var response = request.GetResponse())
            {
                var m = Regex.Match(response.Headers["Location"] ?? "", @"/releases/tag/v(\d+\.\d+\.\d+)$");
                if (!m.Success) throw new InvalidDataException("No release found");
                return new Version(m.Groups[1].Value);
            }
        }

        private static byte[] Download(string url)
        {
            using (var response = Request(url).GetResponse())
            using (var body = response.GetResponseStream())
            using (var data = new MemoryStream())
            {
                var buffer = new byte[81920];
                int n;
                while ((n = body.Read(buffer, 0, buffer.Length)) > 0)
                {
                    data.Write(buffer, 0, n);
                    if (data.Length > MaxBytes) throw new InvalidDataException("Download too large");
                }
                return data.ToArray();
            }
        }

        private static HttpWebRequest Request(string url)
        {
            var r = (HttpWebRequest)WebRequest.Create(url);
            r.UserAgent = "SC2Optimizer";
            r.Timeout = r.ReadWriteTimeout = 30000;
            return r;
        }

        private static Version Short(Version v) { return new Version(v.Major, v.Minor, Math.Max(v.Build, 0)); }

        /// <summary>First launch after an update: the previous exe is still here. Remove it and say what happened.</summary>
        private void RemoveOldExe()
        {
            string old = _exe + ".old";
            if (!File.Exists(old)) return;
            Task.Run(() =>
            {
                for (int i = 0; i < 20; i++)  // the previous copy may still be closing
                {
                    try { File.Delete(old); return true; }
                    catch { Thread.Sleep(500); }
                }
                return false;
            }).ContinueWith(t =>
            {
                if (t.Result) App.Current.Dispatcher.BeginInvoke(new Action(() =>
                    App.Current.Tray.Notify(Loc.F("Updated", App.Version), "SC2 Optimizer")));
            });
        }
    }
}
