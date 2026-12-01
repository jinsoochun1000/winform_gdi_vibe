using System.Drawing;
using System.Windows.Forms;
using GdiTutorial.Infrastructure;

namespace GdiTutorial.Samples
{
    /// <summary>Timer로 애니메이션을 그리면서 더블 버퍼링 유무에 따른 깜빡임 차이를 비교한다.</summary>
    public sealed class S12_DoubleBufferAnimation : SampleControl
    {
        private readonly Timer _timer;
        private double _x = 60, _y = 60;
        private double _vx = 240, _vy = 180; // pixel/sec 기준
        private int _speedPercent = 100;
        private bool _doubleBuffered = true;

        public S12_DoubleBufferAnimation()
        {
            _timer = new Timer { Interval = 16 };
            _timer.Tick += OnTick;
            _timer.Start();
        }

        public override string Title
        {
            get { return "12. 애니메이션과 더블 버퍼링"; }
        }

        public override string Description
        {
            get
            {
                return "Timer로 주기적으로 Invalidate()를 호출해 애니메이션을 구현한다.\r\n"
                     + "더블 버퍼링을 끄면(체크 해제) 매 프레임마다 배경을 지우고(erase) 다시 그리는\r\n"
                     + "과정이 화면에 그대로 노출되어 공이 깜빡이는 것을 볼 수 있다.\r\n"
                     + "더블 버퍼링을 켜면 화면 밖 메모리에 먼저 그린 뒤 한 번에 화면에 옮기므로 깜빡임이 없다.";
            }
        }

        protected override void BuildOptions(FlowLayoutPanel options)
        {
            UiHelper.AddCheckBox(options, "더블 버퍼링 사용", _doubleBuffered, v =>
            {
                _doubleBuffered = v;
                Canvas.SetDoubleBuffered(v);
            });
            UiHelper.AddTrackBar(options, "속도(%)", 10, 300, _speedPercent, v => { _speedPercent = v; });
        }

        private void OnTick(object sender, System.EventArgs e)
        {
            var bounds = Canvas.ClientRectangle;
            if (bounds.Width < 40 || bounds.Height < 40)
            {
                return;
            }

            double dt = _timer.Interval / 1000.0 * (_speedPercent / 100.0);
            _x += _vx * dt;
            _y += _vy * dt;

            const int ballSize = 36;
            if (_x < 0) { _x = 0; _vx = -_vx; }
            if (_y < 0) { _y = 0; _vy = -_vy; }
            if (_x > bounds.Width - ballSize) { _x = bounds.Width - ballSize; _vx = -_vx; }
            if (_y > bounds.Height - ballSize) { _y = bounds.Height - ballSize; _vy = -_vy; }

            Redraw();
        }

        protected override void DrawContent(Graphics g, Rectangle bounds)
        {
            g.Clear(Color.White);
            using (var font = new Font("Consolas", 9F))
            using (var textBrush = new SolidBrush(Color.DimGray))
            {
                g.DrawString(_doubleBuffered ? "더블 버퍼링: 켜짐 (부드러움)" : "더블 버퍼링: 꺼짐 (깜빡임 발생)",
                    font, textBrush, 12, 10);
            }

            using (var brush = new SolidBrush(Color.Crimson))
            {
                g.FillEllipse(brush, (float)_x, (float)_y, 36, 36);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _timer.Stop();
                _timer.Dispose();
            }
            base.Dispose(disposing);
        }

        public override string SourceCode
        {
            get
            {
                return
@"// 생성자: 주기적으로 화면을 다시 그리도록 타이머를 건다.
timer.Interval = 16; // 대략 60fps
timer.Tick += (s, e) =>
{
    x += vx * dt;
    y += vy * dt;
    canvas.Invalidate();   // Paint 이벤트를 다시 발생시킨다
};

// 더블 버퍼링 On/Off (Panel의 ControlStyles)
SetStyle(ControlStyles.AllPaintingInWmPaint
         | ControlStyles.OptimizedDoubleBuffer, enabled);";
            }
        }
    }
}
