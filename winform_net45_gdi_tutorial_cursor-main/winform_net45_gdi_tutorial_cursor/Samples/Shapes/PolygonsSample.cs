using System.Drawing;
using System.Drawing.Drawing2D;
using winform_net45_gdi_tutorial_cursor.Samples;

namespace winform_net45_gdi_tutorial_cursor.Samples.Shapes
{
    public class PolygonsSample : IGdiSample
    {
        public string Title
        {
            get { return "다각형"; }
        }

        public string Category
        {
            get { return "도형"; }
        }

        public string Description
        {
            get { return "DrawPolygon / FillPolygon과 FillMode(Alternate, Winding) 차이를 보여 줍니다."; }
        }

        public string SourceFileName
        {
            get { return "Shapes\\PolygonsSample.cs"; }
        }

        public void Draw(Graphics g, Rectangle bounds)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Point[] triangle = new Point[]
            {
                new Point(bounds.Left + 110, bounds.Top + 30),
                new Point(bounds.Left + 30, bounds.Top + 160),
                new Point(bounds.Left + 190, bounds.Top + 160)
            };

            Point[] star = CreateStar(bounds.Left + 340, bounds.Top + 110, 90, 38);

            using (Font labelFont = new Font("Segoe UI", 9F))
            using (SolidBrush labelBrush = new SolidBrush(Color.DimGray))
            {
                g.DrawString("삼각형 FillPolygon", labelFont, labelBrush, bounds.Left + 20, bounds.Top + 10);
                using (SolidBrush fill = new SolidBrush(Color.FromArgb(140, Color.MediumPurple)))
                using (Pen pen = new Pen(Color.Indigo, 2f))
                {
                    g.FillPolygon(fill, triangle);
                    g.DrawPolygon(pen, triangle);
                }

                g.DrawString("별 (FillMode.Winding)", labelFont, labelBrush, bounds.Left + 240, bounds.Top + 10);
                using (SolidBrush fill = new SolidBrush(Color.FromArgb(180, Color.Gold)))
                using (Pen pen = new Pen(Color.DarkGoldenrod, 2f))
                {
                    g.FillPolygon(fill, star, FillMode.Winding);
                    g.DrawPolygon(pen, star);
                }

                Point[] crossed = new Point[]
                {
                    new Point(bounds.Left + 40, bounds.Top + 210),
                    new Point(bounds.Left + 200, bounds.Top + 210),
                    new Point(bounds.Left + 40, bounds.Top + 330),
                    new Point(bounds.Left + 200, bounds.Top + 330)
                };

                g.DrawString("교차 사각형 FillMode.Alternate", labelFont, labelBrush, bounds.Left + 20, bounds.Top + 186);
                using (SolidBrush fill = new SolidBrush(Color.FromArgb(150, Color.Tomato)))
                using (Pen pen = new Pen(Color.Firebrick, 2f))
                {
                    g.FillPolygon(fill, crossed, FillMode.Alternate);
                    g.DrawPolygon(pen, crossed);
                }
            }
        }

        private static Point[] CreateStar(int cx, int cy, int outer, int inner)
        {
            Point[] points = new Point[10];
            double angle = -System.Math.PI / 2.0;
            double step = System.Math.PI / 5.0;
            for (int i = 0; i < 10; i++)
            {
                int radius = (i % 2 == 0) ? outer : inner;
                points[i] = new Point(
                    cx + (int)(System.Math.Cos(angle) * radius),
                    cy + (int)(System.Math.Sin(angle) * radius));
                angle += step;
            }

            return points;
        }
    }
}
