using System.Drawing;
using System.Drawing.Drawing2D;
using winform_net45_gdi_tutorial_cursor.Samples;

namespace winform_net45_gdi_tutorial_cursor.Samples.Shapes
{
    public class RectanglesSample : IGdiSample
    {
        public string Title
        {
            get { return "사각형"; }
        }

        public string Category
        {
            get { return "도형"; }
        }

        public string Description
        {
            get { return "DrawRectangle, FillRectangle, DrawRectangles로 테두리와 채우기를 그립니다."; }
        }

        public string SourceFileName
        {
            get { return "Shapes\\RectanglesSample.cs"; }
        }

        public void Draw(Graphics g, Rectangle bounds)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (Font labelFont = new Font("Segoe UI", 9F))
            using (SolidBrush labelBrush = new SolidBrush(Color.DimGray))
            using (Pen borderPen = new Pen(Color.SteelBlue, 2f))
            using (SolidBrush fillBrush = new SolidBrush(Color.FromArgb(80, Color.SteelBlue)))
            {
                Rectangle outline = new Rectangle(bounds.Left + 20, bounds.Top + 30, 180, 110);
                g.DrawString("DrawRectangle (테두리만)", labelFont, labelBrush, outline.X, outline.Y - 20);
                g.DrawRectangle(borderPen, outline);

                Rectangle filled = new Rectangle(bounds.Left + 230, bounds.Top + 30, 180, 110);
                g.DrawString("FillRectangle (채우기)", labelFont, labelBrush, filled.X, filled.Y - 20);
                g.FillRectangle(fillBrush, filled);
                g.DrawRectangle(borderPen, filled);

                g.DrawString("DrawRectangles (여러 개)", labelFont, labelBrush, bounds.Left + 20, bounds.Top + 180);
                Rectangle[] many = new Rectangle[]
                {
                    new Rectangle(bounds.Left + 20, bounds.Top + 200, 90, 70),
                    new Rectangle(bounds.Left + 130, bounds.Top + 220, 90, 70),
                    new Rectangle(bounds.Left + 240, bounds.Top + 200, 90, 70),
                    new Rectangle(bounds.Left + 350, bounds.Top + 220, 90, 70)
                };

                using (SolidBrush multiFill = new SolidBrush(Color.FromArgb(70, Color.DarkOrange)))
                {
                    g.FillRectangles(multiFill, many);
                }

                using (Pen multiPen = new Pen(Color.DarkOrange, 2f))
                {
                    g.DrawRectangles(multiPen, many);
                }
            }
        }
    }
}
