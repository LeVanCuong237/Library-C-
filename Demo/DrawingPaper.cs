using System.Drawing.Drawing2D;
using LibraryCore;

namespace Demo;

internal sealed class DrawingPaper : Control
{
    private int _shape;
    private int _fill;
    private float _width = 4;
    private Color _accent = Color.Teal;
    private PointF _center = new(320, 160);
    private PointF _offset; // Vị trí bấm so với tâm, tránh hình nhảy khi kéo.
    private bool _dragging;
    internal PointF CenterPoint => _center;
    internal event EventHandler? PositionChanged;
    private bool Filled => _shape < 6 && _fill != 3;
    private Viewport View => new(Math.Max(1, ClientSize.Width), Math.Max(1, ClientSize.Height));

    public DrawingPaper()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.FromArgb(219, 228, 236);
        TabStop = true;
    }

    internal void Configure(int shape, int fill, float width, Color accent)
    {
        _shape = shape;
        _fill = fill;
        _width = width;
        _accent = accent;
        Invalidate(); // Chỉ yêu cầu vẽ lại. OnPaint đọc trạng thái mới nhất.
    }

    internal void Recenter() => MoveCenter(new PointF(320, 160));

    private void MoveCenter(PointF target)
    {
        _center = Viewport.ClampCenter(target);
        PositionChanged?.Invoke(this, EventArgs.Empty);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var view = View;
        Graphics g = e.Graphics; // Mượn từ WinForms, không Dispose.
        GraphicsState saved = g.Save();
        try
        {
            g.TranslateTransform(view.Origin.X, view.Origin.Y);
            g.ScaleTransform(view.Scale, view.Scale);
            DrawScene(g);
        }
        finally { g.Restore(saved); }
    }

    // Dùng chung cho cửa sổ và Bitmap. Chỉ vẽ trong hệ tọa độ giấy.
    internal void DrawScene(Graphics g)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.FillRectangle(Brushes.White, 0, 0, Viewport.Width, Viewport.Height);
        using var grid = new Pen(Color.FromArgb(232, 238, 243));
        for (int x = 20; x < Viewport.Width; x += 20)
            g.DrawLine(grid, x, 0, x, Viewport.Height);
        for (int y = 20; y < Viewport.Height; y += 20)
            g.DrawLine(grid, 0, y, Viewport.Width, y);

        using GraphicsPath path = BuildPath();
        if (Filled)
        {
            using Brush brush = _fill switch {
                1 => new LinearGradientBrush(path.GetBounds(), Color.White, _accent, 45f),
                2 => new HatchBrush(HatchStyle.ForwardDiagonal, _accent, Color.White),
                _ => new SolidBrush(_accent)
            };
            g.FillPath(brush, path);
        }
        // Viền phụ tối giữ cho hình màu trắng vẫn nhìn thấy được.
        using var edge = new Pen(Color.FromArgb(40, 57, 75), _width + 2) { LineJoin = LineJoin.Round };
        using var pen = new Pen(_accent, _width) { LineJoin = LineJoin.Round };
        g.DrawPath(edge, path);
        g.DrawPath(pen, path);
    }

    // Trả về path mới. Nơi gọi chịu trách nhiệm Dispose.
    private GraphicsPath BuildPath()
    {
        var path = new GraphicsPath();
        float x = _center.X, y = _center.Y;
        var box = new RectangleF(x - 100, y - 60, 200, 120);
        var circle = new RectangleF(x - 80, y - 80, 160, 160);
        switch (_shape)
        {
            case 0: path.AddRectangle(box); break;
            case 1: path.AddEllipse(box); break;
            case 2: path.AddEllipse(circle); break;
            case 3:
                path.AddPolygon(new PointF[] { new(x, y-80), new(x+100, y+80), new(x-100, y+80) });
                break;
            case 4:
                var star = new PointF[10];
                for (int i = 0; i < star.Length; i++)
                {
                    float angle = i * MathF.PI / 5 - MathF.PI / 2;
                    float radius = i % 2 == 0 ? 80 : 36;
                    star[i] = new PointF(x + radius * MathF.Cos(angle), y + radius * MathF.Sin(angle));
                }
                path.AddPolygon(star);
                break;
            case 5: path.AddPie(circle.X, circle.Y, circle.Width, circle.Height, 25f, 285f); break;
            case 6: path.AddLine(x-100, y+60, x+100, y-60); break;
            case 7: path.AddArc(circle, 25f, 285f); break;
            case 8: path.AddBezier(x-100, y, x-60, y-80, x+60, y+80, x+100, y); break;
        }
        return path;
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left) return;
        Focus();
        PointF p = View.ToPaper(e.Location);
        using GraphicsPath path = BuildPath();
        using var hitPen = new Pen(Color.Black, Math.Max(12f, _width + 2)) { LineJoin = LineJoin.Round };
        if (!(Filled && path.IsVisible(p)) && !path.IsOutlineVisible(p, hitPen)) return;
        _offset = new PointF(p.X - _center.X, p.Y - _center.Y);
        _dragging = true;
        Capture = true;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (!_dragging || !Capture) return;
        PointF p = View.ToPaper(e.Location);
        MoveCenter(new PointF(p.X - _offset.X, p.Y - _offset.Y));
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (e.Button == MouseButtons.Left) { _dragging = false; Capture = false; }
    }

    protected override void OnMouseCaptureChanged(EventArgs e)
    {
        base.OnMouseCaptureChanged(e);
        if (!Capture) _dragging = false;
    }

    protected override bool IsInputKey(Keys keyData) =>
        keyData is Keys.Left or Keys.Right or Keys.Up or Keys.Down || base.IsInputKey(keyData);

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        float x = _center.X, y = _center.Y;
        switch (e.KeyCode)
        {
            case Keys.Left: x -= 5; break;
            case Keys.Right: x += 5; break;
            case Keys.Up: y -= 5; break;
            case Keys.Down: y += 5; break;
            default: return;
        }
        e.Handled = true;
        MoveCenter(new PointF(x, y));
    }
}
