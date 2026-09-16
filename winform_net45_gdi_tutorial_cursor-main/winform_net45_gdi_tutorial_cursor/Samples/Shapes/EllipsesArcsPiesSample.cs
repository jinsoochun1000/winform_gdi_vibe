using System.Drawing;
using System.Drawing.Drawing2D;
using winform_net45_gdi_tutorial_cursor.Samples;

namespace winform_net45_gdi_tutorial_cursor.Samples.Shapes
{
    public class EllipsesArcsPiesSample : IGdiSample
    {
        public string Title
        {
            get { return "원, 호, 파이"; }
        }

        public string Category
        {
            get { return "도형"; }
        }

        public string Description
        {
            get { return "DrawEllipse / FillEllipse, DrawArc, DrawPie / FillPie를 한 화면에 비교합니다."; }
        }

        public string SourceFileName
        {
            get { return "Shapes\\EllipsesArcsPiesSample.cs"; }
        }

        public void Draw(Graphics g, Rectangle bounds)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (Font labelFont = new Font("Segoe UI", 9F))
            using (SolidBrush labelBrush = new SolidBrush(Color.DimGray))
            {
                Rectangle ellipseBox = new Rectangle(bounds.Left + 20, bounds.Top + 30, 180, 130);
                g.DrawString("원 / 타원 (Ellipse)", labelFont, labelBrush, ellipseBox.X, ellipseBox.Y - 20);
                using (SolidBrush fill = new SolidBrush(Color.FromArgb(90, Color.MediumSeaGreen)))
                using (Pen pen = new Pen(Color.MediumSeaGreen, 2f))
                {
                    g.FillEllipse(fill, ellipseBox);
                    g.DrawEllipse(pen, ellipseBox);
                }

                Rectangle arcBox = new Rectangle(bounds.Left + 230, bounds.Top + 30, 180, 130);
                g.DrawString("호 (DrawArc, 45~270도)", labelFont, labelBrush, arcBox.X, arcBox.Y - 20);
                using (Pen pen = new Pen(Color.RoyalBlue, 5f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    g.DrawArc(pen, arcBox, 45f, 225f);
                }

                Rectangle pieBox = new Rectangle(bounds.Left + 20, bounds.Top + 200, 180, 160);
                g.DrawString("파이 (FillPie + DrawPie)", labelFont, labelBrush, pieBox.X, pieBox.Y - 20);
                using (SolidBrush fill = new SolidBrush(Color.FromArgb(140, Color.Coral)))
                using (Pen pen = new Pen(Color.Chocolate, 2f))
                {
                    g.FillPie(fill, pieBox, 300f, 120f);
                    g.DrawPie(pen, pieBox, 300f, 120f);
                }

                Rectangle pieBox2 = new Rectangle(bounds.Left + 230, bounds.Top + 200, 180, 160);
                g.DrawString("여러 조각의 파이", labelFont, labelBrush, pieBox2.X, pieBox2.Y - 20);
                DrawPieSlice(g, pieBox2, 0f, 80f, Color.SteelBlue);
                DrawPieSlice(g, pieBox2, 80f, 130f, Color.Goldenrod);
                DrawPieSlice(g, pieBox2, 210f, 150f, Color.IndianRed);
            }
        }

        private static void DrawPieSlice(Graphics g, Rectangle box, float start, float sweep, Color color)
        {
            using (SolidBrush fill = new SolidBrush(Color.FromArgb(160, color)))
            using (Pen pen = new Pen(color, 1.5f))
            {
                g.FillPie(fill, box, start, sweep);
                g.DrawPie(pen, box, start, sweep);
            }
        }
    }
}
