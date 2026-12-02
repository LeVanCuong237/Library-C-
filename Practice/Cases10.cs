namespace Practice;

internal static partial class Bank
{
    private static void Test91(Session session)
    {
        var solve = session.Pick<Func<char, char>>(GameRules.NextPlayer);
        void Check(char player, char answer, Action? verify = null) =>
            session.Test([player], answer, () => solve(player), verify);
        Check('X', 'O');
        Check('O', 'X');
    }

    private static void Test92(Session session)
    {
        var solve = session.Pick<Func<string, int, char, string>>(GameRules.Place);
        void Check(string board, int cell, char player, string answer, Action? verify = null) =>
            session.Test([board, cell, player], answer, () => solve(board, cell, player), verify);
        Check(".........",5,'X', "....X....");
        Check("....X....",5,'O', "....X....");
        Check(".........",0,'X', ".........");
    }

    private static void Test93(Session session)
    {
        var solve = session.Pick<Func<string, char>>(GameRules.Outcome);
        void Check(string board, char answer, Action? verify = null) =>
            session.Test([board], answer, () => solve(board), verify);
        Check("XOO.X...X", 'X');
        Check("XOXXOOOXX", '=');
        Check(".........", '.');
        Check("OX.OX.O.X", 'O');
    }

    private static void Test94(Session session)
    {
        var solve = session.Pick<Func<int, int, int, int, int>>(GameRules.CellIndex);
        void Check(int x, int y, int n, int size, int answer, Action? verify = null) =>
            session.Test([x, y, n, size], answer, () => solve(x, y, n, size), verify);
        Check(25,11,4,10, 6);
        Check(40,0,4,10, -1);
        Check(-1,0,4,10, -1);
    }

    private static void Test95(Session session)
    {
        var solve = session.Pick<Func<int, int, int, int, int, bool>>(GameRules.HitsCircle);
        void Check(int x, int y, int cx, int cy, int radius, bool answer, Action? verify = null) =>
            session.Test([x, y, cx, cy, radius], answer, () => solve(x, y, cx, cy, radius), verify);
        Check(3,4,0,0,5, true);
        Check(5,5,0,0,5, false);
    }

    private static void Test96(Session session)
    {
        var solve = session.Pick<Func<int, bool, int>>(GameRules.NextScore);
        void Check(int score, bool hit, int answer, Action? verify = null) =>
            session.Test([score, hit], answer, () => solve(score, hit), verify);
        Check(5,true, 7);
        Check(0,false, 0);
        Check(4,false, 3);
    }

    private static void Test97(Session session)
    {
        var solve = session.Pick<Func<long, int>>(GameRules.SecondsLeft);
        void Check(long elapsedMs, int answer, Action? verify = null) =>
            session.Test([elapsedMs], answer, () => solve(elapsedMs), verify);
        Check(1, 20);
        Check(19999, 1);
        Check(20000, 0);
    }

    private static void Test98(Session session)
    {
        var solve = session.Pick<Func<int[]?, int, bool>>(GameRules.ValidPixels);
        void Check(int[]? pixels, int n, bool answer, Action? verify = null) =>
            session.Test([pixels, n], answer, () => solve(pixels, n), verify);
        Check([0,1,2,4],2, true);
        Check([5],1, false);
        Check(null,2, false);
        Check([1],2, false);
    }

    private static void Test99(Session session)
    {
        var solve = session.Pick<Func<int[], int, int[]>>(GameRules.Mirror);
        void Check(int[] pixels, int n, int[] answer, Action? verify = null) =>
            session.Test([pixels, n], answer, () => solve(pixels, n), verify);
        Check([1,2,3,4],2, [2,1,4,3]);
        Check([4],1, [4]);
    }

    private static void Test100(Session session)
    {
        var solve = session.Pick<Func<int[], int, int, int, int[]>>(GameRules.Flood);
        void Check(int[] pixels, int n, int start, int color, int[] answer, Action? verify = null) =>
            session.Test([pixels, n, start, color], answer, () => solve(pixels, n, start, color), verify);
        Check([0,1,0,0],2,0,2, [2,1,2,2]);
        Check([1,0,0,1],2,1,3, [1,3,0,1]);
        Check([1],1,0,1, [1]);
    }
}
