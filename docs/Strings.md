# Xử lý chuỗi · Từ tiếng Việt đến tìm mẫu KMP

[Mục lục](Practice.md) · [Đề 141–150](practice/15.md) · [Lời giải C#](../Practice/Solutions15.cs) · [Học tiếp truy vấn trên mảng](Queries.md)

Bạn cần tìm một từ trong nhật ký, đếm tên bắt đầu bằng “An” hoặc đảo chữ trên nhãn WinForms. Cả ba đều dùng string nhưng cần ba cách hiểu khác nhau về ký tự, vị trí và phép so sánh.

## 1 · Chọn đơn vị trước khi duyệt

Trong C#, string là dãy đơn vị UTF-16. `s.Length` đếm đơn vị, `s[i]` lấy một char. Một giá trị Unicode có thể cần hai đơn vị. Một cụm mà người đọc thấy như một chữ có thể gồm nhiều giá trị Unicode.

| Chuỗi C# | Số char | Số giá trị Unicode (Rune) | Số cụm theo StringInfo |
|---|---:|---:|---:|
| `"é"` | 1 | 1 | 1 |
| `"e\u0301"` | 2 | 2 | 1 |
| `"😀"` | 2 | 1 | 1 |
| `"👩‍💻"` | 5 | 3 | 1 |

**Bài 141** yêu cầu nhận ra hai cách mã hóa cùng một chữ. Normalize với FormC đưa dữ liệu về dạng NFC. Sau đó so sánh Ordinal để vẫn phân biệt chữ hoa, chữ thường và dấu. Không tự Trim hoặc bỏ dấu nếu đề cần giữ chúng.

**Bài 142** yêu cầu đảo thứ tự cụm và giữ nguyên cách mã hóa. Thử `"a\u0301b"`. StringInfo cho các mốc [0,2]. Lát [2,3) là b. Lát [0,2) là a kèm dấu sắc. Chép hai lát theo thứ tự đó thành `"ba\u0301"`. Nếu đảo từng char, dấu sắc có thể đi cùng b. Đảo từng Rune cũng có thể tách dấu khỏi chữ.

**Khi tô sáng kết quả trên giao diện**, chỉ số sau chuẩn hóa có thể khác chỉ số ở bản gốc. Chẳng hạn b trong `"a\u0301b"` nằm ở chỉ số 2. Sau NFC, b trong `"áb"` ở chỉ số 1. Hãy tìm và hiển thị trên cùng bản chuỗi hoặc lưu ánh xạ vị trí. Bài 143–150 giới hạn ASCII để tập trung vào thuật toán.

## 2 · Từ tìm trực tiếp đến bảng tiền tố

[Bài 029](practice/03.md#bài-029) thử mẫu ở mọi vị trí. Với n ký tự văn bản và m ký tự mẫu, trường hợp xấu cần O(nm) phép so sánh. Nếu mẫu gồm nhiều chữ a rồi kết thúc bằng b, một văn bản toàn a khiến chương trình so đi so lại các dãy a.

**Biên** là đoạn ngắn hơn toàn chuỗi, vừa là tiền tố vừa là hậu tố. Ví dụ “ababa” có hai biên không rỗng là “a” và “aba”. `pi[i]` lưu độ dài biên dài nhất của phần từ 0 tới i.

| i | Phần vừa đọc của ababaca | Biên dài nhất | pi[i] |
|---:|---|---|---:|
| 0 | a | rỗng | 0 |
| 1 | ab | rỗng | 0 |
| 2 | aba | a | 1 |
| 3 | abab | ab | 2 |
| 4 | ababa | aba | 3 |
| 5 | ababac | rỗng | 0 |
| 6 | ababaca | a | 1 |

Ở i = 5, thử nối c sau biên dài 3. Ký tự cần là b. Không khớp, lùi về pi[2] = 1. Vẫn cần b, lùi về pi[0] = 0. Ký tự đầu a cũng không khớp. Kết quả bằng 0.

**Vì sao lùi về pi[j−1]?** Nếu j ký tự vừa khớp, mọi phần ngắn hơn có thể giữ lại phải vừa nằm cuối phần đó vừa bằng đầu mẫu. Phần dài nhất như vậy chính là biên đã tính. Lùi theo chuỗi các biên sẽ xét đủ ứng viên mà không lùi con trỏ đọc văn bản.

## 3 · Tìm mọi lần xuất hiện bằng KMP

Ở [bài 144](practice/15.md#bài-144), lấy text = “ababa”, pattern = “aba”. Lập pi **cho mẫu** được [0,0,1]. Biến j là độ dài tiền tố mẫu đang khớp với cuối phần văn bản đã đọc.

| i | text[i] | j trước | j sau so sánh | Hành động |
|---:|---|---:|---:|---|
| 0 | a | 0 | 1 | Tiếp tục |
| 1 | b | 1 | 2 | Tiếp tục |
| 2 | a | 2 | 3 | Ghi vị trí 0, giữ j = 1 |
| 3 | b | 1 | 2 | Tiếp tục |
| 4 | a | 2 | 3 | Ghi vị trí 2, giữ j = 1 |

Đọc từng dòng trong vòng lặp sau khi đã xử lý mẫu rỗng.

```csharp
while (j > 0 && text[i] != pattern[j]) j = pi[j - 1];
if (text[i] == pattern[j]) j++;
if (j == pattern.Length)
{
    hits.Add(i - j + 1);
    j = pi[j - 1];
}
```

1. Khi lệch, giảm j. Ký tự text[i] vẫn chưa được tiêu thụ.
2. Khi khớp, tăng j đúng một lần.
3. Khi đã khớp m ký tự, đoạn kết thúc ở i nên bắt đầu tại i − m + 1.
4. Giữ lại biên dài nhất. Đặt j = 0 ở đây sẽ bỏ mất lần xuất hiện chồng lấn tại 2. Giữ j = m có thể truy cập ngoài mẫu ở lượt sau.

Mỗi lượt tăng j tối đa một lần. Tổng số lần giảm không vượt tổng số lần tăng. Dựng pi mất O(m), tìm mất O(n), lưu bảng và h kết quả mất O(m+h).

### Làm bài trong VS Code

Chạy `dotnet run --project Practice -- new 144`. Viết thân hàm trong `Practice/Work/B144.cs`. Có thể gọi `Solutions.B143(pattern)` để dùng bảng mẫu. Nếu đã tự làm 143, dùng `Student.B143(pattern)` để thử cả hai hàm của bạn.

Chạy `dotnet run --project Practice -- check 144`. Ngoài 5 ca đề bài, chương trình thử mọi chuỗi a/b độ dài 0–4 với mọi mẫu a/b độ dài 0–2. Có 31 × 7 = 217 cặp. [Bộ đối chứng](../Practice/QueryChecks.cs) thử từng vị trí trực tiếp. Khi FAIL, lấy dữ liệu in ra và lập lại bảng i, j.

## 4 · Chu kỳ, Z và tần suất

**Bài 145.** Biên dài b cho biết dịch chuỗi đi n − b vị trí thì phần giao vẫn khớp. Biên dài nhất cho độ dịch nhỏ nhất p. Nếu n chia hết cho p, mỗi khối dài p giống hệt khối đầu. Với “ababa”, p = 2 nhưng còn thừa một chữ a. Đáp án lặp nguyên khối là 5.

Vì sao không cần thử khối dài hơn khi p không chia hết n? Giả sử có khối lặp ngắn nhất dài d < n. Có ít nhất hai bản của nó và p ≤ d. Dịch p vẫn khớp trên toàn bản đầu, tức xoay khối d đi p vị trí cho cùng khối. Các vị trí cách nhau theo phép xoay phải bằng nhau, nên khối d cũng lặp theo ước chung lớn nhất của d và p. Tính ngắn nhất của d buộc p = d, do đó p phải chia hết n.

**Bài 146.** pi hỏi “biên nào kết thúc ở đây?”. Z hỏi “bắt đầu ở đây khớp đầu chuỗi được bao lâu?”. Với “ababa”, pi = [0,0,1,2,3], Z = [0,0,3,0,1]. Nếu [left,right) đang khớp đầu chuỗi, vị trí i trong khoảng tương ứng với i − left ở đầu chuỗi. Dùng phần đã biết tới right rồi mới so tiếp.

**Bài 147.** Khi chỉ cần khớp một hoán vị, thứ tự không còn quan trọng. Giữ 26 hiệu tần suất giữa cửa sổ và mẫu. Chỉ ghi kết quả khi đủ độ dài và cả 26 hiệu bằng 0. Mảng 26 ô chỉ áp dụng cho a..z.

## 5 · Đối xứng, cây tiền tố và tách từ

| Bài | Thông tin cần giữ | Lỗi dễ gặp |
|---|---|---|
| 148 | Tâm và bán kính đoạn đối xứng | Chỉ xét tâm tại ký tự sẽ bỏ qua “abba” |
| 149 | Nút Trie biểu diễn một tiền tố, số mục đi qua nút | Quên đếm tại gốc làm sai tiền tố rỗng |
| 150 | dp[i] là số từ ít nhất để ghép đúng i ký tự đầu | Chọn từ dài nhất ngay có thể dẫn tới ngõ cụt |

Với words = [“an”, “anh”, “an”], số lượt qua gốc, a, an đều bằng 3. Nút anh có 1. Đếm số từ **kết thúc** ở an sẽ chỉ được 2, thiếu từ anh.

Với “abc” và [“ab”, “a”, “bc”], chọn ab trước sẽ kẹt ở c. Khởi tạo dp[0] = 0, các ô khác chưa tới được. Từ mốc 0 mở mốc 1 và 2 với chi phí 1. Từ mốc 1, từ bc mở mốc 3 với chi phí 2. Mỗi cách tách hợp lệ đều có một từ cuối, nên duyệt đủ các mốc trước từ cuối và giữ chi phí nhỏ nhất là đủ.

## Tự kiểm tra

1. Vì sao không chuẩn hóa trước khi đảo ở bài 142?
2. Mẫu “aaa” khớp “aaaaa” tại những vị trí nào?
3. Muốn đếm từ khớp chính xác trong Trie, cần thêm gì?

<details><summary>Đáp án</summary>

1. Đề yêu cầu giữ nguyên cách mã hóa bên trong từng cụm.
2. 0, 1, 2. Sau mỗi lần khớp giữ j = 2.
3. Thêm bộ đếm số lần kết thúc tại từng nút, kể cả gốc nếu cho từ rỗng.

</details>

Tham khảo [StringInfo.ParseCombiningCharacters](https://learn.microsoft.com/en-us/dotnet/api/system.globalization.stringinfo.parsecombiningcharacters) và [String.Normalize](https://learn.microsoft.com/en-us/dotnet/api/system.string.normalize).
