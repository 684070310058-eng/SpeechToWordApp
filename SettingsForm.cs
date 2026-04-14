using System;
using System.Drawing;
using System.Windows.Forms;

namespace SpeechToWordApp
{
    internal class SettingsForm : Form
    {
        private Label lblApiKey = null!;
        private Label lblRegion = null!;
        private Label lblLanguage = null!;
        private TextBox txtApiKey = null!;
        private TextBox txtRegion = null!;
        private ComboBox cmbLanguage = null!;
        private Button btnSave = null!;
        private Button btnCancel = null!;

        private AppSettings settings;

        public SettingsForm(AppSettings currentSettings)
        {
            settings = currentSettings;
            InitializeComponent();
            LoadSettings();
        }

        private void InitializeComponent()
        {
            this.Text = "ตั้งค่า Azure Speech Service";
            this.Size = new Size(460, 260);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            lblApiKey = new Label
            {
                Text = "Speech API Key:",
                Location = new Point(20, 20),
                Size = new Size(120, 23),
                TextAlign = ContentAlignment.MiddleRight
            };

            txtApiKey = new TextBox
            {
                Location = new Point(150, 20),
                Size = new Size(280, 23),
                UseSystemPasswordChar = true
            };

            lblRegion = new Label
            {
                Text = "Region:",
                Location = new Point(20, 60),
                Size = new Size(120, 23),
                TextAlign = ContentAlignment.MiddleRight
            };

            txtRegion = new TextBox
            {
                Location = new Point(150, 60),
                Size = new Size(280, 23),
                PlaceholderText = "เช่น eastasia, southeastasia"
            };

            lblLanguage = new Label
            {
                Text = "ภาษาที่ใช้จดจำ:",
                Location = new Point(20, 100),
                Size = new Size(120, 23),
                TextAlign = ContentAlignment.MiddleRight
            };

            cmbLanguage = new ComboBox
            {
                Location = new Point(150, 100),
                Size = new Size(280, 23),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbLanguage.Items.AddRange(new object[]
            {
                "th-TH (ไทย)",
                "en-US (อังกฤษ-สหรัฐ)",
                "en-GB (อังกฤษ-อังกฤษ)",
                "zh-CN (จีน-กลาง)",
                "ja-JP (ญี่ปุ่น)",
                "ko-KR (เกาหลี)"
            });

            btnSave = new Button
            {
                Text = "บันทึก",
                Location = new Point(260, 170),
                Size = new Size(80, 30),
                DialogResult = DialogResult.OK
            };
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button
            {
                Text = "ยกเลิก",
                Location = new Point(350, 170),
                Size = new Size(80, 30),
                DialogResult = DialogResult.Cancel
            };

            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;

            this.Controls.AddRange(new Control[]
            {
                lblApiKey, txtApiKey,
                lblRegion, txtRegion,
                lblLanguage, cmbLanguage,
                btnSave, btnCancel
            });
        }

        private void LoadSettings()
        {
            txtApiKey.Text = settings.SpeechApiKey;
            txtRegion.Text = settings.SpeechRegion;

            string lang = settings.RecognitionLanguage;
            for (int i = 0; i < cmbLanguage.Items.Count; i++)
            {
                string? item = cmbLanguage.Items[i]?.ToString();
                if (item != null && item.StartsWith(lang))
                {
                    cmbLanguage.SelectedIndex = i;
                    break;
                }
            }
            if (cmbLanguage.SelectedIndex < 0)
                cmbLanguage.SelectedIndex = 0;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtApiKey.Text))
            {
                MessageBox.Show("กรุณากรอก API Key", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.None;
                return;
            }
            if (string.IsNullOrWhiteSpace(txtRegion.Text))
            {
                MessageBox.Show("กรุณากรอก Region", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.None;
                return;
            }

            settings.SpeechApiKey = txtApiKey.Text.Trim();
            settings.SpeechRegion = txtRegion.Text.Trim();

            string? selectedItem = cmbLanguage.SelectedItem?.ToString();
            if (selectedItem != null)
            {
                settings.RecognitionLanguage = selectedItem.Split(' ')[0];
            }

            try
            {
                settings.Save();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.None;
            }
        }
    }
}
