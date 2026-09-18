using winform_net100_gdi_tutorial_antigravity.Common;
using winform_net100_gdi_tutorial_antigravity.Samples._01_Primitives;
using winform_net100_gdi_tutorial_antigravity.Samples._02_Brushes;
using winform_net100_gdi_tutorial_antigravity.Samples._03_Text;
using winform_net100_gdi_tutorial_antigravity.Samples._04_Images;
using winform_net100_gdi_tutorial_antigravity.Samples._05_Transforms;
using winform_net100_gdi_tutorial_antigravity.Samples._06_Advanced;

namespace winform_net100_gdi_tutorial_antigravity.Samples;

public static class SampleCatalog
{
    public static List<IGdiSample> GetAllSamples()
    {
        return
        [
            // 01. Primitives & Pens
            new LinesAndPenStylesSample(),
            new BasicShapesSample(),
            new CurvesSample(),

            // 02. Brushes & Fills
            new SolidAndHatchBrushSample(),
            new LinearGradientBrushSample(),
            new PathGradientBrushSample(),
            new TextureBrushSample(),

            // 03. Text & Fonts
            new FontAndStylesSample(),
            new StringFormatSample(),
            new TextRenderingHintSample(),
            new MeasureStringSample(),

            // 04. Images & ColorMatrix
            new ImageDrawAndTransformSample(),
            new ColorMatrixEffectsSample(),

            // 05. Transforms & State
            new AffineTransformationsSample(),
            new AnalogClockSample(),
            new GraphicsStateSample(),

            // 06. Advanced & Interactive
            new GraphicsPathAndRegionSample(),
            new SmoothingModeSample(),
            new InteractiveBezierSample()
        ];
    }
}
