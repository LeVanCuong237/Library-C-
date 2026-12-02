namespace Practice;

public static partial class Solutions
{
    // B101 · Tạo RoverState từ ô p (0..12) và năng lượng e (0..9). Trả chính đối tượng vừa tạo.
    public static RoverState B101(int p, int e)
    {
        return new RoverState(p, e);
    }

    // B102 · Đọc property Finished của robot. Hết năng lượng không quyết định thắng.
    public static bool B102(RoverState state)
    {
        return state.Finished;
    }

    // B103 · Tạo bản sao trạng thái với năng lượng tăng 1, tối đa 9. Giữ nguyên vị trí và bản gốc.
    public static RoverState B103(RoverState state)
    {
        return state with { Energy = Math.Min(9, state.Energy + 1) };
    }

    // B104 · Đếm số trạng thái khác nhau theo cả vị trí và năng lượng.
    public static int B104(List<RoverState> states)
    {
        return new HashSet<RoverState>(states).Count;
    }

    // B105 · Viết lại quy tắc ô cấm của màn này. Trong 0..12, chỉ ô 2, 7, 11 bị cấm.
    public static bool B105(int p)
    {
        return p is 2 or 7 or 11;
    }

    // B106 · Dùng tham chiếu ForwardMove. Với S hoặc J, trả khoảng cách rồi chi phí. Mã khác trả mảng rỗng.
    public static int[] B106(char code)
    {
        ForwardMove? move = code switch
        {
            'S' => new StepMove(),
            'J' => new JumpMove(),
            _ => null
        };
        if (move == null) return [];
        return [move.Distance, move.Cost];
    }

    // B107 · Qua IMove, tính trạng thái dự kiến, kể cả khi đích cấm hoặc năng lượng âm. Mã lạ trả null.
    public static RoverState? B107(RoverState state, char code)
    {
        IMove? move = RoverGame.Find(code);
        return move?.Preview(state);
    }

    // B108 · Tự kiểm tra một lệnh từ ô hợp lệ. Từ chối mã lạ, đã thắng, vượt đích, ô cấm hoặc thiếu năng lượng. Trả trạng thái mới hoặc null.
    public static RoverState? B108(RoverState state, char code)
    {
        IMove? move = RoverGame.Find(code);
        if (move == null || state.Finished) return null;
        RoverState next = move.Preview(state);
        if (next.Energy < 0 || next.Position > 12 || RoverGame.Blocked(next.Position)) return null;
        return next;
    }

    // B109 · Chơi từ đầu, bỏ qua từng lệnh bị từ chối, trả hành trình được chấp nhận.
    public static string B109(string commands)
    {
        var game = new RoverGame();
        foreach (char code in commands) game.TryMove(code);
        return game.Route;
    }

    // B110 · Tạo hai ván độc lập. Thử từng lệnh của a trên ván đầu và b trên ván sau, bỏ lệnh lỗi. Trả hai trạng thái cuối theo thứ tự.
    public static RoverState[] B110(string a, string b)
    {
        var first = new RoverGame();
        var second = new RoverGame();
        foreach (char code in a) first.TryMove(code);
        foreach (char code in b) second.TryMove(code);
        return [first.Current, second.Current];
    }
}
