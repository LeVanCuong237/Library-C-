namespace LibraryCore;

public static class GameRules
{
    // B091 · Đổi lượt X sang O và ngược lại. Đầu vào chỉ có X hoặc O.
    public static char NextPlayer(char player)
    {
        return player == 'X' ? 'O' : 'X';
    }

    // B092 · Đặt quân X hoặc O ở ô 1..9 trong chuỗi 9 ký tự, dấu chấm là ô trống. Giữ nguyên nếu ô sai hoặc đã có quân.
    public static string Place(string board, int cell, char player)
    {
        if (cell < 1 || cell > 9 || board[cell-1] != '.') return board;
        char[] copy = board.ToCharArray();
        copy[cell-1] = player;
        return new string(copy);
    }

    // B093 · Tìm kết quả cờ 3×3 hợp lệ theo hàng từ trái sang phải. Trả X/O nếu thắng, = nếu hòa hoặc dấu chấm nếu còn chơi.
    public static char Outcome(string board)
    {
        int[][] lines = [[0,1,2],[3,4,5],[6,7,8],[0,3,6],[1,4,7],[2,5,8],[0,4,8],[2,4,6]];
        foreach (var line in lines)
        {
            char c = board[line[0]];
            if (c != '.' && c == board[line[1]] && c == board[line[2]]) return c;
        }
        return board.Contains('.') ? '.' : '=';
    }

    // B094 · Đổi tọa độ nguyên x,y thành chỉ số ô trên lưới vuông n×n gốc (0,0), cạnh ô size. Ngoài lưới trả -1. n và size trong 1..1000.
    public static int CellIndex(int x, int y, int n, int size)
    {
        if (x < 0 || y < 0 || x >= n * size || y >= n * size) return -1;
        return y / size * n + x / size;
    }

    // B095 · Kiểm tra điểm ở trong hoặc trên hình tròn. Tọa độ và bán kính trong ±10000, bán kính không âm.
    public static bool HitsCircle(int x, int y, int cx, int cy, int radius)
    {
        long dx = x - cx, dy = y - cy;
        return dx * dx + dy * dy <= (long)radius * radius;
    }

    // B096 · Tính điểm game. Trúng cộng 2, trượt trừ 1, điểm tối thiểu 0. Điểm đầu vào từ 0 đến 1000000.
    public static int NextScore(int score, bool hit)
    {
        return hit ? score + 2 : Math.Max(0, score - 1);
    }

    // B097 · Tính số giây còn lại của ván 20 giây từ số mili giây đã qua không âm. Làm tròn lên, hết giờ trả 0.
    public static int SecondsLeft(long elapsedMs)
    {
        if (elapsedMs >= 20000) return 0;
        return (int)((20000 - elapsedMs + 999) / 1000);
    }

    // B098 · Kiểm tra mảng màu của tranh n×n, n từ 1 đến 32. Mỗi ô phải mang mã 0..4, mảng null không hợp lệ.
    public static bool ValidPixels(int[]? pixels, int n)
    {
        return pixels != null && pixels.Length == n * n && pixels.All(c => c >= 0 && c <= 4);
    }

    // B099 · Lật ngang từng hàng tranh vuông hợp lệ theo bài 098, trả bản mới.
    public static int[] Mirror(int[] pixels, int n)
    {
        var copy = (int[])pixels.Clone();
        for (int row = 0; row < n; row++) Array.Reverse(copy, row * n, n);
        return copy;
    }

    // B100 · Tô loang trên bản sao tranh hợp lệ theo bài 098. Từ ô start hợp lệ, đổi cả vùng cùng màu nối qua bốn cạnh sang color 0..4.
    public static int[] Flood(int[] pixels, int n, int start, int color)
    {
        var copy = (int[])pixels.Clone();
        int old = copy[start];
        if (old == color) return copy;
        var queue = new Queue<int>();
        void Visit(int i)
        {
            if (copy[i] != old) return;
            copy[i] = color;
            queue.Enqueue(i);
        }
        Visit(start);
        while (queue.TryDequeue(out int i))
        {
            if (i % n > 0) Visit(i - 1);
            if (i % n < n - 1) Visit(i + 1);
            if (i >= n) Visit(i - n);
            if (i + n < copy.Length) Visit(i + n);
        }
        return copy;
    }
}
