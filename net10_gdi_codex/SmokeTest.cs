using System.Drawing.Imaging;

namespace GdiTutorial;

internal static class SmokeTest
{
    // UI 없이 실제 렌더링, 소스 추출, PNG 인코딩/디코딩을 확인합니다.
    public static int Run()
    {
        var results = new List<string>();
        try
        {
            using var canvas = new DrawingCanvas();
            foreach (var sample in Samples.All)
            {
                if (!Samples.GetSource(sample).Contains($"void {sample.Method}(Graphics g)"))
                    throw new InvalidOperationException($"소스 불일치: {sample.Method}");
                canvas.Sample = sample;
                foreach (var antialias in new[] { true, false })
                {
                    canvas.Antialias = antialias;
                    using var bitmap = canvas.RenderBitmap();
                    var nonWhite = 0;
                    for (var y = 0; y < bitmap.Height; y += 5)
                        for (var x = 0; x < bitmap.Width; x += 5)
                            if (bitmap.GetPixel(x, y).ToArgb() != Color.White.ToArgb()) nonWhite++;
                    if (nonWhite < 20) throw new InvalidOperationException($"그리기 결과가 비어 있습니다: {sample.Method}");
                    using var stream = new MemoryStream();
                    bitmap.Save(stream, ImageFormat.Png);
                    stream.Position = 0;
                    using var decoded = Image.FromStream(stream);
                    if (decoded.Width != 800 || decoded.Height != 500) throw new InvalidOperationException("PNG 크기 오류");
                }
                results.Add($"PASS {sample.Method}: source, AA on/off rendering, PNG roundtrip");
            }
            using var form = new MainForm();
            form.CreateControl();
            results.Add("PASS MainForm construction");
            results.Add("SUCCESS: 10 samples, 20 renderings");
            File.WriteAllLines("self-test-results.txt", results);
            return 0;
        }
        catch (Exception ex)
        {
            results.Add(ex.ToString());
            File.WriteAllLines("self-test-results.txt", results);
            return 1;
        }
    }
}
