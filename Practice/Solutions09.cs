namespace Practice;

public static partial class Solutions
{
    // B081 · Trộn hai mảng tăng không giảm thành mảng cùng thứ tự trong O(n+m). Giữ trùng.
    public static int[] B081(int[] a, int[] b)
    {
        var result = new List<int>();
        int i = 0, j = 0;
        while (i < a.Length && j < b.Length)
        {
            result.Add(a[i] <= b[j] ? a[i++] : b[j++]);
        }
        while (i < a.Length) result.Add(a[i++]);
        while (j < b.Length) result.Add(b[j++]);
        return result.ToArray();
    }

    // B082 · Xoay phải mảng k bước, k âm xoay trái. Trả bản mới.
    public static int[] B082(int[] a, int k)
    {
        int n = a.Length;
        if (n == 0) return [];
        int shift = k % n;
        if (shift < 0) shift += n;
        var result = new int[n];
        for (int i = 0; i < n; i++) result[(int)(((long)i + shift) % n)] = a[i];
        return result;
    }

    // B083 · Tính tổng từng đoạn chỉ số đóng [l,r] hợp lệ bằng tổng tiền tố. Mỗi truy vấn có đúng hai số.
    public static long[] B083(int[] a, int[][] queries)
    {
        var prefix = new long[a.Length + 1];
        for (int i = 0; i < a.Length; i++) prefix[i+1] = prefix[i] + a[i];
        return queries.Select(q => prefix[q[1]+1] - prefix[q[0]]).ToArray();
    }

    // B084 · Tìm tổng đoạn con liên tiếp không rỗng lớn nhất. Mảng rỗng trả null.
    public static long? B084(int[] a)
    {
        if (a.Length == 0) return null;
        long ending = a[0], best = ending;
        for (int i = 1; i < a.Length; i++)
        {
            ending = Math.Max((long)a[i], ending + a[i]);
            best = Math.Max(best, ending);
        }
        return best;
    }

    // B085 · Tính số đồng ít nhất để đổi amount từ 0 đến 10000. Mệnh giá dương, mỗi loại vô hạn, không đổi được trả -1.
    public static int B085(int[] coins, int amount)
    {
        var dp = Enumerable.Repeat(amount + 1, amount + 1).ToArray();
        dp[0] = 0;
        for (int v = 1; v <= amount; v++)
        {
            foreach (int coin in coins)
            {
                if (coin <= v) dp[v] = Math.Min(dp[v], dp[v-coin] + 1);
            }
        }
        return dp[amount] > amount ? -1 : dp[amount];
    }

    // B086 · Tìm độ dài dãy con tăng nghiêm ngặt, các phần tử không cần liên tiếp.
    public static int B086(int[] a)
    {
        var tails = new List<int>();
        foreach (int x in a)
        {
            int i = tails.BinarySearch(x);
            if (i < 0) i = -(i + 1);
            if (i == tails.Count) tails.Add(x);
            else tails[i] = x;
        }
        return tails.Count;
    }

    // B087 · Tìm khoảng cách ít cạnh nhất từ start đến end trên đồ thị có hướng. Mỗi hàng liệt kê các đỉnh kề. Chỉ số hợp lệ, không tới được trả -1.
    public static int B087(int[][] edges, int start, int end)
    {
        var distance = Enumerable.Repeat(-1, edges.Length).ToArray();
        var queue = new Queue<int>();
        queue.Enqueue(start);
        distance[start] = 0;
        while (queue.TryDequeue(out int u))
        {
            if (u == end) return distance[u];
            foreach (int v in edges[u])
            {
                if (distance[v] >= 0) continue;
                distance[v] = distance[u] + 1;
                queue.Enqueue(v);
            }
        }
        return -1;
    }

    // B088 · Liệt kê mọi chuỗi nhị phân dài n theo thứ tự từ điển bằng quay lui, 0 ≤ n ≤ 12.
    public static List<string> B088(int n)
    {
        var result = new List<string>();
        var bits = new char[n];
        void Visit(int i)
        {
            if (i == n) { result.Add(new string(bits)); return; }
            bits[i] = '0';
            Visit(i + 1);
            bits[i] = '1';
            Visit(i + 1);
        }
        Visit(0);
        return result;
    }

    // B089 · Tính số lần chèn, xóa hoặc thay một ký tự ít nhất để đổi chuỗi ASCII a thành b.
    public static int B089(string a, string b)
    {
        var d = new int[a.Length+1, b.Length+1];
        for (int i = 0; i <= a.Length; i++) d[i,0] = i;
        for (int j = 0; j <= b.Length; j++) d[0,j] = j;
        for (int i = 1; i <= a.Length; i++)
        {
            for (int j = 1; j <= b.Length; j++)
            {
                int cost = a[i-1] == b[j-1] ? 0 : 1;
                d[i,j] = Math.Min(d[i-1,j-1] + cost, 1 + Math.Min(d[i-1,j], d[i,j-1]));
            }
        }
        return d[a.Length,b.Length];
    }

    // B090 · Gộp các khoảng đóng giao nhau, kể cả chạm đầu mút. Mỗi hàng là [trái,phải] hợp lệ. Trả theo đầu trái tăng dần.
    public static int[][] B090(int[][] ranges)
    {
        var merged = new List<int[]>();
        foreach (var r in ranges.OrderBy(x => x[0]))
        {
            if (merged.Count == 0 || merged[^1][1] < r[0]) merged.Add(new[] { r[0], r[1] });
            else merged[^1][1] = Math.Max(merged[^1][1], r[1]);
        }
        return merged.ToArray();
    }
}
