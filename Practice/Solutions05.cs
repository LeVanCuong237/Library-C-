namespace Practice;

public static partial class Solutions
{
    // B041 · Lấy đoạn bắt đầu ở start dài size. Trả danh sách rỗng nếu đoạn vượt biên hoặc có tham số âm.
    public static List<int> B041(List<int> values, int start, int size)
    {
        if (start < 0 || start > values.Count || size < 0 || size > values.Count - start) return [];
        return values.GetRange(start, size);
    }

    // B042 · Tìm vị trí đầu tiên có giá trị lớn hơn limit.
    public static int B042(List<int> values, int limit)
    {
        return values.FindIndex(x => x > limit);
    }

    // B043 · Sắp xếp giảm dần trên bản sao bằng Sort.
    public static List<int> B043(List<int> values)
    {
        var copy = new List<int>(values);
        copy.Sort((a, b) => b.CompareTo(a));
        return copy;
    }

    // B044 · Chèn x vào danh sách đã tăng dần bằng BinarySearch, cho phép trùng.
    public static List<int> B044(List<int> values, int x)
    {
        var copy = new List<int>(values);
        int i = copy.BinarySearch(x);
        copy.Insert(i >= 0 ? i : -(i + 1), x);
        return copy;
    }

    // B045 · Bỏ tên trùng không phân biệt hoa thường. Giữ cách viết và thứ tự xuất hiện đầu.
    public static List<string> B045(List<string> names)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var result = new List<string>();
        foreach (string name in names) if (seen.Add(name)) result.Add(name);
        return result;
    }

    // B046 · Tạo lớp Item có property tính Value từ Price và Quantity, trả giá trị của một món. Dùng kiểu Item có sẵn hoặc tự viết lại.
    public static long B046(int price, int quantity)
    {
        var item = new Item("A", price, quantity);
        return item.Value;
    }

    // B047 · Lọc các món còn hàng, trả tên theo thứ tự gốc.
    public static string[] B047(List<Item> items)
    {
        return items.Where(p => p.Quantity > 0).Select(p => p.Name).ToArray();
    }

    // B048 · Tìm món có Value cao nhất, hòa chọn tên nhỏ nhất theo Ordinal, rỗng trả chuỗi rỗng.
    public static string B048(List<Item> items)
    {
        var best = items.OrderByDescending(p => p.Value)
            .ThenBy(p => p.Name, StringComparer.Ordinal).FirstOrDefault();
        return best?.Name ?? "";
    }

    // B049 · Đổi số lượng mọi món trùng tên chính xác. Trả danh sách mới, số lượng mới không âm.
    public static List<Item> B049(List<Item> items, string name, int quantity)
    {
        return items.Select(p => p.Name == name ? p with { Quantity = quantity } : p).ToList();
    }

    // B050 · Gộp số lượng theo tên chính xác, trả các chuỗi tên=tổng theo tên tăng dần Ordinal.
    public static string[] B050(List<Item> items)
    {
        return items.GroupBy(p => p.Name)
            .OrderBy(g => g.Key, StringComparer.Ordinal)
            .Select(g => $"{g.Key}={g.Sum(p => (long)p.Quantity)}").ToArray();
    }
}
