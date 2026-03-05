using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace ClipboardSaver
{
    public static class IconGenerator
    {
        public static void GenerateIcon(string path)
        {
            try
            {
                if (File.Exists("app_logo.png"))
                {
                    using (Bitmap png = new Bitmap("app_logo.png"))
                    using (Bitmap iconBmp = new Bitmap(png, new Size(256, 256)))
                    {
                        IntPtr hIcon = iconBmp.GetHicon();
                        using (Icon icon = Icon.FromHandle(hIcon))
                        {
                            using (FileStream stream = new FileStream(path, FileMode.Create))
                            {
                                icon.Save(stream);
                            }
                        }
                    }
                    return;
                }

                using (Bitmap bmp = new Bitmap(256, 256))
// ... rest of fallback logic ...
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.Clear(Color.Transparent);

                    // Background Circle (Dark Modern Grey/Blue)
                    using (Brush bg = new SolidBrush(Color.FromArgb(30, 30, 40)))
                    {
                        g.FillEllipse(bg, 10, 10, 236, 236);
                    }

                    // Inner Camera Shutter / Clipboard shape
                    // Let's do a simple clipboard shape
                    using (Pen p = new Pen(Color.White, 15))
                    {
                        // Clipboard Outline
                        g.DrawRectangle(p, 70, 70, 116, 130);
                        
                        // Clipboard Clip
                        g.FillRectangle(Brushes.White, 90, 60, 76, 30);
                    }
                    
                    // Add a small "V" for the shortcut hint
                    using (Font f = new Font("Segoe UI", 60, FontStyle.Bold))
                    {
                        SizeF size = g.MeasureString("V", f);
                        g.DrawString("V", f, Brushes.Cyan, (256 - size.Width) / 2, 110);
                    }

                        // Create proper Icon from Handle
                        using (Bitmap iconBmp = new Bitmap(bmp, new Size(256, 256)))
                        {
                            IntPtr hIcon = iconBmp.GetHicon();
                            using (Icon icon = Icon.FromHandle(hIcon))
                            {
                                using (FileStream stream = new FileStream(path, FileMode.Create))
                                {
                                    icon.Save(stream);
                                }
                            }
                            // Cleanup handle
                            // Usually need DestroyIcon(hIcon) via P/Invoke but .NET might handle it via Icon dispose? 
                            // To be safe, let's just use the Icon object.
                        }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to generate icon: " + ex.Message);
            }
        }
    }
}
