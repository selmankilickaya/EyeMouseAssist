using System;
using System.Windows;

namespace EyeMouseAssist.Core
{
    public enum ScrollIntent { None, Up, Down }

    public class HybridController
    {
        private const float YAW_SCALE = 40f;
        private const float PITCH_SCALE = 30f;
        private const float SMOOTH = 0.08f;
        private const float SCROLL_THRESHOLD = 0.85f; // ekranın %85'i üstü/altı

        private float _prevX = 0.5f;
        private float _prevY = 0.5f;

        private float _calibYaw = 0f;
        private float _calibPitch = 0f;

        private readonly float _screenW;
        private readonly float _screenH;

        public ScrollIntent LastScrollIntent { get; private set; } = ScrollIntent.None;

        public HybridController()
        {
            _screenW = (float)SystemParameters.PrimaryScreenWidth;
            _screenH = (float)SystemParameters.PrimaryScreenHeight;
        }

        public Point Calculate(GazeResult gaze, HeadPoseResult head)
        {
            float yaw = head.Yaw - _calibYaw;
            float pitch = head.Pitch - _calibPitch;

            float normX = (yaw / YAW_SCALE + 1f) / 2f;
            float normY = (pitch / PITCH_SCALE + 1f) / 2f;

            normX = Math.Clamp(normX, 0f, 1f);
            normY = Math.Clamp(normY, 0f, 1f);

            float smoothX = _prevX + SMOOTH * (normX - _prevX);
            float smoothY = _prevY + SMOOTH * (normY - _prevY);

            if (Math.Abs(smoothX - _prevX) < 0.008f) smoothX = _prevX;
            if (Math.Abs(smoothY - _prevY) < 0.008f) smoothY = _prevY;

            _prevX = smoothX;
            _prevY = smoothY;

            // Kaydırma niyeti
            if (smoothY < (1f - SCROLL_THRESHOLD))
                LastScrollIntent = ScrollIntent.Up;
            else if (smoothY > SCROLL_THRESHOLD)
                LastScrollIntent = ScrollIntent.Down;
            else
                LastScrollIntent = ScrollIntent.None;

            float screenX = Math.Clamp(smoothX * _screenW, 0, _screenW - 1);
            float screenY = Math.Clamp(smoothY * _screenH, 0, _screenH - 1);
            return new Point(screenX, screenY);
        }

        public void Calibrate(float currentYaw, float currentPitch)
        {
            _calibYaw = currentYaw;
            _calibPitch = currentPitch;
            _prevX = 0.5f;
            _prevY = 0.5f;
        }

        public void Reset()
        {
            _calibYaw = 0f;
            _calibPitch = 0f;
            _prevX = 0.5f;
            _prevY = 0.5f;
        }
    }
}