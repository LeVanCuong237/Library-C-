# 160 bài luyện C# từ cơ bản đến nâng cao

[Trang đầu](../README.md) · [4 dự án thực hành](Projects.md) · [Cơ chế chấm bài](../Practice/Program.cs)

Mỗi bài có chữ ký hàm, ví dụ đầu vào và kết quả, lời giải C# có thể mở riêng cùng giải thích ý chính. **492 ca mẫu và 1422 ca đối chứng** dùng chung cho bài làm và đáp án. Các bài trong bộ này độc lập. Bạn có thể bắt đầu thẳng từ [List](practice/04.md) hoặc [đọc ghi tệp](practice/07.md).

## Chọn chủ đề

| Mã bài | Chủ đề |
|---|---|
| 001–010 | [Biến, phép tính và rẽ nhánh](practice/01.md) |
| 011–020 | [Vòng lặp và hàm](practice/02.md) |
| 021–030 | [Mảng, chuỗi và ma trận](practice/03.md) |
| 031–040 | [List và thành viên cơ bản](practice/04.md) |
| 041–050 | [List, đối tượng và LINQ](practice/05.md) |
| 051–060 | [Tập hợp và thuật toán](practice/06.md) |
| 061–070 | [Thư mục và tệp văn bản UTF-8](practice/07.md) |
| 071–080 | [Stream, JSON, TSV và tệp nhị phân](practice/08.md) |
| 081–090 | [Thuật toán nâng cao](practice/09.md) |
| 091–100 | [Logic game và đồ họa](practice/10.md) |
| 101–110 | [Đối tượng, đóng gói và đa hình](practice/11.md) |
| 111–120 | [Sự kiện, JSON và tìm đường](practice/12.md) |
| 121–130 | [Dãy số, cửa sổ trượt và lập lịch](practice/13.md) |
| 131–140 | [Quy hoạch động và đồ thị](practice/14.md) |
| 141–150 | [Unicode và thuật toán chuỗi](practice/15.md) |
| 151–160 | [Truy vấn trên mảng và cập nhật dữ liệu](practice/16.md) |

Để học logic nâng cao, đọc [Lộ trình, cách chứng minh và gỡ lỗi](Advanced.md) cùng bài 121–140. Bộ chấm sinh thêm 121 ca cho mỗi bài 121, 122, 123, 130 và 131. Với bài 141–160, học [chuỗi và KMP](Strings.md) hoặc [truy vấn động](Queries.md). Có thêm 217 ca đối chứng cho bài 144 và 120 ca cho từng bài 154, 157, 158, 159, 160. Tổng cộng 1914 ca khi chạy sample all.

Để học hướng đối tượng, đọc [Robot về đích](Robot.md) song song với bài 101–120.

Nếu mới học, hãy thử **001 → 004 → 011 → 021 → 031 → 033 → 046 → 063 → 075 → 091**. Sau mỗi bài, tự thêm một ví dụ ngoài đề. Với bài nâng cao, viết cách duyệt đơn giản trước rồi tìm chỗ có thể giảm số lần duyệt hoặc lượng bộ nhớ.

## Tự làm một bài trong VS Code

Cần .NET 10 SDK. Mở thư mục chứa Library.slnx, chọn **Terminal → New Terminal**. Phần luyện tập Console chạy độc lập với Windows Forms.

1. Đọc [bài 031](practice/04.md#bài-031). Dự đoán Count của một danh sách vừa dành sẵn 8 chỗ.
2. Chạy `dotnet run --project Practice -- new 031`.
3. Mở `Practice/Work/B031.cs`. Giữ nguyên tên hàm, tham số, kiểu trả về và lớp Student. Thay dòng `throw new NotImplementedException();` bằng bài làm, rồi lưu tệp.
4. Chạy `dotnet run --project Practice -- check 031`. Khi sai, xem số thứ tự ca trong đề. Ví dụ nếu trả [8,8], kết quả mong đợi của ca 1 là [0,8].
5. Khi hoàn thành, mở **Xem lời giải và cách suy luận** dưới đề. So sánh cách xử lý khi n bằng 0.

| Lệnh sau `dotnet run --project Practice --` | Tác dụng |
|---|---|
| `list` | In 160 đề và mã bài |
| `new 063` | Tạo khung bài làm mới, từ chối ghi đè |
| `check 063` | Chấm đúng hàm bạn viết. Thiếu bài làm sẽ báo lỗi |
| `sample 063` | Kiểm tra hàm mẫu của bài 063 |
| `sample all` | Kiểm tra cả 160 lời giải mẫu |
| `game` | Chơi cờ 3×3 |

**Lưu ý khi làm bài**

- `Work` được bỏ qua trong Git. Bài làm nằm trên máy bạn, hãy sao lưu nếu cần. Dù chạy một bài, trình biên dịch vẫn kiểm tra mọi tệp .cs của dự án. Sửa lỗi cú pháp ở bài khác hoặc chuyển tệp đang viết dở ra ngoài thư mục Practice.
- Chương trình gọi hàm với tham số có sẵn. Trả kết quả bằng return. Không đọc từ Console trong hàm bài tập. `[1,2]` là cú pháp tạo tập hợp khi kiểu đích đã biết. `[]` là tập hợp rỗng, `null` là không có giá trị.
- Giữ nguyên nội dung đầu vào. Bộ chấm so sánh kết quả theo giá trị và thứ tự, kiểm tra nội dung đầu vào sau khi gọi và kiểm tra tệp đích ở các bài ghi. Các ca công khai không chứng minh mọi trường hợp hay độ phức tạp đều đúng.
- Chương trình dừng tại ca lỗi đầu tiên trong mỗi bài. Muốn thêm ca, mở tệp Cases tương ứng và thêm một lời gọi Check. Thành công trả mã thoát 0, lỗi bài làm trả 1, sai lệnh trả 2.
- Chỉ chạy mã bạn tin cậy. Bài làm chạy trực tiếp trên máy. Thư mục tạm dành cho dữ liệu kiểm tra không giới hạn quyền truy cập của mã.

## Đọc kỹ List và property

`List<Item>` là danh sách. `Item` là kiểu của từng phần tử. `items.Count` thuộc danh sách, còn `items[0].Quantity` thuộc món hàng đầu tiên.

```csharp
public sealed record Item(string Name, int Price, int Quantity)
{
    public long Value => (long)Price * Quantity;
}
```

Kiểu trên đã có trong Practice. Thử các dòng sau bên trong một hàm.

```csharp
var items = new List<Item>(4);          // Count = 0, Capacity = 4.
items.Add(new Item("LED", 3, 10));       // Count = 1, món đầu có Value = 30.
Item old = items[0];                     // Đọc phần tử đầu qua indexer.
items[0] = old with { Quantity = 12 };   // Tạo bản ghi mới rồi thay phần tử.
Console.WriteLine(items[0].Value);       // 36. old.Value vẫn là 30.
items.Clear();                           // Count = 0, Capacity vẫn là 4.
```

| Thành viên | Loại | Cách dùng và bẫy | Bài |
|---|---|---|---|
| Count | Property chỉ đọc | Số phần tử đang có | 031–032 |
| Capacity | Property đọc/ghi | Sức chứa trước khi cần tăng vùng lưu, không đặt thấp hơn Count | 031, 040 |
| this[int index] | Indexer đọc/ghi | Truy cập bằng `list[i]`, i nhỏ hơn Count | 032, 035 |
| Add, AddRange, Insert | Phương thức | Chèn cuối hoặc chèn tại vị trí. Insert chấp nhận i = Count | 033–034 |
| Remove, RemoveAt, RemoveAll, Clear | Phương thức | Xóa theo giá trị, vị trí, điều kiện hoặc toàn bộ | 036–040 |
| GetRange, FindIndex, Sort, BinarySearch | Phương thức | Tìm nhị phân cần thứ tự khớp bộ so sánh | 041–044 |
| Where, Select, GroupBy | Phương thức mở rộng LINQ | Lọc, chiếu, gom nhóm. ToList hoặc ToArray tạo kết quả ngay | 047–050 |
| Name, Price, Quantity, Value | Property của Item | Ba giá trị đầu được khởi tạo cùng record. Value tự tính khi đọc | 046–050 |

**Vì sao tạo bản sao?** `var copy = items;` vẫn trỏ đến cùng danh sách. `new List<Item>(items)` tạo danh sách mới, nhưng các phần tử kiểu tham chiếu vẫn được chia sẻ. Với Item trong bài, dùng with để thay riêng một bản ghi. Đọc bằng chỉ số O(1), chèn đầu O(n), thêm cuối O(1) trung bình dồn.

## Đọc và ghi tệp có kiểm soát

Trong 061–080, mỗi ca tạo thư mục riêng, chuẩn bị tệp mẫu, gọi hàm rồi dọn thư mục. Muốn xem tệp trước khi dọn, đặt breakpoint sau lệnh ghi và xem giá trị dir. Không đổi dir thành đường dẫn chứa dữ liệu thật.

```csharp
string path = Path.Combine(dir, "out.txt");  // Ghép đường dẫn theo hệ điều hành.
File.WriteAllText(path, "Hà Nội", Encoding.UTF8); // Tạo mới hoặc thay nội dung cũ.
string value = File.ReadAllText(path, Encoding.UTF8); // Lấy toàn bộ chuỗi.
return value;
```

| Nhu cầu | Lựa chọn | Bài |
|---|---|---|
| Đọc tệp nhỏ, ghi đè hoặc nối | ReadAllText, WriteAllLines, AppendAllText | 062–065 |
| Xử lý nhiều dòng lần lượt | File.ReadLines, StreamReader, StreamWriter, using | 066–068, 071–073 |
| Kiểm tra thư mục và sao lưu | Directory.EnumerateFiles, File.Copy | 069–070 |
| Dữ liệu nhiều cột hoặc đối tượng | TSV đơn giản, JsonSerializer, JSON theo dòng | 074–077 |
| Số nhị phân | BinaryWriter, BinaryReader, kiểm tra độ dài tệp | 078–079 |
| Giữ bản cũ khi dữ liệu đầu vào sai | Ghi tệp trung gian, đóng, thay đích, dọn trong finally | 080 |

**Phân biệt ba lỗi**. Thiếu tệp có thể gây FileNotFoundException. Tệp có mặt nhưng JSON hỏng có thể gây JsonException. JSON đúng cú pháp vẫn có thể chứa giá trị sai, chẳng hạn số lượng âm. Kiểm tra dữ liệu trước khi cập nhật trạng thái. Khi ghi dữ liệu quan trọng, giữ thêm bản sao lưu.
