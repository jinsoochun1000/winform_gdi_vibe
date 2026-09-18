using System.Drawing;
using System.Drawing.Drawing2D;
using winform_net100_gdi_tutorial_antigravity.Common;

namespace winform_net100_gdi_tutorial_antigravity.Samples._05_Transforms;

/// <summary>
/// 1. 아핀 변환 (Translate, Rotate, Scale, Shear)
/// </summary>
public class AffineTransformationsSample : SampleBase
{
    public override string Category => "05. 좌표 변환 및 상태 관리 (Transforms & State)";
    public override string Title => "좌표 변환 기본 (Translate, Rotate, Scale, Shear)";

    public override string Description =>
        "월드 좌표계 변환을 통해 도형을 이동, 회전, 크기 조절, 기울이기(Shear)하는 원리를 학습합니다.\n\n" +
        "주요 학습 내용:\n" +
        "• g.TranslateTransform(dx, dy): 좌표계 원점 이동\n" +
        "• g.RotateTransform(angle): 시계방향 각도 회전\n" +
        "• g.ScaleTransform(sx, sy): 가로/세로 비율 확대/축소\n" +
        "• Matrix.Shear: 평행사변형 형태로 좌표축 기울이기\n" +
        "• g.ResetTransform(): 기본 좌표계로 초기화";

    public override string SourceCode =>
@"// 1. 이동 후 45도 회전
g.TranslateTransform(150, 100);
g.RotateTransform(45);
g.FillRectangle(Brushes.DodgerBlue, -40, -30, 80, 60);
g.ResetTransform();

// 2. 비대칭 스케일링 (가로 1.5배, 세로 0.8배)
g.TranslateTransform(320, 100);
g.ScaleTransform(1.5f, 0.8f);
g.FillEllipse(Brushes.Crimson, -40, -40, 80, 80);
g.ResetTransform();

// 3. Matrix를 활용한 기울이기(Shear)
using (Matrix mat = new Matrix())
{
    mat.Translate(480, 100);
    mat.Shear(0.5f, 0.0f); // X축 방향 0.5 기울임
    g.Transform = mat;
    g.FillRectangle(Brushes.ForestGreen, -40, -30, 80, 60);
    g.ResetTransform();
}";

    public override void Render(Graphics g, Rectangle bounds)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using Font titleFont = new Font("Segoe UI", 11, FontStyle.Bold);
        using Font labelFont = new Font("Segoe UI", 9, FontStyle.Regular);
        using Brush textBrush = new SolidBrush(Color.FromArgb(40, 40, 40));

        int x = bounds.Left + 40;
        int y = bounds.Top + 30;

        g.DrawString("기본 아핀 변환 (Affine Transformations) 시각화", titleFont, textBrush, x, y);
        y += 40;

        // 1. 회전
        int c1X = x + 70;
        int c1Y = y + 70;
        DrawCoordinateAxes(g, c1X, c1Y);

        var state1 = g.Save();
        g.TranslateTransform(c1X, c1Y);
        g.RotateTransform(45);
        using (Brush b = new SolidBrush(Color.FromArgb(200, 52, 152, 219)))
        using (Pen p = new Pen(Color.FromArgb(41, 128, 185), 2))
        {
            g.FillRectangle(b, -35, -25, 70, 50);
            g.DrawRectangle(p, -35, -25, 70, 50);
        }
        g.Restore(state1);
        g.DrawString("1. Rotate 45°", labelFont, textBrush, c1X - 35, c1Y + 65);

        // 2. 스케일링
        int c2X = c1X + 160;
        int c2Y = c1Y;
        DrawCoordinateAxes(g, c2X, c2Y);

        var state2 = g.Save();
        g.TranslateTransform(c2X, c2Y);
        g.ScaleTransform(1.4f, 0.6f);
        using (Brush b = new SolidBrush(Color.FromArgb(200, 231, 76, 60)))
        using (Pen p = new Pen(Color.FromArgb(192, 57, 43), 2))
        {
            g.FillEllipse(b, -35, -35, 70, 70);
            g.DrawEllipse(p, -35, -35, 70, 70);
        }
        g.Restore(state2);
        g.DrawString("2. Scale (1.4x, 0.6y)", labelFont, textBrush, c2X - 50, c2Y + 65);

        // 3. Shear (기울이기)
        int c3X = c2X + 160;
        int c3Y = c1Y;
        DrawCoordinateAxes(g, c3X, c3Y);

        var state3 = g.Save();
        using (Matrix m = new Matrix())
        {
            m.Translate(c3X, c3Y);
            m.Shear(0.5f, 0.0f);
            g.Transform = m;
        }
        using (Brush b = new SolidBrush(Color.FromArgb(200, 46, 204, 113)))
        using (Pen p = new Pen(Color.FromArgb(39, 174, 96), 2))
        {
            g.FillRectangle(b, -35, -25, 70, 50);
            g.DrawRectangle(p, -35, -25, 70, 50);
        }
        g.Restore(state3);
        g.DrawString("3. Shear (X축 0.5)", labelFont, textBrush, c3X - 45, c3Y + 65);

        // Section 2: 변환 순서의 중요성 (Translate then Rotate vs Rotate then Translate)
        y += 180;
        g.DrawString("변환 곱셈 순서의 중요성 (Translate → Rotate vs Rotate → Translate)", titleFont, textBrush, x, y);
        y += 35;

        g.DrawString(
            "• Translate 후 Rotate: 도형이 제자리(자체 중심)에서 회전합니다.\n" +
            "• Rotate 후 Translate: 회전된 축 방향으로 이동하여 원점 주위를 공전하게 됩니다.",
            labelFont, textBrush, x, y);
    }

    private static void DrawCoordinateAxes(Graphics g, int cx, int cy)
    {
        using Pen axisPen = new Pen(Color.LightGray, 1) { DashStyle = DashStyle.Dot };
        g.DrawLine(axisPen, cx - 55, cy, cx + 55, cy);
        g.DrawLine(axisPen, cx, cy - 55, cx, cy + 55);
        g.FillEllipse(Brushes.Gray, cx - 2, cy - 2, 4, 4);
    }
}

/// <summary>
/// 2. 회전 변환을 활용한 아날로그 시계 (Analog Clock)
/// </summary>
public class AnalogClockSample : SampleBase
{
    private System.Windows.Forms.Timer? _clockTimer;

    public override string Category => "05. 좌표 변환 및 상태 관리 (Transforms & State)";
    public override string Title => "아날로그 시계 (Analog Clock with RotateTransform)";

    public override string Description =>
        "좌표계 원점을 시계 다이얼 중심으로 이동한 후 RotateTransform을 사용하여 시계 눈금 및 시/분/초침을 직관적으로 렌더링합니다.\n\n" +
        "주요 학습 내용:\n" +
        "• 원점 중심 이동: g.TranslateTransform(centerX, centerY)\n" +
        "• 눈금 그리기: 360도를 12등분(30도) 및 60등분(6도)하여 반복 회전\n" +
        "• 바늘 그리기: 각 바늘(시/분/초)의 각도를 계산하여 g.RotateTransform 적용 후 단순 수직선 그리기";

    public override string SourceCode =>
@"// 시계 중심으로 원점 이동
g.TranslateTransform(centerX, centerY);

// 12개 시간 눈금 그리기 (30도씩 회전)
for (int i = 0; i < 12; i++)
{
    g.DrawLine(tickPen, 0, -radius + 5, 0, -radius + 18);
    g.RotateTransform(30); // 시계방향 30도 회전
}

// 초침 그리기 (초 * 6도 회전)
var state = g.Save();
float secAngle = now.Second * 6.0f + now.Millisecond * 0.006f;
g.RotateTransform(secAngle);
g.DrawLine(secPen, 0, 15, 0, -radius + 20); // 수직선 하나만 그으면 회전 적용됨!
g.Restore(state);";

    public override void Activate()
    {
        _clockTimer = new System.Windows.Forms.Timer { Interval = 100 };
        _clockTimer.Tick += (s, e) => Invalidate();
        _clockTimer.Start();
    }

    public override void Deactivate()
    {
        _clockTimer?.Stop();
        _clockTimer?.Dispose();
        _clockTimer = null;
    }

    public override void Render(Graphics g, Rectangle bounds)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using Font titleFont = new Font("Segoe UI", 11, FontStyle.Bold);
        using Font numFont = new Font("Segoe UI", 9, FontStyle.Bold);
        using Brush textBrush = new SolidBrush(Color.FromArgb(40, 40, 40));

        int x = bounds.Left + 40;
        int y = bounds.Top + 25;

        g.DrawString("RotateTransform을 활용한 실시간 아날로그 시계", titleFont, textBrush, x, y);

        int radius = Math.Min(bounds.Width, bounds.Height - 80) / 2 - 20;
        if (radius < 50) radius = 50;

        int cx = bounds.Left + 160;
        int cy = bounds.Top + 160;

        // 시계 테두리 및 배경
        Rectangle dialRect = new Rectangle(cx - radius, cy - radius, radius * 2, radius * 2);
        using (Brush dialBrush = new SolidBrush(Color.FromArgb(248, 249, 250)))
        using (Pen dialPen = new Pen(Color.FromArgb(44, 62, 80), 4))
        {
            g.FillEllipse(dialBrush, dialRect);
            g.DrawEllipse(dialPen, dialRect);
        }

        // 중심 좌표계 이동
        var baseState = g.Save();
        g.TranslateTransform(cx, cy);

        // 눈금 그리기 (60개 분 눈금 및 12개 시 눈금)
        using Pen hourTickPen = new Pen(Color.FromArgb(44, 62, 80), 3);
        using Pen minuteTickPen = new Pen(Color.FromArgb(189, 195, 199), 1.5f);

        for (int i = 0; i < 60; i++)
        {
            if (i % 5 == 0)
                g.DrawLine(hourTickPen, 0, -radius + 4, 0, -radius + 15);
            else
                g.DrawLine(minuteTickPen, 0, -radius + 4, 0, -radius + 10);

            g.RotateTransform(6);
        }

        DateTime now = DateTime.Now;

        // 시침 (1시간 = 30도, 1분당 0.5도)
        var hourState = g.Save();
        float hourAngle = (now.Hour % 12 + now.Minute / 60.0f) * 30.0f;
        g.RotateTransform(hourAngle);
        using (Pen hourHand = new Pen(Color.FromArgb(44, 62, 80), 5) { EndCap = LineCap.Round })
        {
            g.DrawLine(hourHand, 0, 10, 0, -radius * 0.52f);
        }
        g.Restore(hourState);

        // 분침 (1분 = 6도, 1초당 0.1도)
        var minState = g.Save();
        float minAngle = (now.Minute + now.Second / 60.0f) * 6.0f;
        g.RotateTransform(minAngle);
        using (Pen minHand = new Pen(Color.FromArgb(52, 152, 219), 3) { EndCap = LineCap.Round })
        {
            g.DrawLine(minHand, 0, 15, 0, -radius * 0.75f);
        }
        g.Restore(minState);

        // 초침 (1초 = 6도)
        var secState = g.Save();
        float secAngle = (now.Second + now.Millisecond / 1000.0f) * 6.0f;
        g.RotateTransform(secAngle);
        using (Pen secHand = new Pen(Color.FromArgb(231, 76, 60), 1.5f) { EndCap = LineCap.RoundAnchor })
        {
            g.DrawLine(secHand, 0, 20, 0, -radius * 0.85f);
        }
        g.Restore(secState);

        // 중심 캡
        g.FillEllipse(Brushes.White, -5, -5, 10, 10);
        g.DrawEllipse(Pens.Black, -5, -5, 10, 10);

        g.Restore(baseState);

        // 현재 시각 디지털 표시
        using Font digitalFont = new Font("Consolas", 12, FontStyle.Bold);
        g.DrawString(now.ToString("HH:mm:ss.fff"), digitalFont, Brushes.DarkSlateGray, cx - 60, cy + radius + 15);
    }
}

/// <summary>
/// 3. GraphicsState를 활용한 계층적 변환 (태양계 공전/자전 모델)
/// </summary>
public class GraphicsStateSample : SampleBase
{
    private System.Windows.Forms.Timer? _orbitTimer;
    private float _sunAngle = 0;
    private float _earthOrbitAngle = 0;
    private float _moonOrbitAngle = 0;

    public override string Category => "05. 좌표 변환 및 상태 관리 (Transforms & State)";
    public override string Title => "계층적 변환 및 GraphicsState (Solar Orbit Model)";

    public override string Description =>
        "Graphics.Save()와 Graphics.Restore()를 사용하여 변환 상태를 스택(Stack)처럼 쌓고 복원하여 복잡한 부모-자식 계층 변환(태양계 공전/자전)을 모델링합니다.\n\n" +
        "주요 학습 내용:\n" +
        "• GraphicsState state = g.Save(): 현재 좌표계, 클리핑, 품질 설정 등을 스냅샷 저장\n" +
        "• g.Restore(state): 저장했던 변환 상태로 완전히 롤백\n" +
        "• 계층 변환: 태양(부모) 좌표계 → 지구 공전 위치로 이동 → 달 공전 위치로 이동";

    public override string SourceCode =>
@"// 1. 태양 위치
var sunState = g.Save();
g.TranslateTransform(sunX, sunY);
g.RotateTransform(sunAngle);
DrawSun(g);

// 2. 지구 (태양 주위 공전)
g.RotateTransform(earthOrbitAngle);
g.TranslateTransform(earthDistance, 0); // 태양으로부터 일정 거리 이동

var earthState = g.Save();
DrawEarth(g);

// 3. 달 (지구 주위 공전)
g.RotateTransform(moonOrbitAngle);
g.TranslateTransform(moonDistance, 0); // 지구로부터 일정 거리 이동
DrawMoon(g);

g.Restore(earthState); // 달 렌더링 후 지구 좌표계 복원
g.Restore(sunState);   // 지구 렌더링 후 태양 좌표계 복원";

    public override void Activate()
    {
        _orbitTimer = new System.Windows.Forms.Timer { Interval = 30 };
        _orbitTimer.Tick += (s, e) =>
        {
            _sunAngle = (_sunAngle + 0.5f) % 360;
            _earthOrbitAngle = (_earthOrbitAngle + 1.2f) % 360;
            _moonOrbitAngle = (_moonOrbitAngle + 5.0f) % 360;
            Invalidate();
        };
        _orbitTimer.Start();
    }

    public override void Deactivate()
    {
        _orbitTimer?.Stop();
        _orbitTimer?.Dispose();
        _orbitTimer = null;
    }

    public override void Render(Graphics g, Rectangle bounds)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using Font titleFont = new Font("Segoe UI", 11, FontStyle.Bold);
        using Font labelFont = new Font("Segoe UI", 9, FontStyle.Regular);
        using Brush textBrush = new SolidBrush(Color.FromArgb(40, 40, 40));

        int x = bounds.Left + 40;
        int y = bounds.Top + 25;

        g.DrawString("Graphics.Save() / Restore() 계층적 공전/자전 렌더링", titleFont, textBrush, x, y);

        int cx = bounds.Left + bounds.Width / 2;
        int cy = bounds.Top + bounds.Height / 2 + 10;

        // 우주 배경 궤도선
        using (Pen orbitPen = new Pen(Color.FromArgb(210, 220, 230), 1) { DashStyle = DashStyle.Dash })
        {
            g.DrawEllipse(orbitPen, cx - 140, cy - 140, 280, 280);
        }

        // 1. 태양 위치로 이동
        var rootState = g.Save();
        g.TranslateTransform(cx, cy);

        // 태양 렌더링
        using (Brush sunBrush = new SolidBrush(Color.FromArgb(243, 156, 18)))
        {
            g.FillEllipse(sunBrush, -25, -25, 50, 50);
        }
        g.DrawString("태양 (Sun)", labelFont, Brushes.DarkOrange, -28, 30);

        // 2. 지구 궤도 회전 및 이동
        g.RotateTransform(_earthOrbitAngle);
        g.TranslateTransform(140, 0);

        // 지구 궤도 저장
        var earthState = g.Save();

        // 달 궤도선
        using (Pen moonOrbitPen = new Pen(Color.FromArgb(180, 200, 220), 1) { DashStyle = DashStyle.Dot })
        {
            g.DrawEllipse(moonOrbitPen, -35, -35, 70, 70);
        }

        // 지구 렌더링
        using (Brush earthBrush = new SolidBrush(Color.FromArgb(52, 152, 219)))
        {
            g.FillEllipse(earthBrush, -12, -12, 24, 24);
        }
        g.DrawString("지구 (Earth)", labelFont, Brushes.SteelBlue, -30, 16);

        // 3. 달 궤도 회전 및 이동
        g.RotateTransform(_moonOrbitAngle);
        g.TranslateTransform(35, 0);

        // 달 렌더링
        using (Brush moonBrush = new SolidBrush(Color.FromArgb(127, 140, 141)))
        {
            g.FillEllipse(moonBrush, -5, -5, 10, 10);
        }

        // 상태 역순 복원
        g.Restore(earthState);
        g.Restore(rootState);
    }
}
