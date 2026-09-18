using System.Drawing;
using System.Windows.Forms;

namespace winform_net100_gdi_tutorial_antigravity.Common;

/// <summary>
/// GDI+ 샘플 기본 베이스 클래스
/// </summary>
public abstract class SampleBase : IGdiSample
{
    public abstract string Category { get; }
    public abstract string Title { get; }
    public abstract string Description { get; }
    public abstract string SourceCode { get; }

    public event Action? RequestRedraw;

    /// <summary>
    /// 화면 재렌더링 트리거
    /// </summary>
    protected void Invalidate()
    {
        RequestRedraw?.Invoke();
    }

    /// <summary>
    /// 렌더링 추상 메서드
    /// </summary>
    public abstract void Render(Graphics g, Rectangle bounds);

    public virtual void OnMouseDown(MouseEventArgs e, Rectangle bounds) { }
    public virtual void OnMouseMove(MouseEventArgs e, Rectangle bounds) { }
    public virtual void OnMouseUp(MouseEventArgs e, Rectangle bounds) { }

    /// <summary>
    /// 샘플이 활성화될 때 호출 (타이머 시작 등에 활용)
    /// </summary>
    public virtual void Activate() { }

    /// <summary>
    /// 샘플이 비활성화될 때 호출 (타이머 중지 및 자원 정리에 활용)
    /// </summary>
    public virtual void Deactivate() { }
}
