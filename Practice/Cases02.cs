namespace Practice;

internal static partial class Bank
{
    private static void Test11(Session session)
    {
        var solve = session.Pick<Func<int, long>>(Solutions.B011);
        void Check(int n, long answer, Action? verify = null) =>
            session.Test([n], answer, () => solve(n), verify);
        Check(4, 10);
        Check(0, 0);
    }

    private static void Test12(Session session)
    {
        var solve = session.Pick<Func<int, long>>(Solutions.B012);
        void Check(int n, long answer, Action? verify = null) =>
            session.Test([n], answer, () => solve(n), verify);
        Check(5, 120);
        Check(0, 1);
    }

    private static void Test13(Session session)
    {
        var solve = session.Pick<Func<int, int>>(Solutions.B013);
        void Check(int n, int answer, Action? verify = null) =>
            session.Test([n], answer, () => solve(n), verify);
        Check(708, 3);
        Check(0, 1);
    }

    private static void Test14(Session session)
    {
        var solve = session.Pick<Func<int, int>>(Solutions.B014);
        void Check(int n, int answer, Action? verify = null) =>
            session.Test([n], answer, () => solve(n), verify);
        Check(-203, 5);
        Check(int.MinValue, 47);
    }

    private static void Test15(Session session)
    {
        var solve = session.Pick<Func<int[], long>>(Solutions.B015);
        void Check(int[] values, long answer, Action? verify = null) =>
            session.Test([values], answer, () => solve(values), verify);
        Check([2,-5,3,0,8], 5);
        Check([], 0);
    }

    private static void Test16(Session session)
    {
        var solve = session.Pick<Func<int, string>>(Solutions.B016);
        void Check(int n, string answer, Action? verify = null) =>
            session.Test([n], answer, () => solve(n), verify);
        Check(3, "*\n**\n***");
        Check(0, "");
    }

    private static void Test17(Session session)
    {
        var solve = session.Pick<Func<int, int, int>>(Solutions.B017);
        void Check(int a, int b, int answer, Action? verify = null) =>
            session.Test([a, b], answer, () => solve(a, b), verify);
        Check(18,12, 6);
        Check(0,0, 0);
    }

    private static void Test18(Session session)
    {
        var solve = session.Pick<Func<int, bool>>(Solutions.B018);
        void Check(int n, bool answer, Action? verify = null) =>
            session.Test([n], answer, () => solve(n), verify);
        Check(29, true);
        Check(49, false);
        Check(1, false);
    }

    private static void Test19(Session session)
    {
        var solve = session.Pick<Func<int, long>>(Solutions.B019);
        void Check(int n, long answer, Action? verify = null) =>
            session.Test([n], answer, () => solve(n), verify);
        Check(8, 21);
        Check(0, 0);
    }

    private static void Test20(Session session)
    {
        var solve = session.Pick<Func<int, int, long>>(Solutions.B020);
        void Check(int x, int n, long answer, Action? verify = null) =>
            session.Test([x, n], answer, () => solve(x, n), verify);
        Check(-2,5, -32);
        Check(0,0, 1);
    }
}
