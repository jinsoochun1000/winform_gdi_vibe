using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace antigravity_tank_level.Controls
{
    public enum TankAlarmState
    {
        Normal,
        LowWarning,
        LowLowCritical,
        HighWarning,
        HighHighCritical
    }

    [DefaultEvent(nameof(ValueChanged))]
    public class WaterTankControl : UserControl
    {
        private float _value = 50.0f; // 0 ~ 100%
        private string _tankName = "T-101 탱크";
        private string _fluidType = "공정 용수";
        private double _maxCapacity = 10000.0; // Liters
        private string _unit = "L";

        private float _lowLowAlarm = 5.0f;
        private float _lowAlarm = 15.0f;
        private float _highAlarm = 85.0f;
        private float _highHighAlarm = 95.0f;

        private Color _waterColorPrimary = Color.FromArgb(0, 180, 216);
        private Color _waterColorSecondary = Color.FromArgb(3, 104, 168);
        private Color _tankBorderColor = Color.FromArgb(70, 85, 110);

        public event EventHandler? ValueChanged;

        public WaterTankControl()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            DoubleBuffered = true;
            UpdateStyles();

            Size = new Size(260, 480);
            MinimumSize = new Size(220, 360);
            BackColor = Color.FromArgb(30, 36, 48);
            ForeColor = Color.White;
        }

        #region Properties

        [Category("Tank Properties")]
        [Description("현재 수위 백분율 (0 ~ 100%)")]
        [DefaultValue(50.0f)]
        public float Value
        {
            get => _value;
            set
            {
                float clamped = Math.Clamp(value, 0.0f, 100.0f);
                if (Math.Abs(_value - clamped) > 0.01f)
                {
                    _value = clamped;
                    Invalidate();
                    ValueChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        [Category("Tank Properties")]
        [Description("탱크 식별 명칭")]
        [DefaultValue("T-101 탱크")]
        public string TankName
        {
            get => _tankName;
            set { _tankName = value; Invalidate(); }
        }

        [Category("Tank Properties")]
        [Description("유체 종류/설명")]
        [DefaultValue("공정 용수")]
        public string FluidType
        {
            get => _fluidType;
            set { _fluidType = value; Invalidate(); }
        }

        [Category("Tank Properties")]
        [Description("탱크 최대 용량")]
        [DefaultValue(10000.0)]
        public double MaxCapacity
        {
            get => _maxCapacity;
            set { _maxCapacity = value; Invalidate(); }
        }

        [Category("Tank Properties")]
        [Description("용량 단위")]
        [DefaultValue("L")]
        public string Unit
        {
            get => _unit;
            set { _unit = value; Invalidate(); }
        }

        [Category("Tank Properties")]
        [Description("현재 유체 체적 계산값")]
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public double CurrentVolume => (_value / 100.0) * _maxCapacity;

        [Category("Tank Alarm Thresholds")]
        [DefaultValue(5.0f)]
        public float LowLowAlarm
        {
            get => _lowLowAlarm;
            set { _lowLowAlarm = value; Invalidate(); }
        }

        [Category("Tank Alarm Thresholds")]
        [DefaultValue(15.0f)]
        public float LowAlarm
        {
            get => _lowAlarm;
            set { _lowAlarm = value; Invalidate(); }
        }

        [Category("Tank Alarm Thresholds")]
        [DefaultValue(85.0f)]
        public float HighAlarm
        {
            get => _highAlarm;
            set { _highAlarm = value; Invalidate(); }
        }

        [Category("Tank Alarm Thresholds")]
        [DefaultValue(95.0f)]
        public float HighHighAlarm
        {
            get => _highHighAlarm;
            set { _highHighAlarm = value; Invalidate(); }
        }

        [Category("Tank Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color WaterColorPrimary
        {
            get => _waterColorPrimary;
            set { _waterColorPrimary = value; Invalidate(); }
        }

        [Category("Tank Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color WaterColorSecondary
        {
            get => _waterColorSecondary;
            set { _waterColorSecondary = value; Invalidate(); }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public TankAlarmState AlarmState
        {
            get
            {
                if (_value <= _lowLowAlarm) return TankAlarmState.LowLowCritical;
                if (_value <= _lowAlarm) return TankAlarmState.LowWarning;
                if (_value >= _highHighAlarm) return TankAlarmState.HighHighCritical;
                if (_value >= _highAlarm) return TankAlarmState.HighWarning;
                return TankAlarmState.Normal;
            }
        }

        #endregion

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            int w = Width;
            int h = Height;

            // 1. Outer Card Background & Border
            using (var cardBrush = new SolidBrush(BackColor))
            using (var cardBorderPen = new Pen(Color.FromArgb(45, 55, 72), 1.5f))
            {
                var cardRect = new Rectangle(0, 0, w - 1, h - 1);
                using var cardPath = CreateRoundedRectangle(cardRect, 10);
                g.FillPath(cardBrush, cardPath);
                g.DrawPath(cardBorderPen, cardPath);
            }

            // 2. Header Section (Title & Fluid Type & Alarm Badge)
            DrawHeader(g, w);

            // 3. Main Tank Vessel Dimensions
            int tankPaddingX = 36;
            int rulerWidth = 42;
            int tankTop = 72;
            int readoutHeight = 65;
            int tankBottom = h - readoutHeight - 15;
            int tankHeight = Math.Max(50, tankBottom - tankTop);
            int tankWidth = Math.Max(50, w - tankPaddingX * 2 - rulerWidth);
            int tankLeft = tankPaddingX;

            var tankRect = new Rectangle(tankLeft, tankTop, tankWidth, tankHeight);

            // 4. Draw Tank Vessel (Glass / Steel Vessel)
            DrawTankVessel(g, tankRect);

            // 5. Draw Liquid
            DrawLiquid(g, tankRect);

            // 6. Draw Scale & Ticks
            DrawScale(g, tankRect, rulerWidth);

            // 7. Draw Alarm Threshold Reference Lines on Tank
            DrawAlarmLines(g, tankRect);

            // 8. Digital Level Readout Card at Bottom
            var readoutRect = new Rectangle(12, h - readoutHeight - 10, w - 24, readoutHeight);
            DrawReadout(g, readoutRect);
        }

        private void DrawHeader(Graphics g, int width)
        {
            // Tank Name
            using (var nameFont = new Font("맑은 고딕", 11.0f, FontStyle.Bold))
            using (var nameBrush = new SolidBrush(Color.FromArgb(240, 245, 255)))
            {
                g.DrawString(_tankName, nameFont, nameBrush, 12, 12);
            }

            // Fluid Type
            using (var subFont = new Font("맑은 고딕", 8.5f, FontStyle.Regular))
            using (var subBrush = new SolidBrush(Color.FromArgb(145, 160, 185)))
            {
                g.DrawString(_fluidType, subFont, subBrush, 13, 33);
            }

            // Status Alarm Pill Badge
            TankAlarmState state = AlarmState;
            string badgeText;
            Color badgeBg;
            Color badgeFg = Color.White;

            switch (state)
            {
                case TankAlarmState.LowLowCritical:
                    badgeText = "갈수 위험";
                    badgeBg = Color.FromArgb(220, 38, 38);
                    break;
                case TankAlarmState.LowWarning:
                    badgeText = "저수위 경고";
                    badgeBg = Color.FromArgb(217, 119, 6);
                    break;
                case TankAlarmState.HighHighCritical:
                    badgeText = "만수/과충전";
                    badgeBg = Color.FromArgb(220, 38, 38);
                    break;
                case TankAlarmState.HighWarning:
                    badgeText = "고수위 경고";
                    badgeBg = Color.FromArgb(217, 119, 6);
                    break;
                default:
                    badgeText = "정상 가동";
                    badgeBg = Color.FromArgb(16, 149, 93);
                    break;
            }

            using var badgeFont = new Font("맑은 고딕", 8.0f, FontStyle.Bold);
            SizeF textSize = g.MeasureString(badgeText, badgeFont);
            int badgeW = (int)textSize.Width + 14;
            int badgeH = 22;
            int badgeX = width - badgeW - 12;
            int badgeY = 14;

            var badgeRect = new Rectangle(badgeX, badgeY, badgeW, badgeH);
            using (var badgeBrush = new SolidBrush(badgeBg))
            using (var badgePath = CreateRoundedRectangle(badgeRect, 6))
            {
                g.FillPath(badgeBrush, badgePath);
            }

            using (var textBrush = new SolidBrush(badgeFg))
            {
                var sf = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };
                g.DrawString(badgeText, badgeFont, textBrush, badgeRect, sf);
            }

            // Divider Line
            using var divPen = new Pen(Color.FromArgb(45, 55, 72), 1f);
            g.DrawLine(divPen, 10, 56, width - 10, 56);
        }

        private void DrawTankVessel(Graphics g, Rectangle rect)
        {
            // Tank Body Background with subtle cylindrical gradient
            using var tankPath = CreateRoundedRectangle(rect, 12);

            using (var fillBrush = new LinearGradientBrush(
                rect,
                Color.FromArgb(22, 28, 38),
                Color.FromArgb(15, 19, 26),
                LinearGradientMode.Horizontal))
            {
                var blend = new ColorBlend(3)
                {
                    Colors = new[]
                    {
                        Color.FromArgb(32, 40, 54),
                        Color.FromArgb(18, 23, 31),
                        Color.FromArgb(28, 36, 48)
                    },
                    Positions = new[] { 0.0f, 0.5f, 1.0f }
                };
                fillBrush.InterpolationColors = blend;
                g.FillPath(fillBrush, tankPath);
            }

            // Subtle inner grid lines in tank background
            using var gridPen = new Pen(Color.FromArgb(35, 45, 60), 1f);
            for (int i = 1; i <= 9; i++)
            {
                int y = rect.Bottom - (int)(rect.Height * (i / 10.0f));
                g.DrawLine(gridPen, rect.Left + 2, y, rect.Right - 2, y);
            }
        }

        private void DrawLiquid(Graphics g, Rectangle tankRect)
        {
            if (_value <= 0.01f)
            {
                // Draw outline only
                using var tankPathEmpty = CreateRoundedRectangle(tankRect, 12);
                using var borderPenEmpty = new Pen(_tankBorderColor, 2f);
                g.DrawPath(borderPenEmpty, tankPathEmpty);
                return;
            }

            int liquidHeight = (int)Math.Round(tankRect.Height * (_value / 100.0f));
            liquidHeight = Math.Min(liquidHeight, tankRect.Height);
            int liquidTop = tankRect.Bottom - liquidHeight;

            var liquidRect = new Rectangle(tankRect.Left, liquidTop, tankRect.Width, liquidHeight);

            // Clip within the tank rounded container
            GraphicsState state = g.Save();
            using (var tankPath = CreateRoundedRectangle(tankRect, 12))
            {
                g.SetClip(tankPath);

                // Liquid Body Gradient
                using (var liquidBrush = new LinearGradientBrush(
                    liquidRect,
                    _waterColorPrimary,
                    _waterColorSecondary,
                    LinearGradientMode.Horizontal))
                {
                    var blend = new ColorBlend(3)
                    {
                        Colors = new[]
                        {
                            Color.FromArgb(210, _waterColorPrimary),
                            Color.FromArgb(240, _waterColorSecondary),
                            Color.FromArgb(220, _waterColorPrimary)
                        },
                        Positions = new[] { 0.0f, 0.45f, 1.0f }
                    };
                    liquidBrush.InterpolationColors = blend;
                    g.FillRectangle(liquidBrush, liquidRect);
                }

                // Surface Highlight line at the top
                if (liquidHeight > 1)
                {
                    int meniscusH = Math.Min(6, liquidHeight);
                    var surfaceRect = new Rectangle(tankRect.Left, liquidTop, tankRect.Width, meniscusH);
                    using var surfaceBrush = new LinearGradientBrush(
                        surfaceRect,
                        Color.FromArgb(170, 255, 255, 255),
                        Color.FromArgb(10, 255, 255, 255),
                        LinearGradientMode.Vertical);
                    g.FillRectangle(surfaceBrush, surfaceRect);

                    using var surfLinePen = new Pen(Color.FromArgb(240, 255, 255, 255), 1.8f);
                    g.DrawLine(surfLinePen, tankRect.Left + 1, liquidTop, tankRect.Right - 1, liquidTop);
                }

                // Vertical Cylindrical Specular Glare
                int glareWidth = Math.Max(5, tankRect.Width / 5);
                var glareRect = new Rectangle(tankRect.Left + 10, liquidTop, glareWidth, liquidHeight);
                using (var glareBrush = new LinearGradientBrush(
                    glareRect,
                    Color.FromArgb(60, 255, 255, 255),
                    Color.FromArgb(0, 255, 255, 255),
                    LinearGradientMode.Horizontal))
                {
                    g.FillRectangle(glareBrush, glareRect);
                }
            }
            g.Restore(state);

            // Draw Tank Shell Outer Border
            using (var tankPath = CreateRoundedRectangle(tankRect, 12))
            using (var borderPen = new Pen(_tankBorderColor, 2f))
            {
                g.DrawPath(borderPen, tankPath);
            }
        }

        private void DrawScale(Graphics g, Rectangle tankRect, int rulerWidth)
        {
            int rulerX = tankRect.Right + 6;
            using var tickPenMajor = new Pen(Color.FromArgb(180, 195, 215), 1.5f);
            using var tickPenMinor = new Pen(Color.FromArgb(90, 105, 125), 1f);
            using var scaleFont = new Font("Segoe UI", 7.5f, FontStyle.Regular);
            using var fontBrush = new SolidBrush(Color.FromArgb(160, 175, 195));

            for (int i = 0; i <= 10; i++)
            {
                float pct = i * 10f;
                int y = tankRect.Bottom - (int)Math.Round(tankRect.Height * (pct / 100.0f));

                bool isMajor = (i % 2 == 0);
                int tickLen = isMajor ? 8 : 4;

                g.DrawLine(isMajor ? tickPenMajor : tickPenMinor, rulerX, y, rulerX + tickLen, y);

                if (isMajor)
                {
                    string label = $"{pct:0}%";
                    g.DrawString(label, scaleFont, fontBrush, rulerX + tickLen + 3, y - 6);
                }
            }
        }

        private void DrawAlarmLines(Graphics g, Rectangle tankRect)
        {
            // High-High Limit (Critical Red)
            DrawThresholdLine(g, tankRect, _highHighAlarm, Color.FromArgb(239, 68, 68), "HH");
            // High Limit (Warning Orange)
            DrawThresholdLine(g, tankRect, _highAlarm, Color.FromArgb(245, 158, 11), "H");
            // Low Limit (Warning Orange)
            DrawThresholdLine(g, tankRect, _lowAlarm, Color.FromArgb(245, 158, 11), "L");
            // Low-Low Limit (Critical Red)
            DrawThresholdLine(g, tankRect, _lowLowAlarm, Color.FromArgb(239, 68, 68), "LL");
        }

        private void DrawThresholdLine(Graphics g, Rectangle tankRect, float levelPct, Color color, string tag)
        {
            if (levelPct < 0 || levelPct > 100) return;

            int y = tankRect.Bottom - (int)Math.Round(tankRect.Height * (levelPct / 100.0f));

            using var pen = new Pen(Color.FromArgb(180, color), 1f)
            {
                DashStyle = DashStyle.Dash
            };
            g.DrawLine(pen, tankRect.Left + 2, y, tankRect.Right - 2, y);

            // Small indicator tag on left
            using var brush = new SolidBrush(Color.FromArgb(220, color));
            using var font = new Font("Segoe UI", 6.5f, FontStyle.Bold);
            g.DrawString(tag, font, brush, tankRect.Left - 22, y - 6);
        }

        private void DrawReadout(Graphics g, Rectangle rect)
        {
            // Readout card background
            using (var bgBrush = new SolidBrush(Color.FromArgb(18, 22, 30)))
            using (var borderPen = new Pen(Color.FromArgb(45, 55, 72), 1f))
            using (var path = CreateRoundedRectangle(rect, 8))
            {
                g.FillPath(bgBrush, path);
                g.DrawPath(borderPen, path);
            }

            // Percentage Value
            string pctString = $"{_value:0.0} %";
            using (var pctFont = new Font("Segoe UI", 15.0f, FontStyle.Bold))
            using (var pctBrush = new SolidBrush(_waterColorPrimary))
            {
                g.DrawString(pctString, pctFont, pctBrush, rect.Left + 10, rect.Top + 6);
            }

            // Volume String
            double vol = CurrentVolume;
            string volString = $"{vol:N0} / {_maxCapacity:N0} {_unit}";
            using (var volFont = new Font("맑은 고딕", 8.5f, FontStyle.Regular))
            using (var volBrush = new SolidBrush(Color.FromArgb(170, 185, 205)))
            {
                g.DrawString(volString, volFont, volBrush, rect.Left + 12, rect.Top + 36);
            }
        }

        private static GraphicsPath CreateRoundedRectangle(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            if (rect.Width <= 0 || rect.Height <= 0) return path;

            int diameter = radius * 2;
            var arcRect = new Rectangle(rect.Location, new Size(diameter, diameter));

            // Top-left arc
            path.AddArc(arcRect, 180, 90);

            // Top-right arc
            arcRect.X = rect.Right - diameter;
            path.AddArc(arcRect, 270, 90);

            // Bottom-right arc
            arcRect.Y = rect.Bottom - diameter;
            path.AddArc(arcRect, 0, 90);

            // Bottom-left arc
            arcRect.X = rect.Left;
            path.AddArc(arcRect, 90, 90);

            path.CloseFigure();
            return path;
        }
    }
}
