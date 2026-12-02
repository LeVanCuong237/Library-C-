namespace Practice;

internal static partial class Bank
{
    private static void Test101(Session session)
    {
        var solve = session.Pick<Func<int, int, RoverState>>(Solutions.B101);
        void Check(int p, int e, RoverState answer, Action? verify = null) =>
            session.Test([p, e], answer, () => solve(p, e), verify);
        Check(0,9, new(0,9));
        Check(12,0, new(12,0));
    }

    private static void Test102(Session session)
    {
        var solve = session.Pick<Func<RoverState, bool>>(Solutions.B102);
        void Check(RoverState state, bool answer, Action? verify = null) =>
            session.Test([state], answer, () => solve(state), verify);
        Check(new(12,0), true);
        Check(new(9,0), false);
    }

    private static void Test103(Session session)
    {
        var solve = session.Pick<Func<RoverState, RoverState>>(Solutions.B103);
        void Check(RoverState state, RoverState answer, Action? verify = null) =>
            session.Test([state], answer, () => solve(state), verify);
        Check(new(4,6), new(4,7));
        Check(new(0,9), new(0,9));
    }

    private static void Test104(Session session)
    {
        var solve = session.Pick<Func<List<RoverState>, int>>(Solutions.B104);
        void Check(List<RoverState> states, int answer, Action? verify = null) =>
            session.Test([states], answer, () => solve(states), verify);
        Check([new(4,6),new(4,6),new(4,5)], 2);
        Check([], 0);
    }

    private static void Test105(Session session)
    {
        var solve = session.Pick<Func<int, bool>>(Solutions.B105);
        void Check(int p, bool answer, Action? verify = null) =>
            session.Test([p], answer, () => solve(p), verify);
        Check(2, true);
        Check(7, true);
        Check(11, true);
        Check(12, false);
    }

    private static void Test106(Session session)
    {
        var solve = session.Pick<Func<char, int[]>>(Solutions.B106);
        void Check(char code, int[] answer, Action? verify = null) =>
            session.Test([code], answer, () => solve(code), verify);
        Check('S', [1,1]);
        Check('J', [3,2]);
        Check('x', []);
    }

    private static void Test107(Session session)
    {
        var solve = session.Pick<Func<RoverState, char, RoverState?>>(Solutions.B107);
        void Check(RoverState state, char code, RoverState? answer, Action? verify = null) =>
            session.Test([state, code], answer, () => solve(state, code), verify);
        Check(new(1,1),'S', new(2,0));
        Check(new(4,1),'J', new(7,-1));
        Check(new(0,9),'s', null);
    }

    private static void Test108(Session session)
    {
        var solve = session.Pick<Func<RoverState, char, RoverState?>>(Solutions.B108);
        void Check(RoverState state, char code, RoverState? answer, Action? verify = null) =>
            session.Test([state, code], answer, () => solve(state, code), verify);
        Check(new(1,8),'S', null);
        Check(new(9,2),'J', new(12,0));
        Check(new(9,1),'J', null);
        Check(new(10,2),'J', null);
        Check(new(12,1),'S', null);
    }

    private static void Test109(Session session)
    {
        var solve = session.Pick<Func<string, string>>(Solutions.B109);
        void Check(string commands, string answer, Action? verify = null) =>
            session.Test([commands], answer, () => solve(commands), verify);
        Check("SS?J", "SJ");
        Check("JJJJS", "JJJJ");
        Check("", "");
    }

    private static void Test110(Session session)
    {
        var solve = session.Pick<Func<string, string, RoverState[]>>(Solutions.B110);
        void Check(string a, string b, RoverState[] answer, Action? verify = null) =>
            session.Test([a, b], answer, () => solve(a, b), verify);
        Check("J","S", [new(3,7),new(1,8)]);
        Check("SJ","", [new(4,6),new(0,9)]);
    }
}
