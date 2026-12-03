namespace Practice;

public static partial class Solutions
{
    // B131 · Chọn các phần tử sao cho không có hai vị trí liền kề. Trả tổng lớn nhất, được chọn rỗng. Dùng O(1) bộ nhớ phụ.
    public static long B131(int[] a)
    {
        long older = 0, best = 0;
        foreach (int x in a)
        {
            long next = Math.Max(best, older + x);
            older = best;
            best = next;
        }
        return best;
    }

    // B132 · Ba lô 0/1. Mỗi hàng [trọng lượng dương, giá trị không âm] là một món riêng. Trả giá trị lớn nhất khi tổng trọng lượng ≤ cap, mỗi món dùng tối đa một lần. cap từ 0 đến 10000.
    public static long B132(int[][] items, int cap)
    {
        var dp = new long[cap + 1];
        foreach (var item in items)
        {
            int w = item[0], v = item[1];
            for (int c = cap; c >= w; c--) dp[c] = Math.Max(dp[c], dp[c-w] + v);
        }
        return dp[cap];
    }

    // B133 · Đếm số cách đổi amount bằng các mệnh giá nguyên dương phân biệt, mỗi loại dùng vô hạn. Đổi thứ tự không tạo cách mới. amount từ 0 đến 1000. Trả kết quả modulo 1000000007.
    public static int B133(int[] coins, int amount)
    {
        const int mod = 1_000_000_007;
        var ways = new int[amount + 1];
        ways[0] = 1;
        foreach (int coin in coins)
        {
            for (int v = coin; v <= amount; v++) ways[v] = (ways[v] + ways[v-coin]) % mod;
        }
        return ways[amount];
    }

    // B134 · Tìm độ dài dãy con chung dài nhất của hai chuỗi ASCII, phân biệt hoa thường. Dãy giữ thứ tự nhưng không cần liên tiếp. Mỗi chuỗi dài tối đa 1000.
    public static int B134(string a, string b)
    {
        var dp = new int[a.Length + 1, b.Length + 1];
        for (int i = 1; i <= a.Length; i++)
        {
            for (int j = 1; j <= b.Length; j++)
            {
                dp[i,j] = a[i-1] == b[j-1] ? dp[i-1,j-1] + 1 : Math.Max(dp[i-1,j], dp[i,j-1]);
            }
        }
        return dp[a.Length,b.Length];
    }

    // B135 · Lập lịch một phòng với các hàng [bắt đầu, kết thúc, điểm]. Khoảng như bài 128. Được bỏ mọi hẹn. Trả tổng điểm lớn nhất.
    public static long B135(int[][] slots)
    {
        var jobs = slots.OrderBy(s => s[1]).ToArray();
        var dp = new long[jobs.Length + 1];
        for (int i = 0; i < jobs.Length; i++)
        {
            int lo = 0, hi = i;
            while (lo < hi)
            {
                int mid = lo + (hi - lo) / 2;
                if (jobs[mid][1] <= jobs[i][0]) lo = mid + 1;
                else hi = mid;
            }
            dp[i+1] = Math.Max(dp[i], dp[lo] + jobs[i][2]);
        }
        return dp[^1];
    }

    // B136 · Xếp n công việc đánh số 0..n−1. Mỗi cạnh [u,v] yêu cầu u xong trước v. Trả thứ tự hợp lệ nhỏ nhất theo từ điển số. Có chu trình trả null, n = 0 trả mảng rỗng. Cho phép cạnh lặp.
    public static int[]? B136(int n, int[][] edges)
    {
        var adj = Enumerable.Range(0, n).Select(_ => new List<int>()).ToArray();
        var degree = new int[n];
        foreach (var e in edges) { adj[e[0]].Add(e[1]); degree[e[1]]++; }
        var ready = new PriorityQueue<int, int>();
        for (int i = 0; i < n; i++) if (degree[i] == 0) ready.Enqueue(i, i);
        var result = new List<int>();
        while (ready.TryDequeue(out int u, out _))
        {
            result.Add(u);
            foreach (int v in adj[u]) if (--degree[v] == 0) ready.Enqueue(v, v);
        }
        return result.Count == n ? result.ToArray() : null;
    }

    // B137 · Có n đỉnh 0..n−1, ban đầu tách rời. Sau mỗi lần thêm cạnh vô hướng [u,v], ghi số thành phần liên thông. Cho phép cạnh lặp và tự nối. Dùng tập hợp rời nhau DSU.
    public static int[] B137(int n, int[][] edges)
    {
        var parent = Enumerable.Range(0, n).ToArray();
        var size = Enumerable.Repeat(1, n).ToArray();
        int Root(int x)
        {
            while (parent[x] != x)
            {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        }
        int components = n;
        var result = new List<int>();
        foreach (var edge in edges)
        {
            int a = Root(edge[0]), b = Root(edge[1]);
            if (a != b)
            {
                if (size[a] < size[b]) (a, b) = (b, a);
                parent[b] = a;
                size[a] += size[b];
                components--;
            }
            result.Add(components);
        }
        return result.ToArray();
    }

    // B138 · Tìm chi phí nhỏ nhất từ start đến goal trong đồ thị có hướng n đỉnh, mỗi cạnh [u,v,w] có w ≥ 0. Cho phép nhiều cạnh cùng cặp. Không tới được trả -1.
    public static long B138(int n, int[][] edges, int start, int goal)
    {
        var adj = Enumerable.Range(0, n).Select(_ => new List<(int To, int Weight)>()).ToArray();
        foreach (var e in edges) adj[e[0]].Add((e[1], e[2]));
        var dist = Enumerable.Repeat(long.MaxValue, n).ToArray();
        var queue = new PriorityQueue<int, long>();
        dist[start] = 0;
        queue.Enqueue(start, 0);
        while (queue.TryDequeue(out int u, out long cost))
        {
            if (cost != dist[u]) continue;
            if (u == goal) return cost;
            foreach (var (v, w) in adj[u])
            {
                long next = cost + w;
                if (next >= dist[v]) continue;
                dist[v] = next;
                queue.Enqueue(v, next);
            }
        }
        return -1;
    }

    // B139 · Tìm số bước ít nhất trong lưới chữ nhật không rỗng, có đúng một S và một G. Đi bốn hướng, # là tường, . là nền. Lấy k một lần để qua mọi cửa D, chìa không mất. Không đến được trả -1.
    public static int B139(string[] grid)
    {
        int rows = grid.Length, cols = grid[0].Length;
        var seen = new bool[rows, cols, 2];
        var queue = new Queue<(int R, int C, int Key, int Steps)>();
        for (int r = 0; r < rows; r++)
        {
            int c = grid[r].IndexOf('S');
            if (c < 0) continue;
            seen[r,c,0] = true;
            queue.Enqueue((r, c, 0, 0));
        }
        (int, int)[] directions = [(1,0),(-1,0),(0,1),(0,-1)];
        while (queue.TryDequeue(out var p))
        {
            if (grid[p.R][p.C] == 'G') return p.Steps;
            foreach (var (dr, dc) in directions)
            {
                int r = p.R + dr, c = p.C + dc;
                if (r < 0 || c < 0 || r >= rows || c >= cols) continue;
                char tile = grid[r][c];
                if (tile == '#' || (tile == 'D' && p.Key == 0)) continue;
                int key = tile == 'k' ? 1 : p.Key;
                if (seen[r,c,key]) continue;
                seen[r,c,key] = true;
                queue.Enqueue((r, c, key, p.Steps + 1));
            }
        }
        return -1;
    }

    // B140 · Robot xuất phát ở trạm 0, phải ghé mỗi trạm khác đúng một lần rồi về 0. Ma trận chi phí có hướng vuông n×n, 1 ≤ n ≤ 15. -1 là thiếu cạnh, các phí khác không âm. Trả phí tối thiểu, thiếu chu trình trả -1, n = 1 trả 0.
    public static long B140(int[][] costs)
    {
        int n = costs.Length;
        if (n == 1) return 0;
        int full = (1 << n) - 1;
        var dp = new long[full + 1, n];
        for (int mask = 0; mask <= full; mask++)
        {
            for (int u = 0; u < n; u++) dp[mask,u] = long.MaxValue;
        }
        dp[1,0] = 0;
        for (int mask = 1; mask <= full; mask++)
        {
            for (int u = 0; u < n; u++)
            {
                if (dp[mask,u] == long.MaxValue) continue;
                for (int v = 1; v < n; v++)
                {
                    int bit = 1 << v;
                    if ((mask & bit) != 0 || costs[u][v] < 0) continue;
                    int next = mask | bit;
                    dp[next,v] = Math.Min(dp[next,v], dp[mask,u] + costs[u][v]);
                }
            }
        }
        long best = long.MaxValue;
        for (int u = 1; u < n; u++)
        {
            if (dp[full,u] != long.MaxValue && costs[u][0] >= 0)
                best = Math.Min(best, dp[full,u] + costs[u][0]);
        }
        return best == long.MaxValue ? -1 : best;
    }
}
