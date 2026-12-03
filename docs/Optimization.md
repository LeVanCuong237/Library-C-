# Tối ưu · Khi nào chọn ngay, khi nào giữ nhiều phương án?

[Lộ trình](Advanced.md) · [128–129](practice/13.md#bài-128) · [131–135](practice/14.md#bài-131) · [Mã quy hoạch động](../Practice/Solutions14.cs)

## 1 · Ba bài lập lịch có cùng dữ liệu

Xét A từ 0 đến 2, B từ 2 đến 4, C từ 0 đến 4. A và B mỗi hẹn được 3 điểm. C được 9 điểm. Giờ kết thúc là lúc phòng được trả.

| Câu hỏi | Đáp án | Cách giải |
|---|---|---|
| Một phòng nhận được nhiều nhất bao nhiêu hẹn? | 2, chọn A rồi B | Kết thúc sớm nhất · 128 |
| Muốn nhận hết thì cần bao nhiêu phòng? | 2, một phòng nhận C | Đếm số hẹn đồng thời · 129 |
| Một phòng đạt nhiều điểm nhất bằng cách nào? | 9, chỉ chọn C | Quy hoạch động · 135 |

**Tham lam** chọn phương án tốt nhất theo một tiêu chí ngay tại bước hiện tại. Cần chứng minh lựa chọn đó không làm mất mọi lời giải tối ưu. Ở bài 128, trong một lịch tối ưu bất kỳ, thay hẹn đầu bằng hẹn kết thúc sớm nhất. Mọi hẹn tiếp theo vẫn bắt đầu kịp. Số hẹn giữ nguyên. Lặp lại trên các hẹn còn phù hợp.

Ở bài 135, phép thay có thể làm mất điểm. Ví dụ trên, chọn A rồi B chỉ được 6. Ở bài 085, lấy đồng lớn nhất trước cũng có thể sai. Đổi 6 bằng các đồng 1, 3, 4 thì 4 + 1 + 1 tốn ba đồng, còn 3 + 3 chỉ tốn hai.

**Bài 129** cần một cận dưới và một cách đạt cận. Nếu có k hẹn cùng diễn ra, cần ít nhất k phòng. Khi duyệt theo giờ bắt đầu, chỉ phải thêm phòng nếu mọi phòng cũ đang bận. Số phòng lớn nhất được dùng chính bằng đỉnh số hẹn đồng thời. Lưu giờ kết thúc trong PriorityQueue, giải phóng các hẹn kết thúc **≤** giờ bắt đầu. Ở bài 090 hai khoảng đóng chạm đầu lại có giao nhau. Đừng dùng lẫn hai quy ước.

## 2 · Định nghĩa trạng thái trước khi viết công thức

**Quy hoạch động (DP)** giải các bài toán con và lưu kết quả để tái sử dụng. Trước khi tạo bảng, viết một câu định nghĩa từng ô. Sau đó xác định giá trị gốc, các cách đi vào ô, thứ tự duyệt và ô trả về.

### Ví dụ 131

Gọi D[i] là tổng tốt nhất khi chỉ xét i phần tử đầu và được bỏ tất cả. D[0] = 0, D[1] = max(0, a[0]) nếu có phần tử. Với i ≥ 2 có hai trường hợp bao trùm mọi lời giải.

- Bỏ phần tử cuối. Điểm tốt nhất là D[i−1].
- Lấy phần tử cuối. Không thể lấy phần tử sát trước. Điểm tốt nhất là D[i−2] + a[i−1].

Mỗi phương án đều tạo được từ lời giải tiền tố tương ứng. Lấy max của hai giá trị nên kết quả vừa đạt được vừa không bỏ sót trường hợp tốt hơn.

| x đang xét | Bỏ x | Lấy x | Tốt nhất sau lượt |
|---:|---:|---:|---:|
| 4 | 0 | 0 + 4 | 4 |
| 1 | 4 | 0 + 1 | 4 |
| 5 | 4 | 4 + 5 | 9 |
| 2 | 9 | 4 + 2 | 9 |

```csharp
long next = Math.Max(best, older + x); // Đọc cả hai tiền tố cũ.
older = best;                         // Dịch mốc cũ hơn.
best = next;                          // Ghi kết quả mới nhất.
```

Hai biến đủ vì công thức chỉ đọc hai mốc trước. Nếu cần **liệt kê các vị trí đã chọn**, có thể giữ cả bảng rồi lần ngược quyết định. Ở bài 084 yêu cầu đoạn liên tiếp không rỗng, nên dãy toàn số âm phải trả số âm lớn nhất. Ở bài 131 được chọn rỗng nên trả 0.

## 3 · Thứ tự vòng lặp thay đổi ý nghĩa

### Một món chỉ dùng một lần · 132

Một món nặng 2, giá trị 3, sức chứa 4. `dp[c]` là giá trị cao nhất với sức chứa **tối đa** c sau các món đã xét. Ban đầu mọi ô bằng 0.

| Thứ tự | Khi xét sức chứa 4 | Kết quả |
|---|---|---:|
| Tăng 2 → 3 → 4 | dp[2] đã bằng 3. Cộng thêm 3 dùng lại món đó | 6, sai |
| Giảm 4 → 3 → 2 | dp[2] vẫn bằng 0 của lượt trước | 3, đúng |

Nếu dùng hai hàng old và next, đọc `old[c-w]` nên cả hai chiều đều được. Chỉ khi gộp vào một hàng mới cần bảo vệ dữ liệu của lượt trước. Nếu đề yêu cầu **đúng** trọng lượng c, các ô chưa thể đạt không được khởi tạo chung bằng 0.

### Một đồng được dùng lại · 133

Với mệnh giá 1, 2 và số tiền 3, có hai tổ hợp. Đó là 1+1+1 và 1+2. Đặt vòng mệnh giá ngoài, vòng tổng tiền tăng dần bên trong.

| Đã xét | ways[0] | ways[1] | ways[2] | ways[3] |
|---|---:|---:|---:|---:|
| Chưa có loại nào | 1 | 0 | 0 | 0 |
| Đồng 1 | 1 | 1 | 1 | 1 |
| Đồng 1 và 2 | 1 | 1 | 2 | 2 |

Trong lượt đồng d, mỗi tổ hợp chứa d được tạo bằng cách thêm một đồng d vào một tổ hợp tổng nhỏ hơn d đơn vị. Bỏ một đồng d là phép ngược duy nhất. Đảo hai vòng sẽ đếm theo đồng cuối, tách 1+2 và 2+1 thành hai chuỗi khác nhau. Lấy phần dư sau mỗi phép cộng để giới hạn số đếm. Hai số dưới 1000000007 cộng lại vẫn vừa int.

## 4 · Hai tiền tố, hai mục tiêu

Bài 089 tìm số thao tác ít nhất để biến đổi chuỗi. Bài 134 tìm **dãy con chung dài nhất**. Dãy con cho phép bỏ ký tự, miễn giữ thứ tự. Chẳng hạn "ac" xuất hiện theo thứ tự trong "abc".

Gọi D[i,j] là độ dài tốt nhất cho i ký tự đầu của a và j ký tự đầu của b. Có tiền tố rỗng thì đáp án 0. Nếu hai ký tự cuối giống nhau, ta có thể ghép chúng ở cuối một lời giải tối ưu và dùng D[i−1,j−1] + 1. Nếu khác, ít nhất một đầu cuối phải bỏ, lấy max giữa ô phía trên và bên trái.

| a so với b | Rỗng | a | ac |
|---|---:|---:|---:|
| Rỗng | 0 | 0 | 0 |
| a | 0 | 1 | 1 |
| ab | 0 | 1 | 1 |
| abc | 0 | 1 | 2 |

**Liên hệ bài 086.** Trong dãy con tăng, hai dãy cùng độ dài có thể kết thúc bằng số khác nhau. Đuôi nhỏ hơn có thể nối với ít nhất mọi giá trị mà đuôi lớn nối được. Vì vậy chỉ cần giữ đuôi nhỏ nhất ở mỗi độ dài. Mảng tails mô tả các khả năng, bản thân nó có thể không phải một dãy con của đầu vào.

## 5 · Lập lịch có điểm · 135

Sắp theo giờ kết thúc. D[i] là điểm cao nhất của i hẹn đầu. Với hẹn chỉ số i, tìm p là **số** hẹn trước có giờ kết thúc ≤ giờ bắt đầu hẹn i. Các hẹn còn tương thích tạo thành một tiền tố vì đã sắp xếp.

| Hẹn | p | Điểm nếu nhận | Điểm nếu bỏ | D[i+1] |
|---|---:|---:|---:|---:|
| A | 0 | D[0] + 3 = 3 | 0 | 3 |
| B | 1 | D[1] + 3 = 6 | 3 | 6 |
| C | 0 | D[0] + 9 = 9 | 6 | 9 |

Tìm ranh giới đầu tiên có giờ kết thúc **lớn hơn** giờ bắt đầu, trong các chỉ số trước i. Chỉ số ranh giới bằng số phần tử hợp lệ. Tìm nhị phân mất O(log n) mỗi hẹn. Dùng D[p] trực tiếp, không trừ 1.

## Tự kiểm tra

1. Một món duy nhất có thể được lấy nhiều lần. Bạn đổi chiều vòng sức chứa thế nào?
2. Vì sao ways[0] = 1 còn số đồng tối thiểu để đổi 0 bằng 0?
3. Với hẹn điểm âm và được bỏ hết, cần khởi tạo D[0] bằng bao nhiêu?

<details><summary>Đáp án</summary>

1. Duyệt tăng để đọc được giá trị vừa cập nhật với cùng món, giả sử trọng lượng dương.
2. Có đúng một phương án rỗng. Phương án đó dùng 0 đồng.
3. Bằng 0. Phương án bỏ hết là hợp lệ và có điểm 0.

</details>
