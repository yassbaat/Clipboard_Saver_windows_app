using System;
using System.IO;
using System.Windows.Forms;
using System.Threading;
using Microsoft.Win32;
using System.Diagnostics;

namespace ClipboardSaver
{
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (args.Length > 0)
            {
                string cmd = args[0].ToLower();
                if (cmd == "/reg")
                {
                    RegisterContextMenu();
                    return;
                }
                else if (cmd == "/unreg")
                {
                    UnregisterContextMenu();
                    return;
                }
                else if (cmd == "/paste")
                {
                    string path = args.Length > 1 ? args[1] : null;

                    // If opened from a background folder without a path, sometimes %V gives the app path or isn't passed right.
                    // Fallback to CurrentDirectory.
                    if (string.IsNullOrEmpty(path)) path = Environment.CurrentDirectory;

                    if (Directory.Exists(path))
                    {
                        AppContext.SaveExplicit(path);
                    }
                    return;
                }
            }

            // Normal background execution
            using (Mutex mutex = new Mutex(false, "Global\\ClipboardSaverV3"))
            {
                if (!mutex.WaitOne(0, false))
                {
                    MessageBox.Show("Clipboard Saver is already running in the system tray.", "Clipboard Saver", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                Application.Run(new AppContext());
            }
        }

        public static void RegisterContextMenu()
        {
            try
            {
                string exePath = Application.ExecutablePath;
                using (RegistryKey key = Registry.ClassesRoot.CreateSubKey(@"Directory\Background\shell\ClipboardSaverV3"))
                {
                    key.SetValue("", "Paste Clipboard Here");
                    key.SetValue("Icon", exePath + ",0");

                    using (RegistryKey commandKey = key.CreateSubKey("command"))
                    {
                        // %V passes the folder path.
                        commandKey.SetValue("", $"\"{exePath}\" /paste \"%V\"");
                    }
                }
                MessageBox.Show("Context menu registered successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to register context menu. Try running as Administrator.\n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void UnregisterContextMenu()
        {
            try
            {
                Registry.ClassesRoot.DeleteSubKeyTree(@"Directory\Background\shell\ClipboardSaverV3", false);
                MessageBox.Show("Context menu unregistered.");
            }
            catch { }
        }
    }
}
