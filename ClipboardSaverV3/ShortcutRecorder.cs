using System;
using System.Drawing;
using System.Windows.Forms;

namespace ClipboardSaver
{
    public class ShortcutRecorder : TextBox
    {
        public Keys SelectedKey { get; private set; }
        public KeyModifiers SelectedModifiers { get; private set; }

        public ShortcutRecorder()
        {
            this.ReadOnly = true;
            this.BackColor = RaycastTheme.InputBackground;
            this.ForeColor = RaycastTheme.ForegroundColor;
            this.BorderStyle = BorderStyle.FixedSingle;
            this.TextAlign = HorizontalAlignment.Center;
            this.Text = "Click to record...";
            this.Cursor = Cursors.Hand;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            e.SuppressKeyPress = true; // Don't type the character

            // Ignore modifier keys by themselves
            if (e.KeyCode == Keys.ControlKey || e.KeyCode == Keys.ShiftKey || e.KeyCode == Keys.Menu)
            {
                return;
            }

            // Capture
            SelectedModifiers = 0;
            if (e.Control) SelectedModifiers |= KeyModifiers.Control;
            if (e.Alt) SelectedModifiers |= KeyModifiers.Alt;
            if (e.Shift) SelectedModifiers |= KeyModifiers.Shift;

            SelectedKey = e.KeyCode;

            UpdateDisplay();
        }

        public void SetShortcut(Keys key, KeyModifiers mods)
        {
            SelectedKey = key;
            SelectedModifiers = mods;
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            string modString = "";
            if ((SelectedModifiers & KeyModifiers.Control) != 0) modString += "Ctrl + ";
            if ((SelectedModifiers & KeyModifiers.Alt) != 0) modString += "Alt + ";
            if ((SelectedModifiers & KeyModifiers.Shift) != 0) modString += "Shift + ";

            this.Text = $"{modString}{SelectedKey}";
            this.BackColor = RaycastTheme.InputBackground;
        }
        
        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            this.BackColor = Color.FromArgb(50, 50, 50); // Highlight
            this.Text = "Press keys...";
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            UpdateDisplay();
        }
    }
}
