# Truy vấn dữ liệu · Từ tổng tiền tố đến cây đoạn

[Mục lục](Practice.md) · [Đề 151–160](practice/16.md) · [Lời giải C#](../Practice/Solutions16.cs) · [Lớp Fenwick](../Practice/Fenwick.cs)

Một màn hình kho có thể hiển thị tổng số món ở các kệ từ l tới r. Nếu số lượng chỉ được đọc, tính tổng tiền tố một lần là đủ. Nếu người dùng sửa liên tục, một thay đổi ở đầu dãy có thể làm mọi tổng tiền tố phía sau mất hiệu lực. Các bài dưới đây giải quyết bài toán đó mà không cần tính lại toàn bộ dãy sau mỗi lệnh.

## 1 · Chọn cấu trúc từ hai câu hỏi

**Điều gì thay đổi? Bạn cần hỏi điều gì?** Trong bảng, n là số ô. Chi phí mỗi lệnh được tính sau khi dựng cấu trúc.

| Cách cập nhật | Câu hỏi | Cấu trúc | Chi phí mỗi lệnh |
|---|---|---|---|
| Không đổi | Tổng đoạn hoặc vùng chữ nhật | Tổng tiền tố · 083, 152 | O(1) |
| Không đổi | Min đoạn | Sparse table · 153 | O(1) |
| Cộng một ô | Tổng đoạn | Fenwick · 154 | O(log n) |
| Cộng cả đoạn | Giá trị một ô | Fenwick trên mảng hiệu · 155 | O(log n) |
| Sửa tần suất, giữ không âm | Phần tử thứ k nằm ở ô nào? | Fenwick · 157 | O(log n) |
| Gán một ô | Min đoạn, hoặc tổng đoạn con lớn nhất | Cây đoạn · 158–159 | O(log n) mỗi lần sửa |
| Cộng cả đoạn | Tổng đoạn | Cây đoạn có cập nhật trì hoãn · 160 | O(log n) |

Nếu chỉ hỏi một lần, duyệt thẳng có thể đơn giản hơn. Nếu có n ô, q câu hỏi tổng và dữ liệu cố định, duyệt thẳng tốn tới O(nq). Dựng tổng tiền tố rồi hỏi tốn O(n+q). Khi vừa đọc vừa sửa, tính cả số lần cập nhật trong chi phí tổng.

## 2 · Hai cách xử lý mảng cố định

**Tổng tiền tố 2D · 152.** P[r,c] là tổng r hàng đầu và c cột đầu. Hàng 0 và cột 0 của P đều bằng 0. Với ma trận [[1,2,3],[4,5,6]], hỏi từ (0,1) đến (1,2). Lấy P[2,3] = 21, bỏ cột đầu P[2,1] = 5. Kết quả 16.

Với góc trên trái bất kỳ, cả dải trên và dải trái đều chứa góc giao. Trừ cả hai khiến góc bị trừ hai lần. Cộng lại một lần.

```csharp
long answer = p[r2+1,c2+1] - p[r1,c2+1]
            - p[r2+1,c1] + p[r1,c1];
```

**Sparse table · 153.** Không thể lấy hiệu hai giá trị min tiền tố để ra min của đoạn. Dãy [1,4] và [1,9] có cùng min ở cả hai tiền tố nhưng min của riêng ô cuối khác nhau.

Thay vào đó, lưu min của mọi khối hợp lệ dài 1, 2, 4, 8, … Mỗi khối dài 2ᵏ ghép hai nửa dài 2ᵏ⁻¹. Để hỏi đoạn [1,5] dài 5, lấy min của hai khối dài 4 ở [1,4] và [2,5]. Chúng phủ đủ và chồng nhau. Vì min(x,x) = x nên phần trùng không đổi đáp án. **Cộng hai tổng theo cách này sẽ đếm trùng.** Bảng cần O(n log n) ô và thời gian dựng.

## 3 · Hiểu Fenwick bằng bốn ô

Tự làm [bài 154](practice/16.md#bài-154) bằng `dotnet run --project Practice -- new 154`. Lớp Fenwick đã có trong dự án Practice. Thử đoạn này trong một phương thức.

```csharp
int[] a = [2, 1, 3, 4];
var tree = new Fenwick(a.Length);
for (int i = 0; i < a.Length; i++) tree.Add(i, a[i]);
long before = tree.Prefix(4) - tree.Prefix(1); // 1 + 3 + 4 = 8
tree.Add(2, 5);                               // Ô 2 từ 3 thành 8.
long after = tree.Prefix(4) - tree.Prefix(1);  // 1 + 8 + 4 = 13
```

| Thành viên | Ý nghĩa |
|---|---|
| `_tree` | Field private lưu tổng các khối, bỏ trống ô 0 |
| `Count` | Property trả số phần tử dữ liệu |
| `Add(index, delta)` | Cộng vào vị trí đánh số từ 0, không gán đè |
| `Prefix(end)` | Tổng của end phần tử đầu. Prefix(0) = 0 |
| `SelectRank(k)` | Chỉ dùng cho tần suất không âm. k đếm từ 1, chỉ số trả về đếm từ 0 |

### Bên trong mỗi ô chứa gì?

Với i dương, `i & -i` giữ lại bit 1 thấp nhất, gọi giá trị đó là lowbit. Ví dụ 6 có dạng nhị phân 110, lowbit bằng 2. Vì số âm trong biểu diễn bù hai được tạo bằng đảo bit rồi cộng 1, các bit cao hơn bit 1 thấp nhất bị triệt tiêu khi lấy AND.

Ô nội bộ i giữ tổng trên các chỉ số gốc **[i − lowbit(i), i)**.

| i nội bộ | lowbit | Chỉ số gốc được cộng | Lúc đầu | Sau Add(2,5) |
|---:|---:|---|---:|---:|
| 1 | 1 | 0 | 2 | 2 |
| 2 | 2 | 0, 1 | 3 | 3 |
| 3 | 1 | 2 | 3 | 8 |
| 4 | 4 | 0, 1, 2, 3 | 10 | 15 |

- **Prefix(3)** đọc ô 3 rồi ô 2. Mỗi lần trừ lowbit, khối tiếp theo kết thúc đúng nơi khối vừa đọc bắt đầu. Không bỏ sót, không cộng trùng. Mỗi bước xóa một bit 1.
- **Add(2,5)** bắt đầu ở ô 3, đi tới ô 4 rồi 8, dừng vì 8 > Count. Cộng lowbit để tới khối cha gần nhất chứa ô đang sửa.
- **Gán giá trị mới** bằng Fenwick cần lấy hiệu giữa mới và cũ. Nếu ô cũ bằng 3 và muốn gán 5, gọi Add với 2.

### Ba ứng dụng

**155 · Cộng cả đoạn.** Như [bài 126](practice/13.md#bài-126), lưu +d tại l và −d tại r+1 nếu còn trong mảng. Cây chứa mảng hiệu. Giá trị tại i bằng Prefix(i+1). Tổng các ô từ 0 tới i trong mảng gốc là một câu hỏi khác.

**151, 156 · Đếm nghịch thế.** Nén [3,1,2,1] thành hạng [2,0,1,0]. Khi đọc phần tử thứ j tính từ 0, cây đã lưu tần suất của j số trước đó. Prefix(hạng + 1) đếm số nhỏ hơn hoặc bằng. Lấy j trừ số đó sẽ đếm các số lớn hơn. Số nghịch thế thêm lần lượt là 0, 1, 1, 2. Tổng bằng 4. Dùng long vì số cặp có thể vượt int.

**157 · Chọn phần tử thứ k.** Với [0,2,0,3], dãy chỉ số sau khi trải ra là [1,1,3,3,3]. Hạng 3 ở ô 3. Không cần tạo dãy này khi các tần suất lớn.

| Bước thử | Khối tiếp theo | Kết quả |
|---:|---|---|
| 4 | Tổng cả 4 ô bằng 5 | Không bỏ qua vì 5 ≥ 3 |
| 2 | Tổng 2 ô đầu bằng 2 | Bỏ 2 ô, còn tìm hạng 1 |
| 1 | Ô chỉ số 2 có tần suất 0 | Bỏ thêm 1 ô, vẫn tìm hạng 1 |

Ta đã bỏ qua 3 ô nên đáp án là chỉ số 3. Trong SelectRank, skip ban đầu bằng 0. Trước khi thử độ dài step, skip là bội của 2 × step, nên lowbit(skip + step) bằng step. Ô nội bộ đó chứa đúng khối tiếp theo cần thử. Chỉ bỏ khối nếu tổng **nhỏ hơn** hạng còn lại. Tần suất âm có thể làm tổng tiền tố giảm, phá vỡ điều kiện tìm kiếm này.

## 4 · Cây đoạn và phép gộp

Mỗi nút lưu câu trả lời cho phần dữ liệu của nó. Gán một ô làm thay đổi một lá cùng các tổ tiên. Tại mỗi tổ tiên, tính lại bằng cách gộp hai con. Phép gộp cần cho cùng kết quả dù nhóm các đoạn liền nhau theo cách nào.

**Bài 158** gộp bằng min. Dùng mảng 2n ô, các lá bắt đầu tại n. Đổi [l,r] thành [l+n,r+n+1). Nếu biên trái lẻ, lấy nút đó rồi tăng biên trái. Nếu biên phải lẻ, giảm biên phải rồi lấy nút đó. Phần còn lại ghép được thành từng cặp anh em nên chia hai biên cho 2 để đi lên một tầng. Khởi tạo min bằng int.MaxValue. Khởi tạo bằng 0 sẽ sai khi toàn số dương.

**Bài 159** mở rộng [bài 084](practice/09.md#bài-084). Sau khi sửa một ô, không cần duyệt toàn mảng nếu mỗi nút giữ đủ bốn số.

| Giá trị | Cách gộp đoạn trái L, đoạn phải R |
|---|---|
| Sum | L.Sum + R.Sum |
| Prefix | max(L.Prefix, L.Sum + R.Prefix) |
| Suffix | max(R.Suffix, R.Sum + L.Suffix) |
| Best | max(L.Best, R.Best, L.Suffix + R.Prefix) |

Một đoạn tốt nhất nằm hẳn một bên hoặc đi qua ranh giới. Nếu qua ranh giới, phần bên trái phải là hậu tố, phần bên phải phải là tiền tố. Với [3,−1] và [4], hậu tố tốt nhất bên trái bằng 2. Ghép với tiền tố 4 được 6. Đây là lý do chỉ lưu Best ở mỗi con sẽ thiếu thông tin. Ở lá có giá trị x, gán cả bốn số bằng x để buộc đoạn không rỗng. Thứ tự trái và phải quan trọng.

## 5 · Trì hoãn cập nhật cả đoạn

Trong [bài 160](practice/16.md#bài-160), một nút bao phủ m ô. Cộng d vào mỗi ô làm tổng tăng m × d. Chưa cần đi xuống từng lá khi thao tác phủ trọn nút.

```csharp
sum[p] += delta * length;  // Tổng ở nút đã phản ánh lệnh cộng.
lazy[p] += delta;          // Phần cộng mỗi ô còn chờ truyền xuống con.
```

| Lệnh | Dãy tương đương | Tổng ở gốc |
|---|---|---:|
| Ban đầu | [1,2,3,4] | 10 |
| Cộng 5 vào [0,3] | [6,7,8,9] | 30 |
| Cộng −2 vào [1,2] | [6,5,6,9] | 26 |
| Hỏi [1,2] | 5 + 6 = 11 | 26 |

Theo dõi hàm Visit bằng breakpoint ở Apply.

1. Sau lệnh đầu, gốc có sum = 30 và lazy = 5. Hai con vẫn lưu tổng cũ 3 và 7.
2. Lệnh thứ hai chỉ phủ một phần gốc. Truyền +5 cho mỗi con. Vì mỗi con dài 2, tổng mới là 13 và 17. Xóa nhãn ở gốc.
3. Đi xuống hai lá cần đổi. Mỗi lần đi qua nút còn nhãn, đẩy nhãn trước khi đọc con.
4. Gộp ngược lên. Tổng trái bằng 11, phải bằng 15, gốc bằng 26.

**Bất biến.** Khi Visit tới một nút, các nhãn trên đường từ gốc đã được đẩy. Tổng tại nút đã tính cả nhãn của chính nó. Phủ trọn thì dùng ngay. Không giao thì trả 0. Giao một phần thì đẩy, đi xuống và tính lại tổng sau cập nhật. Ở mỗi độ sâu chỉ hai nhánh biên có thể cần chia tiếp, nên mỗi lệnh tốn O(log n). Quy tắc cộng dồn nhãn ở đây chỉ dành cho phép cộng, không dùng nguyên xi cho phép gán.

## 6 · Kiểm tra bằng cách chậm hơn

Bài 154, 157, 158, 159, 160 có thêm 120 dãy đối chứng mỗi bài. Mỗi dãy dài 1–4 trên ba giá trị. Bộ chấm tạo chuỗi lệnh cố định rồi [duyệt trực tiếp trên mảng](../Practice/QueryChecks.cs) để lấy kết quả mong đợi. Các lệnh thử cả ô đầu, ô cuối, đoạn một ô, đoạn toàn mảng và kích thước không phải lũy thừa của 2.

Chạy `dotnet run --project Practice -- check 154` để chấm bài đã viết. Nếu đầu vào dài, tìm câu trả lời đầu tiên khác, giữ các lệnh tới đúng truy vấn đó rồi lập bảng lịch sử tương tự ví dụ trên. Bộ chấm không đo tốc độ hoặc kiểm tra bạn dùng đúng loại cây.

## Tự kiểm tra

1. Có thể dùng hai khối chồng của sparse table để tính tổng không?
2. Khi đếm nghịch thế, vì sao dùng Prefix(rank + 1)?
3. Cộng 3 rồi cộng −1 trên cùng đoạn, nhãn chưa đẩy bằng bao nhiêu?
4. Từ [−4,−2], gán ô 1 thành −7. Best ở gốc bằng bao nhiêu?

<details><summary>Đáp án</summary>

1. Cộng trực tiếp sẽ đếm trùng phần giao.
2. Cần loại cả giá trị bằng nhau vì chỉ đếm lớn hơn nghiêm ngặt.
3. Bằng 2 trên mỗi ô nếu nhãn ban đầu bằng 0.
4. Bằng −4. Đề bắt buộc chọn đoạn không rỗng.

</details>
