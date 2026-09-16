using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using GdiTutorial.Infrastructure;

namespace GdiTutorial.Samples
{
    /// <summary>글꼴, 스타일, TextRenderingHint, StringFormat 정렬을 살펴본다.</summary>
    public sealed class S05_Text : SampleControl
    {
        private int _fontSize = 28;
        private bool _bold;
        private bool _italic;
        private TextRenderingHint _hint = TextRenderingHint.AntiAliasGridFit;
        private StringAlignment _alignment = StringAlignment.Near;

        public override string Title
        {
            get { return "05. 텍스트 렌더링"; }
        }

        public override string Description
        {
            get
            {
                return "DrawString으로 텍스트를 그릴 때 결과에 영향을 주는 요소들이다.\r\n"
                     + "- Font의 크기/굵게/기울임\r\n"
                     + "- Graphics.TextRenderingHint: 문자 외곽선의 안티앨리어싱 방식\r\n"
                     + "- StringFormat.Alignment: 사각형 영역 안에서 텍스트의 수평 정렬";
            }
        }

        protected override void BuildOptions(FlowLayoutPanel options)
        {
            UiHelper.AddTrackBar(options, "글꼴 크기", 8, 72, _fontSize, v => { _fontSize = v; Redraw(); });
            UiHelper.AddCheckBox(options, "Bold", _bold, v => { _bold = v; Redraw(); });
            UiHelper.AddCheckBox(options, "Italic", _italic, v => { _italic = v; Redraw(); });
            UiHelper.AddEnumCombo(options, "TextRenderingHint", _hint, v => { _hint = v; Redraw(); });
            UiHelper.AddEnumCombo(options, "정렬(Alignment)", _alignment, v => { _alignment = v; Redraw(); });
        }

        protected override void DrawContent(Graphics g, Rectangle bounds)
        {
            g.Clear(Color.White);
            g.TextRenderingHint = _hint;

            var style = FontStyle.Regular;
            if (_bold) style |= FontStyle.Bold;
            if (_italic) style |= FontStyle.Italic;

            using (var infoFont = new Font("Consolas", 9F))
            using (var textBrush = new SolidBrush(Color.DimGray))
            {
                g.TextRenderingHint = TextRenderingHint.SystemDefault;
                g.DrawString("샘플 문자열을 TextRenderingHint = " + _hint + " 로 렌더링:", infoFont, textBrush, 20, 15);
            }

            using (var font = new Font("맑은 고딕", _fontSize, style, GraphicsUnit.Point))
            using (var brush = new SolidBrush(Color.MidnightBlue))
            {
                g.TextRenderingHint = _hint;
                g.DrawString("GDI+ 텍스트 Aa123", font, brush, 20, 45);
            }

            // 정렬 비교용 박스 3개 (Near / Center / Far)
            using (var infoFont = new Font("Consolas", 9F))
            using (var textBrush = new SolidBrush(Color.DimGray))
            using (var boxFont = new Font("맑은 고딕", 14F))
            using (var boxBrush = new SolidBrush(Color.SeaGreen))
            {
                g.TextRenderingHint = TextRenderingHint.SystemDefault;
                g.DrawString("StringFormat.Alignment = " + _alignment + " (박스 안 텍스트 위치)", infoFont, textBrush, 20, 150);

                var box = new Rectangle(20, 175, bounds.Width - 40, 60);
                g.DrawRectangle(Pens.Gray, box);

                g.TextRenderingHint = _hint;
                using (var format = new StringFormat { Alignment = _alignment, LineAlignment = StringAlignment.Center })
                {
                    g.DrawString("Hello, GDI+!", boxFont, boxBrush, box, format);
                }
            }
        }

        public override string SourceCode
        {
            get
            {
                return
@"g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

var style = FontStyle.Regular;
if (bold)   style |= FontStyle.Bold;
if (italic) style |= FontStyle.Italic;

using (var font = new Font(""맑은 고딕"", fontSize, style, GraphicsUnit.Point))
using (var brush = new SolidBrush(Color.MidnightBlue))
{
    g.DrawString(""GDI+ 텍스트 Aa123"", font, brush, x, y);
}

// 사각형 영역 안에서 정렬하려면 StringFormat을 사용한다.
using (var format = new StringFormat { Alignment = StringAlignment.Center })
{
    g.DrawString(text, font, brush, boxRect, format);
}";
            }
        }
    }
}
