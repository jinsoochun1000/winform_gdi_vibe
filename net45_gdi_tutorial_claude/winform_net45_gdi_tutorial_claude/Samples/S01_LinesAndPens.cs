using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GdiTutorial.Infrastructure;

namespace GdiTutorial.Samples
{
    /// <summary>Pen의 두께, DashStyle, LineCap, LineJoin을 조절해보며 선 그리기를 학습한다.</summary>
    public sealed class S01_LinesAndPens : SampleControl
    {
        private int _penWidth = 4;
        private DashStyle _dashStyle = DashStyle.Solid;
        private LineCap _cap = LineCap.Round;
        private LineJoin _join = LineJoin.Miter;
        private bool _antiAlias = true;

        public override string Title
        {
            get { return "01. 선과 펜 (Lines & Pens)"; }
        }

        public override string Description
        {
            get
            {
                return "Pen 객체로 선을 그릴 때 조절할 수 있는 속성들을 보여준다.\r\n"
                     + "- Width: 선의 두께\r\n"
                     + "- DashStyle: 실선/점선/파선 패턴\r\n"
                     + "- StartCap/EndCap: 선 끝 모양 (Flat/Round/Square/Triangle 등)\r\n"
                     + "- LineJoin: 꺾이는 지점(코너)의 처리 방식 (Miter/Round/Bevel)";
            }
        }

        protected override SmoothingMode DefaultSmoothingMode
        {
            get { return _antiAlias ? SmoothingMode.AntiAlias : SmoothingMode.None; }
        }

        protected override void BuildOptions(FlowLayoutPanel options)
        {
            UiHelper.AddTrackBar(options, "Pen 두께", 1, 30, _penWidth, v => { _penWidth = v; Redraw(); });
            UiHelper.AddEnumCombo(options, "DashStyle", _dashStyle, v => { _dashStyle = v; Redraw(); });
            UiHelper.AddEnumCombo(options, "LineCap", _cap, v => { _cap = v; Redraw(); });
            UiHelper.AddEnumCombo(options, "LineJoin", _join, v => { _join = v; Redraw(); });
            UiHelper.AddCheckBox(options, "Anti-Alias", _antiAlias, v => { _antiAlias = v; Redraw(); });
        }

        protected override void DrawContent(Graphics g, Rectangle bounds)
        {
            g.Clear(Color.White);
            using (var font = new Font("Consolas", 9F))
            using (var textBrush = new SolidBrush(Color.DimGray))
            {
                // 1) 옵션이 그대로 반영되는 기본 선
                g.DrawString("현재 옵션이 적용된 선:", font, textBrush, 20, 20);
                using (var pen = new Pen(Color.SteelBlue, _penWidth))
                {
                    pen.DashStyle = _dashStyle;
                    pen.StartCap = _cap;
                    pen.EndCap = _cap;
                    g.DrawLine(pen, 60, 70, bounds.Width - 60, 70);
                }

                // 2) LineCap 비교 (Flat / Round / Square)
                g.DrawString("LineCap 비교 (Flat / Round / Square):", font, textBrush, 20, 130);
                DrawCapSample(g, "Flat", LineCap.Flat, 60, 170);
                DrawCapSample(g, "Round", LineCap.Round, 60, 210);
                DrawCapSample(g, "Square", LineCap.Square, 60, 250);

                // 3) LineJoin 비교 (꺾인 선)
                g.DrawString("LineJoin 이 적용된 꺾은선 (현재 옵션):", font, textBrush, 20, 310);
                using (var pen = new Pen(Color.IndianRed, _penWidth))
                {
                    pen.LineJoin = _join;
                    Point[] pts =
                    {
                        new Point(60, 420),
                        new Point(160, 340),
                        new Point(260, 420),
                        new Point(360, 340),
                        new Point(460, 420)
                    };
                    g.DrawLines(pen, pts);
                }
            }
        }

        private static void DrawCapSample(Graphics g, string label, LineCap cap, int x, int y)
        {
            using (var pen = new Pen(Color.SeaGreen, 12) { StartCap = cap, EndCap = cap })
            {
                g.DrawLine(pen, x, y, x + 160, y);
            }
            using (var font = new Font("Consolas", 8.5F))
            using (var brush = new SolidBrush(Color.Black))
            {
                g.DrawString(label, font, brush, x + 175, y - 8);
            }
        }

        public override string SourceCode
        {
            get
            {
                return
@"using (var pen = new Pen(Color.SteelBlue, penWidth))
{
    pen.DashStyle = dashStyle;   // Solid, Dash, Dot, DashDot, DashDotDot, Custom
    pen.StartCap  = cap;         // Flat, Round, Square, Triangle, ...
    pen.EndCap    = cap;
    g.DrawLine(pen, x1, y1, x2, y2);
}

// 꺾인 선의 코너 처리는 LineJoin 으로 지정한다.
using (var pen = new Pen(Color.IndianRed, penWidth))
{
    pen.LineJoin = lineJoin;     // Miter, Round, Bevel
    g.DrawLines(pen, points);
}";
            }
        }
    }
}
