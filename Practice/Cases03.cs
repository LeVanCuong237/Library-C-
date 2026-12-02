namespace Practice;

internal static partial class Bank
{
    private static void Test21(Session session)
    {
        var solve = session.Pick<Func<int[], int, int>>(Solutions.B021);
        void Check(int[] values, int target, int answer, Action? verify = null) =>
            session.Test([values, target], answer, () => solve(values, target), verify);
        Check([5,7,7],7, 1);
        Check([],7, -1);
    }

    private static void Test22(Session session)
    {
        var solve = session.Pick<Func<int[], int[]>>(Solutions.B022);
        void Check(int[] values, int[] answer, Action? verify = null) =>
            session.Test([values], answer, () => solve(values), verify);
        Check([1,4,2], [2,4,1]);
        Check([], []);
    }

    private static void Test23(Session session)
    {
        var solve = session.Pick<Func<string, int>>(Solutions.B023);
        void Check(string text, int answer, Action? verify = null) =>
            session.Test([text], answer, () => solve(text), verify);
        Check("A03", 2);
        Check("hai", 0);
    }

    private static void Test24(Session session)
    {
        var solve = session.Pick<Func<string, string>>(Solutions.B024);
        void Check(string text, string answer, Action? verify = null) =>
            session.Test([text], answer, () => solve(text), verify);
        Check("  An\tBình  ", "An Bình");
        Check("  ", "");
    }

    private static void Test25(Session session)
    {
        var solve = session.Pick<Func<string, bool>>(Solutions.B025);
        void Check(string text, bool answer, Action? verify = null) =>
            session.Test([text], answer, () => solve(text), verify);
        Check("abba", true);
        Check("Aa", false);
        Check("", true);
    }

    private static void Test26(Session session)
    {
        var solve = session.Pick<Func<string, string>>(Solutions.B026);
        void Check(string text, string answer, Action? verify = null) =>
            session.Test([text], answer, () => solve(text), verify);
        Check("a cat dog", "cat");
        Check("", "");
    }

    private static void Test27(Session session)
    {
        var solve = session.Pick<Func<int[][], long[]>>(Solutions.B027);
        void Check(int[][] rows, long[] answer, Action? verify = null) =>
            session.Test([rows], answer, () => solve(rows), verify);
        Check([[1,2],[],[4]], [3,0,4]);
        Check([], []);
    }

    private static void Test28(Session session)
    {
        var solve = session.Pick<Func<int[][], int[][]>>(Solutions.B028);
        void Check(int[][] rows, int[][] answer, Action? verify = null) =>
            session.Test([rows], answer, () => solve(rows), verify);
        Check([[1,2,3],[4,5,6]], [[1,4],[2,5],[3,6]]);
        Check([], []);
    }

    private static void Test29(Session session)
    {
        var solve = session.Pick<Func<string, string, int>>(Solutions.B029);
        void Check(string text, string pattern, int answer, Action? verify = null) =>
            session.Test([text, pattern], answer, () => solve(text, pattern), verify);
        Check("aaaa","aa", 3);
        Check("abc","", 0);
    }

    private static void Test30(Session session)
    {
        var solve = session.Pick<Func<string, string>>(Solutions.B030);
        void Check(string text, string answer, Action? verify = null) =>
            session.Test([text], answer, () => solve(text), verify);
        Check("aaabbc", "a3b2c1");
        Check("", "");
    }
}
