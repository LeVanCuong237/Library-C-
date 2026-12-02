namespace Practice;

public static partial class Solutions
{
    // B111 · Bắt đầu từ ván mới. Với S hoặc J thử di chuyển, U hoàn tác, R đặt lại. Bỏ qua mã khác. Trả trạng thái cuối.
    public static RoverState B111(string script)
    {
        var game = new RoverGame();
        foreach (char c in script)
        {
            if (c == 'U') game.Undo();
            else if (c == 'R') game.Reset();
            else game.TryMove(c);
        }
        return game.Current;
    }

    // B112 · Theo lệnh bài 111, đếm số lần Changed được phát. Thuê bao phải đọc sự kiện thật.
    public static int B112(string script)
    {
        var game = new RoverGame();
        int changes = 0;
        game.Changed += (_, _) => changes++;
        foreach (char c in script)
        {
            if (c == 'U') game.Undo();
            else if (c == 'R') game.Reset();
            else game.TryMove(c);
        }
        return changes;
    }

    // B113 · Ghi lại vị trí sau mỗi sự kiện khi thử các mã di chuyển. Gỡ handler trước khi Reset kiểm tra. Không ghi vị trí ban đầu.
    public static List<int> B113(string route)
    {
        var game = new RoverGame();
        var positions = new List<int>();
        void Record(object? sender, EventArgs e) => positions.Add(game.Current.Position);
        game.Changed += Record;
        foreach (char c in route) game.TryMove(c);
        game.Changed -= Record;
        game.Reset();
        return positions;
    }

    // B114 · Thử các mã di chuyển, bỏ mã sai, trả chuỗi JSON biểu diễn hành trình còn lại.
    public static string B114(string route)
    {
        var game = new RoverGame();
        foreach (char c in route) game.TryMove(c);
        return game.SaveJson();
    }

    // B115 · Thử nạp JSON vào ván mới. Trả trạng thái nếu toàn bộ hành trình hợp lệ, ngược lại trả null.
    public static RoverState? B115(string? json)
    {
        var game = new RoverGame();
        return game.TryLoadJson(json) ? game.Current : null;
    }

    // B116 · Từ ván đã đi J, nạp JSON. Trả mảng gồm cờ thành công 1 hoặc 0, số sự kiện do nạp và vị trí cuối.
    public static int[] B116(string json)
    {
        var game = new RoverGame();
        game.TryMove('J');
        int count = 0;
        game.Changed += (_, _) => count++;
        bool ok = game.TryLoadJson(json);
        return [ok ? 1 : 0, count, game.Current.Position];
    }

    // B117 · Nạp JSON rồi Undo một lần. Trả hành trình còn lại. JSON sai trả null, ván rỗng trả chuỗi rỗng.
    public static string? B117(string json)
    {
        var game = new RoverGame();
        if (!game.TryLoadJson(json)) return null;
        game.Undo();
        return game.Route;
    }

    // B118 · Cho hành trình hợp lệ. Liệt kê lệnh có thể thực hiện ngay theo thứ tự S rồi J, không đổi ván.
    public static string B118(string route)
    {
        var game = new RoverGame();
        foreach (char c in route) game.TryMove(c);
        return (game.CanMove('S') ? "S" : "") + (game.CanMove('J') ? "J" : "");
    }

    // B119 · Cho hành trình hợp lệ. Tìm chuỗi lệnh ngắn nhất còn cần để thắng. Hòa ưu tiên S trước J từ trái sang phải. Bế tắc trả null, đã thắng trả chuỗi rỗng.
    public static string? B119(string route)
    {
        var game = new RoverGame();
        foreach (char c in route) game.TryMove(c);
        return game.ShortestRoute();
    }

    // B120 · Đếm mọi cách về đích từ hành trình hợp lệ, không cho hoàn tác trong một đường đi. Đã thắng tính là 1 cách. Dùng quay lui trên một ván.
    public static int B120(string route)
    {
        var game = new RoverGame();
        foreach (char c in route) game.TryMove(c);
        int CountPaths()
        {
            if (game.Current.Finished) return 1;
            int total = 0;
            foreach (char c in "SJ")
            {
                if (!game.TryMove(c)) continue;
                total += CountPaths();
                game.Undo();
            }
            return total;
        }
        return CountPaths();
    }
}
