namespace Practice;

public static partial class Solutions
{
    // B001 · Cộng hai số nguyên, kể cả khi tổng vượt int.
    public static long B001(int a, int b)
    {
        return (long)a + b;
    }

    // B002 · Đổi số giây không âm thành phút:giây, phần giây đủ hai chữ số.
    public static string B002(int seconds)
    {
        return $"{seconds / 60}:{seconds % 60:D2}";
    }

    // B003 · Xác định số chẵn, kể cả số âm.
    public static bool B003(int n)
    {
        return n % 2 == 0;
    }

    // B004 · Phân loại số thành âm, dương hoặc không.
    public static string B004(int n)
    {
        if (n < 0) return "âm";
        if (n > 0) return "dương";
        return "không";
    }

    // B005 · Tìm lớn nhất trong ba số mà không dùng Max.
    public static int B005(int a, int b, int c)
    {
        int largest = a > b ? a : b;
        return c > largest ? c : largest;
    }

    // B006 · Đổi thứ 1..7 theo quy ước 1 là thứ Hai thành làm, nghỉ hoặc sai.
    public static string B006(int day)
    {
        return day switch
        {
            >= 1 and <= 5 => "làm",
            6 or 7 => "nghỉ",
            _ => "sai"
        };
    }

    // B007 · Kiểm tra năm nhuận theo lịch Gregory với năm dương.
    public static bool B007(int year)
    {
        return year % 400 == 0 || (year % 4 == 0 && year % 100 != 0);
    }

    // B008 · Tính phí giả lập cho n lượt không âm. 10 lượt đầu giá 3, phần vượt giá 2.
    public static long B008(int n)
    {
        return Math.Min(n, 10) * 3L + Math.Max(n - 10, 0) * 2L;
    }

    // B009 · Kiểm tra ba cạnh nguyên có tạo thành tam giác không suy biến.
    public static bool B009(int a, int b, int c)
    {
        return a > 0 && b > 0 && c > 0 && (long)a + b > c && (long)b + c > a && (long)c + a > b;
    }

    // B010 · Đọc chuỗi số nguyên từ 0 đến 100, trả -1 nếu sai hoặc ngoài khoảng.
    public static int B010(string text)
    {
        if (!int.TryParse(text, out int value)) return -1;
        return value is >= 0 and <= 100 ? value : -1;
    }
}
