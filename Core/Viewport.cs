using System.Drawing;

namespace LibraryCore;

// Tọa độ của hình luôn tính trên tờ giấy 640 × 320.
public sealed class Viewport
{
    public const int Width = 640;
    public const int Height = 320;
    public float Scale { get; }
    public PointF Origin { get; }

    public Viewport(int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
        Scale = Math.Min((float)width / Width, (float)height / Height);
        Origin = new PointF((width - Width * Scale) / 2, (height - Height * Scale) / 2);
    }

    public PointF ToPaper(PointF mouse) =>
        new((mouse.X - Origin.X) / Scale, (mouse.Y - Origin.Y) / Scale);

    // Mọi hình nằm trong ±100 ngang, ±80 dọc. Chừa 10 cho nét viền.
    public static PointF ClampCenter(PointF p) =>
        new(Math.Clamp(p.X, 110f, Width - 110f), Math.Clamp(p.Y, 90f, Height - 90f));
}
