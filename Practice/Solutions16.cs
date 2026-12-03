namespace Practice;

public static partial class Solutions
{
    // B151 · Nén tọa độ. Thay mỗi giá trị bởi hạng từ 0 trong danh sách giá trị phân biệt tăng dần. Trả hạng theo thứ tự gốc.
    public static int[] B151(int[] a)
    {
        int[] keys = a.Distinct().OrderBy(x => x).ToArray();
        return a.Select(x => Array.BinarySearch(keys, x)).ToArray();
    }

    // B152 · Tính tổng vùng chữ nhật cho từng truy vấn [r1,c1,r2,c2], tính cả hai góc. Ma trận chữ nhật tối đa 100000 ô. Không có ô thì không có truy vấn.
    public static long[] B152(int[][] grid, int[][] queries)
    {
        if (grid.Length == 0 || grid[0].Length == 0) return [];
        int h = grid.Length, w = grid[0].Length;
        var p = new long[h + 1, w + 1];
        for (int r = 0; r < h; r++)
        {
            for (int c = 0; c < w; c++)
                p[r+1,c+1] = grid[r][c] + p[r,c+1] + p[r+1,c] - p[r,c];
        }
        return queries.Select(q => p[q[2]+1,q[3]+1] - p[q[0],q[3]+1]
            - p[q[2]+1,q[1]] + p[q[0],q[1]]).ToArray();
    }

    // B153 · Mảng cố định. Trả giá trị nhỏ nhất trên từng đoạn [l,r] bằng sparse table. Mục tiêu O(1) mỗi truy vấn sau tiền xử lý.
    public static int[] B153(int[] a, int[][] queries)
    {
        int n = a.Length;
        if (n == 0) return [];
        var log = new int[n + 1];
        for (int i = 2; i <= n; i++) log[i] = log[i / 2] + 1;
        var table = new int[log[n]+1,n];
        for (int i = 0; i < n; i++) table[0,i] = a[i];
        for (int k = 1; k <= log[n]; k++)
        {
            int span = 1 << k;
            for (int i = 0; i + span <= n; i++)
                table[k,i] = Math.Min(table[k-1,i], table[k-1,i+span/2]);
        }
        int MinRange(int[] q)
        {
            int k = log[q[1] - q[0] + 1];
            return Math.Min(table[k,q[0]], table[k,q[1] - (1 << k) + 1]);
        }
        return queries.Select(MinRange).ToArray();
    }

    // B154 · Từ mảng a, [0,i,d] cộng d vào ô i, [1,l,r] hỏi tổng đoạn đóng. Trả các tổng theo thứ tự lệnh. Dùng cây Fenwick.
    public static long[] B154(int[] a, int[][] ops)
    {
        var tree = new Fenwick(a.Length);
        for (int i = 0; i < a.Length; i++) tree.Add(i, a[i]);
        var result = new List<long>();
        foreach (var op in ops)
        {
            if (op[0] == 0) tree.Add(op[1], op[2]);
            else result.Add(tree.Prefix(op[2] + 1) - tree.Prefix(op[1]));
        }
        return result.ToArray();
    }

    // B155 · Ban đầu n ô bằng 0. [0,l,r,d] cộng d trên đoạn đóng, [1,i] hỏi giá trị ô i. Kết hợp mảng hiệu và Fenwick.
    public static long[] B155(int n, int[][] ops)
    {
        var tree = new Fenwick(n);
        var result = new List<long>();
        foreach (var op in ops)
        {
            if (op[0] == 1) { result.Add(tree.Prefix(op[1] + 1)); continue; }
            tree.Add(op[1], op[3]);
            if (op[2] + 1 < n) tree.Add(op[2] + 1, -(long)op[3]);
        }
        return result.ToArray();
    }

    // B156 · Đếm nghịch thế i < j nhưng a[i] > a[j]. Dùng nén tọa độ và Fenwick. Hai phần tử bằng nhau không tạo nghịch thế.
    public static long B156(int[] a)
    {
        int[] rank = Solutions.B151(a);
        var tree = new Fenwick(a.Length);
        long result = 0;
        for (int j = 0; j < rank.Length; j++)
        {
            result += j - tree.Prefix(rank[j] + 1);
            tree.Add(rank[j], 1);
        }
        return result;
    }

    // B157 · Các ô chứa tần suất không âm. [0,i,d] cộng d, bảo đảm tần suất sau lệnh không âm. [1,k] tìm chỉ số ô chứa phần tử thứ k khi liệt kê từ trái qua phải, k đếm từ 1. Hạng sai trả -1.
    public static int[] B157(int[] counts, int[][] ops)
    {
        var tree = new Fenwick(counts.Length);
        for (int i = 0; i < counts.Length; i++) tree.Add(i, counts[i]);
        var result = new List<int>();
        foreach (var op in ops)
        {
            if (op[0] == 0) tree.Add(op[1], op[2]);
            else result.Add(tree.SelectRank(op[1]));
        }
        return result.ToArray();
    }

    // B158 · Mỗi [0,i,v] gán ô i bằng v, [1,l,r] hỏi giá trị nhỏ nhất trên đoạn đóng. Dùng cây đoạn, hỗ trợ cả tăng lẫn giảm.
    public static int[] B158(int[] a, int[][] ops)
    {
        int n = a.Length;
        var tree = new int[2 * n];
        Array.Copy(a, 0, tree, n, n);
        for (int p = n - 1; p > 0; p--) tree[p] = Math.Min(tree[2*p], tree[2*p+1]);
        var result = new List<int>();
        foreach (var op in ops)
        {
            if (op[0] == 0)
            {
                int p = n + op[1];
                tree[p] = op[2];
                while (p > 1)
                {
                    p /= 2;
                    tree[p] = Math.Min(tree[2*p], tree[2*p+1]);
                }
                continue;
            }
            int l = n + op[1], r = n + op[2] + 1, best = int.MaxValue;
            while (l < r)
            {
                if ((l & 1) == 1) best = Math.Min(best, tree[l++]);
                if ((r & 1) == 1) best = Math.Min(best, tree[--r]);
                l /= 2;
                r /= 2;
            }
            result.Add(best);
        }
        return result.ToArray();
    }

    // B159 · Sau mỗi phép gán [i,v], trả tổng lớn nhất của một đoạn liên tiếp không rỗng trên cả mảng. Không trả đáp án ban đầu. Mảng rỗng không có phép gán.
    public static long[] B159(int[] a, int[][] updates)
    {
        if (a.Length == 0) return [];
        var tree = new (long Sum, long Prefix, long Suffix, long Best)[4 * a.Length];
        void Refresh(int p, int l, int r, int index, int value)
        {
            if (l == r)
            {
                long x = index == -1 ? a[l] : value;
                tree[p] = (x, x, x, x);
                return;
            }
            int mid = (l + r) / 2;
            if (index == -1 || index <= mid) Refresh(2*p, l, mid, index, value);
            if (index == -1 || index > mid) Refresh(2*p+1, mid+1, r, index, value);
            var left = tree[2*p];
            var right = tree[2*p+1];
            tree[p] = (left.Sum + right.Sum,
                Math.Max(left.Prefix, left.Sum + right.Prefix),
                Math.Max(right.Suffix, right.Sum + left.Suffix),
                Math.Max(Math.Max(left.Best, right.Best), left.Suffix + right.Prefix));
        }
        Refresh(1, 0, a.Length - 1, -1, 0);
        var result = new List<long>();
        foreach (var op in updates)
        {
            Refresh(1, 0, a.Length - 1, op[0], op[1]);
            result.Add(tree[1].Best);
        }
        return result.ToArray();
    }

    // B160 · [0,l,r,d] cộng d vào cả đoạn đóng, |d| ≤ 100000. [1,l,r] hỏi tổng đoạn đóng. Dùng cây đoạn với cập nhật trì hoãn, giữ nguyên mảng đầu vào.
    public static long[] B160(int[] a, int[][] ops)
    {
        if (a.Length == 0) return [];
        var sum = new long[4 * a.Length];
        var lazy = new long[sum.Length];
        void Build(int p, int l, int r)
        {
            if (l == r) { sum[p] = a[l]; return; }
            int m = (l + r) / 2;
            Build(2*p, l, m);
            Build(2*p+1, m+1, r);
            sum[p] = sum[2*p] + sum[2*p+1];
        }
        void Apply(int p, int length, long delta)
        {
            sum[p] += delta * length;
            lazy[p] += delta;
        }
        long Visit(int p, int l, int r, int[] op)
        {
            if (r < op[1] || l > op[2]) return 0;
            if (op[1] <= l && r <= op[2])
            {
                if (op[0] == 0) Apply(p, r-l+1, op[3]);
                return sum[p];
            }
            int m = (l + r) / 2;
            if (lazy[p] != 0)
            {
                Apply(2*p, m-l+1, lazy[p]);
                Apply(2*p+1, r-m, lazy[p]);
                lazy[p] = 0;
            }
            long left = Visit(2*p, l, m, op);
            long right = Visit(2*p+1, m+1, r, op);
            if (op[0] == 0) sum[p] = sum[2*p] + sum[2*p+1];
            return left + right;
        }
        Build(1, 0, a.Length - 1);
        var result = new List<long>();
        foreach (var op in ops)
        {
            long part = Visit(1, 0, a.Length - 1, op);
            if (op[0] == 1) result.Add(part);
        }
        return result.ToArray();
    }
}
