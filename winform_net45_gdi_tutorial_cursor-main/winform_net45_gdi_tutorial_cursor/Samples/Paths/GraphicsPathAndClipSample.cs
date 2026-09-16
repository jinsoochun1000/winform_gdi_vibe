using System.Drawing;
using System.Drawing.Drawing2D;
using winform_net45_gdi_tutorial_cursor.Samples;

namespace winform_net45_gdi_tutorial_cursor.Samples.Paths
{
    public class GraphicsPathAndClipSample : IGdiSample
    {
        public string Title
        {
            get { return "경로와 클리핑"; }
        }

        public string Category
        {
            get { return "경로"; }
        }

        public string Description
        {
            get { return "GraphicsPath를 만들고 SetClip으로 그리기 영역을 제한합니다."; }
        }

        public string SourceFileName
        {
            get { return "Paths\\GraphicsPathAndClipSample.cs"; }
        }

        public void Draw(Graphics g, Rectangle bounds)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (Font labelFont = new Font("Segoe UI", 9F))
            using (SolidBrush labelBrush = new SolidBrush(Color.DimGray))
            using (GraphicsPath path = new GraphicsPath())
            {
                g.DrawString("GraphicsPath: 원 + 사각형 + 선", labelFont, labelBrush, bounds.Left + 16, bounds.Top + 8);

                path.AddEllipse(bounds.Left + 20, bounds.Top + 36, 140, 140);
                path.AddRectangle(new Rectangle(bounds.Left + 90, bounds.Top + 90, 130, 90));
                path.AddBezier(
                    new Point(bounds.Left + 20, bounds.Top + 200),
                    new Point(bounds.Left + 80, bounds.Top + 240),
                    new Point(bounds.Left + 160, bounds.Top + 160),
                    new Point(bounds.Left + 220, bounds.Top + 220));

                using (Pen pathPen = new Pen(Color.RoyalBlue, 3f))
                {
                    g.DrawPath(pathPen, path);
                }
            }

            using (Font labelFont = new Font("Segoe UI", 9F))
            using (SolidBrush labelBrush = new SolidBrush(Color.DimGray))
            using (GraphicsPath clip = new GraphicsPath())
            {
                Rectangle clipBox = new Rectangle(bounds.Left + 300, bounds.Top + 40, 200, 200);
                g.DrawString("SetClip: 타원 안에만 줄무늬", labelFont, labelBrush, clipBox.X, clipBox.Y - 24);
                clip.AddEllipse(clipBox);

                GraphicsState state = g.Save();
                g.SetClip(clip);

                for (int i = 0; i < 16; i++)
                {
                    using (SolidBrush stripe = new SolidBrush(i % 2 == 0 ? Color.MediumOrchid : Color.Gold))
                    {
                        g.FillRectangle(stripe, clipBox.X, clipBox.Y + i * 14, clipBox.Width, 14);
                    }
                }

                g.Restore(state);

                using (Pen outline = new Pen(Color.DimGray, 2f))
                {
                    g.DrawEllipse(outline, clipBox);
                }
            }
        }
    }
}
