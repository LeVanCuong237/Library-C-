# Từ lần bấm đầu tiên đến một màn hình quản lý

[Trang đầu và cách chạy](../README.md) · [Đồ họa 2D](Graphics.md) · [Tra cứu 50 đối tượng](Controls.md) · [Đọc mã của 4 bài](../Demo/Lessons.cs)

Thử dự đoán kết quả trước khi bấm. Mỗi bài có một chỗ dừng để bạn thay đổi mã, chạy lại và kiểm tra dự đoán.

## 0 · Đọc một dòng C#

Trong `private readonly Button _save = new() { Text = "Lưu" };`, đọc từ trái sang phải.

| Phần | Ý nghĩa |
|---|---|
| `private` | Chỉ mã bên trong lớp truy cập trực tiếp |
| `readonly` | Sau khi khởi tạo, field không thể trỏ sang nút khác. Vẫn có thể đổi chữ trên nút |
| `Button` | Kiểu của đối tượng |
| `_save` | Field do bạn khai báo trong lớp Form. Dấu gạch dưới là quy ước |
| `new()` | Gọi constructor để tạo một Button |
| `Text = "Lưu"` | Gán property sau khi tạo đối tượng |

Phân biệt các loại thành viên bằng câu hỏi bạn đang đặt.

| Muốn biết | Loại | Ví dụ |
|---|---|---|
| Lớp lưu trạng thái ở đâu? | Field, trường dữ liệu | `private int _count;` mặc định bằng 0 |
| Đọc hoặc đặt giá trị nào? | Property, thuộc tính | `_save.Enabled = false;` gọi setter |
| Ra lệnh gì? | Method, phương thức | `_save.Focus()` trả bool, `input.Clear()` trả void |
| Khi nào cần phản ứng? | Event, sự kiện | `_save.Click += SaveClicked;` |
| Tạo đối tượng thế nào? | Constructor, hàm khởi tạo | `new Label()` |

`var add` trong một phương thức là biến cục bộ. Handler có thể tiếp tục dùng biến đó nhờ lambda giữ tham chiếu. Nếu nhiều phương thức của Form cùng cần một đối tượng, cân nhắc dùng field. Trong phần lớn control, thành viên bạn cấu hình là property. Bảng **Properties** của Designer cũng chủ yếu hiện property.

### Cửa sổ được tạo thế nào?

[Program.cs](../Demo/Program.cs) chạy trên luồng STA, khởi tạo cấu hình ứng dụng rồi gọi `Application.Run(new Lessons())`. Constructor của Lessons tạo các tab. Vòng lặp thông điệp tiếp nhận bàn phím, chuột và yêu cầu vẽ. Một handler chạy lâu sẽ chặn các thao tác tiếp theo.

**Dùng Designer trong dự án riêng**. Tạo dự án Windows Forms App, kéo Button và Label từ Toolbox. Đổi (Name) thành btnAdd và lblResult, đổi Text của nút thành Tăng. Nhấp đúp nút để tạo handler. Đặt field trong lớp Form, ngoài mọi phương thức. Giữ `InitializeComponent()` trong constructor. Tránh sửa tay file Designer và tránh gắn thêm Click nếu Designer đã gắn.

```csharp
private int _count;

private void btnAdd_Click(object? sender, EventArgs e)
{
    _count++;
    lblResult.Text = $"Đã bấm {_count} lần";
}
```

`sender` là đối tượng phát sự kiện. `e` là dữ liệu sự kiện. Với `KeyDown`, kiểu dữ liệu là KeyEventArgs và bạn có thể đọc `e.KeyCode`. Dự án Demo tạo control bằng mã để bạn thấy toàn bộ bước khởi tạo.

### Thuộc tính chung của Control

| Nhu cầu | Thành viên và cách dùng |
|---|---|
| Định danh và chữ hiển thị | `Name` là tên để tra trong cây control. `Text` là nội dung hiển thị tùy loại. Đổi Name lúc chạy không đổi tên biến C# |
| Kích thước và vị trí | `Location = new Point(12,12)`, `Size = new Size(180,32)` tính theo vùng cha. Layout có thể đặt lại |
| Co giãn | `Dock = DockStyle.Fill` lấp vùng còn lại. `Anchor = AnchorStyles.Top \| AnchorStyles.Right` giữ khoảng cách với hai mép |
| Khoảng trắng | `Padding` là lề trong. `Margin` là khoảng cách ngoài khi layout cha có hỗ trợ |
| Chữ, màu | `Font`, `ForeColor`, `BackColor`. Luôn kèm chữ giải thích nếu dùng màu báo lỗi |
| Khả năng thao tác | `Visible` ẩn/hiện, `Enabled` khóa/mở. Với TextBox, ReadOnly vẫn cho chọn và sao chép |
| Bàn phím | `TabIndex` đặt thứ tự trong cùng cha, `TabStop` cho phép đi tới bằng Tab, `AccessibleName` mô tả cho trình đọc màn hình |
| Vòng đời | `Controls.Add(child)` gắn con. `Controls.Remove(child)` tách con. Gọi `Dispose()` nếu bỏ hẳn và bạn sở hữu nó |

**Thử bố cục**. Mở TableLayoutPanel ở tab 6. Kéo rộng cửa sổ. Cột nhãn dùng AutoSize nên giữ vừa chữ, cột nhập dùng Percent và TextBox dùng Fill nên mở rộng. Thử lại với chữ tiếng Việt dài và mức phóng đại màn hình 150%. Các trang bài tập dùng một số chiều rộng cố định và cho cuộn khi thiếu chỗ.

## 1 · Button và Label

Mở tab **1 Bộ đếm**. Bấm Tăng hai lần, sau đó Đặt lại. Kết quả lần lượt là 1, 2, 0. Nút Đặt lại bị khóa khi số bằng 0.

| Dòng trong Counter() | Điều xảy ra |
|---|---|
| `Page("1  Bộ đếm")` | Tạo trang và trả về panel xếp con từ trên xuống |
| `Caption(...)` | Tạo Label tự giãn theo chữ |
| `ActionButton("&Tăng")` | Tạo Button, đánh dấu T làm phím truy cập |
| `page.Controls.AddRange(...)` | Đặt ba đối tượng vào đúng vùng chứa |
| `void Render()` | Khai báo hàm cục bộ. Chỉ chạy khi được gọi |
| `result.Text = $"Đã bấm {_count} lần";` | Nội suy số hiện tại thành chuỗi mới |
| `reset.Enabled = _count > 0;` | Kết quả phép so sánh là bool |
| `add.Enabled = _count < int.MaxValue;` | Chặn tăng quá giới hạn int |
| `add.Click += (_, _) => { _count++; Render(); };` | Đăng ký hàm chạy sau này. Hai dấu _ bỏ qua hai tham số |
| `reset.Click += ...` | Đưa trạng thái về 0 rồi dựng lại chữ và nút |
| `Render();` ở cuối | Đồng bộ trạng thái ban đầu trước khi người dùng bấm |

Nếu khai báo `int count = 0;` **bên trong** Click, mỗi lần bấm tạo lại biến và kết quả luôn là 1. Nếu gắn cùng handler hai lần, một lần bấm có thể tăng 2. Khi đăng ký với nguồn sống lâu hơn Form, dùng handler có tên và gỡ bằng `-=` lúc kết thúc.

## 2 · “List” có nhiều nghĩa

| Kiểu | Khi nào dùng | Thao tác điển hình |
|---|---|---|
| `List<T>` | Lưu dữ liệu theo thứ tự, cho phép trùng | `Add`, `Insert`, `Remove`, `RemoveAt`, `Find`, `Sort`, `Clear` |
| `BindingList<T>` | Danh sách thông báo thêm/xóa cho UI | `Add`, `RemoveAt`, event `ListChanged` |
| `ListBox` | Hiển thị một cột, chọn dòng | `SelectedItem`, `SelectedIndex` |
| `ListView` | Hiển thị biểu tượng hoặc nhiều cột tự điền | `Items`, `SubItems`, `SelectedItems` |
| `ComboBox` | Chọn một giá trị với ít diện tích | `SelectedValue`, `DisplayMember` |
| `DataGridView` | Từng dòng là bản ghi, từng cột là thuộc tính | `DataSource`, `DataPropertyName` |

### Thử List trong một chương trình Console

```csharp
var codes = new List<string> { "B", "A" }; // Count bằng 2.
codes.Add("C");                             // B, A, C
codes.Insert(1, "D");                       // B, D, A, C
codes.Remove("B");                         // Xóa lần xuất hiện đầu, trả bool.
codes.Sort(StringComparer.Ordinal);        // A, C, D
Console.WriteLine(codes[0]);               // A
codes.RemoveAt(1);                          // A, D
Console.WriteLine(string.Join(", ", codes));
```

`Count` là số phần tử, `Capacity` là số chỗ đã cấp phát. Chỉ số hợp lệ từ 0 đến Count − 1. Đọc bằng chỉ số O(1), Add trung bình dồn O(1), tìm tuần tự và xóa giữa O(n). Khi cần tìm theo khóa nhiều lần, cân nhắc `Dictionary<string, Part>` với `TryGetValue`. Khi chỉ cần chống trùng, dùng `HashSet<string>`. `Queue<T>` lấy phần tử vào trước, `Stack<T>` lấy phần tử vào sau.

### Theo dõi tab 2

1. Gõ hai dấu cách. TextChanged gọi Render. Trim bỏ khoảng trắng hai đầu, Length bằng 0 nên nút Thêm vẫn khóa.
2. Gõ ` An ` và bấm Thêm. `names.Add(input.Text.Trim())` lưu An. BindingList phát ListChanged và ListBox cập nhật.
3. `SelectedIndex = names.Count - 1` chọn tên cuối. Clear xóa ô nhập và Focus đưa con trỏ về đó.
4. Gõ `an`. Any kiểm tra từng tên bằng OrdinalIgnoreCase, tìm thấy An nên không cho thêm.
5. Chọn tên rồi xóa. Chỉ gọi RemoveAt khi chỉ số từ 0 trở lên. Ví dụ này giữ nguyên thứ tự nguồn và giao diện.

**Hai cách nạp dữ liệu**. Với danh sách nhỏ cố định, thêm vào Items như ví dụ ListBox ở tab 6. Khi đã gắn DataSource, sửa trên nguồn. List thường không phát thông báo thêm/xóa. Với đối tượng có property thay đổi tại chỗ, triển khai INotifyPropertyChanged hoặc chủ động nạp lại như bài 3.

## 3 · Kho linh kiện

Mở [Inventory.cs](../Core/Inventory.cs) cạnh phương thức Stock. Thêm R01 với số lượng 5 và C02 với số lượng 3. Lọc R, chọn R01, sửa số lượng thành 7 rồi bấm Sửa. Bảng hiện một dòng, tổng toàn kho là 10. Thử xóa và chọn No, dữ liệu vẫn giữ nguyên.

| Bước | Dòng quyết định | Vì sao |
|---|---|---|
| Nhập | `(int)qty.Value` | NumericUpDown trả decimal. Bài này chỉ nhận số nguyên |
| Kiểm tra | `inventory.Add(code.Text, ...)` | Core bỏ khoảng trắng, kiểm tra độ dài, khoảng số và trùng mã |
| Báo lỗi | `if (error != null) ... return;` | Dừng trước khi xóa ô nhập để người dùng sửa |
| Cập nhật | `_parts.Add(new Part(code, quantity));` | Dữ liệu chỉ thay đổi sau khi mọi điều kiện đạt |
| Lọc | `Where(...).OrderBy(...).ToList()` | Lọc theo chuỗi con, xếp theo mã và tạo danh sách kết quả độc lập |
| Hiện bảng | `grid.DataSource = rows;` | DataPropertyName lấy tên từ nameof để tránh sai chính tả |
| Sửa | `_parts[i] with { Quantity = quantity }` | Tạo record mới, giữ nguyên mã |
| Xóa | `SelectedRows[0].DataBoundItem` | Đọc mã của bản ghi thật dù thứ tự hiển thị đã đổi |
| Tính tổng | `Sum(p => (long)p.Quantity)` | Cộng trên toàn bộ nguồn, dùng long để có khoảng giá trị rộng hơn |

Sau mỗi lần nạp, ứng dụng bỏ chọn để tránh sửa nhầm dòng. Khi thêm thành công, bộ lọc được bỏ để thấy mã mới. **Mã mới** chỉ dùng để thêm, thao tác sửa chỉ đổi số lượng. Dữ liệu nằm trong RAM và mất khi đóng ứng dụng.

Với n mã ngắn và k kết quả, tìm/lọc tốn O(n), sắp xếp O(k log k), danh sách phụ O(k). Tổng tốn O(n). Với dữ liệu lớn, cân nhắc trì hoãn tìm đến khi ngừng gõ hoặc phân trang.

## 4 · Chờ mà cửa sổ vẫn phản hồi

Bấm Bắt đầu, chuyển tab rồi quay lại bấm Hủy. Sau đó chạy lại đến hết 20 bước.

1. Tạo CancellationTokenSource cho một lượt. Khóa Bắt đầu để ngăn chạy chồng.
2. `await Task.Delay(200, source.Token)` nhường luồng UI khi đang chờ. Đây là mô phỏng, thời gian thực tế có thể dài hơn 4 giây.
3. Handler tiếp tục trên ngữ cảnh UI, kiểm tra yêu cầu hủy rồi cập nhật Value.
4. Nút Hủy và FormClosing yêu cầu hủy. OperationCanceledException dẫn tới trạng thái Đã hủy.
5. `finally` khôi phục nút nếu Form còn tồn tại. `using` giải phóng nguồn hủy.

Với I/O, ưu tiên API bất đồng bộ. Với tính toán nặng, có thể dùng Task.Run cho phần thuần logic rồi nhận kết quả sau await. Tránh gọi Thread.Sleep, .Wait() hoặc .Result trên luồng giao diện. Chỉ dùng async void ở ranh giới sự kiện, các hàm nghiệp vụ bất đồng bộ nên trả Task và xử lý lỗi dự kiến.

## 5 · Cách đọc bảng API

Chọn Button, nhập Click rồi bật/tắt **Gồm kế thừa**. Xem lớp khai báo trong ngoặc vuông. Tìm PerformClick và so sánh với Click. Chọn `List<String>`, tìm Add rồi Count. Chọn Color hoặc Point để tìm field công khai như Empty.

Công cụ dùng reflection trên runtime đang chạy. Nó liệt kê constructor, field, property, method thông thường và event public. Chữ ký rút gọn dùng tên CLR như Int32 cho int, String cho string và Void khi hàm không trả giá trị. Bảng bỏ qua thành viên private, toán tử và các hàm truy cập đặc biệt. Phương thức mở rộng LINQ như Where nằm ở Enumerable. Dùng liên kết Microsoft trong từng mục để đọc ngoại lệ và tham số chi tiết.

## 6 · Bài tập tăng dần

### A · Giới hạn bộ đếm

Chặn tăng ở 10. Đặt lại phải cho tăng tiếp.

<details><summary>Lời giải và cách thử</summary>

Trong Render thay dòng gán add.Enabled bằng `add.Enabled = _count < 10;`. Bấm 10 lần, kiểm tra nút bị khóa. Bấm Đặt lại, kiểm tra nút mở. Render chạy sau cả hai lệnh nên không cần sửa riêng từng handler.

</details>

### B · Thêm bằng Enter

Trong tab Danh sách, Enter chỉ thêm khi tên hợp lệ.

<details><summary>Lời giải và cách thử</summary>

Đặt trong Names sau khi tạo nút. Dùng lại lệnh hiện có để hai cách thêm cùng tuân thủ một quy tắc.

```csharp
input.KeyDown += (_, e) =>
{
    if (e.KeyCode != Keys.Enter) return;
    e.SuppressKeyPress = true;
    if (add.Enabled) add.PerformClick();
};
```

Thử trống, An, an. Chỉ An được thêm một lần.

</details>

### C · Tính tổng riêng cho kết quả lọc

Giữ nguyên tổng toàn kho và bổ sung tổng của các dòng đang hiện.

<details><summary>Lời giải và cách thử</summary>

Trong Reload thay dòng gán summary.Text.

```csharp
long visible = rows.Sum(p => (long)p.Quantity);
summary.Text = $"Hiện {rows.Count} mã, số lượng {visible} / {inventory.Total}";
```

Với A = 2, B = 3, lọc A được 2 / 5, lọc Z được 0 / 5. Thêm O(k) thời gian.

</details>

### D · Xuất kho có kiểm tra

Viết hàm trừ số lượng, từ chối xuất quá tồn và giữ nguyên dữ liệu khi lỗi.

<details><summary>Lời giải và cách thử</summary>

Thêm vào Inventory. Hàm kiểm tra trước khi thay record, O(n) thời gian và O(1) bộ nhớ phụ.

```csharp
public string? Issue(string code, int amount)
{
    int i = IndexOf(code);
    if (i < 0) return "Không có mã.";
    Part part = _parts[i];
    if (amount <= 0 || amount > part.Quantity) return "Số lượng xuất không hợp lệ.";
    _parts[i] = part with { Quantity = part.Quantity - amount };
    return null;
}
```

Thêm vào Tests trước dòng in kết quả, cập nhật số ca kiểm tra. Với A còn 3, xuất 4 phải lỗi và còn 3. Xuất đúng 3 phải thành công và còn 0. Ở UI, tạo ô số lượng xuất riêng, đọc mã qua Selected(), gọi Issue, hiện lỗi hoặc Reload.

</details>

## Tự kiểm tra

1. Vì sao nút Lưu có Text nhưng bạn không thấy Text trong nhóm Field?
2. Chọn dòng 0 ở bảng đã lọc, có thể xóa phần tử 0 của danh sách gốc không?
3. Khi dùng BindingList làm DataSource, nên gọi Items.Add hay thêm vào BindingList?
4. Vì sao nút Hủy không phản hồi khi handler dùng Thread.Sleep?

<details><summary>Đáp án</summary>

1. Text là property.
2. Không có bảo đảm hai vị trí tương ứng. Lấy khóa từ DataBoundItem.
3. Thêm vào BindingList để nguồn phát thông báo.
4. Luồng xử lý sự kiện đang bị chặn, chưa thể nhận lệnh Hủy.

</details>
