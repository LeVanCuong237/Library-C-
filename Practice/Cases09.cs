namespace Practice;

internal static partial class Bank
{
    private static void Test81(Session session)
    {
        var solve = session.Pick<Func<int[], int[], int[]>>(Solutions.B081);
        void Check(int[] a, int[] b, int[] answer, Action? verify = null) =>
            session.Test([a, b], answer, () => solve(a, b), verify);
        Check([1,4],[2,4], [1,2,4,4]);
        Check([],[1], [1]);
    }

    private static void Test82(Session session)
    {
        var solve = session.Pick<Func<int[], int, int[]>>(Solutions.B082);
        void Check(int[] a, int k, int[] answer, Action? verify = null) =>
            session.Test([a, k], answer, () => solve(a, k), verify);
        Check([1,2,3],4, [3,1,2]);
        Check([1,2,3],-1, [2,3,1]);
        Check([],2, []);
    }

    private static void Test83(Session session)
    {
        var solve = session.Pick<Func<int[], int[][], long[]>>(Solutions.B083);
        void Check(int[] a, int[][] queries, long[] answer, Action? verify = null) =>
            session.Test([a, queries], answer, () => solve(a, queries), verify);
        Check([4,-1,2],[[0,2],[1,1]], [5,-1]);
        Check([],[], []);
    }

    private static void Test84(Session session)
    {
        var solve = session.Pick<Func<int[], long?>>(Solutions.B084);
        void Check(int[] a, long? answer, Action? verify = null) =>
            session.Test([a], answer, () => solve(a), verify);
        Check([-2,4,-1,3], 6);
        Check([-4,-2], -2);
        Check([], null);
    }

    private static void Test85(Session session)
    {
        var solve = session.Pick<Func<int[], int, int>>(Solutions.B085);
        void Check(int[] coins, int amount, int answer, Action? verify = null) =>
            session.Test([coins, amount], answer, () => solve(coins, amount), verify);
        Check([1,3,4],6, 2);
        Check([2],3, -1);
        Check([],0, 0);
    }

    private static void Test86(Session session)
    {
        var solve = session.Pick<Func<int[], int>>(Solutions.B086);
        void Check(int[] a, int answer, Action? verify = null) =>
            session.Test([a], answer, () => solve(a), verify);
        Check([3,1,2,2,5], 3);
        Check([2,2], 1);
        Check([], 0);
    }

    private static void Test87(Session session)
    {
        var solve = session.Pick<Func<int[][], int, int, int>>(Solutions.B087);
        void Check(int[][] edges, int start, int end, int answer, Action? verify = null) =>
            session.Test([edges, start, end], answer, () => solve(edges, start, end), verify);
        Check([[1,2],[0],[3],[]],0,3, 2);
        Check([[],[0]],0,1, -1);
        Check([[]],0,0, 0);
    }

    private static void Test88(Session session)
    {
        var solve = session.Pick<Func<int, List<string>>>(Solutions.B088);
        void Check(int n, List<string> answer, Action? verify = null) =>
            session.Test([n], answer, () => solve(n), verify);
        Check(2, ["00","01","10","11"]);
        Check(0, [""]);
    }

    private static void Test89(Session session)
    {
        var solve = session.Pick<Func<string, string, int>>(Solutions.B089);
        void Check(string a, string b, int answer, Action? verify = null) =>
            session.Test([a, b], answer, () => solve(a, b), verify);
        Check("kitten","sitting", 3);
        Check("","ab", 2);
    }

    private static void Test90(Session session)
    {
        var solve = session.Pick<Func<int[][], int[][]>>(Solutions.B090);
        void Check(int[][] ranges, int[][] answer, Action? verify = null) =>
            session.Test([ranges], answer, () => solve(ranges), verify);
        Check([[3,4],[1,3],[7,7]], [[1,4],[7,7]]);
        Check([[1,8],[2,3]], [[1,8]]);
        Check([], []);
    }
}
