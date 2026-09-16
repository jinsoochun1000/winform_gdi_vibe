using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GdiTutorial.Infrastructure;

namespace GdiTutorial.Samples
{
    /// <summary>SolidBrush와 HatchBrush의 차이, 그리고 다양한 HatchStyle을 살펴본다.</summary>
    public sealed class S03_Brushes : SampleControl
    {
        private static readonly HatchStyle[] GalleryStyles =
        {
            HatchStyle.Horizontal, HatchStyle.Vertical, HatchStyle.DiagonalCross,
            HatchStyle.Percent50, HatchStyle.Weave, HatchStyle.LargeCheckerBoard
        };

        private HatchStyle _hatchStyle = HatchStyle.DiagonalCross;
        private Color _foreColor = Color.MediumSlateBlue;
        private Color _backColor = Color.White;

        public override string Title
        {
            get { return "03. 브러시 - Solid / Hatch"; }
        }

        public override string Description
        {
            get
            {
                return "Brush는 도형 내부를 채우는 방식을 정의한다.\r\n"
                     + "- SolidBrush: 단색으로 채운다.\r\n"
                     + "- HatchBrush: 전경색/배경색과 패턴(HatchStyle)으로 채운다.\r\n"
                     + "System.Drawing.Drawing2D.HatchStyle 에는 50여 가지 패턴이 정의되어 있다.";
            }
        }

        protected override void BuildOptions(FlowLayoutPanel options)
        {
            UiHelper.AddEnumCombo(options, "HatchStyle", _hatchStyle, v => { _hatchStyle = v; Redraw(); });
            UiHelper.AddColorButton(options, "전경색", _foreColor, v => { _foreColor = v; Redraw(); });
            UiHelper.AddColorButton(options, "배경색", _backColor, v => { _backColor = v; Redraw(); });
        }

        protected override void DrawContent(Graphics g, Rectangle bounds)
        {
            g.Clear(Color.White);
            using (var font = new Font("Consolas", 9F))
            using (var textBrush = new SolidBrush(Color.DimGray))
            {
                // SolidBrush 비교
                g.DrawString("SolidBrush", font, textBrush, 20, 15);
                using (var solid = new SolidBrush(_foreColor))
                {
                    g.FillRectangle(solid, 20, 35, 160, 90);
                }

                // 선택한 HatchBrush
                g.DrawString("HatchBrush (선택한 옵션)", font, textBrush, 200, 15);
                using (var hatch = new HatchBrush(_hatchStyle, _foreColor, _backColor))
                {
                    g.FillRectangle(hatch, 200, 35, 160, 90);
                    g.DrawRectangle(Pens.Gray, 200, 35, 160, 90);
                }

                // 갤러리
                g.DrawString("HatchStyle 갤러리:", font, textBrush, 20, 150);
                int x = 20, y = 175;
                foreach (var style in GalleryStyles)
                {
                    using (var hatch = new HatchBrush(style, Color.SteelBlue, Color.White))
                    {
                        var swatch = new Rectangle(x, y, 110, 80);
                        g.FillRectangle(hatch, swatch);
                        g.DrawRectangle(Pens.Gray, swatch);
                        g.DrawString(style.ToString(), font, textBrush, x, y + 84);
                    }
                    x += 130;
                    if (x + 110 > bounds.Width)
                    {
                        x = 20;
                        y += 115;
                    }
                }
            }
        }

        public override string SourceCode
        {
            get
            {
                return
@"using (var solid = new SolidBrush(color))
{
    g.FillRectangle(solid, rect);
}

using (var hatch = new HatchBrush(HatchStyle.DiagonalCross, foreColor, backColor))
{
    g.FillRectangle(hatch, rect);
}";
            }
        }
    }
}
