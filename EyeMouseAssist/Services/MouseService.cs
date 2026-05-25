using System;
using System.Runtime.InteropServices;
using System.Windows;

namespace EyeMouseAssist.Services
{
    public class MouseService
    {
        [DllImport("user32.dll")]
        private static extern bool SetCursorPos(int x, int y);

        [DllImport("user32.dll")]
        private static extern void mouse_event(uint dwFlags, int dx, int dy,
                                                uint dwData, int dwExtraInfo);

        [DllImport("user32.dll")]
        private static extern void keybd_event(byte bVk, byte bScan,
                                                uint dwFlags, int dwExtraInfo);

        private const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
        private const uint MOUSEEVENTF_LEFTUP = 0x0004;
        private const uint MOUSEEVENTF_RIGHTDOWN = 0x0008;
        private const uint MOUSEEVENTF_RIGHTUP = 0x0010;
        private const uint MOUSEEVENTF_WHEEL = 0x0800;

        private const byte VK_VOLUME_UP = 0xAF;
        private const byte VK_VOLUME_DOWN = 0xAE;

        private bool _enabled = false;
        private bool _blinkLocked = false;
        private DateTime _lastBlink = DateTime.MinValue;
        private const double BLINK_COOLDOWN_MS = 800;

        public bool IsEnabled => _enabled;
        public void Toggle() => _enabled = !_enabled;

        public void MoveCursor(Point position)
        {
            if (!_enabled) return;
            SetCursorPos((int)position.X, (int)position.Y);
        }

        // Tek göz kırpma = sol tık
        private int _blinkCount = 0;
        private DateTime _firstBlink = DateTime.MinValue;
        private const double DOUBLE_BLINK_MS = 400;

        public void HandleBlink(bool isBlinking)
        {
            if (!_enabled) return;
            if (!isBlinking) { _blinkLocked = false; return; }
            if (_blinkLocked) return;

            var elapsed = (DateTime.Now - _lastBlink).TotalMilliseconds;
            if (elapsed < BLINK_COOLDOWN_MS) return;

            _blinkLocked = true;
            _lastBlink = DateTime.Now;

            // Çift kırpma kontrolü
            var sinceFirst = (DateTime.Now - _firstBlink).TotalMilliseconds;
            if (sinceFirst < DOUBLE_BLINK_MS && _blinkCount == 1)
            {
                // Çift kırpma = aşağı kaydır
                ScrollDown();
                _blinkCount = 0;
                return;
            }

            _firstBlink = DateTime.Now;
            _blinkCount = 1;

            // Tek kırpma = sol tık
            mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, 0);
            mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
        }

        // Sağ tık
        public void RightClick()
        {
            if (!_enabled) return;
            mouse_event(MOUSEEVENTF_RIGHTDOWN, 0, 0, 0, 0);
            mouse_event(MOUSEEVENTF_RIGHTUP, 0, 0, 0, 0);
        }

        // Kaydırma — yukarı/aşağı
        public void Scroll(int amount)
        {
            if (!_enabled) return;
            mouse_event(MOUSEEVENTF_WHEEL, 0, 0, (uint)amount, 0);
        }

        public void ScrollUp() => Scroll(120);
        public void ScrollDown() => Scroll(unchecked((int)0xFFFFFF88));
    }
}