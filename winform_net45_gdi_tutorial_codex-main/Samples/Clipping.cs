using System.Drawing;
using System.Drawing.Drawing2D;

namespace winform_net45_gdi_tutorial_codex
{
    public static class Clipping
    {
        public static void Draw(Graphics g)
        {
            using (var path = new GraphicsPath())
            {
                path.AddEllipse(130, 70, 540, 370);
                GraphicsState state = g.Save();
                try
                {
                    g.SetClip(path, CombineMode.Intersect);
                    using (var background = new SolidBrush(Color.LightCyan))
                        g.FillRectangle(background, 0, 0, 800, 520);
                    using (var stripe = new Pen(Color.Teal, 18))
                        for (int x = -520; x < 800; x += 45)
                            g.DrawLine(stripe, x, 0, x + 520, 520);
                }
                finally { g.Restore(state); }
                using (var outline = new Pen(Color.DarkSlateGray, 4))
                    g.DrawPath(outline, path);
            }
        }
    }
}
