using System.Drawing;
using System.Drawing.Drawing2D;

namespace winform_net45_gdi_tutorial_codex
{
    public static class Pens
    {
        public static void Draw(Graphics g)
        {
            DashStyle[] styles = { DashStyle.Solid, DashStyle.Dash, DashStyle.Dot, DashStyle.DashDot };
            using (var font = new Font("Segoe UI", 14))
            using (var label = new SolidBrush(Color.DimGray))
            {
                for (int i = 0; i < styles.Length; i++)
                {
                    int y = 80 + i * 90;
                    g.DrawString(styles[i].ToString(), font, label, 50, y - 15);
                    using (var pen = new Pen(Color.Teal, 3 + i * 2))
                    {
                        pen.DashStyle = styles[i];
                        pen.StartCap = LineCap.Round;
                        pen.EndCap = LineCap.ArrowAnchor;
                        g.DrawLine(pen, 220, y, 710, y);
                    }
                }
            }
        }
    }
}
