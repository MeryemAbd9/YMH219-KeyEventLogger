namespace YMH_KeyEventLogger
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnStart = new Button();
            btnStop = new Button();
            btnClear = new Button();
            btnSave = new Button();
            lblStatus = new Label();
            lblTitle = new Label();
            pnlLog = new Panel();
            lstLog = new ListBox();
            pnlLog.SuspendLayout();
            SuspendLayout();
            // 
            // btnStart
            // 
            btnStart.Anchor = AnchorStyles.Bottom;
            btnStart.BackColor = Color.SeaGreen;
            btnStart.Cursor = Cursors.Hand;
            btnStart.FlatAppearance.BorderSize = 0;
            btnStart.FlatStyle = FlatStyle.Flat;
            btnStart.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnStart.ForeColor = Color.White;
            btnStart.Location = new Point(24, 480);
            btnStart.Margin = new Padding(4);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(390, 52);
            btnStart.TabIndex = 1;
            btnStart.Text = "Başlat";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            // 
            // btnStop
            // 
            btnStop.Anchor = AnchorStyles.Bottom;
            btnStop.BackColor = Color.FromArgb(145, 18, 32);
            btnStop.Cursor = Cursors.Hand;
            btnStop.FlatAppearance.BorderSize = 0;
            btnStop.FlatStyle = FlatStyle.Flat;
            btnStop.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnStop.ForeColor = Color.White;
            btnStop.Location = new Point(434, 480);
            btnStop.Margin = new Padding(4);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(390, 52);
            btnStop.TabIndex = 2;
            btnStop.Text = "Durdur";
            btnStop.UseVisualStyleBackColor = false;
            btnStop.Click += btnStop_Click;
            // 
            // btnClear
            // 
            btnClear.Anchor = AnchorStyles.Bottom;
            btnClear.BackColor = Color.FromArgb(74, 85, 104);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(24, 576);
            btnClear.Margin = new Padding(4);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(390, 52);
            btnClear.TabIndex = 3;
            btnClear.Text = "Temizle";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Bottom;
            btnSave.BackColor = Color.FromArgb(43, 91, 168);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(436, 576);
            btnSave.Margin = new Padding(4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(390, 52);
            btnSave.TabIndex = 4;
            btnSave.Text = "Kaydet";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblStatus.AutoSize = true;
            lblStatus.ForeColor = Color.FromArgb(230, 50, 60);
            lblStatus.Location = new Point(721, 36);
            lblStatus.Margin = new Padding(4, 0, 4, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(123, 25);
            lblStatus.TabIndex = 5;
            lblStatus.Text = "Durum: Kapalı";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Arial Rounded MT Bold", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.WhiteSmoke;
            lblTitle.Location = new Point(40, 36);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(367, 46);
            lblTitle.TabIndex = 6;
            lblTitle.Text = "Key Event Logger";
            // 
            // pnlLog
            // 
            pnlLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlLog.BackColor = Color.FromArgb(14, 24, 48);
            pnlLog.Controls.Add(lstLog);
            pnlLog.Location = new Point(40, 90);
            pnlLog.Name = "pnlLog";
            pnlLog.Padding = new Padding(14, 10, 14, 10);
            pnlLog.Size = new Size(800, 360);
            pnlLog.TabIndex = 7;
            pnlLog.Paint += pnlLog_Paint;
            pnlLog.Resize += pnlLog_Resize;
            // 
            // lstLog
            // 
            lstLog.BackColor = Color.FromArgb(14, 24, 48);
            lstLog.BorderStyle = BorderStyle.None;
            lstLog.Dock = DockStyle.Fill;
            lstLog.Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lstLog.ForeColor = Color.FromArgb(230, 236, 255);
            lstLog.FormattingEnabled = true;
            lstLog.Location = new Point(14, 10);
            lstLog.Margin = new Padding(4);
            lstLog.Name = "lstLog";
            lstLog.Size = new Size(772, 340);
            lstLog.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(20, 33, 61);
            ClientSize = new Size(911, 744);
            Controls.Add(lblTitle);
            Controls.Add(lblStatus);
            Controls.Add(btnSave);
            Controls.Add(btnClear);
            Controls.Add(btnStop);
            Controls.Add(btnStart);
            Controls.Add(pnlLog);
            Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            KeyPreview = true;
            Margin = new Padding(4);
            Name = "Form1";
            Text = "Key Event Logger";
            Load += Form1_Load;
            KeyDown += Form1_KeyDown;
            KeyPress += Form1_KeyPress;
            Resize += Form1_Resize;
            pnlLog.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnStart;
        private Button btnStop;
        private Button btnClear;
        private Button btnSave;
        private Label lblStatus;
        private Label lblTitle;
        private Panel pnlLog;
        private ListBox lstLog;
    }
}
