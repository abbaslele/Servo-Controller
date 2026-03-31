using System;
using System.IO;
using System.Text;

namespace ServoController
{
    public class SequenceLogger
    {
        private string _logFilePath;
        private bool _fileLogging;

        public SequenceLogger(bool enableFileLogging = true)
        {
            _fileLogging = enableFileLogging;
            if (_fileLogging)
            {
                string folder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "ServoLogs");

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fileName = string.Format(
                    "ServoLog_{0}.txt",
                    DateTime.Now.ToString("yyyyMMdd_HHmmss"));

                _logFilePath = Path.Combine(folder, fileName);
            }
        }

        public void LogInfo(string message)
        {
            WriteEntry("INFO", message);
        }

        public void LogError(string message)
        {
            WriteEntry("ERROR", message);
        }

        public void LogTx(byte[] data)
        {
            WriteEntry("TX", ModbusHelper.ToHexString(data));
        }

        public void LogRx(byte[] data)
        {
            WriteEntry("RX", ModbusHelper.ToHexString(data));
        }

        public void LogStep(int stepNumber, int torqueValue, bool success)
        {
            string msg = string.Format(
                "Step {0} | Torque={1} | {2}",
                stepNumber,
                torqueValue,
                success ? "OK" : "FAILED");

            WriteEntry("STEP", msg);
        }

        public void LogSequenceStart(int startTorque, int endTorque, int step, int waitSec)
        {
            WriteEntry("SEQ", string.Format(
                "Sequence Start -> From={0} To={1} Step={2} Wait={3}s",
                startTorque, endTorque, step, waitSec));
        }

        public void LogSequenceEnd(bool completed)
        {
            WriteEntry("SEQ", completed ? "Sequence Completed OK" : "Sequence Stopped by User");
        }

        private void WriteEntry(string level, string message)
        {
            string line = string.Format(
                "[{0:yyyy-MM-dd HH:mm:ss.fff}] [{1,-5}] {2}",
                DateTime.Now,
                level,
                message);

            if (_fileLogging && _logFilePath != null)
            {
                try
                {
                    File.AppendAllText(_logFilePath, line + Environment.NewLine, Encoding.UTF8);
                }
                catch { }
            }
        }

        public string GetLogFilePath()
        {
            return _logFilePath ?? string.Empty;
        }


    }
}
