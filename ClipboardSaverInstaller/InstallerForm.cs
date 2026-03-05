using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Win32;
using System.Diagnostics;

namespace ClipboardSaverInstaller
{
    public partial class InstallerForm : Form
    {
        private bool _isUninstall;
        private string _targetDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "ClipboardSaverV3");

        public InstallerForm(bool isUninstall)
        {
            _isUninstall = isUninstall;
            this.Size = new Size(500, 350);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Text = _isUninstall ? "Clipboard Saver Uninstall" : "Clipboard Saver Setup";

            Label header = new Label()
            {
                Text = _isUninstall ? "Uninstall Clipboard Saver V3" : "Welcome to Clipboard Saver V3 Setup",
                Font = new Font("Segoe UI", 16, FontStyle.Regular),
                Location = new Point(20, 20),
                AutoSize = true
            };

            Label desc = new Label()
            {
                Text = _isUninstall ? "This will remove Clipboard Saver from your computer." : "Click Install to copy files and register the app.",
                Font = new Font("Segoe UI", 10),
                Location = new Point(20, 70),
                AutoSize = true
            };

            Button btnAction = new Button()
            {
                Text = _isUninstall ? "Uninstall" : "Install",
                Location = new Point(340, 260),
                Size = new Size(120, 40),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnAction.Click += (s, e) => { if (_isUninstall) PerformUninstall(); else PerformInstall(); };

            Button btnCancel = new Button()
            {
                Text = "Cancel",
                Location = new Point(200, 260),
                Size = new Size(120, 40),
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.Add(header);
            this.Controls.Add(desc);
            this.Controls.Add(btnAction);
            this.Controls.Add(btnCancel);
        }

        private void PerformInstall()
        {
            this.Enabled = false;
            try
            {
                // Kill process if running
                foreach (var p in Process.GetProcessesByName("ClipboardSaverApp"))
                {
                    try { p.Kill(); } catch { }
                }

                if (!Directory.Exists(_targetDir))
                    Directory.CreateDirectory(_targetDir);

                string targetExe = Path.Combine(_targetDir, "ClipboardSaverApp.exe");

                // Extract embedded resource
                using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("ClipboardSaverInstaller.ClipboardSaverApp.exe"))
                {
                    if (stream == null) throw new Exception("Resource not found. Please re-compile installer.");
                    using (FileStream fileStream = new FileStream(targetExe, FileMode.Create))
                    {
                        stream.CopyTo(fileStream);
                    }
                }

                // Copy Installer for Uninstallation
                string uninstallerExe = Path.Combine(_targetDir, "Uninstall.exe");
                File.Copy(Application.ExecutablePath, uninstallerExe, true);

                // Create Shortcut
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string shortcutScript = $"$WshShell = New-Object -comObject WScript.Shell; $Shortcut = $WshShell.CreateShortcut('{Path.Combine(desktopPath, "Clipboard Saver V3.lnk")}'); $Shortcut.TargetPath = '{targetExe}'; $Shortcut.WorkingDirectory = '{_targetDir}'; $Shortcut.Save()";
                RunPS(shortcutScript);

                // Create Startup shortcut
                string startupPath = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
                string startupScript = $"$WshShell = New-Object -comObject WScript.Shell; $Shortcut = $WshShell.CreateShortcut('{Path.Combine(startupPath, "Clipboard Saver V3.lnk")}'); $Shortcut.TargetPath = '{targetExe}'; $Shortcut.WorkingDirectory = '{_targetDir}'; $Shortcut.Save()";
                RunPS(startupScript);

                // Register Uninstall
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\ClipboardSaverV3"))
                {
                    key.SetValue("DisplayName", "Clipboard Saver V3");
                    key.SetValue("DisplayIcon", targetExe);
                    key.SetValue("UninstallString", $"\"{uninstallerExe}\" /u");
                    key.SetValue("Publisher", "Yassir");
                }

                // Register Context Menu
                Process.Start(targetExe, "/reg")?.WaitForExit();

                MessageBox.Show("Installation complete!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Start the app
                Process.Start(new ProcessStartInfo(targetExe) { WorkingDirectory = _targetDir });
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Installation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Enabled = true;
            }
        }

        private void PerformUninstall()
        {
            this.Enabled = false;
            try
            {
                // Kill process if running
                foreach (var p in Process.GetProcessesByName("ClipboardSaverApp"))
                {
                    try { p.Kill(); p.WaitForExit(); } catch { }
                }

                string targetExe = Path.Combine(_targetDir, "ClipboardSaverApp.exe");

                // Unregister Context Menu
                if (File.Exists(targetExe)) {
                    Process.Start(targetExe, "/unreg")?.WaitForExit();
                }

                // Delete shortcuts
                string desktopPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "Clipboard Saver V3.lnk");
                if (File.Exists(desktopPath)) File.Delete(desktopPath);

                string startupPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Startup), "Clipboard Saver V3.lnk");
                if (File.Exists(startupPath)) File.Delete(startupPath);

                // Delete Uninstall Registry
                Registry.CurrentUser.DeleteSubKeyTree(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\ClipboardSaverV3", false);

                MessageBox.Show("Uninstalled successfully! Some empty folders may remain.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Uninstallation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Enabled = true;
            }
        }

        private void RunPS(string script)
        {
            Process.Start(new ProcessStartInfo()
            {
                FileName = "powershell.exe",
                Arguments = $"-Command \"{script}\"",
                WindowStyle = ProcessWindowStyle.Hidden,
                CreateNoWindow = true
            })?.WaitForExit();
        }
    }
}
