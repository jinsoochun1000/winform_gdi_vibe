using System.Drawing;
using System.Drawing.Drawing2D;

namespace winform_net45_gdi_tutorial_codex
{
    public static class Transforms
    {
        public static void Draw(Graphics g)
        {
            using (var axis = new Pen(Color.LightGray))
            {
                g.DrawLine(axis, 400, 40, 400, 480);
                g.DrawLine(axis, 40, 260, 760, 260);
            }
            for (int i = 0; i < 6; i++)
            {
                GraphicsState state = g.Save();
                try
                {
                    g.TranslateTransform(400, 260);
                    g.RotateTransform(i * 60);
                    g.ScaleTransform(1.2f, 0.8f);
                    using (var fill = new SolidBrush(Color.FromArgb(140, 30 + i * 30, 110, 210)))
                    using (var pen = new Pen(Color.SteelBlue, 2))
                    {
                        g.FillRectangle(fill, 35, -35, 210, 70);
                        g.DrawRectangle(pen, 35, -35, 210, 70);
                    }
                }
                finally { g.Restore(state); }
            }
        }
    }
}
