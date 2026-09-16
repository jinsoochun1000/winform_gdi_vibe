using System.Drawing;
using System.Drawing.Drawing2D;

namespace winform_net45_gdi_tutorial_codex
{
    public static class Paths
    {
        public static void Draw(Graphics g)
        {
            using (var path = new GraphicsPath())
            using (var pen = new Pen(Color.DarkViolet, 4))
            using (var fill = new SolidBrush(Color.FromArgb(80, Color.MediumPurple)))
            {
                // 시작점, 제어점 두 개, 끝점으로 3차 베지어 곡선을 만듭니다.
                path.AddBezier(70, 260, 170, 20, 530, 20, 710, 260);
                path.AddBezier(710, 260, 580, 490, 200, 490, 70, 260);
                path.CloseFigure();
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
                using (var guide = new Pen(Color.Silver, 1))
                {
                    guide.DashStyle = DashStyle.Dash;
                    g.DrawLines(guide, new[] { new Point(70, 260), new Point(170, 20), new Point(530, 20), new Point(710, 260) });
                }
            }
        }
    }
}
