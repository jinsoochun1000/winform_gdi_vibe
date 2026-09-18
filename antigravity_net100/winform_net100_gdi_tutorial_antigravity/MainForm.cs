using System.Drawing;
using System.Windows.Forms;
using winform_net100_gdi_tutorial_antigravity.Common;
using winform_net100_gdi_tutorial_antigravity.Controls;
using winform_net100_gdi_tutorial_antigravity.Samples;

namespace winform_net100_gdi_tutorial_antigravity;

public partial class MainForm : Form
{
    private readonly List<IGdiSample> _samples;
    private IGdiSample? _currentSample;

    // UI 컴포넌트
    private Panel _headerPanel = null!;
    private Label _titleLabel = null!;
    private Label _subtitleLabel = null!;
    private SplitContainer _mainSplit = null!;
    private TreeView _treeView = null!;
    private SplitContainer _contentSplit = null!;
    private Panel _canvasHeader = null!;
    private Label _sampleTitleLabel = null!;
    private DoubleBufferedPanel _canvas = null!;
    private TabControl _tabControl = null!;
    private RichTextBox _rtbDescription = null!;
    private RichTextBox _rtbSourceCode = null!;
    private Button _btnCopyCode = null!;

    public MainForm()
    {
        _samples = SampleCatalog.GetAllSamples();
        InitializeComponent();
        PopulateSampleTree();
    }

    private void InitializeComponent()
    {
        SuspendLayout();

        // 1. Form 기본 설정
        Text = "GDI+ Interactive Tutorial - .NET 10 WinForms";
        ClientSize = new Size(1280, 840);
        MinimumSize = new Size(960, 640);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        BackColor = Color.FromArgb(240, 242, 245);

        // 2. 상단 헤더 배너
        _headerPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 65,
            BackColor = Color.FromArgb(24, 32, 54),
            Padding = new Padding(20, 10, 20, 10)
        };

        _titleLabel = new Label
        {
            Text = "🎨 GDI+ Graphics Programming Tutorial (.NET 10)",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 13F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(18, 10)
        };

        _subtitleLabel = new Label
        {
            Text = "기본 도형부터 고급 브러시, 텍스트 메트릭, ColorMatrix, 계층적 변환 및 인터랙티브 그래픽스까지 완벽 가이드",
            ForeColor = Color.FromArgb(174, 182, 196),
            Font = new Font("Segoe UI", 8.8F, FontStyle.Regular),
            AutoSize = true,
            Location = new Point(20, 36)
        };

        _headerPanel.Controls.Add(_titleLabel);
        _headerPanel.Controls.Add(_subtitleLabel);

        // 3. 메인 분할 (좌측 목차 vs 우측 콘텐츠)
        _mainSplit = new SplitContainer
        {
            Dock = DockStyle.Fill,
            SplitterDistance = 320,
            SplitterWidth = 6,
            BackColor = Color.FromArgb(220, 224, 230)
        };

        // 좌측: 카테고리 트리뷰 패널
        Panel treePanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(8)
        };

        Label treeHeader = new Label
        {
            Text = "📑 튜토리얼 학습 목록",
            Dock = DockStyle.Top,
            Height = 32,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(44, 62, 80),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(5, 0, 0, 0)
        };

        _treeView = new TreeView
        {
            Dock = DockStyle.Fill,
            BorderStyle = BorderStyle.None,
            Font = new Font("Segoe UI", 9.2F, FontStyle.Regular),
            ShowLines = true,
            ShowPlusMinus = true,
            FullRowSelect = true,
            ItemHeight = 26
        };
        _treeView.AfterSelect += TreeView_AfterSelect;

        treePanel.Controls.Add(_treeView);
        treePanel.Controls.Add(treeHeader);
        _mainSplit.Panel1.Controls.Add(treePanel);

        // 우측: 상단 캔버스 + 하단 설명/코드 분할
        _contentSplit = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Horizontal,
            SplitterDistance = 470,
            SplitterWidth = 6,
            BackColor = Color.FromArgb(220, 224, 230)
        };

        // 4. 우측 상단 캔버스 영역
        Panel canvasContainer = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White
        };

        _canvasHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 36,
            BackColor = Color.FromArgb(245, 247, 250),
            Padding = new Padding(12, 6, 12, 6)
        };

        _sampleTitleLabel = new Label
        {
            Text = "샘플을 선택하세요",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            ForeColor = Color.FromArgb(41, 128, 185),
            TextAlign = ContentAlignment.MiddleLeft
        };
        _canvasHeader.Controls.Add(_sampleTitleLabel);

        _canvas = new DoubleBufferedPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White
        };
        _canvas.Paint += Canvas_Paint;
        _canvas.MouseDown += Canvas_MouseDown;
        _canvas.MouseMove += Canvas_MouseMove;
        _canvas.MouseUp += Canvas_MouseUp;

        canvasContainer.Controls.Add(_canvas);
        canvasContainer.Controls.Add(_canvasHeader);
        _contentSplit.Panel1.Controls.Add(canvasContainer);

        // 5. 우측 하단 설명 & 소스코드 탭 컨트롤
        _tabControl = new TabControl
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9F, FontStyle.Regular),
            Padding = new Point(14, 6)
        };

        // Tab 1: 설명 탭
        TabPage descTab = new TabPage("📖 학습 가이드 및 설명");
        _rtbDescription = new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            BorderStyle = BorderStyle.None,
            BackColor = Color.FromArgb(253, 253, 254),
            Font = new Font("Segoe UI", 9.8F, FontStyle.Regular),
            Padding = new Padding(12)
        };
        descTab.Controls.Add(_rtbDescription);

        // Tab 2: 소스코드 탭
        TabPage codeTab = new TabPage("💻 C# GDI+ 소스 코드");
        Panel codePanel = new Panel { Dock = DockStyle.Fill };

        Panel codeToolbar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 36,
            BackColor = Color.FromArgb(40, 44, 52),
            Padding = new Padding(8, 4, 8, 4)
        };

        _btnCopyCode = new Button
        {
            Text = "📋 소스코드 복사",
            Dock = DockStyle.Right,
            Width = 120,
            Height = 28,
            BackColor = Color.FromArgb(52, 152, 219),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        _btnCopyCode.FlatAppearance.BorderSize = 0;
        _btnCopyCode.Click += BtnCopyCode_Click;

        Label codeHint = new Label
        {
            Text = "💡 해당 기능의 핵심 GDI+ C# 렌더링 코드입니다.",
            ForeColor = Color.FromArgb(171, 178, 191),
            Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
            AutoSize = true,
            Location = new Point(8, 8)
        };

        codeToolbar.Controls.Add(codeHint);
        codeToolbar.Controls.Add(_btnCopyCode);

        _rtbSourceCode = new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            BorderStyle = BorderStyle.None,
            BackColor = Color.FromArgb(30, 30, 30),
            ForeColor = Color.FromArgb(220, 220, 220),
            Font = new Font("Consolas", 10F, FontStyle.Regular),
            WordWrap = false
        };

        codePanel.Controls.Add(_rtbSourceCode);
        codePanel.Controls.Add(codeToolbar);
        codeTab.Controls.Add(codePanel);

        _tabControl.TabPages.Add(descTab);
        _tabControl.TabPages.Add(codeTab);

        _contentSplit.Panel2.Controls.Add(_tabControl);

        _mainSplit.Panel2.Controls.Add(_contentSplit);

        // 6. 폼 컨트롤 조립
        Controls.Add(_mainSplit);
        Controls.Add(_headerPanel);

        ResumeLayout(false);
    }

    private void PopulateSampleTree()
    {
        _treeView.BeginUpdate();
        _treeView.Nodes.Clear();

        var grouped = _samples.GroupBy(s => s.Category);

        foreach (var group in grouped)
        {
            TreeNode categoryNode = new TreeNode(group.Key)
            {
                NodeFont = new Font(_treeView.Font, FontStyle.Bold)
            };

            foreach (var sample in group)
            {
                TreeNode sampleNode = new TreeNode(sample.Title)
                {
                    Tag = sample
                };
                categoryNode.Nodes.Add(sampleNode);
            }

            _treeView.Nodes.Add(categoryNode);
        }

        _treeView.ExpandAll();
        _treeView.EndUpdate();

        // 첫 번째 샘플 자동 선택
        if (_treeView.Nodes.Count > 0 && _treeView.Nodes[0].Nodes.Count > 0)
        {
            _treeView.SelectedNode = _treeView.Nodes[0].Nodes[0];
        }
    }

    private void TreeView_AfterSelect(object? sender, TreeViewEventArgs e)
    {
        if (e.Node?.Tag is IGdiSample sample)
        {
            SelectSample(sample);
        }
    }

    private void SelectSample(IGdiSample sample)
    {
        if (_currentSample != null)
        {
            if (_currentSample is SampleBase oldBase)
            {
                oldBase.Deactivate();
            }
            _currentSample.RequestRedraw -= OnSampleRequestRedraw;
        }

        _currentSample = sample;
        _currentSample.RequestRedraw += OnSampleRequestRedraw;

        if (_currentSample is SampleBase newBase)
        {
            newBase.Activate();
        }

        _sampleTitleLabel.Text = $"[{sample.Category}]  {sample.Title}";
        _rtbDescription.Text = sample.Description;
        _rtbSourceCode.Text = sample.SourceCode;

        _canvas.Invalidate();
    }

    private void OnSampleRequestRedraw()
    {
        if (InvokeRequired)
        {
            BeginInvoke(new Action(OnSampleRequestRedraw));
            return;
        }
        _canvas.Invalidate();
    }

    private void Canvas_Paint(object? sender, PaintEventArgs e)
    {
        e.Graphics.Clear(Color.White);

        if (_currentSample != null)
        {
            _currentSample.Render(e.Graphics, _canvas.ClientRectangle);
        }
        else
        {
            using Font f = new Font("Segoe UI", 12, FontStyle.Regular);
            e.Graphics.DrawString("좌측 목록에서 학습할 GDI+ 샘플을 선택하세요.", f, Brushes.Gray, 30, 30);
        }
    }

    private void Canvas_MouseDown(object? sender, MouseEventArgs e)
    {
        _currentSample?.OnMouseDown(e, _canvas.ClientRectangle);
    }

    private void Canvas_MouseMove(object? sender, MouseEventArgs e)
    {
        _currentSample?.OnMouseMove(e, _canvas.ClientRectangle);
    }

    private void Canvas_MouseUp(object? sender, MouseEventArgs e)
    {
        _currentSample?.OnMouseUp(e, _canvas.ClientRectangle);
    }

    private void BtnCopyCode_Click(object? sender, EventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(_rtbSourceCode.Text))
        {
            Clipboard.SetText(_rtbSourceCode.Text);
            MessageBox.Show("소스 코드가 클립보드에 복사되었습니다.", "코드 복사 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        if (_currentSample is SampleBase sb)
        {
            sb.Deactivate();
        }

        // Dispose 가능한 샘플들 정리
        foreach (var sample in _samples)
        {
            if (sample is IDisposable disp)
            {
                disp.Dispose();
            }
        }
    }
}
