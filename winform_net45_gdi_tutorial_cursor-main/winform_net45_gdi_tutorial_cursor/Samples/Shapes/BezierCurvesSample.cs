using System.Drawing;
using System.Drawing.Drawing2D;
using winform_net45_gdi_tutorial_cursor.Samples;

namespace winform_net45_gdi_tutorial_cursor.Samples.Shapes
{
    public class BezierCurvesSample : IGdiSample
    {
        public string Title
        {
            get { return "Bezier 곡선"; }
        }

        public string Category
        {
            get { return "도형"; }
        }

        public string Description
        {
            get { return "DrawBezier, DrawBeziers와 제어점을 함께 그려 곡선이 어떻게 생기는지 확인합니다."; }
        }

        public string SourceFileName
        {
            get { return "Shapes\\BezierCurvesSample.cs"; }
        }

        public void Draw(Graphics g, Rectangle bounds)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Point p1 = new Point(bounds.Left + 40, bounds.Top + 160);
            Point c1 = new Point(bounds.Left + 140, bounds.Top + 30);
            Point c2 = new Point(bounds.Left + 280, bounds.Top + 280);
            Point p2 = new Point(bounds.Left + 420, bounds.Top + 80);

            using (Font labelFont = new Font("Segoe UI", 9F))
            using (SolidBrush labelBrush = new SolidBrush(Color.DimGray))
            using (Pen curvePen = new Pen(Color.RoyalBlue, 3f))
            using (Pen guidePen = new Pen(Color.Silver, 1f))
            using (SolidBrush pointBrush = new SolidBrush(Color.Crimson))
            using (SolidBrush controlBrush = new SolidBrush(Color.DarkOrange))
            {
                g.DrawString("DrawBezier: 시작점, 제어점 2개, 끝점", labelFont, labelBrush, bounds.Left + 20, bounds.Top + 10);

                guidePen.DashStyle = DashStyle.Dot;
                g.DrawLine(guidePen, p1, c1);
                g.DrawLine(guidePen, c2, p2);

                g.DrawBezier(curvePen, p1, c1, c2, p2);

                DrawPoint(g, p1, pointBrush, "P1");
                DrawPoint(g, p2, pointBrush, "P2");
                DrawPoint(g, c1, controlBrush, "C1");
                DrawPoint(g, c2, controlBrush, "C2");

                Point[] chain = new Point[]
                {
                    new Point(bounds.Left + 40, bounds.Top + 340),
                    new Point(bounds.Left + 100, bounds.Top + 260),
                    new Point(bounds.Left + 180, bounds.Top + 380),
                    new Point(bounds.Left + 260, bounds.Top + 280),
                    new Point(bounds.Left + 320, bounds.Top + 250),
                    new Point(bounds.Left + 380, bounds.Top + 360),
                    new Point(bounds.Left + 460, bounds.Top + 300)
                };

                g.DrawString("DrawBeziers: 여러 구간을 이은 곡선", labelFont, labelBrush, bounds.Left + 20, bounds.Top + 230);
                using (Pen chainPen = new Pen(Color.Teal, 3f))
                {
                    g.DrawBeziers(chainPen, chain);
                }
            }
        }

        private static void DrawPoint(Graphics g, Point p, Brush brush, string label)
        {
            g.FillEllipse(brush, p.X - 5, p.Y - 5, 10, 10);
            using (Font font = new Font("Segoe UI", 8F))
            using (SolidBrush text = new SolidBrush(Color.Black))
            {
                g.DrawString(label, font, text, p.X + 8, p.Y - 10);
            }
        }
    }
}
