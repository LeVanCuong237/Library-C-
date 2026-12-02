# Học C# hướng đối tượng qua game Robot về đích

[Trang đầu](../README.md) · [Bài 101–110](practice/11.md) · [Bài 111–120](practice/12.md) · [Logic trong Core](../Core/RoverGame.cs) · [Giao diện WinForms](../Demo/RoverLab.cs)

**Mục tiêu** là tự trả lời được câu hỏi “Từ lúc tôi bấm Nhảy đến khi robot đổi ô, đoạn mã nào chạy, ai giữ dữ liệu và ai vẽ kết quả?”. Sáu bài học dùng chung một dự án. Bạn có thể làm cả 20 bài thực hành trong Terminal mà không mở WinForms.

| Bài học | Kiến thức | Thực hành |
|---|---|---|
| 1 | Class, object, constructor, record, property | 101–104 |
| 2 | Đóng gói, field private, lịch sử bằng List | 105, 109–111 |
| 3 | Interface, abstract class, kế thừa, đa hình | 106–108 |
| 4 | Event, đăng ký và gỡ handler, cập nhật giao diện | 112–113 |
| 5 | JSON, kiểm tra dữ liệu, khôi phục lịch sử | 114–117 |
| 6 | Tìm đường ngắn nhất và đếm mọi cách thắng | 118–120 |

## Chơi trước khi đọc mã

Trên Windows có .NET 10 SDK, mở Terminal tại thư mục có Library.slnx. Chạy `dotnet run --project Demo` rồi chọn **9 Robot OOP**. Mở **5 Tra cứu API** để tìm RoverGame, RoverState, IMove, ForwardMove, StepMove và JumpMove.

Robot xuất phát tại ô 0 với 9 năng lượng. Mục tiêu là đáp xuống đúng ô 12. S đi 1 ô, tốn 1 năng lượng. J đi 3 ô, tốn 2 năng lượng. Ô 2, 7 và 11 bị chặn. Có thể nhảy qua ô cấm. Không được đáp xuống đó, đi quá đích hoặc dùng quá số năng lượng còn lại. Mã lệnh phân biệt hoa thường.

| Thao tác | Ô | Năng lượng | Điều cần quan sát |
|---|---:|---:|---|
| Ván mới | 0 | 9 | S và J đều bật |
| Bước S | 1 | 8 | S bị khóa vì ô 2 bị chặn |
| Nhảy J | 4 | 6 | J bị khóa vì ô 7 bị chặn |
| Hoàn tác | 1 | 8 | Khôi phục cả ô lẫn năng lượng |
| Nạp `"JJJS"` | 10 | 2 | Còn năng lượng nhưng bế tắc |
| Hoàn tác, rồi Nhảy J | 12 | 1 | Ván kết thúc. Có thể hoàn tác để thử lại |

Để tự chấm, chạy `dotnet run --project Practice -- new 101`, sửa hàm trong `Practice/Work/B101.cs`, lưu rồi chạy `dotnet run --project Practice -- check 101`. Dùng `sample 101` để thử đáp án. Bài làm và game dùng chung các kiểu trong LibraryCore. Game gọi code trong Core, không tự thay luật theo bài làm.

## 1 · Một ván chơi và một thời điểm

```csharp
var game = new RoverGame();
RoverState before = game.Current;
game.TryMove('J');
RoverState after = game.Current;
Console.WriteLine($"{before.Position} → {after.Position}");
```

| Dòng | Cách đọc |
|---|---|
| `new RoverGame()` | Tạo một đối tượng của lớp RoverGame. Mỗi ván có lịch sử riêng |
| `before = game.Current` | Lấy trạng thái hiện tại, vị trí 0 và năng lượng 9 |
| `TryMove('J')` | Yêu cầu nhảy. Hàm trả bool báo thành công |
| `after = game.Current` | Đọc lại property sau khi lịch sử đổi |
| `Console.WriteLine` | In 0 → 3. Trạng thái cũ vẫn biểu diễn ô 0 |

Vì sao giá trị cũ được giữ? Đọc khai báo sau trong Core.

```csharp
public sealed record RoverState(int Position, int Energy)
{
    public bool Finished => Position == RoverGame.Goal;
}
```

- Đây là một **record class**. Constructor nhận hai số nguyên. C# tạo hai property có thể đặt khi khởi tạo.
- `Finished` là property tính khi đọc. Không cần lưu một cờ thắng riêng.
- `with { Energy = 8 }` tạo một record mới. Hai record có cùng vị trí và năng lượng so sánh bằng nhau theo giá trị.
- `sealed` ngăn lớp khác kế thừa RoverState. Với hai số nguyên trong ví dụ, có thể giữ các trạng thái cũ mà không lo chúng bị sửa tại chỗ.

**Thử dự đoán.** Nếu viết `var another = game;` rồi gọi `another.Reset()`, ván gốc có đổi không?

<details><summary>Đáp án</summary>

Có. Hai biến cùng trỏ tới một RoverGame. Dùng hai lần new nếu muốn hai lịch sử độc lập. Việc so sánh theo giá trị của RoverState không làm RoverGame tự sao chép.

</details>

## 2 · Giữ dữ liệu luôn nhất quán

Điều cần bảo đảm là mỗi mục lịch sử tương ứng với đúng một lệnh đã được chấp nhận.

```csharp
private readonly List<(char Code, RoverState After)> _history = new();
public int Count => _history.Count;
public RoverState Current => Count == 0 ? Start : _history[^1].After;
```

| Thành phần | Tác dụng |
|---|---|
| `private` | Chỉ mã trong RoverGame truy cập trực tiếp danh sách |
| `readonly` | Giữ nguyên tham chiếu danh sách sau khởi tạo. Add, RemoveAt và Clear vẫn dùng được |
| `(char Code, RoverState After)` | Tuple chứa lệnh và trạng thái sau lệnh |
| `Count` | Số lượt hợp lệ còn trong lịch sử |
| `[^1]` | Mục cuối. Kiểm tra Count trước khi truy cập |

```csharp
public bool TryMove(char code)
{
    RoverState? next = Next(Current, code);
    if (next == null) return false;
    _history.Add((code, next));
    Changed?.Invoke(this, EventArgs.Empty);
    return true;
}
```

1. `Next` tính ứng viên và kiểm tra luật. Dấu ? cho biết có thể không có trạng thái hợp lệ.
2. Khi bị từ chối, thoát trước khi thay đổi lịch sử.
3. Thêm đúng một cặp vào danh sách. Current lập tức đọc được giá trị mới.
4. Báo cho các bên đang nghe rồi trả true.

**Đóng gói** ở đây bảo vệ quy tắc của ván. Người viết giao diện không thể tự trừ năng lượng mà quên cập nhật vị trí. Undo chỉ cần xóa cặp cuối. Không cần viết phép tính ngược cho từng loại di chuyển.

## 3 · Dùng chung hành vi qua interface

```csharp
IMove move = new JumpMove();
var state = new RoverState(4, 6);
var preview = move.Preview(state);
```

Kết quả dự kiến là ô 7, còn 4 năng lượng. Đây là ô cấm. **Preview vẫn tính được kết quả**, còn TryMove sẽ từ chối. Vì vậy không dùng Preview làm bằng chứng một nước đi hợp lệ.

| Kiểu | Trách nhiệm | Khái niệm |
|---|---|---|
| IMove | Yêu cầu Code và Preview | Interface mô tả khả năng chung |
| ForwardMove | Viết Preview một lần, để mở Distance, Cost và Code | Lớp trừu tượng chia sẻ cách tính |
| StepMove, JumpMove | Cung cấp các giá trị cụ thể bằng override | Kế thừa và đa hình |
| RoverGame | Giữ tập lệnh, kiểm tra kết quả, lưu lịch sử | Dùng đối tượng khác để thực hiện công việc |

```csharp
public sealed class JumpMove : ForwardMove
{
    public override char Code => 'J';
    public override int Distance => 3;
    public override int Cost => 2;
}
```

Khi Preview đọc Distance và Cost, nó nhận 3 và 2 từ JumpMove. Đổi đối tượng thành StepMove, cùng lời gọi Preview dùng 1 và 1. **Đa hình** cho phép vòng lặp tìm đường duyệt IMove mà không phải rẽ nhánh theo tên lớp.

**Bài thiết kế trên giấy.** Viết lớp lướt D đi 2 ô, tốn 2 năng lượng. Muốn game nhận lệnh phải sửa chỗ nào?

<details><summary>Lời giải</summary>

```csharp
public sealed class DashMove : ForwardMove
{
    public override char Code => 'D';
    public override int Distance => 2;
    public override int Cost => 2;
}
```

Thêm `new DashMove()` vào Moves, thêm nút tương ứng và cập nhật Render. Duyệt tìm đường sẽ thấy lệnh mới. Bộ đếm đường ở bài 120 hiện duyệt riêng S và J, nên muốn đếm cả D phải đổi tập lệnh và kỳ vọng kiểm tra. Hãy thử trên nhánh riêng để giữ nguyên đề gốc.

</details>

## 4 · Nút bấm và sự kiện

Trong [RoverLab](../Demo/RoverLab.cs), tìm ba dòng sau.

```csharp
game.Changed += (_, _) => Render();
jump.Click += (_, _) => game.TryMove('J');
Render();
```

Dòng đầu đăng ký nhận thông báo thay đổi. Dòng hai gửi yêu cầu tới game khi người dùng bấm nút. Dòng cuối cập nhật giao diện lần đầu vì lúc tạo ván chưa có sự kiện nào được phát.

**Theo dõi bằng breakpoint.** Đặt điểm dừng tại TryMove, dòng Add và Render. Bấm Nhảy từ ô 0. Trước Add, Current.Position bằng 0. Trong Render, nó bằng 3. Render cập nhật nhãn của 13 ô, đọc CanMove để khóa nút và hiển thị năng lượng. Render không gọi TryMove nên không tạo vòng lặp sự kiện.

Với nguồn sự kiện tồn tại lâu hơn cửa sổ, dùng handler có tên và gỡ bằng `-=` khi không còn nghe. Bài 113 cho thấy tác dụng của việc gỡ trước Reset. Trong game này, ván và các control có cùng thời gian sử dụng.

## 5 · Nạp JSON mà không làm hỏng ván cũ

Ô nhập chứa một **chuỗi JSON**. Gõ `"SJ"` gồm cả hai dấu nháy. Nếu viết cùng dữ liệu trong một chuỗi C# thông thường, dùng `"\"SJ\""`. Nút **Chép ván vào ô** giữ bản chụp trong TextBox. Đóng ứng dụng sẽ mất bản chụp. Muốn thực hành lưu ra tệp, xem [Xưởng pixel](Projects.md).

| Dữ liệu nạp | Kết quả |
|---|---|
| `"SJ"` | Chơi lại S rồi J, đến ô 4 |
| `""` | Ván ban đầu |
| `"SS"` | Đúng cú pháp nhưng lệnh thứ hai đáp vào ô 2. Giữ ván cũ |
| `["S","J"]`, `null`, `{` | Sai kiểu, thiếu dữ liệu hoặc sai cú pháp. Giữ ván cũ |

**Đọc TryLoadJson từng bước.** Chặn chuỗi đầu vào quá 1024 ký tự. Deserialize thành string. Loại null và hành trình dài hơn 12 lượt. Tạo một ván tạm rồi phát lại mọi lệnh. Khi tất cả hợp lệ và hành trình khác bản hiện tại, thay lịch sử và phát Changed đúng một lần. Nhờ vậy, nạp một ván vẫn cho phép hoàn tác từng bước. Nạp lại cùng hành trình trả true và không phát sự kiện.

## 6 · Tìm một đường và đếm mọi đường

Hai câu hỏi gần giống nhau nhưng cần cách duyệt khác nhau.

| Câu hỏi | Cách làm | Kết quả từ đầu |
|---|---|---|
| Còn ít nhất bao nhiêu lượt? | BFS với Queue, ghi nhận trạng thái đã thăm | 4 lượt, JJJJ |
| Có bao nhiêu hành trình thắng? | Quay lui, thử từng lệnh rồi Undo | 5 hành trình |

**Đọc ShortestRoute.** Mỗi mục hàng đợi gồm một trạng thái và chuỗi lệnh bổ sung. Bắt đầu với Current và chuỗi rỗng. Lấy mục đầu, thử S rồi J. Nếu Next hợp lệ và chưa gặp, thêm vào cuối hàng đợi. Vì mỗi cạnh là một lượt, trạng thái đích lấy ra đầu tiên có số lượt nhỏ nhất. Mục tiêu ở đây là số lượt. Chi phí năng lượng chỉ quyết định nước đi có hợp lệ hay không.

**Vì sao lưu cả năng lượng?** Đi J rồi J tới ô 6 còn 5. Đi S, J, S, S cũng tới ô 6 nhưng còn 4. Hai trạng thái có thể cho phép các nước đi tiếp theo khác nhau. HashSet dùng cả hai property làm khóa. Khi đã thắng, kết quả là chuỗi rỗng. Khi không thể thắng, kết quả là null.

**Bài 120** cần đếm các đường khác nhau kể cả khi chúng tới cùng một trạng thái. Sau mỗi lời gọi đệ quy phải Undo để nhánh tiếp theo bắt đầu đúng chỗ. Dừng tại đích và trả 1. Tại ngõ cụt, tổng vẫn bằng 0.

**Độ phức tạp.** Với V trạng thái, E nước đi hợp lệ, BFS duyệt O(V + E) nếu mỗi thao tác trên khóa có chi phí trung bình hằng số. Bản mẫu còn sao chép chuỗi khi nối, tốn thêm tối đa O(V × L) thời gian và bộ nhớ cho đường dài tối đa L. Với bản đồ lớn, lưu trạng thái cha để dựng đường sau cùng. Quay lui có thể thử O(2^L) nhánh, dùng O(L) ngăn xếp và lịch sử.

## Tự kiểm tra

1. Đổi _history từ private sang public có thể làm sai quy tắc nào?
2. Vì sao IMove không yêu cầu Distance?
3. Nếu phát Changed trước Add, giao diện sẽ đọc ô cũ hay mới?
4. Nếu chỉ lưu vị trí và năng lượng, có thể biết lệnh cuối để hoàn tác không?
5. Tại sao không dùng một tập seen toàn cục để bỏ mọi đường trùng trạng thái ở bài 120?

<details><summary>Đáp án</summary>

1. Mã bên ngoài có thể thêm một trạng thái chưa từng vượt qua kiểm tra luật.
2. Game chỉ cần mã và kết quả Preview. Distance là cách tính riêng của ForwardMove.
3. Ô cũ, vì lịch sử chưa đổi.
4. Không luôn xác định được. Chẳng hạn SJ và JS đều kết thúc ở ô 4, còn 6 năng lượng.
5. Hai đường khác nhau cùng đến một trạng thái vẫn đóng góp hai lần. Có thể lưu số cách từ mỗi trạng thái rồi cộng lại cho từng đường đến đó.

</details>
