namespace Practice;

public static partial class Solutions
{
    // B141 · So sánh hai chuỗi sau khi chuẩn hóa Unicode NFC. Dùng so sánh Ordinal, giữ nguyên hoa thường, dấu và khoảng trắng.
    public static bool B141(string a, string b)
    {
        string left = a.Normalize(NormalizationForm.FormC);
        string right = b.Normalize(NormalizationForm.FormC);
        return string.Equals(left, right, StringComparison.Ordinal);
    }

    // B142 · Đảo thứ tự các cụm ký tự bằng StringInfo. Giữ nguyên các đơn vị UTF-16 bên trong từng cụm, không chuẩn hóa.
    public static string B142(string text)
    {
        int[] starts = System.Globalization.StringInfo.ParseCombiningCharacters(text);
        var result = new StringBuilder(text.Length);
        int end = text.Length;
        for (int i = starts.Length - 1; i >= 0; i--)
        {
            result.Append(text, starts[i], end - starts[i]);
            end = starts[i];
        }
        return result.ToString();
    }

    // B143 · Lập bảng tiền tố pi. Với mỗi i, trả độ dài lớn nhất của tiền tố thực sự cũng là hậu tố của text từ 0 tới i. Tiền tố thực sự ngắn hơn toàn đoạn.
    public static int[] B143(string text)
    {
        var pi = new int[text.Length];
        for (int i = 1; i < text.Length; i++)
        {
            int j = pi[i - 1];
            while (j > 0 && text[i] != text[j]) j = pi[j - 1];
            if (text[i] == text[j]) j++;
            pi[i] = j;
        }
        return pi;
    }

    // B144 · Dùng KMP trả mọi chỉ số bắt đầu của pattern trong text, tăng dần, cho phép chồng lấn. Mẫu rỗng trả mảng rỗng.
    public static int[] B144(string text, string pattern)
    {
        if (pattern.Length == 0) return [];
        int[] pi = Solutions.B143(pattern);
        var hits = new List<int>();
        int j = 0;
        for (int i = 0; i < text.Length; i++)
        {
            while (j > 0 && text[i] != pattern[j]) j = pi[j - 1];
            if (text[i] == pattern[j]) j++;
            if (j == pattern.Length)
            {
                hits.Add(i - j + 1);
                j = pi[j - 1];
            }
        }
        return hits.ToArray();
    }

    // B145 · Tìm độ dài khối ngắn nhất có thể lặp nguyên lần để tạo ra cả chuỗi. Một lần cũng được. Chuỗi rỗng trả 0.
    public static int B145(string text)
    {
        int n = text.Length;
        if (n == 0) return 0;
        int p = n - Solutions.B143(text)[^1];
        return n % p == 0 ? p : n;
    }

    // B146 · Lập bảng Z. Với i > 0, Z[i] là số ký tự đầu liên tiếp của text khớp với đoạn bắt đầu tại i. Quy ước Z[0] = 0.
    public static int[] B146(string text)
    {
        var z = new int[text.Length];
        int left = 0, right = 0;
        for (int i = 1; i < text.Length; i++)
        {
            if (i < right) z[i] = Math.Min(right - i, z[i - left]);
            while (i + z[i] < text.Length && text[z[i]] == text[i + z[i]]) z[i]++;
            if (i + z[i] > right) { left = i; right = i + z[i]; }
        }
        return z;
    }

    // B147 · Tìm các vị trí bắt đầu của mọi hoán vị của pattern trong text. Chỉ dùng a..z, kể cả kết quả chồng lấn. Mẫu rỗng trả mảng rỗng.
    public static int[] B147(string text, string pattern)
    {
        int m = pattern.Length;
        if (m == 0) return [];
        var delta = new int[26];
        foreach (char c in pattern) delta[c - 'a']--;
        var result = new List<int>();
        for (int i = 0; i < text.Length; i++)
        {
            delta[text[i] - 'a']++;
            if (i >= m) delta[text[i - m] - 'a']--;
            if (i >= m - 1 && delta.All(x => x == 0)) result.Add(i - m + 1);
        }
        return result.ToArray();
    }

    // B148 · Trả đoạn liên tiếp đối xứng dài nhất. Hòa lấy đoạn bắt đầu sớm nhất. Độ dài đầu vào tối đa 3000.
    public static string B148(string text)
    {
        int start = 0, length = 0;
        void Expand(int l, int r)
        {
            while (l >= 0 && r < text.Length && text[l] == text[r])
            {
                if (r - l + 1 > length) { start = l; length = r - l + 1; }
                l--;
                r++;
            }
        }
        for (int i = 0; i < text.Length; i++)
        {
            Expand(i, i);
            Expand(i, i + 1);
        }
        return text.Substring(start, length);
    }

    // B149 · Với mỗi tiền tố, đếm số mục words bắt đầu bằng tiền tố đó. Tính cả mục trùng. Tiền tố rỗng khớp mọi mục. Dùng cây tiền tố Trie.
    public static int[] B149(string[] words, string[] prefixes)
    {
        var next = new List<Dictionary<char, int>> { new() };
        var count = new List<int> { 0 };
        foreach (string word in words)
        {
            int node = 0;
            count[0]++;
            foreach (char c in word)
            {
                if (!next[node].TryGetValue(c, out int child))
                {
                    child = next.Count;
                    next[node][c] = child;
                    next.Add(new());
                    count.Add(0);
                }
                node = child;
                count[node]++;
            }
        }
        int Match(string prefix)
        {
            int node = 0;
            foreach (char c in prefix)
            {
                if (!next[node].TryGetValue(c, out int child)) return 0;
                node = child;
            }
            return count[node];
        }
        return prefixes.Select(Match).ToArray();
    }

    // B150 · Tách text thành ít từ nhất trong words, mỗi từ dùng lại được. Bỏ từ rỗng. Không thể tách trả -1. text dài tối đa 1000, tối đa 100 từ dài tối đa 30.
    public static int B150(string text, string[] words)
    {
        var dp = Enumerable.Repeat(int.MaxValue, text.Length + 1).ToArray();
        dp[0] = 0;
        for (int i = 0; i < text.Length; i++)
        {
            if (dp[i] == int.MaxValue) continue;
            foreach (string word in words)
            {
                int end = i + word.Length;
                if (word.Length == 0 || end > text.Length) continue;
                if (string.CompareOrdinal(text, i, word, 0, word.Length) == 0)
                    dp[end] = Math.Min(dp[end], dp[i] + 1);
            }
        }
        return dp[^1] == int.MaxValue ? -1 : dp[^1];
    }
}
