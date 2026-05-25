using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace EyeMouseAssist.Core
{
    public class PerformanceMetrics
    {
        public double AvgLatencyMs { get; set; }
        public double MinLatencyMs { get; set; }
        public double MaxLatencyMs { get; set; }
        public double AvgFps { get; set; }
        public double CpuUsage { get; set; }
        public int SampleCount { get; set; }
    }

    public class PerformanceMonitor
    {
        private readonly List<double> _latencies = new();
        private readonly Stopwatch _frameTimer = Stopwatch.StartNew();
        private readonly Stopwatch _sessionTimer = Stopwatch.StartNew();
        private readonly Process _process = Process.GetCurrentProcess();

        private int _frameCount = 0;
        private double _lastCpuTime = 0;
        private double _lastWallTime = 0;

        public void FrameStart() => _frameTimer.Restart();

        public void FrameEnd()
        {
            _latencies.Add(_frameTimer.Elapsed.TotalMilliseconds);
            _frameCount++;
            if (_latencies.Count > 300)
                _latencies.RemoveAt(0);
        }

        public double GetCpuUsage()
        {
            var currentCpuTime = _process.TotalProcessorTime.TotalMilliseconds;
            var currentWallTime = _sessionTimer.Elapsed.TotalMilliseconds;

            double cpuDelta = currentCpuTime - _lastCpuTime;
            double wallDelta = currentWallTime - _lastWallTime;

            _lastCpuTime = currentCpuTime;
            _lastWallTime = currentWallTime;

            if (wallDelta <= 0) return 0;

            int cores = Environment.ProcessorCount;
            return Math.Round((cpuDelta / wallDelta / cores) * 100, 1);
        }

        public PerformanceMetrics GetMetrics()
        {
            if (_latencies.Count == 0)
                return new PerformanceMetrics();

            double elapsed = _sessionTimer.Elapsed.TotalSeconds;

            return new PerformanceMetrics
            {
                AvgLatencyMs = Math.Round(_latencies.Average(), 2),
                MinLatencyMs = Math.Round(_latencies.Min(), 2),
                MaxLatencyMs = Math.Round(_latencies.Max(), 2),
                AvgFps = elapsed > 0
                               ? Math.Round(_frameCount / elapsed, 1)
                               : 0,
                CpuUsage = GetCpuUsage(),
                SampleCount = _latencies.Count
            };
        }

        public void Reset()
        {
            _latencies.Clear();
            _frameCount = 0;
            _sessionTimer.Restart();
        }
    }
}