using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GdiTutorial.Infrastructure;

namespace GdiTutorial.Samples
{
    /// <summary>LinearGradientBrush와 PathGradientBrush로 그라데이션을 그려본다.</summary>
    public sealed class S04_GradientBrushes : SampleControl
    {
        private int _angle = 30;
        private Color _color1 = Color.OrangeRed;
        private Color _color2 = Color.Gold;
        private WrapMode _wrapMode = WrapMode.Tile;

        public override string Title
        {
            get { return "04. 그라데이션 브러시"; }
        }

        public override string Description
        {
            get
            {
                return "그라데이션(점진적 색 변화)을 표현하는 두 가지 브러시를 비교한다.\r\n"
                     + "- LinearGradientBrush: 직선 방향으로 두 색이 섞인다. 각도를 지정할 수 있다.\r\n"
                     + "- PathGradientBrush: 경로(여기서는 타원) 중심에서 바깥으로 방사형으로 퍼진다.\r\n"
                     + "브러시 영역보다 채울 영역이 크면 WrapMode에 따라 타일처럼 반복된다.";
            }
        }

        protected override void BuildOptions(FlowLayoutPanel options)
        {
            UiHelper.AddTrackBar(options, "선형 그라데이션 각도", 0, 360, _angle, v => { _angle = v; Redraw(); });
            UiHelper.AddColorButton(options, "색상 1", _color1, v => { _color1 = v; Redraw(); });
            UiHelper.AddColorButton(options, "색상 2", _color2, v => { _color2 = v; Redraw(); });
            UiHelper.AddEnumCombo(options, "WrapMode", _wrapMode, v => { _wrapMode = v; Redraw(); });
        }

        protected override void DrawContent(Graphics g, Rectangle bounds)
        {
            g.Clear(Color.White);
            using (var font = new Font("Consolas", 9F))
            using (var textBrush = new SolidBrush(Color.DimGray))
            {
                // 1) 선형 그라데이션 (지정한 영역 전체를 하나의 그라데이션으로)
                g.DrawString("LinearGradientBrush (각도 " + _angle + "도)", font, textBrush, 20, 15);
                var linearRect = new Rectangle(20, 35, 220, 140);
                using (var brush = new LinearGradientBrush(linearRect, _color1, _color2, _angle, true))
                {
                    g.FillRectangle(brush, linearRect);
                }

                // 2) 방사형(Path) 그라데이션
                g.DrawString("PathGradientBrush (방사형)", font, textBrush, 270, 15);
                var pathRect = new Rectangle(270, 35, 220, 140);
                using (var path = new GraphicsPath())
                {
                    path.AddEllipse(pathRect);
                    using (var brush = new PathGradientBrush(path))
                    {
                        brush.CenterColor = _color2;
                        brush.SurroundColors = new[] { _color1 };
                        g.FillPath(brush, path);
                    }
                }

                // 3) WrapMode 비교: 작은 브러시를 큰 영역에 반복
                g.DrawString("WrapMode = " + _wrapMode + " (작은 브러시를 큰 영역에 채움)", font, textBrush, 20, 200);
                var tileArea = new Rectangle(20, 220, 470, 120);
                var smallBrushRect = new Rectangle(0, 0, 60, 60);
                using (var brush = new LinearGradientBrush(smallBrushRect, _color1, _color2, 45f))
                {
                    brush.WrapMode = _wrapMode;
                    g.FillRectangle(brush, tileArea);
                }
                g.DrawRectangle(Pens.Gray, tileArea);
            }
        }

        public override string SourceCode
        {
            get
            {
                return
@"// 선형 그라데이션: 지정한 사각형을 두 색으로, 각도만큼 회전시켜 채운다.
using (var brush = new LinearGradientBrush(rect, color1, color2, angleDegrees, true))
{
    g.FillRectangle(brush, rect);
}

// 방사형(Path) 그라데이션: 경로의 중심색과 둘레색을 지정한다.
using (var path = new GraphicsPath())
{
    path.AddEllipse(rect);
    using (var brush = new PathGradientBrush(path))
    {
        brush.CenterColor = centerColor;
        brush.SurroundColors = new[] { edgeColor };
        g.FillPath(brush, path);
    }
}

// 브러시 영역보다 채울 영역이 크면 WrapMode대로 반복된다.
brush.WrapMode = WrapMode.Tile; // Tile, TileFlipX, TileFlipY, TileFlipXY, Clamp";
            }
        }
    }
}
