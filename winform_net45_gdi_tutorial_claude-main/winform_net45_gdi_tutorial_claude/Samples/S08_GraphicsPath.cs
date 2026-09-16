using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GdiTutorial.Infrastructure;

namespace GdiTutorial.Samples
{
    public enum PathKind
    {
        ClosedCurve,
        Bezier,
        TextOutline,
        CombinedFigures
    }

    /// <summary>GraphicsPath로 곡선/텍스트 외곽선/복합 도형을 구성하고 채우기 규칙(FillMode)을 살펴본다.</summary>
    public sealed class S08_GraphicsPath : SampleControl
    {
        private PathKind _kind = PathKind.ClosedCurve;
        private FillMode _fillMode = FillMode.Alternate;

        public override string Title
        {
            get { return "08. GraphicsPath"; }
        }

        public override string Description
        {
            get
            {
                return "GraphicsPath는 여러 개의 선/곡선/도형을 하나의 경로로 모아\r\n"
                     + "한 번에 채우거나(Fill), 윤곽선을 그리거나(Draw), 클리핑에 사용할 수 있다.\r\n"
                     + "'복합 도형'을 선택하면 겹치는 두 원에 FillMode(Alternate/Winding)가\r\n"
                     + "어떻게 다르게 적용되는지 비교할 수 있다.";
            }
        }

        protected override void BuildOptions(FlowLayoutPanel options)
        {
            UiHelper.AddEnumCombo(options, "경로 종류", _kind, v => { _kind = v; Redraw(); });
            UiHelper.AddEnumCombo(options, "FillMode (복합 도형에만 적용)", _fillMode, v => { _fillMode = v; Redraw(); });
        }

        protected override void DrawContent(Graphics g, Rectangle bounds)
        {
            g.Clear(Color.White);
            switch (_kind)
            {
                case PathKind.ClosedCurve:
                    DrawClosedCurve(g, bounds);
                    break;
                case PathKind.Bezier:
                    DrawBezier(g, bounds);
                    break;
                case PathKind.TextOutline:
                    DrawTextOutline(g, bounds);
                    break;
                case PathKind.CombinedFigures:
                    DrawCombinedFigures(g, bounds);
                    break;
            }
        }

        private static void DrawClosedCurve(Graphics g, Rectangle bounds)
        {
            int cx = bounds.Width / 2, cy = bounds.Height / 2 + 20;
            var points = new[]
            {
                new Point(cx - 150, cy - 40), new Point(cx - 60, cy - 120), new Point(cx + 60, cy - 100),
                new Point(cx + 150, cy - 10), new Point(cx + 80, cy + 100), new Point(cx - 80, cy + 90)
            };
            using (var path = new GraphicsPath())
            {
                path.AddClosedCurve(points, 0.5f); // tension: 곡률
                using (var brush = new SolidBrush(Color.FromArgb(120, Color.MediumSeaGreen)))
                using (var pen = new Pen(Color.SeaGreen, 3))
                {
                    g.FillPath(brush, path);
                    g.DrawPath(pen, path);
                }
            }
            foreach (var p in points)
            {
                g.FillEllipse(Brushes.SeaGreen, p.X - 3, p.Y - 3, 6, 6);
            }
        }

        private static void DrawBezier(Graphics g, Rectangle bounds)
        {
            var p0 = new Point(60, bounds.Height - 60);
            var p1 = new Point(160, 60);
            var p2 = new Point(bounds.Width - 160, bounds.Height - 60);
            var p3 = new Point(bounds.Width - 60, 60);

            using (var guide = new Pen(Color.LightGray, 1) { DashStyle = DashStyle.Dash })
            {
                g.DrawLine(guide, p0, p1);
                g.DrawLine(guide, p2, p3);
            }
            using (var path = new GraphicsPath())
            using (var pen = new Pen(Color.DarkOrange, 3))
            {
                path.AddBezier(p0, p1, p2, p3);
                g.DrawPath(pen, path);
            }
            foreach (var p in new[] { p0, p1, p2, p3 })
            {
                g.FillEllipse(Brushes.DarkOrange, p.X - 4, p.Y - 4, 8, 8);
            }
        }

        private static void DrawTextOutline(Graphics g, Rectangle bounds)
        {
            using (var path = new GraphicsPath())
            using (var format = new StringFormat())
            {
                path.AddString("GDI+", new FontFamily("Arial"), (int)FontStyle.Bold, 90f,
                    new Point(30, bounds.Height / 2 - 70), format);

                using (var brush = new LinearGradientBrush(bounds, Color.MediumVioletRed, Color.DarkSlateBlue, 30f))
                using (var pen = new Pen(Color.Black, 1.5f))
                {
                    g.FillPath(brush, path);
                    g.DrawPath(pen, path);
                }
            }
        }

        private void DrawCombinedFigures(Graphics g, Rectangle bounds)
        {
            int cx = bounds.Width / 2, cy = bounds.Height / 2;
            using (var path = new GraphicsPath())
            {
                path.FillMode = _fillMode;
                path.AddEllipse(cx - 140, cy - 80, 200, 200);
                path.AddEllipse(cx - 60, cy - 80, 200, 200);

                using (var brush = new SolidBrush(Color.FromArgb(200, Color.CornflowerBlue)))
                using (var pen = new Pen(Color.RoyalBlue, 2))
                {
                    g.FillPath(brush, path);
                    g.DrawPath(pen, path);
                }
            }
        }

        public override string SourceCode
        {
            get
            {
                return
@"// 곡선: 지정한 점들을 부드럽게 통과하는 닫힌 곡선
path.AddClosedCurve(points, tension);

// 3차 베지어 곡선: 시작점, 두 제어점, 끝점
path.AddBezier(p0, controlA, controlB, p3);

// 텍스트를 채울 수 있는 벡터 외곽선으로 변환
path.AddString(""GDI+"", fontFamily, (int)FontStyle.Bold, emSize, point, format);

// 겹치는 두 도형을 한 경로에 추가하고, 채우기 규칙을 지정
path.FillMode = FillMode.Alternate; // 홀짝 규칙 -> 겹친 부분이 뚫림
path.FillMode = FillMode.Winding;   // 방향 규칙 -> 겹친 부분도 채워짐
path.AddEllipse(rectA);
path.AddEllipse(rectB);
g.FillPath(brush, path);";
            }
        }
    }
}
