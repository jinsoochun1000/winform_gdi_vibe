using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GdiTutorial.Infrastructure;

namespace GdiTutorial.Samples
{
    /// <summary>SmoothingMode(안티앨리어싱)에 따라 도형의 경계가 어떻게 달라지는지 비교한다.</summary>
    public sealed class S10_SmoothingModes : SampleControl
    {
        private static readonly SmoothingMode[] Modes =
        {
            SmoothingMode.None, SmoothingMode.HighSpeed, SmoothingMode.AntiAlias, SmoothingMode.HighQuality
        };

        private int _zoom = 100;

        public override string Title
        {
            get { return "10. SmoothingMode 비교"; }
        }

        public override string Description
        {
            get
            {
                return "같은 도형을 SmoothingMode만 다르게 하여 4분할로 그린다.\r\n"
                     + "None/HighSpeed는 계단현상(aliasing)이 보이고, AntiAlias/HighQuality는\r\n"
                     + "경계가 부드럽게 처리되는 대신 연산 비용이 조금 더 든다.\r\n"
                     + "확대 배율을 올려서 경계 픽셀 차이를 더 뚜렷하게 볼 수 있다.";
            }
        }

        protected override void BuildOptions(FlowLayoutPanel options)
        {
            UiHelper.AddTrackBar(options, "확대(%)", 100, 400, _zoom, v => { _zoom = v; Redraw(); });
        }

        protected override void DrawContent(Graphics g, Rectangle bounds)
        {
            g.Clear(Color.White);
            int halfW = bounds.Width / 2;
            int halfH = bounds.Height / 2;

            using (var font = new Font("Consolas", 9F))
            using (var textBrush = new SolidBrush(Color.DimGray))
            {
                for (int i = 0; i < Modes.Length; i++)
                {
                    int col = i % 2;
                    int row = i / 2;
                    var cell = new Rectangle(col * halfW, row * halfH, halfW, halfH);

                    g.DrawString(Modes[i].ToString(), font, textBrush, cell.X + 10, cell.Y + 6);

                    var clipState = g.Save();
                    g.SetClip(cell);
                    g.SmoothingMode = Modes[i];

                    float scale = _zoom / 100f;
                    var t = g.Save();
                    g.TranslateTransform(cell.X + cell.Width / 2f, cell.Y + cell.Height / 2f + 10);
                    g.ScaleTransform(scale, scale);
                    DrawSampleShape(g);
                    g.Restore(t);

                    g.Restore(clipState);
                }

                using (var pen = new Pen(Color.Gainsboro))
                {
                    g.DrawLine(pen, halfW, 0, halfW, bounds.Height);
                    g.DrawLine(pen, 0, halfH, bounds.Width, halfH);
                }
            }
        }

        private static void DrawSampleShape(Graphics g)
        {
            using (var pen = new Pen(Color.SteelBlue, 6))
            {
                g.DrawLine(pen, -70, -40, 70, 40);
            }
            using (var pen = new Pen(Color.IndianRed, 3))
            {
                g.DrawEllipse(pen, -50, -10, 100, 100);
            }
        }

        public override string SourceCode
        {
            get
            {
                return
@"g.SmoothingMode = SmoothingMode.None;        // 가장 빠르지만 계단현상 발생
g.SmoothingMode = SmoothingMode.HighSpeed;   // 성능 우선
g.SmoothingMode = SmoothingMode.AntiAlias;   // 화질 우선(경계 부드럽게)
g.SmoothingMode = SmoothingMode.HighQuality; // 화질 우선(가장 높은 품질)

g.DrawLine(pen, x1, y1, x2, y2);
g.DrawEllipse(pen, rect);";
            }
        }
    }
}
