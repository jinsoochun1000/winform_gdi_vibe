using System.Drawing;
using System.Drawing.Drawing2D;
using winform_net100_gdi_tutorial_antigravity.Common;

namespace winform_net100_gdi_tutorial_antigravity.Samples._01_Primitives;

/// <summary>
/// 1. 선과 다양한 펜 속성 (DashStyle, LineCap, LineJoin)
/// </summary>
public class LinesAndPenStylesSample : SampleBase
{
    public override string Category => "01. 기본 도형 및 펜 (Primitives & Pens)";
    public override string Title => "선과 다양한 펜 스타일 (Line Styles & Caps)";

    public override string Description =>
        "GDI+의 Pen 객체를 사용하여 다양한 대시 스타일(DashStyle), 끝점 모양(LineCap), 모서리 연결 방식(LineJoin)을 확인합니다.\n\n" +
        "주요 학습 내용:\n" +
        "• pen.DashStyle: 점선, 대시선, 대시점선, 커스텀 대시 패턴\n" +
        "• pen.StartCap, pen.EndCap: 화살표, 원형, 다이아몬드 등 선의 시작/끝단 장식\n" +
        "• pen.LineJoin: 선이 꺾이는 모서리 처리(Miter, Bevel, Round)";

    public override string SourceCode =>
@"// 1. 대시 스타일 예시
using (Pen pen = new Pen(Color.FromArgb(41, 128, 185), 3))
{
    pen.DashStyle = DashStyle.Dash;       // 대시
    g.DrawLine(pen, x1, y1, x2, y2);

    pen.DashStyle = DashStyle.Dot;        // 점선
    g.DrawLine(pen, x1, y1 + 30, x2, y2 + 30);

    pen.DashStyle = DashStyle.DashDot;    // 대시점선
    g.DrawLine(pen, x1, y1 + 60, x2, y2 + 60);

    // 커스텀 대시 패턴 (대시 길이, 공백 길이 순서의 float 배열)
    pen.DashPattern = new float[] { 5.0f, 2.0f, 1.0f, 2.0f };
    g.DrawLine(pen, x1, y1 + 90, x2, y2 + 90);
}

// 2. 선의 시작과 끝 캡(Cap) 스타일
using (Pen pen = new Pen(Color.FromArgb(231, 76, 60), 6))
{
    pen.StartCap = LineCap.Round;
    pen.EndCap = LineCap.ArrowAnchor;
    g.DrawLine(pen, x1, y, x2, y);
}

// 3. 꺾임 모서리(LineJoin) 스타일
using (Pen pen = new Pen(Color.FromArgb(46, 204, 113), 12))
{
    pen.LineJoin = LineJoin.Round; // Round, Bevel, Miter
    g.DrawLines(pen, points);
}";

    public override void Render(Graphics g, Rectangle bounds)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using Font titleFont = new Font("Segoe UI", 12, FontStyle.Bold);
        using Font labelFont = new Font("Segoe UI", 9, FontStyle.Regular);
        using Brush textBrush = new SolidBrush(Color.FromArgb(40, 40, 40));

        int startX = bounds.Left + 40;
        int width = Math.Max(200, bounds.Width - 80);

        // Section 1: DashStyle
        int y = bounds.Top + 30;
        g.DrawString("1. 다양한 DashStyle (대시 스타일)", titleFont, textBrush, startX, y);
        y += 35;

        (DashStyle style, string name)[] styles =
        [
            (DashStyle.Solid, "Solid (실선)"),
            (DashStyle.Dash, "Dash (대시)"),
            (DashStyle.Dot, "Dot (점선)"),
            (DashStyle.DashDot, "DashDot (대시 점선)"),
            (DashStyle.DashDotDot, "DashDotDot (대시 점점)"),
            (DashStyle.Custom, "Custom Pattern ({ 6, 2, 2, 2 })")
        ];

        foreach (var (style, name) in styles)
        {
            g.DrawString(name, labelFont, textBrush, startX, y);
            using Pen pen = new Pen(Color.FromArgb(41, 128, 185), 3);
            if (style == DashStyle.Custom)
            {
                pen.DashPattern = new float[] { 6.0f, 2.0f, 2.0f, 2.0f };
            }
            else
            {
                pen.DashStyle = style;
            }
            g.DrawLine(pen, startX + 220, y + 8, startX + width, y + 8);
            y += 30;
        }

        // Section 2: LineCap
        y += 20;
        g.DrawString("2. LineCap (선의 시작과 끝 캡 모양)", titleFont, textBrush, startX, y);
        y += 35;

        (LineCap cap, string name)[] caps =
        [
            (LineCap.Round, "Round Cap (둥근형)"),
            (LineCap.Square, "Square Cap (사각형)"),
            (LineCap.Triangle, "Triangle Cap (삼각형)"),
            (LineCap.ArrowAnchor, "ArrowAnchor (화살표 앵커)"),
            (LineCap.DiamondAnchor, "DiamondAnchor (다이아몬드 앵커)"),
            (LineCap.RoundAnchor, "RoundAnchor (원형 앵커)")
        ];

        foreach (var (cap, name) in caps)
        {
            g.DrawString(name, labelFont, textBrush, startX, y);
            using Pen pen = new Pen(Color.FromArgb(231, 76, 60), 6)
            {
                StartCap = LineCap.Flat,
                EndCap = cap
            };
            g.DrawLine(pen, startX + 220, y + 8, startX + width, y + 8);
            y += 32;
        }

        // Section 3: LineJoin
        y += 20;
        g.DrawString("3. LineJoin (꺾임 모서리 스타일)", titleFont, textBrush, startX, y);
        y += 35;

        (LineJoin join, string name)[] joins =
        [
            (LineJoin.Miter, "Miter (날카로운 모서리)"),
            (LineJoin.Round, "Round (둥근 모서리)"),
            (LineJoin.Bevel, "Bevel (모따기 모서리)")
        ];

        int joinX = startX;
        foreach (var (join, name) in joins)
        {
            g.DrawString(name, labelFont, textBrush, joinX, y);
            using Pen joinPen = new Pen(Color.FromArgb(46, 204, 113), 10)
            {
                LineJoin = join
            };
            Point[] pts =
            [
                new Point(joinX + 20, y + 90),
                new Point(joinX + 80, y + 30),
                new Point(joinX + 140, y + 90)
            ];
            g.DrawLines(joinPen, pts);
            joinX += 220;
        }
    }
}

/// <summary>
/// 2. 기본 2D 기하 도형 그리기 및 채우기
/// </summary>
public class BasicShapesSample : SampleBase
{
    public override string Category => "01. 기본 도형 및 펜 (Primitives & Pens)";
    public override string Title => "기본 도형 및 호/파이/다각형 (Shapes, Arcs & Polygons)";

    public override string Description =>
        "사각형, 원, 타원, 호(Arc), 파이(Pie), 다각형(Polygon)을 펜으로 그리고 브러시로 채우는 방법을 학습합니다.\n\n" +
        "주요 학습 내용:\n" +
        "• g.DrawRectangle & g.FillRectangle: 사각형 그리기 및 채우기\n" +
        "• g.DrawEllipse & g.FillEllipse: 원 및 타원\n" +
        "• g.DrawArc & g.DrawPie / g.FillPie: 호 및 부채꼴\n" +
        "• g.DrawPolygon & g.FillPolygon: 정점(Point[]) 배열을 이용한 다각형\n" +
        "• GraphicsPath를 이용한 둥근 사각형(Rounded Rectangle) 구현";

    public override string SourceCode =>
@"// 1. 직사각형 및 타원
g.FillRectangle(brush, 50, 50, 120, 80);
g.DrawRectangle(pen, 50, 50, 120, 80);

g.FillEllipse(brush, 200, 50, 120, 80);
g.DrawEllipse(pen, 200, 50, 120, 80);

// 2. 호(Arc) 및 파이(Pie)
// startAngle: 0도(3시 방향), sweepAngle: 240도 시계방향
g.DrawArc(pen, 50, 170, 120, 120, 0, 240);
g.FillPie(brush, 200, 170, 120, 120, 30, 280);
g.DrawPie(pen, 200, 170, 120, 120, 30, 280);

// 3. 다각형(Polygon - 별 모양)
PointF[] starPoints = CalculateStarPoints(center, outerRadius, innerRadius, 5);
g.FillPolygon(brush, starPoints);
g.DrawPolygon(pen, starPoints);

// 4. 둥근 모서리 사각형(GraphicsPath)
using (GraphicsPath path = new GraphicsPath())
{
    path.AddArc(rect.X, rect.Y, r2, r2, 180, 90);
    path.AddArc(rect.Right - r2, rect.Y, r2, r2, 270, 90);
    path.AddArc(rect.Right - r2, rect.Bottom - r2, r2, r2, 0, 90);
    path.AddArc(rect.X, rect.Bottom - r2, r2, r2, 90, 90);
    path.CloseFigure();
    g.FillPath(brush, path);
    g.DrawPath(pen, path);
}";

    public override void Render(Graphics g, Rectangle bounds)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using Font titleFont = new Font("Segoe UI", 11, FontStyle.Bold);
        using Font labelFont = new Font("Segoe UI", 9, FontStyle.Regular);
        using Brush textBrush = new SolidBrush(Color.FromArgb(40, 40, 40));
        using Pen borderPen = new Pen(Color.FromArgb(52, 73, 94), 2);

        // 1. 사각형과 타원
        int x = bounds.Left + 40;
        int y = bounds.Top + 30;

        g.DrawString("1. 사각형 (Rectangle)", titleFont, textBrush, x, y);
        using (Brush fill = new SolidBrush(Color.FromArgb(174, 214, 241)))
        {
            g.FillRectangle(fill, x, y + 30, 120, 80);
            g.DrawRectangle(borderPen, x, y + 30, 120, 80);
        }

        int x2 = x + 180;
        g.DrawString("2. 타원 (Ellipse)", titleFont, textBrush, x2, y);
        using (Brush fill = new SolidBrush(Color.FromArgb(169, 223, 199)))
        {
            g.FillEllipse(fill, x2, y + 30, 130, 80);
            g.DrawEllipse(borderPen, x2, y + 30, 130, 80);
        }

        int x3 = x2 + 180;
        g.DrawString("3. 둥근 사각형 (Rounded Rect)", titleFont, textBrush, x3, y);
        using (GraphicsPath roundPath = CreateRoundedRectangle(new Rectangle(x3, y + 30, 130, 80), 16))
        using (Brush fill = new SolidBrush(Color.FromArgb(249, 231, 159)))
        {
            g.FillPath(fill, roundPath);
            g.DrawPath(borderPen, roundPath);
        }

        // 2. 호와 파이
        y += 145;
        g.DrawString("4. 호 (Arc - 테두리만)", titleFont, textBrush, x, y);
        using (Pen arcPen = new Pen(Color.FromArgb(230, 126, 34), 3))
        {
            g.DrawArc(arcPen, x, y + 30, 100, 100, 0, 240);
        }

        g.DrawString("5. 파이 (Pie - 부채꼴 채우기)", titleFont, textBrush, x2, y);
        using (Brush pieBrush = new SolidBrush(Color.FromArgb(245, 183, 177)))
        using (Pen piePen = new Pen(Color.FromArgb(192, 57, 43), 2))
        {
            g.FillPie(pieBrush, x2, y + 30, 100, 100, 30, 270);
            g.DrawPie(piePen, x2, y + 30, 100, 100, 30, 270);
        }

        // 3. 다각형 (별 모양 및 육각형)
        g.DrawString("6. 다각형 (Polygon - 별 모양)", titleFont, textBrush, x3, y);
        PointF[] starPts = CreateStarPoints(new PointF(x3 + 55, y + 80), 50, 22, 5);
        using (Brush starBrush = new SolidBrush(Color.FromArgb(215, 189, 226)))
        using (Pen starPen = new Pen(Color.FromArgb(142, 68, 173), 2))
        {
            g.FillPolygon(starBrush, starPts);
            g.DrawPolygon(starPen, starPts);
        }

        // 4. 정다각형(육각형)
        int x4 = x3 + 180;
        g.DrawString("7. 정육각형 (Hexagon)", titleFont, textBrush, x4, y);
        PointF[] hexPts = CreateRegularPolygon(new PointF(x4 + 55, y + 80), 45, 6);
        using (Brush hexBrush = new SolidBrush(Color.FromArgb(162, 217, 206)))
        using (Pen hexPen = new Pen(Color.FromArgb(22, 160, 133), 2))
        {
            g.FillPolygon(hexBrush, hexPts);
            g.DrawPolygon(hexPen, hexPts);
        }
    }

    private static GraphicsPath CreateRoundedRectangle(Rectangle rect, int radius)
    {
        GraphicsPath path = new GraphicsPath();
        int diameter = radius * 2;
        path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
        path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
        path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }

    private static PointF[] CreateStarPoints(PointF center, float outerRadius, float innerRadius, int numRays)
    {
        PointF[] points = new PointF[numRays * 2];
        double step = Math.PI / numRays;
        double angle = -Math.PI / 2; // 상단 꼭지점 시작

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

    private static PointF[] CreateRegularPolygon(PointF center, float radius, int sides)
    {
        PointF[] points = new PointF[sides];
        double step = 2 * Math.PI / sides;
        double angle = -Math.PI / 2;
        for (int i = 0; i < sides; i++)
        {
            points[i] = new PointF(
                center.X + (float)(radius * Math.Cos(angle)),
                center.Y + (float)(radius * Math.Sin(angle)));
            angle += step;
        }
        return points;
    }
}

/// <summary>
/// 3. 부드러운 스플라인 곡선 (Curves & Splines)
/// </summary>
public class CurvesSample : SampleBase
{
    public override string Category => "01. 기본 도형 및 펜 (Primitives & Pens)";
    public override string Title => "스플라인 및 베지에 곡선 (Curves & Splines)";

    public override string Description =>
        "점들의 집합을 부드럽게 잇는 카디널 스플라인(DrawCurve)과 장력(Tension)의 영향, 베지에 곡선(DrawBezier)을 비교합니다.\n\n" +
        "주요 학습 내용:\n" +
        "• g.DrawCurve: 지정한 점들을 부드럽게 통과하는 곡선\n" +
        "• Tension 매개변수: 0.0(직선 연결) ~ 1.0(팽팽함) 곡률 제어\n" +
        "• g.DrawBezier: 시작점, 두 개의 제어점(Control Points), 끝점으로 이루어진 3차 베지에 곡선\n" +
        "• g.FillClosedCurve: 곡선으로 둘러싸인 닫힌 영역 채우기";

    public override string SourceCode =>
@"// 1. 카디널 스플라인 곡선 (점들을 반드시 통과)
Point[] pts = { new Point(50, 100), new Point(150, 50), new Point(250, 150), new Point(350, 80) };
g.DrawCurve(pen, pts);

// Tension을 지정하여 곡률 조정 (0.0 = 직선, 0.5 = 기본값, 1.0 = 강한 휨)
g.DrawCurve(pen, pts, 0.0f); // 직선 연결 형태
g.DrawCurve(pen, pts, 1.0f); // 더 둥글게 휘는 형태

// 2. 닫힌 곡선 채우기
g.FillClosedCurve(brush, pts);

// 3. 베지에 곡선 (Cubic Bezier - 시작점, 제어점1, 제어점2, 끝점)
g.DrawBezier(pen, startPt, ctrl1, ctrl2, endPt);";

    public override void Render(Graphics g, Rectangle bounds)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using Font titleFont = new Font("Segoe UI", 11, FontStyle.Bold);
        using Font labelFont = new Font("Segoe UI", 9, FontStyle.Regular);
        using Brush textBrush = new SolidBrush(Color.FromArgb(40, 40, 40));

        int x = bounds.Left + 40;
        int y = bounds.Top + 30;

        g.DrawString("1. 카디널 스플라인(DrawCurve)과 Tension(장력) 비교", titleFont, textBrush, x, y);
        y += 40;

        Point[] splinePts =
        [
            new Point(x + 20, y + 60),
            new Point(x + 100, y + 10),
            new Point(x + 180, y + 110),
            new Point(x + 260, y + 30),
            new Point(x + 340, y + 80)
        ];

        // 기준 점 표시
        foreach (var pt in splinePts)
        {
            g.FillEllipse(Brushes.Red, pt.X - 4, pt.Y - 4, 8, 8);
        }

        // Tension 0.0 (직선)
        using (Pen p = new Pen(Color.FromArgb(127, 140, 141), 2) { DashStyle = DashStyle.Dash })
        {
            g.DrawCurve(p, splinePts, 0.0f);
            g.DrawString("Tension 0.0 (직선)", labelFont, Brushes.Gray, x + 360, y + 20);
        }

        // Tension 0.5 (기본 스플라인)
        using (Pen p = new Pen(Color.FromArgb(41, 128, 185), 3))
        {
            g.DrawCurve(p, splinePts, 0.5f);
            g.DrawString("Tension 0.5 (표준)", labelFont, Brushes.Blue, x + 360, y + 50);
        }

        // Tension 1.2 (높은 휨)
        using (Pen p = new Pen(Color.FromArgb(231, 76, 60), 2))
        {
            g.DrawCurve(p, splinePts, 1.2f);
            g.DrawString("Tension 1.2 (높은 곡률)", labelFont, Brushes.Crimson, x + 360, y + 80);
        }

        // Section 2: 닫힌 곡선 채우기
        y += 160;
        g.DrawString("2. 닫힌 곡선 채우기 (FillClosedCurve)", titleFont, textBrush, x, y);
        y += 35;

        Point[] closedPts =
        [
            new Point(x + 30, y + 20),
            new Point(x + 120, y + 10),
            new Point(x + 160, y + 70),
            new Point(x + 110, y + 120),
            new Point(x + 20, y + 90)
        ];

        using (Brush fill = new SolidBrush(Color.FromArgb(180, 208, 236, 231)))
        using (Pen stroke = new Pen(Color.FromArgb(22, 160, 133), 3))
        {
            g.FillClosedCurve(fill, closedPts);
            g.DrawClosedCurve(stroke, closedPts);
        }

        // Section 3: 3차 베지에 곡선 (DrawBezier)
        int bX = x + 250;
        g.DrawString("3. 3차 베지에 곡선 (DrawBezier & Control Points)", titleFont, textBrush, bX, y - 35);

        Point pStart = new Point(bX + 20, y + 90);
        Point pCtrl1 = new Point(bX + 70, y + 10);
        Point pCtrl2 = new Point(bX + 170, y + 140);
        Point pEnd = new Point(bX + 230, y + 30);

        // 가이드선
        using (Pen guidePen = new Pen(Color.LightGray, 1) { DashStyle = DashStyle.Dot })
        {
            g.DrawLine(guidePen, pStart, pCtrl1);
            g.DrawLine(guidePen, pCtrl2, pEnd);
        }

        // 제어점 그리기
        g.FillEllipse(Brushes.Blue, pStart.X - 4, pStart.Y - 4, 8, 8);
        g.DrawString("P0(시작)", labelFont, Brushes.Blue, pStart.X - 10, pStart.Y + 6);

        g.FillRectangle(Brushes.OrangeRed, pCtrl1.X - 4, pCtrl1.Y - 4, 8, 8);
        g.DrawString("P1(제어점1)", labelFont, Brushes.OrangeRed, pCtrl1.X - 10, pCtrl1.Y - 18);

        g.FillRectangle(Brushes.OrangeRed, pCtrl2.X - 4, pCtrl2.Y - 4, 8, 8);
        g.DrawString("P2(제어점2)", labelFont, Brushes.OrangeRed, pCtrl2.X - 10, pCtrl2.Y + 6);

        g.FillEllipse(Brushes.Blue, pEnd.X - 4, pEnd.Y - 4, 8, 8);
        g.DrawString("P3(끝)", labelFont, Brushes.Blue, pEnd.X - 10, pEnd.Y - 18);

        // 베지에 곡선 본체
        using (Pen bezierPen = new Pen(Color.FromArgb(142, 68, 173), 3))
        {
            g.DrawBezier(bezierPen, pStart, pCtrl1, pCtrl2, pEnd);
        }
    }
}
