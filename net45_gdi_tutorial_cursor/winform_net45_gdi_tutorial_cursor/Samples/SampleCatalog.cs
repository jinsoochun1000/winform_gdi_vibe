using System.Collections.Generic;
using winform_net45_gdi_tutorial_cursor.Samples.Brushes;
using winform_net45_gdi_tutorial_cursor.Samples.Images;
using winform_net45_gdi_tutorial_cursor.Samples.Paths;
using winform_net45_gdi_tutorial_cursor.Samples.Quality;
using winform_net45_gdi_tutorial_cursor.Samples.Shapes;
using winform_net45_gdi_tutorial_cursor.Samples.Text;
using winform_net45_gdi_tutorial_cursor.Samples.Transforms;

namespace winform_net45_gdi_tutorial_cursor.Samples
{
    public static class SampleCatalog
    {
        public static IList<IGdiSample> All()
        {
            return new IGdiSample[]
            {
                new LinesAndPensSample(),
                new RectanglesSample(),
                new EllipsesArcsPiesSample(),
                new PolygonsSample(),
                new BezierCurvesSample(),
                new SolidAndHatchBrushesSample(),
                new LinearGradientBrushSample(),
                new PathGradientBrushSample(),
                new DrawStringSample(),
                new StringFormatAndMeasureSample(),
                new DrawImageSample(),
                new TransformsSample(),
                new GraphicsPathAndClipSample(),
                new SmoothingAndAlphaSample()
            };
        }
    }
}
