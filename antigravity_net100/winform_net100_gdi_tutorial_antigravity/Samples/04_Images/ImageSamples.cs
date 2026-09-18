using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using winform_net100_gdi_tutorial_antigravity.Common;

namespace winform_net100_gdi_tutorial_antigravity.Samples._04_Images;

/// <summary>
/// 1. 이미지 그리기, 크기 조정, 자르기, 왜곡 (DrawImage & Transforms)
/// </summary>
public class ImageDrawAndTransformSample : SampleBase, IDisposable
{
    private readonly Bitmap _sourceBitmap;

    public ImageDrawAndTransformSample()
    {
        // 샘플용 화려한 벡터 비트맵을 인메모리로 생성
        _sourceBitmap = CreateTestBitmap(120, 120);
    }

    public override string Category => "04. 이미지 및 색상 변환 (Images & ColorMatrix)";
    public override string Title => "이미지 렌더링, 크롭 및 왜곡 (DrawImage Transforms)";

    public override string Description =>
        "비트맵 이미지를 화면에 렌더링할 때 크기 조정(Scaling), 특정 영역 잘라내기(Crop/Source Rect), " +
        "회전 및 반전(RotateFlip), 평행사변형 3점 왜곡을 적용하는 방법을 학습합니다.\n\n" +
        "주요 학습 내용:\n" +
        "• g.DrawImage(image, destRect, srcRect, GraphicsUnit.Pixel): 특정 영역만 잘라내어 그리기\n" +
        "• image.RotateFlip(RotateFlipType): 이미지 자체 회전 및 좌우/상하 대칭\n" +
        "• g.DrawImage(image, Point[] destPoints): 좌상단, 우상단, 좌하단의 3점을 지정하여 평행사변형 형태로 기울여 그리기";

    public override string SourceCode =>
@"// 1. 영역 잘라내기 (Crop & Draw)
Rectangle destRect = new Rectangle(x, y, 100, 100);
Rectangle srcRect = new Rectangle(20, 20, 80, 80); // 소스 이미지의 중앙 부분만 발췌
g.DrawImage(bitmap, destRect, srcRect, GraphicsUnit.Pixel);

// 2. 이미지 회전 및 대칭 반전 (RotateFlip)
using (Bitmap clone = (Bitmap)bitmap.Clone())
{
    clone.RotateFlip(RotateFlipType.Rotate90FlipX);
    g.DrawImage(clone, x, y);
}

// 3. 평행사변형 3점 왜곡 (Parallelogram Skew)
// destPoints[0]: 좌상단, destPoints[1]: 우상단, destPoints[2]: 좌하단
Point[] destPoints = {
    new Point(x + 30, y),
    new Point(x + 150, y + 20),
    new Point(x, y + 100)
};
g.DrawImage(bitmap, destPoints);";

    public override void Render(Graphics g, Rectangle bounds)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;

        using Font titleFont = new Font("Segoe UI", 11, FontStyle.Bold);
        using Font labelFont = new Font("Segoe UI", 9, FontStyle.Regular);
        using Brush textBrush = new SolidBrush(Color.FromArgb(40, 40, 40));

        int x = bounds.Left + 40;
        int y = bounds.Top + 30;

        g.DrawString("1. 원본 vs 축소/확대 vs 크롭(Crop)", titleFont, textBrush, x, y);
        y += 35;

        // 원본
        g.DrawImage(_sourceBitmap, x, y, 100, 100);
        g.DrawRectangle(Pens.SlateGray, x, y, 100, 100);
        g.DrawString("원본 (100x100)", labelFont, textBrush, x, y + 105);

        // 중앙 영역만 크롭해서 확대
        int cropX = x + 140;
        Rectangle destCrop = new Rectangle(cropX, y, 100, 100);
        Rectangle srcCrop = new Rectangle(30, 30, 60, 60);
        g.DrawImage(_sourceBitmap, destCrop, srcCrop, GraphicsUnit.Pixel);
        g.DrawRectangle(Pens.SlateGray, destCrop);
        g.DrawString("중앙 크롭 확대", labelFont, textBrush, cropX, y + 105);

        // Section 2: 회전 및 대칭 반전
        int flipX = cropX + 140;
        using (Bitmap flipped = (Bitmap)_sourceBitmap.Clone())
        {
            flipped.RotateFlip(RotateFlipType.RotateNoneFlipX);
            g.DrawImage(flipped, flipX, y, 100, 100);
            g.DrawRectangle(Pens.SlateGray, flipX, y, 100, 100);
            g.DrawString("좌우 반전 (FlipX)", labelFont, textBrush, flipX, y + 105);
        }

        // Section 3: 평행사변형 왜곡 투영
        y += 150;
        g.DrawString("2. 평행사변형 왜곡 렌더링 (3-Point Parallelogram Projection)", titleFont, textBrush, x, y);
        y += 35;

        Point[] skewPoints =
        [
            new Point(x + 50, y + 10),   // 좌상단
            new Point(x + 220, y),       // 우상단
            new Point(x, y + 90)        // 좌하단 (우하단은 자동 산출)
        ];

        g.DrawImage(_sourceBitmap, skewPoints);
        using Pen polyPen = new Pen(Color.FromArgb(231, 76, 60), 1.5f) { DashStyle = DashStyle.Dash };
        g.DrawPolygon(polyPen,
        [
            skewPoints[0],
            skewPoints[1],
            new Point(skewPoints[1].X - (skewPoints[0].X - skewPoints[2].X), skewPoints[1].Y + (skewPoints[2].Y - skewPoints[0].Y)),
            skewPoints[2]
        ]);

        g.DrawString("Point[3] (좌상단, 우상단, 좌하단)을 지정하여 입체감 있는 투영을 구현합니다.", labelFont, textBrush, x + 250, y + 40);
    }

    private static Bitmap CreateTestBitmap(int width, int height)
    {
        Bitmap bmp = new Bitmap(width, height);
        using Graphics g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // 배경 그라데이션
        using (LinearGradientBrush bg = new LinearGradientBrush(
            new Rectangle(0, 0, width, height), Color.SkyBlue, Color.Navy, LinearGradientMode.Vertical))
        {
            g.FillRectangle(bg, 0, 0, width, height);
        }

        // 태양
        using (Brush sun = new SolidBrush(Color.Gold))
        {
            g.FillEllipse(sun, width - 40, 10, 30, 30);
        }

        // 산 모양 다각형
        using (Brush mountain = new SolidBrush(Color.FromArgb(46, 204, 113)))
        {
            Point[] pts = [new Point(0, height), new Point(width / 2, height / 3), new Point(width, height)];
            g.FillPolygon(mountain, pts);
        }

        // 텍스트 라벨
        using Font f = new Font("Segoe UI", 9, FontStyle.Bold);
        g.DrawString("GDI+ IMG", f, Brushes.White, 8, height - 25);

        return bmp;
    }

    public void Dispose()
    {
        _sourceBitmap.Dispose();
        GC.SuppressFinalize(this);
    }
}

/// <summary>
/// 2. ColorMatrix를 활용한 이미지 색상 변환 (Grayscale, Invert, Alpha, Sepia)
/// </summary>
public class ColorMatrixEffectsSample : SampleBase, IDisposable
{
    private readonly Bitmap _sourceBitmap;

    public ColorMatrixEffectsSample()
    {
        _sourceBitmap = CreateVividColorBitmap(110, 110);
    }

    public override string Category => "04. 이미지 및 색상 변환 (Images & ColorMatrix)";
    public override string Title => "ColorMatrix 색상 필터 (Grayscale, Invert, Alpha)";

    public override string Description =>
        "ColorMatrix와 ImageAttributes를 사용하여 비트맵 픽셀을 직접 수정하지 않고 GPU 가속처럼 빠르게 실시간 색상 변환을 수행합니다.\n\n" +
        "주요 학습 내용:\n" +
        "• ColorMatrix: 5x5 행렬을 통한 RGBA 및 오프셋 변환\n" +
        "• Grayscale: 인간 시각 밝기 가중치(0.299 R, 0.587 G, 0.114 B) 적용\n" +
        "• Invert: 색상 반전 필터\n" +
        "• Opacity (Alpha Blending): 이미지 전체 투명도 조절\n" +
        "• Sepia Tone: 빈티지 갈색조 필터";

    public override string SourceCode =>
@"// 1. Grayscale 흑백 변환 ColorMatrix
ColorMatrix grayMatrix = new ColorMatrix(new float[][]
{
    new float[] { 0.299f, 0.299f, 0.299f, 0, 0 },
    new float[] { 0.587f, 0.587f, 0.587f, 0, 0 },
    new float[] { 0.114f, 0.114f, 0.114f, 0, 0 },
    new float[] { 0,      0,      0,      1, 0 },
    new float[] { 0,      0,      0,      0, 1 }
});

// 2. ImageAttributes에 행렬 설정 후 렌더링
using (ImageAttributes attr = new ImageAttributes())
{
    attr.SetColorMatrix(grayMatrix);
    g.DrawImage(bmp, destRect, 0, 0, bmp.Width, bmp.Height, GraphicsUnit.Pixel, attr);
}

// 3. 투명도 50% 반투명 ColorMatrix
ColorMatrix alphaMatrix = new ColorMatrix(new float[][]
{
    new float[] { 1, 0, 0, 0,    0 },
    new float[] { 0, 1, 0, 0,    0 },
    new float[] { 0, 0, 1, 0,    0 },
    new float[] { 0, 0, 0, 0.5f, 0 }, // Alpha 0.5
    new float[] { 0, 0, 0, 0,    1 }
});";

    public override void Render(Graphics g, Rectangle bounds)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using Font titleFont = new Font("Segoe UI", 11, FontStyle.Bold);
        using Font labelFont = new Font("Segoe UI", 9, FontStyle.Regular);
        using Brush textBrush = new SolidBrush(Color.FromArgb(40, 40, 40));

        int x = bounds.Left + 40;
        int y = bounds.Top + 30;

        g.DrawString("ColorMatrix와 ImageAttributes를 적용한 실시간 필터 효과", titleFont, textBrush, x, y);
        y += 40;

        // 필터 정의
        (string name, ColorMatrix matrix)[] filters =
        [
            ("1. 원본 (Original)", new ColorMatrix()),
            ("2. 흑백 (Grayscale)", new ColorMatrix([
                [0.299f, 0.299f, 0.299f, 0, 0],
                [0.587f, 0.587f, 0.587f, 0, 0],
                [0.114f, 0.114f, 0.114f, 0, 0],
                [0, 0, 0, 1, 0],
                [0, 0, 0, 0, 1]
            ])),
            ("3. 색상 반전 (Invert)", new ColorMatrix([
                [-1, 0, 0, 0, 0],
                [0, -1, 0, 0, 0],
                [0, 0, -1, 0, 0],
                [0, 0, 0, 1, 0],
                [1, 1, 1, 0, 1]
            ])),
            ("4. 투명도 40% (Opacity)", new ColorMatrix([
                [1, 0, 0, 0, 0],
                [0, 1, 0, 0, 0],
                [0, 0, 1, 0, 0],
                [0, 0, 0, 0.4f, 0],
                [0, 0, 0, 0, 1]
            ])),
            ("5. 세피아 (Sepia)", new ColorMatrix([
                [0.393f, 0.349f, 0.272f, 0, 0],
                [0.769f, 0.686f, 0.534f, 0, 0],
                [0.189f, 0.168f, 0.131f, 0, 0],
                [0, 0, 0, 1, 0],
                [0, 0, 0, 0, 1]
            ]))
        ];

        int curX = x;
        int curY = y;
        int imgW = 100;
        int imgH = 100;

        // 체크무늬 배경을 먼저 깔아 투명도 효과를 확실히 확인 가능하게 함
        for (int i = 0; i < filters.Length; i++)
        {
            var (name, mat) = filters[i];
            Rectangle r = new Rectangle(curX, curY, imgW, imgH);

            // 체커보드 배경
            DrawMiniCheckerboard(g, r);

            using (ImageAttributes attr = new ImageAttributes())
            {
                attr.SetColorMatrix(mat);
                g.DrawImage(
                    _sourceBitmap,
                    r,
                    0, 0, _sourceBitmap.Width, _sourceBitmap.Height,
                    GraphicsUnit.Pixel,
                    attr);
            }

            g.DrawRectangle(Pens.DarkSlateGray, r);
            g.DrawString(name, labelFont, textBrush, curX, curY + imgH + 6);

            curX += imgW + 35;
            if (curX + imgW > bounds.Right - 20)
            {
                curX = x;
                curY += imgH + 50;
            }
        }
    }

    private static void DrawMiniCheckerboard(Graphics g, Rectangle r)
    {
        for (int py = r.Top; py < r.Bottom; py += 10)
        {
            for (int px = r.Left; px < r.Right; px += 10)
            {
                bool dark = ((px / 10) + (py / 10)) % 2 == 0;
                using Brush b = new SolidBrush(dark ? Color.Gainsboro : Color.White);
                g.FillRectangle(b, px, py, 10, 10);
            }
        }
    }

    private static Bitmap CreateVividColorBitmap(int w, int h)
    {
        Bitmap bmp = new Bitmap(w, h);
        using Graphics g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // 다채로운 3색 원과 텍스트
        g.Clear(Color.AliceBlue);
        using (Brush b1 = new SolidBrush(Color.Red))
            g.FillEllipse(b1, 15, 15, 55, 55);
        using (Brush b2 = new SolidBrush(Color.LimeGreen))
            g.FillEllipse(b2, 45, 20, 50, 50);
        using (Brush b3 = new SolidBrush(Color.Blue))
            g.FillEllipse(b3, 30, 45, 50, 50);

        using Font f = new Font("Segoe UI", 9, FontStyle.Bold);
        g.DrawString("COLOR", f, Brushes.Black, 28, 48);

        return bmp;
    }

    public void Dispose()
    {
        _sourceBitmap.Dispose();
        GC.SuppressFinalize(this);
    }
}
