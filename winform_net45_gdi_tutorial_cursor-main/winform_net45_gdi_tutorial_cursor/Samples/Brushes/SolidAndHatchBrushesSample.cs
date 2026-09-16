using System.Drawing;
using System.Drawing.Drawing2D;
using winform_net45_gdi_tutorial_cursor.Samples;

namespace winform_net45_gdi_tutorial_cursor.Samples.Brushes
{
    public class SolidAndHatchBrushesSample : IGdiSample
    {
        public string Title
        {
            get { return "단색 / 해치 브러시"; }
        }

        public string Category
        {
            get { return "브러시"; }
        }

        public string Description
        {
            get { return "SolidBrush와 HatchBrush(전경색, 배경색, 패턴)로 영역을 채웁니다."; }
        }

        public string SourceFileName
        {
            get { return "Brushes\\SolidAndHatchBrushesSample.cs"; }
        }

        public void Draw(Graphics g, Rectangle bounds)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (Font labelFont = new Font("Segoe UI", 9F))
            using (SolidBrush labelBrush = new SolidBrush(Color.DimGray))
            {
                Rectangle solidBox = new Rectangle(bounds.Left + 20, bounds.Top + 30, 160, 100);
                g.DrawString("SolidBrush", labelFont, labelBrush, solidBox.X, solidBox.Y - 20);
                using (SolidBrush solid = new SolidBrush(Color.CornflowerBlue))
                {
                    g.FillRectangle(solid, solidBox);
                }

                HatchStyle[] styles = new HatchStyle[]
                {
                    HatchStyle.DiagonalCross,
                    HatchStyle.ForwardDiagonal,
                    HatchStyle.Percent50,
                    HatchStyle.Horizontal,
                    HatchStyle.Vertical,
                    HatchStyle.Sphere
                };

                string[] names = new string[]
                {
                    "DiagonalCross",
                    "ForwardDiagonal",
                    "Percent50",
                    "Horizontal",
                    "Vertical",
                    "Sphere"
                };

                int x = bounds.Left + 20;
                int y = bounds.Top + 170;
                g.DrawString("HatchBrush 패턴 모음", labelFont, labelBrush, x, y - 22);

                for (int i = 0; i < styles.Length; i++)
                {
                    Rectangle box = new Rectangle(x + (i % 3) * 170, y + (i / 3) * 110, 150, 80);
                    using (HatchBrush hatch = new HatchBrush(styles[i], Color.DarkSlateBlue, Color.Honeydew))
                    {
                        g.FillRectangle(hatch, box);
                    }

                    g.DrawString(names[i], labelFont, labelBrush, box.X, box.Bottom + 2);
                }
            }
        }
    }
}
