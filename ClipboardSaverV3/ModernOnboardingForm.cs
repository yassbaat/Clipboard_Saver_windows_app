using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace ClipboardSaver
{
    public class ModernOnboardingForm : Form
    {
        private AppSettings _settings;
        private int _currentStep = 0;
        private Panel _contentPanel;
        private Label _lblTitle;
        private Label _lblDescription;
        private Button _btnNext;
        private Button _btnBack;
        private ShortcutRecorder _recorder;

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int pvAttribute, int cbAttribute);

        public ModernOnboardingForm(AppSettings settings)
        {
            _settings = settings;
            InitializeComponent();
            ApplyTheme();
            ShowStep(0);
        }

        private void InitializeComponent()
        {
            this.Size = new Size(550, 450);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = RaycastTheme.BackgroundColor;

            _contentPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(40) };
            
            _lblTitle = new Label { 
                Font = new Font("Segoe UI Variable Display", 18, FontStyle.Bold), 
                ForeColor = RaycastTheme.AccentColor,
                AutoSize = true,
                Location = new Point(40, 40)
            };

            _lblDescription = new Label { 
                Font = new Font("Segoe UI Variable Display", 11), 
                ForeColor = RaycastTheme.ForegroundColor,
                Size = new Size(470, 200),
                Location = new Point(40, 100)
            };

            _btnNext = new Button { 
                Text = "Next", 
                Size = new Size(120, 40), 
                Location = new Point(390, 370),
                FlatStyle = FlatStyle.Flat,
                BackColor = RaycastTheme.AccentColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 10),
                Cursor = Cursors.Hand
            };
            _btnNext.FlatAppearance.BorderSize = 0;
            _btnNext.Click += (s, e) => NextStep();

            _btnBack = new Button { 
                Text = "Back", 
                Size = new Size(100, 40), 
                Location = new Point(280, 370),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand,
                Visible = false
            };
            _btnBack.FlatAppearance.BorderSize = 0;
            _btnBack.Click += (s, e) => PrevStep();

            this.Controls.Add(_lblTitle);
            this.Controls.Add(_lblDescription);
            this.Controls.Add(_btnNext);
            this.Controls.Add(_btnBack);
            
            this.Paint += (s, e) => {
                using (Pen p = new Pen(RaycastTheme.BorderColor, 2)) {
                    e.Graphics.DrawRectangle(p, 0, 0, this.Width - 1, this.Height - 1);
                }
            };

            // Drag support
            this.MouseDown += (s, e) => {
                if (e.Button == MouseButtons.Left) {
                    ModernSettingsForm.ReleaseCapture();
                    ModernSettingsForm.SendMessage(Handle, ModernSettingsForm.WM_NCLBUTTONDOWN, ModernSettingsForm.HT_CAPTION, 0);
                }
            };
        }

        private void ApplyTheme()
        {
            try {
                int preference = 2; // DWMWCP_ROUND
                DwmSetWindowAttribute(this.Handle, 33, ref preference, sizeof(int));
            } catch { }
        }

        private void ShowStep(int step)
        {
            _currentStep = step;
            _btnBack.Visible = step > 0;
            _btnNext.Text = step == 3 ? "Launch" : "Next";

            if (_recorder != null) _recorder.Visible = false;

            switch (step)
            {
                case 0:
                    _lblTitle.Text = "The Problem";
                    _lblDescription.Text = "Taking a screenshot used to be a friction-heavy process:\n\n" +
                                         "1. Win + Shift + S\n" +
                                         "2. Open an image editor\n" +
                                         "3. Paste and Save As...\n" +
                                         "4. Browse to your target folder\n\n" +
                                         "It's slow, tedious, and breaks your flow.";
                    break;

                case 1:
                    _lblTitle.Text = "The Solution";
                    _lblDescription.Text = "Clipboard Saver makes it instantaneous.\n\n" +
                                         "Just browse to any folder in File Explorer and press your hotkey.\n" +
                                         "The image in your clipboard is saved immediately as a PNG right where you are.\n\n" +
                                         "No windows, no dialogs, no interruptions.";
                    break;

                case 2:
                    _lblTitle.Text = "Configure Your Hotkey";
                    _lblDescription.Text = "Set the shortcut you want to use. We recommend Ctrl+V.\n" +
                                         "Our 'Smart Passthrough' ensures text still pastes normally, but images save to folders.\n\n" +
                                         "Click the box below and record your shortcut:";
                    
                    if (_recorder == null) {
                        _recorder = new ShortcutRecorder {
                            Location = new Point(40, 240),
                            Size = new Size(470, 50),
                            Font = new Font("Segoe UI Semibold", 14)
                        };
                        this.Controls.Add(_recorder);
                    }
                    _recorder.SetShortcut(_settings.HotKey, _settings.Modifiers);
                    _recorder.Visible = true;
                    _recorder.Focus();
                    break;

                case 3:
                    _lblTitle.Text = "You're All Set!";
                    _lblDescription.Text = "Clipboard Saver is now running in your system tray.\n\n" +
                                         "Coded by OXINOS\n" +
                                         "For more about me and my projects, visit:\n\n" +
                                         "https://yasine.net";
                    _lblDescription.Font = new Font(_lblDescription.Font, FontStyle.Bold);
                    break;
            }
        }

        private void NextStep()
        {
            if (_currentStep == 2) {
                _settings.HotKey = _recorder.SelectedKey;
                _settings.Modifiers = _recorder.SelectedModifiers;
            }

            if (_currentStep < 3) {
                ShowStep(_currentStep + 1);
            } else {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void PrevStep()
        {
            if (_currentStep > 0) ShowStep(_currentStep - 1);
        }
    }
}
