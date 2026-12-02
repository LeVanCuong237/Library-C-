namespace Practice;

internal static partial class Bank
{
    private static void Test1(Session session)
    {
        var solve = session.Pick<Func<int, int, long>>(Solutions.B001);
        void Check(int a, int b, long answer, Action? verify = null) =>
            session.Test([a, b], answer, () => solve(a, b), verify);
        Check(2,3, 5);
        Check(int.MaxValue,1, 2147483648L);
    }

    private static void Test2(Session session)
    {
        var solve = session.Pick<Func<int, string>>(Solutions.B002);
        void Check(int seconds, string answer, Action? verify = null) =>
            session.Test([seconds], answer, () => solve(seconds), verify);
        Check(125, "2:05");
        Check(0, "0:00");
    }

    private static void Test3(Session session)
    {
        var solve = session.Pick<Func<int, bool>>(Solutions.B003);
        void Check(int n, bool answer, Action? verify = null) =>
            session.Test([n], answer, () => solve(n), verify);
        Check(-4, true);
        Check(-3, false);
    }

    private static void Test4(Session session)
    {
        var solve = session.Pick<Func<int, string>>(Solutions.B004);
        void Check(int n, string answer, Action? verify = null) =>
            session.Test([n], answer, () => solve(n), verify);
        Check(-7, "âm");
        Check(0, "không");
        Check(1, "dương");
    }

    private static void Test5(Session session)
    {
        var solve = session.Pick<Func<int, int, int, int>>(Solutions.B005);
        void Check(int a, int b, int c, int answer, Action? verify = null) =>
            session.Test([a, b, c], answer, () => solve(a, b, c), verify);
        Check(3,9,4, 9);
        Check(-4,-4,-1, -1);
    }

    private static void Test6(Session session)
    {
        var solve = session.Pick<Func<int, string>>(Solutions.B006);
        void Check(int day, string answer, Action? verify = null) =>
            session.Test([day], answer, () => solve(day), verify);
        Check(6, "nghỉ");
        Check(0, "sai");
        Check(1, "làm");
    }

    private static void Test7(Session session)
    {
        var solve = session.Pick<Func<int, bool>>(Solutions.B007);
        void Check(int year, bool answer, Action? verify = null) =>
            session.Test([year], answer, () => solve(year), verify);
        Check(2000, true);
        Check(1900, false);
        Check(2024, true);
    }

    private static void Test8(Session session)
    {
        var solve = session.Pick<Func<int, long>>(Solutions.B008);
        void Check(int n, long answer, Action? verify = null) =>
            session.Test([n], answer, () => solve(n), verify);
        Check(12, 34);
        Check(10, 30);
        Check(0, 0);
    }

    private static void Test9(Session session)
    {
        var solve = session.Pick<Func<int, int, int, bool>>(Solutions.B009);
        void Check(int a, int b, int c, bool answer, Action? verify = null) =>
            session.Test([a, b, c], answer, () => solve(a, b, c), verify);
        Check(3,4,5, true);
        Check(1,2,3, false);
    }

    private static void Test10(Session session)
    {
        var solve = session.Pick<Func<string, int>>(Solutions.B010);
        void Check(string text, int answer, Action? verify = null) =>
            session.Test([text], answer, () => solve(text), verify);
        Check(" 42 ", 42);
        Check("abc", -1);
        Check("101", -1);
    }
}
