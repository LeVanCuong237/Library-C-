using System.ComponentModel;

namespace Demo;

public sealed partial class Lessons
{
    private void Gallery()
    {
        var page = Page("6  Ví dụ");
        var list = new ListBox { Width = 590, Height = 340, Sorted = true, HorizontalScrollbar = true };
        list.Items.AddRange(new object[] {
            "Button • Thực hiện một lệnh",
            "Label • Hiển thị kết quả",
            "LinkLabel • Hiển thị liên kết",
            "TextBox • Nhập văn bản",
            "RichTextBox • Soạn văn bản có định dạng",
            "MaskedTextBox • Nhập theo khuôn",
            "NumericUpDown • Nhập số có giới hạn",
            "DomainUpDown • Duyệt các lựa chọn bằng nút lên xuống",
            "CheckBox • Bật hoặc tắt lựa chọn độc lập",
            "RadioButton • Chọn một trong nhiều phương án",
            "DateTimePicker • Chọn ngày hoặc giờ",
            "MonthCalendar • Chọn khoảng ngày",
            "TrackBar • Kéo chỉnh số nguyên",
            "ProgressBar • Hiển thị tiến độ",
            "PictureBox • Hiển thị ảnh",
            "ListBox • Chọn một hoặc nhiều dòng",
            "ComboBox • Chọn từ danh sách thả xuống",
            "CheckedListBox • Đánh dấu nhiều mục",
            "ListView • Danh sách nhiều cột hoặc biểu tượng",
            "TreeView • Điều hướng dữ liệu dạng cây",
            "DataGridView • Bảng dữ liệu có cột",
            "BindingSource • Trung gian giữa nguồn và giao diện",
            "BindingNavigator • Thanh điều hướng bản ghi",
            "PropertyGrid • Xem và sửa thuộc tính đối tượng",
            "Form • Cửa sổ chính hoặc phụ",
            "Panel • Gom control trong một vùng",
            "GroupBox • Nhóm có tiêu đề",
            "FlowLayoutPanel • Xếp control lần lượt",
            "TableLayoutPanel • Căn thẳng nhiều hàng cột",
            "SplitContainer • Hai vùng có thanh chia",
            "TabControl • Chuyển giữa các trang",
            "TabPage • Vùng chứa của một tab",
            "UserControl • Tái sử dụng cụm giao diện",
            "MenuStrip • Menu chính",
            "ToolStripMenuItem • Mục lệnh hoặc menu con",
            "ContextMenuStrip • Menu chuột phải",
            "ToolStrip • Thanh công cụ",
            "StatusStrip • Thanh trạng thái",
            "ToolTip • Gợi ý ngắn khi rê chuột",
            "ErrorProvider • Báo lỗi cạnh ô nhập",
            "Timer • Cập nhật định kỳ trên UI",
            "NotifyIcon • Biểu tượng khay hệ thống",
            "ImageList • Bộ ảnh dùng cho danh sách",
            "MessageBox • Thông báo hoặc xác nhận",
            "OpenFileDialog • Chọn tệp để mở",
            "SaveFileDialog • Chọn nơi lưu",
            "FolderBrowserDialog • Chọn thư mục",
            "ColorDialog • Chọn màu",
            "FontDialog • Chọn phông chữ",
            "PrintDialog • Chọn máy in và thiết lập",
        });
        list.SelectedIndex = 0;
        var open = ActionButton("Mở ví dụ");
        page.Controls.AddRange([Caption("Chọn đối tượng • Theo dõi cả tiêu đề cửa sổ con"), list, open]);
        open.Click += (_, _) => {
            if (list.SelectedItem is not string label) return;
            using var window = new SampleWindow(label.Split(' ')[0]);
            window.ShowDialog(this);
        };
    }
}

internal sealed class SampleWindow : Form
{
    public SampleWindow(string name)
    {
        Text = name;
        ClientSize = new Size(520, 320);
        StartPosition = FormStartPosition.CenterParent;
        Shown += (_, _) => DisplaySample(name);
    }

    private void DisplaySample(string name)
    {
        switch (name)
        {
            case "Button": TryButton(); break;
            case "Label": TryLabel(); break;
            case "LinkLabel": TryLinkLabel(); break;
            case "TextBox": TryTextBox(); break;
            case "RichTextBox": TryRichTextBox(); break;
            case "MaskedTextBox": TryMaskedTextBox(); break;
            case "NumericUpDown": TryNumericUpDown(); break;
            case "DomainUpDown": TryDomainUpDown(); break;
            case "CheckBox": TryCheckBox(); break;
            case "RadioButton": TryRadioButton(); break;
            case "DateTimePicker": TryDateTimePicker(); break;
            case "MonthCalendar": TryMonthCalendar(); break;
            case "TrackBar": TryTrackBar(); break;
            case "ProgressBar": TryProgressBar(); break;
            case "PictureBox": TryPictureBox(); break;
            case "ListBox": TryListBox(); break;
            case "ComboBox": TryComboBox(); break;
            case "CheckedListBox": TryCheckedListBox(); break;
            case "ListView": TryListView(); break;
            case "TreeView": TryTreeView(); break;
            case "DataGridView": TryDataGridView(); break;
            case "BindingSource": TryBindingSource(); break;
            case "BindingNavigator": TryBindingNavigator(); break;
            case "PropertyGrid": TryPropertyGrid(); break;
            case "Form": TryForm(); break;
            case "Panel": TryPanel(); break;
            case "GroupBox": TryGroupBox(); break;
            case "FlowLayoutPanel": TryFlowLayoutPanel(); break;
            case "TableLayoutPanel": TryTableLayoutPanel(); break;
            case "SplitContainer": TrySplitContainer(); break;
            case "TabControl": TryTabControl(); break;
            case "TabPage": TryTabPage(); break;
            case "UserControl": TryUserControl(); break;
            case "MenuStrip": TryMenuStrip(); break;
            case "ToolStripMenuItem": TryToolStripMenuItem(); break;
            case "ContextMenuStrip": TryContextMenuStrip(); break;
            case "ToolStrip": TryToolStrip(); break;
            case "StatusStrip": TryStatusStrip(); break;
            case "ToolTip": TryToolTip(); break;
            case "ErrorProvider": TryErrorProvider(); break;
            case "Timer": TryTimer(); break;
            case "NotifyIcon": TryNotifyIcon(); break;
            case "ImageList": TryImageList(); break;
            case "MessageBox": TryMessageBox(); break;
            case "OpenFileDialog": TryOpenFileDialog(); break;
            case "SaveFileDialog": TrySaveFileDialog(); break;
            case "FolderBrowserDialog": TryFolderBrowserDialog(); break;
            case "ColorDialog": TryColorDialog(); break;
            case "FontDialog": TryFontDialog(); break;
            case "PrintDialog": TryPrintDialog(); break;
        }
    }

    private void TryButton()
    {
        var x = new Button();
        x.AutoSize = true;
        Controls.Add(x);
        x.Text = "&Lưu";
        x.Click += (_, _) => MessageBox.Show(this, "Đã nhận lệnh");
    }

    private void TryLabel()
    {
        var x = new Label();
        Controls.Add(x);
        x.AutoSize = true;
        x.UseMnemonic = false;
        x.Text = $"Tổng: {12 * 3:N0}";
    }

    private void TryLinkLabel()
    {
        var x = new LinkLabel();
        x.AutoSize = true;
        Controls.Add(x);
        x.Text = "Xem hướng dẫn";
        x.LinkClicked += (_, _) => { x.LinkVisited = true; MessageBox.Show("Chọn dòng rồi bấm Sửa."); };
    }

    private void TryTextBox()
    {
        var x = new TextBox();
        Controls.Add(x);
        x.MaxLength = 24;
        x.TextChanged += (_, _) => Text = x.Text.Trim();
    }

    private void TryRichTextBox()
    {
        var x = new RichTextBox();
        Controls.Add(x);
        x.Text = "Lỗi cảm biến";
        x.Select(0, 3);
        x.SelectionColor = Color.DarkRed;
    }

    private void TryMaskedTextBox()
    {
        var x = new MaskedTextBox();
        Controls.Add(x);
        x.Mask = "000-000";
        x.TextChanged += (_, _) => Text = x.MaskCompleted ? "Đủ mã" : "Thiếu mã";
    }

    private void TryNumericUpDown()
    {
        var x = new NumericUpDown();
        Controls.Add(x);
        x.Maximum = 9999;
        x.DecimalPlaces = 2;
        x.Increment = 0.25m;
        x.Value = 12.5m;
    }

    private void TryDomainUpDown()
    {
        var x = new DomainUpDown();
        Controls.Add(x);
        x.Items.Add("Ca sáng");
        x.Items.Add("Ca tối");
        x.ReadOnly = true;
        x.SelectedIndex = 0;
    }

    private void TryCheckBox()
    {
        var x = new CheckBox();
        x.AutoSize = true;
        Controls.Add(x);
        x.Text = "Cho phép sửa";
        x.CheckedChanged += (_, _) => Text = x.Checked ? "Sửa" : "Xem";
    }

    private void TryRadioButton()
    {
        var x = new RadioButton();
        x.AutoSize = true;
        Controls.Add(x);
        x.Text = "Ca ngày";
        x.CheckedChanged += (_, _) => { if (x.Checked) Text = x.Text; };
        Controls.Add(new RadioButton { Text = "Ca tối", Top = 60 });
    }

    private void TryDateTimePicker()
    {
        var x = new DateTimePicker();
        Controls.Add(x);
        x.Format = DateTimePickerFormat.Custom;
        x.CustomFormat = "dd/MM/yyyy HH:mm";
        x.Value = DateTime.Now;
    }

    private void TryMonthCalendar()
    {
        var x = new MonthCalendar();
        Controls.Add(x);
        x.MaxSelectionCount = 7;
        x.SetSelectionRange(DateTime.Today, DateTime.Today.AddDays(6));
    }

    private void TryTrackBar()
    {
        var x = new TrackBar();
        Controls.Add(x);
        x.SetRange(0, 100);
        x.TickFrequency = 10;
        x.ValueChanged += (_, _) => Text = $"{x.Value}%";
    }

    private void TryProgressBar()
    {
        var x = new ProgressBar();
        Controls.Add(x);
        x.Maximum = 20;
        x.Step = 1;
        x.PerformStep();
        var next = new Button { Top = 50, Text = "+1" };
        next.Click += (_, _) => x.PerformStep();
        Controls.Add(next);
    }

    private void TryPictureBox()
    {
        var x = new PictureBox();
        Controls.Add(x);
        x.SizeMode = PictureBoxSizeMode.Zoom;
        x.Image = SystemIcons.Information.ToBitmap();
        x.Disposed += (_, _) => x.Image?.Dispose();
    }

    private void TryListBox()
    {
        var x = new ListBox();
        Controls.Add(x);
        x.Items.AddRange(new object[] { "A", "B" });
        x.SelectedIndexChanged += (_, _) => Text = x.SelectedItem?.ToString() ?? "Chưa chọn";
    }

    private void TryComboBox()
    {
        var x = new ComboBox();
        Controls.Add(x);
        x.DropDownStyle = ComboBoxStyle.DropDownList;
        x.Items.AddRange(new object[] { "Ngày", "Đêm" });
        x.SelectedIndex = 0;
    }

    private void TryCheckedListBox()
    {
        var x = new CheckedListBox();
        Controls.Add(x);
        x.Items.Add("Kiểm tra");
        x.CheckOnClick = true;
        x.ItemCheck += (_, e) => Text = e.NewValue.ToString();
    }

    private void TryListView()
    {
        var x = new ListView();
        x.Dock = DockStyle.Fill;
        Controls.Add(x);
        x.View = View.Details;
        x.Columns.Add("Mã", 100);
        x.Columns.Add("SL", 50);
        x.Items.Add(new ListViewItem(new[] { "A", "5" }));
    }

    private void TryTreeView()
    {
        var x = new TreeView();
        x.Dock = DockStyle.Fill;
        Controls.Add(x);
        var root = x.Nodes.Add("Kho");
        root.Nodes.Add("Kệ A");
        root.Expand();
    }

    private void TryDataGridView()
    {
        var x = new DataGridView();
        x.Dock = DockStyle.Fill;
        Controls.Add(x);
        x.ReadOnly = true;
        x.AllowUserToAddRows = false;
        x.DataSource = new[] { new { Code = "A", Quantity = 5 } };
    }

    private void TryBindingSource()
    {
        var x = new BindingSource();
        Disposed += (_, _) => x.Dispose();
        x.DataSource = new BindingList<string> { "A", "B" };
        var list = new ListBox { DataSource = x };
        Controls.Add(list);
    }

    private void TryBindingNavigator()
    {
        var x = new BindingNavigator();
        Controls.Add(x);
        x.AddStandardItems();
        x.BindingSource = new BindingSource { DataSource = new[] { "A", "B" } };
        var source = x.BindingSource;
        Disposed += (_, _) => source?.Dispose();
    }

    private void TryPropertyGrid()
    {
        var x = new PropertyGrid();
        x.Dock = DockStyle.Fill;
        Controls.Add(x);
        x.SelectedObject = new Button { Text = "Thử" };
        Disposed += (_, _) => (x.SelectedObject as IDisposable)?.Dispose();
    }

    private void TryForm()
    {
        using var dialog = new Form { Text = "Chi tiết" };
        dialog.ShowDialog(this);
        Close();
    }

    private void TryPanel()
    {
        var x = new Panel();
        x.Dock = DockStyle.Fill;
        Controls.Add(x);
        x.AutoScroll = true;
        x.Controls.Add(new TextBox { Dock = DockStyle.Top });
    }

    private void TryGroupBox()
    {
        var x = new GroupBox();
        x.Dock = DockStyle.Fill;
        Controls.Add(x);
        x.Text = "Chế độ";
        x.Controls.Add(new RadioButton { Text = "Tay", Top = 25 });
        x.Controls.Add(new RadioButton { Text = "Tự động", Top = 52 });
    }

    private void TryFlowLayoutPanel()
    {
        var x = new FlowLayoutPanel();
        x.Dock = DockStyle.Fill;
        Controls.Add(x);
        x.FlowDirection = FlowDirection.TopDown;
        x.WrapContents = false;
        x.AutoScroll = true;
        x.Controls.Add(new Button { Text = "A" });
        x.Controls.Add(new Button { Text = "B" });
    }

    private void TryTableLayoutPanel()
    {
        var x = new TableLayoutPanel();
        x.Dock = DockStyle.Fill;
        Controls.Add(x);
        x.ColumnCount = 2;
        x.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        x.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        x.Controls.Add(new Label { Text = "Tên", AutoSize = true }, 0, 0);
        x.Controls.Add(new TextBox { Dock = DockStyle.Fill }, 1, 0);
    }

    private void TrySplitContainer()
    {
        var x = new SplitContainer();
        Controls.Add(x);
        x.Dock = DockStyle.Fill;
        x.Panel1.Controls.Add(new TreeView { Dock = DockStyle.Fill });
        x.Panel2.Controls.Add(new TextBox { Multiline = true, Dock = DockStyle.Fill });
    }

    private void TryTabControl()
    {
        var x = new TabControl();
        x.Dock = DockStyle.Fill;
        Controls.Add(x);
        x.TabPages.Add("Kho");
        x.TabPages.Add("Báo cáo");
        x.SelectTab(1);
    }

    private void TryTabPage()
    {
        var x = new TabPage();
        var tabs = new TabControl { Dock = DockStyle.Fill };
        Controls.Add(tabs);
        tabs.TabPages.Add(x);
        x.Text = "Thông tin";
        x.Controls.Add(new Label { Text = "Xin chào" });
    }

    private void TryUserControl()
    {
        var x = new UserControl();
        x.Dock = DockStyle.Fill;
        Controls.Add(x);
        x.Controls.Add(new Label { Dock = DockStyle.Top, Text = "Trạng thái" });
    }

    private void TryMenuStrip()
    {
        var x = new MenuStrip();
        Controls.Add(x);
        var file = new ToolStripMenuItem("Tệp");
        file.DropDownItems.Add("Đóng", null, (_, _) => Close());
        x.Items.Add(file);
        MainMenuStrip = x;
    }

    private void TryToolStripMenuItem()
    {
        var x = new ToolStripMenuItem();
        var menu = new MenuStrip();
        Controls.Add(menu);
        menu.Items.Add(x);
        x.Text = "Lưu";
        x.ShortcutKeys = Keys.Control | Keys.S;
        x.Click += (_, _) => Text = "Đã nhận lệnh lưu";
    }

    private void TryContextMenuStrip()
    {
        var x = new ContextMenuStrip();
        Disposed += (_, _) => x.Dispose();
        x.Items.Add("Đổi tên", null, (_, _) => Text = "Kho");
        ContextMenuStrip = x;
        Text = "Bấm chuột phải vào vùng trống";
    }

    private void TryToolStrip()
    {
        var x = new ToolStrip();
        Controls.Add(x);
        x.Items.Add(new ToolStripButton("Làm mới", null, (_, _) => Refresh()));
    }

    private void TryStatusStrip()
    {
        var x = new StatusStrip();
        Controls.Add(x);
        var status = new ToolStripStatusLabel("Sẵn sàng") { Spring = true };
        x.Items.Add(status);
    }

    private void TryToolTip()
    {
        var x = new ToolTip();
        Disposed += (_, _) => x.Dispose();
        x.SetToolTip(this, "Nhấn F1 để xem trợ giúp");
        Text = "Rê chuột vào vùng trống";
    }

    private void TryErrorProvider()
    {
        var x = new ErrorProvider();
        Disposed += (_, _) => x.Dispose();
        x.ContainerControl = this;
        var box = new TextBox();
        Controls.Add(box);
        box.TextChanged += (_, _) => x.SetError(box, box.Text.Trim() == "" ? "Thiếu mã" : "");
    }

    private void TryTimer()
    {
        var x = new System.Windows.Forms.Timer();
        Disposed += (_, _) => x.Dispose();
        x.Interval = 1000;
        x.Tick += (_, _) => Text = DateTime.Now.ToString("HH:mm:ss");
        x.Start();
    }

    private void TryNotifyIcon()
    {
        var x = new NotifyIcon();
        Disposed += (_, _) => x.Dispose();
        x.Icon = SystemIcons.Application;
        x.Visible = true;
        x.DoubleClick += (_, _) => { Show(); Activate(); };
        Text = "Xem biểu tượng trong khay hệ thống";
    }

    private void TryImageList()
    {
        var x = new ImageList();
        Disposed += (_, _) => x.Dispose();
        x.ImageSize = new Size(16, 16);
        x.Images.Add("info", SystemIcons.Information);
        var list = new ListView { SmallImageList = x, View = View.List };
        list.Items.Add("Thông tin", "info");
        Controls.Add(list);
    }

    private void TryMessageBox()
    {
        var answer = MessageBox.Show(this, "Bỏ thay đổi?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        if (answer == DialogResult.Yes) Text = "Đã xác nhận";
    }

    private void TryOpenFileDialog()
    {
        using var x = new OpenFileDialog();
        x.Filter = "Văn bản (*.txt)|*.txt";
        if (x.ShowDialog(this) == DialogResult.OK) Text = x.FileName;
    }

    private void TrySaveFileDialog()
    {
        using var x = new SaveFileDialog();
        x.DefaultExt = "txt";
        x.OverwritePrompt = true;
        if (x.ShowDialog(this) == DialogResult.OK) Text = x.FileName;
    }

    private void TryFolderBrowserDialog()
    {
        using var x = new FolderBrowserDialog();
        x.Description = "Chọn thư mục báo cáo";
        if (x.ShowDialog(this) == DialogResult.OK) Text = x.SelectedPath;
    }

    private void TryColorDialog()
    {
        using var x = new ColorDialog();
        x.Color = BackColor;
        if (x.ShowDialog(this) == DialogResult.OK) BackColor = x.Color;
    }

    private void TryFontDialog()
    {
        using var x = new FontDialog();
        x.Font = Font;
        if (x.ShowDialog(this) == DialogResult.OK) Font = x.Font;
    }

    private void TryPrintDialog()
    {
        using var x = new PrintDialog();
        using var doc = new System.Drawing.Printing.PrintDocument();
        x.Document = doc;
        if (x.ShowDialog(this) == DialogResult.OK) Text = doc.PrinterSettings.PrinterName;
    }
}
