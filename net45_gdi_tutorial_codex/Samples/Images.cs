using System.Drawing;
using System.Drawing.Drawing2D;

namespace winform_net45_gdi_tutorial_codex
{
    public static class Images
    {
        public static void Draw(Graphics g)
        {
            // 외부 이미지 파일 없이 작은 비트맵을 생성합니다.
            using (var bitmap = new Bitmap(24, 24))
            {
                using (var imageGraphics = Graphics.FromImage(bitmap))
                using (var brush = new SolidBrush(Color.OrangeRed))
                {
                    imageGraphics.Clear(Color.AliceBlue);
                    imageGraphics.FillEllipse(brush, 3, 3, 18, 18);
                }
                GraphicsState state = g.Save();
                try
                {
                    g.PixelOffsetMode = PixelOffsetMode.Half;
                    g.InterpolationMode = InterpolationMode.NearestNeighbor;
                    g.DrawImage(bitmap, new Rectangle(70, 100, 280, 280));
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.DrawImage(bitmap, new Rectangle(440, 100, 280, 280));
                    using (var font = new Font("Segoe UI", 15))
                    using (var label = new SolidBrush(Color.DimGray))
                    {
                        g.DrawString("NearestNeighbor", font, label, 70, 410);
                        g.DrawString("HighQualityBicubic", font, label, 440, 410);
                    }
                }
                finally { g.Restore(state); }
            }
        }
    }
}
