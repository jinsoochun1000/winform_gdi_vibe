using System.Drawing;

namespace winform_net45_gdi_tutorial_codex
{
    public static class TextSample
    {
        public static void Draw(Graphics g)
        {
            using (var title = new Font("맑은 고딕", 28, FontStyle.Bold))
            using (var body = new Font("맑은 고딕", 18))
            using (var brush = new SolidBrush(Color.MidnightBlue))
            using (var border = new Pen(Color.LightSlateGray, 2))
            using (var format = new StringFormat())
            {
                g.DrawString("GDI+ 텍스트 그리기", title, brush, 55, 60);
                var bounds = new RectangleF(60, 160, 650, 240);
                g.DrawRectangle(border, bounds.X, bounds.Y, bounds.Width, bounds.Height);
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Center;
                format.Trimming = StringTrimming.EllipsisCharacter;
                g.DrawString("StringFormat으로 가운데 정렬\n영역 너비에 맞춰 텍스트가 줄바꿈됩니다.", body, brush, bounds, format);
            }
        }
    }
}
