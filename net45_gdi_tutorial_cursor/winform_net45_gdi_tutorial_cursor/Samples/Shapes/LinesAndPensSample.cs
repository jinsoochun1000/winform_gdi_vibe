using System.Drawing;
using System.Drawing.Drawing2D;
using winform_net45_gdi_tutorial_cursor.Samples;

namespace winform_net45_gdi_tutorial_cursor.Samples.Shapes
{
    public class LinesAndPensSample : IGdiSample
    {
        public string Title
        {
            get { return "선과 Pen"; }
        }

        public string Category
        {
            get { return "도형"; }
        }

        public string Description
        {
            get { return "Pen의 두께, 색, 점선 스타일, 선 끝(LineCap), 꺾임(LineJoin)을 비교합니다."; }
        }

        public string SourceFileName
        {
            get { return "Shapes\\LinesAndPensSample.cs"; }
        }

        public void Draw(Graphics g, Rectangle bounds)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int y = bounds.Top + 20;
            int left = bounds.Left + 20;
            int right = bounds.Right - 20;

            using (Font labelFont = new Font("Segoe UI", 9F))
            using (SolidBrush labelBrush = new SolidBrush(Color.DimGray))
            {
                g.DrawString("기본 실선 (너비 1)", labelFont, labelBrush, left, y - 18);
                using (Pen pen = new Pen(Color.SteelBlue, 1f))
                {
                    g.DrawLine(pen, left, y, right, y);
                }

                y += 50;
                g.DrawString("두꺼운 실선 (너비 6)", labelFont, labelBrush, left, y - 18);
                using (Pen pen = new Pen(Color.DarkOrange, 6f))
                {
                    g.DrawLine(pen, left, y, right, y);
                }

                y += 50;
                g.DrawString("점선 DashStyle.Dash", labelFont, labelBrush, left, y - 18);
                using (Pen pen = new Pen(Color.SeaGreen, 3f))
                {
                    pen.DashStyle = DashStyle.Dash;
                    g.DrawLine(pen, left, y, right, y);
                }

                y += 50;
                g.DrawString("둥근 끝 LineCap.Round", labelFont, labelBrush, left, y - 18);
                using (Pen pen = new Pen(Color.MediumVioletRed, 10f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    g.DrawLine(pen, left + 20, y, right - 20, y);
                }

                y += 70;
                g.DrawString("꺾임 LineJoin.Miter / Round / Bevel", labelFont, labelBrush, left, y - 18);
                DrawJoinExample(g, left + 20, y + 10, LineJoin.Miter, Color.RoyalBlue);
                DrawJoinExample(g, left + 180, y + 10, LineJoin.Round, Color.Teal);
                DrawJoinExample(g, left + 340, y + 10, LineJoin.Bevel, Color.IndianRed);
            }
        }

        private static void DrawJoinExample(Graphics g, int x, int y, LineJoin join, Color color)
        {
            Point[] points = new Point[]
            {
                new Point(x, y + 50),
                new Point(x + 40, y),
                new Point(x + 80, y + 50)
            };

            using (Pen pen = new Pen(color, 10f))
            {
                pen.LineJoin = join;
                g.DrawLines(pen, points);
            }
        }
    }
}
