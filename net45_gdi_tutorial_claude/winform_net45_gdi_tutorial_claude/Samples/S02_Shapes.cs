using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GdiTutorial.Infrastructure;

namespace GdiTutorial.Samples
{
    public enum BasicShape
    {
        Rectangle,
        RoundedRectangle,
        Ellipse,
        Polygon,
        Pie,
        Arc
    }

    /// <summary>Graphics의 기본 도형 그리기 메서드(Fill*/Draw*)를 비교해본다.</summary>
    public sealed class S02_Shapes : SampleControl
    {
        private BasicShape _shape = BasicShape.Rectangle;
        private bool _fill = true;
        private Color _color = Color.CornflowerBlue;

        public override string Title
        {
            get { return "02. 기본 도형 (Shapes)"; }
        }

        public override string Description
        {
            get
            {
                return "Graphics 클래스의 도형 그리기 메서드를 비교한다.\r\n"
                     + "채우기(Fill*)는 Brush를, 윤곽선(Draw*)은 Pen을 인자로 받는다.\r\n"
                     + "둥근 사각형은 기본 제공 메서드가 없어 GraphicsPath로 직접 만든다.";
            }
        }

        protected override void BuildOptions(FlowLayoutPanel options)
        {
            UiHelper.AddEnumCombo(options, "도형", _shape, v => { _shape = v; Redraw(); });
            UiHelper.AddCheckBox(options, "채우기(Fill)", _fill, v => { _fill = v; Redraw(); });
            UiHelper.AddColorButton(options, "색상", _color, v => { _color = v; Redraw(); });
        }

        protected override void DrawContent(Graphics g, Rectangle bounds)
        {
            g.Clear(Color.White);

            var rect = new Rectangle(60, 60, bounds.Width - 120, bounds.Height - 120);
            if (rect.Width < 10 || rect.Height < 10)
            {
                return;
            }

            using (var brush = new SolidBrush(_color))
            using (var pen = new Pen(_color, 4))
            {
                switch (_shape)
                {
                    case BasicShape.Rectangle:
                        if (_fill) g.FillRectangle(brush, rect); else g.DrawRectangle(pen, rect);
                        break;

                    case BasicShape.RoundedRectangle:
                        using (var path = CreateRoundedRect(rect, 30))
                        {
                            if (_fill) g.FillPath(brush, path); else g.DrawPath(pen, path);
                        }
                        break;

                    case BasicShape.Ellipse:
                        if (_fill) g.FillEllipse(brush, rect); else g.DrawEllipse(pen, rect);
                        break;

                    case BasicShape.Polygon:
                        var star = CreateStar(rect, 5);
                        if (_fill) g.FillPolygon(brush, star); else g.DrawPolygon(pen, star);
                        break;

                    case BasicShape.Pie:
                        if (_fill) g.FillPie(brush, rect, -90, 270); else g.DrawPie(pen, rect, -90, 270);
                        break;

                    case BasicShape.Arc:
                        // Arc는 Fill 개념이 없어 항상 윤곽선으로 그린다.
                        g.DrawArc(pen, rect, -200, 220);
                        break;
                }
            }
        }

        private static GraphicsPath CreateRoundedRect(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static PointF[] CreateStar(Rectangle rect, int points)
        {
            var center = new PointF(rect.X + rect.Width / 2f, rect.Y + rect.Height / 2f);
            float outerR = System.Math.Min(rect.Width, rect.Height) / 2f;
            float innerR = outerR * 0.45f;
            int total = points * 2;
            var pts = new PointF[total];
            double step = System.Math.PI / points;
            double angle = -System.Math.PI / 2;

            for (int i = 0; i < total; i++)
            {
                float r = (i % 2 == 0) ? outerR : innerR;
                pts[i] = new PointF(
                    center.X + (float)(r * System.Math.Cos(angle)),
                    center.Y + (float)(r * System.Math.Sin(angle)));
                angle += step;
            }
            return pts;
        }

        public override string SourceCode
        {
            get
            {
                return
@"// 채우기는 Brush, 윤곽선은 Pen을 사용한다.
g.FillRectangle(brush, rect);
g.DrawRectangle(pen, rect);

g.FillEllipse(brush, rect);
g.DrawEllipse(pen, rect);

g.FillPolygon(brush, points);
g.DrawPolygon(pen, points);

g.FillPie(brush, rect, startAngle, sweepAngle);
g.DrawArc(pen, rect, startAngle, sweepAngle);

// 둥근 사각형은 기본 메서드가 없으므로 GraphicsPath로 구성한다.
var path = new GraphicsPath();
path.AddArc(x, y, d, d, 180, 90);
path.AddArc(right - d, y, d, d, 270, 90);
path.AddArc(right - d, bottom - d, d, d, 0, 90);
path.AddArc(x, bottom - d, d, d, 90, 90);
path.CloseFigure();
g.FillPath(brush, path);";
            }
        }
    }
}
