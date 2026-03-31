using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ServoController
{
    public partial class Form1 : Form
    {
        private SerialPortNative _serial;
        private SequenceLogger _logger;
        private CancellationTokenSource _cts;

        private const byte SLAVE_ID = 0x01;
        private const ushort ADDR_P2_10 = 0x0214;
        private const ushort ADDR_P1_12 = 0x0118;
        private const ushort SERVO_ON = 0x0001;
        private const ushort SERVO_OFF = 0x0000;

        public Form1()
        {
            InitializeComponent();
            _logger = new SequenceLogger(true);
            PopulatePortNames();
            AppendLog("Application started. Select COM port and click Connect.");
        }

        // -------------------------------------------------------
        // Populate COM ports
        // -------------------------------------------------------
        private void PopulatePortNames()
        {
            cmbPort.Items.Clear();
            string[] ports = SerialPortNative.GetPortNames();
            foreach (string p in ports)
                cmbPort.Items.Add(p);

            int idx = cmbPort.FindStringExact("COM13");
            if (idx >= 0)
                cmbPort.SelectedIndex = idx;
            else if (cmbPort.Items.Count > 0)
                cmbPort.SelectedIndex = 0;
        }

        // -------------------------------------------------------
        // Connect / Disconnect
        // -------------------------------------------------------
        private void btnConnect_Click(object sender, EventArgs e)
        {
            if (_serial != null && _serial.IsOpen)
            {
                _serial.Close();
                _serial.Dispose();
                _serial = null;
                btnConnect.Text = "Connect";
                btnConnect.BackColor = System.Drawing.Color.LightGreen;
                SetControlState(false);
                AppendLog("Disconnected.");
                return;
            }

            if (cmbPort.SelectedItem == null)
            {
                MessageBox.Show("Please select a COM port.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string portName = cmbPort.SelectedItem.ToString();
            _serial = new SerialPortNative(portName, 38400);
            _serial.ReadTimeoutMs = 500;
            _serial.OnLog += AppendLog;

            if (_serial.Open())
            {
                btnConnect.Text = "Disconnect";
                btnConnect.BackColor = System.Drawing.Color.Salmon;
                SetControlState(true);
                AppendLog("Connected to " + portName + " at 38400 baud, 8N2");
            }
            else
            {
                _serial = null;
                MessageBox.Show(
                    "Failed to open " + portName + ".\nCheck port name and permissions.",
                    "Connection Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // -------------------------------------------------------
        // Refresh ports
        // -------------------------------------------------------
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            PopulatePortNames();
            AppendLog("Port list refreshed.");
        }

        // -------------------------------------------------------
        // Clear log
        // -------------------------------------------------------
        private void btnClearLog_Click(object sender, EventArgs e)
        {
            txtLog.Clear();
        }

        // -------------------------------------------------------
        // Start sequence
        // -------------------------------------------------------
        private void btnStart_Click(object sender, EventArgs e)
        {
            int startVal = (int)nudStart.Value;
            int endVal = (int)nudEnd.Value;
            int stepVal = (int)nudStep.Value;
            int waitSec = (int)nudWait.Value;

            if (startVal > endVal)
            {
                MessageBox.Show("Start value must be <= End value.", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _cts = new CancellationTokenSource();
            CancellationToken token = _cts.Token;

            btnStart.Enabled = false;
            btnStop.Enabled = true;
            progressBar.Value = 0;

            _logger.LogSequenceStart(startVal, endVal, stepVal, waitSec);
            AppendLog(string.Format(
                "Sequence started: {0} to {1}, step {2}, wait {3}s",
                startVal, endVal, stepVal, waitSec));

            Task.Run(() => RunSequence(startVal, endVal, stepVal, waitSec, token));
        }

        // -------------------------------------------------------
        // Stop sequence
        // -------------------------------------------------------
        private void btnStop_Click(object sender, EventArgs e)
        {
            if (_cts != null)
            {
                _cts.Cancel();
                AppendLog("Stop requested by user.");
                _logger.LogSequenceEnd(false);
            }
        }

        // -------------------------------------------------------
        // Sequence worker
        // -------------------------------------------------------
        private void RunSequence(
            int startVal, int endVal, int stepVal,
            int waitSec, CancellationToken token)
        {
            int stepIndex = 0;
            bool success = false;
            int total = ((endVal - startVal) / stepVal) + 1;

            try
            {
                // ═══════════════════════════════════════════════
                // START SERVO ONCE before the loop
                // ═══════════════════════════════════════════════
                AppendLog("Starting servo (P2-10 = 1)...");
                bool ok = _serial.WriteRegister(SLAVE_ID, ADDR_P2_10, SERVO_ON);
                if (!ok)
                {
                    AppendLog("FAILED to start servo. Sequence aborted.");
                    return;
                }
                AppendLog("Servo ON.");
                Thread.Sleep(300); // small settle delay

                // ═══════════════════════════════════════════════
                // LOOP: only change torque each step
                // ═══════════════════════════════════════════════
                for (int torque = startVal; torque <= endVal; torque += stepVal)
                {
                    if (token.IsCancellationRequested) break;

                    stepIndex++;
                    UpdateProgress(stepIndex, total, torque);

                    // Set torque (P1-12)
                    AppendLog(string.Format(
                        "[Step {0}/{1}] Setting P1-12 = {2}",
                        stepIndex, total, torque));

                    ok = _serial.WriteRegister(SLAVE_ID, ADDR_P1_12, (ushort)torque);

                    if (!ok)
                    {
                        AppendLog(string.Format(
                            "[Step {0}/{1}] FAILED to set torque = {2}. Aborting.",
                            stepIndex, total, torque));
                        _logger.LogStep(stepIndex, torque, false);
                        break;
                    }

                    _logger.LogStep(stepIndex, torque, true);

                    // Wait
                    AppendLog(string.Format(
                        "[Step {0}/{1}] Waiting {2}s...",
                        stepIndex, total, waitSec));

                    int waited = 0;
                    while (waited < waitSec * 1000)
                    {
                        if (token.IsCancellationRequested) break;
                        Thread.Sleep(100);
                        waited += 100;
                    }

                    if (token.IsCancellationRequested) break;
                }

                if (!token.IsCancellationRequested)
                {
                    success = true;
                    AppendLog("All steps completed successfully.");
                    _logger.LogSequenceEnd(true);
                }
            }
            catch (Exception ex)
            {
                AppendLog("Sequence error: " + ex.Message);
            }
            finally
            {
                // ═══════════════════════════════════════════════
                // STOP SERVO ONCE after the loop (always)
                // ═══════════════════════════════════════════════
                AppendLog("Stopping servo (P2-10 = 0)...");
                bool stopOk = _serial.WriteRegister(SLAVE_ID, ADDR_P2_10, SERVO_OFF);
                AppendLog(stopOk ? "Servo OFF." : "WARNING: Failed to stop servo!");

                SafeInvoke(() =>
                {
                    btnStart.Enabled = true;
                    btnStop.Enabled = false;
                    lblStatus.Text = success ? "Completed" : "Stopped";
                    if (success) progressBar.Value = 100;
                });
            }
        }

        // -------------------------------------------------------
        // Helpers
        // -------------------------------------------------------
        private void UpdateProgress(int step, int total, int torque)
        {
            int pct = (int)((double)step / total * 100.0);
            pct = Math.Max(0, Math.Min(100, pct));
            SafeInvoke(() =>
            {
                progressBar.Value = pct;
                lblStatus.Text = string.Format(
                    "Step {0}/{1}  |  Torque = {2}  |  {3}%",
                    step, total, torque, pct);
            });
        }

        private void AppendLog(string message)
        {
            SafeInvoke(() =>
            {
                txtLog.AppendText(message + Environment.NewLine);
                txtLog.ScrollToCaret();
            });
        }

        private void SafeInvoke(Action action)
        {
            if (IsDisposed) return;
            if (InvokeRequired)
            {
                try { Invoke(action); }
                catch { }
            }
            else
            {
                action();
            }
        }

        private void SetControlState(bool connected)
        {
            btnStart.Enabled = connected;
            btnStop.Enabled = false;
            nudStart.Enabled = connected;
            nudEnd.Enabled = connected;
            nudStep.Enabled = connected;
            nudWait.Enabled = connected;
        }

        // -------------------------------------------------------
        // Form closing
        // -------------------------------------------------------
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            _cts?.Cancel();
            if (_serial != null && _serial.IsOpen)
            {
                _serial.WriteRegister(SLAVE_ID, ADDR_P2_10, SERVO_OFF);
                _serial.Close();
                _serial.Dispose();
            }
        }
    }
}
