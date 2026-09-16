using System.Drawing;
using System.Drawing.Drawing2D;

namespace winform_net45_gdi_tutorial_codex
{
    public static class BrushesSample
    {
        public static void Draw(Graphics g)
        {
            using (var solid = new SolidBrush(Color.Coral))
                g.FillRectangle(solid, 60, 60, 300, 160);
            using (var hatch = new HatchBrush(HatchStyle.DiagonalCross, Color.Teal, Color.Honeydew))
                g.FillRectangle(hatch, 410, 60, 300, 160);
            var area = new Rectangle(60, 280, 650, 160);
            using (var gradient = new LinearGradientBrush(area, Color.RoyalBlue, Color.Gold, 0f))
                g.FillRectangle(gradient, area);
            // 알파 0은 완전 투명, 255는 완전 불투명입니다.
            using (var transparent = new SolidBrush(Color.FromArgb(130, Color.Crimson)))
                g.FillEllipse(transparent, 290, 180, 220, 280);
        }
    }
}
