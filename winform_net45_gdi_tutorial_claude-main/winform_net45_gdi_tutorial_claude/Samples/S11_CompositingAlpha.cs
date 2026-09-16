using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GdiTutorial.Infrastructure;

namespace GdiTutorial.Samples
{
    /// <summary>알파값(Color.FromArgb)과 CompositingMode를 이용한 합성(블렌딩)을 살펴본다.</summary>
    public sealed class S11_CompositingAlpha : SampleControl
    {
        private int _alpha = 140;
        private CompositingMode _compositingMode = CompositingMode.SourceOver;

        public override string Title
        {
            get { return "11. 합성 모드와 투명도"; }
        }

        public override string Description
        {
            get
            {
                return "Color.FromArgb(alpha, color)로 반투명 색을 만들 수 있다.\r\n"
                     + "왼쪽: 반투명한 R/G/B 원 세 개가 겹치는 부분에서 자연스럽게 색이 섞인다.\r\n"
                     + "오른쪽: CompositingMode 비교.\r\n"
                     + "  - SourceOver: 기존 배경 위에 알파값만큼 섞어서 그린다(일반적인 방식).\r\n"
                     + "  - SourceCopy: 배경을 무시하고 원본 색(알파 포함)으로 덮어써 버린다.";
            }
        }

        protected override void BuildOptions(FlowLayoutPanel options)
        {
            UiHelper.AddTrackBar(options, "알파(0~255)", 0, 255, _alpha, v => { _alpha = v; Redraw(); });
            UiHelper.AddEnumCombo(options, "CompositingMode (오른쪽 사각형)", _compositingMode, v => { _compositingMode = v; Redraw(); });
        }

        protected override void DrawContent(Graphics g, Rectangle bounds)
        {
            g.Clear(Color.White);
            using (var font = new Font("Consolas", 9F))
            using (var textBrush = new SolidBrush(Color.DimGray))
            {
                // 왼쪽: R/G/B 반투명 원 블렌딩
                g.DrawString("반투명 원 3개 블렌딩 (alpha=" + _alpha + ")", font, textBrush, 20, 15);
                int cx = 150, cy = 200, r = 90;
                g.CompositingMode = CompositingMode.SourceOver;
                using (var red = new SolidBrush(Color.FromArgb(_alpha, 255, 0, 0)))
                using (var green = new SolidBrush(Color.FromArgb(_alpha, 0, 200, 0)))
                using (var blue = new SolidBrush(Color.FromArgb(_alpha, 0, 0, 255)))
                {
                    g.FillEllipse(red, cx - r, cy - r / 2, r * 2 - 40, r * 2 - 40);
                    g.FillEllipse(green, cx - r + 70, cy - r / 2, r * 2 - 40, r * 2 - 40);
                    g.FillEllipse(blue, cx - r + 35, cy - r / 2 + 55, r * 2 - 40, r * 2 - 40);
                }

                // 오른쪽: CompositingMode 비교
                g.DrawString("CompositingMode = " + _compositingMode, font, textBrush, 320, 15);
                var bg = new Rectangle(320, 40, 220, 160);
                using (var bgBrush = new LinearGradientBrush(bg, Color.Gold, Color.OrangeRed, 0f))
                {
                    g.CompositingMode = CompositingMode.SourceOver;
                    g.FillRectangle(bgBrush, bg);
                }
                var overlay = new Rectangle(bg.X + 50, bg.Y + 50, 160, 120);
                using (var overlayBrush = new SolidBrush(Color.FromArgb(_alpha, Color.DeepSkyBlue)))
                {
                    g.CompositingMode = _compositingMode;
                    g.FillRectangle(overlayBrush, overlay);
                }
                g.CompositingMode = CompositingMode.SourceOver;
                g.DrawRectangle(Pens.Gray, bg);
            }
        }

        public override string SourceCode
        {
            get
            {
                return
@"// 알파를 포함한 색으로 도형을 그리면 배경과 자연스럽게 섞인다.
using (var brush = new SolidBrush(Color.FromArgb(alpha, 255, 0, 0)))
{
    g.FillEllipse(brush, rect);
}

// CompositingMode로 합성 방식을 바꿀 수 있다.
g.CompositingMode = CompositingMode.SourceOver; // 기본값: 배경과 알파 블렌딩
g.CompositingMode = CompositingMode.SourceCopy; // 배경을 무시하고 그대로 덮어씀
g.FillRectangle(overlayBrush, overlayRect);";
            }
        }
    }
}
