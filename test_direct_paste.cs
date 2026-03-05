using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using System.Collections.Specialized;
using System.IO;

class TestDirectPaste {
    [DllImport("user32.dll")]
    private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);
    
    private const int KEYEVENTF_EXTENDEDKEY = 0x0001;
    private const int KEYEVENTF_KEYUP = 0x0002;

    [STAThread]
    static void Main() {
        Console.WriteLine("Testing KeyUp + ^v Paste. Switch to an Explorer window in 3 seconds.");
        Thread.Sleep(3000);

        string tempFile = Path.Combine(Path.GetTempPath(), $"test_paste_{DateTime.Now:HHmmss}.txt");
        File.WriteAllText(tempFile, "Hello from keybd_event paste!");

        StringCollection paths = new StringCollection();
        paths.Add(tempFile);
        Clipboard.SetFileDropList(paths);

        // Force KeyUp for Control, Alt, Shift (in case user is holding them)
        keybd_event(0x11, 0, KEYEVENTF_KEYUP, UIntPtr.Zero); // VK_CONTROL
        keybd_event(0x12, 0, KEYEVENTF_KEYUP, UIntPtr.Zero); // VK_MENU (Alt)
        keybd_event(0x10, 0, KEYEVENTF_KEYUP, UIntPtr.Zero); // VK_SHIFT

        Thread.Sleep(50); // Small gap

        // Press Ctrl+V using keybd_event instead of SendKeys
        keybd_event(0x11, 0, 0, UIntPtr.Zero); // Ctrl down
        keybd_event(0x56, 0, 0, UIntPtr.Zero); // V down
        keybd_event(0x56, 0, KEYEVENTF_KEYUP, UIntPtr.Zero); // V up
        keybd_event(0x11, 0, KEYEVENTF_KEYUP, UIntPtr.Zero); // Ctrl up

        Console.WriteLine("Pasted.");
    }
}
