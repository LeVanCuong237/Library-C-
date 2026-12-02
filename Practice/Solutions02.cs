namespace Practice;

public static partial class Solutions
{
    // B011 · Cộng các số từ 1 đến n, với 0 ≤ n ≤ 100000.
    public static long B011(int n)
    {
        long sum = 0;
        for (int i = 1; i <= n; i++) sum += i;
        return sum;
    }

    // B012 · Tính n giai thừa với 0 ≤ n ≤ 20.
    public static long B012(int n)
    {
        long product = 1;
        for (int i = 2; i <= n; i++) product *= i;
        return product;
    }

    // B013 · Đếm chữ số thập phân của số nguyên không âm bằng do while.
    public static int B013(int n)
    {
        int count = 0;
        do
        {
            count++;
            n /= 10;
        } while (n > 0);
        return count;
    }

    // B014 · Cộng chữ số của một số nguyên, bỏ dấu âm.
    public static int B014(int n)
    {
        long value = Math.Abs((long)n);
        int sum = 0;
        while (value > 0)
        {
            sum += (int)(value % 10);
            value /= 10;
        }
        return sum;
    }

    // B015 · Cộng số dương trước số 0 đầu tiên. Bỏ qua số âm.
    public static long B015(int[] values)
    {
        long sum = 0;
        foreach (int x in values)
        {
            if (x == 0) break;
            if (x < 0) continue;
            sum += x;
        }
        return sum;
    }

    // B016 · Tạo tam giác n dòng sao, dòng i có i dấu sao. Dùng LF giữa dòng, n từ 0 đến 50.
    public static string B016(int n)
    {
        var rows = new List<string>();
        for (int i = 1; i <= n; i++)
        {
            var line = new StringBuilder();
            for (int j = 0; j < i; j++) line.Append('*');
            rows.Add(line.ToString());
        }
        return string.Join("\n", rows);
    }

    // B017 · Tìm ước chung lớn nhất của hai số không âm, quy ước GCD(0,0) = 0.
    public static int B017(int a, int b)
    {
        while (b != 0) (a, b) = (b, a % b);
        return a;
    }

    // B018 · Kiểm tra số nguyên tố bằng cách thử ước đến căn bậc hai.
    public static bool B018(int n)
    {
        if (n < 2) return false;
        for (int d = 2; d <= n / d; d++)
        {
            if (n % d == 0) return false;
        }
        return true;
    }

    // B019 · Tính Fibonacci thứ n, F0 = 0, F1 = 1 và 0 ≤ n ≤ 90.
    public static long B019(int n)
    {
        long a = 0, b = 1;
        for (int i = 0; i < n; i++) (a, b) = (b, a + b);
        return a;
    }

    // B020 · Dùng hàm đệ quy tính lũy thừa, 0 ≤ n ≤ 10 và |x| ≤ 10. Quy ước mũ 0 trả 1.
    public static long B020(int x, int n)
    {
        long Power(int k)
        {
            if (k == 0) return 1;
            long half = Power(k / 2);
            return half * half * (k % 2 == 0 ? 1 : x);
        }
        return Power(n);
    }
}
