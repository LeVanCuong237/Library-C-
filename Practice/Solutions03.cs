namespace Practice;

public static partial class Solutions
{
    // B021 · Tìm chỉ số đầu tiên của target, trả -1 nếu thiếu.
    public static int B021(int[] values, int target)
    {
        for (int i = 0; i < values.Length; i++)
        {
            if (values[i] == target) return i;
        }
        return -1;
    }

    // B022 · Đảo mảng bằng cách tạo mảng mới.
    public static int[] B022(int[] values)
    {
        var copy = new int[values.Length];
        for (int i = 0; i < values.Length; i++) copy[i] = values[values.Length - 1 - i];
        return copy;
    }

    // B023 · Đếm chữ số ASCII trong chuỗi.
    public static int B023(string text)
    {
        int count = 0;
        foreach (char c in text) if (c is >= '0' and <= '9') count++;
        return count;
    }

    // B024 · Chuẩn hóa khoảng trắng thành một dấu cách giữa các từ.
    public static string B024(string text)
    {
        var words = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        return string.Join(" ", words);
    }

    // B025 · Kiểm tra chuỗi ASCII đối xứng, phân biệt hoa thường.
    public static bool B025(string text)
    {
        for (int i = 0; i < text.Length / 2; i++)
        {
            if (text[i] != text[text.Length - 1 - i]) return false;
        }
        return true;
    }

    // B026 · Trả từ dài nhất, tách bằng dấu cách, hòa chọn từ đầu. Không có từ trả chuỗi rỗng.
    public static string B026(string text)
    {
        string best = "";
        foreach (string word in text.Split(' '))
        {
            if (word.Length > best.Length) best = word;
        }
        return best;
    }

    // B027 · Tính tổng mỗi hàng của mảng răng cưa, kể cả hàng rỗng.
    public static long[] B027(int[][] rows)
    {
        var sums = new long[rows.Length];
        for (int i = 0; i < rows.Length; i++)
        {
            foreach (int x in rows[i]) sums[i] += x;
        }
        return sums;
    }

    // B028 · Đổi hàng thành cột cho ma trận chữ nhật lưu bằng mảng răng cưa.
    public static int[][] B028(int[][] rows)
    {
        if (rows.Length == 0) return [];
        var result = new int[rows[0].Length][];
        for (int c = 0; c < result.Length; c++)
        {
            result[c] = new int[rows.Length];
            for (int r = 0; r < rows.Length; r++) result[c][r] = rows[r][c];
        }
        return result;
    }

    // B029 · Đếm số lần xuất hiện của mẫu, cho phép chồng lấn, phân biệt hoa thường. Mẫu rỗng trả 0.
    public static int B029(string text, string pattern)
    {
        if (pattern.Length == 0) return 0;
        int count = 0;
        for (int i = 0; i <= text.Length - pattern.Length; i++)
        {
            if (string.CompareOrdinal(text, i, pattern, 0, pattern.Length) == 0) count++;
        }
        return count;
    }

    // B030 · Nén các nhóm chữ cái ASCII liên tiếp thành chữ và độ dài nhóm.
    public static string B030(string text)
    {
        var result = new StringBuilder();
        for (int i = 0; i < text.Length;)
        {
            int j = i + 1;
            while (j < text.Length && text[j] == text[i]) j++;
            result.Append(text[i]).Append(j - i);
            i = j;
        }
        return result.ToString();
    }
}
