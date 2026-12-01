using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using GdiTutorial.Infrastructure;
using GdiTutorial.Samples;

namespace GdiTutorial
{
    /// <summary>
    /// 왼쪽 목록에서 샘플을 고르면 가운데에는 실제 그림이, 아래에는 설명과 소스코드가 표시된다.
    /// </summary>
    public class MainForm : Form
    {
        private readonly ListBox _sampleList;
        private readonly Panel _hostPanel;
        private readonly TextBox _infoBox;
        private readonly SplitContainer _outerSplit;
        private readonly SplitContainer _innerSplit;
        private readonly List<Func<SampleControl>> _factories;

        public MainForm()
        {
            Text = "GDI+ Tutorial - winform_net45_gdi_tutorial_claude";
            StartPosition = FormStartPosition.CenterScreen;
            Width = 1240;
            Height = 820;
            MinimumSize = new Size(900, 600);
            Font = new Font("Malgun Gothic", 9F);

            _factories = new List<Func<SampleControl>>
            {
                () => new S01_LinesAndPens(),
                () => new S02_Shapes(),
                () => new S03_Brushes(),
                () => new S04_GradientBrushes(),
                () => new S05_Text(),
                () => new S06_Images(),
                () => new S07_Transformations(),
                () => new S08_GraphicsPath(),
                () => new S09_ClippingRegions(),
                () => new S10_SmoothingModes(),
                () => new S11_CompositingAlpha(),
                () => new S12_DoubleBufferAnimation()
            };

            _sampleList = new ListBox
            {
                Dock = DockStyle.Fill,
                IntegralHeight = false,
                Font = new Font("Malgun Gothic", 10F)
            };
            foreach (var factory in _factories)
            {
                using (var probe = factory())
                {
                    _sampleList.Items.Add(probe.Title);
                }
            }

            _hostPanel = new Panel { Dock = DockStyle.Fill };
            _infoBox = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Both,
                WordWrap = false,
                Font = new Font("Consolas", 9.5F),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            _innerSplit = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                FixedPanel = FixedPanel.Panel2,
                Panel2MinSize = 120
            };
            _innerSplit.Panel1.Controls.Add(_hostPanel);
            _innerSplit.Panel2.Controls.Add(_infoBox);

            _outerSplit = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                FixedPanel = FixedPanel.Panel1,
                Panel1MinSize = 180
            };
            _outerSplit.Panel1.Controls.Add(_sampleList);
            _outerSplit.Panel2.Controls.Add(_innerSplit);

            Controls.Add(_outerSplit);

            // SplitterDistance는 컨트롤이 실제 크기를 갖기 전에 설정하면 예외가 발생할 수 있어
            // 폼이 로드된 뒤에 지정한다.
            Load += (s, e) =>
            {
                _outerSplit.SplitterDistance = 260;
                _innerSplit.SplitterDistance = Math.Max(100, _innerSplit.Height - 260);
            };

            _sampleList.SelectedIndexChanged += (s, e) => ShowSample(_sampleList.SelectedIndex);
            _sampleList.SelectedIndex = 0;
        }

        private void ShowSample(int index)
        {
            if (index < 0 || index >= _factories.Count)
            {
                return;
            }

            _hostPanel.SuspendLayout();
            while (_hostPanel.Controls.Count > 0)
            {
                var old = _hostPanel.Controls[0];
                _hostPanel.Controls.RemoveAt(0);
                old.Dispose();
            }

            var sample = _factories[index]();
            sample.Dock = DockStyle.Fill;
            _hostPanel.Controls.Add(sample);
            _hostPanel.ResumeLayout();

            _infoBox.Text = BuildInfoText(sample);
        }

        private static string BuildInfoText(SampleControl sample)
        {
            return sample.Title + Environment.NewLine
                   + new string('=', sample.Title.Length) + Environment.NewLine
                   + sample.Description + Environment.NewLine + Environment.NewLine
                   + "---- Source ----" + Environment.NewLine
                   + sample.SourceCode;
        }
    }
}
