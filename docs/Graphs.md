# Đồ thị · Chọn trạng thái và thứ tự duyệt

[Lộ trình](Advanced.md) · [Đề 136–140](practice/14.md#bài-136) · [Mã C#](../Practice/Solutions14.cs) · [Robot về đích](Robot.md)

Gọi V là số đỉnh, E là số cạnh. Cạnh có hướng u → v chỉ cho đi một chiều. Với danh sách kề, `adj[u]` chứa các đỉnh đi tới được trực tiếp từ u. Duyệt mọi danh sách kề mất O(V + E). Ma trận chi phí cho phép đọc ngay phí của một cặp nhưng cần O(V²) ô.

## Chọn thuật toán theo câu hỏi

| Điều cần tìm | Thông tin quyết định | Thuật toán |
|---|---|---|
| Ít bước nhất | Mỗi bước có cùng chi phí | BFS · 087, 119 |
| Thứ tự làm việc | Công việc có điều kiện tiên quyết | Sắp xếp topo · 136 |
| Số nhóm sau mỗi lần nối | Chỉ thêm cạnh vô hướng | DSU · 137 |
| Đường rẻ nhất | Mỗi cạnh có chi phí không âm | Dijkstra · 138 |
| Ít bước qua cửa khóa | Cùng ô có thể có hoặc chưa có chìa | BFS trên trạng thái · 139 |
| Ghé đủ trạm rồi quay về | Tập trạm đã ghé ảnh hưởng lựa chọn, n nhỏ | DP trên tập con · 140 |

## 1 · Sắp xếp topo và phát hiện chu trình

Trong bài 136, bậc vào của v là số cạnh đi tới v từ những công việc **chưa xử lý**. Khi lấy u ra, giảm bậc của từng việc theo sau u. Chỉ đưa v vào tập sẵn sàng khi bậc vừa giảm về 0. Cạnh lặp được đếm và trừ cùng số lần.

Với cạnh 0 → 1 và 2 → 3, ban đầu sẵn sàng {0,2}. Lấy 0, việc 1 vừa được mở. Tập trở thành {1,2}. Phải lấy 1 để được thứ tự nhỏ nhất [0,1,2,3]. Queue thông thường có thể lấy 2 trước 1. Dùng `PriorityQueue<int,int>` với mã việc làm cả phần tử lẫn độ ưu tiên.

**Tại sao phát hiện được chu trình?** Nếu còn đỉnh mà không đỉnh nào có bậc vào 0, đi ngược các cạnh chưa xử lý sẽ gặp lại một đỉnh vì đồ thị hữu hạn. Ngược lại, một chu trình luôn giữ lại ít nhất một điều kiện chưa xong cho mỗi đỉnh trong vòng. Kết quả thiếu đỉnh thì trả null. Với đồ thị không có chu trình, chọn mã nhỏ nhất đang sẵn sàng luôn có thể hoàn thành phần còn lại và tạo thứ tự nhỏ nhất tại vị trí đó.

## 2 · Tập hợp rời nhau

DSU lưu một cây cho mỗi nhóm. Gốc có parent bằng chính nó. Hai đỉnh cùng gốc thuộc cùng thành phần liên thông.

| Thêm cạnh trên 4 đỉnh | Các nhóm | Số nhóm |
|---|---|---:|
| Chưa thêm | {0}, {1}, {2}, {3} | 4 |
| 0–1 | {0,1}, {2}, {3} | 3 |
| 2–3 | {0,1}, {2,3} | 2 |
| 1–3 | {0,1,2,3} | 1 |
| 0–2 | {0,1,2,3} | 1 |

Gắn gốc cây nhỏ vào gốc cây lớn. Mỗi lần một đỉnh bị đẩy sâu thêm một tầng, kích thước nhóm của nó ít nhất tăng gấp đôi. Độ sâu vì thế không quá log₂ V trước cả khi rút ngắn đường. Trong Root, gán parent của một đỉnh thành ông của nó để giảm số bước ở những lần sau. DSU trong bài không lưu đường đi, cũng không hỗ trợ tách nhóm khi xóa cạnh.

## 3 · Dijkstra và các mục đã cũ

Ví dụ 138 có cạnh 0 → 1 giá 8, 0 → 2 giá 1, 2 → 1 giá 2, 1 → 3 giá 10. BFS ưu tiên đường ít cạnh, có thể chọn 0 → 1 → 3 giá 18. Đường rẻ nhất đi thêm qua 2.

| Lấy ra (đỉnh, phí) | Cập nhật | Hàng đợi theo phí |
|---|---|---|
| (0,0) | dist[1] = 8, dist[2] = 1 | (2,1), (1,8) |
| (2,1) | dist[1] giảm còn 3 | (1,3), (1,8) |
| (1,3) | dist[3] = 13 | (1,8), (3,13) |
| (1,8) | 8 khác dist[1], bỏ qua | (3,13) |
| (3,13) | Đích được lấy ra với phí hiện hành | Trả 13 |

```csharp
if (cost != dist[u]) continue; // Bản ghi cũ vẫn có thể còn trong heap.
if (u == goal) return cost;    // Dừng khi lấy đích ra với chi phí hiện hành.
```

**Lập luận.** Nếu có đường rẻ hơn tới u, xét đỉnh đầu tiên trên đường ấy chưa được chốt. Đỉnh trước nó đã được chốt và cập nhật chi phí tới nó. Vì các cạnh sau không âm, chi phí đó nhỏ hơn phí đang lấy ra cho u. Hàng đợi phải lấy nó trước, mâu thuẫn. Cạnh âm phá vỡ lập luận. Chẳng hạn 0 → 1 giá 2, 0 → 2 giá 4, 2 → 1 giá −5. Dừng ở 1 với giá 2 sẽ sai.

## 4 · BFS có chìa khóa

Ở bài 139, lưới một hàng là `k.SDG`. Đánh số cột từ 0. Đường ngắn nhất đi qua các cột sau.

| Bước | 0 | 1 | 2 | 3 | 4 | 5 | 6 |
|---|---:|---:|---:|---:|---:|---:|---:|
| Cột | 2 | 1 | 0 | 1 | 2 | 3 | 4 |
| Có chìa | 0 | 0 | 1 | 1 | 1 | 1 | 1 |

Nếu chỉ dùng seen[hàng,cột], chương trình không cho quay lại cột 1 sau khi lấy chìa. Cần `seen[hàng,cột,cóChìa]`. Đánh dấu lúc **thêm** vào Queue để tránh nhiều đường đưa cùng trạng thái vào hàng đợi. BFS xử lý theo lớp số bước nên lần gặp đầu là ngắn nhất.

**Quy tắc chọn trạng thái.** Hai lịch sử chỉ có thể gộp khi thông tin giữ lại đủ quyết định các bước tiếp theo và cách tính mục tiêu. Trong Robot, nhớ cả năng lượng. Trong mê cung, nhớ chìa. Nếu hỏi **số đường** như bài 120, còn phải cộng số cách tới cùng trạng thái.

## 5 · Dùng bit để lưu tập trạm

Với n trạm, bit thứ v của một số nguyên cho biết đã ghé v chưa. Bit thấp nhất bên phải ứng với trạm 0.

```csharp
int bit = 1 << v;               // Chỉ bật bit v.
bool visited = (mask & bit) != 0;
int next = mask | bit;          // Bật thêm v.
int full = (1 << n) - 1;        // Bật đủ n bit thấp.
```

Bài 140 giữ `dp[mask,u]` là chi phí nhỏ nhất từ 0, đã ghé đúng các trạm trong mask và đang đứng ở u. Có cùng mask nhưng đứng ở trạm khác thì phí chặng kế tiếp có thể khác. Có cùng cả hai thì chỉ cần giữ đường rẻ hơn, vì các lựa chọn còn lại giống nhau.

| Di chuyển | mask nhị phân | Trạm cuối | Tổng phí |
|---|---|---:|---:|
| Xuất phát | 001 | 0 | 0 |
| 0 → 1 | 011 | 1 | 2 |
| 1 → 2 | 111 | 2 | 5 |
| 2 → 0 | 111 | 0 | 6 |

Theo ma trận ví dụ đầu của bài, đường ngược lại 0 → 2 → 1 → 0 tốn 8 + 5 + 6 = 19. Chặng về được cộng riêng sau khi ghé đủ trạm. Bật thêm một bit đang tắt làm mask lớn hơn nên duyệt mask tăng dần là hợp lệ.

**Điểm dễ sai.** Chi phí 0 là cạnh hợp lệ. −1 là cạnh thiếu. long.MaxValue đánh dấu trạng thái chưa đến được, phải bỏ qua trước phép cộng. Với 15 trạm có 32768 tập con, mỗi tập có 15 ô long. Chỉ phần dữ liệu của bảng đã gần 4 MiB. Không nâng n tùy ý.

## Tự kiểm tra

1. Có thể thay PriorityQueue bằng Queue ở bài 136 nếu chỉ cần một thứ tự hợp lệ không?
2. Khi có k loại chìa dùng lại, mỗi ô có tối đa bao nhiêu trạng thái chìa?
3. Đã ghé đủ mọi trạm thì có chắc có một chu trình hợp lệ không?

<details><summary>Đáp án</summary>

1. Có. Vẫn phải kiểm tra số đỉnh xử lý để phát hiện chu trình.
2. Tối đa 2ᵏ tập chìa khác nhau. Có thể dùng bitmask.
3. Chưa chắc. Với nhiều trạm, còn cần cạnh từ trạm cuối về 0.

</details>
