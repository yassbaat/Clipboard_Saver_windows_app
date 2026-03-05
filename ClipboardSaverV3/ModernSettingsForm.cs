using System;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace ClipboardSaver
{
    public class ModernSettingsForm : Form
    {
        private AppSettings _settings;
        private ShortcutRecorder _shortcutRecorder;
        private CheckBox _chkActiveExplorer;
        private CheckBox _chkStartup;
        private Button _btnSave;

        // DWM Attributes for Rounded Corners (Windows 11)
        [DllImport("dwmapi.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int pvAttribute, int cbAttribute);

        public const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
        public const int DWMWCP_ROUND = 2;

        public ModernSettingsForm(AppSettings settings)
        {
            _settings = settings;
            InitializeComponent();
            ApplyTheme();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(500, 350);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = RaycastTheme.BackgroundColor;
            this.Padding = new Padding(2); // Border effect

            // Header (Drag Area)
            Label header = new Label()
            {
                Text = "Clipboard Saver Settings",
                Font = RaycastTheme.HeaderFont,
                ForeColor = RaycastTheme.AccentColor,
                Location = new Point(20, 20),
                AutoSize = true
            };

            // Close Button (Small 'x' top right)
            Button closeBtn = new Button()
            {
                Text = "×",
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.Gray,
                Location = new Point(460, 10),
                Size = new Size(30, 30),
                Font = new Font("Segoe UI", 12),
                Cursor = Cursors.Hand
            };
            closeBtn.FlatAppearance.BorderSize = 0;
            closeBtn.Click += (s, e) => this.Close();

            // Shortcut Label
            Label lblShortcut = new Label() { Text = "Global Hotkey", Location = new Point(20, 70), Font = RaycastTheme.MainFont, ForeColor = Color.Gray, AutoSize = true };
            
            // Recorder
            _shortcutRecorder = new ShortcutRecorder()
            {
                Location = new Point(20, 100),
                Size = new Size(460, 40),
                Font = new Font("Segoe UI Semibold", 12),
                // Fix for ShortcutRecorder usage
            };
            // Set initial shortcut in LoadData

            // Active Explorer Toggle
            _chkActiveExplorer = new CheckBox()
            {
                Text = "Save to Active Explorer Folder",
                Location = new Point(20, 160),
                Size = new Size(460, 30),
                Font = RaycastTheme.MainFont,
                ForeColor = RaycastTheme.ForegroundColor,
                Cursor = Cursors.Hand
            };

            // Startup Toggle
            _chkStartup = new CheckBox()
            {
                Text = "Start at Login",
                Location = new Point(20, 200),
                Size = new Size(460, 30),
                Font = RaycastTheme.MainFont,
                ForeColor = RaycastTheme.ForegroundColor,
                Cursor = Cursors.Hand
            };

            // Save Button
            _btnSave = new Button()
            {
                Text = "Save Changes",
                Location = new Point(340, 280),
                Size = new Size(140, 40),
                BackColor = RaycastTheme.AccentColor,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 10),
                DialogResult = DialogResult.OK,
                Cursor = Cursors.Hand
            };
            _btnSave.FlatAppearance.BorderSize = 0;
            _btnSave.Click += BtnSave_Click;

            this.Controls.Add(header);
            this.Controls.Add(closeBtn);
            this.Controls.Add(lblShortcut);
            this.Controls.Add(_shortcutRecorder);
            this.Controls.Add(_chkActiveExplorer);
            this.Controls.Add(_chkStartup);
            this.Controls.Add(_btnSave);

            // Drag Functionality
            this.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    ReleaseCapture();
                    SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
                }
            };
            
            // Paint Border
            this.Paint += (s, e) =>
            {
                using (Pen p = new Pen(RaycastTheme.BorderColor, 2))
                {
                    e.Graphics.DrawRectangle(p, 0, 0, this.Width - 1, this.Height - 1);
                }
            };
        }

        private void ApplyTheme()
        {
            // Try to set rounded corners on Windows 11
            try
            {
                int preference = DWMWCP_ROUND;
                DwmSetWindowAttribute(this.Handle, DWMWA_WINDOW_CORNER_PREFERENCE, ref preference, sizeof(int));
            }
            catch { } // Fails on older Windows, ignore
        }

        private void LoadData()
        {
            _shortcutRecorder.SetShortcut(_settings.HotKey, _settings.Modifiers);
            _chkActiveExplorer.Checked = _settings.SaveInActiveExplorer;
            
            // Check registry for startup
            _chkStartup.Checked = IsStartupEnabled();
        }

        private bool IsStartupEnabled()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", false))
                {
                    return key?.GetValue("ClipboardSaver") != null;
                }
            }
            catch { return false; }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            _settings.HotKey = _shortcutRecorder.SelectedKey;
            _settings.Modifiers = _shortcutRecorder.SelectedModifiers;
            _settings.SaveInActiveExplorer = _chkActiveExplorer.Checked;
            
            SetStartup(_chkStartup.Checked);

            _settings.Save();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void SetStartup(bool enable)
        {
             try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", true))
                {
                    if (enable)
                    {
                        key.SetValue("ClipboardSaver", Application.ExecutablePath);
                    }
                    else
                    {
                        key.DeleteValue("ClipboardSaver", false);
                    }
                }
            }
            catch { }
        }

        // Drag Helpers
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
    }
}
