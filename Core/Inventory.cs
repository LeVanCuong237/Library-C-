namespace LibraryCore;

// Mỗi dòng là một giá trị. Khi sửa, tạo bản sao bằng with.
public sealed record Part(string Code, int Quantity);

public sealed class Inventory
{
    private readonly List<Part> _parts = new(); // Chỉ lớp này được sửa danh sách gốc.
    public long Total => _parts.Sum(p => (long)p.Quantity);

    // Trả về bản sao danh sách để UI lọc/sắp xếp mà không đổi dữ liệu gốc.
    public List<Part> Search(string? term)
    {
        string key = term?.Trim() ?? "";
        return _parts.Where(p => p.Code.Contains(key, StringComparison.OrdinalIgnoreCase))
                     .OrderBy(p => p.Code, StringComparer.OrdinalIgnoreCase).ToList();
    }

    // null nghĩa là thành công. Khi có lỗi, dữ liệu giữ nguyên.
    public string? Add(string? rawCode, int quantity)
    {
        string code = rawCode?.Trim() ?? "";
        if (code.Length is < 1 or > 24) return "Mã phải dài từ 1 đến 24 ký tự.";
        if (quantity is < 0 or > 9999) return "Số lượng phải từ 0 đến 9999.";
        if (IndexOf(code) >= 0) return "Mã đã tồn tại.";
        _parts.Add(new Part(code, quantity));
        return null;
    }

    public string? Update(string code, int quantity)
    {
        int i = IndexOf(code);
        if (i < 0) return "Không tìm thấy mã.";
        if (quantity is < 0 or > 9999) return "Số lượng phải từ 0 đến 9999.";
        _parts[i] = _parts[i] with { Quantity = quantity };
        return null;
    }

    public bool Remove(string code)
    {
        int i = IndexOf(code);
        if (i < 0) return false;
        _parts.RemoveAt(i);
        return true;
    }

    private int IndexOf(string code) =>
        _parts.FindIndex(p => string.Equals(p.Code, code.Trim(), StringComparison.OrdinalIgnoreCase));
}
