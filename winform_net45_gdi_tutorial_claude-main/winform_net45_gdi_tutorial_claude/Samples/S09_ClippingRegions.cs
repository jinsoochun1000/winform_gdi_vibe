using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GdiTutorial.Infrastructure;

namespace GdiTutorial.Samples
{
    public enum ClipOp
    {
        Union,
        Intersect,
        Xor,
        Exclude,
        Complement
    }

    /// <summary>두 도형의 Region을 조합해서 클리핑 영역을 만드는 방법을 살펴본다.</summary>
    public sealed class S09_ClippingRegions : SampleControl
    {
        private ClipOp _op = ClipOp.Intersect;

        public override string Title
        {
            get { return "09. 클리핑 영역 (Region)"; }
        }

        public override string Description
        {
            get
            {
                return "Region은 임의의 모양(사각형, 경로 등)을 나타내며 Graphics.Clip에 지정하면\r\n"
                     + "그 영역 밖으로는 아무것도 그려지지 않는다.\r\n"
                     + "두 Region을 Union/Intersect/Xor/Exclude/Complement로 조합해 새로운 모양을 만들 수 있다.\r\n"
                     + "회색 윤곽선은 원본 사각형/타원의 위치이고, 보라색 패턴이 실제로 채워진(클리핑된) 영역이다.";
            }
        }

        protected override void BuildOptions(FlowLayoutPanel options)
        {
            UiHelper.AddEnumCombo(options, "Region 연산", _op, v => { _op = v; Redraw(); });
        }

        protected override void DrawContent(Graphics g, Rectangle bounds)
        {
            g.Clear(Color.White);
            int cx = bounds.Width / 2;
            int cy = bounds.Height / 2 + 10;
            var rectA = new Rectangle(cx - 170, cy - 90, 230, 190);
            var ellipseB = new Rectangle(cx - 60, cy - 40, 230, 190);

            using (var regionA = new Region(rectA))
            using (var pathB = new GraphicsPath())
            {
                pathB.AddEllipse(ellipseB);
                using (var regionB = new Region(pathB))
                using (var combined = regionA.Clone())
                {
                    switch (_op)
                    {
                        case ClipOp.Union: combined.Union(regionB); break;
                        case ClipOp.Intersect: combined.Intersect(regionB); break;
                        case ClipOp.Xor: combined.Xor(regionB); break;
                        case ClipOp.Exclude: combined.Exclude(regionB); break;
                        case ClipOp.Complement: combined.Complement(regionB); break;
                    }

                    var savedClip = g.Clip;
                    g.Clip = combined;
                    using (var brush = new HatchBrush(HatchStyle.LargeGrid, Color.MediumPurple, Color.Lavender))
                    {
                        g.FillRectangle(brush, bounds);
                    }
                    g.Clip = savedClip;
                }
            }

            g.DrawRectangle(Pens.Gray, rectA);
            g.DrawEllipse(Pens.Gray, ellipseB);
        }

        public override string SourceCode
        {
            get
            {
                return
@"using (var regionA = new Region(rectA))
using (var path = new GraphicsPath())
{
    path.AddEllipse(ellipseRect);
    using (var regionB = new Region(path))
    using (var combined = regionA.Clone())
    {
        combined.Intersect(regionB); // Union / Intersect / Xor / Exclude / Complement

        var saved = g.Clip;
        g.Clip = combined;          // 이후 그리기는 combined 영역 밖으로 나가지 않는다
        g.FillRectangle(brush, bounds);
        g.Clip = saved;
    }
}";
            }
        }
    }
}
