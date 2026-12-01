using System.Drawing;
using System.Drawing.Text;
using winform_net45_gdi_tutorial_cursor.Samples;

namespace winform_net45_gdi_tutorial_cursor.Samples.Text
{
    public class StringFormatAndMeasureSample : IGdiSample
    {
        public string Title
        {
            get { return "정렬과 MeasureString"; }
        }

        public string Category
        {
            get { return "텍스트"; }
        }

        public string Description
        {
            get { return "StringFormat으로 정렬하고, MeasureString으로 텍스트 크기를 잽니다."; }
        }

        public string SourceFileName
        {
            get { return "Text\\StringFormatAndMeasureSample.cs"; }
        }

        public void Draw(Graphics g, Rectangle bounds)
        {
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Rectangle leftBox = new Rectangle(bounds.Left + 20, bounds.Top + 24, 200, 80);
            Rectangle centerBox = new Rectangle(bounds.Left + 240, bounds.Top + 24, 200, 80);
            Rectangle rightBox = new Rectangle(bounds.Left + 20, bounds.Top + 130, 420, 80);

            DrawAligned(g, leftBox, "왼쪽 정렬", StringAlignment.Near, StringAlignment.Center, Color.SteelBlue);
            DrawAligned(g, centerBox, "가운데 정렬", StringAlignment.Center, StringAlignment.Center, Color.SeaGreen);
            DrawAligned(g, rightBox, "오른쪽 + 세로 가운데", StringAlignment.Far, StringAlignment.Center, Color.IndianRed);

            using (Font measureFont = new Font("Segoe UI", 16F, FontStyle.Bold))
            using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(30, 30, 30)))
            using (Pen measurePen = new Pen(Color.OrangeRed, 1f))
            {
                string sample = "MeasureString 크기";
                SizeF size = g.MeasureString(sample, measureFont);
                PointF location = new PointF(bounds.Left + 20, bounds.Top + 250);
                g.DrawString(sample, measureFont, textBrush, location);
                g.DrawRectangle(measurePen, location.X, location.Y, size.Width, size.Height);

                using (Font infoFont = new Font("Segoe UI", 9F))
                using (SolidBrush infoBrush = new SolidBrush(Color.DimGray))
                {
                    string info = string.Format("측정 크기: {0:0.0} x {1:0.0}", size.Width, size.Height);
                    g.DrawString(info, infoFont, infoBrush, location.X, location.Y + size.Height + 8);
                }
            }
        }

        private static void DrawAligned(
            Graphics g,
            Rectangle box,
            string text,
            StringAlignment hAlign,
            StringAlignment vAlign,
            Color color)
        {
            using (Pen pen = new Pen(Color.Silver))
            using (SolidBrush fill = new SolidBrush(Color.FromArgb(20, color)))
            using (Font font = new Font("Segoe UI", 11F))
            using (SolidBrush brush = new SolidBrush(color))
            using (StringFormat format = new StringFormat())
            {
                format.Alignment = hAlign;
                format.LineAlignment = vAlign;
                g.FillRectangle(fill, box);
                g.DrawRectangle(pen, box);
                g.DrawString(text, font, brush, box, format);
            }
        }
    }
}
