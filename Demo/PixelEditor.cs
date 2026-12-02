using System.Drawing.Imaging;
using System.Text.Json;
using LibraryCore;

namespace Demo;

internal sealed class PixelEditor : Form
{
    private const int N = 16;
    private static readonly Color[] Palette = [Color.White, Color.MidnightBlue, Color.Teal, Color.Coral, Color.Gold];
    private readonly Surface _canvas = new();
    private readonly List<int[]> _history = new();
    private int[] _pixels = new int[N * N];
    private int[] _saved = new int[N * N];
    private readonly Button _undo = new() { Text = "Hoàn tác", Enabled = false, AutoSize = true };
    private bool Dirty => !_saved.SequenceEqual(_pixels);

    public PixelEditor()
    {
        Text = "Xưởng pixel • 16 × 16";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(800, 550);
        MinimumSize = new Size(480, 360);
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8) };
        var color = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 120, AccessibleName = "Màu" };
        color.Items.AddRange(new object[] { "Trắng", "Xanh đậm", "Xanh ngọc", "Cam san hô", "Vàng" });
        color.SelectedIndex = 1;
        var flood = new CheckBox { Text = "Tô loang", AutoSize = true };
        bar.Controls.AddRange([color, flood, _undo]);
        void ButtonFor(string title, Action run)
        {
            var button = new Button { Text = title, AutoSize = true };
            button.Click += (_, _) => run();
            bar.Controls.Add(button);
        }
        ButtonFor("Lật ngang", () => Change(GameRules.Mirror(_pixels, N)));
        ButtonFor("Xóa tranh", () => Change(new int[N * N]));
        ButtonFor("Mở JSON", OpenPicture);
        ButtonFor("Lưu JSON", () => SavePicture(false));
        ButtonFor("Xuất PNG", () => SavePicture(true));
        var tip = new Label { Dock = DockStyle.Bottom, Height = 42, Padding = new Padding(6),
            Text = "Bấm trái để tô • Bấm phải để xóa một ô • Dấu * là thay đổi chưa lưu JSON" };
        Controls.Add(_canvas);
        Controls.Add(tip);
        Controls.Add(bar);
        _undo.Click += (_, _) => {
            if (_history.Count == 0) return;
            _pixels = _history[^1];
            _history.RemoveAt(_history.Count - 1);
            Redraw();
        };
        _canvas.Paint += (_, e) => {
            var (x, y, size) = LayoutGrid();
            Draw(e.Graphics, x, y, size, true);
        };
        _canvas.MouseDown += (_, e) => {
            if (e.Button != MouseButtons.Left && e.Button != MouseButtons.Right) return;
            var (x, y, size) = LayoutGrid();
            int i = GameRules.CellIndex(e.X - x, e.Y - y, N, size);
            if (i < 0) return;
            if (flood.Checked && e.Button == MouseButtons.Left)
                Change(GameRules.Flood(_pixels, N, i, color.SelectedIndex));
            else
            {
                var next = (int[])_pixels.Clone();
                next[i] = e.Button == MouseButtons.Right ? 0 : color.SelectedIndex;
                Change(next);
            }
        };
        FormClosing += (_, e) => { if (!MayDiscard()) e.Cancel = true; };
    }

    private (int, int, int) LayoutGrid()
    {
        int w = _canvas.ClientSize.Width, h = _canvas.ClientSize.Height;
        int size = Math.Max(1, Math.Min(w, h) / N);
        return ((w - N * size) / 2, (h - N * size) / 2, size);
    }

    private void Draw(Graphics g, int x, int y, int size, bool grid)
    {
        using var brush = new SolidBrush(Color.White);
        for (int i = 0; i < _pixels.Length; i++)
        {
            var rect = new Rectangle(x + i % N * size, y + i / N * size, size, size);
            brush.Color = Palette[_pixels[i]];
            g.FillRectangle(brush, rect);
            if (grid) g.DrawRectangle(Pens.LightGray, rect);
        }
    }

    // Không sửa trực tiếp các mảng đã đưa vào lịch sử.
    private void Change(int[] next)
    {
        if (_pixels.SequenceEqual(next)) return;
        if (_history.Count == 40) _history.RemoveAt(0);
        _history.Add(_pixels);
        _pixels = next;
        Redraw();
    }

    private void Redraw()
    {
        Text = "Xưởng pixel • 16 × 16" + (Dirty ? " *" : "");
        _undo.Enabled = _history.Count > 0;
        _canvas.Invalidate();
    }

    private bool MayDiscard() => !Dirty || MessageBox.Show(this, "Bỏ các thay đổi chưa lưu JSON?",
        "Xưởng pixel", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
        MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    private void OpenPicture()
    {
        using var dialog = new OpenFileDialog { Filter = "Tranh JSON|*.json" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            using var file = File.OpenRead(dialog.FileName);
            if (file.Length > 65536) throw new InvalidDataException("Tệp quá 64 KiB.");
            var next = JsonSerializer.Deserialize<int[]>(file);
            if (next == null || !GameRules.ValidPixels(next, N))
                throw new InvalidDataException("Tranh cần đúng 256 số nguyên từ 0 đến 4.");
            if (!MayDiscard()) return;
            _history.Clear();
            _saved = _pixels = next;
            Redraw();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or InvalidDataException)
        {
            MessageBox.Show(this, ex.Message, "Không mở được tranh");
        }
    }

    private void SavePicture(bool png)
    {
        string ext = png ? "png" : "json";
        using var dialog = new SaveFileDialog { Filter = $"{ext}|*.{ext}", DefaultExt = ext, OverwritePrompt = true };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        if (!Path.GetExtension(dialog.FileName).Equals("." + ext, StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show(this, "Hãy dùng đuôi ." + ext);
            return;
        }
        try
        {
            string path = dialog.FileName;
            string temp = Path.Combine(Path.GetDirectoryName(path)!, Path.GetRandomFileName());
            var output = new FileStream(temp, FileMode.CreateNew);
            try
            {
                using (output)
                {
                    if (png)
                    {
                        using var bitmap = new Bitmap(512, 512);
                        using (var g = Graphics.FromImage(bitmap)) Draw(g, 0, 0, 32, false);
                        bitmap.Save(output, ImageFormat.Png);
                    }
                    else JsonSerializer.Serialize(output, _pixels);
                }
                File.Move(temp, path, overwrite: true);
            }
            finally { File.Delete(temp); }
            if (!png) _saved = _pixels;
            Redraw();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException
            or System.Runtime.InteropServices.ExternalException)
        {
            MessageBox.Show(this, ex.Message, "Không lưu được tranh");
        }
    }
}
