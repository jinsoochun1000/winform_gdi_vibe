using System.Drawing;
using System.Windows.Forms;

namespace winform_net100_gdi_tutorial_antigravity.Common;

/// <summary>
/// GDI+ 튜토리얼 샘플이 구현해야 하는 공통 인터페이스
/// </summary>
public interface IGdiSample
{
    /// <summary>
    /// 대분류 카테고리 명칭 (예: "01. 기본 도형 및 펜")
    /// </summary>
    string Category { get; }

    /// <summary>
    /// 샘플 제목
    /// </summary>
    string Title { get; }

    /// <summary>
    /// 샘플 상세 설명 및 학습 포인트
    /// </summary>
    string Description { get; }

    /// <summary>
    /// 샘플의 핵심 GDI+ C# 소스 코드
    /// </summary>
    string SourceCode { get; }

    /// <summary>
    /// GDI+ 렌더링 메서드
    /// </summary>
    /// <param name="g">렌더링할 Graphics 객체</param>
    /// <param name="bounds">렌더링 영역 경계</param>
    void Render(Graphics g, Rectangle bounds);

    /// <summary>
    /// 마우스 다운 이벤트 (인터랙션용)
    /// </summary>
    void OnMouseDown(MouseEventArgs e, Rectangle bounds) { }

    /// <summary>
    /// 마우스 무브 이벤트 (인터랙션용)
    /// </summary>
    void OnMouseMove(MouseEventArgs e, Rectangle bounds) { }

    /// <summary>
    /// 마우스 업 이벤트 (인터랙션용)
    /// </summary>
    void OnMouseUp(MouseEventArgs e, Rectangle bounds) { }

    /// <summary>
    /// 화면 재갱신 요청 이벤트
    /// </summary>
    event Action? RequestRedraw;
}
