using System.Drawing;
using System.Drawing.Drawing2D;
using winform_net45_gdi_tutorial_cursor.Samples;

namespace winform_net45_gdi_tutorial_cursor.Samples.Brushes
{
    public class PathGradientBrushSample : IGdiSample
    {
        public string Title
        {
            get { return "경로 그라데이션"; }
        }

        public string Category
        {
            get { return "브러시"; }
        }

        public string Description
        {
            get { return "PathGradientBrush로 중심색과 테두리색을 섞어 원·다각형을 칠합니다."; }
        }

        public string SourceFileName
        {
            get { return "Brushes\\PathGradientBrushSample.cs"; }
        }

        public void Draw(Graphics g, Rectangle bounds)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (Font labelFont = new Font("Segoe UI", 9F))
            using (SolidBrush labelBrush = new SolidBrush(Color.DimGray))
            using (GraphicsPath circle = new GraphicsPath())
            {
                Rectangle circleBox = new Rectangle(bounds.Left + 30, bounds.Top + 30, 200, 200);
                g.DrawString("원형 경로 + CenterColor", labelFont, labelBrush, circleBox.X, circleBox.Y - 20);
                circle.AddEllipse(circleBox);

                using (PathGradientBrush brush = new PathGradientBrush(circle))
                {
                    brush.CenterColor = Color.White;
                    brush.SurroundColors = new Color[] { Color.RoyalBlue };
                    g.FillPath(brush, circle);
                }
            }

            using (Font labelFont = new Font("Segoe UI", 9F))
            using (SolidBrush labelBrush = new SolidBrush(Color.DimGray))
            using (GraphicsPath poly = new GraphicsPath())
            {
                Point[] points = new Point[]
                {
                    new Point(bounds.Left + 320, bounds.Top + 40),
                    new Point(bounds.Left + 480, bounds.Top + 90),
                    new Point(bounds.Left + 450, bounds.Top + 230),
                    new Point(bounds.Left + 300, bounds.Top + 210),
                    new Point(bounds.Left + 270, bounds.Top + 100)
                };

                g.DrawString("다각형 SurroundColors", labelFont, labelBrush, bounds.Left + 270, bounds.Top + 10);
                poly.AddPolygon(points);

                using (PathGradientBrush brush = new PathGradientBrush(poly))
                {
                    brush.CenterColor = Color.LightYellow;
                    brush.SurroundColors = new Color[]
                    {
                        Color.Red,
                        Color.Orange,
                        Color.Green,
                        Color.DodgerBlue,
                        Color.MediumOrchid
                    };
                    g.FillPath(brush, poly);
                }
            }
        }
    }
}
