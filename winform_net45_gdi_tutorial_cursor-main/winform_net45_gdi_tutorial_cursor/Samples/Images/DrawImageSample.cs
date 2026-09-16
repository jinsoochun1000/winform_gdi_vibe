using System.Drawing;
using System.Drawing.Drawing2D;
using winform_net45_gdi_tutorial_cursor.Samples;

namespace winform_net45_gdi_tutorial_cursor.Samples.Images
{
    public class DrawImageSample : IGdiSample
    {
        public string Title
        {
            get { return "이미지 그리기"; }
        }

        public string Category
        {
            get { return "이미지"; }
        }

        public string Description
        {
            get { return "코드로 만든 Bitmap을 DrawImage로 원본, 확대, 잘라서 그립니다."; }
        }

        public string SourceFileName
        {
            get { return "Images\\DrawImageSample.cs"; }
        }

        public void Draw(Graphics g, Rectangle bounds)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            using (Bitmap source = CreateDemoBitmap())
            using (Font labelFont = new Font("Segoe UI", 9F))
            using (SolidBrush labelBrush = new SolidBrush(Color.DimGray))
            {
                Rectangle original = new Rectangle(bounds.Left + 20, bounds.Top + 30, source.Width, source.Height);
                g.DrawString("원본 DrawImage", labelFont, labelBrush, original.X, original.Y - 20);
                g.DrawImage(source, original);

                Rectangle scaled = new Rectangle(bounds.Left + 180, bounds.Top + 30, 180, 180);
                g.DrawString("확대 (대상 사각형)", labelFont, labelBrush, scaled.X, scaled.Y - 20);
                g.DrawImage(source, scaled);

                Rectangle dest = new Rectangle(bounds.Left + 380, bounds.Top + 30, 140, 140);
                Rectangle src = new Rectangle(20, 20, 40, 40);
                g.DrawString("일부만 잘라 그리기", labelFont, labelBrush, dest.X, dest.Y - 20);
                g.DrawImage(source, dest, src, GraphicsUnit.Pixel);

                using (Pen srcPen = new Pen(Color.OrangeRed, 2f))
                {
                    Rectangle srcOnOriginal = new Rectangle(original.X + src.X, original.Y + src.Y, src.Width, src.Height);
                    g.DrawRectangle(srcPen, srcOnOriginal);
                }
            }
        }

        private static Bitmap CreateDemoBitmap()
        {
            Bitmap bitmap = new Bitmap(120, 120);
            using (Graphics bg = Graphics.FromImage(bitmap))
            {
                bg.SmoothingMode = SmoothingMode.AntiAlias;
                bg.Clear(Color.SteelBlue);
                using (SolidBrush yellow = new SolidBrush(Color.Gold))
                using (SolidBrush white = new SolidBrush(Color.White))
                using (Pen pen = new Pen(Color.White, 3f))
                {
                    bg.FillEllipse(yellow, 18, 18, 50, 50);
                    bg.DrawRectangle(pen, 55, 55, 45, 45);
                    bg.FillPolygon(
                        white,
                        new Point[]
                        {
                            new Point(20, 100),
                            new Point(50, 70),
                            new Point(80, 100)
                        });
                }
            }

            return bitmap;
        }
    }
}
