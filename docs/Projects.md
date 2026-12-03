# Bốn dự án nhỏ từ các bài luyện C#

[140 bài tập](Practice.md) · [Đề 091–100](practice/10.md) · [Logic dùng chung](../Core/GameRules.cs) · [Đồ họa 2D](Graphics.md)

Với ba dự án đầu, giải từng hàm trong Practice. Sau đó chạy dự án và đối chiếu với GameRules. Dự án gọi **lời giải mẫu** trong Core. Muốn thử thuật toán của mình trong ứng dụng, sao chép thân hàm đã kiểm tra vào hàm tương ứng của GameRules, giữ nguyên tên và tham số, rồi chạy lại `sample all`.

Dự án thứ tư [Robot về đích](Robot.md) dùng lớp RoverGame và các bài 101–120.

## 1 · Cờ 3×3 cho hai người

**Cơ bản** · [Mã Console](../Practice/ThreeInARow.cs) · Chạy `dotnet run --project Practice -- game`. Hai người dùng chung bàn phím. Gõ q để thoát.

| Bước tự xây | Hàm | Kiểm tra ngay |
|---|---|---|
| Lưu bàn cờ bằng chuỗi 9 dấu chấm. In ba hàng bằng vòng lặp lồng | Play | Nhìn thấy 1–9 theo thứ tự |
| Đọc số ô. Kiểm tra biên và ô trống | Place · 092 | Nhập 0, chữ, hoặc ô đã có quân, người chơi vẫn giữ lượt |
| Đổi người khi bàn cờ thật sự thay đổi | NextPlayer · 091 | Sau X là O |
| So ba hàng, ba cột, hai đường chéo, sau đó kiểm tra bàn đầy | Outcome · 093 | Đi 1, 4, 2, 5, 3. X thắng ở hàng đầu |

Thử ván hòa bằng 1, 2, 3, 5, 4, 6, 8, 7, 9. Để mở rộng, lưu các bàn cờ vào Stack trước nước đi hợp lệ. Khi người chơi gõ u, lấy bàn trước bằng TryPop rồi đổi lại lượt.

## 2 · Bắt vòng tròn trong 20 giây

**Vận dụng** · [Mã WinForms](../Demo/MiniProjects.cs) · Trên Windows chạy `dotnet run --project Demo`, mở **8 Dự án → Chơi Bắt vòng tròn**.

1. Nút Bắt đầu đặt điểm về 0 và khởi động Stopwatch. Timer yêu cầu cập nhật nhãn mỗi 50 ms.
2. Paint đọc tâm và bán kính để vẽ. MouseDown lấy vị trí chuột trái. **HitsCircle · 095** kiểm tra cả phần trong và đường biên.
3. **NextScore · 096** cộng 2 khi trúng, trừ 1 khi trượt và chặn điểm tại 0. Trúng thì chọn tâm mới rồi gọi Invalidate.
4. **SecondsLeft · 097** lấy thời gian thực đã trôi qua. Kiểm tra cả khi bấm chuột để không tính điểm muộn nếu Tick bị trễ.

**Tự kiểm tra**. Bấm trượt khi mới bắt đầu, điểm vẫn là 0. Trúng rồi trượt, điểm còn 1. Sau 20 giây, bấm chuột không đổi điểm. Chơi lại giữ kỷ lục trong cửa sổ hiện tại. Đóng cửa sổ sẽ mất kỷ lục.

**Thử nâng cấp**. Chọn ba độ khó với bán kính 40, 28 và 16. Dùng cùng bán kính trong Paint, Relocate và HitsCircle để vùng trúng khớp với hình.

## 3 · Xưởng pixel 16 × 16

**Nâng cao** · [Mã trình vẽ](../Demo/PixelEditor.cs) · Mở **8 Dự án → Mở Xưởng pixel** trong Demo.

| Bước | Thành viên | Vì sao |
|---|---|---|
| Vẽ lưới | LayoutGrid, Draw | Cùng gốc và kích thước ô cho cả vẽ và xử lý chuột |
| Bấm trái tô, bấm phải xóa một ô | CellIndex · 094 | Trừ gốc lưới trước khi tính hàng × 16 + cột |
| Tô cả vùng hoặc lật ngang | Flood · 100, Mirror · 099 | Chỉ tô ô nối qua cạnh. Mọi thao tác tạo mảng mới |
| Hoàn tác | List&lt;int[]&gt; _history | Giữ tối đa 40 trạng thái. Lấy phần tử cuối rồi RemoveAt |
| Lưu để sửa tiếp | SavePicture, OpenPicture, ValidPixels · 098 | JSON chứa đúng 256 số nguyên từ 0 đến 4 theo từng hàng. Tệp mở tối đa 64 KiB |
| Xuất ảnh để xem | Bitmap, Graphics, ImageFormat.Png | Mỗi ô thành 32 × 32 pixel, ảnh 512 × 512 không có lưới |

**Thử vẽ một biểu tượng**. Tạo đường viền vuông kín bằng màu xanh đậm. Chọn vàng, bật Tô loang rồi bấm vào trong. Nếu cả nền chuyển vàng, kiểm tra xem viền có khe hở không. Thử Hoàn tác, Lật ngang, rồi Lưu JSON. Đóng cửa sổ, mở lại tệp và so tranh. Dùng Xuất PNG để xem ảnh bên ngoài ứng dụng.

**Thử lỗi tệp**. Tạo tệp thử riêng chỉ chứa `[0,1]`. Mở tệp đó. Ứng dụng phải báo thiếu dữ liệu và giữ tranh hiện tại. Đổi một ô rồi đóng cửa sổ, chọn No để tiếp tục vẽ. Dấu * chỉ mất khi tranh khớp bản JSON đã lưu hoặc mở. Xuất PNG không thay thế thao tác lưu JSON.

**Điểm dễ sai**. Nếu sửa trực tiếp mảng cũ, lịch sử cũng đổi theo vì giữ cùng tham chiếu. Change giữ mảng cũ và nhận bản mới. Flood đánh dấu ô ngay khi thêm vào Queue, vì vậy mỗi ô chỉ được đưa vào một lần. Kiểm tra cột để ô cuối hàng không nối nhầm với ô đầu hàng kế.

**Thử nâng cấp**. Thêm Redo bằng Stack. Khi Undo, đẩy tranh hiện tại vào Stack. Khi vẽ mới, xóa Stack vì nhánh lịch sử cũ không còn phù hợp.

## 4 · Robot về đích

**Hướng đối tượng** · [Sáu bài học và hướng dẫn chơi](Robot.md) · [Logic](../Core/RoverGame.cs) · [Giao diện](../Demo/RoverLab.cs)

Mở **9 Robot OOP**. Thử đưa robot tới ô 12 với 9 năng lượng. Để theo dõi một lần bấm, đặt breakpoint tại TryMove rồi quan sát Changed gọi Render. So sánh nước đi hợp lệ với nước đi có thể dẫn tới chiến thắng. Nút Gợi ý tìm đường ít lượt nhất, còn bài 120 đếm tất cả hành trình thắng.
