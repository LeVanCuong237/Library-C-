# Đồ họa 2D trong C# Windows Forms

[Trang đầu](../README.md) · [Các control](Controls.md) · [Bài học nền tảng](Lessons.md) · [Vùng vẽ](../Demo/DrawingPaper.cs) · [Thanh công cụ](../Demo/DrawingLab.cs) · [Logic tọa độ](../Core/Viewport.cs)

Một `Button` tự nhận Click. Khi vẽ một ngôi sao bằng GDI+, bạn phải lưu vị trí, vẽ lại ngôi sao và xác định chuột có chạm nó hay không. Tab **7 Đồ họa 2D** làm đủ ba việc đó trên một control tự viết.

## Thử trong 2 phút

1. Trên Windows, chạy `dotnet run --project Demo` rồi mở tab 7. Ban đầu có một ngôi sao chuyển sắc ở giữa giấy.
2. Kéo từ một cánh sao. Quan sát tọa độ tâm thay đổi. Đổi kích thước cửa sổ, thử kéo tiếp. Bấm **Về giữa**.
3. Chọn **Elip → Chỉ viền**. Thử kéo từ giữa, sau đó từ sát viền. Chỉ thao tác thứ hai di chuyển hình.
4. Chọn **Đường Bézier**. Ô kiểu tô bị khóa vì đường hở. Đổi màu và độ dày nét từ 1 đến 12.
5. Bấm vào giấy, dùng các phím mũi tên để dịch 5 đơn vị mỗi lần. Chọn **Lưu PNG** để xuất giấy trắng, lưới và hình hiện tại ở kích thước 640 × 320.

Ứng dụng minh họa **một hình tại một thời điểm**. Đổi loại hình sẽ giữ nguyên tâm. Ảnh PNG chứa các điểm ảnh, không giữ các đối tượng để sửa tiếp. Muốn tìm thêm chữ ký hàm, mở tab **5 Tra cứu API**, chọn kiểu rồi tìm theo tên.

## 1 · Vẽ hình đầu tiên

Trong dự án Windows Forms riêng, đặt phương thức sau **bên trong lớp Form**. Nếu đã có OnPaint, ghép phần vẽ vào hàm hiện tại.

```csharp
protected override void OnPaint(PaintEventArgs e)
{
    base.OnPaint(e);
    Graphics g = e.Graphics;
    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
    var box = new RectangleF(40, 30, 160, 100);
    using var fill = new SolidBrush(Color.LightSkyBlue);
    using var border = new Pen(Color.Navy, 3f);
    g.FillEllipse(fill, box);
    g.DrawEllipse(border, box);
}
```

| Dòng | Ý nghĩa |
|---|---|
| `override OnPaint` | Chạy mỗi khi WinForms cần vẽ lại vùng control |
| `base.OnPaint(e)` | Cho lớp cha xử lý Paint |
| `e.Graphics` | Mượn bề mặt vẽ trong lần Paint hiện tại |
| `AntiAlias` | Làm mượt mép cong và đường chéo |
| `new RectangleF(40, 30, 160, 100)` | Góc trái trên (40, 30), rộng 160, cao 100. Tâm là (120, 80) |
| `SolidBrush` | Tạo cọ tô một màu |
| `Pen(..., 3f)` | Tạo bút có nét dày 3 đơn vị |
| `FillEllipse` rồi `DrawEllipse` | Tô phần trong trước, vẽ viền lên trên sau |

Đổi chiều cao thành 160 để được hình tròn. Giữ nguyên góc trái trên sẽ làm tâm dời xuống. Để giữ tâm, tính lại góc trái trên từ bán kính.

## 2 · Tọa độ và hình học

![Khung elip trên giấy 640 × 320](coordinates.svg)

Trong ví dụ Elip ở tab 7, trục X tăng về phải, Y tăng xuống dưới. Tâm (320, 160), bán kính ngang 100 và dọc 60. Khung bao bắt đầu tại (220, 100).

| Kiểu | Thành viên thường dùng | Thử nhanh |
|---|---|---|
| Point, PointF | X, Y, field tĩnh Empty | `new PointF(12.5f, 8)` lưu tọa độ có phần lẻ |
| Size, SizeF | Width, Height, IsEmpty | `new Size(640, 320)` đặt kích thước |
| Rectangle, RectangleF | X, Y, Width, Height, Left, Bottom, Contains, IntersectsWith, Inflate | `box.Contains(p)` kiểm tra điểm trong khung |
| GraphicsPath | PointCount, FillMode, Add…, CloseFigure, GetBounds, IsVisible, IsOutlineVisible | Dùng cùng một đường cho vẽ và kiểm tra chuột |
| Region | Union, Intersect, Exclude, IsVisible | Tạo vùng chọn hoặc giới hạn phần được phép vẽ |
| Matrix | Translate, Scale, RotateAt, TransformPoints, Invert | Biến đổi tọa độ và đổi ngược về hệ gốc |

Hậu tố F thường chỉ phiên bản dùng float. Khi kéo, giữ phần lẻ để tránh mất độ chính xác. Chỉ làm tròn khi hiển thị tọa độ.

### Chọn hàm cho từng hình

| Hình | Vẽ trực tiếp trên Graphics | Tạo đường trong GraphicsPath |
|---|---|---|
| Chữ nhật | DrawRectangle / FillRectangle | AddRectangle |
| Elip, hình tròn | DrawEllipse / FillEllipse | AddEllipse, dùng khung vuông cho hình tròn |
| Tam giác, ngôi sao | DrawPolygon / FillPolygon | AddPolygon với các đỉnh theo thứ tự |
| Hình quạt | DrawPie / FillPie | AddPie, có hai cạnh nối về tâm |
| Đoạn thẳng | DrawLine | AddLine |
| Cung tròn | DrawArc | AddArc, góc đầu và góc quét tính bằng độ |
| Đường Bézier | DrawBezier | AddBezier với điểm đầu, hai điểm điều khiển và điểm cuối |

Ngôi sao năm cánh dùng 10 đỉnh cách nhau 36°. Bán kính luân phiên 80 và 36. Trong `BuildPath`, góc đầu là −π/2 để cánh đầu hướng lên. `MathF.Sin` và `MathF.Cos` nhận radian. Với Bézier, đường đi qua hai đầu, hai điểm điều khiển quyết định độ cong.

## 3 · Bút, cọ, màu, chữ và ảnh

| Kiểu | Thành viên | Cách dùng |
|---|---|---|
| Graphics | DrawLine, DrawPath, FillPath, DrawImage, DrawString, Save, Restore | Vẽ lên control hoặc bitmap |
| Color | A, R, G, B, FromArgb | `Color.FromArgb(128, 0, 120, 200)` có độ đục xấp xỉ 50% |
| Pen | Color, Width, DashStyle, StartCap, EndCap, LineJoin | Tạo nét đứt, đầu mũi tên hoặc góc bo |
| Brush, SolidBrush | SolidBrush.Color | Tô màu đặc, dùng với Fill… và DrawString |
| LinearGradientBrush | LinearColors, InterpolationColors, WrapMode | Chuyển giữa các màu theo hướng |
| HatchBrush | HatchStyle, ForegroundColor, BackgroundColor | Tô bằng họa tiết, phân biệt vùng khi in đen trắng |
| TextureBrush | Image, WrapMode, Transform | Lặp một ảnh trong vùng tô |
| Pens, Brushes | Black, White, Navy… | Bút và cọ dùng chung, không sửa hoặc Dispose |
| Font, StringFormat | Size, Style, Alignment, LineAlignment | Định dạng và căn chữ trong hình |
| TextRenderer | MeasureText, DrawText | Đo và vẽ nhãn WinForms bằng GDI |
| Image, Bitmap | Width, Height, Size, Save, GetPixel, SetPixel | Bitmap cho phép thao tác từng điểm ảnh. Vẽ nhiều hình bằng Graphics.FromImage |
| Icon, SystemIcons | ToBitmap, Information, Warning | Dùng biểu tượng hệ thống hoặc chuyển thành bitmap riêng |
| ImageFormat | Png, Jpeg, Bmp | Chỉ định định dạng khi lưu |
| GraphicsState | Kết quả Graphics.Save | Truyền lại cho Restore để khôi phục phép biến đổi và vùng cắt |

### Thêm chữ và biểu tượng vào bản vẽ

Chèn cuối `DrawScene(Graphics g)` trong DrawingPaper. Chữ và ảnh cũng xuất hiện trong PNG vì hai đích dùng chung hàm vẽ.

```csharp
using var font = new Font("Segoe UI", 12f, FontStyle.Bold, GraphicsUnit.Pixel);
using var format = new StringFormat { Alignment = StringAlignment.Center };
using var icon = SystemIcons.Information.ToBitmap();
g.DrawImage(icon, new Rectangle(10, 10, 24, 24));
g.DrawString("Kho A", font, Brushes.Navy, new RectangleF(40, 10, 100, 24), format);
```

**Quy tắc sở hữu**. Dùng using với Pen, Brush, Bitmap, Font, GraphicsPath và Graphics.FromImage do bạn tạo. Giữ nguyên tài nguyên mượn như e.Graphics, Brushes.Navy, SystemIcons.Information và Font của control. Bitmap trả về từ ToBitmap là bản riêng. `Graphics.Save()` lưu trạng thái vẽ. `bitmap.Save(..., ImageFormat.Png)` mới ghi tệp.

## 4 · Từ chuột đến màn hình

| Thành viên của DrawingPaper | Vai trò |
|---|---|
| Field `_center`, `_offset`, `_dragging` | Lưu tâm, khoảng lệch từ tâm đến chỗ bấm và trạng thái kéo |
| Property `CenterPoint`, `Filled` | Cho đọc tâm, xác định có tô phần trong hay không |
| Event `PositionChanged` | Báo thanh trạng thái cập nhật tọa độ |
| Method `BuildPath()` | Dựng đường từ loại hình và tâm hiện tại |
| Method `MoveCenter(...)` | Chặn tọa độ ngoài biên, báo thay đổi rồi gọi Invalidate |
| `OnPaint` và `DrawScene` | Đổi hệ tọa độ và vẽ lại từ trạng thái đã lưu |

**Khi bấm chuột**, OnMouseDown đổi e.Location sang tọa độ giấy. IsVisible kiểm tra phần trong nếu có tô. IsOutlineVisible kiểm tra viền bằng bút có bề rộng tối thiểu 12 để dễ chọn nét mảnh. Một điểm ở góc khung elip có thể nằm trong khung nhưng ngoài elip.

**Khi kéo**, ví dụ tâm ở (320, 160), bấm tại (340, 170) thì độ lệch là (20, 10). Chuột đến (400, 200) thì tâm mới là (380, 190). Capture giữ thao tác kéo khi chuột ra ngoài control. Nhả nút hoặc mất Capture kết thúc kéo.

**Khi đổi kích thước**, Viewport chọn tỉ lệ nhỏ hơn giữa hai chiều, căn giữa giấy và giữ nguyên tỉ lệ hình. Ví dụ vùng hiển thị 320 × 400 cho tỉ lệ 0,5 và gốc giấy (0, 120). Chuột (160, 200) đổi thành (320, 160) theo công thức `(chuột − gốc giấy) / tỉ lệ`.

**Khi vẽ lại**, Invalidate yêu cầu WinForms gọi Paint sau đó. DoubleBuffered giúp giảm nhấp nháy. Nếu chỉ vẽ một lần bằng CreateGraphics trong Click, hình có thể mất khi cửa sổ cần vẽ lại.

## 5 · Bài tập có lời giải

<details><summary>1. Làm đoạn thẳng có đầu mũi tên</summary>

Ngay trước hai lệnh DrawPath, thêm đoạn sau để hai lớp nét có cùng kiểu đầu. Thử nét 4 ở giữa giấy. Nếu dùng đầu mũi tên lớn sát biên, tăng khoảng chừa trong ClampCenter.

```csharp
if (_shape == 6)
{
    edge.EndCap = LineCap.ArrowAnchor;
    pen.EndCap = LineCap.ArrowAnchor;
}
```

</details>

<details><summary>2. Tạo ngôi sao sáu cánh</summary>

Đổi độ dài mảng thành 12. Đổi bước góc thành `MathF.PI / 6`. Giữ nguyên bán kính xen kẽ. Tổng quát, n cánh cần 2n đỉnh và bước π/n.

</details>

<details><summary>3. Xoay ngôi sao 30° mà vẫn kéo đúng cánh</summary>

Trong BuildPath, thêm đoạn sau ngay trước return. Cả hàm vẽ và hàm kiểm tra chuột đều nhận cùng đường đã xoay. Ngôi sao có bán kính tối đa 80 nên vẫn nằm trong khoảng chừa hiện tại.

```csharp
if (_shape == 4)
{
    using var rotation = new Matrix();
    rotation.RotateAt(30f, _center);
    path.Transform(rotation);
}
```

</details>

## Kiểm tra sau khi sửa mã

- Thu nhỏ rồi mở rộng cửa sổ. Hình tròn phải giữ tỉ lệ.
- Kéo hình sát bốn cạnh. Hình gốc không bị cắt, nhả chuột thì dừng.
- Chuyển sang Chỉ viền. Bấm giữa hình tròn không kéo được.
- Hủy chọn màu hoặc hủy lưu. Kiểu vẽ giữ nguyên.
- Mở PNG đã lưu. Kiểm tra kích thước 640 × 320 và vị trí hình.
- Chạy `dotnet run --project Tests`. Sáu kiểm tra tọa độ độc lập với UI. Chúng không kiểm tra nội dung ảnh hay thao tác chuột.

[Microsoft Learn về GraphicsPath](https://learn.microsoft.com/en-us/dotnet/api/system.drawing.drawing2d.graphicspath) · [Graphics](https://learn.microsoft.com/en-us/dotnet/api/system.drawing.graphics)
