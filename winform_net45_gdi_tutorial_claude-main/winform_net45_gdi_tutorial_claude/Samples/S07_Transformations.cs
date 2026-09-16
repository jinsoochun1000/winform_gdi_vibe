using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GdiTutorial.Infrastructure;

namespace GdiTutorial.Samples
{
    /// <summary>Translate/Rotate/Scale 변환과, 순서가 결과에 미치는 영향을 살펴본다.</summary>
    public sealed class S07_Transformations : SampleControl
    {
        private int _tx;
        private int _ty;
        private int _angle = 30;
        private int _scalePercent = 150;
        private bool _rotateFirst = true;

        public override string Title
        {
            get { return "07. 좌표 변환 (Transform)"; }
        }

        public override string Description
        {
            get
            {
                return "Graphics의 TranslateTransform / RotateTransform / ScaleTransform은\r\n"
                     + "호출한 순서대로 누적 적용된다 (행렬 곱셈이므로 순서가 다르면 결과도 다르다).\r\n"
                     + "회색 'F' 도형은 원본 위치, 파란 'F' 도형은 변환이 적용된 결과다.\r\n"
                     + "'회전 먼저' 옵션으로 Rotate->Translate 순서와 Translate->Rotate 순서를 비교해보자.";
            }
        }

        protected override void BuildOptions(FlowLayoutPanel options)
        {
            UiHelper.AddTrackBar(options, "이동 X", -150, 150, _tx, v => { _tx = v; Redraw(); });
            UiHelper.AddTrackBar(options, "이동 Y", -150, 150, _ty, v => { _ty = v; Redraw(); });
            UiHelper.AddTrackBar(options, "회전 각도", 0, 360, _angle, v => { _angle = v; Redraw(); });
            UiHelper.AddTrackBar(options, "크기(%)", 10, 300, _scalePercent, v => { _scalePercent = v; Redraw(); });
            UiHelper.AddCheckBox(options, "회전 먼저 적용 (Rotate -> Translate)", _rotateFirst, v => { _rotateFirst = v; Redraw(); });
        }

        protected override void DrawContent(Graphics g, Rectangle bounds)
        {
            g.Clear(Color.White);
            int cx = bounds.Width / 2;
            int cy = bounds.Height / 2;

            // 기준 좌표축
            using (var axisPen = new Pen(Color.LightGray, 1))
            {
                g.DrawLine(axisPen, 0, cy, bounds.Width, cy);
                g.DrawLine(axisPen, cx, 0, cx, bounds.Height);
            }

            // 원본 위치의 회색 F (변환 없음, 원점 = 중앙)
            var origin = g.Save();
            g.TranslateTransform(cx, cy);
            DrawFShape(g, Brushes.LightGray, Color.Gainsboro);
            g.Restore(origin);

            // 변환이 적용된 파란 F
            var state = g.Save();
            g.TranslateTransform(cx, cy);
            if (_rotateFirst)
            {
                g.RotateTransform(_angle);
                g.TranslateTransform(_tx, _ty);
            }
            else
            {
                g.TranslateTransform(_tx, _ty);
                g.RotateTransform(_angle);
            }
            g.ScaleTransform(_scalePercent / 100f, _scalePercent / 100f);
            DrawFShape(g, Brushes.SteelBlue, Color.MidnightBlue);
            g.Restore(state);
        }

        /// <summary>비대칭 모양(F)을 그려서 회전/스케일 방향을 눈으로 확인할 수 있게 한다. 로컬 원점은 (0,0).</summary>
        private static void DrawFShape(Graphics g, Brush fill, Color outline)
        {
            using (var pen = new Pen(outline, 2))
            {
                var path = new GraphicsPath();
                path.AddRectangle(new Rectangle(-40, -50, 16, 100));   // 세로 기둥
                path.AddRectangle(new Rectangle(-40, -50, 60, 16));    // 위쪽 가로
                path.AddRectangle(new Rectangle(-40, -10, 45, 16));    // 중간 가로
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
                g.FillEllipse(Brushes.Crimson, -4, -66, 8, 8); // 위쪽 방향 표시점
            }
        }

        public override string SourceCode
        {
            get
            {
                return
@"var state = g.Save();

g.TranslateTransform(originX, originY);

// 순서가 결과를 바꾼다: Rotate->Translate 는 '자기 축 기준 공전',
// Translate->Rotate 는 '이동한 자리에서 제자리 회전'이 된다.
g.RotateTransform(angle);
g.TranslateTransform(tx, ty);
g.ScaleTransform(scale, scale);

DrawShape(g);

g.Restore(state); // 이후 그리기에 영향이 없도록 변환을 원복";
            }
        }
    }
}
