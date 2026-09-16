using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.ComponentModel;

namespace winform_net10_gdi_tutorial_codex;

public partial class Form1 : Form
{
    private readonly DrawingCanvas canvas = new() { Dock = DockStyle.Fill };
    private readonly ComboBox selector = new() { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Label heading = new() { AutoSize = true, Font = new Font("Segoe UI", 15, FontStyle.Bold) };
    private readonly Label description = new() { AutoSize = true, MaximumSize = new Size(245, 0), ForeColor = Color.DimGray };
    private readonly CheckBox smooth = new() { Text = "Anti-aliasing", Checked = true, AutoSize = true };
    private readonly CheckBox guides = new() { Text = "Guide lines", Checked = true, AutoSize = true };
    private readonly (string title, string desc)[] demos =
    [
        ("01. Lines & Pens", "Pen의 두께, 끝 모양(LineCap), 점선(DashStyle)을 확인합니다."),
        ("02. Shapes & Brushes", "SolidBrush, HatchBrush, LinearGradientBrush로 도형을 채웁니다."),
        ("03. Paths & Regions", "GraphicsPath로 복합 도형을 만들고 클리핑합니다."),
        ("04. Text Rendering", "Font, StringFormat, TextRenderingHint를 이용한 텍스트입니다."),
        ("05. Transformations", "TranslateTransform과 RotateTransform으로 좌표계를 바꿉니다."),
        ("06. Image & Alpha", "Bitmap 오프스크린 렌더링과 투명도 합성입니다.")
    ];

    public Form1()
    {
        InitializeComponent();
        Text = "GDI+ Tutorial | .NET 10 WinForms";
        ClientSize = new Size(1250, 760);
        MinimumSize = new Size(920, 620);
        StartPosition = FormStartPosition.CenterScreen;
        selector.Items.AddRange(demos.Select(d => d.title).ToArray()); selector.SelectedIndex = 0;
        selector.SelectedIndexChanged += (_, _) => SetDemo();
        smooth.CheckedChanged += (_, _) => SetDemo(); guides.CheckedChanged += (_, _) => SetDemo();
        var side = new FlowLayoutPanel
        {
            Dock = DockStyle.Left, Width = 285, Padding = new Padding(20), BackColor = Color.White,
            FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true
        };
        var reset = new Button { Text = "Reset view", AutoSize = true, FlatStyle = FlatStyle.Flat };
        reset.Margin = new Padding(0, 20, 0, 0);
        reset.Click += (_, _) => { smooth.Checked = true; guides.Checked = true; selector.SelectedIndex = 0; };
        selector.Width = 240; selector.Margin = new Padding(0, 18, 0, 20);
        heading.Margin = new Padding(0, 0, 0, 6); description.Margin = new Padding(0, 0, 0, 22);
        smooth.Margin = new Padding(0, 0, 0, 8); guides.Margin = new Padding(0, 0, 0, 0);
        Add(side, new Label { Text = ".NET 10 · Windows Forms", AutoSize = true, ForeColor = Color.SteelBlue }, 4);
        Add(side, new Label { Text = "GDI+ Playground", AutoSize = true, Font = new Font("Segoe UI", 19, FontStyle.Bold), ForeColor = Color.FromArgb(34,65,110) }, 0);
        side.Controls.Add(selector); side.Controls.Add(heading); side.Controls.Add(description);
        side.Controls.Add(smooth); side.Controls.Add(guides); side.Controls.Add(reset);
        Controls.Add(canvas); Controls.Add(side); SetDemo();
        ResumeLayout(false);
        PerformLayout();
    }

    private static void Add(FlowLayoutPanel panel, Control control, int bottomMargin)
    {
        control.Margin = new Padding(0, 0, 0, bottomMargin);
        panel.Controls.Add(control);
    }

    private void SetDemo()
    {
        int i = Math.Max(0, selector.SelectedIndex); heading.Text = demos[i].title; description.Text = demos[i].desc;
        canvas.Demo = i; canvas.Smooth = smooth.Checked; canvas.Guides = guides.Checked; canvas.Invalidate();
    }

    private sealed class DrawingCanvas : Control
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public int Demo { get; set; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public bool Smooth { get; set; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public bool Guides { get; set; }
        public DrawingCanvas() { DoubleBuffered = true; BackColor = Color.White; }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e); var g = e.Graphics; g.SmoothingMode = Smooth ? SmoothingMode.AntiAlias : SmoothingMode.None;
            var r = Rectangle.Inflate(ClientRectangle, -40, -40); if (r.Width < 20 || r.Height < 20) return;
            if (Guides) Grid(g, r);
            switch (Demo) { case 0: Lines(g,r); break; case 1: DrawBrushes(g,r); break; case 2: Path(g,r); break; case 3: TextDemo(g,r); break; case 4: Transform(g,r); break; case 5: ImageDemo(g,r); break; }
        }
        static void Grid(Graphics g, Rectangle r) { using var p = new Pen(Color.FromArgb(22,50,90),1){DashStyle=DashStyle.Dash}; for(int x=r.Left;x<r.Right;x+=50)g.DrawLine(p,x,r.Top,x,r.Bottom); for(int y=r.Top;y<r.Bottom;y+=50)g.DrawLine(p,r.Left,y,r.Right,y); }
        static void Caption(Graphics g,string s,Rectangle r) { using var f=new Font("Segoe UI",13,FontStyle.Bold); g.DrawString(s,f,Brushes.MidnightBlue,r.Left,r.Top); }
        static void Lines(Graphics g, Rectangle r)
        {
            Caption(g,"Pens: width · dash · caps",r); int y=r.Top+60;
            using var a=new Pen(Color.RoyalBlue,8){StartCap=LineCap.Round,EndCap=LineCap.ArrowAnchor}; g.DrawLine(a,r.Left+35,y,r.Right-55,y);
            using var b=new Pen(Color.IndianRed,5){DashStyle=DashStyle.DashDot}; g.DrawLine(b,r.Left+35,y+75,r.Right-35,y+75);
            using var c=new Pen(Color.SeaGreen,12){LineJoin=LineJoin.Round}; g.DrawLines(c,[new(r.Left+45,y+190),new(r.Left+r.Width/2,y+115),new(r.Right-45,y+190)]);
        }
        static void DrawBrushes(Graphics g, Rectangle r)
        {
            Caption(g,"Brushes fill a shape",r); int w=Math.Min(170,(r.Width-60)/3), y=r.Top+55;
            using var a=new SolidBrush(Color.CornflowerBlue); using var b=new HatchBrush(HatchStyle.DiagonalCross,Color.DarkSlateBlue,Color.AliceBlue);
            using var c=new LinearGradientBrush(new Rectangle(r.Left+30+2*w,y,w-15,135),Color.Orange,Color.MediumPurple,35);
            g.FillEllipse(a,r.Left+20,y,w-15,135); g.FillRectangle(b,r.Left+30+w,y,w-15,135); g.FillEllipse(c,r.Left+30+2*w,y,w-15,135);
        }
        static void Path(Graphics g, Rectangle r)
        {
            Caption(g,"GraphicsPath + SetClip",r); using var star=Star(r.Left+r.Width/2,r.Top+r.Height/2+25,Math.Min(r.Width,r.Height)/3); using var fill=new PathGradientBrush(star){CenterColor=Color.Gold,SurroundColors=[Color.OrangeRed]}; g.FillPath(fill,star);
            var state=g.Save();g.SetClip(star);using var stripe=new Pen(Color.FromArgb(120,Color.White),10);for(int x=r.Left-r.Height;x<r.Right;x+=24)g.DrawLine(stripe,x,r.Bottom,x+r.Height,r.Top);g.Restore(state);
        }
        static void TextDemo(Graphics g, Rectangle r)
        {
            Caption(g,"Text layout & rendering",r); var box=new Rectangle(r.Left+30,r.Top+55,r.Width-60,Math.Min(190,r.Height-75)); using var p=new Pen(Color.LightSteelBlue,2);g.DrawRectangle(p,box);
            g.TextRenderingHint=TextRenderingHint.ClearTypeGridFit;using var sf=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center};using var f=new Font("Segoe UI",30,FontStyle.Bold);using var b=new LinearGradientBrush(box,Color.MidnightBlue,Color.MediumVioletRed,LinearGradientMode.Horizontal);g.DrawString("GDI+\nText Rendering",f,b,box,sf);
        }
        static void Transform(Graphics g, Rectangle r)
        {
            Caption(g,"Graphics transforms",r); int x=r.Left+r.Width/2,y=r.Top+r.Height/2+20; foreach(int a in new[]{-45,-15,15,45}) { var s=g.Save();g.TranslateTransform(x,y);g.RotateTransform(a);using var b=new SolidBrush(Color.FromArgb(165,75+(a+45),110,210));g.FillRectangle(b,-115,-42,230,84);using var f=new Font("Segoe UI",13,FontStyle.Bold);g.DrawString($"Rotate {a}°",f,Brushes.White,-55,-12);g.Restore(s); }
        }
        static void ImageDemo(Graphics g, Rectangle r)
        {
            Caption(g,"Bitmap + alpha compositing",r);using var bmp=new Bitmap(250,180);using(var bg=Graphics.FromImage(bmp)){bg.SmoothingMode=SmoothingMode.AntiAlias;using var b=new LinearGradientBrush(new Rectangle(0,0,250,180),Color.DeepSkyBlue,Color.MediumPurple,45);bg.FillEllipse(b,20,10,210,160);using var f=new Font("Segoe UI",26,FontStyle.Bold);bg.DrawString("Bitmap",f,System.Drawing.Brushes.White,48,67);}var d=new Rectangle(r.Left+(r.Width-250)/2,r.Top+55,250,180);g.DrawImage(bmp,d);using var at=new ImageAttributes();at.SetColorMatrix(new ColorMatrix{Matrix33=.35f});var ghost=new Rectangle(d.X+115,d.Y+55,d.Width,d.Height);g.DrawImage(bmp,ghost,0,0,250,180,GraphicsUnit.Pixel,at);
        }
        static GraphicsPath Star(int x,int y,int radius) { var p=new GraphicsPath();var pts=new PointF[10];for(int i=0;i<10;i++){double a=-Math.PI/2+i*Math.PI/5,rad=i%2==0?radius:radius*.43;pts[i]=new(x+(float)(Math.Cos(a)*rad),y+(float)(Math.Sin(a)*rad));}p.AddPolygon(pts);return p; }
    }
}
