using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using winform_net100_gdi_tutorial_antigravity.Common;

namespace winform_net100_gdi_tutorial_antigravity.Samples._03_Text;

/// <summary>
/// 1. 폰트 패밀리와 스타일 (Font Family & FontStyle)
/// </summary>
public class FontAndStylesSample : SampleBase
{
    public override string Category => "03. 텍스트 및 폰트 (Typography & Fonts)";
    public override string Title => "폰트 패밀리 및 스타일 (Font & Styles)";

    public override string Description =>
        "시스템 폰트 패밀리와 FontStyle 플래그(Bold, Italic, Underline, Strikeout)를 결합하여 다양한 서식을 표현합니다.\n\n" +
        "주요 학습 내용:\n" +
        "• Font 생성자: new Font(familyName, emSize, FontStyle, GraphicsUnit)\n" +
        "• 비트 연산자(|)를 이용한 다중 스타일 지정: FontStyle.Bold | FontStyle.Italic\n" +
        "• FontFamily를 이용한 메트릭(LineSpacing, Ascent, Descent) 이해";

    public override string SourceCode =>
@"// 1. 폰트 스타일 결합 (Bold + Italic + Underline)
FontStyle styles = FontStyle.Bold | FontStyle.Italic | FontStyle.Underline;
using (Font font = new Font(""Segoe UI"", 14, styles))
{
    g.DrawString(""스타일 결합 텍스트"", font, Brushes.DarkSlateBlue, x, y);
}

// 2. 다양한 글꼴 패밀리
using (Font sansFont = new Font(""Segoe UI"", 12))
using (Font serifFont = new Font(""Georgia"", 12))
using (Font monoFont = new Font(""Consolas"", 12))
{
    g.DrawString(""Sans-serif (Segoe UI)"", sansFont, Brushes.Black, x, y);
    g.DrawString(""Serif (Georgia)"", serifFont, Brushes.Black, x, y + 30);
    g.DrawString(""Monospace (Consolas)"", monoFont, Brushes.Black, x, y + 60);
}";

    public override void Render(Graphics g, Rectangle bounds)
    {
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        using Brush textBrush = new SolidBrush(Color.FromArgb(40, 40, 40));
        using Font titleFont = new Font("Segoe UI", 11, FontStyle.Bold);

        int x = bounds.Left + 40;
        int y = bounds.Top + 30;

        g.DrawString("1. 다양한 FontStyle (스타일 플래그 조합)", titleFont, textBrush, x, y);
        y += 35;

        (FontStyle style, string label)[] fontStyles =
        [
            (FontStyle.Regular, "Regular: 안녕하십니까 GDI+ Typography"),
            (FontStyle.Bold, "Bold: 안녕하십니까 GDI+ Typography"),
            (FontStyle.Italic, "Italic: 안녕하십니까 GDI+ Typography"),
            (FontStyle.Underline, "Underline: 안녕하십니까 GDI+ Typography"),
            (FontStyle.Strikeout, "Strikeout: 안녕하십니까 GDI+ Typography"),
            (FontStyle.Bold | FontStyle.Italic, "Bold + Italic (비트 결합): 안녕하십니까 GDI+ Typography")
        ];

        foreach (var (st, lbl) in fontStyles)
        {
            using Font f = new Font("Segoe UI", 11, st);
            g.DrawString(lbl, f, textBrush, x, y);
            y += 28;
        }

        // Section 2: 폰트 패밀리 비교
        y += 20;
        g.DrawString("2. 폰트 패밀리별 느낌 비교 (FontFamily)", titleFont, textBrush, x, y);
        y += 35;

        (string family, string desc)[] families =
        [
            ("Segoe UI", "Segoe UI - 모던하고 깔끔한 UI 산세리프"),
            ("Georgia", "Georgia - 가독성이 높은 클래식 세리프"),
            ("Consolas", "Consolas - 등폭(Monospace) 코딩 글꼴"),
            ("Comic Sans MS", "Comic Sans MS - 캐주얼하고 친근한 손글씨체"),
            ("Trebuchet MS", "Trebuchet MS - 기하학적 산세리프")
        ];

        foreach (var (fam, desc) in families)
        {
            using Font f = new Font(fam, 11, FontStyle.Regular);
            g.DrawString(desc, f, textBrush, x, y);
            y += 30;
        }
    }
}

/// <summary>
/// 2. StringFormat과 텍스트 정렬/줄바꿈/말줄임표
/// </summary>
public class StringFormatSample : SampleBase
{
    public override string Category => "03. 텍스트 및 폰트 (Typography & Fonts)";
    public override string Title => "텍스트 정렬 및 트리밍 (StringFormat & Trimming)";

    public override string Description =>
        "StringFormat을 사용하여 텍스트 가로/세로 정렬, 영역 내 자동 줄바꿈, 넘치는 텍스트 말줄임표(...), 세로쓰기를 제어합니다.\n\n" +
        "주요 학습 내용:\n" +
        "• sf.Alignment: 가로 정렬(Near=왼쪽, Center=가운데, Far=오른쪽)\n" +
        "• sf.LineAlignment: 세로 정렬(Near=상단, Center=중앙, Far=하단)\n" +
        "• sf.Trimming: EllipsisCharacter, EllipsisWord, EllipsisPath 등 말줄임표\n" +
        "• sf.FormatFlags: StringFormatFlags.DirectionVertical 세로 쓰기";

    public override string SourceCode =>
@"// 1. 박스 내 정중앙 정렬
using (StringFormat sf = new StringFormat())
{
    sf.Alignment = StringAlignment.Center;     // 가로 중앙
    sf.LineAlignment = StringAlignment.Center; // 세로 중앙
    g.DrawString(""중앙 정렬 텍스트"", font, brush, boxRect, sf);
}

// 2. 넘치는 텍스트 말줄임표 (Trimming)
using (StringFormat sf = new StringFormat())
{
    sf.Trimming = StringTrimming.EllipsisCharacter; // 말줄임표(...)
    sf.FormatFlags = StringFormatFlags.NoWrap;       // 줄바꿈 방지
    g.DrawString(""매우 긴 텍스트가 박스를 벗어나면 자동으로 말줄임표 표시"", font, brush, narrowRect, sf);
}

// 3. 세로쓰기
using (StringFormat sf = new StringFormat())
{
    sf.FormatFlags = StringFormatFlags.DirectionVertical;
    g.DrawString(""세로 방향 텍스트"", font, brush, verticalRect, sf);
}";

    public override void Render(Graphics g, Rectangle bounds)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        using Font titleFont = new Font("Segoe UI", 11, FontStyle.Bold);
        using Font textFont = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        using Brush textBrush = new SolidBrush(Color.FromArgb(40, 40, 40));

        int x = bounds.Left + 40;
        int y = bounds.Top + 30;

        g.DrawString("1. 9방향 정렬 (Alignment x LineAlignment)", titleFont, textBrush, x, y);
        y += 35;

        // 3x3 정렬 그리드
        StringAlignment[] hAligns = [StringAlignment.Near, StringAlignment.Center, StringAlignment.Far];
        StringAlignment[] vAligns = [StringAlignment.Near, StringAlignment.Center, StringAlignment.Far];
        string[] hNames = ["Near(좌)", "Center(중)", "Far(우)"];
        string[] vNames = ["Near(상)", "Center(중)", "Far(하)"];

        int gridW = 120;
        int gridH = 45;

        for (int r = 0; r < 3; r++)
        {
            for (int c = 0; c < 3; c++)
            {
                Rectangle box = new Rectangle(x + c * (gridW + 10), y + r * (gridH + 10), gridW, gridH);
                g.FillRectangle(Brushes.WhiteSmoke, box);
                g.DrawRectangle(Pens.SteelBlue, box);

                using StringFormat sf = new StringFormat
                {
                    Alignment = hAligns[c],
                    LineAlignment = vAligns[r]
                };
                g.DrawString($"{hNames[c]}\n{vNames[r]}", textFont, Brushes.DarkBlue, box, sf);
            }
        }

        // Section 2: 말줄임표(Trimming)
        y += 3 * (gridH + 10) + 25;
        g.DrawString("2. 넘치는 텍스트 트리밍(Trimming)과 말줄임표", titleFont, textBrush, x, y);
        y += 35;

        (StringTrimming trim, string title)[] trimmings =
        [
            (StringTrimming.EllipsisCharacter, "EllipsisCharacter (글자 단위 ...)"),
            (StringTrimming.EllipsisWord, "EllipsisWord (단어 단위 ...)"),
            (StringTrimming.EllipsisPath, "EllipsisPath (경로 축약 C:\\...\\file.txt)")
        ];

        string longText = "GDI+ Tutorial for Windows Forms .NET 10 Quick Brown Fox Jumps Over";
        string pathText = "C:\\VeryLongDirectoryName\\SubFolder\\NestedProject\\Source\\Program.cs";

        foreach (var (trim, label) in trimmings)
        {
            Rectangle box = new Rectangle(x, y, 260, 24);
            g.FillRectangle(Brushes.WhiteSmoke, box);
            g.DrawRectangle(Pens.IndianRed, box);

            using StringFormat sf = new StringFormat
            {
                Trimming = trim,
                FormatFlags = StringFormatFlags.NoWrap,
                LineAlignment = StringAlignment.Center
            };
            g.DrawString(trim == StringTrimming.EllipsisPath ? pathText : longText, textFont, Brushes.Black, box, sf);
            g.DrawString($"← {label}", textFont, Brushes.DimGray, box.Right + 15, box.Top + 4);
            y += 32;
        }

        // Section 3: 세로쓰기
        int vX = x + 440;
        int vY = bounds.Top + 30;
        g.DrawString("3. DirectionVertical (세로쓰기)", titleFont, textBrush, vX, vY);
        Rectangle vBox = new Rectangle(vX + 20, vY + 35, 45, 180);
        g.FillRectangle(Brushes.FloralWhite, vBox);
        g.DrawRectangle(Pens.DarkOliveGreen, vBox);

        using (StringFormat sfVertical = new StringFormat
        {
            FormatFlags = StringFormatFlags.DirectionVertical,
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        })
        {
            g.DrawString("세로 방향 텍스트 렌더링", textFont, Brushes.DarkGreen, vBox, sfVertical);
        }
    }
}

/// <summary>
/// 3. TextRenderingHint 렌더링 힌트 품질 비교
/// </summary>
public class TextRenderingHintSample : SampleBase
{
    public override string Category => "03. 텍스트 및 폰트 (Typography & Fonts)";
    public override string Title => "텍스트 렌더링 힌트 (TextRenderingHint)";

    public override string Description =>
        "Graphics.TextRenderingHint 설정에 따른 글꼴 가장자리 안티앨리어싱 및 ClearType 서브픽셀 렌더링 품질 차이를 비교합니다.\n\n" +
        "주요 학습 내용:\n" +
        "• SingleBitPerPixelGridFit: 안티앨리어싱 없음 (도트 폰트 느낌의 거친 외곽선)\n" +
        "• AntiAliasGridFit: 회색조(Grayscale) 안티앨리어싱\n" +
        "• ClearTypeGridFit: LCD 서브픽셀 RGB 스트라이프를 활용한 최고 품질 선명도";

    public override string SourceCode =>
@"// TextRenderingHint 설정에 따른 글꼴 품질
g.TextRenderingHint = TextRenderingHint.SingleBitPerPixelGridFit; // 도트(앨리어싱)
g.DrawString(""Aliased Text"", font, brush, x, y);

g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;         // 회색조 안티앨리어싱
g.DrawString(""AntiAliased Text"", font, brush, x, y + 40);

g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;         // ClearType (가장 선명)
g.DrawString(""ClearType Text"", font, brush, x, y + 80);";

    public override void Render(Graphics g, Rectangle bounds)
    {
        using Font titleFont = new Font("Segoe UI", 11, FontStyle.Bold);
        using Font sampleFont = new Font("Georgia", 22, FontStyle.Regular);
        using Font smallFont = new Font("Segoe UI", 10, FontStyle.Regular);
        using Brush textBrush = new SolidBrush(Color.Black);

        int x = bounds.Left + 40;
        int y = bounds.Top + 30;

        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        g.DrawString("TextRenderingHint 모드별 확대 비교", titleFont, textBrush, x, y);
        y += 40;

        (TextRenderingHint hint, string desc)[] hints =
        [
            (TextRenderingHint.SingleBitPerPixelGridFit, "1. SingleBitPerPixelGridFit (안티앨리어싱 없음 - 계단 현상)"),
            (TextRenderingHint.AntiAliasGridFit, "2. AntiAliasGridFit (그레이스케일 안티앨리어싱 - 부드러운 경계)"),
            (TextRenderingHint.ClearTypeGridFit, "3. ClearTypeGridFit (LCD 서브픽셀 최적화 - 가장 선명하고 선호됨)")
        ];

        foreach (var (hint, desc) in hints)
        {
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.DrawString(desc, smallFont, Brushes.DarkSlateBlue, x, y);
            y += 24;

            // 실제 힌트 적용 렌더링
            g.TextRenderingHint = hint;
            g.DrawString("Typography GDI+ .NET 10 (가나다라 ABC)", sampleFont, textBrush, x, y);
            y += 55;
        }
    }
}

/// <summary>
/// 4. MeasureString과 텍스트 영역 측정
/// </summary>
public class MeasureStringSample : SampleBase
{
    public override string Category => "03. 텍스트 및 폰트 (Typography & Fonts)";
    public override string Title => "텍스트 크기 측정 (MeasureString)";

    public override string Description =>
        "Graphics.MeasureString을 사용하여 텍스트가 차지할 너비와 높이를 미리 계산하고, 정확한 박스 배치 및 자동 줄바꿈 영역을 설계합니다.\n\n" +
        "주요 학습 내용:\n" +
        "• g.MeasureString(text, font): 텍스트의 SizeF 계산 (기본 여백 포함)\n" +
        "• g.MeasureString(text, font, maxWidth): 지정 너비 내에서 자동 줄바꿈된 높이 계산\n" +
        "• StringFormat.GenericTypographic: 기본 여백(Padding)을 제거한 타이트한 크기 측정";

    public override string SourceCode =>
@"// 1. 단일 라인 크기 측정 및 말풍선 박스
SizeF textSize = g.MeasureString(text, font);
RectangleF box = new RectangleF(x, y, textSize.Width + 20, textSize.Height + 10);
g.FillRectangle(bubbleBrush, box);
g.DrawString(text, font, Brushes.Black, x + 10, y + 5);

// 2. 최대 너비(maxWidth)를 지정한 멀티라인 높이 측정
int maxWidth = 250;
SizeF multiLineSize = g.MeasureString(longText, font, maxWidth);
RectangleF autoWrapRect = new RectangleF(x, y, maxWidth, multiLineSize.Height);
g.DrawRectangle(Pens.OrangeRed, autoWrapRect.X, autoWrapRect.Y, autoWrapRect.Width, autoWrapRect.Height);
g.DrawString(longText, font, Brushes.Black, autoWrapRect);";

    public override void Render(Graphics g, Rectangle bounds)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        using Font titleFont = new Font("Segoe UI", 11, FontStyle.Bold);
        using Font textFont = new Font("Segoe UI", 10, FontStyle.Regular);
        using Font labelFont = new Font("Segoe UI", 9, FontStyle.Regular);
        using Brush textBrush = new SolidBrush(Color.FromArgb(40, 40, 40));

        int x = bounds.Left + 40;
        int y = bounds.Top + 30;

        g.DrawString("1. 텍스트 측정(MeasureString) 기반 동적 태그/배지 그리기", titleFont, textBrush, x, y);
        y += 40;

        string[] tags = ["GDI+", ".NET 10", "WinForms", "C# 14", "Hardware Accelerated"];
        int curX = x;
        foreach (var tag in tags)
        {
            SizeF sz = g.MeasureString(tag, textFont);
            RectangleF tagRect = new RectangleF(curX, y, sz.Width + 14, sz.Height + 8);

            using Brush fillBrush = new SolidBrush(Color.FromArgb(235, 245, 251));
            using Pen strokePen = new Pen(Color.FromArgb(52, 152, 219), 1.5f);

            g.FillRectangle(fillBrush, tagRect);
            g.DrawRectangle(strokePen, tagRect.X, tagRect.Y, tagRect.Width, tagRect.Height);
            g.DrawString(tag, textFont, Brushes.DarkBlue, tagRect.X + 7, tagRect.Y + 4);

            curX += (int)tagRect.Width + 12;
        }

        // Section 2: 최대 너비 제한 자동 줄바꿈 영역 계산
        y += 80;
        g.DrawString("2. 너비 제한 자동 줄바꿈(Word-Wrap) 바운딩 박스 계산", titleFont, textBrush, x, y);
        y += 35;

        string paragraph =
            "GDI+의 MeasureString(text, font, maxWidth) 메서드를 사용하면 긴 문장이 특정 너비에 맞춰 줄바꿈될 때 " +
            "필요한 총 높이를 사전에 정확하게 계산할 수 있습니다. 이를 통해 유동적인 카드 UI나 대화창 레이아웃을 손쉽게 제작할 수 있습니다.";

        int targetWidth = 320;
        SizeF wrappedSize = g.MeasureString(paragraph, textFont, targetWidth);

        RectangleF cardRect = new RectangleF(x, y, targetWidth, wrappedSize.Height);

        using (Brush cardBg = new SolidBrush(Color.FromArgb(254, 249, 231)))
        using (Pen cardBorder = new Pen(Color.FromArgb(243, 156, 18), 2))
        {
            g.FillRectangle(cardBg, cardRect);
            g.DrawRectangle(cardBorder, cardRect.X, cardRect.Y, cardRect.Width, cardRect.Height);
        }

        g.DrawString(paragraph, textFont, Brushes.Black, cardRect);

        // 치수 안내선
        g.DrawString($"측정 결과 너비: {wrappedSize.Width:F1}px, 높이: {wrappedSize.Height:F1}px",
            labelFont, Brushes.DarkSlateGray, cardRect.Right + 15, cardRect.Top + 10);
    }
}
