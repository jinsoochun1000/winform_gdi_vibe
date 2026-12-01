using System.Drawing;

namespace winform_net45_gdi_tutorial_codex
{
    public static class Shapes
    {
        public static void Draw(Graphics g)
        {
            // Paint 이벤트가 제공하는 Graphics는 Dispose하지 않습니다.
            // 직접 생성한 Pen, Brush 등은 using으로 해제합니다.
            using (var pen = new Pen(Color.RoyalBlue, 4))
            {
                g.DrawLine(pen, 60, 60, 730, 90);
                g.DrawRectangle(pen, 60, 140, 260, 130);
                g.DrawEllipse(pen, 410, 140, 300, 130);
                g.DrawArc(pen, 60, 320, 260, 140, 20, 280);
                g.DrawPolygon(pen, new[] { new Point(540, 310), new Point(710, 450), new Point(390, 450) });
            }
        }
    }
}
