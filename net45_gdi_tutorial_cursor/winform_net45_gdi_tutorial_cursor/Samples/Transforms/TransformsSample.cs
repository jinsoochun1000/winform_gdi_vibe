using System.Drawing;
using System.Drawing.Drawing2D;
using winform_net45_gdi_tutorial_cursor.Samples;

namespace winform_net45_gdi_tutorial_cursor.Samples.Transforms
{
    public class TransformsSample : IGdiSample
    {
        public string Title
        {
            get { return "좌표 변환"; }
        }

        public string Category
        {
            get { return "변환"; }
        }

        public string Description
        {
            get { return "TranslateTransform, RotateTransform, ScaleTransform으로 같은 도형을 여러 번 그립니다."; }
        }

        public string SourceFileName
        {
            get { return "Transforms\\TransformsSample.cs"; }
        }

        public void Draw(Graphics g, Rectangle bounds)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (Font labelFont = new Font("Segoe UI", 9F))
            using (SolidBrush labelBrush = new SolidBrush(Color.DimGray))
            {
                g.DrawString("Translate: 사각형을 오른쪽으로 이동", labelFont, labelBrush, bounds.Left + 10, bounds.Top + 8);
                DrawTranslatedSquares(g, bounds.Left + 30, bounds.Top + 40);

                g.DrawString("Rotate: 원점을 중심으로 회전", labelFont, labelBrush, bounds.Left + 10, bounds.Top + 150);
                DrawRotatedRect(g, bounds.Left + 160, bounds.Top + 250);

                g.DrawString("Scale: 점점 크게", labelFont, labelBrush, bounds.Left + 320, bounds.Top + 150);
                DrawScaledEllipses(g, bounds.Left + 400, bounds.Top + 260);
            }
        }

        private static void DrawTranslatedSquares(Graphics g, int x, int y)
        {
            GraphicsState state = g.Save();
            g.TranslateTransform(x, y);
            for (int i = 0; i < 5; i++)
            {
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(70, 70, 130, 230)))
                using (Pen pen = new Pen(Color.RoyalBlue, 1.5f))
                {
                    g.FillRectangle(brush, 0, 0, 50, 50);
                    g.DrawRectangle(pen, 0, 0, 50, 50);
                }

                g.TranslateTransform(60, 0);
            }

            g.Restore(state);
        }

        private static void DrawRotatedRect(Graphics g, int cx, int cy)
        {
            GraphicsState state = g.Save();
            g.TranslateTransform(cx, cy);
            for (int i = 0; i < 8; i++)
            {
                using (Pen pen = new Pen(Color.FromArgb(200, Color.Crimson), 2f))
                {
                    g.DrawRectangle(pen, 0, -12, 90, 24);
                }

                g.RotateTransform(22.5f);
            }

            g.Restore(state);
        }

        private static void DrawScaledEllipses(Graphics g, int cx, int cy)
        {
            GraphicsState state = g.Save();
            g.TranslateTransform(cx, cy);
            for (int i = 1; i <= 4; i++)
            {
                GraphicsState inner = g.Save();
                g.ScaleTransform(i * 0.45f, i * 0.45f);
                using (Pen pen = new Pen(Color.FromArgb(180, Color.Teal), 2f))
                {
                    g.DrawEllipse(pen, -40, -25, 80, 50);
                }

                g.Restore(inner);
            }

            g.Restore(state);
        }
    }
}
