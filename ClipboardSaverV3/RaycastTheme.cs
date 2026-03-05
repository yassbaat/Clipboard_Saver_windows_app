using System;
using System.Drawing;
using System.Windows.Forms;

namespace ClipboardSaver
{
    public static class RaycastTheme
    {
        public static Color BackgroundColor = Color.FromArgb(20, 20, 20); // Deep Dark Grey
        public static Color ForegroundColor = Color.FromArgb(240, 240, 240); // Soft White
        public static Color AccentColor = Color.FromArgb(255, 99, 71); // Tomato / Raycast Orange-ish
        public static Color InputBackground = Color.FromArgb(40, 40, 40);
        public static Color BorderColor = Color.FromArgb(60, 60, 60);

        public static Font MainFont = new Font("Segoe UI Variable Display", 10, FontStyle.Regular);
        public static Font HeaderFont = new Font("Segoe UI Variable Display", 12, FontStyle.Bold);

        public static void Apply(Control c)
        {
            c.BackColor = BackgroundColor;
            c.ForeColor = ForegroundColor;
            foreach (Control child in c.Controls)
            {
                Apply(child);
            }
        }
    }

    // Custom Button for flat look
    public class RayButton : Button
    {
        public RayButton()
        {
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
            this.BackColor = RaycastTheme.AccentColor;
            this.ForeColor = Color.White;
            this.Font = new Font(RaycastTheme.MainFont, FontStyle.Bold);
            this.Cursor = Cursors.Hand;
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            base.OnPaint(pevent);
            // Draw rounded corners or specific style if needed
        }
    }
}
