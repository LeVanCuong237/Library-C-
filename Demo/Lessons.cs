using System.ComponentModel;
using LibraryCore;

namespace Demo;

public sealed partial class Lessons : Form
{
    private readonly TabControl _tabs = new() { Dock = DockStyle.Fill };
    private int _count; // Field giữ giá trị qua nhiều lần bấm.

    public Lessons()
    {
        Text = "C# • Giao diện và logic";
        ClientSize = new Size(940, 600);
        StartPosition = FormStartPosition.CenterScreen;
        Controls.Add(_tabs);
        Counter();
        Names();
        Stock();
        Work();
        Explorer();
        Gallery();
        DrawingLab();
        MiniProjects();
        RoverLab();
    }

    private FlowLayoutPanel Page(string title)
    {
        var tab = new TabPage(title);
        var stack = new FlowLayoutPanel {
            Dock = DockStyle.Fill, AutoScroll = true, WrapContents = false,
            FlowDirection = FlowDirection.TopDown, Padding = new Padding(16)
        };
        tab.Controls.Add(stack);
        _tabs.TabPages.Add(tab);
        return stack;
    }

    private static Label Caption(string text) =>
        new() { Text = text, AutoSize = true, UseMnemonic = false, MaximumSize = new Size(680, 0) };

    private static Button ActionButton(string text) =>
        new() { Text = text, AutoSize = true, Padding = new Padding(5) };

    private void Counter()
    {
        var page = Page("1  Bộ đếm");              // Tạo vùng chứa.
        var result = Caption("Đã bấm 0 lần");     // Nhãn hiển thị trạng thái.
        var add = ActionButton("&Tăng");           // Alt+T kích hoạt nút.
        var reset = ActionButton("Đặt lại");       // Nút thứ hai.
        page.Controls.AddRange([result, add, reset]); // Gắn vào cây giao diện.
        void Render()                              // Cập nhật hai control cùng lúc.
        {
            result.Text = $"Đã bấm {_count} lần"; // Đọc field, ghi property.
            reset.Enabled = _count > 0;            // Khóa nút khi không cần.
            add.Enabled = _count < int.MaxValue;   // Tránh tràn số.
        }
        add.Click += (_, _) => { _count++; Render(); };
        reset.Click += (_, _) => { _count = 0; Render(); };
        Render();                                  // Đồng bộ lần đầu.
    }

    private void Names()
    {
        var page = Page("2  Danh sách");
        var names = new BindingList<string>(); // Nguồn phát thông báo khi thêm/xóa.
        var input = new TextBox { Width = 300, MaxLength = 40, AccessibleName = "Tên" };
        var list = new ListBox { Width = 300, Height = 180, DataSource = names };
        var add = ActionButton("Thêm tên");
        var remove = ActionButton("Xóa tên đang chọn");
        var status = Caption("");
        page.Controls.AddRange([Caption("Tên mới"), input, add, list, remove, status]);

        void Render()
        {
            string name = input.Text.Trim();
            bool duplicate = names.Any(n => string.Equals(n, name, StringComparison.OrdinalIgnoreCase));
            add.Enabled = name.Length > 0 && !duplicate;
            remove.Enabled = list.SelectedIndex >= 0;
            status.Text = duplicate ? "Tên đã tồn tại." : $"Có {names.Count} tên.";
        }
        input.TextChanged += (_, _) => Render();
        list.SelectedIndexChanged += (_, _) => Render();
        add.Click += (_, _) => {
            names.Add(input.Text.Trim());
            list.SelectedIndex = names.Count - 1;
            input.Clear();
            input.Focus();
        };
        remove.Click += (_, _) => {
            int index = list.SelectedIndex;
            if (index >= 0) names.RemoveAt(index);
            Render();
        };
        Render();
    }

    private void Stock()
    {
        var page = Page("3  Kho linh kiện");
        var inventory = new Inventory();
        var code = new TextBox { Width = 160, MaxLength = 24, AccessibleName = "Mã mới" };
        var qty = new NumericUpDown { Maximum = 9999, AccessibleName = "Số lượng" };
        var add = ActionButton("Thêm mã");
        var save = ActionButton("Sửa số lượng dòng chọn");
        var delete = ActionButton("Xóa dòng chọn");
        var filter = new TextBox { Width = 300, AccessibleName = "Tìm mã" };
        var grid = new DataGridView {
            Width = 640, Height = 210, ReadOnly = true, MultiSelect = false,
            AllowUserToAddRows = false, AllowUserToDeleteRows = false,
            AutoGenerateColumns = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect
        };
        grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Part.Code), HeaderText = "Mã" });
        grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Part.Quantity), HeaderText = "Số lượng" });
        var summary = Caption("");
        var row = new FlowLayoutPanel { AutoSize = true, WrapContents = false };
        row.Controls.AddRange([Caption("Mã mới"), code, Caption("Số lượng"), qty, add]);
        var actions = new FlowLayoutPanel { AutoSize = true, WrapContents = false };
        actions.Controls.AddRange([save, delete]);
        page.Controls.AddRange([row, Caption("Tìm mã • Chọn dòng trước khi sửa số lượng"), filter, grid, actions, summary]);
        Part? Selected() => grid.SelectedRows.Count == 1
            ? grid.SelectedRows[0].DataBoundItem as Part : null;

        void Reload()
        {
            var rows = inventory.Search(filter.Text);
            grid.DataSource = rows;
            grid.CurrentCell = null;
            grid.ClearSelection();
            save.Enabled = delete.Enabled = false;
            summary.Text = $"Đang hiện {rows.Count} mã • Tổng số lượng toàn kho {inventory.Total}";
        }
        grid.SelectionChanged += (_, _) => {
            Part? part = Selected();
            save.Enabled = delete.Enabled = part != null;
            if (part != null) qty.Value = part.Quantity;
        };
        filter.TextChanged += (_, _) => Reload();
        add.Click += (_, _) => {
            string? error = inventory.Add(code.Text, (int)qty.Value);
            if (error != null) { MessageBox.Show(this, error); code.Focus(); return; }
            code.Clear();
            if (filter.TextLength > 0) filter.Clear(); else Reload();
            qty.Value = 0;
            code.Focus();
        };
        save.Click += (_, _) => {
            if (Selected() is not Part part) return;
            string? error = inventory.Update(part.Code, (int)qty.Value);
            if (error != null) MessageBox.Show(this, error);
            Reload();
        };
        delete.Click += (_, _) => {
            if (Selected() is not Part part) return;
            var answer = MessageBox.Show(this, $"Xóa {part.Code}?", "Kho",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (answer != DialogResult.Yes) return;
            inventory.Remove(part.Code);
            Reload();
        };
        Reload();
    }

    private void Work()
    {
        var page = Page("4  Chờ và hủy");
        var start = ActionButton("Bắt đầu");
        var cancel = ActionButton("Hủy");
        var bar = new ProgressBar { Width = 340, Maximum = 20 };
        var status = Caption("Mô phỏng 20 lượt chờ");
        page.Controls.AddRange([start, cancel, bar, status]);
        CancellationTokenSource? active = null;
        cancel.Enabled = false;
        cancel.Click += (_, _) => active?.Cancel();
        FormClosing += (_, _) => active?.Cancel();
        start.Click += async (_, _) => {
            using var source = new CancellationTokenSource();
            active = source;
            start.Enabled = false;
            cancel.Enabled = true;
            bar.Value = 0;
            status.Text = "Đang chạy…";
            try
            {
                for (int i = 1; i <= bar.Maximum; i++)
                {
                    await Task.Delay(200, source.Token);
                    source.Token.ThrowIfCancellationRequested();
                    bar.Value = i;
                }
                status.Text = "Hoàn tất";
            }
            catch (OperationCanceledException) { if (!IsDisposed) status.Text = "Đã hủy"; }
            finally
            {
                active = null;
                if (!IsDisposed) { start.Enabled = true; cancel.Enabled = false; }
            }
        };
    }
}
