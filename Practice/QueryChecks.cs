namespace Practice;

// Trên dãy nhỏ, cập nhật từng phần tử và duyệt trực tiếp để đối chiếu cây.
internal static class QueryChecks
{
    internal static IEnumerable<string> Words(int maxLength)
    {
        for (int n = 0; n <= maxLength; n++)
            for (int mask = 0; mask < (1 << n); mask++)
            {
                var chars = new char[n];
                for (int i = 0; i < n; i++) chars[i] = (mask & (1 << i)) == 0 ? 'a' : 'b';
                yield return new string(chars);
            }
    }

    internal static int[] Matches(string text, string pattern)
    {
        if (pattern.Length == 0) return [];
        var indices = new List<int>();
        for (int i = 0; i + pattern.Length <= text.Length; i++)
            if (text.Substring(i, pattern.Length) == pattern) indices.Add(i);
        return indices.ToArray();
    }

    private static IEnumerable<(int L, int R)> Intervals(int n)
    {
        for (int l = 0; l < n; l++)
            for (int r = l; r < n; r++) yield return (l, r);
    }

    // Cùng dạng truy vấn nhưng khác phép cập nhật và phép gộp.
    internal static (int[][] Ops, long[] Answers) Ranges(int[] a, int id)
    {
        var current = a.Select(x => (long)x).ToArray();
        var ops = new List<int[]>();
        var answers = new List<long>();
        foreach (var (l, r) in Intervals(a.Length))
        {
            int value = (l + r) % 2 == 0 ? 3 : -2;
            switch (id)
            {
                case 154:
                    ops.Add([0, r, value]);
                    current[r] += value;
                    break;
                case 158:
                    ops.Add([0, l, value]);
                    current[l] = value;
                    break;
                case 160:
                    ops.Add([0, l, r, value]);
                    for (int i = l; i <= r; i++) current[i] += value;
                    break;
                default: throw new ArgumentOutOfRangeException(nameof(id));
            }
            foreach (var (start, end) in Intervals(a.Length))
            {
                ops.Add([1, start, end]);
                long[] slice = current[start..(end + 1)];
                answers.Add(id == 158 ? slice.Min() : slice.Sum());
            }
        }
        return (ops.ToArray(), answers.ToArray());
    }

    internal static (int[][] Ops, int[] Answers) Ranks(int[] a)
    {
        var counts = (int[])a.Clone();
        var ops = new List<int[]>();
        var answers = new List<int>();
        for (int i = 0; i < counts.Length; i++)
        {
            int delta = counts[i] == 0 ? 2 : -1;
            ops.Add([0, i, delta]);
            counts[i] += delta;
            var expanded = new List<int>();
            for (int j = 0; j < counts.Length; j++)
                for (int t = 0; t < counts[j]; t++) expanded.Add(j);
            for (int k = 0; k <= expanded.Count + 1; k++)
            {
                ops.Add([1, k]);
                answers.Add(k == 0 || k > expanded.Count ? -1 : expanded[k - 1]);
            }
        }
        return (ops.ToArray(), answers.ToArray());
    }

    internal static (int[][] Ops, long[] Answers) BestSums(int[] a)
    {
        var current = a.Select(x => (long)x).ToArray();
        var ops = new List<int[]>();
        var answers = new List<long>();
        for (int i = 0; i < a.Length; i++)
        {
            int value = i % 2 == 0 ? -2 : 3;
            ops.Add([i, value]);
            current[i] = value;
            long best = long.MinValue;
            foreach (var (l, r) in Intervals(a.Length))
                best = Math.Max(best, current[l..(r + 1)].Sum());
            answers.Add(best);
        }
        return (ops.ToArray(), answers.ToArray());
    }
}
