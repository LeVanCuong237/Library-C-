# 50 đối tượng Windows Forms

[Trang đầu](../README.md) · [Đồ họa 2D](Graphics.md) · [Hướng dẫn và bài tập](Lessons.md) · [Mã chạy](../Demo/Gallery.cs)

Chọn tab **6 Ví dụ**, chọn một tên rồi bấm **Mở ví dụ**. Đóng cửa sổ con để chọn ví dụ khác. Trong mỗi đoạn dưới, `this` là cửa sổ con, `Text` đứng riêng là tiêu đề cửa sổ và `x` là đối tượng đang học. Các đoạn chạy độc lập trong một phương thức của Form sau khi cửa sổ hiện. Dùng các namespace System.Windows.Forms, System.ComponentModel, System.Drawing và System. Các lời gọi trên Items hoặc Controls thuộc tập hợp con. Mục tương tác chỉ rõ nơi nhận sự kiện hoặc nơi lấy kết quả.


**Hiển thị và nhập liệu**
 [Button](#button) · [Label](#label) · [LinkLabel](#linklabel) · [TextBox](#textbox) · [RichTextBox](#richtextbox) · [MaskedTextBox](#maskedtextbox) · [NumericUpDown](#numericupdown) · [DomainUpDown](#domainupdown) · [CheckBox](#checkbox) · [RadioButton](#radiobutton) · [DateTimePicker](#datetimepicker) · [MonthCalendar](#monthcalendar) · [TrackBar](#trackbar) · [ProgressBar](#progressbar) · [PictureBox](#picturebox)


**Danh sách và dữ liệu**
 [ListBox](#listbox) · [ComboBox](#combobox) · [CheckedListBox](#checkedlistbox) · [ListView](#listview) · [TreeView](#treeview) · [DataGridView](#datagridview) · [BindingSource](#bindingsource) · [BindingNavigator](#bindingnavigator) · [PropertyGrid](#propertygrid)


**Bố cục và cửa sổ**
 [Form](#form) · [Panel](#panel) · [GroupBox](#groupbox) · [FlowLayoutPanel](#flowlayoutpanel) · [TableLayoutPanel](#tablelayoutpanel) · [SplitContainer](#splitcontainer) · [TabControl](#tabcontrol) · [TabPage](#tabpage) · [UserControl](#usercontrol)


**Menu và thành phần hỗ trợ**
 [MenuStrip](#menustrip) · [ToolStripMenuItem](#toolstripmenuitem) · [ContextMenuStrip](#contextmenustrip) · [ToolStrip](#toolstrip) · [StatusStrip](#statusstrip) · [ToolTip](#tooltip) · [ErrorProvider](#errorprovider) · [Timer](#timer) · [NotifyIcon](#notifyicon) · [ImageList](#imagelist)


**Hộp thoại**
 [MessageBox](#messagebox) · [OpenFileDialog](#openfiledialog) · [SaveFileDialog](#savefiledialog) · [FolderBrowserDialog](#folderbrowserdialog) · [ColorDialog](#colordialog) · [FontDialog](#fontdialog) · [PrintDialog](#printdialog)

## Hiển thị và nhập liệu

### Button

**Thực hiện một lệnh** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.button?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — Text đặt nhãn, Enabled cho phép bấm, DialogResult trả kết quả trong hộp thoại.
- Phương thức — PerformClick() kích hoạt nút nếu có thể chọn, Focus() xin tiêu điểm.
- Tương tác — Click dùng cho cả chuột và bàn phím.

```csharp
var x = new Button();
x.AutoSize = true;
Controls.Add(x);
x.Text = "&Lưu";
x.Click += (_, _) => MessageBox.Show(this, "Đã nhận lệnh");
```

Gắn Click đúng một lần. Hai lần += có thể khiến mỗi lần bấm lưu hai bản ghi.

### Label

**Hiển thị kết quả** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.label?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — Text chứa chuỗi, AutoSize tự đo, TextAlign căn chữ, UseMnemonic xử lý &.
- Phương thức — GetPreferredSize(Size) đo kích thước, Invalidate() yêu cầu vẽ lại.
- Tương tác — TextChanged báo đổi nội dung.

```csharp
var x = new Label();
Controls.Add(x);
x.AutoSize = true;
x.UseMnemonic = false;
x.Text = $"Tổng: {12 * 3:N0}";
```

Giữ số trong biến. Đừng đọc lại số từ chuỗi có đơn vị trên nhãn.

### LinkLabel

**Hiển thị liên kết** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.linklabel?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — Links chứa các vùng bấm, LinkVisited đổi kiểu hiển thị.
- Phương thức — Links.Add(start, length, data) tạo vùng liên kết.
- Tương tác — LinkClicked cho biết e.Link.

```csharp
var x = new LinkLabel();
x.AutoSize = true;
Controls.Add(x);
x.Text = "Xem hướng dẫn";
x.LinkClicked += (_, _) => { x.LinkVisited = true; MessageBox.Show("Chọn dòng rồi bấm Sửa."); };
```

LinkClicked cần logic xử lý đích.

### TextBox

**Nhập văn bản** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.textbox?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — Text lấy chuỗi, MaxLength giới hạn nhập, Multiline cho xuống dòng, ReadOnly giữ khả năng sao chép.
- Phương thức — Clear(), SelectAll(), AppendText(string), Focus().
- Tương tác — TextChanged chạy cả khi mã gán Text. KeyDown nhận phím.

```csharp
var x = new TextBox();
Controls.Add(x);
x.MaxLength = 24;
x.TextChanged += (_, _) => Text = x.Text.Trim();
```

Dòng cuối đổi tiêu đề Form. Tránh tự sửa Text liên tục trong TextChanged.

### RichTextBox

**Soạn văn bản có định dạng** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.richtextbox?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — Rtf giữ định dạng, SelectedText là vùng chọn, SelectionColor tô chữ.
- Phương thức — Select(start, length), LoadFile(path), SaveFile(path).
- Tương tác — SelectionChanged cập nhật thanh định dạng.

```csharp
var x = new RichTextBox();
Controls.Add(x);
x.Text = "Lỗi cảm biến";
x.Select(0, 3);
x.SelectionColor = Color.DarkRed;
```

Lưu Text sẽ bỏ định dạng.

### MaskedTextBox

**Nhập theo khuôn** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.maskedtextbox?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — Mask đặt mẫu, MaskCompleted báo đủ ký tự bắt buộc, TextMaskFormat chọn giữ dấu phân cách.
- Phương thức — Clear(), SelectAll().
- Tương tác — MaskInputRejected báo ký tự sai.

```csharp
var x = new MaskedTextBox();
Controls.Add(x);
x.Mask = "000-000";
x.TextChanged += (_, _) => Text = x.MaskCompleted ? "Đủ mã" : "Thiếu mã";
```

0 là chữ số bắt buộc. Đủ khuôn chưa bảo đảm đúng nghiệp vụ.

### NumericUpDown

**Nhập số có giới hạn** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.numericupdown?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — Minimum, Maximum đặt biên, Value là decimal, DecimalPlaces đặt số chữ số hiển thị, Increment đặt bước.
- Phương thức — UpButton(), DownButton() thay đổi theo bước.
- Tương tác — ValueChanged báo giá trị mới.

```csharp
var x = new NumericUpDown();
Controls.Add(x);
x.Maximum = 9999;
x.DecimalPlaces = 2;
x.Increment = 0.25m;
x.Value = 12.5m;
```

Ép sang int làm mất phần lẻ. Đặt biên trước Value.

### DomainUpDown

**Duyệt các lựa chọn bằng nút lên xuống** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.domainupdown?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — Items chứa lựa chọn, ReadOnly chặn gõ tự do, Wrap cho phép quay vòng.
- Phương thức — Items.Add(), UpButton(), DownButton().
- Tương tác — SelectedItemChanged báo đổi mục.

```csharp
var x = new DomainUpDown();
Controls.Add(x);
x.Items.Add("Ca sáng");
x.Items.Add("Ca tối");
x.ReadOnly = true;
x.SelectedIndex = 0;
```

Kiểm tra SelectedItem trước khi đọc.

### CheckBox

**Bật hoặc tắt lựa chọn độc lập** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.checkbox?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — Checked là bool, ThreeState bật trạng thái thứ ba, CheckState phân biệt Indeterminate.
- Phương thức — Focus(), Select().
- Tương tác — CheckedChanged hoặc CheckStateChanged.

```csharp
var x = new CheckBox();
x.AutoSize = true;
Controls.Add(x);
x.Text = "Cho phép sửa";
x.CheckedChanged += (_, _) => Text = x.Checked ? "Sửa" : "Xem";
```

Với ba trạng thái hãy đọc CheckState.

### RadioButton

**Chọn một trong nhiều phương án** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.radiobutton?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — Checked là trạng thái, AutoCheck tự đổi khi bấm.
- Phương thức — PerformClick(), Focus().
- Tương tác — CheckedChanged cũng chạy trên nút vừa mất chọn.

```csharp
var x = new RadioButton();
x.AutoSize = true;
Controls.Add(x);
x.Text = "Ca ngày";
x.CheckedChanged += (_, _) => { if (x.Checked) Text = x.Text; };
Controls.Add(new RadioButton { Text = "Ca tối", Top = 60 });
```

Các nút cùng cha thuộc một nhóm. Dùng hai GroupBox cho hai nhóm.

### DateTimePicker

**Chọn ngày hoặc giờ** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.datetimepicker?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — Value là DateTime, Format và CustomFormat điều khiển hiển thị, Checked báo có chọn khi bật ShowCheckBox.
- Phương thức — Focus(), Select().
- Tương tác — ValueChanged báo thay đổi.

```csharp
var x = new DateTimePicker();
Controls.Add(x);
x.Format = DateTimePickerFormat.Custom;
x.CustomFormat = "dd/MM/yyyy HH:mm";
x.Value = DateTime.Now;
```

MM là tháng, mm là phút. Xử lý ngày bằng Value.Date.

### MonthCalendar

**Chọn khoảng ngày** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.monthcalendar?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — SelectionStart, SelectionEnd, MaxSelectionCount.
- Phương thức — SetDate(date), SetSelectionRange(start,end).
- Tương tác — DateSelected khi người dùng chọn, DateChanged khi phạm vi đổi.

```csharp
var x = new MonthCalendar();
Controls.Add(x);
x.MaxSelectionCount = 7;
x.SetSelectionRange(DateTime.Today, DateTime.Today.AddDays(6));
```

Tính cả hai đầu của khoảng.

### TrackBar

**Kéo chỉnh số nguyên** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.trackbar?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — Minimum, Maximum, Value, TickFrequency.
- Phương thức — SetRange(min,max) đặt hai biên.
- Tương tác — Scroll theo thao tác, ValueChanged cũng nhận thay đổi bằng mã.

```csharp
var x = new TrackBar();
Controls.Add(x);
x.SetRange(0, 100);
x.TickFrequency = 10;
x.ValueChanged += (_, _) => Text = $"{x.Value}%";
```

Chia Value cho 10m nếu mỗi nấc tương ứng 0,1.

### ProgressBar

**Hiển thị tiến độ** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.progressbar?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — Maximum là tổng bước, Value là số đã xong, Style.Marquee biểu thị chờ chưa biết tổng.
- Phương thức — Increment(n), PerformStep().
- Tương tác — Đặt giá trị từ logic tiến độ.

```csharp
var x = new ProgressBar();
Controls.Add(x);
x.Maximum = 20;
x.Step = 1;
x.PerformStep();
var next = new Button { Top = 50, Text = "+1" };
next.Click += (_, _) => x.PerformStep();
Controls.Add(next);
```

Cập nhật trên luồng UI. Xem bài 4.

### PictureBox

**Hiển thị ảnh** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.picturebox?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — Image chứa ảnh, SizeMode.Zoom giữ tỉ lệ, ImageLocation đặt đường dẫn.
- Phương thức — LoadAsync(path), CancelAsync().
- Tương tác — LoadCompleted có e.Error và e.Cancelled.

```csharp
var x = new PictureBox();
Controls.Add(x);
x.SizeMode = PictureBoxSizeMode.Zoom;
x.Image = SystemIcons.Information.ToBitmap();
x.Disposed += (_, _) => x.Image?.Dispose();
```

Ví dụ sở hữu bitmap riêng. Khi thay ảnh, giải phóng ảnh cũ do bạn sở hữu.

## Danh sách và dữ liệu

### ListBox

**Chọn một hoặc nhiều dòng** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.listbox?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — Items cho chế độ thủ công, DataSource gắn nguồn, SelectedItem lấy đối tượng, SelectedIndex trả -1 khi trống.
- Phương thức — Items.Add(), ClearSelected(), SetSelected(i,true).
- Tương tác — SelectedIndexChanged có thể chạy trong lúc nạp.

```csharp
var x = new ListBox();
Controls.Add(x);
x.Items.AddRange(new object[] { "A", "B" });
x.SelectedIndexChanged += (_, _) => Text = x.SelectedItem?.ToString() ?? "Chưa chọn";
```

Khi đặt DataSource, thêm hoặc xóa ở nguồn. Xem bài 2.

### ComboBox

**Chọn từ danh sách thả xuống** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.combobox?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — DropDownStyle giới hạn nhập, DisplayMember là tên hiển thị, ValueMember là khóa, SelectedValue đọc khóa.
- Phương thức — FindStringExact(text), BeginUpdate(), EndUpdate().
- Tương tác — SelectionChangeCommitted cho lựa chọn do người dùng. SelectedIndexChanged còn chạy khi gán mã.

```csharp
var x = new ComboBox();
Controls.Add(x);
x.DropDownStyle = ComboBoxStyle.DropDownList;
x.Items.AddRange(new object[] { "Ngày", "Đêm" });
x.SelectedIndex = 0;
```

Nếu FindStringExact trả -1, chưa tìm được mục.

### CheckedListBox

**Đánh dấu nhiều mục** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.checkedlistbox?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — CheckedItems là tập đã tích, CheckOnClick bật tích ngay.
- Phương thức — SetItemChecked(i,true), GetItemChecked(i).
- Tương tác — ItemCheck xảy ra trước khi tập đã tích cập nhật.

```csharp
var x = new CheckedListBox();
Controls.Add(x);
x.Items.Add("Kiểm tra");
x.CheckOnClick = true;
x.ItemCheck += (_, e) => Text = e.NewValue.ToString();
```

Dòng được tô sáng có thể chưa được tích.

### ListView

**Danh sách nhiều cột hoặc biểu tượng** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.listview?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — View, Columns, Items, FullRowSelect, SelectedItems.
- Phương thức — Columns.Add(), Items.Add(), BeginUpdate(), EndUpdate().
- Tương tác — ItemActivate khi kích hoạt mục, SelectedIndexChanged khi đổi lựa chọn.

```csharp
var x = new ListView();
x.Dock = DockStyle.Fill;
Controls.Add(x);
x.View = View.Details;
x.Columns.Add("Mã", 100);
x.Columns.Add("SL", 50);
x.Items.Add(new ListViewItem(new[] { "A", "5" }));
```

Chế độ Details cần cột. Giữ đối tượng gốc trong Tag nếu cần.

### TreeView

**Điều hướng dữ liệu dạng cây** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.treeview?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — Nodes chứa gốc, SelectedNode có thể null, CheckBoxes bật ô tích.
- Phương thức — Nodes.Add(), ExpandAll(), CollapseAll().
- Tương tác — AfterSelect nhận e.Node.

```csharp
var x = new TreeView();
x.Dock = DockStyle.Fill;
Controls.Add(x);
var root = x.Nodes.Add("Kho");
root.Nodes.Add("Kệ A");
root.Expand();
```

Giữ mã định danh trong TreeNode.Tag nếu tên có thể trùng.

### DataGridView

**Bảng dữ liệu có cột** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.datagridview?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — DataSource gắn nguồn, AutoGenerateColumns sinh cột, ReadOnly khóa sửa, CurrentRow?.DataBoundItem lấy đối tượng.
- Phương thức — EndEdit(), ClearSelection(), AutoResizeColumns().
- Tương tác — SelectionChanged, CellValidating, DataError.

```csharp
var x = new DataGridView();
x.Dock = DockStyle.Fill;
Controls.Add(x);
x.ReadOnly = true;
x.AllowUserToAddRows = false;
x.DataSource = new[] { new { Code = "A", Quantity = 5 } };
```

Khi lọc hay sắp xếp, lấy khóa từ DataBoundItem. Xem bài 3.

### BindingSource

**Trung gian giữa nguồn và giao diện** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.bindingsource?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — DataSource là nguồn, Current là đối tượng hiện tại, Position là chỉ số.
- Phương thức — MoveNext(), EndEdit(), ResetBindings(false).
- Tương tác — CurrentChanged khi đổi bản ghi, ListChanged khi danh sách đổi.

```csharp
var x = new BindingSource();
Disposed += (_, _) => x.Dispose();
x.DataSource = new BindingList<string> { "A", "B" };
var list = new ListBox { DataSource = x };
Controls.Add(list);
```

Filter và Sort phụ thuộc khả năng của nguồn. Kiểm tra SupportsFiltering.

### BindingNavigator

**Thanh điều hướng bản ghi** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.bindingnavigator?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — BindingSource trỏ đến nguồn, PositionItem hiển thị vị trí.
- Phương thức — AddStandardItems() tạo nút chuẩn trên thanh trống.
- Tương tác — Dùng CurrentChanged của nguồn.

```csharp
var x = new BindingNavigator();
Controls.Add(x);
x.AddStandardItems();
x.BindingSource = new BindingSource { DataSource = new[] { "A", "B" } };
var source = x.BindingSource;
Disposed += (_, _) => source?.Dispose();
```

Chỉ thêm bộ nút một lần. Mảng có kích thước cố định.

### PropertyGrid

**Xem và sửa thuộc tính đối tượng** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.propertygrid?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — SelectedObject là đối tượng, PropertySort chọn thứ tự.
- Phương thức — Refresh(), ExpandAllGridItems().
- Tương tác — PropertyValueChanged báo người dùng sửa.

```csharp
var x = new PropertyGrid();
x.Dock = DockStyle.Fill;
Controls.Add(x);
x.SelectedObject = new Button { Text = "Thử" };
Disposed += (_, _) => (x.SelectedObject as IDisposable)?.Dispose();
```

Chỉ đưa đối tượng cho phép chỉnh sửa vào bảng.

## Bố cục và cửa sổ

### Form

**Cửa sổ chính hoặc phụ** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.form?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — Text đặt tiêu đề, ClientSize là vùng nội dung, AcceptButton cho Enter, CancelButton cho Esc.
- Phương thức — Show(), ShowDialog(owner), Close().
- Tương tác — Load, Shown, FormClosing có e.Cancel.

```csharp
using var dialog = new Form { Text = "Chi tiết" };
dialog.ShowDialog(this);
Close();
```

ShowDialog chờ cửa sổ đóng. Dùng using với hộp thoại.

### Panel

**Gom control trong một vùng** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.panel?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — Controls chứa con, Dock, AutoScroll, Padding.
- Phương thức — Controls.Add(), SuspendLayout(), ResumeLayout().
- Tương tác — Resize, Paint.

```csharp
var x = new Panel();
x.Dock = DockStyle.Fill;
Controls.Add(x);
x.AutoScroll = true;
x.Controls.Add(new TextBox { Dock = DockStyle.Top });
```

AutoScroll hỗ trợ nội dung vượt vùng hiển thị.

### GroupBox

**Nhóm có tiêu đề** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.groupbox?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — Text là tiêu đề, Enabled chi phối các control con.
- Phương thức — Controls.AddRange().
- Tương tác — Theo dõi CheckedChanged của các nút con.

```csharp
var x = new GroupBox();
x.Dock = DockStyle.Fill;
Controls.Add(x);
x.Text = "Chế độ";
x.Controls.Add(new RadioButton { Text = "Tay", Top = 25 });
x.Controls.Add(new RadioButton { Text = "Tự động", Top = 52 });
```

Đặt RadioButton trực tiếp cùng cha để loại trừ lẫn nhau.

### FlowLayoutPanel

**Xếp control lần lượt** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.flowlayoutpanel?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — FlowDirection chọn chiều, WrapContents xuống hàng, AutoScroll cho cuộn.
- Phương thức — SetFlowBreak(control,true), Controls.Add().
- Tương tác — Layout khi cần bố trí lại.

```csharp
var x = new FlowLayoutPanel();
x.Dock = DockStyle.Fill;
Controls.Add(x);
x.FlowDirection = FlowDirection.TopDown;
x.WrapContents = false;
x.AutoScroll = true;
x.Controls.Add(new Button { Text = "A" });
x.Controls.Add(new Button { Text = "B" });
```

Dùng Margin trên con để tạo khoảng cách.

### TableLayoutPanel

**Căn thẳng nhiều hàng cột** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.tablelayoutpanel?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — ColumnCount, RowCount, ColumnStyles, RowStyles.
- Phương thức — Controls.Add(control,column,row), SetColumnSpan().
- Tương tác — Layout khi đổi kích thước.

```csharp
var x = new TableLayoutPanel();
x.Dock = DockStyle.Fill;
Controls.Add(x);
x.ColumnCount = 2;
x.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
x.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
x.Controls.Add(new Label { Text = "Tên", AutoSize = true }, 0, 0);
x.Controls.Add(new TextBox { Dock = DockStyle.Fill }, 1, 0);
```

Chỉ số bắt đầu từ 0. Percent chia phần diện tích còn lại.

### SplitContainer

**Hai vùng có thanh chia** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.splitcontainer?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — Panel1, Panel2, Orientation, SplitterDistance.
- Phương thức — Panel1.Controls.Add(), Panel2.Controls.Add().
- Tương tác — SplitterMoved khi kéo xong.

```csharp
var x = new SplitContainer();
Controls.Add(x);
x.Dock = DockStyle.Fill;
x.Panel1.Controls.Add(new TreeView { Dock = DockStyle.Fill });
x.Panel2.Controls.Add(new TextBox { Multiline = true, Dock = DockStyle.Fill });
```

Đặt khoảng chia khi kích thước đủ lớn cho hai panel.

### TabControl

**Chuyển giữa các trang** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.tabcontrol?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — TabPages, SelectedIndex, SelectedTab.
- Phương thức — TabPages.Add(), SelectTab(index).
- Tương tác — Selecting có thể hủy, SelectedIndexChanged báo chuyển.

```csharp
var x = new TabControl();
x.Dock = DockStyle.Fill;
Controls.Add(x);
x.TabPages.Add("Kho");
x.TabPages.Add("Báo cáo");
x.SelectTab(1);
```

Thêm control vào trang tương ứng.

### TabPage

**Vùng chứa của một tab** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.tabpage?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — Text đặt tên tab, Padding tạo lề.
- Phương thức — Controls.Add().
- Tương tác — Enter khi nhận tiêu điểm trong trang.

```csharp
var x = new TabPage();
var tabs = new TabControl { Dock = DockStyle.Fill };
Controls.Add(tabs);
tabs.TabPages.Add(x);
x.Text = "Thông tin";
x.Controls.Add(new Label { Text = "Xin chào" });
```

Gắn trang vào TabControl.TabPages.

### UserControl

**Tái sử dụng cụm giao diện** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.usercontrol?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — Controls, AutoSize và các property bạn khai báo.
- Phương thức — Controls.Add(), OnLoad() khi tạo lớp con.
- Tương tác — Load hoặc event riêng.

```csharp
var x = new UserControl();
x.Dock = DockStyle.Fill;
Controls.Add(x);
x.Controls.Add(new Label { Dock = DockStyle.Top, Text = "Trạng thái" });
```

Đóng gói control con bằng property và event có ý nghĩa.

## Menu và thành phần hỗ trợ

### MenuStrip

**Menu chính** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.menustrip?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — Items giữ menu cấp đầu, Form.MainMenuStrip xác định menu chính.
- Phương thức — Items.Add(), DropDownItems.Add() trên mục.
- Tương tác — ItemClicked hoặc Click của từng mục.

```csharp
var x = new MenuStrip();
Controls.Add(x);
var file = new ToolStripMenuItem("Tệp");
file.DropDownItems.Add("Đóng", null, (_, _) => Close());
x.Items.Add(file);
MainMenuStrip = x;
```

Gắn thanh vào Controls của Form.

### ToolStripMenuItem

**Mục lệnh hoặc menu con** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.toolstripmenuitem?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — ShortcutKeys, CheckOnClick, Checked, DropDownItems.
- Phương thức — PerformClick(), DropDownItems.Add().
- Tương tác — Click, CheckedChanged.

```csharp
var x = new ToolStripMenuItem();
var menu = new MenuStrip();
Controls.Add(menu);
menu.Items.Add(x);
x.Text = "Lưu";
x.ShortcutKeys = Keys.Control | Keys.S;
x.Click += (_, _) => Text = "Đã nhận lệnh lưu";
```

Thêm mục vào Items của menu. Dùng chung hàm lưu với Button.

### ContextMenuStrip

**Menu chuột phải** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.contextmenustrip?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — Items, SourceControl cho biết nơi mở.
- Phương thức — Show(control,point), Close().
- Tương tác — Opening cho phép hủy.

```csharp
var x = new ContextMenuStrip();
Disposed += (_, _) => x.Dispose();
x.Items.Add("Đổi tên", null, (_, _) => Text = "Kho");
ContextMenuStrip = x;
Text = "Bấm chuột phải vào vùng trống";
```

Kiểm tra dòng đang chọn trước khi sửa.

### ToolStrip

**Thanh công cụ** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.toolstrip?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — Items, GripStyle, Dock.
- Phương thức — Items.Add().
- Tương tác — ItemClicked hoặc Click của nút.

```csharp
var x = new ToolStrip();
Controls.Add(x);
x.Items.Add(new ToolStripButton("Làm mới", null, (_, _) => Refresh()));
```

Refresh chỉ vẽ lại. Muốn nạp dữ liệu hãy gọi hàm đọc nguồn.

### StatusStrip

**Thanh trạng thái** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.statusstrip?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — Items, SizingGrip, Dock.
- Phương thức — Items.Add().
- Tương tác — Cập nhật từ sự kiện của công việc.

```csharp
var x = new StatusStrip();
Controls.Add(x);
var status = new ToolStripStatusLabel("Sẵn sàng") { Spring = true };
x.Items.Add(status);
```

Giữ tham chiếu status để đổi Text sau này.

### ToolTip

**Gợi ý ngắn khi rê chuột** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.tooltip?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — AutoPopDelay, InitialDelay, ShowAlways.
- Phương thức — SetToolTip(control,text), RemoveAll().
- Tương tác — Popup trước khi hiển thị.

```csharp
var x = new ToolTip();
Disposed += (_, _) => x.Dispose();
x.SetToolTip(this, "Nhấn F1 để xem trợ giúp");
Text = "Rê chuột vào vùng trống";
```

Chức năng quan trọng cần nhãn nhìn thấy được.

### ErrorProvider

**Báo lỗi cạnh ô nhập** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.errorprovider?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — ContainerControl đặt form cha, BlinkStyle chọn nhấp nháy.
- Phương thức — SetError(control,text), GetError(control), Clear().
- Tương tác — Kết hợp TextChanged hoặc Validating của ô nhập.

```csharp
var x = new ErrorProvider();
Disposed += (_, _) => x.Dispose();
x.ContainerControl = this;
var box = new TextBox();
Controls.Add(box);
box.TextChanged += (_, _) => x.SetError(box, box.Text.Trim() == "" ? "Thiếu mã" : "");
```

Biểu tượng lỗi không tự ngăn lưu. Kiểm tra lại trong logic.

### Timer

**Cập nhật định kỳ trên UI** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.timer?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — Interval tính bằng mili giây, Enabled bật chạy.
- Phương thức — Start(), Stop(), Dispose().
- Tương tác — Tick chạy trên luồng giao diện.

```csharp
var x = new System.Windows.Forms.Timer();
Disposed += (_, _) => x.Dispose();
x.Interval = 1000;
x.Tick += (_, _) => Text = DateTime.Now.ToString("HH:mm:ss");
x.Start();
```

Dùng System.Windows.Forms.Timer. Tick có thể trễ khi UI bận.

### NotifyIcon

**Biểu tượng khay hệ thống** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.notifyicon?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — Icon, Visible, Text, ContextMenuStrip.
- Phương thức — ShowBalloonTip(ms), Dispose().
- Tương tác — DoubleClick, MouseClick.

```csharp
var x = new NotifyIcon();
Disposed += (_, _) => x.Dispose();
x.Icon = SystemIcons.Application;
x.Visible = true;
x.DoubleClick += (_, _) => { Show(); Activate(); };
Text = "Xem biểu tượng trong khay hệ thống";
```

Khi thoát đặt Visible=false và Dispose.

### ImageList

**Bộ ảnh dùng cho danh sách** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.imagelist?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — Images, ImageSize, ColorDepth.
- Phương thức — Images.Add(key,image), Images.RemoveByKey(key).
- Tương tác — Gắn vào SmallImageList của ListView.

```csharp
var x = new ImageList();
Disposed += (_, _) => x.Dispose();
x.ImageSize = new Size(16, 16);
x.Images.Add("info", SystemIcons.Information);
var list = new ListView { SmallImageList = x, View = View.List };
list.Items.Add("Thông tin", "info");
Controls.Add(list);
```

Đặt kích thước trước khi thêm ảnh. Chọn bằng ImageKey.

## Hộp thoại

### MessageBox

**Thông báo hoặc xác nhận** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.messagebox?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — Lớp dùng lệnh static. Kết quả là DialogResult.
- Phương thức — Show(owner,text,caption,buttons,icon,defaultButton).
- Tương tác — Đọc kết quả sau khi đóng.

```csharp
var answer = MessageBox.Show(this, "Bỏ thay đổi?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
if (answer == DialogResult.Yes) Text = "Đã xác nhận";
```

Lệnh xóa nên mặc định chọn No.

### OpenFileDialog

**Chọn tệp để mở** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.openfiledialog?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — Filter, FileName, FileNames, Multiselect.
- Phương thức — ShowDialog(this), OpenFile().
- Tương tác — FileOk trước khi chấp nhận.

```csharp
using var x = new OpenFileDialog();
x.Filter = "Văn bản (*.txt)|*.txt";
if (x.ShowDialog(this) == DialogResult.OK) Text = x.FileName;
```

Chọn đường dẫn xong mới đọc tệp. Xử lý lỗi I/O.

### SaveFileDialog

**Chọn nơi lưu** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.savefiledialog?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — DefaultExt, AddExtension, OverwritePrompt, FileName.
- Phương thức — ShowDialog(this).
- Tương tác — FileOk.

```csharp
using var x = new SaveFileDialog();
x.DefaultExt = "txt";
x.OverwritePrompt = true;
if (x.ShowDialog(this) == DialogResult.OK) Text = x.FileName;
```

Ví dụ chỉ lấy đường dẫn. Lệnh ghi tệp là bước riêng.

### FolderBrowserDialog

**Chọn thư mục** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.folderbrowserdialog?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — SelectedPath, Description, ShowNewFolderButton.
- Phương thức — ShowDialog(this).
- Tương tác — Kiểm tra DialogResult.OK.

```csharp
using var x = new FolderBrowserDialog();
x.Description = "Chọn thư mục báo cáo";
if (x.ShowDialog(this) == DialogResult.OK) Text = x.SelectedPath;
```

Hủy thì giữ nguyên lựa chọn trước.

### ColorDialog

**Chọn màu** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.colordialog?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — Color, FullOpen, CustomColors.
- Phương thức — ShowDialog(this).
- Tương tác — Kiểm tra DialogResult.OK.

```csharp
using var x = new ColorDialog();
x.Color = BackColor;
if (x.ShowDialog(this) == DialogResult.OK) BackColor = x.Color;
```

Bảo đảm màu chữ đủ tương phản.

### FontDialog

**Chọn phông chữ** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.fontdialog?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — Font, Color, ShowColor, ShowApply.
- Phương thức — ShowDialog(this).
- Tương tác — Apply khi bật ShowApply.

```csharp
using var x = new FontDialog();
x.Font = Font;
if (x.ShowDialog(this) == DialogResult.OK) Font = x.Font;
```

Thử phông lớn để phát hiện chữ bị cắt.

### PrintDialog

**Chọn máy in và thiết lập** · [API Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.printdialog?view=windowsdesktop-10.0)

- Thuộc tính và dữ liệu — Document, PrinterSettings, AllowSomePages.
- Phương thức — ShowDialog(this).
- Tương tác — PrintPage thuộc PrintDocument.

```csharp
using var x = new PrintDialog();
using var doc = new System.Drawing.Printing.PrintDocument();
x.Document = doc;
if (x.ShowDialog(this) == DialogResult.OK) Text = doc.PrinterSettings.PrinterName;
```

Ví dụ chỉ chọn máy in. Cần logic vẽ trang và lệnh Print riêng.
