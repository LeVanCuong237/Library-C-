using System.Drawing;
using LibraryCore;

var stock = new Inventory();
Check(stock.Add(null, 2) != null, "Mã null");
Check(stock.Add("   ", 2) != null, "Toàn dấu cách");
Check(stock.Add(new string('A', 25), 2) != null, "Mã quá dài");
Check(stock.Add("A", -1) != null, "Số âm");
Check(stock.Add(" A ", 0) == null, "Biên dưới");
Check(stock.Add("a", 1) != null, "Trùng mã");
Check(stock.Add("B", 9999) == null, "Biên trên");
Check(stock.Update("A", 10000) != null && stock.Total == 9999, "Lỗi giữ nguyên dữ liệu");
Check(stock.Update("C", 1) != null, "Sửa mã thiếu");
Check(stock.Update("a", 3) == null && stock.Total == 10002, "Sửa và tính tổng");
Check(stock.Search(" a ").Single() == new Part("A", 3), "Lọc");
stock.Search(null).Clear();
Check(stock.Search("").Count == 2, "Bản sao độc lập");
Check(stock.Remove("B") && !stock.Remove("B") && stock.Total == 3, "Xóa hai lần");
// Hình học thuần C#, không cần mở cửa sổ hay khởi tạo GDI+.
var wide = new Viewport(1000, 320);
Check(wide.Scale == 1 && wide.Origin == new PointF(180, 0), "Căn giữa theo chiều ngang");
var tall = new Viewport(320, 400);
Check(tall.Scale == 0.5f && tall.Origin == new PointF(0, 120), "Căn giữa theo chiều dọc");
Check(tall.ToPaper(new PointF(160, 200)) == new PointF(320, 160), "Đổi tọa độ chuột");
Check(Viewport.ClampCenter(new PointF(-5, 800)) == new PointF(110, 230), "Chặn trái và dưới");
Check(Viewport.ClampCenter(new PointF(999, -1)) == new PointF(530, 90), "Chặn phải và trên");
Check(Viewport.ClampCenter(new PointF(301, 175)) == new PointF(301, 175), "Giữ vị trí hợp lệ");
Console.WriteLine("PASS • 19/19");

static void Check(bool ok, string name)
{
    if (!ok) throw new InvalidOperationException(name);
}
