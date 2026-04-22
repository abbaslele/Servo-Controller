namespace ServoController
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            grpConnection = new System.Windows.Forms.GroupBox();
            tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            lblPort = new System.Windows.Forms.Label();
            cmbPort = new System.Windows.Forms.ComboBox();
            btnRefresh = new System.Windows.Forms.Button();
            btnConnect = new System.Windows.Forms.Button();
            grpSequence = new System.Windows.Forms.GroupBox();
            tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            lblMaxTorqueNm = new System.Windows.Forms.Label();
            lblStart = new System.Windows.Forms.Label();
            nudStart = new System.Windows.Forms.NumericUpDown();
            lblEnd = new System.Windows.Forms.Label();
            nudEnd = new System.Windows.Forms.NumericUpDown();
            lblStep = new System.Windows.Forms.Label();
            nudStep = new System.Windows.Forms.NumericUpDown();
            lblWait = new System.Windows.Forms.Label();
            nudWait = new System.Windows.Forms.NumericUpDown();
            btnStart = new System.Windows.Forms.Button();
            btnStop = new System.Windows.Forms.Button();
            nudMaxTorqueNm = new System.Windows.Forms.NumericUpDown();
            grpStatus = new System.Windows.Forms.GroupBox();
            tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            lblStatus = new System.Windows.Forms.Label();
            progressBar = new System.Windows.Forms.ProgressBar();
            grpLog = new System.Windows.Forms.GroupBox();
            tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            txtLog = new System.Windows.Forms.RichTextBox();
            btnClearLog = new System.Windows.Forms.Button();
            pnlChart = new System.Windows.Forms.Panel();
            grpChart = new System.Windows.Forms.GroupBox();
            tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            grpConnection.SuspendLayout();
            tableLayoutPanel5.SuspendLayout();
            grpSequence.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudStart).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudEnd).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudStep).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudWait).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxTorqueNm).BeginInit();
            grpStatus.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            grpLog.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            grpChart.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // grpConnection
            // 
            grpConnection.Controls.Add(tableLayoutPanel5);
            grpConnection.Dock = System.Windows.Forms.DockStyle.Fill;
            grpConnection.Location = new System.Drawing.Point(3, 3);
            grpConnection.Name = "grpConnection";
            grpConnection.Size = new System.Drawing.Size(684, 106);
            grpConnection.TabIndex = 0;
            grpConnection.TabStop = false;
            grpConnection.Text = "Connection";
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.ColumnCount = 4;
            tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            tableLayoutPanel5.Controls.Add(lblPort, 0, 1);
            tableLayoutPanel5.Controls.Add(cmbPort, 1, 1);
            tableLayoutPanel5.Controls.Add(btnRefresh, 2, 1);
            tableLayoutPanel5.Controls.Add(btnConnect, 3, 1);
            tableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel5.Location = new System.Drawing.Point(3, 19);
            tableLayoutPanel5.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            tableLayoutPanel5.MinimumSize = new System.Drawing.Size(0, 42);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 3;
            tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            tableLayoutPanel5.Size = new System.Drawing.Size(678, 84);
            tableLayoutPanel5.TabIndex = 4;
            // 
            // lblPort
            // 
            lblPort.AutoSize = true;
            lblPort.Dock = System.Windows.Forms.DockStyle.Fill;
            lblPort.Location = new System.Drawing.Point(3, 21);
            lblPort.Name = "lblPort";
            lblPort.Size = new System.Drawing.Size(129, 42);
            lblPort.TabIndex = 0;
            lblPort.Text = "COM Port:";
            lblPort.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbPort
            // 
            cmbPort.Dock = System.Windows.Forms.DockStyle.Fill;
            cmbPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbPort.Location = new System.Drawing.Point(138, 24);
            cmbPort.Name = "cmbPort";
            cmbPort.Size = new System.Drawing.Size(265, 23);
            cmbPort.TabIndex = 1;
            // 
            // btnRefresh
            // 
            btnRefresh.Dock = System.Windows.Forms.DockStyle.Fill;
            btnRefresh.Location = new System.Drawing.Point(409, 24);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new System.Drawing.Size(129, 36);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnConnect
            // 
            btnConnect.BackColor = System.Drawing.Color.LightGreen;
            btnConnect.Dock = System.Windows.Forms.DockStyle.Fill;
            btnConnect.Location = new System.Drawing.Point(544, 24);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new System.Drawing.Size(131, 36);
            btnConnect.TabIndex = 3;
            btnConnect.Text = "Connect";
            btnConnect.UseVisualStyleBackColor = false;
            btnConnect.Click += btnConnect_Click;
            // 
            // grpSequence
            // 
            grpSequence.Controls.Add(tableLayoutPanel3);
            grpSequence.Dock = System.Windows.Forms.DockStyle.Fill;
            grpSequence.Location = new System.Drawing.Point(3, 115);
            grpSequence.Name = "grpSequence";
            grpSequence.Size = new System.Drawing.Size(684, 106);
            grpSequence.TabIndex = 1;
            grpSequence.TabStop = false;
            grpSequence.Text = "Torque Sequence (P1-12)";
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 12;
            tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 5.714286F));
            tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.2857141F));
            tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 5.714286F));
            tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.2857141F));
            tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 5.714286F));
            tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.2857141F));
            tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 5.714286F));
            tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.2857141F));
            tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 5.714286F));
            tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.2857141F));
            tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            tableLayoutPanel3.Controls.Add(lblMaxTorqueNm, 9, 1);
            tableLayoutPanel3.Controls.Add(lblStart, 1, 1);
            tableLayoutPanel3.Controls.Add(nudStart, 2, 1);
            tableLayoutPanel3.Controls.Add(lblEnd, 3, 1);
            tableLayoutPanel3.Controls.Add(nudEnd, 4, 1);
            tableLayoutPanel3.Controls.Add(lblStep, 5, 1);
            tableLayoutPanel3.Controls.Add(nudStep, 6, 1);
            tableLayoutPanel3.Controls.Add(lblWait, 7, 1);
            tableLayoutPanel3.Controls.Add(nudWait, 8, 1);
            tableLayoutPanel3.Controls.Add(btnStart, 1, 2);
            tableLayoutPanel3.Controls.Add(btnStop, 6, 2);
            tableLayoutPanel3.Controls.Add(nudMaxTorqueNm, 10, 1);
            tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel3.Location = new System.Drawing.Point(3, 19);
            tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 4;
            tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 9F));
            tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 9F));
            tableLayoutPanel3.Size = new System.Drawing.Size(678, 84);
            tableLayoutPanel3.TabIndex = 6;
            // 
            // lblMaxTorqueNm
            // 
            lblMaxTorqueNm.AutoSize = true;
            lblMaxTorqueNm.Dock = System.Windows.Forms.DockStyle.Fill;
            lblMaxTorqueNm.Location = new System.Drawing.Point(531, 9);
            lblMaxTorqueNm.Name = "lblMaxTorqueNm";
            lblMaxTorqueNm.Size = new System.Drawing.Size(30, 33);
            lblMaxTorqueNm.TabIndex = 6;
            lblMaxTorqueNm.Text = "MaxTorque (N.m) :";
            lblMaxTorqueNm.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblStart
            // 
            lblStart.AutoSize = true;
            lblStart.Dock = System.Windows.Forms.DockStyle.Fill;
            lblStart.Location = new System.Drawing.Point(23, 9);
            lblStart.Name = "lblStart";
            lblStart.Size = new System.Drawing.Size(30, 33);
            lblStart.TabIndex = 0;
            lblStart.Text = "Start:";
            lblStart.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // nudStart
            // 
            nudStart.Dock = System.Windows.Forms.DockStyle.Fill;
            nudStart.Location = new System.Drawing.Point(59, 12);
            nudStart.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            nudStart.Name = "nudStart";
            nudStart.Size = new System.Drawing.Size(85, 23);
            nudStart.TabIndex = 0;
            nudStart.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // lblEnd
            // 
            lblEnd.AutoSize = true;
            lblEnd.Dock = System.Windows.Forms.DockStyle.Fill;
            lblEnd.Location = new System.Drawing.Point(150, 9);
            lblEnd.Name = "lblEnd";
            lblEnd.Size = new System.Drawing.Size(30, 33);
            lblEnd.TabIndex = 1;
            lblEnd.Text = "End:";
            lblEnd.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // nudEnd
            // 
            nudEnd.Dock = System.Windows.Forms.DockStyle.Fill;
            nudEnd.Location = new System.Drawing.Point(186, 12);
            nudEnd.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            nudEnd.Name = "nudEnd";
            nudEnd.Size = new System.Drawing.Size(85, 23);
            nudEnd.TabIndex = 1;
            nudEnd.Value = new decimal(new int[] { 120, 0, 0, 0 });
            // 
            // lblStep
            // 
            lblStep.AutoSize = true;
            lblStep.Dock = System.Windows.Forms.DockStyle.Fill;
            lblStep.Location = new System.Drawing.Point(277, 9);
            lblStep.Name = "lblStep";
            lblStep.Size = new System.Drawing.Size(30, 33);
            lblStep.TabIndex = 2;
            lblStep.Text = "Step:";
            lblStep.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // nudStep
            // 
            nudStep.Dock = System.Windows.Forms.DockStyle.Fill;
            nudStep.Location = new System.Drawing.Point(313, 11);
            nudStep.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            nudStep.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudStep.Name = "nudStep";
            nudStep.Size = new System.Drawing.Size(85, 23);
            nudStep.TabIndex = 2;
            nudStep.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // lblWait
            // 
            lblWait.AutoSize = true;
            lblWait.Dock = System.Windows.Forms.DockStyle.Fill;
            lblWait.Location = new System.Drawing.Point(404, 9);
            lblWait.Name = "lblWait";
            lblWait.Size = new System.Drawing.Size(30, 33);
            lblWait.TabIndex = 3;
            lblWait.Text = "Wait (s):";
            lblWait.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // nudWait
            // 
            nudWait.AutoSize = true;
            nudWait.Dock = System.Windows.Forms.DockStyle.Fill;
            nudWait.Location = new System.Drawing.Point(440, 12);
            nudWait.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            nudWait.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudWait.Name = "nudWait";
            nudWait.Size = new System.Drawing.Size(85, 23);
            nudWait.TabIndex = 3;
            nudWait.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // btnStart
            // 
            btnStart.BackColor = System.Drawing.Color.LightBlue;
            tableLayoutPanel3.SetColumnSpan(btnStart, 5);
            btnStart.Dock = System.Windows.Forms.DockStyle.Fill;
            btnStart.Enabled = false;
            btnStart.Location = new System.Drawing.Point(23, 45);
            btnStart.Name = "btnStart";
            btnStart.Size = new System.Drawing.Size(284, 27);
            btnStart.TabIndex = 4;
            btnStart.Text = "Start Sequence";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            // 
            // btnStop
            // 
            btnStop.BackColor = System.Drawing.Color.Salmon;
            tableLayoutPanel3.SetColumnSpan(btnStop, 5);
            btnStop.Dock = System.Windows.Forms.DockStyle.Fill;
            btnStop.Enabled = false;
            btnStop.Location = new System.Drawing.Point(313, 45);
            btnStop.Name = "btnStop";
            btnStop.Size = new System.Drawing.Size(339, 27);
            btnStop.TabIndex = 5;
            btnStop.Text = "Stop";
            btnStop.UseVisualStyleBackColor = false;
            btnStop.Click += btnStop_Click;
            // 
            // nudMaxTorqueNm
            // 
            nudMaxTorqueNm.DecimalPlaces = 2;
            nudMaxTorqueNm.Dock = System.Windows.Forms.DockStyle.Fill;
            nudMaxTorqueNm.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            nudMaxTorqueNm.Location = new System.Drawing.Point(567, 12);
            nudMaxTorqueNm.Name = "nudMaxTorqueNm";
            nudMaxTorqueNm.Size = new System.Drawing.Size(85, 23);
            nudMaxTorqueNm.TabIndex = 7;
            nudMaxTorqueNm.Value = new decimal(new int[] { 716, 0, 0, 131072 });
            // 
            // grpStatus
            // 
            grpStatus.Controls.Add(tableLayoutPanel4);
            grpStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            grpStatus.Location = new System.Drawing.Point(3, 227);
            grpStatus.Name = "grpStatus";
            grpStatus.Size = new System.Drawing.Size(684, 106);
            grpStatus.TabIndex = 2;
            grpStatus.TabStop = false;
            grpStatus.Text = "Status";
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.ColumnCount = 1;
            tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 11F));
            tableLayoutPanel4.Controls.Add(lblStatus, 0, 0);
            tableLayoutPanel4.Controls.Add(progressBar, 0, 1);
            tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel4.Location = new System.Drawing.Point(3, 19);
            tableLayoutPanel4.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 2;
            tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel4.Size = new System.Drawing.Size(678, 84);
            tableLayoutPanel4.TabIndex = 7;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            lblStatus.Location = new System.Drawing.Point(3, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new System.Drawing.Size(672, 42);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "Idle";
            lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // progressBar
            // 
            progressBar.Dock = System.Windows.Forms.DockStyle.Fill;
            progressBar.Location = new System.Drawing.Point(3, 45);
            progressBar.Name = "progressBar";
            progressBar.Size = new System.Drawing.Size(672, 36);
            progressBar.TabIndex = 0;
            // 
            // grpLog
            // 
            grpLog.Controls.Add(tableLayoutPanel2);
            grpLog.Dock = System.Windows.Forms.DockStyle.Fill;
            grpLog.Location = new System.Drawing.Point(3, 339);
            grpLog.Name = "grpLog";
            grpLog.Size = new System.Drawing.Size(684, 408);
            grpLog.TabIndex = 3;
            grpLog.TabStop = false;
            grpLog.Text = "Communication Log";
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            tableLayoutPanel2.Controls.Add(txtLog, 0, 0);
            tableLayoutPanel2.Controls.Add(btnClearLog, 0, 1);
            tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel2.Location = new System.Drawing.Point(3, 19);
            tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel2.Size = new System.Drawing.Size(678, 386);
            tableLayoutPanel2.TabIndex = 2;
            // 
            // txtLog
            // 
            txtLog.BackColor = System.Drawing.Color.Black;
            txtLog.Dock = System.Windows.Forms.DockStyle.Fill;
            txtLog.Font = new System.Drawing.Font("Consolas", 10.125F);
            txtLog.ForeColor = System.Drawing.Color.LimeGreen;
            txtLog.Location = new System.Drawing.Point(3, 3);
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            txtLog.Size = new System.Drawing.Size(672, 347);
            txtLog.TabIndex = 0;
            txtLog.Text = "";
            // 
            // btnClearLog
            // 
            btnClearLog.Dock = System.Windows.Forms.DockStyle.Fill;
            btnClearLog.Location = new System.Drawing.Point(3, 356);
            btnClearLog.Name = "btnClearLog";
            btnClearLog.Size = new System.Drawing.Size(672, 27);
            btnClearLog.TabIndex = 1;
            btnClearLog.Text = "Clear Log";
            btnClearLog.UseVisualStyleBackColor = true;
            btnClearLog.Click += btnClearLog_Click;
            // 
            // pnlChart
            // 
            pnlChart.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlChart.Location = new System.Drawing.Point(2, 17);
            pnlChart.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            pnlChart.Name = "pnlChart";
            pnlChart.Size = new System.Drawing.Size(683, 730);
            pnlChart.TabIndex = 4;
            // 
            // grpChart
            // 
            grpChart.Controls.Add(pnlChart);
            grpChart.Dock = System.Windows.Forms.DockStyle.Fill;
            grpChart.Location = new System.Drawing.Point(692, 1);
            grpChart.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            grpChart.Name = "grpChart";
            grpChart.Padding = new System.Windows.Forms.Padding(2, 1, 2, 1);
            tableLayoutPanel1.SetRowSpan(grpChart, 4);
            grpChart.Size = new System.Drawing.Size(687, 748);
            grpChart.TabIndex = 5;
            grpChart.TabStop = false;
            grpChart.Text = "Chart";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(grpConnection, 0, 0);
            tableLayoutPanel1.Controls.Add(grpSequence, 0, 1);
            tableLayoutPanel1.Controls.Add(grpStatus, 0, 2);
            tableLayoutPanel1.Controls.Add(grpLog, 0, 3);
            tableLayoutPanel1.Controls.Add(grpChart, 1, 0);
            tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel1.Size = new System.Drawing.Size(1381, 644);
            tableLayoutPanel1.TabIndex = 6;
            // 
            // Form1
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1381, 644);
            Controls.Add(tableLayoutPanel1);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            Name = "Form1";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Servo Controller - Modbus RTU";
            FormClosing += Form1_FormClosing;
            grpConnection.ResumeLayout(false);
            tableLayoutPanel5.ResumeLayout(false);
            tableLayoutPanel5.PerformLayout();
            grpSequence.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudStart).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudEnd).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudStep).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudWait).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxTorqueNm).EndInit();
            grpStatus.ResumeLayout(false);
            tableLayoutPanel4.ResumeLayout(false);
            tableLayoutPanel4.PerformLayout();
            grpLog.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            grpChart.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);

        }

        // -----------------------------------------------
        // Control declarations
        // -----------------------------------------------
        private System.Windows.Forms.GroupBox grpConnection;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.ComboBox cmbPort;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnConnect;

        private System.Windows.Forms.GroupBox grpSequence;
        private System.Windows.Forms.Label lblStart;
        private System.Windows.Forms.NumericUpDown nudStart;
        private System.Windows.Forms.Label lblEnd;
        private System.Windows.Forms.NumericUpDown nudEnd;
        private System.Windows.Forms.Label lblStep;
        private System.Windows.Forms.NumericUpDown nudStep;
        private System.Windows.Forms.Label lblWait;
        private System.Windows.Forms.NumericUpDown nudWait;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;

        private System.Windows.Forms.GroupBox grpStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ProgressBar progressBar;

        private System.Windows.Forms.GroupBox grpLog;
        private System.Windows.Forms.RichTextBox txtLog;
        private System.Windows.Forms.Button btnClearLog;
        private System.Windows.Forms.Panel pnlChart;
        private System.Windows.Forms.GroupBox grpChart;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private System.Windows.Forms.Label lblMaxTorqueNm;
        private System.Windows.Forms.NumericUpDown nudMaxTorqueNm;
    }
}
