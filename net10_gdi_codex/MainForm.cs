using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace GdiTutorial;

public sealed class MainForm : Form
{
    private readonly ListBox sampleList = new() { Dock = DockStyle.Fill, IntegralHeight = false, ItemHeight = 36 };
    private readonly DrawingCanvas canvas = new() { Dock = DockStyle.Fill };
    private readonly RichTextBox source = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, WordWrap = false, DetectUrls = false,
        BackColor = Color.FromArgb(245, 247, 250), ForeColor = Color.FromArgb(30, 45, 65),
        Font = new Font("Consolas", 11), BorderStyle = BorderStyle.None
    };
    private readonly Label description = new() { Dock = DockStyle.Fill, AutoEllipsis = true, Padding = new Padding(12) };
    private readonly ToolStripStatusLabel status = new() { Text = "준비" };
    private readonly CheckBox antialias = new() { Text = "앤티앨리어싱", Checked = true, AutoSize = true, Margin = new Padding(12, 8, 12, 0) };

    public MainForm()
    {
        Text = "GDI+ 학습실 | WinForms · .NET 10";
        ClientSize = new Size(1280, 850);
        MinimumSize = new Size(960, 700);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("맑은 고딕", 10);
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1 };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        root.Controls.Add(new Label
        {
            Text = "GDI+ 학습실   /   예제를 선택하고 코드와 결과를 비교하세요",
            Dock = DockStyle.Fill, BackColor = Color.FromArgb(25, 44, 70), ForeColor = Color.White,
            Font = new Font("맑은 고딕", 16, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(18, 0, 0, 0)
        }, 0, 0);
        var columns = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(10) };
        columns.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 240));
        columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        sampleList.DataSource = Samples.All;
        sampleList.AccessibleName = "GDI+ 예제 목록";
        columns.Controls.Add(sampleList, 0, 0);
        var detail = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1 };
        detail.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
        detail.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
        detail.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        detail.Controls.Add(description, 0, 0);
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Fill };
        var copy = new Button { Text = "코드 복사", AutoSize = true };
        var save = new Button { Text = "PNG 저장", AutoSize = true };
        toolbar.Controls.AddRange([antialias, copy, save]);
        detail.Controls.Add(toolbar, 0, 1);
        var tabs = new TabControl { Dock = DockStyle.Fill };
        var previewTab = new TabPage("실행 결과");
        var sourceTab = new TabPage("C# 샘플 코드");
        previewTab.Controls.Add(canvas);
        sourceTab.Controls.Add(source);
        tabs.TabPages.AddRange([previewTab, sourceTab]);
        detail.Controls.Add(tabs, 0, 2);
        columns.Controls.Add(detail, 1, 0);
        root.Controls.Add(columns, 0, 1);
        var strip = new StatusStrip { Dock = DockStyle.Fill };
        strip.Items.Add(status);
        root.Controls.Add(strip, 0, 2);
        Controls.Add(root);
        sampleList.SelectedIndexChanged += (_, _) => SelectSample();
        antialias.CheckedChanged += (_, _) => { canvas.Antialias = antialias.Checked; canvas.Invalidate(); };
        copy.Click += (_, _) =>
        {
            try { Clipboard.SetText(source.Text); status.Text = "샘플 코드를 클립보드에 복사했습니다."; }
            catch (System.Runtime.InteropServices.ExternalException) { MessageBox.Show(this, "클립보드를 사용 중입니다. 잠시 후 다시 시도하세요."); }
        };
        save.Click += (_, _) => SaveImage();
        SelectSample();
    }

    private void SelectSample()
    {
        if (sampleList.SelectedItem is not DrawingSample sample) return;
        canvas.Sample = sample;
        description.Text = sample.Title + "\n" + sample.Description;
        source.Text = Samples.GetSource(sample);
        source.SelectionStart = 0;
        source.ScrollToCaret();
        status.Text = $"{sample.Title}  |  논리 좌표 800 × 500 · 창 크기에 맞게 비율 유지";
        canvas.Invalidate();
    }

    private void SaveImage()
    {
        using var dialog = new SaveFileDialog { Filter = "PNG 이미지|*.png", FileName = $"GDI_{canvas.Sample?.Method}.png", DefaultExt = "png" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            using var bitmap = canvas.RenderBitmap();
            bitmap.Save(dialog.FileName, ImageFormat.Png);
            status.Text = "800 × 500 PNG 저장 완료: " + dialog.FileName;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Runtime.InteropServices.ExternalException)
        {
            MessageBox.Show(this, "이미지를 저장하지 못했습니다.\n" + ex.Message, "저장 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

public sealed class DrawingCanvas : Control
{
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public DrawingSample? Sample { get; set; }
    [System.ComponentModel.DefaultValue(true)]
    public bool Antialias { get; set; } = true;

    public DrawingCanvas()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.FromArgb(227, 232, 239);
        AccessibleName = "GDI+ 그리기 결과";
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (ClientSize.Width <= 0 || ClientSize.Height <= 0) return;
        var state = e.Graphics.Save();
        try
        {
            var scale = Math.Min(ClientSize.Width / 800f, ClientSize.Height / 500f);
            e.Graphics.TranslateTransform((ClientSize.Width - 800 * scale) / 2, (ClientSize.Height - 500 * scale) / 2);
            e.Graphics.ScaleTransform(scale, scale);
            Render(e.Graphics);
        }
        finally { e.Graphics.Restore(state); }
    }

    private void Render(Graphics graphics)
    {
        graphics.SmoothingMode = Antialias ? SmoothingMode.AntiAlias : SmoothingMode.None;
        using var paper = new SolidBrush(Color.White);
        graphics.FillRectangle(paper, 0, 0, 800, 500);
        graphics.SetClip(new Rectangle(0, 0, 800, 500), CombineMode.Intersect);
        Sample?.Draw(graphics);
    }

    public Bitmap RenderBitmap()
    {
        var bitmap = new Bitmap(800, 500);
        try
        {
            using var graphics = Graphics.FromImage(bitmap);
            Render(graphics);
            return bitmap;
        }
        catch { bitmap.Dispose(); throw; }
    }
}
