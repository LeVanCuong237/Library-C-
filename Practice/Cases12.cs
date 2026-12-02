namespace Practice;

internal static partial class Bank
{
    private static void Test111(Session session)
    {
        var solve = session.Pick<Func<string, RoverState>>(Solutions.B111);
        void Check(string script, RoverState answer, Action? verify = null) =>
            session.Test([script], answer, () => solve(script), verify);
        Check("SJU", new(1,8));
        Check("JRUS", new(1,8));
        Check("UU", new(0,9));
    }

    private static void Test112(Session session)
    {
        var solve = session.Pick<Func<string, int>>(Solutions.B112);
        void Check(string script, int answer, Action? verify = null) =>
            session.Test([script], answer, () => solve(script), verify);
        Check("SSJURR", 4);
        Check("UR?", 0);
        Check("JJJJJ", 4);
    }

    private static void Test113(Session session)
    {
        var solve = session.Pick<Func<string, List<int>>>(Solutions.B113);
        void Check(string route, List<int> answer, Action? verify = null) =>
            session.Test([route], answer, () => solve(route), verify);
        Check("SSJ", [1,4]);
        Check("JJJJ", [3,6,9,12]);
        Check("", []);
    }

    private static void Test114(Session session)
    {
        var solve = session.Pick<Func<string, string>>(Solutions.B114);
        void Check(string route, string answer, Action? verify = null) =>
            session.Test([route], answer, () => solve(route), verify);
        Check("SSJ", "\"SJ\"");
        Check("", "\"\"");
    }

    private static void Test115(Session session)
    {
        var solve = session.Pick<Func<string?, RoverState?>>(Solutions.B115);
        void Check(string? json, RoverState? answer, Action? verify = null) =>
            session.Test([json], answer, () => solve(json), verify);
        Check("\"SJ\"", new(4,6));
        Check("\"SS\"", null);
        Check("[]", null);
        Check(null, null);
        Check("\"\"", new(0,9));
    }

    private static void Test116(Session session)
    {
        var solve = session.Pick<Func<string, int[]>>(Solutions.B116);
        void Check(string json, int[] answer, Action? verify = null) =>
            session.Test([json], answer, () => solve(json), verify);
        Check("\"SS\"", [0,0,3]);
        Check("\"J\"", [1,0,3]);
        Check("\"SJ\"", [1,1,4]);
        Check("{", [0,0,3]);
    }

    private static void Test117(Session session)
    {
        var solve = session.Pick<Func<string, string?>>(Solutions.B117);
        void Check(string json, string? answer, Action? verify = null) =>
            session.Test([json], answer, () => solve(json), verify);
        Check("\"JJJJ\"", "JJJ");
        Check("\"\"", "");
        Check("null", null);
    }

    private static void Test118(Session session)
    {
        var solve = session.Pick<Func<string, string>>(Solutions.B118);
        void Check(string route, string answer, Action? verify = null) =>
            session.Test([route], answer, () => solve(route), verify);
        Check("", "SJ");
        Check("S", "J");
        Check("JJJS", "");
        Check("JJJJ", "");
    }

    private static void Test119(Session session)
    {
        var solve = session.Pick<Func<string, string?>>(Solutions.B119);
        void Check(string route, string? answer, Action? verify = null) =>
            session.Test([route], answer, () => solve(route), verify);
        Check("", "JJJJ");
        Check("S", "JSSJJ");
        Check("JJJS", null);
        Check("JJJJ", "");
    }

    private static void Test120(Session session)
    {
        var solve = session.Pick<Func<string, int>>(Solutions.B120);
        void Check(string route, int answer, Action? verify = null) =>
            session.Test([route], answer, () => solve(route), verify);
        Check("", 5);
        Check("S", 2);
        Check("JJJS", 0);
        Check("JJJJ", 1);
    }
}
