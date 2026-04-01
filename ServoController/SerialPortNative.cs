using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace ServoController
{
    // Serial port using Windows API directly - no NuGet required
    public class SerialPortNative : IDisposable
    {
        // -------------------------------------------------------
        // Windows API constants
        // -------------------------------------------------------
        private const uint GENERIC_READ = 0x80000000;
        private const uint GENERIC_WRITE = 0x40000000;
        private const uint OPEN_EXISTING = 3;
        private const uint FILE_FLAG_OVERLAPPED = 0x40000000;
        private const int INVALID_HANDLE = -1;

        private const int PURGE_TXABORT = 0x0001;
        private const int PURGE_RXABORT = 0x0002;
        private const int PURGE_TXCLEAR = 0x0004;
        private const int PURGE_RXCLEAR = 0x0008;

        // -------------------------------------------------------
        // Windows API structs
        // -------------------------------------------------------
        [StructLayout(LayoutKind.Sequential)]
        private struct DCB
        {
            public uint DCBlength;
            public uint BaudRate;
            public uint Flags;
            public ushort wReserved;
            public ushort XonLim;
            public ushort XoffLim;
            public byte ByteSize;
            public byte Parity;
            public byte StopBits;
            public byte XonChar;
            public byte XoffChar;
            public byte ErrorChar;
            public byte EofChar;
            public byte EvtChar;
            public ushort wReserved1;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct COMMTIMEOUTS
        {
            public uint ReadIntervalTimeout;
            public uint ReadTotalTimeoutMultiplier;
            public uint ReadTotalTimeoutConstant;
            public uint WriteTotalTimeoutMultiplier;
            public uint WriteTotalTimeoutConstant;
        }

        // -------------------------------------------------------
        // Windows API imports
        // -------------------------------------------------------
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr CreateFile(
            string lpFileName,
            uint dwDesiredAccess,
            uint dwShareMode,
            IntPtr lpSecurityAttributes,
            uint dwCreationDisposition,
            uint dwFlagsAndAttributes,
            IntPtr hTemplateFile);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool CloseHandle(IntPtr hObject);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool GetCommState(IntPtr hFile, ref DCB lpDCB);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool SetCommState(IntPtr hFile, ref DCB lpDCB);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool SetCommTimeouts(IntPtr hFile, ref COMMTIMEOUTS lpCommTimeouts);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool WriteFile(
            IntPtr hFile,
            byte[] lpBuffer,
            uint nNumberOfBytesToWrite,
            out uint lpNumberOfBytesWritten,
            IntPtr lpOverlapped);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool ReadFile(
            IntPtr hFile,
            byte[] lpBuffer,
            uint nNumberOfBytesToRead,
            out uint lpNumberOfBytesRead,
            IntPtr lpOverlapped);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool PurgeComm(IntPtr hFile, uint dwFlags);

        [DllImport("kernel32.dll")]
        private static extern uint GetLastError();

        // -------------------------------------------------------
        // Fields
        // -------------------------------------------------------
        private IntPtr _handle = IntPtr.Zero;
        private readonly object _lock = new object();

        public bool IsOpen { get; private set; }
        public string PortName { get; private set; }
        public int BaudRate { get; private set; }
        public int ReadTimeoutMs { get; set; } = 500;

        public event Action<string> OnLog;

        // -------------------------------------------------------
        // Constructor
        // -------------------------------------------------------
        public SerialPortNative(string portName, int baudRate = 38400)
        {
            PortName = portName;
            BaudRate = baudRate;
        }

        // -------------------------------------------------------
        // Open port
        // -------------------------------------------------------
        public bool Open()
        {
            try
            {
                // Use \\.\COMx format for COM ports above COM9
                string portPath = PortName.StartsWith(@"\\")
                    ? PortName
                    : @"\\.\" + PortName;

                _handle = CreateFile(
                    portPath,
                    GENERIC_READ | GENERIC_WRITE,
                    0,
                    IntPtr.Zero,
                    OPEN_EXISTING,
                    0,
                    IntPtr.Zero);

                if (_handle == new IntPtr(INVALID_HANDLE) || _handle == IntPtr.Zero)
                {
                    Log("Failed to open port. Error: " + GetLastError());
                    return false;
                }

                // Configure DCB
                DCB dcb = new DCB();
                dcb.DCBlength = (uint)Marshal.SizeOf(dcb);

                if (!GetCommState(_handle, ref dcb))
                {
                    Log("GetCommState failed. Error: " + GetLastError());
                    CloseHandle(_handle);
                    return false;
                }

                dcb.BaudRate = (uint)BaudRate;
                dcb.ByteSize = 8;
                dcb.Parity = 0;   // No parity
                dcb.StopBits = 2;   // 2 stop bits

                // Flags: fBinary=1, all others=0
                // Bit 0 = fBinary (must be 1)
                dcb.Flags = 1;

                if (!SetCommState(_handle, ref dcb))
                {
                    Log("SetCommState failed. Error: " + GetLastError());
                    CloseHandle(_handle);
                    return false;
                }

                // Set timeouts
                COMMTIMEOUTS timeouts = new COMMTIMEOUTS();
                timeouts.ReadIntervalTimeout = 50;
                timeouts.ReadTotalTimeoutMultiplier = 10;
                timeouts.ReadTotalTimeoutConstant = (uint)ReadTimeoutMs;
                timeouts.WriteTotalTimeoutMultiplier = 10;
                timeouts.WriteTotalTimeoutConstant = 500;

                if (!SetCommTimeouts(_handle, ref timeouts))
                {
                    Log("SetCommTimeouts failed. Error: " + GetLastError());
                    CloseHandle(_handle);
                    return false;
                }

                IsOpen = true;
                Log(string.Format("Port {0} opened at {1} baud, 8N2", PortName, BaudRate));
                return true;
            }
            catch (Exception ex)
            {
                Log("Open exception: " + ex.Message);
                return false;
            }
        }

        // -------------------------------------------------------
        // Close port
        // -------------------------------------------------------
        public void Close()
        {
            try
            {
                if (_handle != IntPtr.Zero && IsOpen)
                {
                    CloseHandle(_handle);
                    _handle = IntPtr.Zero;
                    IsOpen = false;
                    Log("Port " + PortName + " closed.");
                }
            }
            catch (Exception ex)
            {
                Log("Close exception: " + ex.Message);
            }
        }

        // -------------------------------------------------------
        // Send and receive
        // -------------------------------------------------------
        public byte[] SendReceive(byte[] request, int expectedLength, int retries = 2)
        {
            if (!IsOpen)
            {
                Log("ERROR: Port not open.");
                return null;
            }

            lock (_lock)
            {
                for (int attempt = 0; attempt <= retries; attempt++)
                {
                    try
                    {
                        // Clear buffers
                        PurgeComm(_handle,
                            PURGE_TXABORT | PURGE_RXABORT |
                            PURGE_TXCLEAR | PURGE_RXCLEAR);

                        // Write
                        uint written = 0;
                        bool wOk = WriteFile(_handle, request,
                            (uint)request.Length, out written, IntPtr.Zero);

                        if (!wOk || written != request.Length)
                        {
                            Log(string.Format(
                                "Write failed on attempt {0}. Error: {1}",
                                attempt + 1, GetLastError()));
                            Thread.Sleep(50);
                            continue;
                        }

                        Log("TX: " + ModbusHelper.ToHexString(request));

                        // Read response
                        byte[] response = ReadBytes(expectedLength);

                        if (response == null || response.Length == 0)
                        {
                            Log(string.Format(
                                "No response on attempt {0}", attempt + 1));
                            Thread.Sleep(100);
                            continue;
                        }

                        Log("RX: " + ModbusHelper.ToHexString(response));

                        if (!ModbusHelper.ValidateCRC(response))
                        {
                            Log(string.Format(
                                "CRC mismatch on attempt {0}", attempt + 1));
                            Thread.Sleep(50);
                            continue;
                        }

                        return response;
                    }
                    catch (Exception ex)
                    {
                        Log("SendReceive error: " + ex.Message);
                        return null;
                    }
                }
            }
            return null;
        }

        // -------------------------------------------------------
        // Write single Modbus register
        // -------------------------------------------------------
        public bool WriteRegister(byte slaveId, ushort address, ushort value)
        {
            byte[] request = ModbusHelper.BuildWriteSingleRegister(slaveId, address, value);
            byte[] response = SendReceive(request, 8);

            if (response == null)
                return false;

            byte exCode;
            if (ModbusHelper.IsException(response, out exCode))
            {
                Log("Modbus Exception: " + ModbusHelper.GetExceptionDescription(exCode));
                return false;
            }

            return ModbusHelper.ParseWriteResponse(response, slaveId, address, value);
        }

        // -------------------------------------------------------
        // Read holding registers
        // -------------------------------------------------------
        public ushort[] ReadRegisters(byte slaveId, ushort startAddress, ushort quantity)
        {
            byte[] request = ModbusHelper.BuildReadHoldingRegisters(slaveId, startAddress, quantity);
            int respLen = 5 + quantity * 2;
            byte[] response = SendReceive(request, respLen);

            if (response == null)
                return null;

            byte exCode;
            if (ModbusHelper.IsException(response, out exCode))
            {
                Log("Modbus Exception: " + ModbusHelper.GetExceptionDescription(exCode));
                return null;
            }

            return ModbusHelper.ParseReadResponse(response, slaveId);
        }

        // -------------------------------------------------------
        // Read bytes from port with timeout
        // -------------------------------------------------------
        private byte[] ReadBytes(int maxCount)
        {
            byte[] buffer = new byte[maxCount];
            uint received = 0;
            int elapsed = 0;
            int timeout = ReadTimeoutMs;

            while (elapsed < timeout)
            {
                uint bytesRead = 0;
                bool ok = ReadFile(_handle, buffer,
                    (uint)(maxCount - received), out bytesRead, IntPtr.Zero);

                if (ok && bytesRead > 0)
                {
                    received += bytesRead;
                    if (received >= maxCount)
                        break;
                }
                else
                {
                    Thread.Sleep(10);
                    elapsed += 10;
                }
            }

            if (received == 0)
                return null;

            byte[] result = new byte[received];
            Array.Copy(buffer, result, received);
            return result;
        }

        // -------------------------------------------------------
        // Get available COM ports via registry
        // -------------------------------------------------------
        public static string[] GetPortNames()
        {
            System.Collections.Generic.List<string> ports =
                new System.Collections.Generic.List<string>();

            try
            {
                Microsoft.Win32.RegistryKey key = Microsoft.Win32.Registry.LocalMachine
                    .OpenSubKey(@"HARDWARE\DEVICEMAP\SERIALCOMM");

                if (key != null)
                {
                    foreach (string name in key.GetValueNames())
                    {
                        object val = key.GetValue(name);
                        if (val != null)
                            ports.Add(val.ToString());
                    }
                    key.Close();
                }
            }
            catch { }

            // Fallback: try COM1-COM20
            if (ports.Count == 0)
            {
                for (int i = 1; i <= 20; i++)
                    ports.Add("COM" + i);
            }

            ports.Sort();
            return ports.ToArray();
        }

        private void Log(string msg)
        {
            OnLog?.Invoke(string.Format("[{0:HH:mm:ss.fff}] {1}", DateTime.Now, msg));
        }

        public void Dispose()
        {
            Close();
        }


        public bool ReadRegister(byte slaveId, ushort address, out ushort value)
        {
            value = 0;
            try
            {
                // FC03 — read 1 register
                // Response length = 5 + (1 register × 2 bytes) = 7 bytes
                byte[] request = ModbusHelper.BuildReadHoldingRegisters(slaveId, address, 1);
                byte[] response = SendReceive(request, 7);

                if (response == null || response.Length < 7)
                {
                    Log("ReadRegister: no response or too short.");
                    return false;
                }

                // Check for Modbus exception response
                byte exCode;
                if (ModbusHelper.IsException(response, out exCode))
                {
                    Log("ReadRegister Modbus Exception: " +
                        ModbusHelper.GetExceptionDescription(exCode));
                    return false;
                }

                // FC03 response layout:
                // [0] SlaveID  [1] 0x03  [2] ByteCount(=2)
                // [3] Hi       [4] Lo    [5] CRC_Lo  [6] CRC_Hi
                value = (ushort)((response[3] << 8) | response[4]);
                return true;
            }
            catch (Exception ex)
            {
                Log("ReadRegister error: " + ex.Message);
                return false;
            }
        }


    }
}
