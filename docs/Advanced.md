# Logic lập trình nâng cao · Từ đề bài đến chứng minh

[Mục lục 160 bài](Practice.md) · [Bài 121–130](practice/13.md) · [Bài 131–140](practice/14.md)

Bạn đã biết viết vòng lặp. Câu hỏi tiếp theo là **làm sao bỏ bớt những trường hợp phải duyệt mà vẫn chắc chắn tìm đúng đáp án?** Các bài 121–140 tập trung vào câu hỏi đó.

Học tiếp [Thuật toán chuỗi · 141–150](Strings.md) và [Truy vấn động · 151–160](Queries.md).

## Lộ trình theo kiến thức

| Học lại từ ví dụ cũ | Lý thuyết cần bổ sung | Luyện tiếp |
|---|---|---|
| [057–060](practice/06.md#bài-057), [083](practice/09.md#bài-083) | [Bất biến, tính đơn điệu, hai con trỏ, tổng tiền tố, stack và deque](Sequences.md) | 121–127, 130 |
| [084–086](practice/09.md#bài-084), [089–090](practice/09.md#bài-089) | [Tham lam, phản ví dụ, quy hoạch động, thứ tự cập nhật](Optimization.md) | 128–129, 131–135 |
| [087](practice/09.md#bài-087), [119–120](practice/12.md#bài-119) | [Đồ thị, topo, DSU, Dijkstra, BFS có trạng thái, quy hoạch động trên tập con](Graphs.md) | 136–140 |

**Lộ trình ngắn**. Làm 121 trước. So sánh 122 với 130, 128 với 135, 087 với 138. Cuối cùng thử 139 và 140 bằng cách tự định nghĩa trạng thái trước khi xem gợi ý.

## 1 · Viết rõ cam kết của hàm

Với bài 121, cần trả **số cặp vị trí** có tổng không quá giới hạn. Mảng có thể trùng và chưa sắp xếp. Kết quả phải giữ nguyên nội dung đầu vào.

- `[2,2,2]` với giới hạn 4 tạo ba cặp chỉ số (0,1), (0,2), (1,2). Dùng HashSet để bỏ trùng sẽ làm sai.
- Dãy rỗng hoặc chỉ có một số tạo 0 cặp. Không được ghép một phần tử với chính nó.
- Có thể sắp xếp bản sao vì phép hoán vị giữ nguyên số cặp. Nếu đề đòi **chỉ số gốc**, cần mang theo chỉ số khi sắp.

Mỗi lần làm bài, ghi ra bốn điều trước khi code. Dữ liệu nào được phép? Kết quả đếm cái gì? Khi không có đáp án trả gì? Hàm có được sửa tham số không?

## 2 · Tạo một lời giải dễ kiểm chứng

Bắt đầu với [bài 121](practice/13.md#bài-121). Chạy tại thư mục có Library.slnx, dùng .NET 10 SDK.

```powershell
dotnet run --project Practice -- new 121
```

Trong `Practice/Work/B121.cs`, giữ nguyên chữ ký hàm. Thay dòng throw bằng thân hàm sau.

```csharp
long count = 0;
for (int i = 0; i < a.Length; i++)
{
    for (int j = i + 1; j < a.Length; j++)
    {
        if ((long)a[i] + a[j] <= limit) count++;
    }
}
return count;
```

| Dòng | Vì sao cần |
|---|---|
| `long count = 0` | 100000 phần tử có thể tạo 4 999 950 000 cặp |
| Vòng i | Chọn chỉ số nhỏ hơn |
| `j = i + 1` | Bỏ cặp tự ghép và tránh đếm ngược lại |
| `(long)a[i] + a[j]` | Mở rộng kiểu **trước** khi cộng. Ép cả tổng sau phép cộng int có thể quá muộn |
| `count++` | Mỗi cặp hợp lệ đóng góp đúng một lần |

```powershell
dotnet run --project Practice -- check 121
```

Cách này đủ để kiểm tra đáp án nhỏ. Yêu cầu về thuật toán của bài còn đòi hai con trỏ. Đọc [bảng diễn tiến](Sequences.md), viết bản nhanh rồi chạy lại cùng lệnh. Khi muốn kiểm tra mã mẫu, dùng `sample 121`. Bài làm nằm trong Work, được Git bỏ qua.

## 3 · Chứng minh vòng lặp bằng bất biến

**Bất biến** là một mệnh đề đúng ở đầu mỗi lượt. Nó phải đủ mạnh để suy ra kết quả khi dừng. Lấy ví dụ tìm vị trí đầu tiên có giá trị ≥ x trong mảng tăng không giảm ở bài 057.

| Phần chứng minh | Mệnh đề |
|---|---|
| Khởi tạo | Với lo = 0, hi = n, mọi chỉ số trước lo đều có giá trị < x, mọi chỉ số từ hi trở đi đều có giá trị ≥ x. Hai phần đã biết đều rỗng |
| Duy trì | Nếu a[mid] < x thì mọi phần tử qua mid đều < x, đặt lo = mid + 1. Ngược lại mọi phần tử từ mid đều ≥ x, đặt hi = mid |
| Tiến tới kết thúc | Khi lo < hi, mid nằm từ lo tới hi − 1. Mỗi nhánh làm hi − lo nhỏ đi |
| Kết luận | Khi lo = hi, ranh giới đã xác định. Nếu bằng n thì không phần tử nào đạt |

**Thử sửa sai.** Đặt lo = mid trong nhánh đầu. Với mảng [2], x = 3, lo = mid = 0 và hi = 1 mãi mãi. Một thuật toán cần vừa đúng khi dừng, vừa có lý do chắc chắn sẽ dừng.

## 4 · Tính chi phí trước khi tối ưu

| Dạng | Cách đếm công việc |
|---|---|
| O(n²) | Duyệt mọi cặp, n(n−1)/2 lần so sánh |
| O(n log n) | Sắp xếp rồi duyệt tuyến tính, hoặc tìm nhị phân n lần |
| O(n) dù có vòng lồng | Trong cửa sổ trượt, đầu trái chỉ tiến. Cộng mọi lượt while vẫn tối đa n |
| O(n × C) | Ba lô phụ thuộc cả số món và giá trị sức chứa C. Tăng gấp đôi cả hai có thể làm số phép cập nhật tăng bốn lần |
| O(n² × 2ⁿ) | Liệt kê tập con, trạm cuối, trạm tiếp theo. Chỉ phù hợp khi n nhỏ |

**Bộ nhớ phụ** là vùng làm việc ngoài đầu vào và kết quả. Tính cả bản sao mảng, bảng băm và ngăn xếp đệ quy. Tra Dictionary thường O(1) trung bình. Duyệt toàn bộ n khóa vẫn O(n). Chú ý `OrderBy` cần lưu dữ liệu để sắp khi được duyệt.

## 5 · Kiểm chứng và gỡ lỗi

Bài 121, 122, 123, 130, 131 có **5 ca công khai và 121 ca sinh thêm mỗi bài**. [Mã đối chứng](../Practice/SmallCases.cs) duyệt toàn bộ dãy dài 0–4 trên ba giá trị. Bài 122 dùng 0, 1, 2. Bốn bài kia dùng −1, 0, 1. Lần lượt các bài 121, 122, 123 và 130 dùng ngưỡng 0, 2, 0 và 1 trong các ca sinh thêm.

Tổng số dãy mỗi bài là 1 + 3 + 9 + 27 + 81 = 121. Cách đối chứng xét từng cặp, từng đoạn hoặc từng tập con. Bộ chấm so sánh với hàm đang chạy và kiểm tra đầu vào sau lời gọi.

1. Khi gặp FAIL, đọc dòng **Đầu vào**. Mảng ngoài cùng là danh sách tham số. Ví dụ `[[1,-1,5],5]` nghĩa là dãy và ngưỡng.
2. Dự đoán kết quả bằng tay. Ghi lại biến sau mỗi lượt rồi tìm lượt đầu sai với dự đoán.
3. Thử xóa phần tử, giảm số lớn, đổi một dấu so sánh để tìm ví dụ nhỏ nhất còn sai.
4. Khi đã sửa, chạy lại bài. Dùng `dotnet run --project Practice -- sample all` để kiểm tra bộ đáp án.

**Giới hạn của bộ chấm.** PASS xác nhận các ca đã chạy. Bộ chấm không đo độ phức tạp, không kiểm tra bạn đã dùng đúng cấu trúc dữ liệu và không chứng minh đúng với mọi đầu vào. Các đề giả định đầu vào thỏa ràng buộc, trừ khi yêu cầu xử lý lỗi cụ thể.
