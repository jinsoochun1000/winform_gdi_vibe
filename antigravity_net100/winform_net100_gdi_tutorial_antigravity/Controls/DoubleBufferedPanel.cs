using System.Windows.Forms;

namespace winform_net100_gdi_tutorial_antigravity.Controls;

/// <summary>
/// 화면 깜빡임(Flickering) 없이 부드러운 GDI+ 렌더링을 지원하는 더블 버퍼링 패널
/// </summary>
public class DoubleBufferedPanel : Panel
{
    public DoubleBufferedPanel()
    {
        // 플리커 프리 더블 버퍼링 설정
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.UserPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw,
            true);
        UpdateStyles();
    }
}
