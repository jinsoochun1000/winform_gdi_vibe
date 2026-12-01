using System.Drawing;

namespace winform_net45_gdi_tutorial_cursor.Samples
{
    public interface IGdiSample
    {
        string Title { get; }
        string Category { get; }
        string Description { get; }
        string SourceFileName { get; }
        void Draw(Graphics g, Rectangle bounds);
    }
}
