using System.Drawing;
using System.Windows.Forms;
using winform_net45_gdi_tutorial_cursor.Controls;

namespace winform_net45_gdi_tutorial_cursor
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private SplitContainer splitMain;
        private TreeView treeSamples;
        private SplitContainer splitRight;
        private Panel panelHeader;
        private Label labelTitle;
        private Label labelDescription;
        private CanvasPanel canvasPanel;
        private RichTextBox textSource;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.splitMain = new SplitContainer();
            this.treeSamples = new TreeView();
            this.splitRight = new SplitContainer();
            this.panelHeader = new Panel();
            this.labelTitle = new Label();
            this.labelDescription = new Label();
            this.canvasPanel = new CanvasPanel();
            this.textSource = new RichTextBox();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            this.splitRight.Panel1.SuspendLayout();
            this.splitRight.Panel2.SuspendLayout();
            this.splitRight.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            //
            // splitMain
            //
            this.splitMain.Dock = DockStyle.Fill;
            this.splitMain.FixedPanel = FixedPanel.Panel1;
            this.splitMain.Location = new Point(0, 0);
            this.splitMain.Name = "splitMain";
            this.splitMain.Size = new Size(1184, 761);
            this.splitMain.SplitterDistance = 250;
            this.splitMain.TabIndex = 0;
            //
            // treeSamples
            //
            this.treeSamples.Dock = DockStyle.Fill;
            this.treeSamples.Font = new Font("Segoe UI", 9F);
            this.treeSamples.HideSelection = false;
            this.treeSamples.Location = new Point(0, 0);
            this.treeSamples.Name = "treeSamples";
            this.treeSamples.Size = new Size(250, 761);
            this.treeSamples.TabIndex = 0;
            this.treeSamples.AfterSelect += new TreeViewEventHandler(this.treeSamples_AfterSelect);
            this.splitMain.Panel1.Controls.Add(this.treeSamples);
            //
            // splitRight
            //
            this.splitRight.Dock = DockStyle.Fill;
            this.splitRight.Location = new Point(0, 0);
            this.splitRight.Name = "splitRight";
            this.splitRight.Orientation = Orientation.Horizontal;
            this.splitRight.Size = new Size(930, 761);
            this.splitRight.SplitterDistance = 430;
            this.splitRight.TabIndex = 0;
            this.splitMain.Panel2.Controls.Add(this.splitRight);
            //
            // panelHeader
            //
            this.panelHeader.Controls.Add(this.labelDescription);
            this.panelHeader.Controls.Add(this.labelTitle);
            this.panelHeader.Dock = DockStyle.Top;
            this.panelHeader.Location = new Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Padding = new Padding(12, 10, 12, 8);
            this.panelHeader.Size = new Size(930, 64);
            this.panelHeader.TabIndex = 0;
            //
            // labelTitle
            //
            this.labelTitle.AutoSize = true;
            this.labelTitle.Dock = DockStyle.Top;
            this.labelTitle.Font = new Font("Segoe UI Semibold", 12F);
            this.labelTitle.Location = new Point(12, 10);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new Size(220, 21);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "GDI+ 샘플을 선택하세요";
            //
            // labelDescription
            //
            this.labelDescription.Dock = DockStyle.Fill;
            this.labelDescription.Font = new Font("Segoe UI", 9F);
            this.labelDescription.ForeColor = Color.DimGray;
            this.labelDescription.Location = new Point(12, 31);
            this.labelDescription.Name = "labelDescription";
            this.labelDescription.Size = new Size(906, 25);
            this.labelDescription.TabIndex = 1;
            this.labelDescription.Text = "왼쪽 목록에서 항목을 고르면 그리기 결과와 C# 소스를 함께 볼 수 있습니다.";
            this.labelDescription.TextAlign = ContentAlignment.MiddleLeft;
            //
            // canvasPanel
            //
            this.canvasPanel.BackColor = Color.White;
            this.canvasPanel.Dock = DockStyle.Fill;
            this.canvasPanel.Location = new Point(0, 64);
            this.canvasPanel.Name = "canvasPanel";
            this.canvasPanel.Padding = new Padding(8);
            this.canvasPanel.Size = new Size(930, 366);
            this.canvasPanel.TabIndex = 1;
            this.canvasPanel.Paint += new PaintEventHandler(this.canvasPanel_Paint);
            //
            // textSource
            //
            this.textSource.BackColor = Color.FromArgb(30, 30, 30);
            this.textSource.DetectUrls = false;
            this.textSource.Dock = DockStyle.Fill;
            this.textSource.Font = new Font("Consolas", 9.75F);
            this.textSource.ForeColor = Color.Gainsboro;
            this.textSource.Location = new Point(0, 0);
            this.textSource.Name = "textSource";
            this.textSource.ReadOnly = true;
            this.textSource.Size = new Size(930, 327);
            this.textSource.TabIndex = 0;
            this.textSource.Text = string.Empty;
            this.textSource.WordWrap = false;
            //
            // splitRight panels
            //
            this.splitRight.Panel1.Controls.Add(this.canvasPanel);
            this.splitRight.Panel1.Controls.Add(this.panelHeader);
            this.splitRight.Panel2.Controls.Add(this.textSource);
            //
            // MainForm
            //
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1184, 761);
            this.Controls.Add(this.splitMain);
            this.Font = new Font("Segoe UI", 9F);
            this.MinimumSize = new Size(900, 600);
            this.Name = "MainForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "winform_net45_gdi_tutorial_cursor - GDI+ 샘플 학습";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            this.splitMain.ResumeLayout(false);
            this.splitRight.Panel1.ResumeLayout(false);
            this.splitRight.Panel2.ResumeLayout(false);
            this.splitRight.ResumeLayout(false);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
