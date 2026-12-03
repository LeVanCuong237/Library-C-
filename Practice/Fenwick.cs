namespace Practice;

// Chỉ số công khai từ 0. Prefix(end) tính tổng đoạn [0, end).
public sealed class Fenwick
{
    private readonly long[] _tree;
    public int Count => _tree.Length - 1;

    public Fenwick(int count)
    {
        if (count < 0 || count > 100_000) throw new ArgumentOutOfRangeException(nameof(count));
        _tree = new long[count + 1];
    }

    public void Add(int index, long delta)
    {
        if (index < 0 || index >= Count) throw new ArgumentOutOfRangeException(nameof(index));
        for (int i = index + 1; i <= Count; i += i & -i)
            _tree[i] += delta;
    }

    public long Prefix(int end)
    {
        if (end < 0 || end > Count) throw new ArgumentOutOfRangeException(nameof(end));
        long sum = 0;
        for (int i = end; i > 0; i -= i & -i)
            sum += _tree[i];
        return sum;
    }

    // Chỉ dùng khi các tần suất hiện tại không âm. Trả chỉ số từ 0.
    public int SelectRank(long k)
    {
        if (k <= 0 || k > Prefix(Count)) return -1;
        int skip = 0, step = 1;
        while (step <= Count / 2) step *= 2;
        for (; step > 0; step /= 2)
        {
            int next = skip + step;
            if (next <= Count && _tree[next] < k)
            {
                k -= _tree[next];
                skip = next;
            }
        }
        return skip;
    }
}
