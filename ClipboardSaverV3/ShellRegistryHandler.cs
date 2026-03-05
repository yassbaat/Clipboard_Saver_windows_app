using System;
using Microsoft.Win32;
using System.Windows.Forms;
using System.IO;

namespace ClipboardSaver
{
    public static class ShellRegistryHandler
    {
        private const string MenuName = "ClipboardSaver";
        private const string MenuText = "Paste Clipboard Here";
        
        public static void Register()
        {
            try
            {
                string exePath = Application.ExecutablePath;
                
                // Background of directories
                using (RegistryKey key = Registry.ClassesRoot.CreateSubKey(@"Directory\Background\shell\" + MenuName))
                {
                    key.SetValue("", MenuText);
                    key.SetValue("Icon", exePath);
                    using (RegistryKey commandKey = key.CreateSubKey("command"))
                    {
                        commandKey.SetValue("", $"\"{exePath}\" /paste");
                    }
                }

                // Folders (for right-clicking on a folder in the tree or right panel)
                using (RegistryKey key = Registry.ClassesRoot.CreateSubKey(@"Directory\shell\" + MenuName))
                {
                    key.SetValue("", MenuText);
                    key.SetValue("Icon", exePath);
                    using (RegistryKey commandKey = key.CreateSubKey("command"))
                    {
                        commandKey.SetValue("", $"\"{exePath}\" /paste");
                    }
                }

                MessageBox.Show("Successfully registered shell context menu.", "Clipboard Saver", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Registry error: {ex.Message}", "Clipboard Saver", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void Unregister()
        {
            try
            {
                Registry.ClassesRoot.DeleteSubKeyTree(@"Directory\Background\shell\" + MenuName, false);
                Registry.ClassesRoot.DeleteSubKeyTree(@"Directory\shell\" + MenuName, false);
                MessageBox.Show("Successfully unregistered shell context menu.", "Clipboard Saver", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Registry error: {ex.Message}", "Clipboard Saver", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
