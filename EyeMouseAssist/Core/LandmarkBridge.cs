using OpenCvSharp;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace EyeMouseAssist.Core
{
    public class LandmarkData
    {
        public Point2f[] Landmarks { get; set; } = Array.Empty<Point2f>();
        public float Pitch { get; set; }
        public float Yaw { get; set; }
        public float Roll { get; set; }
        public float EAR { get; set; } = 0.3f;
        public bool FaceDetected { get; set; }
    }

    public class LandmarkBridge : IDisposable
    {
        private TcpListener _server;
        private Thread _thread;
        private bool _running;

        public event Action<LandmarkData> OnLandmarkReceived;

        public void Start(int port = 5050)
        {
            _server = new TcpListener(IPAddress.Loopback, port);
            _server.Start();
            _running = true;

            _thread = new Thread(() =>
            {
                while (_running)
                {
                    try
                    {
                        using var client = _server.AcceptTcpClient();
                        using var stream = client.GetStream();
                        using var reader = new System.IO.StreamReader(stream, Encoding.UTF8);

                        string line;
                        while (_running && (line = reader.ReadLine()) != null)
                        {
                            if (string.IsNullOrWhiteSpace(line)) continue;
                            var data = ParseLandmarks(line);
                            if (data != null)
                                OnLandmarkReceived?.Invoke(data);
                        }
                    }
                    catch { }
                }
            })
            { IsBackground = true };

            _thread.Start();
        }

        private LandmarkData ParseLandmarks(string json)
        {
            try
            {
                var doc = System.Text.Json.JsonDocument.Parse(json);
                var root = doc.RootElement;

                bool faceDetected = root.GetProperty("face_detected").GetBoolean();

                if (!faceDetected)
                    return new LandmarkData { FaceDetected = false };

                var data = new LandmarkData
                {
                    Pitch = root.GetProperty("pitch").GetSingle(),
                    Yaw = root.GetProperty("yaw").GetSingle(),
                    Roll = root.GetProperty("roll").GetSingle(),
                    EAR = root.TryGetProperty("ear", out var earProp)
                                   ? earProp.GetSingle() : 0.3f,
                    FaceDetected = true
                };

                var lmArray = root.GetProperty("landmarks");
                int count = lmArray.GetArrayLength();
                var points = new Point2f[count];
                int i = 0;

                foreach (var lm in lmArray.EnumerateArray())
                {
                    float x = lm.GetProperty("x").GetSingle();
                    float y = lm.GetProperty("y").GetSingle();
                    points[i++] = new Point2f(x, y);
                }

                data.Landmarks = points;
                return data;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Parse hata: {ex.Message}");
                return new LandmarkData { FaceDetected = false };
            }
        }

        public void Stop() => _running = false;
        public void Dispose() { Stop(); _server?.Stop(); }
    }
}