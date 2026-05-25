using System;

namespace EyeMouseAssist.Models
{
    public class CalibrationProfile
    {
        public float BasePitch { get; set; } = 0f;
        public float BaseYaw { get; set; } = 0f;
        public float BaseRoll { get; set; } = 0f;
        public float GazeSensitivity { get; set; } = 1.0f;
        public float HeadSensitivity { get; set; } = 0.6f;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsCalibrated { get; set; } = false;
    }
}