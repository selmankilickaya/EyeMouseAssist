using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using OpenCvSharp;
using System;

namespace EyeMouseAssist.Core
{
    public class HeadPoseResult
    {
        public float Pitch { get; set; }
        public float Yaw { get; set; }
        public float Roll { get; set; }
    }

    public class HeadPoseEstimator : IDisposable
    {
        private float _calibPitch = 0f;
        private float _calibYaw = 0f;
        private float _calibRoll = 0f;

        // 468 landmark'tan kafa pozu hesaplar (solvePnP yöntemi)
        public HeadPoseResult Estimate(Point2f[] landmarks, Size imageSize)
        {
            // 6 anahtar nokta: burun, çene, sol/sağ göz, sol/sağ ağız
            var imagePoints = new Point2f[]
            {
                landmarks[1],   // burun ucu
                landmarks[152], // çene
                landmarks[33],  // sol göz dış
                landmarks[263], // sağ göz dış
                landmarks[61],  // sol ağız
                landmarks[291]  // sağ ağız
            };

            var modelPoints = new Point3f[]
            {
                new Point3f(0f,      0f,      0f),
                new Point3f(0f,     -63.6f, -12.5f),
                new Point3f(-43.3f,  32.7f, -26f),
                new Point3f( 43.3f,  32.7f, -26f),
                new Point3f(-28.9f, -28.9f, -24.1f),
                new Point3f( 28.9f, -28.9f, -24.1f)
            };

            float focal = imageSize.Width;
            var cameraMatrix = new double[,]
            {
                { focal, 0,     imageSize.Width  / 2.0 },
                { 0,     focal, imageSize.Height / 2.0 },
                { 0,     0,     1 }
            };

            var imgPts = InputArray.Create(imagePoints);
            var mdlPts = InputArray.Create(modelPoints);
            var camMat = InputArray.Create(cameraMatrix);
            var distCoeffs = InputArray.Create(new double[] { 0, 0, 0, 0 });

            var rvec = new Mat();
            var tvec = new Mat();

            Cv2.SolvePnP(mdlPts, imgPts, camMat, distCoeffs, rvec, tvec);

            var rotMat = new Mat();
            Cv2.Rodrigues(rvec, rotMat);

            // Euler açıları
            float pitch = (float)Math.Atan2(rotMat.At<double>(2, 1),
                                             rotMat.At<double>(2, 2)) * (180f / MathF.PI);
            float yaw = (float)Math.Atan2(-rotMat.At<double>(2, 0),
                                             Math.Sqrt(Math.Pow(rotMat.At<double>(2, 1), 2)
                                                     + Math.Pow(rotMat.At<double>(2, 2), 2)))
                                                     * (180f / MathF.PI);
            float roll = (float)Math.Atan2(rotMat.At<double>(1, 0),
                                             rotMat.At<double>(0, 0)) * (180f / MathF.PI);

            return new HeadPoseResult
            {
                Pitch = pitch - _calibPitch,
                Yaw = yaw - _calibYaw,
                Roll = roll - _calibRoll
            };
        }

        // Kullanıcı kalibre ettiğinde çağrılır
        public void Calibrate(HeadPoseResult current)
        {
            _calibPitch = current.Pitch;
            _calibYaw = current.Yaw;
            _calibRoll = current.Roll;
        }

        public void Dispose() { }
    }
}