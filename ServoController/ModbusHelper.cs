using System;
using System.Collections.Generic;

namespace ServoController
{
    public static class ModbusHelper
    {
        // Modbus RTU CRC16 calculation
        public static ushort CalculateCRC(byte[] data)
        {
            ushort crc = 0xFFFF;
            for (int i = 0; i < data.Length; i++)
            {
                crc ^= data[i];
                for (int j = 0; j < 8; j++)
                {
                    if ((crc & 0x0001) != 0)
                        crc = (ushort)((crc >> 1) ^ 0xA001);
                    else
                        crc >>= 1;
                }
            }
            return crc;
        }

        // Build Modbus RTU Write Single Register (FC06) frame
        public static byte[] BuildWriteSingleRegister(byte slaveId, ushort address, ushort value)
        {
            byte[] frame = new byte[8];
            frame[0] = slaveId;
            frame[1] = 0x06;
            frame[2] = (byte)(address >> 8);
            frame[3] = (byte)(address & 0xFF);
            frame[4] = (byte)(value >> 8);
            frame[5] = (byte)(value & 0xFF);

            ushort crc = CalculateCRC(new byte[] { frame[0], frame[1], frame[2], frame[3], frame[4], frame[5] });
            frame[6] = (byte)(crc & 0xFF);
            frame[7] = (byte)(crc >> 8);
            return frame;
        }

        // Build Modbus RTU Read Holding Registers (FC03) frame
        public static byte[] BuildReadHoldingRegisters(byte slaveId, ushort startAddress, ushort quantity)
        {
            byte[] frame = new byte[8];
            frame[0] = slaveId;
            frame[1] = 0x03;
            frame[2] = (byte)(startAddress >> 8);
            frame[3] = (byte)(startAddress & 0xFF);
            frame[4] = (byte)(quantity >> 8);
            frame[5] = (byte)(quantity & 0xFF);

            ushort crc = CalculateCRC(new byte[] { frame[0], frame[1], frame[2], frame[3], frame[4], frame[5] });
            frame[6] = (byte)(crc & 0xFF);
            frame[7] = (byte)(crc >> 8);
            return frame;
        }

        // Validate response CRC
        public static bool ValidateCRC(byte[] response)
        {
            if (response == null || response.Length < 4)
                return false;

            byte[] dataOnly = new byte[response.Length - 2];
            Array.Copy(response, dataOnly, dataOnly.Length);

            ushort calculatedCrc = CalculateCRC(dataOnly);
            ushort receivedCrc = (ushort)(response[response.Length - 2] | (response[response.Length - 1] << 8));

            return calculatedCrc == receivedCrc;
        }

        // Parse FC06 response (echo of request)
        public static bool ParseWriteResponse(byte[] response, byte expectedSlaveId, ushort expectedAddress, ushort expectedValue)
        {
            if (response == null || response.Length < 8)
                return false;
            if (!ValidateCRC(response))
                return false;
            if (response[0] != expectedSlaveId)
                return false;
            if (response[1] != 0x06)
                return false;

            ushort addr = (ushort)((response[2] << 8) | response[3]);
            ushort val = (ushort)((response[4] << 8) | response[5]);

            return addr == expectedAddress && val == expectedValue;
        }

        // Parse FC03 response - returns register values
        public static ushort[] ParseReadResponse(byte[] response, byte expectedSlaveId)
        {
            if (response == null || response.Length < 5)
                return null;
            if (!ValidateCRC(response))
                return null;
            if (response[0] != expectedSlaveId)
                return null;
            if (response[1] != 0x03)
                return null;

            int byteCount = response[2];
            int regCount = byteCount / 2;
            ushort[] registers = new ushort[regCount];

            for (int i = 0; i < regCount; i++)
            {
                registers[i] = (ushort)((response[3 + i * 2] << 8) | response[4 + i * 2]);
            }
            return registers;
        }

        // Check if response is a Modbus exception
        public static bool IsException(byte[] response, out byte exceptionCode)
        {
            exceptionCode = 0;
            if (response == null || response.Length < 3)
                return false;

            // Exception responses have bit 7 set in function code
            if ((response[1] & 0x80) != 0)
            {
                exceptionCode = response[2];
                return true;
            }
            return false;
        }

        // Get exception description
        public static string GetExceptionDescription(byte code)
        {
            switch (code)
            {
                case 0x01: return "Illegal Function";
                case 0x02: return "Illegal Data Address";
                case 0x03: return "Illegal Data Value";
                case 0x04: return "Slave Device Failure";
                case 0x05: return "Acknowledge";
                case 0x06: return "Slave Device Busy";
                case 0x07: return "Memory Parity Error";
                case 0x08: return "Gateway Path Unavailable";
                case 0x0A: return "Gateway Target Device Failed to Respond";
                default: return string.Format("Unknown Exception 0x{0:X2}", code);
            }
        }

        // Convert byte array to hex string for logging
        public static string ToHexString(byte[] data)
        {
            if (data == null || data.Length == 0)
                return string.Empty;

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            for (int i = 0; i < data.Length; i++)
            {
                sb.Append(string.Format("{0:X2}", data[i]));
                if (i < data.Length - 1)
                    sb.Append(" ");
            }
            return sb.ToString();
        }

        // Known servo register addresses
        public static class Registers
        {
            public const ushort P1_12_InternalTorqueCmd1 = 0x010C;
            public const ushort P2_10_ServoOnOff = 0x0214;
            public const ushort P2_12_DI2_Function = 0x0216;
            public const ushort P2_15_DI5_Function = 0x0219;
            public const ushort P4_14_Custom = 0x040E;
        }
    }
}
