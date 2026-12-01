using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using winform_net45_gdi_tutorial_cursor.Samples;

namespace winform_net45_gdi_tutorial_cursor
{
    public partial class MainForm : Form
    {
        private static readonly string[] Keywords = new string[]
        {
            "using", "namespace", "public", "private", "protected", "internal",
            "class", "interface", "void", "string", "int", "new", "return",
            "if", "else", "for", "foreach", "in", "this", "get", "set",
            "true", "false", "null", "typeof", "as", "is", "static",
            "override", "virtual", "abstract", "partial", "const", "readonly"
        };

        private IGdiSample _currentSample;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            IList<IGdiSample> samples = SampleCatalog.All();
            Dictionary<string, TreeNode> categories = new Dictionary<string, TreeNode>();

            for (int i = 0; i < samples.Count; i++)
            {
                IGdiSample sample = samples[i];
                TreeNode categoryNode;
                if (!categories.TryGetValue(sample.Category, out categoryNode))
                {
                    categoryNode = new TreeNode(sample.Category);
                    categories.Add(sample.Category, categoryNode);
                    treeSamples.Nodes.Add(categoryNode);
                }

                TreeNode sampleNode = new TreeNode(sample.Title);
                sampleNode.Tag = sample;
                categoryNode.Nodes.Add(sampleNode);
            }

            treeSamples.ExpandAll();
            if (treeSamples.Nodes.Count > 0 && treeSamples.Nodes[0].Nodes.Count > 0)
            {
                treeSamples.SelectedNode = treeSamples.Nodes[0].Nodes[0];
            }
        }

        private void treeSamples_AfterSelect(object sender, TreeViewEventArgs e)
        {
            IGdiSample sample = e.Node != null ? e.Node.Tag as IGdiSample : null;
            _currentSample = sample;

            if (sample == null)
            {
                labelTitle.Text = e.Node != null ? e.Node.Text : "GDI+ 샘플을 선택하세요";
                labelDescription.Text = "하위 항목을 선택하면 그리기 결과와 소스가 표시됩니다.";
                textSource.Text = string.Empty;
            }
            else
            {
                labelTitle.Text = sample.Title;
                labelDescription.Text = sample.Description;
                ShowSource(SourceLoader.Load(sample));
            }

            canvasPanel.Invalidate();
        }

        private void canvasPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);

            Rectangle bounds = canvasPanel.ClientRectangle;
            bounds.Inflate(-16, -16);

            if (_currentSample == null)
            {
                using (Font font = new Font("Segoe UI", 12F))
                using (SolidBrush brush = new SolidBrush(Color.Gray))
                {
                    g.DrawString("왼쪽에서 GDI+ 샘플을 선택하세요.", font, brush, bounds.Location);
                }

                return;
            }

            _currentSample.Draw(g, bounds);
        }

        private void ShowSource(string source)
        {
            textSource.Clear();
            textSource.Text = source ?? string.Empty;
            ApplySimpleHighlight();
            textSource.SelectionStart = 0;
            textSource.SelectionLength = 0;
        }

        private void ApplySimpleHighlight()
        {
            string text = textSource.Text;
            if (string.IsNullOrEmpty(text))
            {
                return;
            }

            Color keywordColor = Color.FromArgb(86, 156, 214);
            Color commentColor = Color.FromArgb(87, 166, 74);
            Color stringColor = Color.FromArgb(214, 157, 133);

            HighlightComments(text, commentColor);
            HighlightStrings(text, stringColor);

            for (int i = 0; i < Keywords.Length; i++)
            {
                HighlightKeyword(text, Keywords[i], keywordColor);
            }
        }

        private void HighlightKeyword(string text, string keyword, Color color)
        {
            int start = 0;
            while (start < text.Length)
            {
                int index = text.IndexOf(keyword, start, StringComparison.Ordinal);
                if (index < 0)
                {
                    break;
                }

                bool leftOk = index == 0 || !IsIdentifierChar(text[index - 1]);
                int end = index + keyword.Length;
                bool rightOk = end >= text.Length || !IsIdentifierChar(text[end]);
                if (leftOk && rightOk && !IsInsideCommentOrString(text, index))
                {
                    textSource.Select(index, keyword.Length);
                    textSource.SelectionColor = color;
                }

                start = index + keyword.Length;
            }
        }

        private void HighlightComments(string text, Color color)
        {
            int i = 0;
            while (i < text.Length)
            {
                if (i < text.Length - 1 && text[i] == '/' && text[i + 1] == '/')
                {
                    int end = text.IndexOf('\n', i);
                    if (end < 0)
                    {
                        end = text.Length;
                    }

                    textSource.Select(i, end - i);
                    textSource.SelectionColor = color;
                    i = end;
                }
                else
                {
                    i++;
                }
            }
        }

        private void HighlightStrings(string text, Color color)
        {
            int i = 0;
            while (i < text.Length)
            {
                if (text[i] == '"' && !IsInsideLineComment(text, i))
                {
                    int end = i + 1;
                    while (end < text.Length)
                    {
                        if (text[end] == '"' && text[end - 1] != '\\')
                        {
                            end++;
                            break;
                        }

                        end++;
                    }

                    textSource.Select(i, end - i);
                    textSource.SelectionColor = color;
                    i = end;
                }
                else
                {
                    i++;
                }
            }
        }

        private static bool IsIdentifierChar(char c)
        {
            return char.IsLetterOrDigit(c) || c == '_';
        }

        private static bool IsInsideLineComment(string text, int index)
        {
            int lineStart = text.LastIndexOf('\n', index);
            lineStart = lineStart < 0 ? 0 : lineStart + 1;
            int comment = text.IndexOf("//", lineStart, StringComparison.Ordinal);
            return comment >= 0 && comment < index;
        }

        private static bool IsInsideCommentOrString(string text, int index)
        {
            if (IsInsideLineComment(text, index))
            {
                return true;
            }

            bool inString = false;
            for (int i = 0; i < index; i++)
            {
                if (text[i] == '"' && (i == 0 || text[i - 1] != '\\'))
                {
                    if (!IsInsideLineComment(text, i))
                    {
                        inString = !inString;
                    }
                }
            }

            return inString;
        }
    }
}
