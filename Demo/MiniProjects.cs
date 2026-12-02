using System.Diagnostics;
using System.Drawing.Drawing2D;
using LibraryCore;

namespace Demo;

public sealed partial class Lessons
{
    private void MiniProjects()
    {
        var page = Page("8  Dự án");
        var play = ActionButton("Chơi Bắt vòng tròn");
        var paint = ActionButton("Mở Xưởng pixel");
        page.Controls.AddRange([
            Caption("Bài 091–093 • Cờ 3×3 trong Terminal"), Caption("dotnet run --project Practice -- game"),
            Caption("Bài 095–097 • Thử phản xạ trong 20 giây"), play,
            Caption("Bài 094, 098–100 • Vẽ tranh 16 × 16, lưu JSON và xuất PNG"), paint
        ]);
        play.Click += (_, _) => { using var game = new TargetGame(); game.ShowDialog(this); };
        paint.Click += (_, _) => { using var editor = new PixelEditor(); editor.ShowDialog(this); };
    }
}

internal sealed class Surface : Panel
{
    public Surface()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        Dock = DockStyle.Fill;
        BackColor = Color.FromArgb(230, 239, 243);
    }
}

internal sealed class TargetGame : Form
{
    private readonly Surface _field = new();
    private readonly Button _start = new() { Text = "Bắt đầu", AutoSize = true };
    private readonly Label _info = new() { Text = "Trúng +2, trượt −1. Nhấn Bắt đầu.", AutoSize = true };
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 50 };
    private readonly Stopwatch _clock = new();
    private const int Radius = 28;
    private Point _target;
    private int _score;
    private int _best;

    public TargetGame()
    {
        Text = "Bắt vòng tròn";
        ClientSize = new Size(640, 420);
        MinimumSize = new Size(400, 300);
        StartPosition = FormStartPosition.CenterParent;
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8) };
        bar.Controls.AddRange([_start, _info]);
        Controls.Add(_field);
        Controls.Add(bar);
        _start.Click += (_, _) => {
            _score = 0;
            _start.Enabled = false;
            _clock.Restart();
            Relocate();
            _timer.Start();
            UpdateTime();
        };
        _timer.Tick += (_, _) => UpdateTime();
        _field.Resize += (_, _) => { if (_clock.IsRunning) Relocate(); };
        _field.Paint += (_, e) => {
            if (!_clock.IsRunning) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var box = new Rectangle(_target.X - Radius, _target.Y - Radius, Radius * 2, Radius * 2);
            e.Graphics.FillEllipse(Brushes.Teal, box);
            e.Graphics.DrawEllipse(Pens.Navy, box);
            e.Graphics.FillEllipse(Brushes.White, _target.X - 5, _target.Y - 5, 10, 10);
        };
        _field.MouseDown += (_, e) => {
            if (e.Button != MouseButtons.Left || !_clock.IsRunning) return;
            UpdateTime(); // Đóng ván hết giờ ngay cả khi Tick bị trễ.
            if (!_clock.IsRunning) return;
            bool hit = GameRules.HitsCircle(e.X, e.Y, _target.X, _target.Y, Radius);
            _score = GameRules.NextScore(_score, hit);
            if (hit) Relocate();
            UpdateTime();
        };
        Disposed += (_, _) => _timer.Dispose();
    }

    private void Relocate()
    {
        int Pick(int length) => length <= Radius * 2 ? length / 2
            : Random.Shared.Next(Radius, length - Radius);
        _target = new Point(Pick(_field.ClientSize.Width), Pick(_field.ClientSize.Height));
        _field.Invalidate();
    }

    private void UpdateTime()
    {
        int left = GameRules.SecondsLeft(_clock.ElapsedMilliseconds);
        if (left == 0)
        {
            _timer.Stop();
            _clock.Stop();
            _best = Math.Max(_best, _score);
            _start.Text = "Chơi lại";
            _start.Enabled = true;
            _field.Invalidate();
        }
        _info.Text = $"{(left == 0 ? "Hết giờ" : $"{left}s")}  •  Điểm {_score}  •  Kỷ lục {_best}";
    }
}
