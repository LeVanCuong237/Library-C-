namespace Practice;

internal static partial class Bank
{
    private static void Test51(Session session)
    {
        var solve = session.Pick<Func<int[], int>>(Solutions.B051);
        void Check(int[] values, int answer, Action? verify = null) =>
            session.Test([values], answer, () => solve(values), verify);
        Check([1,2,1], 2);
        Check([], 0);
    }

    private static void Test52(Session session)
    {
        var solve = session.Pick<Func<int[], int?>>(Solutions.B052);
        void Check(int[] values, int? answer, Action? verify = null) =>
            session.Test([values], answer, () => solve(values), verify);
        Check([1,2,2,1], 2);
        Check([0], null);
    }

    private static void Test53(Session session)
    {
        var solve = session.Pick<Func<string, string>>(Solutions.B053);
        void Check(string text, string answer, Action? verify = null) =>
            session.Test([text], answer, () => solve(text), verify);
        Check("aabcbd", "c");
        Check("aa", "");
    }

    private static void Test54(Session session)
    {
        var solve = session.Pick<Func<string[], int, string[]>>(Solutions.B054);
        void Check(string[] names, int n, string[] answer, Action? verify = null) =>
            session.Test([names, n], answer, () => solve(names, n), verify);
        Check(["An","Bình","Chi"],2, ["Chi"]);
        Check(["An"],5, []);
    }

    private static void Test55(Session session)
    {
        var solve = session.Pick<Func<string, string>>(Solutions.B055);
        void Check(string text, string answer, Action? verify = null) =>
            session.Test([text], answer, () => solve(text), verify);
        Check("ab#c", "ac");
        Check("##", "");
    }

    private static void Test56(Session session)
    {
        var solve = session.Pick<Func<string, bool>>(Solutions.B056);
        void Check(string text, bool answer, Action? verify = null) =>
            session.Test([text], answer, () => solve(text), verify);
        Check("{[()]}", true);
        Check("([)]", false);
        Check("(", false);
    }

    private static void Test57(Session session)
    {
        var solve = session.Pick<Func<int[], int, int>>(Solutions.B057);
        void Check(int[] a, int x, int answer, Action? verify = null) =>
            session.Test([a, x], answer, () => solve(a, x), verify);
        Check([1,3,3,5],3, 1);
        Check([2],7, 1);
        Check([],0, 0);
    }

    private static void Test58(Session session)
    {
        var solve = session.Pick<Func<int[], int, bool>>(Solutions.B058);
        void Check(int[] a, int target, bool answer, Action? verify = null) =>
            session.Test([a, target], answer, () => solve(a, target), verify);
        Check([3,3],6, true);
        Check([3],6, false);
    }

    private static void Test59(Session session)
    {
        var solve = session.Pick<Func<int[], int, long?>>(Solutions.B059);
        void Check(int[] a, int k, long? answer, Action? verify = null) =>
            session.Test([a, k], answer, () => solve(a, k), verify);
        Check([-5,-2,-1],2, -3);
        Check([],1, null);
    }

    private static void Test60(Session session)
    {
        var solve = session.Pick<Func<string, int>>(Solutions.B060);
        void Check(string text, int answer, Action? verify = null) =>
            session.Test([text], answer, () => solve(text), verify);
        Check("abba", 2);
        Check("abcabcbb", 3);
        Check("", 0);
    }
}
