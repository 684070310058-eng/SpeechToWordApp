using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.CognitiveServices.Speech;
using Microsoft.CognitiveServices.Speech.Audio;

namespace SpeechToWordApp
{
    public partial class Form1 : Form
    {
        // ── State machine ──────────────────────────────────────────────────────
        //
        //   Idle ──[Start]──► Connecting ──[StartAsync OK]──► Recording
        //    ▲                     │                               │
        //    │              [StartAsync fail]               [Stop click]
        //    │                     │                               ▼
        //    └─────────────────────┴──────────[SessionStopped]── Stopping
        //
        // ──────────────────────────────────────────────────────────────────────
        private enum AppState { Idle, Connecting, Recording, Stopping }

        private SpeechRecognizer? recognizer;
        private string fullText = string.Empty;
        private AppState _state = AppState.Idle;
        private bool _suppressTextChanged = false;
        private AppSettings settings = null!;

        public Form1()
        {
            InitializeComponent();
            settings = AppSettings.Load();
            SetState(AppState.Idle);
        }

        // ── Buttons ────────────────────────────────────────────────────────────

        private async void btnStart_Click(object sender, EventArgs e)
        {
            // Guard: only allowed from Idle state
            if (_state != AppState.Idle) return;

            if (!settings.IsConfigured())
            {
                MessageBox.Show(
                    "กรุณาตั้งค่า Azure Speech Key และ Region ก่อนใช้งาน\n" +
                    "ไปที่เมนู ไฟล์ > ตั้งค่า",
                    "ยังไม่ได้ตั้งค่า", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SetState(AppState.Connecting);

            try
            {
                var config = SpeechConfig.FromSubscription(
                    settings.SpeechApiKey, settings.SpeechRegion);
                config.SpeechRecognitionLanguage = settings.RecognitionLanguage;

                recognizer = new SpeechRecognizer(
                    config, AudioConfig.FromDefaultMicrophoneInput());

                recognizer.Recognizing += OnRecognizing;
                recognizer.Recognized += OnRecognized;
                recognizer.Canceled += OnCanceled;
                recognizer.SessionStopped += OnSessionStopped;

                await recognizer.StartContinuousRecognitionAsync();

                SetState(AppState.Recording);
            }
            catch (Exception ex)
            {
                DisposeRecognizer();
                SetState(AppState.Idle);
                MessageBox.Show(
                    $"ไม่สามารถเริ่มการจดจำเสียงได้\n\n{ex.Message}",
                    "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnStop_Click(object sender, EventArgs e)
        {
            // Guard: only allowed from Recording state
            if (_state != AppState.Recording) return;
            if (recognizer == null) return;

            SetState(AppState.Stopping);

            try
            {
                await recognizer.StopContinuousRecognitionAsync();
                // OnSessionStopped will fire → transitions to Idle via SafeBeginInvoke
            }
            catch (Exception ex)
            {
                // StopAsync failed — force cleanup immediately
                DisposeRecognizer();
                SetState(AppState.Idle);
                MessageBox.Show(
                    $"เกิดข้อผิดพลาดขณะหยุด\n\n{ex.Message}",
                    "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string textToSave = txtOutput.Text.Trim();
            if (string.IsNullOrEmpty(textToSave))
            {
                MessageBox.Show("ไม่มีข้อความสำหรับบันทึก", "แจ้งเตือน",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Title = "บันทึกเป็นไฟล์ Word",
                Filter = "Word Document (*.docx)|*.docx",
                DefaultExt = "docx",
                InitialDirectory = settings.DefaultSaveDirectory,
                FileName = $"SpeechRecord_{DateTime.Now:yyyyMMdd_HHmmss}"
            };

            if (dialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                WordFileService.CreateWordFile(dialog.FileName, textToSave);
                settings.DefaultSaveDirectory =
                    Path.GetDirectoryName(dialog.FileName) ?? settings.DefaultSaveDirectory;
                settings.Save();
                SetStatus($"บันทึกแล้ว: {Path.GetFileName(dialog.FileName)}");
                MessageBox.Show(
                    $"บันทึกไฟล์เรียบร้อย\n{dialog.FileName}",
                    "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"ไม่สามารถบันทึกไฟล์ได้\n\n{ex.Message}",
                    "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtOutput.Text)) return;

            if (MessageBox.Show(
                    "ต้องการลบข้อความทั้งหมดออกหรือไม่?", "ยืนยันการลบ",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                fullText = string.Empty;
                SetTextSuppressed(string.Empty);
                SetStatus("ล้างข้อความแล้ว");
                UpdateUiState();
            }
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtOutput.Text))
            {
                Clipboard.SetText(txtOutput.Text);
                SetStatus("คัดลอกแล้ว");
            }
        }

        // ── Text changed: sync fullText only on manual user edits ──────────────
        private void txtOutput_TextChanged(object sender, EventArgs e)
        {
            if (_suppressTextChanged) return;
            fullText = txtOutput.Text;
            UpdateUiState();
        }

        // ── Menu ───────────────────────────────────────────────────────────────

        private void menuSettings_Click(object sender, EventArgs e)
        {
            using var form = new SettingsForm(settings);
            form.ShowDialog(this);
            settings = AppSettings.Load();
        }

        private void menuExit_Click(object sender, EventArgs e) => Close();

        // ── Azure Speech SDK callbacks (called on SDK background threads) ───────

        private void OnRecognizing(object? sender, SpeechRecognitionEventArgs e)
        {
            if (string.IsNullOrEmpty(e.Result.Text)) return;

            // Show preview: accumulated + partial — do NOT modify fullText
            string preview = fullText + e.Result.Text;
            SafeBeginInvoke(() => SetTextSuppressed(preview));
        }

        private void OnRecognized(object? sender, SpeechRecognitionEventArgs e)
        {
            if (e.Result.Reason != ResultReason.RecognizedSpeech) return;
            if (string.IsNullOrEmpty(e.Result.Text)) return;

            fullText += e.Result.Text + " ";
            string snapshot = fullText; // capture before crossing thread boundary

            SafeBeginInvoke(() =>
            {
                SetTextSuppressed(snapshot);
                txtOutput.SelectionStart = txtOutput.Text.Length;
                txtOutput.ScrollToCaret();
                UpdateUiState();
            });
        }

        private void OnCanceled(object? sender, SpeechRecognitionCanceledEventArgs e)
        {
            // ErrorCode == NoError means normal end-of-stream (user pressed Stop).
            // OnSessionStopped will handle the cleanup — nothing to do here.
            if (e.ErrorCode == CancellationErrorCode.NoError) return;

            // Real error path
            string errorMessage = $"รหัสข้อผิดพลาด: {e.ErrorCode}\n{e.ErrorDetails}";

            // Capture the recognizer this callback belongs to.
            // If the user somehow starts a NEW session before this BeginInvoke runs,
            // the captured reference will differ from recognizer and we skip cleanup.
            var thisRecognizer = recognizer;

            SafeBeginInvoke(() =>
            {
                if (thisRecognizer == recognizer) // still the active recognizer?
                {
                    DisposeRecognizer();
                    SetState(AppState.Idle);
                }
                MessageBox.Show(errorMessage, "การจดจำถูกยกเลิก",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            });
        }

        private void OnSessionStopped(object? sender, SessionEventArgs e)
        {
            // Capture which recognizer fired this event.
            var thisRecognizer = recognizer;

            SafeBeginInvoke(() =>
            {
                // Guard: only dispose if this is still the active recognizer.
                // Prevents double-dispose when OnCanceled already cleaned up,
                // and also guards against the case where a new recognizer was
                // created between the BeginInvoke being posted and running.
                if (thisRecognizer == recognizer)
                {
                    DisposeRecognizer();
                    SetState(AppState.Idle);
                }
            });
        }

        // ── Helpers ────────────────────────────────────────────────────────────

        /// <summary>
        /// Apply button/status for the given state.
        /// Must be called on the UI thread.
        /// </summary>
        private void SetState(AppState state)
        {
            _state = state;
            bool hasText = !string.IsNullOrEmpty(fullText);

            switch (state)
            {
                case AppState.Idle:
                    btnStart.Enabled = true;
                    btnStop.Enabled = false;
                    btnSave.Enabled = hasText;
                    btnClear.Enabled = hasText;
                    btnCopy.Enabled = hasText;
                    SetStatus(hasText ? "หยุดแล้ว — พร้อมบันทึก" : "พร้อมใช้งาน");
                    break;

                case AppState.Connecting:
                    btnStart.Enabled = false;
                    btnStop.Enabled = false;
                    btnSave.Enabled = false;
                    btnClear.Enabled = false;
                    btnCopy.Enabled = hasText;
                    SetStatus("กำลังเชื่อมต่อ...");
                    break;

                case AppState.Recording:
                    btnStart.Enabled = false;
                    btnStop.Enabled = true;
                    btnSave.Enabled = false;
                    btnClear.Enabled = false;
                    btnCopy.Enabled = hasText;
                    SetStatus("กำลังฟัง...");
                    break;

                case AppState.Stopping:
                    btnStart.Enabled = false;
                    btnStop.Enabled = false;
                    btnSave.Enabled = false;
                    btnClear.Enabled = false;
                    btnCopy.Enabled = hasText;
                    SetStatus("กำลังหยุด...");
                    break;
            }
        }

        /// <summary>Re-apply the current state (called after text changes).</summary>
        private void UpdateUiState() => SetState(_state);

        /// <summary>Set txtOutput.Text without triggering the fullText sync.</summary>
        private void SetTextSuppressed(string text)
        {
            _suppressTextChanged = true;
            try { txtOutput.Text = text; }
            finally { _suppressTextChanged = false; }
        }

        /// <summary>
        /// Post an action to the UI thread via BeginInvoke (non-blocking).
        /// Skips silently if the form is already disposed.
        /// Safe to call from any thread.
        /// </summary>
        private void SafeBeginInvoke(Action action)
        {
            if (IsDisposed || !IsHandleCreated) return;
            BeginInvoke(action);
        }

        private void SetStatus(string message)
        {
            lblStatus.Text = $"สถานะ: {message}";
        }

        private void DisposeRecognizer()
        {
            if (recognizer == null) return;

            recognizer.Recognizing -= OnRecognizing;
            recognizer.Recognized -= OnRecognized;
            recognizer.Canceled -= OnCanceled;
            recognizer.SessionStopped -= OnSessionStopped;
            recognizer.Dispose();
            recognizer = null;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_state == AppState.Recording || _state == AppState.Connecting)
            {
                if (MessageBox.Show(
                        "กำลังบันทึกเสียงอยู่ ต้องการออกจากโปรแกรมหรือไม่?",
                        "ยืนยันการออก", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                    == DialogResult.No)
                {
                    e.Cancel = true;
                    return;
                }
            }
            DisposeRecognizer();
            base.OnFormClosing(e);
        }
    }
}
