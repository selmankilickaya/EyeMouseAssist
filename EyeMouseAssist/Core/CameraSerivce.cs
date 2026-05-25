using OpenCvSharp;

namespace EyeMouseAssist.Services
{
    public class CameraService : IDisposable
    {
        private VideoCapture _cap;
        private Thread _thread;
        private bool _running;
        public event Action<Mat> OnFrame;

        public void Start()
        {
            _cap = new VideoCapture(0);
            _cap.Set(VideoCaptureProperties.FrameWidth, 640);
            _cap.Set(VideoCaptureProperties.FrameHeight, 480);
            _cap.Set(VideoCaptureProperties.Fps, 30);

            _running = true;
            _thread = new Thread(() =>
            {
                using var frame = new Mat();
                while (_running && _cap.Read(frame) && !frame.Empty())
                    OnFrame?.Invoke(frame.Clone());
            })
            { IsBackground = true };

            _thread.Start();
        }

        public void Stop() => _running = false;
        public void Dispose() { Stop(); _cap?.Dispose(); }
    }
}