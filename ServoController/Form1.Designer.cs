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
            this.grpConnection = new System.Windows.Forms.GroupBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnConnect = new System.Windows.Forms.Button();
            this.cmbPort = new System.Windows.Forms.ComboBox();
            this.lblPort = new System.Windows.Forms.Label();

            this.grpSequence = new System.Windows.Forms.GroupBox();
            this.lblStep = new System.Windows.Forms.Label();
            this.nudStep = new System.Windows.Forms.NumericUpDown();
            this.lblEnd = new System.Windows.Forms.Label();
            this.nudEnd = new System.Windows.Forms.NumericUpDown();
            this.lblStart = new System.Windows.Forms.Label();
            this.nudStart = new System.Windows.Forms.NumericUpDown();
            this.lblWait = new System.Windows.Forms.Label();
            this.nudWait = new System.Windows.Forms.NumericUpDown();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();

            this.grpStatus = new System.Windows.Forms.GroupBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.progressBar = new System.Windows.Forms.ProgressBar();

            this.grpLog = new System.Windows.Forms.GroupBox();
            this.txtLog = new System.Windows.Forms.RichTextBox();
            this.btnClearLog = new System.Windows.Forms.Button();

            // grpConnection
            this.grpConnection.SuspendLayout();
            this.grpSequence.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudStep)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEnd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudWait)).BeginInit();
            this.grpStatus.SuspendLayout();
            this.grpLog.SuspendLayout();
            this.SuspendLayout();

            // -----------------------------------------------
            // grpConnection
            // -----------------------------------------------
            this.grpConnection.Location = new System.Drawing.Point(12, 12);
            this.grpConnection.Name = "grpConnection";
            this.grpConnection.Size = new System.Drawing.Size(560, 65);
            this.grpConnection.TabIndex = 0;
            this.grpConnection.TabStop = false;
            this.grpConnection.Text = "Connection";

            // lblPort
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(10, 30);
            this.lblPort.Name = "lblPort";
            this.lblPort.Text = "COM Port:";

            // cmbPort
            this.cmbPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPort.Location = new System.Drawing.Point(80, 27);
            this.cmbPort.Name = "cmbPort";
            this.cmbPort.Size = new System.Drawing.Size(120, 21);
            this.cmbPort.TabIndex = 1;

            // btnRefresh
            this.btnRefresh.Location = new System.Drawing.Point(210, 26);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(70, 23);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // btnConnect
            this.btnConnect.BackColor = System.Drawing.Color.LightGreen;
            this.btnConnect.Location = new System.Drawing.Point(290, 26);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(100, 23);
            this.btnConnect.TabIndex = 3;
            this.btnConnect.Text = "Connect";
            this.btnConnect.UseVisualStyleBackColor = false;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);

            this.grpConnection.Controls.Add(this.lblPort);
            this.grpConnection.Controls.Add(this.cmbPort);
            this.grpConnection.Controls.Add(this.btnRefresh);
            this.grpConnection.Controls.Add(this.btnConnect);

            // -----------------------------------------------
            // grpSequence
            // -----------------------------------------------
            this.grpSequence.Location = new System.Drawing.Point(12, 90);
            this.grpSequence.Name = "grpSequence";
            this.grpSequence.Size = new System.Drawing.Size(560, 110);
            this.grpSequence.TabIndex = 1;
            this.grpSequence.TabStop = false;
            this.grpSequence.Text = "Torque Sequence (P1-12)";

            // Row 1: Start / End / Step / Wait labels
            this.lblStart.AutoSize = true;
            this.lblStart.Location = new System.Drawing.Point(10, 30);
            this.lblStart.Name = "lblStart";
            this.lblStart.Text = "Start:";

            this.nudStart.Location = new System.Drawing.Point(55, 27);
            this.nudStart.Name = "nudStart";
            this.nudStart.Minimum = 0;
            this.nudStart.Maximum = 500;
            this.nudStart.Value = 5;
            this.nudStart.Size = new System.Drawing.Size(60, 20);
            this.nudStart.TabIndex = 0;

            this.lblEnd.AutoSize = true;
            this.lblEnd.Location = new System.Drawing.Point(130, 30);
            this.lblEnd.Name = "lblEnd";
            this.lblEnd.Text = "End:";

            this.nudEnd.Location = new System.Drawing.Point(165, 27);
            this.nudEnd.Name = "nudEnd";
            this.nudEnd.Minimum = 0;
            this.nudEnd.Maximum = 500;
            this.nudEnd.Value = 120;
            this.nudEnd.Size = new System.Drawing.Size(60, 20);
            this.nudEnd.TabIndex = 1;

            this.lblStep.AutoSize = true;
            this.lblStep.Location = new System.Drawing.Point(240, 30);
            this.lblStep.Name = "lblStep";
            this.lblStep.Text = "Step:";

            this.nudStep.Location = new System.Drawing.Point(275, 27);
            this.nudStep.Name = "nudStep";
            this.nudStep.Minimum = 1;
            this.nudStep.Maximum = 100;
            this.nudStep.Value = 5;
            this.nudStep.Size = new System.Drawing.Size(60, 20);
            this.nudStep.TabIndex = 2;

            this.lblWait.AutoSize = true;
            this.lblWait.Location = new System.Drawing.Point(350, 30);
            this.lblWait.Name = "lblWait";
            this.lblWait.Text = "Wait (s):";

            this.nudWait.Location = new System.Drawing.Point(415, 27);
            this.nudWait.Name = "nudWait";
            this.nudWait.Minimum = 1;
            this.nudWait.Maximum = 60;
            this.nudWait.Value = 3;
            this.nudWait.Size = new System.Drawing.Size(60, 20);
            this.nudWait.TabIndex = 3;

            // Row 2: Start / Stop buttons
            this.btnStart.BackColor = System.Drawing.Color.LightBlue;
            this.btnStart.Enabled = false;
            this.btnStart.Location = new System.Drawing.Point(10, 65);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(120, 30);
            this.btnStart.TabIndex = 4;
            this.btnStart.Text = "Start Sequence";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);

            this.btnStop.BackColor = System.Drawing.Color.Salmon;
            this.btnStop.Enabled = false;
            this.btnStop.Location = new System.Drawing.Point(145, 65);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(120, 30);
            this.btnStop.TabIndex = 5;
            this.btnStop.Text = "Stop";
            this.btnStop.UseVisualStyleBackColor = false;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);

            this.grpSequence.Controls.Add(this.lblStart);
            this.grpSequence.Controls.Add(this.nudStart);
            this.grpSequence.Controls.Add(this.lblEnd);
            this.grpSequence.Controls.Add(this.nudEnd);
            this.grpSequence.Controls.Add(this.lblStep);
            this.grpSequence.Controls.Add(this.nudStep);
            this.grpSequence.Controls.Add(this.lblWait);
            this.grpSequence.Controls.Add(this.nudWait);
            this.grpSequence.Controls.Add(this.btnStart);
            this.grpSequence.Controls.Add(this.btnStop);

            // -----------------------------------------------
            // grpStatus
            // -----------------------------------------------
            this.grpStatus.Location = new System.Drawing.Point(12, 215);
            this.grpStatus.Name = "grpStatus";
            this.grpStatus.Size = new System.Drawing.Size(560, 65);
            this.grpStatus.TabIndex = 2;
            this.grpStatus.TabStop = false;
            this.grpStatus.Text = "Status";

            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(10, 20);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(200, 13);
            this.lblStatus.Text = "Idle";

            this.progressBar.Location = new System.Drawing.Point(10, 38);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(535, 18);
            this.progressBar.TabIndex = 0;

            this.grpStatus.Controls.Add(this.lblStatus);
            this.grpStatus.Controls.Add(this.progressBar);

            // -----------------------------------------------
            // grpLog
            // -----------------------------------------------
            this.grpLog.Location = new System.Drawing.Point(12, 295);
            this.grpLog.Name = "grpLog";
            this.grpLog.Size = new System.Drawing.Size(560, 340);
            this.grpLog.TabIndex = 3;
            this.grpLog.TabStop = false;
            this.grpLog.Text = "Communication Log";

            this.txtLog.BackColor = System.Drawing.Color.Black;
            this.txtLog.ForeColor = System.Drawing.Color.LimeGreen;
            this.txtLog.Font = new System.Drawing.Font("Consolas", 8.5f);
            this.txtLog.Location = new System.Drawing.Point(10, 20);
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(535, 280);
            this.txtLog.TabIndex = 0;

            this.btnClearLog.Location = new System.Drawing.Point(10, 308);
            this.btnClearLog.Name = "btnClearLog";
            this.btnClearLog.Size = new System.Drawing.Size(80, 23);
            this.btnClearLog.TabIndex = 1;
            this.btnClearLog.Text = "Clear Log";
            this.btnClearLog.UseVisualStyleBackColor = true;
            this.btnClearLog.Click += new System.EventHandler(this.btnClearLog_Click);

            this.grpLog.Controls.Add(this.txtLog);
            this.grpLog.Controls.Add(this.btnClearLog);

            // -----------------------------------------------
            // Form1
            // -----------------------------------------------
            this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 651);
            this.Controls.Add(this.grpConnection);
            this.Controls.Add(this.grpSequence);
            this.Controls.Add(this.grpStatus);
            this.Controls.Add(this.grpLog);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Servo Controller - Modbus RTU";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);

            this.grpConnection.ResumeLayout(false);
            this.grpConnection.PerformLayout();
            this.grpSequence.ResumeLayout(false);
            this.grpSequence.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudStep)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEnd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudWait)).EndInit();
            this.grpStatus.ResumeLayout(false);
            this.grpStatus.PerformLayout();
            this.grpLog.ResumeLayout(false);
            this.ResumeLayout(false);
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
    }
}
