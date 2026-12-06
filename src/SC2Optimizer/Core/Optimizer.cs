using System;
using System.Diagnostics;
using System.Windows.Threading;

namespace SC2Optimizer.Core
{
    public enum OptState
    {
        /// <summary>Switched off by the user.</summary>
        Paused,
        /// <summary>On, StarCraft II not running yet.</summary>
        Waiting,
        /// <summary>On, StarCraft II running on the P-cores.</summary>
        Optimized,
        /// <summary>On, but this CPU has no E-cores, so there is nothing to move.</summary>
        NothingToTune,
        /// <summary>Windows refused the change (usually: the game runs as administrator and we don't).</summary>
        Blocked,
    }

    /// <summary>
    /// Watches for StarCraft II once a second and keeps it on the performance cores, the same thing
    /// the original PowerShell script did with ProcessorAffinity, but for any hybrid CPU and reversibly:
    /// switching off puts the game's original affinity back.
    /// </summary>
    public sealed class Optimizer
    {
        private static readonly string[] GameNames = { "SC2_x64", "SC2" };

        private readonly CpuTopology _cpu;
        private readonly DispatcherTimer _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        private bool _enabled;
        private Process _game;
        private int _appliedPid;
        private int _blockedPid;
        private long _originalMask;

        public event Action Changed;
        public event Action GameClosed;

        public OptState State { get; private set; }
        public bool GameRunning { get { return _game != null; } }
        public int GamePid { get { return _game == null ? 0 : _game.Id; } }
        public DateTime Since { get; private set; }
        public string Error { get; private set; }
        public CpuTopology Cpu { get { return _cpu; } }

        public Optimizer(CpuTopology cpu, bool enabled)
        {
            _cpu = cpu;
            _enabled = enabled;
            State = enabled ? OptState.Waiting : OptState.Paused;
            _timer.Tick += delegate { Tick(); };
        }

        public void Start() { Tick(); _timer.Start(); }

        public void SetEnabled(bool on)
        {
            if (_enabled == on) return;
            _enabled = on;
            if (!on) Restore();
            _blockedPid = 0;
            Tick();
        }

        /// <summary>Try again after Windows refused (for example after the user restarted us as administrator).</summary>
        public void Retry() { _blockedPid = 0; Tick(); }

        private void Tick()
        {
            Process found = FindGame();
            if (found == null)
            {
                if (_game != null)
                {
                    _game.Dispose();
                    _game = null;
                    _appliedPid = 0;
                    _blockedPid = 0;
                    Set(_enabled ? OptState.Waiting : OptState.Paused, true);
                    var h = GameClosed;
                    if (h != null) h();
                    return;
                }
                Set(_enabled ? OptState.Waiting : OptState.Paused);
                return;
            }

            bool newGame = false;
            if (_game == null || _game.Id != found.Id)
            {
                newGame = true;
                if (_game != null) _game.Dispose();
                _game = found;
                _appliedPid = 0;
                _blockedPid = 0;
            }
            else found.Dispose();

            if (!_enabled) { Set(OptState.Paused, newGame); return; }
            if (!_cpu.IsHybrid) { Set(OptState.NothingToTune, newGame); return; }
            if (_blockedPid == _game.Id) return;

            try
            {
                _game.Refresh();
                long mask = _cpu.PerformanceMask;
                long current = _game.ProcessorAffinity.ToInt64();
                if (_appliedPid != _game.Id)
                    _originalMask = current == mask ? AllProcessors() : current;
                if (current != mask)
                    _game.ProcessorAffinity = new IntPtr(mask);
                if (_appliedPid != _game.Id || State != OptState.Optimized)
                    Since = DateTime.Now;
                _appliedPid = _game.Id;
                Error = null;
                Set(OptState.Optimized);
            }
            catch (Exception ex)
            {
                bool exited;
                try { exited = _game.HasExited; } catch { exited = false; }
                if (exited) return; // the next tick sees it gone
                _blockedPid = _game.Id;
                Error = ex.Message;
                Set(OptState.Blocked, force: true);
            }
        }

        private void Restore()
        {
            if (_game == null || _appliedPid != _game.Id) { _appliedPid = 0; return; }
            try
            {
                if (!_game.HasExited) _game.ProcessorAffinity = new IntPtr(_originalMask);
            }
            catch { /* the game is closing or no longer ours to touch */ }
            _appliedPid = 0;
        }

        private long AllProcessors()
        {
            int n = Environment.ProcessorCount;
            return n >= 64 ? -1L : (1L << n) - 1;
        }

        private static Process FindGame()
        {
            foreach (var name in GameNames)
            {
                Process[] list;
                try { list = Process.GetProcessesByName(name); } catch { continue; }
                if (list.Length == 0) continue;
                for (int i = 1; i < list.Length; i++) list[i].Dispose();
                return list[0];
            }
            return null;
        }

        private void Set(OptState s, bool force = false)
        {
            if (s == State && !force) return;
            State = s;
            var h = Changed;
            if (h != null) h();
        }
    }
}
