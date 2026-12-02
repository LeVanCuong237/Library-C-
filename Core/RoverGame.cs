using System.Text.Json;

namespace LibraryCore;

public sealed record RoverState(int Position, int Energy)
{
    public bool Finished => Position == RoverGame.Goal;
}

public interface IMove
{
    char Code { get; }
    RoverState Preview(RoverState current);
}

public abstract class ForwardMove : IMove
{
    public abstract char Code { get; }
    public abstract int Distance { get; }
    public abstract int Cost { get; }

    // Tính ứng viên. RoverGame quyết định có được dùng hay không.
    public RoverState Preview(RoverState current) =>
        new(current.Position + Distance, current.Energy - Cost);
}

public sealed class StepMove : ForwardMove
{
    public override char Code => 'S';
    public override int Distance => 1;
    public override int Cost => 1;
}

public sealed class JumpMove : ForwardMove
{
    public override char Code => 'J';
    public override int Distance => 3;
    public override int Cost => 2;
}

public sealed class RoverGame
{
    public const int Goal = 12;
    public const int InitialEnergy = 9;
    private static readonly IMove[] Moves = [new StepMove(), new JumpMove()];
    private static readonly RoverState Start = new(0, InitialEnergy);
    private readonly List<(char Code, RoverState After)> _history = new();

    public int Count => _history.Count;
    public RoverState Current => Count == 0 ? Start : _history[^1].After;
    public string Route => new string(_history.Select(entry => entry.Code).ToArray());
    public event EventHandler? Changed;

    public static bool Blocked(int position) => position is 2 or 7 or 11;
    public static IMove? Find(char code) => Moves.FirstOrDefault(move => move.Code == code);

    // Một quy tắc dùng cả khi chơi, đọc JSON và tìm đường.
    private static RoverState? Next(RoverState state, char code)
    {
        IMove? move = Find(code);
        if (move == null || state.Finished) return null;
        RoverState next = move.Preview(state);
        if (next.Position > Goal || Blocked(next.Position) || next.Energy < 0) return null;
        return next;
    }

    public bool CanMove(char code) => Next(Current, code) != null;

    public bool TryMove(char code)
    {
        RoverState? next = Next(Current, code);
        if (next == null) return false;
        _history.Add((code, next));
        Changed?.Invoke(this, EventArgs.Empty);
        return true;
    }

    public bool Undo()
    {
        if (Count == 0) return false;
        _history.RemoveAt(Count - 1);
        Changed?.Invoke(this, EventArgs.Empty);
        return true;
    }

    public void Reset()
    {
        if (Count == 0) return;
        _history.Clear();
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public string SaveJson() => JsonSerializer.Serialize(Route);

    public bool TryLoadJson(string? json)
    {
        if (json == null || json.Length > 1024) return false;
        string? route;
        try { route = JsonSerializer.Deserialize<string>(json); }
        catch (JsonException) { return false; }
        if (route == null || route.Length > Goal) return false;
        var candidate = new RoverGame();
        foreach (char code in route)
        {
            if (!candidate.TryMove(code)) return false;
        }
        if (Route == route) return true;
        _history.Clear();
        _history.AddRange(candidate._history);
        Changed?.Invoke(this, EventArgs.Empty);
        return true;
    }

    // Chuỗi rỗng = đã đến đích. null = không còn đường thắng.
    public string? ShortestRoute()
    {
        var queue = new Queue<(RoverState State, string Suffix)>();
        var seen = new HashSet<RoverState> { Current };
        queue.Enqueue((Current, ""));
        while (queue.TryDequeue(out var entry))
        {
            if (entry.State.Finished) return entry.Suffix;
            foreach (IMove move in Moves)
            {
                RoverState? next = Next(entry.State, move.Code);
                if (next != null && seen.Add(next))
                    queue.Enqueue((next, entry.Suffix + move.Code));
            }
        }
        return null;
    }
}
