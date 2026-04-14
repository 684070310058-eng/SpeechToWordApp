namespace SpeechToWordApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null!;

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem menuFile;
        private System.Windows.Forms.ToolStripMenuItem menuItemSettings;
        private System.Windows.Forms.ToolStripSeparator menuSeparator;
        private System.Windows.Forms.ToolStripMenuItem menuItemExit;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.TextBox txtOutput;
        private System.Windows.Forms.Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            menuStrip = new MenuStrip();
            menuFile = new ToolStripMenuItem();
            menuItemSettings = new ToolStripMenuItem();
            menuSeparator = new ToolStripSeparator();
            menuItemExit = new ToolStripMenuItem();
            toolStripComboBox1 = new ToolStripComboBox();
            toolStripMenuItem1 = new ToolStripMenuItem();
            panelTop = new Panel();
            btnCopy = new Button();
            btnClear = new Button();
            btnSave = new Button();
            btnStop = new Button();
            btnStart = new Button();
            txtOutput = new TextBox();
            lblStatus = new Label();
            menuStrip.SuspendLayout();
            panelTop.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.ImageScalingSize = new Size(20, 20);
            menuStrip.Items.AddRange(new ToolStripItem[] { menuFile });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(720, 28);
            menuStrip.TabIndex = 3;
            menuStrip.Text = "menuStrip";
            // 
            // menuFile
            // 
            menuFile.DropDownItems.AddRange(new ToolStripItem[] { menuItemSettings, menuSeparator, menuItemExit, toolStripComboBox1, toolStripMenuItem1 });
            menuFile.Name = "menuFile";
            menuFile.Size = new Size(47, 24);
            menuFile.Text = "ไฟล์";
            // 
            // menuItemSettings
            // 
            menuItemSettings.Name = "menuItemSettings";
            menuItemSettings.Size = new Size(226, 26);
            menuItemSettings.Text = "ตั้งค่า Azure Speech...";
            menuItemSettings.Click += menuSettings_Click;
            // 
            // menuSeparator
            // 
            menuSeparator.Name = "menuSeparator";
            menuSeparator.Size = new Size(223, 6);
            // 
            // menuItemExit
            // 
            menuItemExit.Name = "menuItemExit";
            menuItemExit.Size = new Size(226, 26);
            menuItemExit.Text = "ออกจากโปรแกรม";
            menuItemExit.Click += menuExit_Click;
            // 
            // toolStripComboBox1
            // 
            toolStripComboBox1.Name = "toolStripComboBox1";
            toolStripComboBox1.Size = new Size(121, 28);
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(226, 26);
            toolStripMenuItem1.Text = "toolStripMenuItem1";
            // 
            // panelTop
            // 
            panelTop.Controls.Add(btnCopy);
            panelTop.Controls.Add(btnClear);
            panelTop.Controls.Add(btnSave);
            panelTop.Controls.Add(btnStop);
            panelTop.Controls.Add(btnStart);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 28);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(720, 60);
            panelTop.TabIndex = 0;
            // 
            // btnCopy
            // 
            btnCopy.BackColor = Color.FromArgb(80, 80, 80);
            btnCopy.Enabled = false;
            btnCopy.FlatAppearance.BorderSize = 0;
            btnCopy.FlatStyle = FlatStyle.Flat;
            btnCopy.Font = new Font("TH Sarabun New", 12F, FontStyle.Bold);
            btnCopy.ForeColor = Color.White;
            btnCopy.Location = new Point(500, 12);
            btnCopy.Name = "btnCopy";
            btnCopy.Size = new Size(90, 36);
            btnCopy.TabIndex = 4;
            btnCopy.Text = "คัดลอก";
            btnCopy.UseVisualStyleBackColor = false;
            btnCopy.Click += btnCopy_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(120, 120, 120);
            btnClear.Enabled = false;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("TH Sarabun New", 12F, FontStyle.Bold);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(380, 12);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(110, 36);
            btnClear.TabIndex = 3;
            btnClear.Text = "ล้างข้อความ";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(30, 100, 180);
            btnSave.Enabled = false;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("TH Sarabun New", 12F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(260, 12);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(110, 36);
            btnSave.TabIndex = 2;
            btnSave.Text = "บันทึก Word";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnStop
            // 
            btnStop.BackColor = Color.FromArgb(178, 34, 34);
            btnStop.Enabled = false;
            btnStop.FlatAppearance.BorderSize = 0;
            btnStop.FlatStyle = FlatStyle.Flat;
            btnStop.Font = new Font("TH Sarabun New", 12F, FontStyle.Bold);
            btnStop.ForeColor = Color.White;
            btnStop.Location = new Point(130, 12);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(110, 36);
            btnStop.TabIndex = 1;
            btnStop.Text = "หยุดอัดเสียง";
            btnStop.UseVisualStyleBackColor = false;
            btnStop.Click += btnStop_Click;
            // 
            // btnStart
            // 
            btnStart.BackColor = Color.FromArgb(34, 139, 34);
            btnStart.FlatAppearance.BorderSize = 0;
            btnStart.FlatStyle = FlatStyle.Flat;
            btnStart.Font = new Font("TH Sarabun New", 12F, FontStyle.Bold);
            btnStart.ForeColor = Color.White;
            btnStart.Location = new Point(10, 12);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(110, 36);
            btnStart.TabIndex = 0;
            btnStart.Text = "เริ่มอัดเสียง";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            // 
            // txtOutput
            // 
            txtOutput.BackColor = Color.White;
            txtOutput.BorderStyle = BorderStyle.None;
            txtOutput.Dock = DockStyle.Fill;
            txtOutput.Font = new Font("TH Sarabun New", 14F);
            txtOutput.ForeColor = Color.Black;
            txtOutput.Location = new Point(0, 88);
            txtOutput.Multiline = true;
            txtOutput.Name = "txtOutput";
            txtOutput.PlaceholderText = "ข้อความที่จดจำได้จากเสียงจะแสดงที่นี่...";
            txtOutput.ScrollBars = ScrollBars.Vertical;
            txtOutput.Size = new Size(720, 750);
            txtOutput.TabIndex = 1;
            txtOutput.TextChanged += txtOutput_TextChanged;
            // 
            // lblStatus
            // 
            lblStatus.BackColor = Color.FromArgb(240, 240, 240);
            lblStatus.Dock = DockStyle.Bottom;
            lblStatus.Font = new Font("TH Sarabun New", 10F);
            lblStatus.ForeColor = Color.DimGray;
            lblStatus.Location = new Point(0, 838);
            lblStatus.Name = "lblStatus";
            lblStatus.Padding = new Padding(6, 0, 0, 0);
            lblStatus.Size = new Size(720, 24);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "สถานะ: พร้อมใช้งาน";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(6F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(720, 862);
            Controls.Add(txtOutput);
            Controls.Add(panelTop);
            Controls.Add(lblStatus);
            Controls.Add(menuStrip);
            Font = new Font("TH Sarabun New", 10F);
            MainMenuStrip = menuStrip;
            MinimumSize = new Size(600, 400);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "โปรแกรมแปลงเสียงพูดเป็นข้อความ (Speech to Word)";
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            panelTop.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
        private ToolStripComboBox toolStripComboBox1;
        private ToolStripMenuItem toolStripMenuItem1;
    }
}
