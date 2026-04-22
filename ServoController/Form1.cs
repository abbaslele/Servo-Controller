using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace ServoController
{
    public partial class Form1 : Form
    {
        private SerialPortNative _serial;
        private SequenceLogger _logger;
        private CancellationTokenSource _cts;

        // ── Modbus addresses ────────────────────────────────────
        private const byte SLAVE_ID = 0x01;
        private const ushort ADDR_P2_10 = 0x0214;   // Servo ON/OFF
        private const ushort ADDR_P1_12 = 0x010C;   // Torque command
        private const ushort ADDR_ACTUAL_TORQUE = 0x0016;   // P0-11 actual torque
        private const ushort SERVO_ON = 0x0001;
        private const ushort SERVO_OFF = 0x0000;

        // ── Chart ────────────────────────────────────────────────
        private Chart _chart;
        private ChartArea _chartArea;
        private Series _seriesCommanded;
        private Series _seriesActual;
        private DateTime _sequenceStartTime;

        // ── Chart Tooltip ─────────────────────────────────────────
        private Label _chartTooltipLabel;
        private VerticalLineAnnotation _crosshairV;
        private HorizontalLineAnnotation _crosshairH;


        // ── Data storage (for export / review) ──────────────────
        private readonly List<(double time, int commanded, int actual)> _chartData
            = new List<(double, int, int)>();

        public Form1()
        {
            InitializeComponent();
            ApplyDarkTheme();
            _logger = new SequenceLogger(true);
            BuildChart();
            PopulatePortNames();
            AppendLog("Application started. Select COM port and click Connect.");
            LoadSettings();
        }

        // ═══════════════════════════════════════════════════════
        // CHART BUILDER
        // ═══════════════════════════════════════════════════════
        private void BuildChart()
        {
            _chart = new Chart
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.White,
            };

            // ── Chart area ──────────────────────────────────────
            _chartArea = new ChartArea("main")
            {
                BackColor = Color.FromArgb(20, 20, 20),
            };

            StyleAxis(_chartArea.AxisX, "Time (s)");
            StyleAxis(_chartArea.AxisY, "Torque");

            _chartArea.AxisX.LabelStyle.ForeColor = Color.LightGray;
            _chartArea.AxisY.LabelStyle.ForeColor = Color.LightGray;
            _chartArea.AxisX.MajorGrid.LineColor = Color.FromArgb(60, 60, 60);
            _chartArea.AxisY.MajorGrid.LineColor = Color.FromArgb(60, 60, 60);
            _chartArea.AxisX.LineColor = Color.Gray;
            _chartArea.AxisY.LineColor = Color.Gray;

            _chart.ChartAreas.Add(_chartArea);

            // ── Legend ──────────────────────────────────────────
            var legend = new Legend("main")
            {
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.White,
                Docking = Docking.Top,
            };
            _chart.Legends.Add(legend);

            // ── Series: Commanded ────────────────────────────────
            _seriesCommanded = new Series("Commanded")
            {
                ChartType = SeriesChartType.Line,
                Color = Color.DodgerBlue,
                BorderWidth = 2,
                IsVisibleInLegend = true,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 6,
                MarkerColor = Color.DodgerBlue,
                XValueType = ChartValueType.Double,
                YValueType = ChartValueType.Int32,
                Legend = "main",
                ChartArea = "main",
            };

            // ── Series: Actual ───────────────────────────────────
            _seriesActual = new Series("Actual (P0-11)")
            {
                ChartType = SeriesChartType.Line,
                Color = Color.OrangeRed,
                BorderWidth = 2,
                BorderDashStyle = ChartDashStyle.Dash,
                IsVisibleInLegend = true,
                MarkerStyle = MarkerStyle.Diamond,
                MarkerSize = 6,
                MarkerColor = Color.OrangeRed,
                XValueType = ChartValueType.Double,
                YValueType = ChartValueType.Int32,
                Legend = "main",
                ChartArea = "main",
            };

            _chart.Series.Add(_seriesCommanded);
            _chart.Series.Add(_seriesActual);

            // ── Title ────────────────────────────────────────────
            _chart.Titles.Add(new Title(
                "Torque: Commanded vs Actual",
                Docking.Top,
                new Font("Segoe UI", 11, FontStyle.Bold),
                Color.White));

            // ── Add to form ──────────────────────────────────────
            // Place the chart in a Panel you've added in designer (pnlChart)
            // OR just add directly to the form:
            pnlChart.Controls.Add(_chart);
            _chart.MouseMove += Chart_MouseMove;
            _chart.MouseLeave += Chart_MouseLeave;

            // ── Crosshair annotations ────────────────────────────────
            _crosshairV = new VerticalLineAnnotation
            {
                AxisX = _chartArea.AxisX,
                AllowMoving = false,
                IsInfinitive = true,
                ClipToChartArea = "main",
                LineColor = Color.FromArgb(160, Color.Yellow),
                LineDashStyle = ChartDashStyle.Dash,
                LineWidth = 1,
                Visible = false
            };
            _crosshairH = new HorizontalLineAnnotation
            {
                AxisX = _chartArea.AxisX,
                AxisY = _chartArea.AxisY,
                AllowMoving = false,
                IsInfinitive = true,
                ClipToChartArea = "main",
                LineColor = Color.FromArgb(160, Color.Yellow),
                LineDashStyle = ChartDashStyle.Dash,
                LineWidth = 1,
                Visible = false
            };
            _chart.Annotations.Add(_crosshairV);
            _chart.Annotations.Add(_crosshairH);

            // ── Tooltip floating label ───────────────────────────────
            _chartTooltipLabel = new Label
            {
                AutoSize = true,
                BackColor = Color.FromArgb(220, 20, 20, 20),
                ForeColor = Color.LimeGreen,
                Font = new Font("Consolas", 9f, FontStyle.Bold),
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(6, 3, 6, 3),
                Visible = false,
                Text = ""
            };

            // Add label to pnlChart (safe — no Parent null issue)
            pnlChart.Controls.Add(_chartTooltipLabel);
            _chartTooltipLabel.BringToFront();
        }

        private static void StyleAxis(Axis axis, string title)
        {
            axis.Title = title;
            axis.TitleForeColor = Color.LightGray;
            axis.TitleFont = new Font("Segoe UI", 9, FontStyle.Bold);
            axis.Interval = 0;           // auto
        }

        // ═══════════════════════════════════════════════════════
        // RESET CHART (called before each new sequence)
        // ═══════════════════════════════════════════════════════
        private void ResetChart()
        {
            SafeInvoke(() =>
            {
                _seriesCommanded.Points.Clear();
                _seriesActual.Points.Clear();
                _chartData.Clear();
                _chartArea.AxisX.Minimum = 0;
                _chartArea.AxisX.Maximum = double.NaN;   // auto
                _chartArea.AxisY.Minimum = double.NaN;
                _chartArea.AxisY.Maximum = double.NaN;
            });
        }

        // ═══════════════════════════════════════════════════════
        // ADD ONE POINT TO CHART (thread-safe)
        // ═══════════════════════════════════════════════════════
        private void PlotPoint(double timeSec, int commanded, int actual)
        {
            actual = Math.Abs(actual / 10);

            double maxNm = (double)nudMaxTorqueNm.Value;
            bool useNm = maxNm > 0;

            double cmdPlot = useNm ? commanded * maxNm / 100.0 : commanded;
            double actPlot = useNm ? actual * maxNm / 100.0 : actual;
            string yUnit = useNm ? "Torque (N·m)" : "Torque (%)";

            _chartData.Add((timeSec, commanded, actual));

            SafeInvoke(() =>
            {
                _chartArea.AxisY.Title = yUnit;

                _seriesCommanded.Points.AddXY(timeSec, cmdPlot);
                _seriesActual.Points.AddXY(timeSec, actPlot);

                double minVal = Math.Min(cmdPlot, actPlot);
                double maxVal = Math.Max(cmdPlot, actPlot);

                if (_seriesCommanded.Points.Count > 1)
                {
                    foreach (DataPoint p in _seriesCommanded.Points)
                    {
                        minVal = Math.Min(minVal, p.YValues[0]);
                        maxVal = Math.Max(maxVal, p.YValues[0]);
                    }
                    foreach (DataPoint p in _seriesActual.Points)
                    {
                        minVal = Math.Min(minVal, p.YValues[0]);
                        maxVal = Math.Max(maxVal, p.YValues[0]);
                    }
                }

                double padding = Math.Max(0.01, (maxVal - minVal) * 0.1);
                _chartArea.AxisY.Minimum = minVal - padding;
                _chartArea.AxisY.Maximum = maxVal + padding;
            });
        }

        // ═══════════════════════════════════════════════════════
        //  CHART MouseMove and MouseLeave Handlers
        // ═══════════════════════════════════════════════════════
        private void Chart_MouseMove(object sender, MouseEventArgs e)
        {
            try
            {
                var result = _chart.HitTest(e.X, e.Y);

                // Only show when cursor is inside the plot area
                if (result.ChartArea == null)
                {
                    _chartTooltipLabel.Visible = false;
                    _crosshairV.Visible = false;
                    _crosshairH.Visible = false;
                    return;
                }

                // ── Convert pixel → axis value ───────────────────
                double xVal = _chartArea.AxisX.PixelPositionToValue(e.X);
                double yVal = _chartArea.AxisY.PixelPositionToValue(e.Y);

                // ── Snap to nearest data point ───────────────────
                string snapInfo = "";
                double snapThreshold = 1.0;

                foreach (Series s in _chart.Series)
                {
                    foreach (DataPoint dp in s.Points)
                    {
                        double dx = Math.Abs(dp.XValue - xVal);
                        double dy = Math.Abs(dp.YValues[0] - yVal);
                        if (dx < snapThreshold && dy < snapThreshold)
                        {
                            snapInfo = $"\n● {s.Name}: ({dp.XValue:F2}, {dp.YValues[0]:F2})";
                            xVal = dp.XValue;
                            yVal = dp.YValues[0];
                            break;
                        }
                    }
                    if (snapInfo != "") break;
                }

                // ── Update crosshair position ────────────────────
                _crosshairV.X = xVal;
                _crosshairH.Y = yVal;
                _crosshairV.Visible = true;
                _crosshairH.Visible = true;

                // ── Update label text ────────────────────────────
                _chartTooltipLabel.Text = $"X: {xVal:F3}  Y: {yVal:F3}" + snapInfo;

                // ── Position label near cursor, keep inside panel ─
                int lx = e.X + 14;
                int ly = e.Y - _chartTooltipLabel.Height - 6;

                if (lx + _chartTooltipLabel.Width > pnlChart.Width)
                    lx = e.X - _chartTooltipLabel.Width - 14;
                if (ly < 0)
                    ly = e.Y + 14;

                _chartTooltipLabel.Location = new Point(lx, ly);
                _chartTooltipLabel.Visible = true;
                _chartTooltipLabel.BringToFront();
            }
            catch { /* Ignore transient pixel-to-value errors */ }
        }

        // ─────────────────────────────────────────────────────────
        private void Chart_MouseLeave(object sender, EventArgs e)
        {
            _chartTooltipLabel.Visible = false;
            _crosshairV.Visible = false;
            _crosshairH.Visible = false;
        }


        // ═══════════════════════════════════════════════════════
        // SEQUENCE WORKER  ← core logic lives here
        // ═══════════════════════════════════════════════════════
        private void RunSequence(
            int startVal, int endVal, int stepVal,
            int waitSec, CancellationToken token)
        {
            bool success = false;
            int total = ((endVal - startVal) / stepVal) + 1;
            int stepIndex = 0;

            ResetChart();
            _sequenceStartTime = DateTime.Now;

            try
            {
                // ────────────────────────────────────────────────
                // START SERVO ONCE
                // ────────────────────────────────────────────────
                AppendLog("Starting servo (P2-10 = 1)...");
                bool ok = _serial.WriteRegister(SLAVE_ID, ADDR_P2_10, SERVO_ON);
                if (!ok)
                {
                    AppendLog("FAILED to start servo. Sequence aborted.");
                    return;
                }
                AppendLog("Servo ON.");
                Thread.Sleep(300);

                // ────────────────────────────────────────────────
                // TORQUE LOOP
                // ────────────────────────────────────────────────
                for (int torque = startVal; torque <= endVal; torque += stepVal)
                {
                    if (token.IsCancellationRequested) break;

                    stepIndex++;
                    UpdateProgress(stepIndex, total, torque);

                    // 1. Write commanded torque ──────────────────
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

                    // 2. Read actual torque (P0-11) ───────────────
                    Thread.Sleep(50); // short settle before reading

                    ushort rawActual = 0;
                    bool readOk = _serial.ReadRegister(
                                            SLAVE_ID,
                                            ADDR_ACTUAL_TORQUE,
                                            out rawActual);

                    int actualTorque = readOk ? (short)rawActual : 0;
                    // cast to (short) handles signed 16-bit values from servo

                    double elapsed = (DateTime.Now - _sequenceStartTime).TotalSeconds;

                    AppendLog(string.Format(
                        "[Step {0}/{1}] Commanded={2}  Actual={3}  t={4:F1}s",
                        stepIndex, total, torque,
                        readOk ? actualTorque.ToString() : "READ FAIL",
                        elapsed));

                    // 3. Plot both values ─────────────────────────
                    PlotPoint(elapsed, torque, actualTorque);

                    // 4. Wait interval ────────────────────────────
                    int waited = 0;
                    while (waited < waitSec * 1000)
                    {
                        if (token.IsCancellationRequested) break;

                        Thread.Sleep(100);
                        waited += 100;

                        // Optional: keep reading actual torque
                        // during the wait for a smoother trace
                        if (waited % 500 == 0)   // every 500 ms
                        {
                            bool rOk = _serial.ReadRegister(
                                            SLAVE_ID,
                                            ADDR_ACTUAL_TORQUE,
                                            out ushort rawMid);

                            if (rOk)
                            {
                                int midActual = (short)rawMid;
                                double midTime =
                                    (DateTime.Now - _sequenceStartTime).TotalSeconds;
                                PlotPoint(midTime, torque, midActual);
                            }
                        }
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
                // ────────────────────────────────────────────────
                // STOP SERVO ONCE (always)
                // ────────────────────────────────────────────────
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

        // ═══════════════════════════════════════════════════════
        // UI EVENTS (unchanged from before)
        // ═══════════════════════════════════════════════════════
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

        private void btnConnect_Click(object sender, EventArgs e)
        {
            if (_serial != null && _serial.IsOpen)
            {
                btnStop_Click(null, null);
                _serial.Close();
                _serial.Dispose();
                _serial = null;
                btnConnect.Text = "Connect";
                btnConnect.BackColor = Color.LightGreen;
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
                btnConnect.BackColor = Color.Salmon;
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

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            PopulatePortNames();
            AppendLog("Port list refreshed.");
        }

        private void btnClearLog_Click(object sender, EventArgs e) => txtLog.Clear();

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
            btnStart.Enabled = false;
            btnStop.Enabled = true;
            progressBar.Value = 0;

            _logger.LogSequenceStart(startVal, endVal, stepVal, waitSec);
            AppendLog(string.Format(
                "Sequence started: {0} to {1}, step {2}, wait {3}s",
                startVal, endVal, stepVal, waitSec));

            Task.Run(() => RunSequence(
                startVal, endVal, stepVal, waitSec, _cts.Token));
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            _cts?.Cancel();
            AppendLog("Stop requested by user.");
            _logger.LogSequenceEnd(false);
        }

        // ═══════════════════════════════════════════════════════
        // HELPERS
        // ═══════════════════════════════════════════════════════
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
                try { Invoke(action); } catch { }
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
       
        private void ApplyDarkTheme()
        {
            // Main form
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.ForeColor = Color.White;

            // GroupBoxes
            grpConnection.BackColor = grpSequence.BackColor = grpStatus.BackColor =
                grpLog.BackColor = grpChart.BackColor = Color.FromArgb(45, 45, 45);
            grpConnection.ForeColor = grpSequence.ForeColor = grpStatus.ForeColor =
                grpLog.ForeColor = grpChart.ForeColor = Color.White;

            // Buttons
            foreach (var btn in new[] { btnRefresh, btnConnect, btnStart, btnStop, btnClearLog })
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.BackColor = Color.FromArgb(60, 60, 60);
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderColor = Color.FromArgb(80, 80, 80); btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(80, 80, 80);
            }

            // Labels
            foreach (var lbl in new[] { lblPort, lblStart, lblEnd, lblStep, lblWait, lblStatus }) lbl.ForeColor = Color.LightGray;

            // ComboBox
            cmbPort.BackColor = Color.FromArgb(50, 50, 50);
            cmbPort.ForeColor = Color.White;
            cmbPort.FlatStyle = FlatStyle.Flat;

            // NumericUpDowns
            foreach (var nud in new[] { nudStart, nudEnd, nudStep, nudWait })
            {
                nud.BackColor = Color.FromArgb(50, 50, 50);
                nud.ForeColor = Color.White;
            }

            // ProgressBar
            progressBar.BackColor = Color.FromArgb(40, 40, 40);

            // RichTextBox (Log)
            txtLog.BackColor = Color.FromArgb(25, 25, 25);
            txtLog.ForeColor = Color.LightGray;
            txtLog.BorderStyle = BorderStyle.None;

            // Chart panel
            pnlChart.BackColor = Color.FromArgb(30, 30, 30);

            // TableLayoutPanels
            foreach (var tlp in new[] { tableLayoutPanel1, tableLayoutPanel2, tableLayoutPanel3,
                                tableLayoutPanel4, tableLayoutPanel5 })
                tlp.BackColor = Color.FromArgb(45, 45, 45);
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            var result = MessageBox.Show(
        "Are you sure you want to close the application?",
        "Exit Confirmation",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    );

            if (result == DialogResult.Yes)
            {
                btnStop_Click(null, null);
                if (_serial != null && _serial.IsOpen)
                {
                    _serial.WriteRegister(SLAVE_ID, ADDR_P2_10, SERVO_OFF);
                    _serial.Close();
                    _serial.Dispose();
                }

                SaveSettings();
            }
            if (result == DialogResult.No)
            {
                e.Cancel = true;  // Cancel closing if user clicks No
                return;
            }


        }
        
        
        // ═══════════════════════════════════════════════════════
        // Settings
        // ═══════════════════════════════════════════════════════


        private void LoadSettings()
        {
            try
            {
                string path = Path.Combine(Application.UserAppDataPath, "settings.json");
                if (File.Exists(path))
                {
                    string json = File.ReadAllText(path);
                    var settings = System.Text.Json.JsonSerializer.Deserialize<AppSettings>(json);
                    if (settings != null)
                    {
                        if (cmbPort.Items.Contains(settings.ComPort))
                            cmbPort.SelectedItem = settings.ComPort;
                        nudStart.Value = settings.StartTorque;
                        nudEnd.Value = settings.EndTorque;
                        nudStep.Value = settings.Step;
                        nudWait.Value = settings.Wait;
                        nudMaxTorqueNm.Value = (decimal)settings.MaxTorque;
                    }
                }
            }
            catch { }
        }

        private void SaveSettings()
        {
            try
            {
                var settings = new AppSettings
                {
                    ComPort = cmbPort.SelectedItem?.ToString() ?? "",
                    StartTorque = nudStart.Value,
                    EndTorque = nudEnd.Value,
                    Step = nudStep.Value,
                    Wait = nudWait.Value,
                    MaxTorque = (double)nudMaxTorqueNm.Value,
                };
                string path = Path.Combine(Application.UserAppDataPath, "settings.json");
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                string json = System.Text.Json.JsonSerializer.Serialize(settings, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(path, json);
            }
            catch { }
        }
    }
}
