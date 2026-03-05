using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ClipboardSaver
{
    public class HotKeyManager : IDisposable
    {
        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vlc);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        private class MessageWindow : NativeWindow, IDisposable
        {
            private const int WM_HOTKEY = 0x0312;
            public event EventHandler HotKeyPressed;

            public MessageWindow()
            {
                CreateHandle(new CreateParams());
            }

            protected override void WndProc(ref Message m)
            {
                base.WndProc(ref m);
                if (m.Msg == WM_HOTKEY)
                {
                    HotKeyPressed?.Invoke(this, EventArgs.Empty);
                }
            }

            public void Dispose()
            {
                DestroyHandle();
            }
        }

        private MessageWindow _window = new MessageWindow();
        private int _currentId;

        public event EventHandler HotKeyPressed
        {
            add { _window.HotKeyPressed += value; }
            remove { _window.HotKeyPressed -= value; }
        }

        public void Register(Keys key, KeyModifiers modifiers)
        {
            _currentId = key.GetHashCode() ^ modifiers.GetHashCode();
            if (!RegisterHotKey(_window.Handle, _currentId, (int)modifiers, (int)key))
            {
                throw new InvalidOperationException("Couldn't register hotkey.");
            }
        }

        public void Unregister()
        {
            if (_currentId != 0)
            {
                UnregisterHotKey(_window.Handle, _currentId);
                _currentId = 0;
            }
        }

        public void Dispose()
        {
            Unregister();
            _window.Dispose();
        }
    }
}
