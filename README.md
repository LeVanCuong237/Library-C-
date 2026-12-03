# C# · Thiết kế giao diện và viết logic với Windows Forms

Thư viện học bằng tiếng Việt trên **.NET 10**. Bắt đầu với một nút bấm, sau đó tự xây màn hình có nhập liệu, tìm kiếm, sửa, xóa và kiểm tra dữ liệu. Có thể đọc toàn bộ bài học ngay trên GitHub bằng điện thoại.

## Chọn cách học

| Bạn muốn làm gì? | Mở phần này |
|---|---|
| Luyện logic nâng cao và học cách chứng minh | [Lý thuyết](docs/Advanced.md) · [121–130](docs/practice/13.md) · [131–140](docs/practice/14.md) |
| Luyện chuỗi và truy vấn có cập nhật | [Unicode và KMP · 141–150](docs/Strings.md) · [Fenwick và cây đoạn · 151–160](docs/Queries.md) |
| Luyện 160 bài, tự viết hàm và chấm theo mã | [Bộ bài tập](docs/Practice.md) · [List](docs/practice/04.md) · [Đọc ghi tệp](docs/practice/07.md) |
| Làm game và vẽ tranh | [4 dự án nhỏ](docs/Projects.md) |
| Học hướng đối tượng qua game | [6 bài học OOP và game Robot về đích](docs/Robot.md) |
| Học từ đầu, đọc từng dòng và làm bài tập có lời giải | [Giao diện và logic](docs/Lessons.md) |
| Tìm một control, thuộc tính, phương thức hoặc sự kiện | [Sổ tay 50 đối tượng](docs/Controls.md) |
| Tìm đúng ví dụ đầu tiên | [Button](docs/Controls.md#button) · [Label](docs/Controls.md#label) · [ListBox](docs/Controls.md#listbox) · [ListView](docs/Controls.md#listview) · [DataGridView](docs/Controls.md#datagridview) |
| Tìm hiểu List, BindingList và các tập hợp | [Bài 2 trong hướng dẫn](docs/Lessons.md) |
| Vẽ hình, đổi màu, kéo thả và lưu ảnh | [Đồ họa 2D với GDI+](docs/Graphics.md) |
| Dùng lại logic kho ở ứng dụng khác | [Inventory và Part](Core/Inventory.cs) · [19 tình huống kiểm tra](Tests/Program.cs) |

## Chạy ứng dụng trên Windows

1. Cài [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). Bản Runtime riêng không đủ để biên dịch.
2. Trên GitHub, chọn **Code → Download ZIP** rồi giải nén. Nếu đã clone bằng GitHub Desktop, chọn **Fetch origin → Pull origin** khi có cập nhật.
3. Trong VS Code, chọn **File → Open Folder** và mở thư mục có `Library.slnx`. Chọn **Terminal → New Terminal**. PowerShell cũng chạy được.
4. Chạy lần lượt các lệnh sau. Lệnh đầu cần liệt kê một SDK 10.0.x.

```powershell
dotnet --list-sdks
dotnet build Library.slnx
dotnet run --project Tests
dotnet run --project Demo
```

Kết quả mong đợi là `PASS • 19/19` và cửa sổ có chín tab. Nếu dùng Visual Studio có hỗ trợ .NET 10 và workload **.NET desktop development**, mở `Library.slnx`, chọn **Demo → Set as Startup Project**, nhấn F5.

## Hành trình trong ứng dụng

| Tab | Thử ngay | Mã tương ứng |
|---|---|---|
| 1 · Bộ đếm | Tăng hai lần, đặt lại. Quan sát nút bị khóa | [Counter](Demo/Lessons.cs) |
| 2 · Danh sách | Thêm An, thử thêm an, chọn rồi xóa | [Names](Demo/Lessons.cs) |
| 3 · Kho linh kiện | Thêm hai mã, lọc một mã, sửa số lượng, hủy xóa | [Stock](Demo/Lessons.cs) |
| 4 · Chờ và hủy | Chạy, hủy giữa chừng, chạy lại | [Work](Demo/Lessons.cs) |
| 5 · Tra cứu API | Chọn Button, tìm Click, bật/tắt kế thừa | [Explorer](Demo/Explorer.cs) |
| 6 · Ví dụ | Chọn một trong 50 đối tượng, mở cửa sổ riêng | [Gallery](Demo/Gallery.cs) |
| 7 · Đồ họa 2D | Kéo ngôi sao, đổi kiểu tô, lưu PNG | [Vùng vẽ](Demo/DrawingPaper.cs) · [Thanh công cụ](Demo/DrawingLab.cs) |
| 8 · Dự án | Bắt vòng tròn và Xưởng pixel | [Hướng dẫn 4 dự án](docs/Projects.md) |
| 9 · Robot OOP | Bước, nhảy, hoàn tác, nạp JSON và tìm đường | [Robot về đích](docs/Robot.md) |

**Để theo dõi logic**, đặt breakpoint ở `_count++` hoặc `Inventory.Add`, chạy bằng trình gỡ lỗi, bấm nút, quan sát giá trị biến trước và sau mỗi bước bằng F10. Để thử bài tập, sửa mã, đóng ứng dụng và chạy lại.

## Phạm vi và cấu trúc

- **Practice** có 160 bài, 492 ca mẫu, 1422 ca đối chứng và game cờ 3×3. Chạy `dotnet run --project Practice -- new 031` để tạo bài làm. Xem [hướng dẫn chấm bài](docs/Practice.md).
- **Demo** là ứng dụng WinForms cho Windows. Giao diện được tạo bằng mã. Hướng dẫn cũng có ví dụ làm bằng Designer.
- **Core** là thư viện lớp C# độc lập với giao diện. Kho mẫu chỉ giữ dữ liệu trong bộ nhớ và mất khi thoát.
- **Tests** là chương trình Console chạy 19 kiểm tra (13 về kho và 6 về tọa độ), không cần framework kiểm thử riêng. Có thể chạy Core và Tests với SDK .NET 10 trên Linux hoặc macOS.
- **docs** giải thích những thành viên thường dùng của 50 kiểu WinForms và các kiểu đồ họa 2D. Tab 5 liệt kê thêm thành viên public trên runtime, gồm cả thành viên kế thừa và nhiều kiểu ngoài sổ tay. Phạm vi giao diện là WinForms. WPF, MAUI và Blazor có API riêng.

## Khi gặp lỗi

| Hiện tượng | Kiểm tra |
|---|---|
| Không nhận lệnh dotnet | Cài SDK, đóng và mở lại terminal, chạy `dotnet --list-sdks` |
| NETSDK1045 | Kiểm tra có SDK 10.0.x và thư mục cha có global.json ghim SDK cũ không |
| Không tìm thấy Demo hoặc Library.slnx | Kiểm tra thư mục hiện tại bằng `dir`. ZIP thường có thêm một thư mục bên trong |
| Đọc trên điện thoại | Mở các tài liệu trong docs. Chạy Demo trên máy Windows |
| Không thấy nút mới thêm | Kiểm tra Controls.Add và vùng cha. Nếu nút bị khóa, tìm dòng gán Enabled |
| Một lần bấm chạy hai lần | Kiểm tra Click đã được gắn ở cả Designer và constructor chưa |
| ListBox không đổi khi thêm | Kiểm tra nguồn có thông báo ListChanged và bạn đang sửa đúng nguồn |
| Cửa sổ ví dụ trông trống | Xem tiêu đề, menu chuột phải hoặc khay hệ thống. Một số component không có vùng hiển thị riêng |

[Kiểm tra build trên GitHub Actions](https://github.com/LeVanCuong237/Library-C-/actions) · [Microsoft Learn về các control](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls/controls-to-use-on-windows-forms)
