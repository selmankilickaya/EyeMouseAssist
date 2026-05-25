using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace EyeMouseAssist.Services
{
    public class OverlayWindow : Window
    {
        private TextBlock _statusText;
        private TextBlock _fpsText;
        private TextBlock _earText;
        private TextBlock _modeText;

        public OverlayWindow()
        {
            // Şeffaf, tıklanamaz, her zaman üstte pencere
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            Topmost = true;
            IsHitTestVisible = false;
            ShowInTaskbar = false;
            ResizeMode = ResizeMode.NoResize;
            Width = 200;
            Height = 120;

            // Sağ üst köşeye yerleştir
            var screen = SystemParameters.PrimaryScreenWidth;
            Left = screen - Width - 10;
            Top = 10;

            BuildUI();
        }

        private void BuildUI()
        {
            var border = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(180, 0, 0, 0)),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(12)
            };

            var stack = new StackPanel();

            _modeText = new TextBlock
            {
                Text = "Fare: KAPALI",
                Foreground = Brushes.OrangeRed,
                FontSize = 13,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 0, 4)
            };

            _statusText = new TextBlock
            {
                Text = "Yüz: Bekleniyor",
                Foreground = Brushes.White,
                FontSize = 12,
                Margin = new Thickness(0, 0, 0, 4)
            };

            _fpsText = new TextBlock
            {
                Text = "FPS: --",
                Foreground = Brushes.LightGray,
                FontSize = 12,
                Margin = new Thickness(0, 0, 0, 4)
            };

            _earText = new TextBlock
            {
                Text = "EAR: --",
                Foreground = Brushes.LightGray,
                FontSize = 12
            };

            stack.Children.Add(_modeText);
            stack.Children.Add(_statusText);
            stack.Children.Add(_fpsText);
            stack.Children.Add(_earText);
            border.Child = stack;
            Content = border;
        }

        public void UpdateStatus(bool faceDetected, double fps,
                                  double ear, bool mouseEnabled)
        {
            Dispatcher.Invoke(() =>
            {
                _modeText.Text = mouseEnabled ? "Fare: AÇIK" : "Fare: KAPALI";
                _modeText.Foreground = mouseEnabled ? Brushes.LimeGreen : Brushes.OrangeRed;
                _statusText.Text = faceDetected ? "Yüz: Tespit Edildi" : "Yüz: Bulunamadı";
                _statusText.Foreground = faceDetected ? Brushes.LimeGreen : Brushes.OrangeRed;
                _fpsText.Text = $"FPS: {fps:F0}";
                _earText.Text = $"EAR: {ear:F2}";
            });
        }
    }
}