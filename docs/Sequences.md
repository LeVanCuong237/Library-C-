# Dãy số · Khi nào có thể bỏ một ứng viên?

[Lộ trình](Advanced.md) · [Đề và lời giải 121–130](practice/13.md) · [Mã C#](../Practice/Solutions13.cs)

## 1 · Đếm nhiều cặp bằng một so sánh

Bài 121 sắp bản sao của [4,1,3,2] thành [1,2,3,4]. Giới hạn bằng 5. Trước mỗi lượt, chỉ các cặp nằm trọn giữa left và right còn chưa được xét.

| left, right | Tổng hai đầu | Quyết định | Tổng số cặp |
|---|---:|---|---:|
| 0, 3 | 1 + 4 = 5 | 1 ghép được với cả 2, 3, 4. Tăng left | 3 |
| 1, 3 | 2 + 4 = 6 | 4 không ghép được với bất kỳ giá trị còn lại. Giảm right | 3 |
| 1, 2 | 2 + 3 = 5 | Thêm một cặp. Tăng left | 4 |
| 2, 2 | — | Còn một phần tử, dừng | 4 |

`right - left` là số đối tác từ left + 1 tới right. Sau mỗi lượt, mọi cặp liên quan đến đầu bị bỏ đều đã được quyết định. Các cặp còn lại giữ nguyên. Đó là lý do không bỏ sót và không đếm hai lần.

## 2 · Cửa sổ trượt cần điều kiện gì?

Bài 059 cố định độ dài k. Mỗi lần trượt, cộng phần tử mới và trừ phần tử vừa rời cửa sổ. Số âm không gây vấn đề.

Bài 122 tìm **độ dài ngắn nhất**. Với số không âm, mở rộng sang phải làm tổng không giảm. Thu hẹp từ trái làm tổng không tăng. Khi tổng đã đủ, ghi nhận độ dài rồi tiếp tục thu hẹp. Nếu đã thử một đầu trái với đầu phải hiện tại, mọi lần kết thúc muộn hơn từ cùng đầu trái chỉ làm đoạn dài hơn.

**Phản ví dụ khi có số âm.** Dãy [1,−1,5], ngưỡng 5. Tổng ba số là 5. Bỏ 1 thì tổng còn 4, vòng while dừng và bỏ lỡ đoạn [5] dài 1. Tính đơn điệu đã mất. Xem bài 130 bên dưới.

## 3 · Tổng tiền tố và mảng hiệu

Gọi P[r] là tổng r phần tử đầu. P[0] = 0. Tổng đoạn từ l đến trước r bằng P[r] − P[l]. Với đoạn đóng [l,r] như bài 083, dùng P[r+1] − P[l].

**Bài 123** cần tổng đúng K. Biến đổi thành P[l] = P[r] − K. Lưu số lần đã thấy mỗi tổng trước đó. Thử [1,−1,1], K = 1, ban đầu tổng 0 đã xuất hiện một lần.

| r | P[r] | Tìm tổng cũ | Số mốc khớp | Số đoạn tích lũy |
|---:|---:|---:|---:|---:|
| 1 | 1 | 0 | 1 | 1 |
| 2 | 0 | −1 | 0 | 1 |
| 3 | 1 | 0 | 2 | 3 |

Tra **trước** khi tăng tần suất P[r]. Nếu làm ngược, K = 0 sẽ đếm cả l = r, tức đoạn rỗng. HashSet làm mất số lần trùng nên không đủ cho bài này.

**Bài 126** đảo chiều công việc. Để cộng 3 trên [0,2], ghi +3 tại 0 và −3 tại 3. Để cộng −2 trên [1,3], ghi −2 tại 1 và +2 tại 4. Mảng hiệu là [3,−2,0,−3,2]. Cộng dồn bốn ô đầu được [3,1,1,−2]. Mốc 4 chỉ đóng tác động.

## 4 · Stack đơn điệu và hàng đợi hai đầu

| Bài | Thứ được giữ | Lúc loại ứng viên |
|---|---|---|
| 124 | Stack chỉ số còn chờ số lớn hơn | Lấy đỉnh ra khi số mới lớn hơn nghiêm ngặt |
| 125 | Deque chỉ số trong cửa sổ, giá trị giảm dần | Bỏ đầu hết hạn. Bỏ cuối nếu số mới lớn hơn hoặc bằng |
| 130 | Deque mốc tiền tố có tổng tăng dần | Bỏ đầu đã tạo đoạn đủ tổng. Bỏ cuối bị mốc mới thay thế |

**Deque** cho thêm và bỏ ở cả hai đầu. Trong C#, dùng `LinkedList<int>` với `First`, `Last`, `RemoveFirst()`, `RemoveLast()`, `AddLast(i)`. Lưu chỉ số để kiểm tra thời hạn và tính độ dài. Mỗi chỉ số được thêm một lần và lấy ra tối đa một lần. Đây là cách chứng minh tổng thời gian O(n) cho vòng while bên trong for.

### Bài 130 từng bước

Dãy [1,−1,5] có P = [0,1,0,5]. Deque lưu **chỉ số của P**.

| r | P[r] | Xử lý | Deque cuối lượt |
|---:|---:|---|---|
| 0 | 0 | Thêm mốc đầu | [0] |
| 1 | 1 | Chưa đủ tổng | [0,1] |
| 2 | 0 | Bỏ 1 rồi 0 ở cuối. Mốc 2 vừa mới hơn vừa có tổng không lớn hơn | [2] |
| 3 | 5 | P[3] − P[2] = 5. Ghi độ dài 1 rồi bỏ đầu 2 | [3] |

**Vì sao bỏ đầu?** Sau khi có một đoạn đủ tổng từ l tới r, mọi đoạn kết thúc sau r có cùng l đều dài hơn. Nếu đầu chưa đạt, các mốc sau có tổng lớn hơn nên cũng chưa đạt.

**Vì sao bỏ cuối?** Nếu i < j và P[i] ≥ P[j], với mọi r > j, đoạn từ j ngắn hơn đoạn từ i mà có tổng ít nhất bằng đoạn từ i. Vì thế i không thể cải thiện đáp án về sau.

## 5 · Tìm nhị phân trên giá trị đáp án

Ở bài 127, gọi F(C) là “chở hết trong số ngày cho phép với tải C”. Nếu F(C) đúng, mọi tải lớn hơn đều dùng lại được lịch đó. Vì vậy chỉ cần tìm ranh giới sai → đúng.

Với [3,2,2,4,1,4], 3 ngày, khoảng ban đầu [4,16].

| Tải thử | Cách chia mỗi ngày | Số ngày | Khoảng mới |
|---:|---|---:|---|
| 10 | (3,2,2) (4,1,4) | 2 | [4,10] |
| 7 | (3,2,2) (4,1) (4) | 3 | [4,7] |
| 5 | (3,2) (2) (4,1) (4) | 4 | [6,7] |
| 6 | (3,2) (2,4) (1,4) | 3 | [6,6] |

**Vì sao mỗi ngày lấy nhiều kiện nhất có thể?** Sau ngày đầu, cách này đã chở ít nhất bằng bất kỳ lịch khác. Nếu sau d ngày vẫn đi xa ít nhất bằng lịch kia, sang ngày d+1 phần còn lại của nhóm kiện ngày đó trong lịch kia vẫn vừa tải vì các kiện đều dương. Cách lấy tối đa tiếp tục đi xa ít nhất bằng lịch kia. Do đó phép kiểm tra dùng số ngày ít nhất.

## Tự kiểm tra

1. Trong bài 124, đổi dấu < thành ≤ sẽ sai trên mảng nào?
2. Nếu bài 123 dùng Dictionary chỉ lưu mốc gần nhất, điều gì mất đi?
3. Tại sao bài 127 không đặt cận dưới bằng 0 rồi giữ nguyên hàm kiểm tra?

<details><summary>Đáp án</summary>

1. [2,2]. Phần tử sau bằng phần tử đầu, cả hai đáp án phải là −1.
2. Mất các mốc khác có cùng tổng. [0,0] có ba đoạn tổng 0.
3. Phép kiểm tra giả định mỗi kiện đều vừa tải khi bắt đầu một ngày mới. Nếu cho tải nhỏ hơn kiện lớn nhất, phải thêm điều kiện từ chối.

</details>
