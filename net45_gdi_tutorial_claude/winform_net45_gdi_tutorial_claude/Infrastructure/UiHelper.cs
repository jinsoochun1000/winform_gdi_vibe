using System;
using System.Drawing;
using System.Windows.Forms;

namespace GdiTutorial.Infrastructure
{
    /// <summary>
    /// 샘플마다 반복되는 "옵션 UI(트랙바/콤보박스/체크박스 등) 생성" 코드를 줄여주는 헬퍼.
    /// </summary>
    public static class UiHelper
    {
        public static TrackBar AddTrackBar(FlowLayoutPanel host, string caption, int min, int max, int value, Action<int> onChange)
        {
            Label captionLabel;
            var group = CreateGroup(caption, out captionLabel, 150);

            var trackBar = new TrackBar
            {
                Minimum = min,
                Maximum = max,
                Value = value,
                Width = 150,
                Height = 30,
                TickStyle = TickStyle.None,
                AutoSize = false
            };

            captionLabel.Text = caption + ": " + value;
            trackBar.ValueChanged += (s, e) =>
            {
                captionLabel.Text = caption + ": " + trackBar.Value;
                onChange(trackBar.Value);
            };

            group.Controls.Add(trackBar);
            host.Controls.Add(group);
            return trackBar;
        }

        public static ComboBox AddCombo(FlowLayoutPanel host, string caption, string[] items, int selectedIndex, Action<int> onChange)
        {
            Label captionLabel;
            var group = CreateGroup(caption, out captionLabel, 150);

            var combo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 150 };
            combo.Items.AddRange(items);
            combo.SelectedIndex = selectedIndex;
            combo.SelectedIndexChanged += (s, e) => onChange(combo.SelectedIndex);

            group.Controls.Add(combo);
            host.Controls.Add(group);
            return combo;
        }

        public static ComboBox AddEnumCombo<T>(FlowLayoutPanel host, string caption, T initial, Action<T> onChange) where T : struct
        {
            Label captionLabel;
            var group = CreateGroup(caption, out captionLabel, 150);

            var combo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 150 };
            combo.Items.AddRange(Enum.GetNames(typeof(T)));
            combo.SelectedItem = initial.ToString();
            combo.SelectedIndexChanged += (s, e) =>
            {
                var value = (T)Enum.Parse(typeof(T), (string)combo.SelectedItem);
                onChange(value);
            };

            group.Controls.Add(combo);
            host.Controls.Add(group);
            return combo;
        }

        public static CheckBox AddCheckBox(FlowLayoutPanel host, string text, bool initial, Action<bool> onChange)
        {
            var checkBox = new CheckBox
            {
                Text = text,
                Checked = initial,
                AutoSize = true,
                Margin = new Padding(6, 16, 6, 6)
            };
            checkBox.CheckedChanged += (s, e) => onChange(checkBox.Checked);
            host.Controls.Add(checkBox);
            return checkBox;
        }

        public static Button AddColorButton(FlowLayoutPanel host, string caption, Color initial, Action<Color> onChange)
        {
            Label captionLabel;
            var group = CreateGroup(caption, out captionLabel, 90);

            var button = new Button { Width = 90, Height = 24, BackColor = initial, FlatStyle = FlatStyle.Popup };
            button.Click += (s, e) =>
            {
                using (var dlg = new ColorDialog { Color = button.BackColor })
                {
                    if (dlg.ShowDialog() == DialogResult.OK)
                    {
                        button.BackColor = dlg.Color;
                        onChange(dlg.Color);
                    }
                }
            };

            group.Controls.Add(button);
            host.Controls.Add(group);
            return button;
        }

        public static Button AddButton(FlowLayoutPanel host, string text, EventHandler onClick)
        {
            var button = new Button
            {
                Text = text,
                AutoSize = true,
                Margin = new Padding(6, 16, 6, 6)
            };
            button.Click += onClick;
            host.Controls.Add(button);
            return button;
        }

        private static FlowLayoutPanel CreateGroup(string caption, out Label captionLabel, int width)
        {
            var group = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                AutoSize = true,
                WrapContents = false,
                Margin = new Padding(6, 4, 14, 6)
            };

            captionLabel = new Label { AutoSize = true, Width = width, Text = caption };
            group.Controls.Add(captionLabel);
            return group;
        }
    }
}
