namespace Practice;

public static partial class Solutions
{
    // B121 · Đếm cặp chỉ số i < j có a[i] + a[j] ≤ limit. Mảng chưa sắp, các phần tử trùng vẫn tính theo vị trí. Dùng hai con trỏ sau khi sắp xếp.
    public static long B121(int[] a, int limit)
    {
        var sorted = (int[])a.Clone();
        Array.Sort(sorted);
        int left = 0, right = sorted.Length - 1;
        long count = 0;
        while (left < right)
        {
            if ((long)sorted[left] + sorted[right] <= limit)
            {
                count += right - left;
                left++;
            }
            else right--;
        }
        return count;
    }

    // B122 · Tìm độ dài đoạn liên tiếp ngắn nhất có tổng ≥ target. Các phần tử không âm, target > 0. Thiếu đoạn trả -1.
    public static int B122(int[] a, int target)
    {
        int left = 0, best = int.MaxValue;
        long sum = 0;
        for (int right = 0; right < a.Length; right++)
        {
            sum += a[right];
            while (sum >= target)
            {
                best = Math.Min(best, right - left + 1);
                sum -= a[left++];
            }
        }
        return best == int.MaxValue ? -1 : best;
    }

    // B123 · Đếm đoạn liên tiếp không rỗng có tổng đúng target, chấp nhận số âm và số 0.
    public static long B123(int[] a, int target)
    {
        var freq = new Dictionary<long, int> { [0] = 1 };
        long prefix = 0, count = 0;
        foreach (int x in a)
        {
            prefix += x;
            count += freq.GetValueOrDefault(prefix - target);
            freq[prefix] = freq.GetValueOrDefault(prefix) + 1;
        }
        return count;
    }

    // B124 · Với từng vị trí, trả chỉ số gần nhất bên phải có giá trị lớn hơn nghiêm ngặt. Không có trả -1.
    public static int[] B124(int[] a)
    {
        var answer = new int[a.Length];
        Array.Fill(answer, -1);
        var pending = new Stack<int>();
        for (int i = 0; i < a.Length; i++)
        {
            while (pending.TryPeek(out int j) && a[j] < a[i]) answer[pending.Pop()] = i;
            pending.Push(i);
        }
        return answer;
    }

    // B125 · Trả giá trị lớn nhất của mỗi cửa sổ k phần tử liên tiếp, từ trái sang phải. k ≤ 0 hoặc k > n trả mảng rỗng.
    public static int[] B125(int[] a, int k)
    {
        if (k <= 0 || k > a.Length) return [];
        var deque = new LinkedList<int>();
        var result = new int[a.Length - k + 1];
        for (int i = 0; i < a.Length; i++)
        {
            while (deque.First != null && deque.First.Value <= i - k) deque.RemoveFirst();
            while (deque.Last != null && a[deque.Last.Value] <= a[i]) deque.RemoveLast();
            deque.AddLast(i);
            if (i >= k - 1) result[i - k + 1] = a[deque.First!.Value];
        }
        return result;
    }

    // B126 · Từ n ô bằng 0, mỗi cập nhật [l,r,v] cộng v vào đoạn đóng [l,r]. Chỉ số hợp lệ, n ≥ 0. Trả mảng sau mọi cập nhật.
    public static long[] B126(int n, int[][] updates)
    {
        var delta = new long[n + 1];
        foreach (var op in updates)
        {
            delta[op[0]] += op[2];
            delta[op[1] + 1] -= op[2];
        }
        var result = new long[n];
        long value = 0;
        for (int i = 0; i < n; i++)
        {
            value += delta[i];
            result[i] = value;
        }
        return result;
    }

    // B127 · Chia dãy kiện nặng dương theo đúng thứ tự vào tối đa days ngày, days ≥ 1. Mỗi ngày chở một đoạn, không tách kiện. Tìm tải trọng tối thiểu mỗi ngày. Rỗng trả 0.
    public static long B127(int[] weights, int days)
    {
        if (weights.Length == 0) return 0;
        long lo = weights.Max(), hi = weights.Sum(x => (long)x);
        while (lo < hi)
        {
            long mid = lo + (hi - lo) / 2;
            int used = 1;
            long load = 0;
            foreach (int weight in weights)
            {
                if (load + weight > mid) { used++; load = 0; }
                load += weight;
            }
            if (used <= days) hi = mid;
            else lo = mid + 1;
        }
        return lo;
    }

    // B128 · Chọn nhiều cuộc hẹn nhất trên một phòng. Mỗi cặp là [bắt đầu, kết thúc), bắt đầu < kết thúc. Hai hẹn tiếp giáp được phép. Trả số hẹn.
    public static int B128(int[][] slots)
    {
        int count = 0, end = int.MinValue;
        foreach (var slot in slots.OrderBy(s => s[1]))
        {
            if (slot[0] < end) continue;
            end = slot[1];
            count++;
        }
        return count;
    }

    // B129 · Với cùng quy ước khoảng như bài 128, phải nhận tất cả cuộc hẹn. Tìm số phòng ít nhất.
    public static int B129(int[][] slots)
    {
        var ends = new PriorityQueue<int, int>();
        int peak = 0;
        foreach (var slot in slots.OrderBy(s => s[0]))
        {
            while (ends.TryPeek(out int end, out _) && end <= slot[0]) ends.Dequeue();
            ends.Enqueue(slot[1], slot[1]);
            peak = Math.Max(peak, ends.Count);
        }
        return peak;
    }

    // B130 · Như bài 122 nhưng cho phép số âm. Tìm độ dài đoạn liên tiếp ngắn nhất có tổng ≥ target > 0, thiếu trả -1. Mục tiêu O(n).
    public static int B130(int[] a, int target)
    {
        var prefix = new long[a.Length + 1];
        for (int i = 0; i < a.Length; i++) prefix[i + 1] = prefix[i] + a[i];
        var deque = new LinkedList<int>();
        int best = int.MaxValue;
        for (int r = 0; r < prefix.Length; r++)
        {
            while (deque.First != null && prefix[r] - prefix[deque.First.Value] >= target)
            {
                best = Math.Min(best, r - deque.First.Value);
                deque.RemoveFirst();
            }
            while (deque.Last != null && prefix[deque.Last.Value] >= prefix[r]) deque.RemoveLast();
            deque.AddLast(r);
        }
        return best == int.MaxValue ? -1 : best;
    }
}
