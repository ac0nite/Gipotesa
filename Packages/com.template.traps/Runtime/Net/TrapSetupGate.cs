using System;
using System.Collections.Generic;

namespace Template.Traps.Net
{
    public sealed class TrapSetupGate
    {
        private sealed class Window
        {
            public float Start;
            public int Count;
        }

        private const float WindowSeconds = 1f;
        private const int MaxTrackedConnections = 64;

        private readonly Dictionary<int, Window> _windows = new Dictionary<int, Window>();
        private readonly int _maxCommandsPerSecond;

        public bool PhaseEnabled { get; private set; }

        public TrapSetupGate(bool phaseEnabled, int maxCommandsPerSecond)
        {
            if (maxCommandsPerSecond <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxCommandsPerSecond));
            }

            PhaseEnabled = phaseEnabled;
            _maxCommandsPerSecond = maxCommandsPerSecond;
        }

        public void SetPhase(bool enabled)
        {
            PhaseEnabled = enabled;
        }

        public bool TryConsume(int connectionId, float now)
        {
            if (!PhaseEnabled)
            {
                return false;
            }

            PruneExpired(now);

            if (!_windows.TryGetValue(connectionId, out var window) || now - window.Start >= WindowSeconds)
            {
                window = new Window { Start = now };
                _windows[connectionId] = window;
            }

            window.Count++;
            return window.Count <= _maxCommandsPerSecond;
        }

        public void Remove(int connectionId)
        {
            _windows.Remove(connectionId);
        }

        private void PruneExpired(float now)
        {
            if (_windows.Count < MaxTrackedConnections)
            {
                return;
            }

            var expired = new List<int>();
            foreach (var pair in _windows)
            {
                if (now - pair.Value.Start >= WindowSeconds)
                {
                    expired.Add(pair.Key);
                }
            }

            foreach (var id in expired)
            {
                _windows.Remove(id);
            }
        }
    }
}
