using System;
using System.Diagnostics;
using System.Security.Principal;
using System.Windows.Forms;

namespace ClipboardSaverInstaller
{
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (args.Length > 0 && args[0].ToLower() == "/u")
            {
                if (!IsAdministrator())
                {
                    RunElevated("/u");
                    return;
                }
                Application.Run(new InstallerForm(true));
                return;
            }

            if (!IsAdministrator())
            {
                RunElevated("");
                return;
            }

            Application.Run(new InstallerForm(false));
        }

        public static bool IsAdministrator()
        {
            var identity = WindowsIdentity.GetCurrent();
            var principal = new WindowsPrincipal(identity);
            return principal.IsInRole(WindowsBuiltInRole.Administrator);
        }

        private static void RunElevated(string args)
        {
            var exeName = Process.GetCurrentProcess().MainModule.FileName;
            ProcessStartInfo startInfo = new ProcessStartInfo(exeName)
            {
                Verb = "runas",
                Arguments = args,
                UseShellExecute = true
            };
            try
            {
                Process.Start(startInfo);
            }
            catch (Exception)
            {
                MessageBox.Show("Administrator privileges are required to install Clipboard Saver.", "Elevation Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}