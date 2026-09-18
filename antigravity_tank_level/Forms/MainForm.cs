using System;
using System.Drawing;
using System.Windows.Forms;
using antigravity_tank_level.Controls;

namespace antigravity_tank_level.Forms
{
    public class MainForm : Form
    {
        private WaterTankControl _tank1 = null!;
        private WaterTankControl _tank2 = null!;
        private WaterTankControl _tank3 = null!;

        private TrackBar _trackBar1 = null!;
        private TrackBar _trackBar2 = null!;
        private TrackBar _trackBar3 = null!;

        private Label _lblVal1 = null!;
        private Label _lblVal2 = null!;
        private Label _lblVal3 = null!;

        private Label _lblClock = null!;
        private Label _lblSystemStatus = null!;
        private Button _btnSimulation = null!;
        private System.Windows.Forms.Timer _clockTimer = null!;
        private System.Windows.Forms.Timer _simTimer = null!;

        private bool _isSimulating = false;
        private double _simStep1 = 0.5;
        private double _simStep2 = -0.7;
        private double _simStep3 = 0.3;

        private StatusStrip _statusStrip = null!;
        private ToolStripStatusLabel _statusLabel1 = null!;
        private ToolStripStatusLabel _statusLabel2 = null!;
        private ToolStripStatusLabel _statusLabelAlarm = null!;

        public MainForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "산업현장 물탱크 수위 모니터링 시스템 (SCADA HMI)";
            Size = new Size(1100, 780);
            MinimumSize = new Size(950, 720);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(17, 21, 28);
            ForeColor = Color.White;
            Font = new Font("맑은 고딕", 9f, FontStyle.Regular);

            // 1. Top Header Panel
            var headerPanel = CreateHeaderPanel();
            Controls.Add(headerPanel);

            // 2. Bottom Status Strip
            _statusStrip = new StatusStrip
            {
                BackColor = Color.FromArgb(24, 29, 39),
                ForeColor = Color.FromArgb(180, 190, 205),
                SizingGrip = true
            };
            _statusLabel1 = new ToolStripStatusLabel("● 통신 상태: 정상 (PLC Modbus TCP/IP Connected)")
            {
                ForeColor = Color.FromArgb(52, 211, 153)
            };
            _statusLabel2 = new ToolStripStatusLabel(" | 샘플링 주기: 100ms | 3개 수조 감시 활성")
            {
                ForeColor = Color.FromArgb(156, 163, 175)
            };
            _statusLabelAlarm = new ToolStripStatusLabel(" | 시스템 경보: 정상")
            {
                ForeColor = Color.FromArgb(52, 211, 153)
            };
            _statusStrip.Items.AddRange(new ToolStripItem[] { _statusLabel1, _statusLabel2, _statusLabelAlarm });
            Controls.Add(_statusStrip);

            // 3. Main Center Content (Tanks + Control TrackBars)
            var mainContainer = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20, 15, 20, 10),
                BackColor = Color.FromArgb(17, 21, 28)
            };

            var mainTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1
            };
            mainTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            mainTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            mainTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34f));
            mainTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            // Create Tank 1 Card (T-101 원수 저장 탱크)
            _tank1 = new WaterTankControl
            {
                Dock = DockStyle.Fill,
                TankName = "[TK-101] 원수 공급 탱크",
                FluidType = "원수 유입 라인 (Raw Water)",
                MaxCapacity = 10000.0,
                WaterColorPrimary = Color.FromArgb(0, 180, 216),
                WaterColorSecondary = Color.FromArgb(3, 104, 168),
                LowAlarm = 15f,
                LowLowAlarm = 5f,
                HighAlarm = 85f,
                HighHighAlarm = 95f,
                Value = 70.0f
            };
            var tank1Card = CreateTankControlCard(_tank1, out _trackBar1, out _lblVal1);
            mainTable.Controls.Add(tank1Card, 0, 0);

            // Create Tank 2 Card (T-102 공정 정제수 탱크)
            _tank2 = new WaterTankControl
            {
                Dock = DockStyle.Fill,
                TankName = "[TK-102] 공정 정제수 탱크",
                FluidType = "RO 정제 처리 라인 (Purified Water)",
                MaxCapacity = 15000.0,
                WaterColorPrimary = Color.FromArgb(14, 165, 233),
                WaterColorSecondary = Color.FromArgb(2, 132, 199),
                LowAlarm = 20f,
                LowLowAlarm = 8f,
                HighAlarm = 80f,
                HighHighAlarm = 92f,
                Value = 45.0f
            };
            var tank2Card = CreateTankControlCard(_tank2, out _trackBar2, out _lblVal2);
            mainTable.Controls.Add(tank2Card, 1, 0);

            // Create Tank 3 Card (T-103 소화 비상용수 탱크)
            _tank3 = new WaterTankControl
            {
                Dock = DockStyle.Fill,
                TankName = "[TK-103] 비상 소화수 탱크",
                FluidType = "소화 방재 라인 (Emergency Water)",
                MaxCapacity = 20000.0,
                WaterColorPrimary = Color.FromArgb(20, 184, 166),
                WaterColorSecondary = Color.FromArgb(13, 148, 136),
                LowAlarm = 25f,
                LowLowAlarm = 10f,
                HighAlarm = 90f,
                HighHighAlarm = 96f,
                Value = 88.0f
            };
            var tank3Card = CreateTankControlCard(_tank3, out _trackBar3, out _lblVal3);
            mainTable.Controls.Add(tank3Card, 2, 0);

            mainContainer.Controls.Add(mainTable);
            Controls.Add(mainContainer);

            // 4. Events Binding: TrackBar <-> Tank Sync
            BindTankTrackBar(_tank1, _trackBar1, _lblVal1);
            BindTankTrackBar(_tank2, _trackBar2, _lblVal2);
            BindTankTrackBar(_tank3, _trackBar3, _lblVal3);

            // 5. Timers (Clock & Auto Simulation)
            _clockTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            _clockTimer.Tick += (s, e) =>
            {
                _lblClock.Text = DateTime.Now.ToString("yyyy-MM-dd  HH:mm:ss");
            };
            _clockTimer.Start();

            _simTimer = new System.Windows.Forms.Timer { Interval = 100 };
            _simTimer.Tick += OnSimulationTick;

            UpdateGlobalAlarmStatus();
        }

        private Panel CreateHeaderPanel()
        {
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 65,
                BackColor = Color.FromArgb(24, 29, 39),
                Padding = new Padding(20, 10, 20, 10)
            };

            // Icon & Title
            var lblTitle = new Label
            {
                Text = "⚡ 산업현장 물탱크 수위 모니터링 시스템",
                Font = new Font("맑은 고딕", 14f, FontStyle.Bold),
                ForeColor = Color.FromArgb(243, 244, 246),
                AutoSize = true,
                Location = new Point(20, 18)
            };
            header.Controls.Add(lblTitle);

            var lblSub = new Label
            {
                Text = "SCADA / HMI Real-Time Level Monitoring & Control",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Regular),
                ForeColor = Color.FromArgb(156, 163, 175),
                AutoSize = true,
                Location = new Point(390, 24)
            };
            header.Controls.Add(lblSub);

            // Right side buttons and clock
            var rightFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 8, 10, 0)
            };

            _lblSystemStatus = new Label
            {
                Text = "● 시스템 정상",
                Font = new Font("맑은 고딕", 9.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 211, 153),
                BackColor = Color.FromArgb(32, 43, 40),
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 32,
                Width = 110,
                Margin = new Padding(0, 0, 10, 0)
            };
            rightFlow.Controls.Add(_lblSystemStatus);

            _btnSimulation = new Button
            {
                Text = "▶ 시뮬레이션 시작",
                Font = new Font("맑은 고딕", 9f, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(37, 99, 235),
                FlatStyle = FlatStyle.Flat,
                Height = 32,
                Width = 135,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 10, 0)
            };
            _btnSimulation.FlatAppearance.BorderSize = 0;
            _btnSimulation.Click += (s, e) => ToggleSimulation();
            rightFlow.Controls.Add(_btnSimulation);

            var btnResetAll = new Button
            {
                Text = "전체 50% 균등",
                Font = new Font("맑은 고딕", 8.5f, FontStyle.Regular),
                ForeColor = Color.FromArgb(209, 213, 219),
                BackColor = Color.FromArgb(45, 55, 72),
                FlatStyle = FlatStyle.Flat,
                Height = 32,
                Width = 100,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 15, 0)
            };
            btnResetAll.FlatAppearance.BorderSize = 0;
            btnResetAll.Click += (s, e) =>
            {
                _tank1.Value = 50.0f;
                _tank2.Value = 50.0f;
                _tank3.Value = 50.0f;
            };
            rightFlow.Controls.Add(btnResetAll);

            _lblClock = new Label
            {
                Text = DateTime.Now.ToString("yyyy-MM-dd  HH:mm:ss"),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(209, 213, 219),
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 32,
                AutoSize = true,
                Margin = new Padding(0, 5, 0, 0)
            };
            rightFlow.Controls.Add(_lblClock);

            header.Controls.Add(rightFlow);

            // Bottom border
            var sep = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 1,
                BackColor = Color.FromArgb(45, 55, 72)
            };
            header.Controls.Add(sep);

            return header;
        }

        private Panel CreateTankControlCard(WaterTankControl tank, out TrackBar trackBar, out Label lblVal)
        {
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(8),
                BackColor = Color.FromArgb(17, 21, 28)
            };

            // Main vertical layout inside card
            var cardTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Color.Transparent
            };
            cardTable.RowStyles.Add(new RowStyle(SizeType.Percent, 72f)); // Tank GDI+ Area
            cardTable.RowStyles.Add(new RowStyle(SizeType.Percent, 28f)); // Control Section

            // Top: Tank
            cardTable.Controls.Add(tank, 0, 0);

            // Bottom: TrackBar & Control buttons
            var ctrlPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(24, 29, 39),
                Padding = new Padding(10, 8, 10, 6)
            };

            // Border style for control section
            ctrlPanel.Paint += (s, e) =>
            {
                using var p = new Pen(Color.FromArgb(45, 55, 72), 1f);
                e.Graphics.DrawRectangle(p, 0, 0, ctrlPanel.Width - 1, ctrlPanel.Height - 1);
            };

            // Header line of control panel
            var headerFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 26,
                FlowDirection = FlowDirection.LeftToRight
            };

            var lblTitle = new Label
            {
                Text = "수위 조절 (TrackBar):",
                Font = new Font("맑은 고딕", 9f, FontStyle.Bold),
                ForeColor = Color.FromArgb(209, 213, 219),
                AutoSize = true,
                Margin = new Padding(0, 2, 4, 0)
            };
            headerFlow.Controls.Add(lblTitle);

            lblVal = new Label
            {
                Text = $"{tank.Value:0.0} %",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = tank.WaterColorPrimary,
                AutoSize = true,
                Margin = new Padding(0, 1, 0, 0)
            };
            headerFlow.Controls.Add(lblVal);
            ctrlPanel.Controls.Add(headerFlow);

            // TrackBar (0 to 100)
            trackBar = new TrackBar
            {
                Dock = DockStyle.Top,
                Minimum = 0,
                Maximum = 100,
                TickFrequency = 10,
                TickStyle = TickStyle.BottomRight,
                Value = (int)Math.Round(tank.Value),
                Height = 42,
                Cursor = Cursors.Hand
            };
            ctrlPanel.Controls.Add(trackBar);

            // Preset Buttons Panel
            var presetFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 32,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };

            var localTank = tank;
            var presets = new (string text, float val)[]
            {
                ("0% 비움", 0f),
                ("25%", 25f),
                ("50%", 50f),
                ("75%", 75f),
                ("100% 만수", 100f)
            };

            foreach (var (text, val) in presets)
            {
                var btn = new Button
                {
                    Text = text,
                    Width = 52,
                    Height = 26,
                    Font = new Font("맑은 고딕", 7.5f, FontStyle.Regular),
                    ForeColor = Color.FromArgb(209, 213, 219),
                    BackColor = Color.FromArgb(37, 45, 60),
                    FlatStyle = FlatStyle.Flat,
                    Margin = new Padding(1, 1, 2, 0),
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderSize = 0;
                float targetVal = val;
                btn.Click += (s, e) => localTank.Value = targetVal;
                presetFlow.Controls.Add(btn);
            }

            ctrlPanel.Controls.Add(presetFlow);

            cardTable.Controls.Add(ctrlPanel, 0, 1);
            card.Controls.Add(cardTable);
            return card;
        }

        private void BindTankTrackBar(WaterTankControl tank, TrackBar trackBar, Label lblVal)
        {
            // 1. TrackBar Scroll -> Tank Value
            trackBar.Scroll += (s, e) =>
            {
                tank.Value = trackBar.Value;
                lblVal.Text = $"{tank.Value:0.0} %";
                UpdateGlobalAlarmStatus();
            };

            // 2. Tank Value Changed (e.g. via Presets or Auto Sim) -> TrackBar & Label
            tank.ValueChanged += (s, e) =>
            {
                int intVal = (int)Math.Round(tank.Value);
                if (trackBar.Value != intVal)
                {
                    trackBar.Value = intVal;
                }
                lblVal.Text = $"{tank.Value:0.0} %";
                UpdateGlobalAlarmStatus();
            };
        }

        private void ToggleSimulation()
        {
            _isSimulating = !_isSimulating;
            if (_isSimulating)
            {
                _btnSimulation.Text = "⏹ 시뮬레이션 중지";
                _btnSimulation.BackColor = Color.FromArgb(220, 38, 38);
                _simTimer.Start();
            }
            else
            {
                _btnSimulation.Text = "▶ 시뮬레이션 시작";
                _btnSimulation.BackColor = Color.FromArgb(37, 99, 235);
                _simTimer.Stop();
            }
        }

        private void OnSimulationTick(object? sender, EventArgs e)
        {
            // Tank 1 simulation
            float val1 = _tank1.Value + (float)_simStep1;
            if (val1 >= 98f || val1 <= 5f) _simStep1 = -_simStep1;
            _tank1.Value = Math.Clamp(val1, 0f, 100f);

            // Tank 2 simulation
            float val2 = _tank2.Value + (float)_simStep2;
            if (val2 >= 95f || val2 <= 8f) _simStep2 = -_simStep2;
            _tank2.Value = Math.Clamp(val2, 0f, 100f);

            // Tank 3 simulation
            float val3 = _tank3.Value + (float)_simStep3;
            if (val3 >= 98f || val3 <= 12f) _simStep3 = -_simStep3;
            _tank3.Value = Math.Clamp(val3, 0f, 100f);
        }

        private void UpdateGlobalAlarmStatus()
        {
            int criticalCount = 0;
            int warningCount = 0;

            CheckAlarm(_tank1.AlarmState, ref criticalCount, ref warningCount);
            CheckAlarm(_tank2.AlarmState, ref criticalCount, ref warningCount);
            CheckAlarm(_tank3.AlarmState, ref criticalCount, ref warningCount);

            if (criticalCount > 0)
            {
                _lblSystemStatus.Text = $"⚠ 위험 경보 {criticalCount}건";
                _lblSystemStatus.ForeColor = Color.FromArgb(248, 113, 113);
                _lblSystemStatus.BackColor = Color.FromArgb(69, 26, 26);

                _statusLabelAlarm.Text = $" | 위험 경보: {criticalCount}건 발생 (과충전/갈수 발생)";
                _statusLabelAlarm.ForeColor = Color.FromArgb(248, 113, 113);
            }
            else if (warningCount > 0)
            {
                _lblSystemStatus.Text = $"▲ 주의 경보 {warningCount}건";
                _lblSystemStatus.ForeColor = Color.FromArgb(251, 191, 36);
                _lblSystemStatus.BackColor = Color.FromArgb(69, 50, 20);

                _statusLabelAlarm.Text = $" | 주의 경보: {warningCount}건 (수위 확인 요망)";
                _statusLabelAlarm.ForeColor = Color.FromArgb(251, 191, 36);
            }
            else
            {
                _lblSystemStatus.Text = "● 시스템 정상";
                _lblSystemStatus.ForeColor = Color.FromArgb(52, 211, 153);
                _lblSystemStatus.BackColor = Color.FromArgb(32, 43, 40);

                _statusLabelAlarm.Text = " | 시스템 경보: 전 수조 정상 가동 중";
                _statusLabelAlarm.ForeColor = Color.FromArgb(52, 211, 153);
            }
        }

        private static void CheckAlarm(TankAlarmState state, ref int critical, ref int warning)
        {
            if (state == TankAlarmState.LowLowCritical || state == TankAlarmState.HighHighCritical)
            {
                critical++;
            }
            else if (state == TankAlarmState.LowWarning || state == TankAlarmState.HighWarning)
            {
                warning++;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _clockTimer?.Dispose();
                _simTimer?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
