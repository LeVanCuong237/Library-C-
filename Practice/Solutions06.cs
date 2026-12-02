namespace Practice;

public static partial class Solutions
{
    // B051 · Đếm số giá trị phân biệt.
    public static int B051(int[] values)
    {
        return new HashSet<int>(values).Count;
    }

    // B052 · Tìm phần tử đầu tiên gặp lại khi duyệt từ trái sang phải. Thiếu trả null.
    public static int? B052(int[] values)
    {
        var seen = new HashSet<int>();
        foreach (int x in values) if (!seen.Add(x)) return x;
        return null;
    }

    // B053 · Trả ký tự ASCII đầu tiên chỉ xuất hiện một lần, thiếu trả chuỗi rỗng.
    public static string B053(string text)
    {
        var counts = new Dictionary<char, int>();
        foreach (char c in text) counts[c] = counts.GetValueOrDefault(c) + 1;
        foreach (char c in text) if (counts[c] == 1) return c.ToString();
        return "";
    }

    // B054 · Mô phỏng hàng đợi, phục vụ tối đa n người đầu, trả những người còn chờ. n ≥ 0.
    public static string[] B054(string[] names, int n)
    {
        var queue = new Queue<string>(names);
        while (n-- > 0 && queue.Count > 0) queue.Dequeue();
        return queue.ToArray();
    }

    // B055 · Mô phỏng gõ chữ ASCII, dấu # xóa ký tự trước đó nếu có.
    public static string B055(string text)
    {
        var stack = new Stack<char>();
        foreach (char c in text)
        {
            if (c == '#') stack.TryPop(out _);
            else stack.Push(c);
        }
        return new string(stack.Reverse().ToArray());
    }

    // B056 · Kiểm tra chuỗi chỉ gồm () [] {} có lồng đúng không.
    public static bool B056(string text)
    {
        var expected = new Stack<char>();
        foreach (char c in text)
        {
            if (c == '(') expected.Push(')');
            else if (c == '[') expected.Push(']');
            else if (c == '{') expected.Push('}');
            else if (!expected.TryPop(out char close) || close != c) return false;
        }
        return expected.Count == 0;
    }

    // B057 · Tìm chỉ số đầu tiên có giá trị ≥ x trong mảng tăng không giảm. Thiếu trả Length.
    public static int B057(int[] a, int x)
    {
        int lo = 0, hi = a.Length;
        while (lo < hi)
        {
            int mid = lo + (hi - lo) / 2;
            if (a[mid] < x) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }

    // B058 · Tìm hai vị trí khác nhau có tổng bằng target, trả bool.
    public static bool B058(int[] a, int target)
    {
        var seen = new HashSet<long>();
        foreach (int x in a)
        {
            if (seen.Contains((long)target - x)) return true;
            seen.Add(x);
        }
        return false;
    }

    // B059 · Tìm tổng lớn nhất của k phần tử liên tiếp. k sai trả null.
    public static long? B059(int[] a, int k)
    {
        if (k <= 0 || k > a.Length) return null;
        long sum = a.Take(k).Sum(x => (long)x);
        long best = sum;
        for (int i = k; i < a.Length; i++)
        {
            sum += (long)a[i] - a[i-k];
            best = Math.Max(best, sum);
        }
        return best;
    }

    // B060 · Tìm độ dài đoạn con liên tiếp dài nhất không lặp ký tự ASCII.
    public static int B060(string text)
    {
        var last = new Dictionary<char, int>();
        int start = 0, best = 0;
        for (int i = 0; i < text.Length; i++)
        {
            if (last.TryGetValue(text[i], out int old)) start = Math.Max(start, old + 1);
            last[text[i]] = i;
            best = Math.Max(best, i - start + 1);
        }
        return best;
    }
}
