using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Reflection;

namespace GdiTutorial;

public sealed record DrawingSample(string Title, string Description, string Method, Action<Graphics> Draw)
{
    public override string ToString() => Title;
}

// 모든 예제는 800 × 500 논리 좌표를 사용합니다.
// Graphics는 호출자가 소유하며, 예제가 만든 GDI+ 자원은 using으로 해제합니다.
public static class Samples
{
    public static readonly DrawingSample[] All =
    [
        new("01  기본 도형", "Draw는 윤곽선, Fill은 내부를 그립니다. 사각형, 타원, 다각형을 비교하세요.", nameof(Shapes), Shapes),
        new("02  펜과 선 스타일", "Pen의 두께, DashStyle, StartCap, EndCap으로 선의 표현을 바꿉니다.", nameof(Pens), Pens),
        new("03  브러시와 그라데이션", "SolidBrush, HatchBrush, LinearGradientBrush, PathGradientBrush를 비교합니다.", nameof(Brushes), Brushes),
        new("04  텍스트와 정렬", "DrawString과 StringFormat으로 글꼴, 정렬, 줄바꿈을 설정합니다.", nameof(Text), Text),
        new("05  베지어 곡선과 패스", "DrawBezier의 제어점과 GraphicsPath의 복합 도형을 확인합니다.", nameof(Paths), Paths),
        new("06  좌표 변환", "TranslateTransform → RotateTransform → ScaleTransform. Save/Restore로 상태를 복원합니다.", nameof(Transforms), Transforms),
        new("07  클리핑 영역", "SetClip은 이후 그리기를 지정한 영역 안으로 제한합니다. Restore 후에는 제한이 사라집니다.", nameof(Clipping), Clipping),
        new("08  이미지 확대와 보간", "메모리에서 만든 Bitmap을 NearestNeighbor와 HighQualityBicubic으로 확대합니다.", nameof(Images), Images),
        new("09  알파 투명도", "Color.FromArgb의 알파는 0(투명)부터 255(불투명)입니다. SourceOver로 색을 겹칩니다.", nameof(Alpha), Alpha),
        new("10  이미지 색상 행렬", "ImageAttributes와 ColorMatrix를 이용해 원본 이미지의 색상과 투명도를 조절합니다.", nameof(ColorMatrices), ColorMatrices)
    ];

    public static string GetSource(DrawingSample sample)
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("GdiTutorial.Samples.cs")
            ?? throw new InvalidOperationException("예제 소스 리소스를 찾을 수 없습니다.");
        using var reader = new StreamReader(stream);
        var source = reader.ReadToEnd();
        var marker = "    #region " + sample.Method;
        var start = source.IndexOf(marker, StringComparison.Ordinal);
        if (start < 0) throw new InvalidOperationException("예제 소스 영역을 찾을 수 없습니다.");
        start = source.IndexOf('\n', start) + 1;
        var end = source.IndexOf("    #endregion", start, StringComparison.Ordinal);
        return "using System.Drawing;\r\nusing System.Drawing.Drawing2D;\r\nusing System.Drawing.Imaging;\r\n\r\n"
            + "// 아래 메서드를 Form 클래스 안에 넣고 OnPaint에서 호출할 수 있습니다.\r\n"
            + source[start..end].TrimEnd();
    }

    #region Shapes
    public static void Shapes(Graphics g)
    {
        using var pen = new Pen(Color.RoyalBlue, 4);
        using var fill = new SolidBrush(Color.FromArgb(80, 65, 105, 225));
        g.FillRectangle(fill, 70, 80, 260, 140);
        g.DrawRectangle(pen, 70, 80, 260, 140);
        g.FillEllipse(fill, 420, 80, 260, 140);
        g.DrawEllipse(pen, 420, 80, 260, 140);
        Point[] points = [new(190, 270), new(310, 400), new(70, 400)];
        g.FillPolygon(fill, points);
        g.DrawPolygon(pen, points);
        g.DrawArc(pen, 420, 270, 260, 140, 20, 290);
    }
    #endregion

    #region Pens
    public static void Pens(Graphics g)
    {
        DashStyle[] styles = [DashStyle.Solid, DashStyle.Dash, DashStyle.Dot, DashStyle.DashDot];
        using var font = new Font("Segoe UI", 14);
        using var ink = new SolidBrush(Color.FromArgb(40, 50, 65));
        for (var i = 0; i < styles.Length; i++)
        {
            using var pen = new Pen(Color.Teal, 3 + i * 2)
            {
                DashStyle = styles[i], StartCap = LineCap.Round, EndCap = LineCap.ArrowAnchor
            };
            var y = 90 + i * 100;
            g.DrawString(styles[i].ToString(), font, ink, 50, y - 18);
            g.DrawLine(pen, 220, y, 710, y);
        }
    }
    #endregion

    #region Brushes
    public static void Brushes(Graphics g)
    {
        using var solid = new SolidBrush(Color.Coral);
        using var hatch = new HatchBrush(HatchStyle.DiagonalCross, Color.Teal, Color.Honeydew);
        using var linear = new LinearGradientBrush(new Rectangle(420, 65, 300, 160), Color.RoyalBlue, Color.Aquamarine, 30f);
        using var path = new GraphicsPath();
        path.AddEllipse(420, 275, 300, 160);
        using var radial = new PathGradientBrush(path)
        {
            CenterColor = Color.White, SurroundColors = [Color.MediumPurple]
        };
        g.FillRectangle(solid, 70, 65, 280, 160);
        g.FillRectangle(hatch, 70, 275, 280, 160);
        g.FillRectangle(linear, 420, 65, 300, 160);
        g.FillPath(radial, path);
    }
    #endregion

    #region Text
    public static void Text(Graphics g)
    {
        using var title = new Font("맑은 고딕", 30, FontStyle.Bold);
        using var body = new Font("맑은 고딕", 18);
        using var ink = new SolidBrush(Color.FromArgb(35, 65, 100));
        using var border = new Pen(Color.Silver, 2);
        using var format = new StringFormat
        {
            Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center,
            Trimming = StringTrimming.EllipsisCharacter
        };
        g.DrawString("GDI+ 텍스트 그리기", title, ink, 65, 65);
        var box = new RectangleF(65, 170, 670, 250);
        g.DrawRectangle(border, box.X, box.Y, box.Width, box.Height);
        g.DrawString("가로·세로 가운데 정렬\n영역 너비에 따라 자동 줄바꿈됩니다.\nHello, Graphics!", body, ink, box, format);
    }
    #endregion

    #region Paths
    public static void Paths(Graphics g)
    {
        Point p0 = new(70, 220), p1 = new(220, 15), p2 = new(530, 360), p3 = new(720, 100);
        using var guide = new Pen(Color.Silver, 2) { DashStyle = DashStyle.Dash };
        using var curve = new Pen(Color.RoyalBlue, 5);
        using var dot = new SolidBrush(Color.Coral);
        g.DrawLine(guide, p0, p1);
        g.DrawLine(guide, p2, p3);
        g.DrawBezier(curve, p0, p1, p2, p3);
        foreach (var p in new[] { p0, p1, p2, p3 }) g.FillEllipse(dot, p.X - 6, p.Y - 6, 12, 12);
        using var path = new GraphicsPath();
        path.AddArc(180, 300, 100, 100, 90, 180);
        path.AddLine(230, 300, 620, 300);
        path.AddArc(570, 300, 100, 100, 270, 180);
        path.CloseFigure();
        using var fill = new SolidBrush(Color.PaleTurquoise);
        g.FillPath(fill, path);
        g.DrawPath(curve, path);
    }
    #endregion

    #region Transforms
    public static void Transforms(Graphics g)
    {
        using var axis = new Pen(Color.LightGray, 1);
        g.DrawLine(axis, 0, 250, 800, 250);
        g.DrawLine(axis, 400, 0, 400, 500);
        using var pen = new Pen(Color.RoyalBlue, 3);
        for (var angle = 0; angle < 360; angle += 30)
        {
            var state = g.Save();
            try
            {
                g.TranslateTransform(400, 250);
                g.RotateTransform(angle);
                g.ScaleTransform(1.1f, 0.8f);
                g.DrawRectangle(pen, 60, -30, 130, 60);
            }
            finally { g.Restore(state); }
        }
    }
    #endregion

    #region Clipping
    public static void Clipping(Graphics g)
    {
        using var path = new GraphicsPath();
        path.AddEllipse(170, 60, 460, 380);
        var state = g.Save();
        try
        {
            g.SetClip(path, CombineMode.Intersect);
            using var background = new SolidBrush(Color.AliceBlue);
            g.FillRectangle(background, 0, 0, 800, 500);
            using var stripe = new Pen(Color.LightSeaGreen, 18);
            for (var x = -500; x < 900; x += 40) g.DrawLine(stripe, x, 0, x + 500, 500);
        }
        finally { g.Restore(state); }
        using var outline = new Pen(Color.DarkSlateBlue, 4);
        g.DrawPath(outline, path);
        g.DrawRectangle(outline, 40, 210, 90, 80); // 클리핑 복원 후 외부에도 그릴 수 있습니다.
    }
    #endregion

    #region Images
    public static void Images(Graphics g)
    {
        using var bitmap = new Bitmap(24, 24);
        for (var y = 0; y < 24; y++)
            for (var x = 0; x < 24; x++)
                bitmap.SetPixel(x, y, (x / 4 + y / 4) % 2 == 0 ? Color.RoyalBlue : Color.Gold);
        using var font = new Font("Segoe UI", 16);
        using var ink = new SolidBrush(Color.DarkSlateGray);
        var state = g.Save();
        try
        {
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.DrawImage(bitmap, new Rectangle(70, 100, 280, 280));
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(bitmap, new Rectangle(440, 100, 280, 280));
        }
        finally { g.Restore(state); }
        g.DrawString("NearestNeighbor", font, ink, 70, 405);
        g.DrawString("HighQualityBicubic", font, ink, 440, 405);
    }
    #endregion

    #region Alpha
    public static void Alpha(Graphics g)
    {
        using var tile = new SolidBrush(Color.FromArgb(235, 238, 242));
        for (var y = 40; y < 460; y += 30)
            for (var x = 40; x < 760; x += 30)
                if ((x / 30 + y / 30) % 2 == 0) g.FillRectangle(tile, x, y, 30, 30);
        var state = g.Save();
        try
        {
            g.CompositingMode = CompositingMode.SourceOver;
            using var red = new SolidBrush(Color.FromArgb(150, 240, 65, 85));
            using var blue = new SolidBrush(Color.FromArgb(150, 40, 110, 240));
            using var green = new SolidBrush(Color.FromArgb(150, 20, 190, 120));
            g.FillEllipse(red, 170, 90, 270, 270);
            g.FillEllipse(blue, 360, 90, 270, 270);
            g.FillEllipse(green, 270, 220, 270, 240);
        }
        finally { g.Restore(state); }
    }
    #endregion

    #region ColorMatrices
    public static void ColorMatrices(Graphics g)
    {
        using var bitmap = new Bitmap(280, 260);
        using (var imageGraphics = Graphics.FromImage(bitmap))
        {
            using var gradient = new LinearGradientBrush(new Rectangle(0, 0, 280, 260), Color.OrangeRed, Color.RoyalBlue, 45f);
            imageGraphics.FillRectangle(gradient, 0, 0, 280, 260);
            using var sun = new SolidBrush(Color.Gold);
            imageGraphics.FillEllipse(sun, 70, 50, 140, 140);
        }
        using var attributes = new ImageAttributes();
        var matrix = new ColorMatrix(new float[][]
        {
            [0.299f, 0.299f, 0.299f, 0, 0],
            [0.587f, 0.587f, 0.587f, 0, 0],
            [0.114f, 0.114f, 0.114f, 0, 0],
            [0, 0, 0, 0.8f, 0],
            [0, 0, 0, 0, 1]
        });
        attributes.SetColorMatrix(matrix);
        g.DrawImage(bitmap, new Rectangle(70, 110, 280, 260));
        g.DrawImage(bitmap, new Rectangle(440, 110, 280, 260), 0, 0, 280, 260, GraphicsUnit.Pixel, attributes);
        using var font = new Font("맑은 고딕", 16);
        using var ink = new SolidBrush(Color.DarkSlateGray);
        g.DrawString("원본", font, ink, 70, 400);
        g.DrawString("회색조 + 알파 80%", font, ink, 440, 400);
    }
    #endregion
}
