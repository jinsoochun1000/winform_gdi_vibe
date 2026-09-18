using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using winform_net100_gdi_tutorial_antigravity.Common;

namespace winform_net100_gdi_tutorial_antigravity.Samples._06_Advanced;

/// <summary>
/// 1. GraphicsPath와 Region 클리핑 (Clipping & FillMode)
/// </summary>
public class GraphicsPathAndRegionSample : SampleBase
{
    public override string Category => "06. 고급 그래픽스 및 인터랙션 (Advanced & Interactive)";
    public override string Title => "복합 경로와 Region 클리핑 (GraphicsPath & Region Clip)";

    public override string Description =>
        "GraphicsPath의 결합 규칙(FillMode.Alternate vs Winding)과 특정 영역만 렌더링되도록 제한하는 Region 클리핑 기법을 학습합니다.\n\n" +
        "주요 학습 내용:\n" +
        "• GraphicsPath.FillMode: 겹치는 내부 영역을 뚫린 구멍으로 처리할지 여부\n" +
        "• g.SetClip(path): 지정 경로 내부로만 렌더링 제한\n" +
        "• g.ExcludeClip(rect): 특정 사각형 영역을 렌더링에서 배제";

    public override string SourceCode =>
@"// 1. 구멍 뚫린 도넛 형태의 GraphicsPath (FillMode.Alternate)
using (GraphicsPath donutPath = new GraphicsPath())
{
    donutPath.FillMode = FillMode.Alternate;
    donutPath.AddEllipse(50, 50, 150, 150); // 외곽 큰 원
    donutPath.AddEllipse(80, 80, 90, 90);   // 내부 작은 원 (구멍)
    g.FillPath(Brushes.DodgerBlue, donutPath);
}

// 2. 텍스트 모양으로 클리핑 영역 설정 후 패턴 채우기
using (GraphicsPath textPath = new GraphicsPath())
{
    textPath.AddString(""CLIPPED"", FontFamily.GenericSansSerif, (int)FontStyle.Bold, 72, new Point(50, 220), StringFormat.GenericDefault);
    g.SetClip(textPath);
    
    // 클리핑 내부에서만 사선 줄무늬가 그려짐
    DrawStripes(g);
    
    g.ResetClip(); // 클리핑 해제
}";

    public override void Render(Graphics g, Rectangle bounds)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using Font titleFont = new Font("Segoe UI", 11, FontStyle.Bold);
        using Font labelFont = new Font("Segoe UI", 9, FontStyle.Regular);
        using Brush textBrush = new SolidBrush(Color.FromArgb(40, 40, 40));

        int x = bounds.Left + 40;
        int y = bounds.Top + 30;

        g.DrawString("1. FillMode 비교 (Alternate vs Winding) - 구멍 뚫린 복합 경로", titleFont, textBrush, x, y);
        y += 35;

        // Alternate (기본: 홀수/짝수 규칙으로 가운데가 비워짐)
        using (GraphicsPath pathAlt = new GraphicsPath())
        {
            pathAlt.FillMode = FillMode.Alternate;
            pathAlt.AddEllipse(x, y, 100, 100);
            pathAlt.AddEllipse(x + 25, y + 25, 50, 50);

            using Brush b = new SolidBrush(Color.FromArgb(52, 152, 219));
            g.FillPath(b, pathAlt);
            g.DrawPath(Pens.DarkBlue, pathAlt);
        }
        g.DrawString("FillMode.Alternate\n(내부 도넛 구멍 생성)", labelFont, textBrush, x, y + 105);

        // Winding (회전 방향 규칙)
        int wx = x + 180;
        using (GraphicsPath pathWind = new GraphicsPath())
        {
            pathWind.FillMode = FillMode.Winding;
            pathWind.AddEllipse(wx, y, 100, 100);
            pathWind.AddEllipse(wx + 25, y + 25, 50, 50);

            using Brush b = new SolidBrush(Color.FromArgb(46, 204, 113));
            g.FillPath(b, pathWind);
            g.DrawPath(Pens.DarkGreen, pathWind);
        }
        g.DrawString("FillMode.Winding\n(모두 채워짐)", labelFont, textBrush, wx, y + 105);

        // Section 2: 텍스트 모양 클리핑
        y += 160;
        g.DrawString("2. 텍스트 모양 Region 클리핑 (SetClip)", titleFont, textBrush, x, y);
        y += 35;

        var clipState = g.Save();
        using (GraphicsPath textClipPath = new GraphicsPath())
        {
            using FontFamily ff = new FontFamily("Segoe UI");
            textClipPath.AddString("GDI+", ff, (int)FontStyle.Bold, 70, new Point(x, y), StringFormat.GenericDefault);

            // 클리핑 영역으로 설정
            g.SetClip(textClipPath);

            // 클리핑 영역 내부에 무지개 그라데이션 선들을 그림
            for (int i = -100; i < 350; i += 8)
            {
                Color c = Color.FromArgb(
                    (i * 3) % 255,
                    (i * 5 + 80) % 255,
                    (i * 7 + 120) % 255);
                using Pen p = new Pen(c, 5);
                g.DrawLine(p, x + i, y - 20, x + i + 100, y + 120);
            }
        }
        g.Restore(clipState);

        using Pen outlinePen = new Pen(Color.FromArgb(44, 62, 80), 1.5f);
        using (GraphicsPath textOutline = new GraphicsPath())
        {
            using FontFamily ff = new FontFamily("Segoe UI");
            textOutline.AddString("GDI+", ff, (int)FontStyle.Bold, 70, new Point(x, y), StringFormat.GenericDefault);
            g.DrawPath(outlinePen, textOutline);
        }

        g.DrawString("텍스트의 외곽선 경로 내부로만 Graphics 렌더링이 제한됩니다.", labelFont, textBrush, x + 230, y + 35);
    }
}

/// <summary>
/// 2. 안티앨리어싱 품질 비교 및 확대경 (SmoothingMode & Zoom Loupe)
/// </summary>
public class SmoothingModeSample : SampleBase
{
    public override string Category => "06. 고급 그래픽스 및 인터랙션 (Advanced & Interactive)";
    public override string Title => "안티앨리어싱 비교 및 돋보기 (SmoothingMode Comparison)";

    public override string Description =>
        "SmoothingMode.None(계단 현상 발생)과 SmoothingMode.AntiAlias(부드러운 경계선)의 차이를 원본 및 8배 확대 돋보기로 극명하게 비교합니다.\n\n" +
        "주요 학습 내용:\n" +
        "• SmoothingMode.None / HighSpeed: 픽셀 단위로 잘려 거친 외곽선\n" +
        "• SmoothingMode.AntiAlias / HighQuality: 반투명 보간(Sub-pixel Blending)으로 부드러움\n" +
        "• 성능 vs 품질 트레이드오프";

    public override string SourceCode =>
@"// 1. 안티앨리어싱 끄기 (빠른 성능, 계단 현상)
g.SmoothingMode = SmoothingMode.None;
g.DrawLine(pen, x1, y1, x2, y2);
g.DrawEllipse(pen, rect);

// 2. 안티앨리어싱 켜기 (고품질)
g.SmoothingMode = SmoothingMode.AntiAlias;
g.DrawLine(pen, x1, y1, x2, y2);
g.DrawEllipse(pen, rect);";

    public override void Render(Graphics g, Rectangle bounds)
    {
        using Font titleFont = new Font("Segoe UI", 11, FontStyle.Bold);
        using Font labelFont = new Font("Segoe UI", 9, FontStyle.Regular);
        using Brush textBrush = new SolidBrush(Color.FromArgb(40, 40, 40));

        int x = bounds.Left + 40;
        int y = bounds.Top + 30;

        g.DrawString("SmoothingMode 모드별 외곽선 및 8배 확대 돋보기 비교", titleFont, textBrush, x, y);
        y += 40;

        // 비교용 미니 비트맵 (각각 None, AntiAlias로 렌더링)
        int srcW = 50;
        int srcH = 50;
        int zoomScale = 6;

        using Bitmap bmpAliased = new Bitmap(srcW, srcH);
        using Bitmap bmpAntiAliased = new Bitmap(srcW, srcH);

        // 1. Aliased 그리기
        using (Graphics g1 = Graphics.FromImage(bmpAliased))
        {
            g1.Clear(Color.White);
            g1.SmoothingMode = SmoothingMode.None;
            using Pen p = new Pen(Color.FromArgb(192, 57, 43), 3);
            g1.DrawLine(p, 5, 45, 45, 5);
            g1.DrawEllipse(p, 8, 8, 34, 34);
        }

        // 2. AntiAliased 그리기
        using (Graphics g2 = Graphics.FromImage(bmpAntiAliased))
        {
            g2.Clear(Color.White);
            g2.SmoothingMode = SmoothingMode.AntiAlias;
            using Pen p = new Pen(Color.FromArgb(41, 128, 185), 3);
            g2.DrawLine(p, 5, 45, 45, 5);
            g2.DrawEllipse(p, 8, 8, 34, 34);
        }

        // 왼쪽: SmoothingMode.None
        g.DrawString("1. SmoothingMode.None (거친 외곽선)", labelFont, textBrush, x, y);
        g.DrawImage(bmpAliased, x, y + 25, srcW, srcH);
        g.DrawRectangle(Pens.Gray, x, y + 25, srcW, srcH);

        // 돋보기 확대 (NearestNeighbor)
        var oldInterpolation = g.InterpolationMode;
        g.InterpolationMode = InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode = PixelOffsetMode.Half;

        Rectangle zoomRect1 = new Rectangle(x + 70, y + 25, srcW * zoomScale, srcH * zoomScale);
        g.DrawImage(bmpAliased, zoomRect1);
        g.DrawRectangle(Pens.Crimson, zoomRect1);
        DrawPixelGrid(g, zoomRect1, zoomScale);

        // 오른쪽: SmoothingMode.AntiAlias
        int ax = x + 70 + srcW * zoomScale + 40;
        g.DrawString("2. SmoothingMode.AntiAlias (부드러운 블렌딩)", labelFont, textBrush, ax, y);
        g.DrawImage(bmpAntiAliased, ax, y + 25, srcW, srcH);
        g.DrawRectangle(Pens.Gray, ax, y + 25, srcW, srcH);

        Rectangle zoomRect2 = new Rectangle(ax + 70, y + 25, srcW * zoomScale, srcH * zoomScale);
        g.DrawImage(bmpAntiAliased, zoomRect2);
        g.DrawRectangle(Pens.DodgerBlue, zoomRect2);
        DrawPixelGrid(g, zoomRect2, zoomScale);

        g.InterpolationMode = oldInterpolation;
        g.PixelOffsetMode = PixelOffsetMode.Default;
    }

    private static void DrawPixelGrid(Graphics g, Rectangle r, int step)
    {
        using Pen gridPen = new Pen(Color.FromArgb(40, Color.Black), 1);
        for (int px = r.Left; px <= r.Right; px += step)
        {
            g.DrawLine(gridPen, px, r.Top, px, r.Bottom);
        }
        for (int py = r.Top; py <= r.Bottom; py += step)
        {
            g.DrawLine(gridPen, r.Left, py, r.Right, py);
        }
    }
}

/// <summary>
/// 3. 마우스 드래그 대화형 3차 베지에 곡선 (Interactive Cubic Bezier)
/// </summary>
public class InteractiveBezierSample : SampleBase
{
    private readonly PointF[] _controlPoints =
    [
        new PointF(80, 240),  // P0: 시작점
        new PointF(180, 80),  // P1: 제어점 1
        new PointF(340, 320), // P2: 제어점 2
        new PointF(460, 140)  // P3: 끝점
    ];

    private int _draggedPointIndex = -1;
    private const float HandleRadius = 9f;

    public override string Category => "06. 고급 그래픽스 및 인터랙션 (Advanced & Interactive)";
    public override string Title => "대화형 베지에 곡선 (Interactive Bezier Control Points)";

    public override string Description =>
        "마우스로 4개의 제어점을 드래그하여 베지에 곡선의 형태 변화를 실시간으로 탐구할 수 있는 대화형 샘플입니다.\n\n" +
        "주요 학습 내용:\n" +
        "• g.DrawBezier(pen, P0, P1, P2, P3): 3차 베지에 스플라인 렌더링\n" +
        "• 접선(Tangent) 가이드라인: P0-P1, P2-P3 연결선과 곡선 곡률의 관계\n" +
        "• 캔버스 마우스 다운/무브/업 이벤트 연동";

    public override string SourceCode =>
@"// 마우스 드래그로 갱신된 제어점을 전달하여 3차 베지에 곡선 렌더링
g.DrawLine(guidePen, P0, P1);
g.DrawLine(guidePen, P3, P2);

using (Pen bezierPen = new Pen(Color.MediumPurple, 4))
{
    g.DrawBezier(bezierPen, P0, P1, P2, P3);
}

// 각 제어점에 인터랙티브 핸들 원 그리기
for (int i = 0; i < 4; i++)
{
    g.FillEllipse(handleBrush, pts[i].X - r, pts[i].Y - r, r * 2, r * 2);
}";

    public override void OnMouseDown(MouseEventArgs e, Rectangle bounds)
    {
        for (int i = 0; i < _controlPoints.Length; i++)
        {
            float dx = e.X - _controlPoints[i].X;
            float dy = e.Y - _controlPoints[i].Y;
            if (dx * dx + dy * dy <= HandleRadius * HandleRadius * 2)
            {
                _draggedPointIndex = i;
                return;
            }
        }
    }

    public override void OnMouseMove(MouseEventArgs e, Rectangle bounds)
    {
        if (_draggedPointIndex >= 0)
        {
            // 경계 내로 제한
            float clampedX = Math.Clamp(e.X, bounds.Left + 20, bounds.Right - 20);
            float clampedY = Math.Clamp(e.Y, bounds.Top + 40, bounds.Bottom - 20);
            _controlPoints[_draggedPointIndex] = new PointF(clampedX, clampedY);
            Invalidate();
        }
    }

    public override void OnMouseUp(MouseEventArgs e, Rectangle bounds)
    {
        _draggedPointIndex = -1;
    }

    public override void Render(Graphics g, Rectangle bounds)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using Font titleFont = new Font("Segoe UI", 11, FontStyle.Bold);
        using Font labelFont = new Font("Segoe UI", 9, FontStyle.Regular);
        using Brush textBrush = new SolidBrush(Color.FromArgb(40, 40, 40));

        int x = bounds.Left + 40;
        int y = bounds.Top + 25;

        g.DrawString("💡 안내: 주황색/파란색 제어점을 마우스로 직접 드래그해 보세요!", titleFont, textBrush, x, y);

        // 가이드 접선
        using (Pen guidePen = new Pen(Color.FromArgb(189, 195, 199), 2) { DashStyle = DashStyle.Dash })
        {
            g.DrawLine(guidePen, _controlPoints[0], _controlPoints[1]);
            g.DrawLine(guidePen, _controlPoints[3], _controlPoints[2]);
        }

        // 베지에 곡선 본체
        using (Pen bezierPen = new Pen(Color.FromArgb(142, 68, 173), 4))
        {
            g.DrawBezier(
                bezierPen,
                _controlPoints[0],
                _controlPoints[1],
                _controlPoints[2],
                _controlPoints[3]);
        }

        // 제어점 핸들 렌더링
        string[] labels = ["P0 (시작)", "P1 (제어점 1)", "P2 (제어점 2)", "P3 (끝)"];
        Brush[] brushes = [Brushes.DodgerBlue, Brushes.Coral, Brushes.Coral, Brushes.DodgerBlue];

        for (int i = 0; i < 4; i++)
        {
            PointF pt = _controlPoints[i];
            RectangleF r = new RectangleF(pt.X - HandleRadius, pt.Y - HandleRadius, HandleRadius * 2, HandleRadius * 2);

            g.FillEllipse(brushes[i], r);
            g.DrawEllipse(Pens.White, r);
            g.DrawEllipse(Pens.Black, r.X - 1, r.Y - 1, r.Width + 2, r.Height + 2);

            g.DrawString(labels[i], labelFont, Brushes.DarkSlateGray, pt.X + 12, pt.Y - 8);
        }
    }
}
