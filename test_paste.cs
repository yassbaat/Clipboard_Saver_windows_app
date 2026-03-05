using System;
using System.IO;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Threading;
using System.Collections.Specialized;

class CtrlVTest {
    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern int GetClassName(IntPtr hWnd, System.Text.StringBuilder lpClassName, int nMaxCount);

    [STAThread]
    static void Main() {
        // Wait briefly so we can switch to an Explorer window
        Console.WriteLine("Switch to Explorer and wait 3 seconds...");
        Thread.Sleep(3000);

        IntPtr hWnd = GetForegroundWindow();
        System.Text.StringBuilder className = new System.Text.StringBuilder(256);
        GetClassName(hWnd, className, className.Capacity);

        Console.WriteLine($"Active window class: {className.ToString()}");

        if (className.ToString() == "CabinetWClass" || className.ToString() == "Progman" || className.ToString() == "WorkerW") {
            // Create a temp file
            string tempFile = Path.Combine(Path.GetTempPath(), $"test_paste_{DateTime.Now:HHmmss}.txt");
            File.WriteAllText(tempFile, "Hello from the new paste method!");

            // Put file in clipboard
            StringCollection paths = new StringCollection();
            paths.Add(tempFile);
            Clipboard.SetFileDropList(paths);

            // Send Ctrl+V
            SendKeys.SendWait("^v");
            
            Console.WriteLine("Sent Ctrl+V");
        } else {
            Console.WriteLine("Explorer is not active.");
        }
    }
}
