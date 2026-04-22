using System;

namespace ServoController
{
    [Serializable]
    public class AppSettings
    {
        public string ComPort { get; set; } = "";
        public decimal StartTorque { get; set; } = 0;
        public decimal EndTorque { get; set; } = 100;
        public decimal Step { get; set; } = 10;
        public decimal Wait { get; set; } = 1000;
        public double MaxTorque { get; set; } = 7.16;
    }
}
