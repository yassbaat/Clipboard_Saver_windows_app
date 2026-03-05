using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Media;
using System.Threading;
using System.Runtime.InteropServices;
using System.Text;
using System.Collections.Specialized;
using System.Diagnostics;

namespace ClipboardSaver
{
    public class AppContext : ApplicationContext
    {
        private NotifyIcon _notifyIcon;
        private HotKeyManager _hotKeyManager;
        private AppSettings _settings;

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        public AppContext()
        {
            _settings = AppSettings.Load();

            _notifyIcon = new NotifyIcon
            {
                Icon = SystemIcons.Application,
                Visible = true,
                Text = "Clipboard Saver V3"
            };

            // Extract the embedded icon directly from this executable's compiled resources
            try
            {
                string exePath = System.Diagnostics.Process.GetCurrentProcess().MainModule?.FileName ?? "";
                if (!string.IsNullOrEmpty(exePath))
                {
                    Icon? appIcon = Icon.ExtractAssociatedIcon(exePath);
                    if (appIcon != null)
                    {
                        _notifyIcon.Icon = appIcon;
                    }
                }
            } catch { }

            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add("Settings", null, (s, e) => ShowSettings());
            menu.Items.Add("-");
            menu.Items.Add("Exit", null, (s, e) => Exit());
            _notifyIcon.ContextMenuStrip = menu;

            _notifyIcon.DoubleClick += (s, e) => ShowSettings();
            _notifyIcon.MouseClick += (s, e) => {
                if (e.Button == MouseButtons.Left) ShowSettings();
            };

            _hotKeyManager = new HotKeyManager();
            _hotKeyManager.HotKeyPressed += (s, e) => HandleHotKey();
            RegisterCurrentHotKey();

            if (_settings.IsFirstRun)
            {
                ShowOnboarding();
            }
        }

        private void ShowOnboarding()
        {
            using (var form = new ModernOnboardingForm(_settings))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    _settings.IsFirstRun = false;
                    _settings.Save();
                    RegisterCurrentHotKey();
                    UpdateTrayText();
                }
            }
        }

        private void ShowSettings()
        {
            using (var form = new ModernSettingsForm(_settings))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    _settings.Save();
                    RegisterCurrentHotKey();
                    UpdateTrayText();
                }
            }
        }

        private void UpdateTrayText()
        {
            _notifyIcon.Text = $"Clipboard Saver V3 ({_settings.Modifiers}+{_settings.HotKey})";
        }

        private void RegisterCurrentHotKey()
        {
            try
            {
                _hotKeyManager.Unregister();
                _hotKeyManager.Register(_settings.HotKey, _settings.Modifiers);
            }
            catch
            {
                _notifyIcon.ShowBalloonTip(3000, "Hotkey Conflict", "Could not register hotkey. It might be in use.", ToolTipIcon.Warning);
            }
        }

        private void HandleHotKey()
        {
            if (!Clipboard.ContainsImage() && !Clipboard.ContainsText())
            {
                Passthrough();
                return;
            }

            if (_settings.SaveInActiveExplorer)
            {
                IntPtr hWnd = GetForegroundWindow();
                StringBuilder className = new StringBuilder(256);
                GetClassName(hWnd, className, 256);
                string cls = className.ToString();

                // If active window is Explorer
                if (cls == "CabinetWClass" || cls == "Progman" || cls == "WorkerW")
                {
                    bool success = NativePasteDrop();
                    if (!success) Passthrough();
                    return;
                }
            }

            // Fallback scenario: They are NOT in Explorer.
            // If they bound the global hotkey to 'Ctrl+V', they are overriding normal Windows paste.
            // We should let the original paste pass through so Chrome/Word works normally.
            if (_settings.HotKey == Keys.V && _settings.Modifiers == KeyModifiers.Control)
            {
                Passthrough();
            }
            else
            {
                // If it's a custom hotkey like Ctrl+Alt+V, save it to the default background folder silently.
                SaveExplicit(_settings.SavePath);
            }
        }


        [DllImport("user32.dll")]
        private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

        private const int KEYEVENTF_KEYUP = 0x0002;

        private bool NativePasteDrop()
        {
            string tempDir = Path.Combine(Path.GetTempPath(), "ClipboardSaverActive");
            if (!Directory.Exists(tempDir)) Directory.CreateDirectory(tempDir);
            
            // Clean up old temporary pastes
            foreach (string file in Directory.GetFiles(tempDir))
            {
                try { File.Delete(file); } catch { }
            }

            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string filename = "";

            string targetFile = "";
            bool success = false;

            if (Clipboard.ContainsImage())
            {
                Image img = null;
                for (int i = 0; i < 5; i++)
                {
                    if (Clipboard.ContainsImage())
                    {
                        img = Clipboard.GetImage();
                        if (img != null) break;
                    }
                    Thread.Sleep(100);
                }
                if (img == null) return false;

                filename = $"screenshot_{timestamp}.png";
                targetFile = Path.Combine(tempDir, filename);
                img.Save(targetFile, System.Drawing.Imaging.ImageFormat.Png);
                img.Dispose();
                success = true;
            }
            else if (Clipboard.ContainsText())
            {
                string text = Clipboard.GetText();
                if (string.IsNullOrEmpty(text)) return false;

                filename = $"text_{timestamp}.txt";
                targetFile = Path.Combine(tempDir, filename);
                File.WriteAllText(targetFile, text);
                success = true;
            }

            if (!success || string.IsNullOrEmpty(targetFile)) return false;

            // Put file in clipboard drop list
            StringCollection paths = new StringCollection();
            paths.Add(targetFile);
            Clipboard.SetFileDropList(paths);

            // Wait a tiny fraction before firing Ctrl+V
            Thread.Sleep(100);
            
            // Simulate Ctrl+V to active window (Explorer)
            _hotKeyManager.Unregister(); // unregister so we don't catch V

            // Force release of user's physical modifiers to ensure Ctrl+V works perfectly
            keybd_event(0x11, 0, KEYEVENTF_KEYUP, UIntPtr.Zero); // VK_CONTROL
            keybd_event(0x12, 0, KEYEVENTF_KEYUP, UIntPtr.Zero); // VK_MENU (Alt)
            keybd_event(0x10, 0, KEYEVENTF_KEYUP, UIntPtr.Zero); // VK_SHIFT
            keybd_event(0x5B, 0, KEYEVENTF_KEYUP, UIntPtr.Zero); // VK_LWIN

            Thread.Sleep(50); // slight pause

            // Press clean Ctrl+V
            keybd_event(0x11, 0, 0, UIntPtr.Zero); // VK_CONTROL DOWN
            keybd_event(0x56, 0, 0, UIntPtr.Zero); // 'V' DOWN
            keybd_event(0x56, 0, KEYEVENTF_KEYUP, UIntPtr.Zero); // 'V' UP
            keybd_event(0x11, 0, KEYEVENTF_KEYUP, UIntPtr.Zero); // VK_CONTROL UP

            // Re-register hotkey shortly after
            var t = new System.Windows.Forms.Timer();
            t.Interval = 200; 
            t.Tick += (s, e) =>
            {
                RegisterCurrentHotKey();
                t.Stop();
                t.Dispose();
            };
            t.Start();

            SystemSounds.Asterisk.Play();
            _notifyIcon.ShowBalloonTip(1000, "Sent to Active Folder", $"Pasted {filename} into current view.", ToolTipIcon.Info);
            
            return true;
        }

        public static void SaveExplicit(string targetFolder)
        {
            try
            {
                if (!Directory.Exists(targetFolder)) Directory.CreateDirectory(targetFolder);

                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                if (Clipboard.ContainsImage())
                {
                    Image img = Clipboard.GetImage();
                    if (img == null) return;
                    img.Save(Path.Combine(targetFolder, $"screenshot_{timestamp}.png"), System.Drawing.Imaging.ImageFormat.Png);
                    img.Dispose();
                }
                else if (Clipboard.ContainsText())
                {
                    string text = Clipboard.GetText();
                    if (string.IsNullOrEmpty(text)) return;
                    File.WriteAllText(Path.Combine(targetFolder, $"text_{timestamp}.txt"), text);
                }
                SystemSounds.Asterisk.Play();
            }
            catch (Exception ex)
            {
                SystemSounds.Hand.Play();
                Debug.WriteLine(ex.Message);
            }
        }

        private void Passthrough()
        {
            _hotKeyManager.Unregister();

            // Force release modifiers first
            keybd_event(0x11, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
            keybd_event(0x12, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
            keybd_event(0x10, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
            keybd_event(0x5B, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
            Thread.Sleep(50);

            // Re-apply modifiers for actual passthrough based on settings
            if ((_settings.Modifiers & KeyModifiers.Control) == KeyModifiers.Control) keybd_event(0x11, 0, 0, UIntPtr.Zero);
            if ((_settings.Modifiers & KeyModifiers.Alt) == KeyModifiers.Alt) keybd_event(0x12, 0, 0, UIntPtr.Zero);
            if ((_settings.Modifiers & KeyModifiers.Shift) == KeyModifiers.Shift) keybd_event(0x10, 0, 0, UIntPtr.Zero);
            
            // Determine keycode
            byte vk = (byte)((int)_settings.HotKey & 0xFF);
            keybd_event(vk, 0, 0, UIntPtr.Zero);
            keybd_event(vk, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);

            // Release modifiers
            if ((_settings.Modifiers & KeyModifiers.Control) == KeyModifiers.Control) keybd_event(0x11, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
            if ((_settings.Modifiers & KeyModifiers.Alt) == KeyModifiers.Alt) keybd_event(0x12, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
            if ((_settings.Modifiers & KeyModifiers.Shift) == KeyModifiers.Shift) keybd_event(0x10, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);

            var t = new System.Windows.Forms.Timer();
            t.Interval = 150; 
            t.Tick += (s, e) => { RegisterCurrentHotKey(); t.Stop(); t.Dispose(); };
            t.Start();
        }

        private void Exit()
        {
            _hotKeyManager.Dispose();
            _notifyIcon.Visible = false;
            Application.Exit();
        }
    }
}
