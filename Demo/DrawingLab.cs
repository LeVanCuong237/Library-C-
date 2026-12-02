using System.Drawing.Imaging;
using LibraryCore;

namespace Demo;

public sealed partial class Lessons
{
    private void DrawingLab()
    {
        var page = new TabPage("7  Đồ họa 2D");
        _tabs.TabPages.Add(page);
        var paper = new DrawingPaper { Dock = DockStyle.Fill, AccessibleName = "Giấy vẽ" };
        var shape = new ComboBox { Width = 160, DropDownStyle = ComboBoxStyle.DropDownList, AccessibleName = "Hình" };
        shape.Items.AddRange(new object[] { "Chữ nhật", "Elip", "Hình tròn", "Tam giác",
            "Ngôi sao", "Hình quạt", "Đoạn thẳng", "Cung tròn", "Đường Bézier" });
        var fill = new ComboBox { Width = 130, DropDownStyle = ComboBoxStyle.DropDownList, AccessibleName = "Kiểu tô" };
        fill.Items.AddRange(new object[] { "Màu đặc", "Chuyển sắc", "Kẻ chéo", "Chỉ viền" });
        var width = new NumericUpDown { Minimum = 1, Maximum = 12, Value = 4, Width = 58, AccessibleName = "Độ dày nét" };
        var color = ActionButton("Chọn màu");
        var center = ActionButton("Về giữa");
        var export = ActionButton("Lưu PNG");
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8) };
        bar.Controls.AddRange([Caption("Hình"), shape, Caption("Tô"), fill, Caption("Nét"), width, color, center, export]);
        var status = new Label { AutoSize = false, Dock = DockStyle.Bottom, Height = 58,
            Padding = new Padding(8), UseMnemonic = false };
        page.Controls.Add(paper);
        page.Controls.Add(status);
        page.Controls.Add(bar);

        Color accent = Color.Teal;
        shape.SelectedIndex = 4;
        fill.SelectedIndex = 1;
        void UpdateStatus()
        {
            PointF p = paper.CenterPoint;
            status.Text = $"Kéo hình hoặc bấm vào giấy rồi dùng phím mũi tên.  •  Tâm ({p.X:0}, {p.Y:0})  •  Màu #{accent.R:X2}{accent.G:X2}{accent.B:X2}";
        }
        void Apply()
        {
            fill.Enabled = shape.SelectedIndex < 6; // Đường hở chỉ có nét.
            paper.Configure(shape.SelectedIndex, fill.SelectedIndex, (float)width.Value, accent);
            UpdateStatus();
        }
        paper.PositionChanged += (_, _) => UpdateStatus();
        shape.SelectedIndexChanged += (_, _) => Apply();
        fill.SelectedIndexChanged += (_, _) => Apply();
        width.ValueChanged += (_, _) => Apply();
        center.Click += (_, _) => paper.Recenter();
        color.Click += (_, _) => {
            using var dialog = new ColorDialog { Color = accent, FullOpen = true };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            accent = dialog.Color;
            Apply();
        };
        export.Click += (_, _) => {
            using var dialog = new SaveFileDialog {
                Filter = "Ảnh PNG (*.png)|*.png", DefaultExt = "png", OverwritePrompt = true
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                using var bitmap = new Bitmap(Viewport.Width, Viewport.Height);
                using (Graphics g = Graphics.FromImage(bitmap))
                    paper.DrawScene(g);
                bitmap.Save(dialog.FileName, ImageFormat.Png);
                status.Text = "Đã lưu ảnh 640 × 320 • " + dialog.FileName;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException
                or ArgumentException or System.Runtime.InteropServices.ExternalException)
            {
                MessageBox.Show(this, ex.Message, "Không lưu được ảnh");
            }
        };
        Apply();
    }
}
