namespace Practice;

// Bộ đối chứng độc lập. Cố ý dùng cách duyệt đơn giản trên dữ liệu nhỏ.
internal static class SmallCases
{
    // 1 + 3 + 9 + 27 + 81 = 121 dãy. Mỗi chữ số cơ số 3 chọn một giá trị.
    internal static IEnumerable<int[]> Arrays(int low)
    {
        int total = 1;
        for (int length = 0; length <= 4; length++, total *= 3)
        {
            for (int code = 0; code < total; code++)
            {
                int rest = code;
                var a = new int[length];
                for (int i = 0; i < length; i++, rest /= 3)
                    a[i] = low + rest % 3;
                yield return a;
            }
        }
    }

    internal static long Pairs(int[] a, int limit)
    {
        long count = 0;
        for (int i = 0; i < a.Length; i++)
            for (int j = i + 1; j < a.Length; j++)
                if ((long)a[i] + a[j] <= limit) count++;
        return count;
    }

    private static IEnumerable<(int Size, long Sum)> Ranges(int[] a)
    {
        for (int left = 0; left < a.Length; left++)
        {
            long sum = 0;
            for (int right = left; right < a.Length; right++)
            {
                sum += a[right];
                yield return (right - left + 1, sum);
            }
        }
    }

    internal static long Exact(int[] a, int k) => Ranges(a).LongCount(r => r.Sum == k);
    internal static int Shortest(int[] a, int k) =>
        Ranges(a).Where(r => r.Sum >= k).Select(r => r.Size).DefaultIfEmpty(-1).Min();

    internal static long NonAdjacent(int[] a)
    {
        long best = 0;
        for (int mask = 0; mask < (1 << a.Length); mask++)
        {
            if ((mask & (mask << 1)) != 0) continue;
            long value = 0;
            for (int i = 0; i < a.Length; i++)
                if ((mask & (1 << i)) != 0) value += a[i];
            best = Math.Max(best, value);
        }
        return best;
    }
}
