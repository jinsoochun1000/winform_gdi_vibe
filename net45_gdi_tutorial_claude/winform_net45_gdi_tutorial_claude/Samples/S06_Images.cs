using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
using GdiTutorial.Infrastructure;

namespace GdiTutorial.Samples
{
    /// <summary>비트맵 생성, 확대/축소/회전, InterpolationMode, 투명도(ImageAttributes)를 살펴본다.</summary>
    public sealed class S06_Images : SampleControl
    {
        private readonly Bitmap _source;
        private int _scalePercent = 250;
        private int _rotation = 20;
        private int _opacityPercent = 60;
        private InterpolationMode _interpolation = InterpolationMode.NearestNeighbor;

        public S06_Images()
        {
            _source = CreateSampleBitmap(48, 48);
        }

        public override string Title
        {
            get { return "06. 이미지 다루기"; }
        }

        public override string Description
        {
            get
            {
                return "외부 이미지 파일 대신 GDI+로 직접 만든 48x48 비트맵을 사용한다.\r\n"
                     + "- InterpolationMode: 이미지를 확대/축소할 때 픽셀을 보간하는 방식\r\n"
                     + "- Graphics 변환(Translate/Rotate)으로 이미지를 회전시켜 그린다.\r\n"
                     + "- ImageAttributes + ColorMatrix로 알파(투명도)를 조절해 그린다.";
            }
        }

        protected override void BuildOptions(FlowLayoutPanel options)
        {
            UiHelper.AddTrackBar(options, "확대 비율(%)", 50, 400, _scalePercent, v => { _scalePercent = v; Redraw(); });
            UiHelper.AddTrackBar(options, "회전 각도", 0, 360, _rotation, v => { _rotation = v; Redraw(); });
            UiHelper.AddTrackBar(options, "불투명도(%)", 0, 100, _opacityPercent, v => { _opacityPercent = v; Redraw(); });
            UiHelper.AddEnumCombo(options, "InterpolationMode", _interpolation, v => { _interpolation = v; Redraw(); });
        }

        protected override void DrawContent(Graphics g, Rectangle bounds)
        {
            g.Clear(Color.White);
            using (var font = new Font("Consolas", 9F))
            using (var textBrush = new SolidBrush(Color.DimGray))
            {
                // 1) 원본
                g.DrawString("원본 (48x48)", font, textBrush, 20, 15);
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.DrawImage(_source, new Rectangle(20, 35, 48, 48));

                // 2) 확대 + 회전 (InterpolationMode 적용)
                g.DrawString("확대/회전 + InterpolationMode = " + _interpolation, font, textBrush, 20, 105);
                int size = _source.Width * _scalePercent / 100;
                var state = g.Save();
                g.InterpolationMode = _interpolation;
                g.TranslateTransform(160, 220);
                g.RotateTransform(_rotation);
                g.DrawImage(_source, new Rectangle(-size / 2, -size / 2, size, size));
                g.Restore(state);

                // 3) 불투명도 조절
                g.DrawString("불투명도 " + _opacityPercent + "% (ImageAttributes + ColorMatrix)", font, textBrush, 20, 340);
                DrawWithOpacity(g, _source, new Rectangle(20, 360, 96, 96), _opacityPercent / 100f);
            }
        }

        private static void DrawWithOpacity(Graphics g, Bitmap image, Rectangle destRect, float alpha)
        {
            var matrix = new ColorMatrix { Matrix33 = alpha };
            using (var attributes = new ImageAttributes())
            {
                attributes.SetColorMatrix(matrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
                g.DrawImage(image, destRect, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, attributes);
            }
        }

        private static Bitmap CreateSampleBitmap(int w, int h)
        {
            var bmp = new Bitmap(w, h);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (var bg = new LinearGradientBrush(new Rectangle(0, 0, w, h), Color.DeepSkyBlue, Color.MediumPurple, 45f))
                {
                    g.FillEllipse(bg, 2, 2, w - 4, h - 4);
                }
                using (var pen = new Pen(Color.White, 2))
                {
                    g.DrawEllipse(pen, 2, 2, w - 4, h - 4);
                }
                using (var starBrush = new SolidBrush(Color.White))
                {
                    var star = new[]
                    {
                        new PointF(w / 2f, h * 0.2f), new PointF(w * 0.62f, h * 0.62f),
                        new PointF(w * 0.85f, h * 0.62f), new PointF(w * 0.66f, h * 0.8f),
                        new PointF(w * 0.75f, h * 1.0f), new PointF(w / 2f, h * 0.82f),
                        new PointF(w * 0.25f, h * 1.0f), new PointF(w * 0.34f, h * 0.8f),
                        new PointF(w * 0.15f, h * 0.62f), new PointF(w * 0.38f, h * 0.62f)
                    };
                    g.FillPolygon(starBrush, star);
                }
            }
            return bmp;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _source.Dispose();
            }
            base.Dispose(disposing);
        }

        public override string SourceCode
        {
            get
            {
                return
@"// 확대/축소 시 보간 방식
g.InterpolationMode = InterpolationMode.HighQualityBicubic;
g.TranslateTransform(cx, cy);
g.RotateTransform(angle);
g.DrawImage(image, new Rectangle(-size / 2, -size / 2, size, size));

// 알파(투명도) 조절은 ImageAttributes + ColorMatrix로 처리한다.
var matrix = new ColorMatrix { Matrix33 = alpha }; // 0.0 ~ 1.0
using (var attributes = new ImageAttributes())
{
    attributes.SetColorMatrix(matrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
    g.DrawImage(image, destRect, 0, 0, image.Width, image.Height,
                GraphicsUnit.Pixel, attributes);
}";
            }
        }
    }
}
