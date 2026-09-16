using System.Drawing;
using System.Drawing.Drawing2D;
using winform_net45_gdi_tutorial_cursor.Samples;

namespace winform_net45_gdi_tutorial_cursor.Samples.Brushes
{
    public class LinearGradientBrushSample : IGdiSample
    {
        public string Title
        {
            get { return "선형 그라데이션"; }
        }

        public string Category
        {
            get { return "브러시"; }
        }

        public string Description
        {
            get { return "LinearGradientBrush로 방향과 여러 색 블렌드를 적용합니다."; }
        }

        public string SourceFileName
        {
            get { return "Brushes\\LinearGradientBrushSample.cs"; }
        }

        public void Draw(Graphics g, Rectangle bounds)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (Font labelFont = new Font("Segoe UI", 9F))
            using (SolidBrush labelBrush = new SolidBrush(Color.DimGray))
            {
                Rectangle horizontal = new Rectangle(bounds.Left + 20, bounds.Top + 30, 260, 80);
                g.DrawString("가로 2색 그라데이션", labelFont, labelBrush, horizontal.X, horizontal.Y - 20);
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    horizontal, Color.DeepSkyBlue, Color.MediumOrchid, LinearGradientMode.Horizontal))
                {
                    g.FillRectangle(brush, horizontal);
                }

                Rectangle vertical = new Rectangle(bounds.Left + 300, bounds.Top + 30, 80, 200);
                g.DrawString("세로", labelFont, labelBrush, vertical.X, vertical.Y - 20);
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    vertical, Color.Gold, Color.Crimson, LinearGradientMode.Vertical))
                {
                    g.FillRectangle(brush, vertical);
                }

                Rectangle diagonal = new Rectangle(bounds.Left + 20, bounds.Top + 140, 260, 90);
                g.DrawString("대각선 ForwardDiagonal", labelFont, labelBrush, diagonal.X, diagonal.Bottom + 4);
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    diagonal, Color.MediumSeaGreen, Color.White, LinearGradientMode.ForwardDiagonal))
                {
                    g.FillRectangle(brush, diagonal);
                }

                Rectangle blendBox = new Rectangle(bounds.Left + 20, bounds.Top + 260, 360, 90);
                g.DrawString("ColorBlend: 여러 색을 위치 비율로 배치", labelFont, labelBrush, blendBox.X, blendBox.Y - 20);
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    blendBox, Color.Red, Color.Blue, LinearGradientMode.Horizontal))
                {
                    ColorBlend blend = new ColorBlend();
                    blend.Colors = new Color[]
                    {
                        Color.Red,
                        Color.Yellow,
                        Color.LimeGreen,
                        Color.DeepSkyBlue,
                        Color.MediumOrchid
                    };
                    blend.Positions = new float[] { 0f, 0.25f, 0.5f, 0.75f, 1f };
                    brush.InterpolationColors = blend;
                    g.FillRectangle(brush, blendBox);
                }
            }
        }
    }
}
