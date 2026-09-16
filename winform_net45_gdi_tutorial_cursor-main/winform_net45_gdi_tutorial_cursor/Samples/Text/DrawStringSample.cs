using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using winform_net45_gdi_tutorial_cursor.Samples;

namespace winform_net45_gdi_tutorial_cursor.Samples.Text
{
    public class DrawStringSample : IGdiSample
    {
        public string Title
        {
            get { return "DrawString과 Font"; }
        }

        public string Category
        {
            get { return "텍스트"; }
        }

        public string Description
        {
            get { return "글꼴 크기, 스타일, 색으로 DrawString을 호출하는 기본 방법을 보여 줍니다."; }
        }

        public string SourceFileName
        {
            get { return "Text\\DrawStringSample.cs"; }
        }

        public void Draw(Graphics g, Rectangle bounds)
        {
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (Font title = new Font("Segoe UI", 22F, FontStyle.Bold))
            using (SolidBrush titleBrush = new SolidBrush(Color.SteelBlue))
            {
                g.DrawString("GDI+ DrawString", title, titleBrush, bounds.Left + 20, bounds.Top + 16);
            }

            using (Font regular = new Font("Segoe UI", 12F, FontStyle.Regular))
            using (Font italic = new Font("Georgia", 14F, FontStyle.Italic))
            using (Font underline = new Font("Consolas", 12F, FontStyle.Underline))
            using (Font strike = new Font("Segoe UI", 12F, FontStyle.Strikeout | FontStyle.Bold))
            using (SolidBrush black = new SolidBrush(Color.FromArgb(40, 40, 40)))
            using (SolidBrush green = new SolidBrush(Color.SeaGreen))
            using (SolidBrush red = new SolidBrush(Color.Firebrick))
            {
                g.DrawString("일반 Segoe UI 12pt", regular, black, bounds.Left + 20, bounds.Top + 70);
                g.DrawString("Italic Georgia 14pt", italic, green, bounds.Left + 20, bounds.Top + 110);
                g.DrawString("Underline Consolas", underline, black, bounds.Left + 20, bounds.Top + 155);
                g.DrawString("Bold + Strikeout", strike, red, bounds.Left + 20, bounds.Top + 195);
            }

            using (Font boxFont = new Font("Malgun Gothic", 11F))
            using (SolidBrush boxBrush = new SolidBrush(Color.DimGray))
            using (Pen boxPen = new Pen(Color.Silver))
            {
                Rectangle wrapBox = new Rectangle(bounds.Left + 20, bounds.Top + 250, 360, 90);
                g.DrawRectangle(boxPen, wrapBox);
                g.DrawString(
                    "사각형 영역에 DrawString을 넘기면 자동으로 줄바꿈됩니다. 긴 문장도 박스 안에서 흐릅니다.",
                    boxFont,
                    boxBrush,
                    wrapBox);
            }
        }
    }
}
