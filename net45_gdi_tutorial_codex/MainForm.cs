using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace winform_net45_gdi_tutorial_codex
{
    public sealed class MainForm : Form
    {
        private readonly ListBox sampleList = new ListBox();
        private readonly DrawingCanvas canvas = new DrawingCanvas();
        private readonly RichTextBox source = new RichTextBox();
        private readonly Label description = new Label();
        private readonly Sample[] samples = {
            new Sample("01. 기본 도형", "DrawLine, DrawRectangle, DrawEllipse, DrawArc, DrawPolygon으로 윤곽선을 그립니다.", "Shapes", Shapes.Draw),
            new Sample("02. 펜과 선 스타일", "Pen의 굵기, DashStyle, StartCap, EndCap을 비교합니다.", "Pens", Pens.Draw),
            new Sample("03. 브러시와 투명도", "SolidBrush, HatchBrush, LinearGradientBrush와 알파 합성을 확인합니다.", "Brushes", BrushesSample.Draw),
            new Sample("04. 텍스트", "DrawString과 StringFormat으로 정렬, 줄바꿈, 글꼴을 지정합니다.", "Text", TextSample.Draw),
            new Sample("05. 좌표 변환", "TranslateTransform, RotateTransform, ScaleTransform을 적용하고 Save/Restore로 상태를 복원합니다.", "Transforms", Transforms.Draw),
            new Sample("06. 경로와 베지어 곡선", "GraphicsPath에 곡선과 닫힌 도형을 추가한 뒤 채우고 윤곽선을 그립니다.", "Paths", Paths.Draw),
            new Sample("07. 이미지와 보간", "메모리에서 생성한 Bitmap을 확대하여 NearestNeighbor와 HighQualityBicubic을 비교합니다.", "Images", Images.Draw),
            new Sample("08. 클리핑 영역", "타원 영역으로 그리기를 제한하고 Restore 이후 영역 밖에 윤곽선을 그립니다.", "Clipping", Clipping.Draw)
        };

        public MainForm()
        {
            Text = "GDI+ 학습 — winform_net45_gdi_tutorial_codex";
            ClientSize = new Size(1180, 780);
            MinimumSize = new Size(900, 650);
            StartPosition = FormStartPosition.CenterScreen;
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(10) };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 205));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            Controls.Add(layout);
            sampleList.Dock = DockStyle.Fill;
            sampleList.IntegralHeight = false;
            sampleList.ItemHeight = 30;
            layout.Controls.Add(sampleList, 0, 0);
            var right = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            right.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.Controls.Add(right, 1, 0);
            description.Dock = DockStyle.Fill;
            description.Padding = new Padding(8);
            right.Controls.Add(description, 0, 0);
            var toolbar = new FlowLayoutPanel { Dock = DockStyle.Fill };
            var smooth = new CheckBox { Text = "안티앨리어싱", Checked = true, AutoSize = true, Margin = new Padding(8) };
            smooth.CheckedChanged += delegate { canvas.Smooth = smooth.Checked; canvas.Invalidate(); };
            var save = new Button { Text = "PNG 저장", AutoSize = true };
            save.Click += SaveImage;
            toolbar.Controls.Add(smooth);
            toolbar.Controls.Add(save);
            right.Controls.Add(toolbar, 0, 1);
            var tabs = new TabControl { Dock = DockStyle.Fill };
            var preview = new TabPage("실행 결과");
            var code = new TabPage("샘플 소스 코드");
            canvas.Dock = DockStyle.Fill;
            preview.Controls.Add(canvas);
            source.Dock = DockStyle.Fill;
            source.ReadOnly = true;
            source.WordWrap = false;
            source.DetectUrls = false;
            source.Font = new Font("Consolas", 11);
            source.BackColor = Color.FromArgb(245, 247, 250);
            code.Controls.Add(source);
            tabs.TabPages.Add(preview);
            tabs.TabPages.Add(code);
            right.Controls.Add(tabs, 0, 2);
            sampleList.SelectedIndexChanged += SelectSample;
            foreach (var sample in samples) sampleList.Items.Add(sample.Title);
            sampleList.SelectedIndex = 0;
        }

        private void SelectSample(object sender, EventArgs e)
        {
            if (sampleList.SelectedIndex < 0) return;
            var sample = samples[sampleList.SelectedIndex];
            description.Text = sample.Description;
            canvas.DrawSample = sample.Draw;
            canvas.Invalidate();
            string resource = typeof(MainForm).Namespace + ".Samples." + sample.File + ".cs";
            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resource))
            {
                if (stream == null) { source.Text = "소스 리소스를 찾을 수 없습니다: " + resource; return; }
                using (var reader = new StreamReader(stream)) source.Text = reader.ReadToEnd();
            }
            source.SelectionStart = 0;
            source.ScrollToCaret();
        }

        private void SaveImage(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog { Filter = "PNG 이미지|*.png", FileName = samples[sampleList.SelectedIndex].File + ".png" })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    using (var bitmap = new Bitmap(800, 520))
                    using (var graphics = Graphics.FromImage(bitmap))
                    {
                        canvas.Render(graphics, bitmap.Size);
                        bitmap.Save(dialog.FileName, ImageFormat.Png);
                    }
                }
                catch (Exception ex) { MessageBox.Show(this, "이미지를 저장하지 못했습니다.\n" + ex.Message, "저장 오류", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private sealed class Sample
        {
            public readonly string Title, Description, File;
            public readonly Action<Graphics> Draw;
            public Sample(string title, string description, string file, Action<Graphics> draw)
            { Title = title; Description = description; File = file; Draw = draw; }
        }
    }

    public sealed class DrawingCanvas : Control
    {
        public Action<Graphics> DrawSample { get; set; }
        public bool Smooth { get; set; }
        public DrawingCanvas()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            Smooth = true;
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Render(e.Graphics, ClientSize);
        }
        public void Render(Graphics graphics, Size size)
        {
            graphics.Clear(Color.White);
            if (size.Width <= 0 || size.Height <= 0 || DrawSample == null) return;
            GraphicsState state = graphics.Save();
            try
            {
                // 모든 샘플은 800 x 520 논리 좌표를 사용합니다.
                float scale = Math.Min(size.Width / 800f, size.Height / 520f);
                graphics.TranslateTransform((size.Width - 800 * scale) / 2, (size.Height - 520 * scale) / 2);
                graphics.ScaleTransform(scale, scale);
                graphics.SmoothingMode = Smooth ? SmoothingMode.AntiAlias : SmoothingMode.None;
                DrawSample(graphics);
            }
            finally { graphics.Restore(state); }
        }
    }
}
