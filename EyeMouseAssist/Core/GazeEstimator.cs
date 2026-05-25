using OpenCvSharp;
using System;

namespace EyeMouseAssist.Core
{
    public class GazeResult
    {
        public float GazeX { get; set; }  // -1 ile 1 arası
        public float GazeY { get; set; }  // -1 ile 1 arası
        public bool Blinking { get; set; }
        public float EAR { get; set; }  // Eye Aspect Ratio
    }

    public class GazeEstimator
    {
        private const float EAR_THRESHOLD = 0.21f; // göz kırpma eşiği

        // EAR hesabı — 6 landmark noktasıyla
        private float ComputeEAR(Point2f[] eye)
        {
            float a = Dist(eye[1], eye[5]);
            float b = Dist(eye[2], eye[4]);
            float c = Dist(eye[0], eye[3]);
            return (a + b) / (2.0f * c);
        }

        private float Dist(Point2f p1, Point2f p2)
        {
            float dx = p1.X - p2.X;
            float dy = p1.Y - p2.Y;
            return MathF.Sqrt(dx * dx + dy * dy);
        }

        public GazeResult Estimate(Point2f[] landmarks, Size imageSize)
        {
            // Sol göz landmark indisleri (MediaPipe 468)
            var leftEye = new Point2f[]
            {
                landmarks[33],  landmarks[160], landmarks[158],
                landmarks[133], landmarks[153], landmarks[144]
            };

            // Sağ göz landmark indisleri
            var rightEye = new Point2f[]
            {
                landmarks[362], landmarks[385], landmarks[387],
                landmarks[263], landmarks[373], landmarks[380]
            };

            float leftEAR = ComputeEAR(leftEye);
            float rightEAR = ComputeEAR(rightEye);
            float avgEAR = (leftEAR + rightEAR) / 2f;

            // İris merkezi — sol ve sağ iris
            var leftIris = landmarks[468];  // MediaPipe iris landmark
            var rightIris = landmarks[473];

            // Normalize edilmiş gaze vektörü (-1 ile 1 arası)
            float gazeX = ((leftIris.X + rightIris.X) / 2f)
                          / imageSize.Width * 2f - 1f;
            float gazeY = ((leftIris.Y + rightIris.Y) / 2f)
                          / imageSize.Height * 2f - 1f;

            return new GazeResult
            {
                GazeX = gazeX,
                GazeY = gazeY,
                Blinking = avgEAR < EAR_THRESHOLD,
                EAR = avgEAR
            };
        }
    }
}