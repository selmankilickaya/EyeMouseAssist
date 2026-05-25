using EyeMouseAssist.Core;
using EyeMouseAssist.Services;
using System;
using System.Windows;
using System.Windows.Media;

namespace EyeMouseAssist
{
    public partial class MainWindow : System.Windows.Window
    {
        private HeadPoseEstimator _headPose;
        private GazeEstimator _gaze;
        private HybridController _hybrid;
        private MouseService _mouse;
        private LandmarkBridge _bridge;
        private OverlayWindow _overlay;
        private HeadPoseResult _lastHead = new HeadPoseResult();
        private PerformanceMonitor _perf = new PerformanceMonitor();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void StartBtn_Click(object sender, RoutedEventArgs e)
        {
            _bridge = new LandmarkBridge();
            _bridge.OnLandmarkReceived += OnLandmarkReceived;
            _bridge.Start(5050);

            _headPose = new HeadPoseEstimator();
            _gaze = new GazeEstimator();
            _hybrid = new HybridController();
            _mouse = new MouseService();
            _perf.Reset();

            _overlay = new OverlayWindow();
            _overlay.Show();

            CameraStatus.Text = "Açık";
            CameraStatus.Foreground = Brushes.Green;
            StartBtn.IsEnabled = false;
            CalibrateBtn.IsEnabled = true;
            StopBtn.IsEnabled = true;

            Log("Sistem başlatıldı. Python bridge bekleniyor...");
            Log("ESC = fare aç/kapat | Kalibre Et = merkezi sıfırla");
        }

        private void OnLandmarkReceived(LandmarkData data)
        {
            _perf.FrameStart();

            if (!data.FaceDetected)
            {
                _perf.FrameEnd();
                _overlay?.UpdateStatus(false, 0, 0, _mouse.IsEnabled);
                return;
            }

            var headResult = new HeadPoseResult
            {
                Pitch = data.Pitch,
                Yaw = data.Yaw,
                Roll = data.Roll
            };

            _lastHead = headResult;

            var gazeResult = new GazeResult
            {
                GazeX = 0,
                GazeY = 0,
                Blinking = data.EAR < 0.21f,
                EAR = data.EAR
            };

            var cursorPos = _hybrid.Calculate(gazeResult, headResult);
            _mouse.MoveCursor(cursorPos);
            _mouse.HandleBlink(gazeResult.Blinking);

            switch (_hybrid.LastScrollIntent)
            {
                case ScrollIntent.Up: _mouse.ScrollUp(); break;
                case ScrollIntent.Down: _mouse.ScrollDown(); break;
            }

            _perf.FrameEnd();

            var metrics = _perf.GetMetrics();

            _overlay?.UpdateStatus(true, metrics.AvgFps, gazeResult.EAR, _mouse.IsEnabled);

            Dispatcher.Invoke(() =>
            {
                PitchDisplay.Text = $"{headResult.Pitch:F1}°";
                YawDisplay.Text = $"{headResult.Yaw:F1}°";
                EarDisplay.Text = $"{gazeResult.EAR:F2}";
                FaceStatus.Text = "Yüz Tespit Edildi";
                FaceStatus.Foreground = Brushes.Green;
                FpsDisplay.Text = $"{metrics.AvgFps:F0} fps";
                LogBox.Text = $"[Performans]\n" +
                              $"Ort. Latency : {metrics.AvgLatencyMs:F2} ms\n" +
                              $"Min Latency  : {metrics.MinLatencyMs:F2} ms\n" +
                              $"Max Latency  : {metrics.MaxLatencyMs:F2} ms\n" +
                              $"FPS          : {metrics.AvgFps:F1}\n" +
                              $"CPU          : {metrics.CpuUsage:F1} %\n" +
                              $"Örnek sayısı : {metrics.SampleCount}\n" +
                              $"Fare         : {(_mouse.IsEnabled ? "AÇIK" : "KAPALI")}";
            });
        }

        private void CalibrateBtn_Click(object sender, RoutedEventArgs e)
        {
            _hybrid?.Calibrate(_lastHead.Yaw, _lastHead.Pitch);
            Log($"Kalibrasyon: Yaw={_lastHead.Yaw:F1} Pitch={_lastHead.Pitch:F1}");
        }

        private void StopBtn_Click(object sender, RoutedEventArgs e)
        {
            var metrics = _perf.GetMetrics();

            _bridge?.Stop();
            _bridge?.Dispose();
            _overlay?.Close();
            _overlay = null;

            CameraStatus.Text = "Kapalı";
            CameraStatus.Foreground = Brushes.Red;
            FaceStatus.Text = "Bekleniyor";
            FaceStatus.Foreground = Brushes.Gray;
            FpsDisplay.Text = "0";
            StartBtn.IsEnabled = true;
            CalibrateBtn.IsEnabled = false;
            StopBtn.IsEnabled = false;

            var rapor = $"=== EYEMOUSEASSIST PERFORMANS RAPORU ===\n" +
                        $"Tarih         : {DateTime.Now:dd.MM.yyyy HH:mm:ss}\n" +
                        $"Ort. Latency  : {metrics.AvgLatencyMs:F2} ms\n" +
                        $"Min Latency   : {metrics.MinLatencyMs:F2} ms\n" +
                        $"Max Latency   : {metrics.MaxLatencyMs:F2} ms\n" +
                        $"Ort. FPS      : {metrics.AvgFps:F1}\n" +
                        $"CPU Kullanımı : {metrics.CpuUsage:F1} %\n" +
                        $"Toplam Kare   : {metrics.SampleCount}\n" +
                        $"========================================";

            var path = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                $"EyeMouseAssist_Rapor_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
            );

            System.IO.File.WriteAllText(path, rapor);

            Log("=== PERFORMANS RAPORU ===");
            Log($"Ort. Latency : {metrics.AvgLatencyMs:F2} ms");
            Log($"Min Latency  : {metrics.MinLatencyMs:F2} ms");
            Log($"Max Latency  : {metrics.MaxLatencyMs:F2} ms");
            Log($"Ort. FPS     : {metrics.AvgFps:F1}");
            Log($"CPU          : {metrics.CpuUsage:F1} %");
            Log($"Toplam Kare  : {metrics.SampleCount}");
            Log($"Rapor kaydedildi: {path}");
        }

        private void Log(string msg)
        {
            Dispatcher.Invoke(() =>
                LogBox.Text += $"[{DateTime.Now:HH:mm:ss}] {msg}\n"
            );
        }

        protected override void OnKeyDown(System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Escape)
            {
                _mouse?.Toggle();
                _overlay?.UpdateStatus(true, 0, 0, _mouse.IsEnabled);
                Log(_mouse.IsEnabled ? "Fare: AÇIK" : "Fare: KAPALI");
            }
            base.OnKeyDown(e);
        }
    }
}