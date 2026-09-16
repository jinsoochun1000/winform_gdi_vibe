using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GdiTutorial.Infrastructure
{
    /// <summary>
    /// 더블 버퍼링이 적용된 Panel. 깜빡임(flicker) 없이 매 프레임을 다시 그릴 수 있다.
    /// </summary>
    public class BufferedPanel : Panel
    {
        public BufferedPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint
                     | ControlStyles.UserPaint
                     | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.ResizeRedraw, true);
        }

        /// <summary>더블 버퍼링을 켜고 끌 수 있게 한다 (깜빡임 비교 데모용).</summary>
        public void SetDoubleBuffered(bool enabled)
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, enabled);
            Invalidate();
        }
    }

    /// <summary>
    /// 모든 GDI+ 샘플이 상속하는 기본 클래스.
    /// 위쪽(또는 아래쪽)에는 파라미터를 조절하는 옵션 컨트롤이, 나머지 영역에는 실제 그림이 그려진다.
    /// 화면에 그려지는 내용과 SourceCode 로 보여주는 코드가 최대한 일치하도록 작성한다.
    /// </summary>
    public abstract class SampleControl : UserControl
    {
        public abstract string Title { get; }
        public abstract string Description { get; }
        public abstract string SourceCode { get; }

        protected BufferedPanel Canvas { get; private set; }
        protected FlowLayoutPanel OptionsPanel { get; private set; }

        protected SampleControl()
        {
            Dock = DockStyle.Fill;

            OptionsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Padding = new Padding(8, 6, 8, 0),
                BackColor = Color.WhiteSmoke
            };

            Canvas = new BufferedPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };
            Canvas.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = DefaultSmoothingMode;
                DrawContent(e.Graphics, Canvas.ClientRectangle);
            };

            Controls.Add(Canvas);
            Controls.Add(OptionsPanel);

            BuildOptions(OptionsPanel);
            if (OptionsPanel.Controls.Count == 0)
            {
                OptionsPanel.Visible = false;
            }
        }

        /// <summary>대부분의 샘플은 AntiAlias 를 기본값으로 사용한다. 필요하면 재정의한다.</summary>
        protected virtual SmoothingMode DefaultSmoothingMode
        {
            get { return SmoothingMode.AntiAlias; }
        }

        /// <summary>옵션 컨트롤(트랙바, 콤보박스 등)을 만들고 싶으면 재정의한다.</summary>
        protected virtual void BuildOptions(FlowLayoutPanel options)
        {
        }

        /// <summary>실제 GDI+ 드로잉 코드를 작성하는 곳.</summary>
        protected abstract void DrawContent(Graphics g, Rectangle bounds);

        /// <summary>옵션 값이 바뀌었을 때 캔버스를 다시 그리도록 호출한다.</summary>
        protected void Redraw()
        {
            Canvas.Invalidate();
        }
    }
}
