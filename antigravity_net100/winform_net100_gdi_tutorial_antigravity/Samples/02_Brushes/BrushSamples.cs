using System.Drawing;
using System.Drawing.Drawing2D;
using winform_net100_gdi_tutorial_antigravity.Common;

namespace winform_net100_gdi_tutorial_antigravity.Samples._02_Brushes;

/// <summary>
/// 1. 단색(SolidBrush) 및 해시(HatchBrush) 브러시
/// </summary>
public class SolidAndHatchBrushSample : SampleBase
{
    public override string Category => "02. 브러시 및 채우기 (Brushes & Fills)";
    public override string Title => "단색 및 해시 패턴 브러시 (Solid & Hatch Brush)";

    public override string Description =>
        "면을 채우는 가장 기본적인 단색 브러시(SolidBrush)의 투명도(Alpha) 효과와, 50가지 이상의 패턴을 제공하는 해시 브러시(HatchBrush)를 학습합니다.\n\n" +
        "주요 학습 내용:\n" +
        "• Color.FromArgb(a, r, g, b): 알파 채널(0~255)을 통한 반투명 합성\n" +
        "• HatchBrush(HatchStyle, foreColor, backColor): 격자, 사선, 벽돌, 파도 등 다양한 무늬 채우기";

    public override string SourceCode =>
@"// 1. 반투명 SolidBrush (알파 블렌딩)
using (Brush brush = new SolidBrush(Color.FromArgb(180, 231, 76, 60)))
{
    g.FillEllipse(brush, rect);
}

// 2. HatchBrush (전경색과 배경색을 결합한 패턴)
using (HatchBrush hatch = new HatchBrush(HatchStyle.Cross, Color.Blue, Color.LightCyan))
{
    g.FillRectangle(hatch, rect);
}

using (HatchBrush brick = new HatchBrush(HatchStyle.HorizontalBrick, Color.DarkRed, Color.SandyBrown))
{
    g.FillRectangle(brick, rect);
}";

    public override void Render(Graphics g, Rectangle bounds)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using Font titleFont = new Font("Segoe UI", 11, FontStyle.Bold);
        using Font labelFont = new Font("Segoe UI", 9, FontStyle.Regular);
        using Brush textBrush = new SolidBrush(Color.FromArgb(40, 40, 40));

        int x = bounds.Left + 40;
        int y = bounds.Top + 30;

        // 1. 알파 투명도 겹침 시각화
        g.DrawString("1. SolidBrush와 알파 투명도 (Alpha Blending)", titleFont, textBrush, x, y);
        y += 35;

        // RGB 세 개의 반투명 원 겹치기
        int circleSize = 110;
        int cy1 = y + 10;
        using (Brush redBrush = new SolidBrush(Color.FromArgb(160, 231, 76, 60)))
        using (Brush greenBrush = new SolidBrush(Color.FromArgb(160, 46, 204, 113)))
        using (Brush blueBrush = new SolidBrush(Color.FromArgb(160, 52, 152, 219)))
        {
            g.FillEllipse(redBrush, x + 30, cy1, circleSize, circleSize);
            g.FillEllipse(greenBrush, x + 85, cy1, circleSize, circleSize);
            g.FillEllipse(blueBrush, x + 57, cy1 + 55, circleSize, circleSize);
        }

        g.DrawString("RGB 알파 채널 160(약 63% 불투명도)으로 교차 영역 합성", labelFont, textBrush, x + 230, y + 60);

        // 2. HatchBrush 패턴들
        y += 200;
        g.DrawString("2. HatchBrush 패턴 스타일 (전경색 + 배경색)", titleFont, textBrush, x, y);
        y += 35;

        (HatchStyle style, string name)[] hatches =
        [
            (HatchStyle.Cross, "Cross (십자)"),
            (HatchStyle.DiagonalBrick, "DiagonalBrick (사선 벽돌)"),
            (HatchStyle.HorizontalBrick, "HorizontalBrick (수평 벽돌)"),
            (HatchStyle.Wave, "Wave (물결)"),
            (HatchStyle.ZigZag, "ZigZag (지그재그)"),
            (HatchStyle.Sphere, "Sphere (구체 음영)")
        ];

        int hx = x;
        int hy = y;
        int boxW = 100;
        int boxH = 65;

        for (int i = 0; i < hatches.Length; i++)
        {
            var (style, name) = hatches[i];
            using (HatchBrush hb = new HatchBrush(style, Color.FromArgb(41, 128, 185), Color.FromArgb(235, 245, 251)))
            {
                g.FillRectangle(hb, hx, hy, boxW, boxH);
                g.DrawRectangle(Pens.SteelBlue, hx, hy, boxW, boxH);
            }
            g.DrawString(name, labelFont, textBrush, hx, hy + boxH + 5);

            hx += 125;
            if ((i + 1) % 3 == 0)
            {
                hx = x;
                hy += boxH + 35;
            }
        }
    }
}

/// <summary>
/// 2. 선형 그래디언트 브러시 (LinearGradientBrush)
/// </summary>
public class LinearGradientBrushSample : SampleBase
{
    public override string Category => "02. 브러시 및 채우기 (Brushes & Fills)";
    public override string Title => "선형 그래디언트 브러시 (LinearGradientBrush)";

    public override string Description =>
        "두 색상 간의 부드러운 전환(수평, 수직, 사선) 및 다중 색상(ColorBlend)을 적용한 무지개 그래디언트를 학습합니다.\n\n" +
        "주요 학습 내용:\n" +
        "• LinearGradientMode: Horizontal, Vertical, ForwardDiagonal, BackwardDiagonal\n" +
        "• ColorBlend: 3개 이상의 색상과 위치(0.0~1.0)를 조합하는 커스텀 그래디언트\n" +
        "• WrapMode: 타일 반복(Tile), 반전(TileFlipX) 방식 지정";

    public override string SourceCode =>
@"// 1. 2색 선형 그래디언트
Rectangle rect = new Rectangle(50, 50, 200, 100);
using (LinearGradientBrush lgb = new LinearGradientBrush(
    rect, Color.DeepSkyBlue, Color.MidnightBlue, LinearGradientMode.ForwardDiagonal))
{
    g.FillRectangle(lgb, rect);
}

// 2. 다중 색상 무지개 그래디언트 (ColorBlend)
ColorBlend blend = new ColorBlend
{
    Colors = new Color[] { Color.Red, Color.Orange, Color.Yellow, Color.Green, Color.Blue, Color.Purple },
    Positions = new float[] { 0.0f, 0.2f, 0.4f, 0.6f, 0.8f, 1.0f }
};

using (LinearGradientBrush rainbow = new LinearGradientBrush(
    rainbowRect, Color.White, Color.Black, LinearGradientMode.Horizontal))
{
    rainbow.InterpolationColors = blend;
    g.FillRectangle(rainbow, rainbowRect);
}";

    public override void Render(Graphics g, Rectangle bounds)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using Font titleFont = new Font("Segoe UI", 11, FontStyle.Bold);
        using Font labelFont = new Font("Segoe UI", 9, FontStyle.Regular);
        using Brush textBrush = new SolidBrush(Color.FromArgb(40, 40, 40));

        int x = bounds.Left + 40;
        int y = bounds.Top + 30;

        g.DrawString("1. 방향별 2색 LinearGradientMode", titleFont, textBrush, x, y);
        y += 35;

        (LinearGradientMode mode, string name)[] modes =
        [
            (LinearGradientMode.Horizontal, "Horizontal (수평)"),
            (LinearGradientMode.Vertical, "Vertical (수직)"),
            (LinearGradientMode.ForwardDiagonal, "ForwardDiagonal (우하향)"),
            (LinearGradientMode.BackwardDiagonal, "BackwardDiagonal (우상향)")
        ];

        int bx = x;
        foreach (var (mode, name) in modes)
        {
            Rectangle r = new Rectangle(bx, y, 110, 80);
            using (LinearGradientBrush lgb = new LinearGradientBrush(
                r, Color.FromArgb(243, 156, 18), Color.FromArgb(142, 68, 173), mode))
            {
                g.FillRectangle(lgb, r);
                g.DrawRectangle(Pens.Gray, r);
            }
            g.DrawString(name, labelFont, textBrush, bx, y + 85);
            bx += 135;
        }

        // Section 2: ColorBlend 다중 색상
        y += 140;
        g.DrawString("2. ColorBlend를 이용한 다중 색상 (Rainbow)", titleFont, textBrush, x, y);
        y += 35;

        Rectangle rainbowRect = new Rectangle(x, y, 480, 50);
        ColorBlend rainbowBlend = new ColorBlend
        {
            Colors = [Color.Red, Color.Orange, Color.Yellow, Color.Green, Color.Blue, Color.Indigo, Color.Violet],
            Positions = [0.0f, 0.16f, 0.33f, 0.5f, 0.67f, 0.83f, 1.0f]
        };

        using (LinearGradientBrush rainbowBrush = new LinearGradientBrush(
            rainbowRect, Color.Black, Color.White, LinearGradientMode.Horizontal))
        {
            rainbowBrush.InterpolationColors = rainbowBlend;
            g.FillRectangle(rainbowBrush, rainbowRect);
            g.DrawRectangle(Pens.DarkSlateGray, rainbowRect);
        }

        // Section 3: 원기둥 메탈릭 쉐이딩 효과
        y += 85;
        g.DrawString("3. 메탈릭 원기둥 입체 효과 (가운데 하이라이트 ColorBlend)", titleFont, textBrush, x, y);
        y += 35;

        Rectangle cylinderRect = new Rectangle(x, y, 320, 70);
        ColorBlend metalBlend = new ColorBlend
        {
            Colors =
            [
                Color.FromArgb(80, 80, 80),
                Color.FromArgb(240, 240, 245),
                Color.FromArgb(130, 135, 140),
                Color.FromArgb(50, 50, 50)
            ],
            Positions = [0.0f, 0.35f, 0.7f, 1.0f]
        };

        using (LinearGradientBrush metalBrush = new LinearGradientBrush(
            cylinderRect, Color.Black, Color.White, LinearGradientMode.Vertical))
        {
            metalBrush.InterpolationColors = metalBlend;
            g.FillRectangle(metalBrush, cylinderRect);
            g.DrawRectangle(Pens.DimGray, cylinderRect);
        }
    }
}

/// <summary>
/// 3. 경로 그래디언트 브러시 (PathGradientBrush)
/// </summary>
public class PathGradientBrushSample : SampleBase
{
    public override string Category => "02. 브러시 및 채우기 (Brushes & Fills)";
    public override string Title => "경로 그래디언트 브러시 (PathGradientBrush)";

    public override string Description =>
        "도형의 중심(CenterPoint)에서 외곽선(SurroundColors)으로 방사형(Radial)으로 퍼져나가는 고품질 그라데이션을 생성합니다.\n\n" +
        "주요 학습 내용:\n" +
        "• CenterColor: 도형 중심부 색상\n" +
        "• SurroundColors: 외곽선 각 정점별 색상 배열\n" +
        "• CenterPoint: 그라데이션 중심점을 원하는 위치로 오프셋 이동하여 광원 효과 연출";

    public override string SourceCode =>
@"// 1. 원형 방사형 그래디언트 (빛나는 구체 효과)
using (GraphicsPath path = new GraphicsPath())
{
    path.AddEllipse(rect);
    using (PathGradientBrush pgb = new PathGradientBrush(path))
    {
        pgb.CenterColor = Color.White;
        pgb.SurroundColors = new Color[] { Color.RoyalBlue };
        pgb.CenterPoint = new PointF(rect.X + rect.Width * 0.35f, rect.Y + rect.Height * 0.35f);
        g.FillPath(pgb, path);
    }
}

// 2. 다각형/별 모양 정점별 다채로운 SurroundColors
using (GraphicsPath starPath = new GraphicsPath())
{
    starPath.AddPolygon(starPoints);
    using (PathGradientBrush starBrush = new PathGradientBrush(starPath))
    {
        starBrush.CenterColor = Color.White;
        starBrush.SurroundColors = arrayOfVertexColors;
        g.FillPath(starBrush, starPath);
    }
}";

    public override void Render(Graphics g, Rectangle bounds)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using Font titleFont = new Font("Segoe UI", 11, FontStyle.Bold);
        using Font labelFont = new Font("Segoe UI", 9, FontStyle.Regular);
        using Brush textBrush = new SolidBrush(Color.FromArgb(40, 40, 40));

        int x = bounds.Left + 40;
        int y = bounds.Top + 30;

        g.DrawString("1. 3D 입체 구체 (Sphere Highlight) 효과", titleFont, textBrush, x, y);
        y += 35;

        // 원형 입체 구체
        Rectangle sphereRect = new Rectangle(x + 20, y, 140, 140);
        using (GraphicsPath spherePath = new GraphicsPath())
        {
            spherePath.AddEllipse(sphereRect);
            using PathGradientBrush sphereBrush = new PathGradientBrush(spherePath)
            {
                CenterColor = Color.FromArgb(255, 255, 255),
                SurroundColors = [Color.FromArgb(20, 60, 140)],
                CenterPoint = new PointF(sphereRect.X + 45, sphereRect.Y + 45) // 왼쪽 상단 광원
            };
            g.FillPath(sphereBrush, spherePath);
        }

        g.DrawString("CenterPoint를 좌상단으로 오프셋하여 광원 하이라이트 생성", labelFont, textBrush, x + 190, y + 60);

        // Section 2: 별 모양 PathGradientBrush
        y += 180;
        g.DrawString("2. 다각형 외곽선 정점별 색상 (Multi-Surround Colors)", titleFont, textBrush, x, y);
        y += 35;

        PointF starCenter = new PointF(x + 90, y + 80);
        PointF[] starPts = CreateStarPoints(starCenter, 70, 30, 5);

        using (GraphicsPath starPath = new GraphicsPath())
        {
            starPath.AddPolygon(starPts);
            using PathGradientBrush starBrush = new PathGradientBrush(starPath)
            {
                CenterColor = Color.Gold,
                // 정점 개수(10개)만큼 SurroundColors 지정
                SurroundColors =
                [
                    Color.Red, Color.Purple, Color.Blue, Color.Cyan, Color.Lime,
                    Color.Green, Color.Yellow, Color.Orange, Color.Magenta, Color.DeepPink
                ]
            };
            g.FillPath(starBrush, starPath);
            g.DrawPolygon(Pens.DarkGoldenrod, starPts);
        }

        g.DrawString("각 정점(외곽선)마다 다른 색상을 할당하여 중심과 방사형 보간", labelFont, textBrush, x + 190, y + 70);
    }

    private static PointF[] CreateStarPoints(PointF center, float outerRadius, float innerRadius, int numRays)
    {
        PointF[] points = new PointF[numRays * 2];
        double step = Math.PI / numRays;
        double angle = -Math.PI / 2;

        for (int i = 0; i < numRays * 2; i++)
        {
            float r = (i % 2 == 0) ? outerRadius : innerRadius;
            points[i] = new PointF(
                center.X + (float)(r * Math.Cos(angle)),
                center.Y + (float)(r * Math.Sin(angle)));
            angle += step;
        }
        return points;
    }
}

/// <summary>
/// 4. 텍스처 브러시 (TextureBrush)
/// </summary>
public class TextureBrushSample : SampleBase
{
    public override string Category => "02. 브러시 및 채우기 (Brushes & Fills)";
    public override string Title => "텍스처 브러시와 타일링 (TextureBrush & Tiling)";

    public override string Description =>
        "비트맵 이미지를 브러시로 사용하여 반복 패턴(Tiling)으로 채우는 TextureBrush를 학습합니다.\n\n" +
        "주요 학습 내용:\n" +
        "• 프로그래밍 방식으로 생성한 미니 패턴 비트맵(체커보드, 도트)\n" +
        "• WrapMode: Tile(타일 반복), Clamp(반복 없음), TileFlipX/Y(대칭 반전)\n" +
        "• TextureBrush.RotateTransform: 텍스처 자체 회전";

    public override string SourceCode =>
@"// 1. 메모리 상에서 작은 패턴 비트맵 생성 (16x16 체커보드)
using (Bitmap tile = new Bitmap(16, 16))
{
    using (Graphics tg = Graphics.FromImage(tile))
    {
        tg.Clear(Color.White);
        tg.FillRectangle(Brushes.LightGray, 0, 0, 8, 8);
        tg.FillRectangle(Brushes.LightGray, 8, 8, 8, 8);
    }

    // 2. TextureBrush 생성 및 타일링 채우기
    using (TextureBrush tb = new TextureBrush(tile, WrapMode.Tile))
    {
        // 텍스처를 45도 회전하여 사선 격자 패턴 효과 연출 가능
        tb.RotateTransform(45);
        g.FillEllipse(tb, targetRect);
    }
}";

    public override void Render(Graphics g, Rectangle bounds)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using Font titleFont = new Font("Segoe UI", 11, FontStyle.Bold);
        using Font labelFont = new Font("Segoe UI", 9, FontStyle.Regular);
        using Brush textBrush = new SolidBrush(Color.FromArgb(40, 40, 40));

        int x = bounds.Left + 40;
        int y = bounds.Top + 30;

        g.DrawString("1. 체커보드(Checkerboard) 텍스처 브러시", titleFont, textBrush, x, y);
        y += 35;

        // 16x16 체커보드 비트맵 생성
        using (Bitmap checkerBmp = new Bitmap(16, 16))
        {
            using (Graphics bg = Graphics.FromImage(checkerBmp))
            {
                bg.Clear(Color.White);
                using Brush dark = new SolidBrush(Color.FromArgb(200, 210, 220));
                bg.FillRectangle(dark, 0, 0, 8, 8);
                bg.FillRectangle(dark, 8, 8, 8, 8);
            }

            Rectangle r1 = new Rectangle(x, y, 160, 100);
            using (TextureBrush tb1 = new TextureBrush(checkerBmp, WrapMode.Tile))
            {
                g.FillRectangle(tb1, r1);
                g.DrawRectangle(Pens.SlateGray, r1);
            }

            Rectangle r2 = new Rectangle(x + 190, y, 160, 100);
            using (TextureBrush tb2 = new TextureBrush(checkerBmp, WrapMode.Tile))
            {
                tb2.RotateTransform(45); // 45도 회전된 다이아몬드 타일
                g.FillRectangle(tb2, r2);
                g.DrawRectangle(Pens.SlateGray, r2);
            }
            g.DrawString("기본 타일 (Tile)", labelFont, textBrush, x, y + 105);
            g.DrawString("45도 회전 (RotateTransform 45°)", labelFont, textBrush, x + 190, y + 105);
        }

        // Section 2: 폴카 도트(Polka Dot) 패턴
        y += 150;
        g.DrawString("2. 도트(Polka Dot) 패턴 텍스처 브러시와 곡면 채우기", titleFont, textBrush, x, y);
        y += 35;

        using (Bitmap dotBmp = new Bitmap(24, 24))
        {
            using (Graphics bg = Graphics.FromImage(dotBmp))
            {
                bg.Clear(Color.FromArgb(254, 249, 231));
                using Brush dotBrush = new SolidBrush(Color.FromArgb(243, 156, 18));
                bg.SmoothingMode = SmoothingMode.AntiAlias;
                bg.FillEllipse(dotBrush, 7, 7, 10, 10);
            }

            using TextureBrush dotTb = new TextureBrush(dotBmp, WrapMode.Tile);
            Rectangle roundRect = new Rectangle(x, y, 240, 110);
            g.FillEllipse(dotTb, roundRect);
            g.DrawEllipse(new Pen(Color.FromArgb(214, 137, 16), 2), roundRect);
        }
    }
}
