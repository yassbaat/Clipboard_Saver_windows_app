using System;
using System.Runtime.InteropServices;
using System.Text;

class TestExplorer {
    [ComImport, Guid("85cb6900-4d95-11cf-960c-0080c7f4ee85"), InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
    private interface IShellWindows {
        int Count { get; }
        [return: MarshalAs(UnmanagedType.IDispatch)] object Item([MarshalAs(UnmanagedType.Struct)] object index);
    }

    [ComImport, Guid("0002df05-0000-0000-c000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
    private interface IWebBrowserApp {
        int HWND { get; }
        string LocationURL { get; }
        string LocationName { get; }
        bool Visible { get; }
    }

    static void Main() {
        Type t = Type.GetTypeFromProgID("Shell.Application");
        dynamic shell = Activator.CreateInstance(t);
        object windows = shell.Windows();
        int count = (int)windows.GetType().InvokeMember("Count", System.Reflection.BindingFlags.GetProperty, null, windows, null);
        
        Console.WriteLine($"Found {count} windows/tabs.");
        for (int i = 0; i < count; i++) {
            object win = windows.GetType().InvokeMember("Item", System.Reflection.BindingFlags.InvokeMethod, null, windows, new object[] { i });
            if (win is IWebBrowserApp wb) {
                Console.WriteLine($"Index {i}: HWND={wb.HWND}, Name={wb.LocationName}, Visible={wb.Visible}, URL={wb.LocationURL}");
            }
        }
    }
}
