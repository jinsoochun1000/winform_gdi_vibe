using System.Drawing;
using System.Drawing.Drawing2D;
using winform_net45_gdi_tutorial_cursor.Samples;

namespace winform_net45_gdi_tutorial_cursor.Samples.Quality
{
    public class SmoothingAndAlphaSample : IGdiSample
    {
        public string Title
        {
            get { return "부드럽게 / 알파"; }
        }

        public string Category
        {
            get { return "품질"; }
        }

        public string Description
        {
            get { return "SmoothingMode 차이와 Color.FromArgb 알파(투명도) 겹침을 비교합니다."; }
        }

        public string SourceFileName
        {
            get { return "Quality\\SmoothingAndAlphaSample.cs"; }
        }

        public void Draw(Graphics g, Rectangle bounds)
        {
            using (Font labelFont = new Font("Segoe UI", 9F))
            using (SolidBrush labelBrush = new SolidBrush(Color.DimGray))
            {
                g.DrawString("SmoothingMode.None", labelFont, labelBrush, bounds.Left + 20, bounds.Top + 10);
                GraphicsState noneState = g.Save();
                g.SmoothingMode = SmoothingMode.None;
                DrawWavyCircle(g, bounds.Left + 90, bounds.Top + 110, 70);
                g.Restore(noneState);

                g.DrawString("SmoothingMode.AntiAlias", labelFont, labelBrush, bounds.Left + 220, bounds.Top + 10);
                GraphicsState aaState = g.Save();
                g.SmoothingMode = SmoothingMode.AntiAlias;
                DrawWavyCircle(g, bounds.Left + 300, bounds.Top + 110, 70);
                g.Restore(aaState);

                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.DrawString("알파 투명: Color.FromArgb(alpha, color)", labelFont, labelBrush, bounds.Left + 20, bounds.Top + 210);

                int[] alphas = new int[] { 40, 90, 150, 220 };
                Color[] colors = new Color[] { Color.Crimson, Color.RoyalBlue, Color.ForestGreen, Color.DarkOrange };
                int x = bounds.Left + 70;
                int y = bounds.Top + 300;
                for (int i = 0; i < alphas.Length; i++)
                {
                    using (SolidBrush brush = new SolidBrush(Color.FromArgb(alphas[i], colors[i])))
                    {
                        g.FillEllipse(brush, x + i * 55, y - 40 + (i % 2) * 20, 110, 110);
                    }
                }
            }
        }

        private static void DrawWavyCircle(Graphics g, int cx, int cy, int radius)
        {
            using (Pen pen = new Pen(Color.SteelBlue, 4f))
            using (SolidBrush fill = new SolidBrush(Color.FromArgb(50, Color.SteelBlue)))
            {
                Rectangle box = new Rectangle(cx - radius, cy - radius, radius * 2, radius * 2);
                g.FillEllipse(fill, box);
                g.DrawEllipse(pen, box);
                g.DrawLine(pen, cx - radius, cy, cx + radius, cy);
                g.DrawLine(pen, cx, cy - radius, cx, cy + radius);
            }
        }
    }
}
