namespace Practice;

internal static partial class Bank
{
    private static void Test131(Session session)
    {
        var solve = session.Pick<Func<int[], long>>(Solutions.B131);
        void Check(int[] a, long answer, Action? verify = null) =>
            session.Test([a], answer, () => solve(a), verify);
        Check([4,1,5,2], 9);
        Check([], 0);
        Check([-5,-1], 0);
        Check([5,6,5], 10);
        Check([int.MaxValue,0,1], 2147483648L);
        foreach (var a in SmallCases.Arrays(-1)) Check(a, SmallCases.NonAdjacent(a));
    }

    private static void Test132(Session session)
    {
        var solve = session.Pick<Func<int[][], int, long>>(Solutions.B132);
        void Check(int[][] items, int cap, long answer, Action? verify = null) =>
            session.Test([items, cap], answer, () => solve(items, cap), verify);
        Check([[2,3]],4, 3);
        Check([[2,3],[2,3]],4, 6);
        Check([[3,5],[2,4],[2,4]],4, 8);
        Check([],0, 0);
        Check([[1,int.MaxValue],[1,1]],2, 2147483648L);
    }

    private static void Test133(Session session)
    {
        var solve = session.Pick<Func<int[], int, int>>(Solutions.B133);
        void Check(int[] coins, int amount, int answer, Action? verify = null) =>
            session.Test([coins, amount], answer, () => solve(coins, amount), verify);
        Check([1,2],3, 2);
        Check([1,2,5],5, 4);
        Check([2],3, 0);
        Check([],0, 1);
        Check([5,2,1],5, 4);
    }

    private static void Test134(Session session)
    {
        var solve = session.Pick<Func<string, string, int>>(Solutions.B134);
        void Check(string a, string b, int answer, Action? verify = null) =>
            session.Test([a, b], answer, () => solve(a, b), verify);
        Check("abcde","ace", 3);
        Check("","a", 0);
        Check("aa","a", 1);
        Check("ab","ba", 1);
        Check("abc","ABC", 0);
    }

    private static void Test135(Session session)
    {
        var solve = session.Pick<Func<int[][], long>>(Solutions.B135);
        void Check(int[][] slots, long answer, Action? verify = null) =>
            session.Test([slots], answer, () => solve(slots), verify);
        Check([[0,2,3],[2,4,3],[0,4,9]], 9);
        Check([[1,3,5],[0,3,7],[3,5,4]], 11);
        Check([[0,1,-2]], 0);
        Check([], 0);
        Check([[0,1,int.MaxValue],[1,2,1]], 2147483648L);
    }

    private static void Test136(Session session)
    {
        var solve = session.Pick<Func<int, int[][], int[]?>>(Solutions.B136);
        void Check(int n, int[][] edges, int[]? answer, Action? verify = null) =>
            session.Test([n, edges], answer, () => solve(n, edges), verify);
        Check(4,[[0,1],[2,3]], [0,1,2,3]);
        Check(2,[[0,1],[1,0]], null);
        Check(0,[], []);
        Check(3,[[2,0],[2,0]], [1,2,0]);
        Check(1,[[0,0]], null);
    }

    private static void Test137(Session session)
    {
        var solve = session.Pick<Func<int, int[][], int[]>>(Solutions.B137);
        void Check(int n, int[][] edges, int[] answer, Action? verify = null) =>
            session.Test([n, edges], answer, () => solve(n, edges), verify);
        Check(4,[[0,1],[2,3],[1,3],[0,2]], [3,2,1,1]);
        Check(1,[[0,0]], [1]);
        Check(0,[], []);
        Check(3,[[0,1],[1,0]], [2,2]);
        Check(4,[[1,2],[0,2]], [3,2]);
    }

    private static void Test138(Session session)
    {
        var solve = session.Pick<Func<int, int[][], int, int, long>>(Solutions.B138);
        void Check(int n, int[][] edges, int start, int goal, long answer, Action? verify = null) =>
            session.Test([n, edges, start, goal], answer, () => solve(n, edges, start, goal), verify);
        Check(4,[[0,1,8],[0,2,1],[2,1,2],[1,3,10]],0,3, 13);
        Check(2,[[0,1,0],[0,1,2]],0,1, 0);
        Check(2,[[1,0,4]],0,1, -1);
        Check(1,[],0,0, 0);
        Check(3,[[0,1,int.MaxValue],[1,2,1]],0,2, 2147483648L);
    }

    private static void Test139(Session session)
    {
        var solve = session.Pick<Func<string[], int>>(Solutions.B139);
        void Check(string[] grid, int answer, Action? verify = null) =>
            session.Test([grid], answer, () => solve(grid), verify);
        Check(["k.SDG"], 6);
        Check(["SDG"], -1);
        Check(["SG"], 1);
        Check(["S#G","..."], 4);
        Check(["SkDDG"], 4);
    }

    private static void Test140(Session session)
    {
        var solve = session.Pick<Func<int[][], long>>(Solutions.B140);
        void Check(int[][] costs, long answer, Action? verify = null) =>
            session.Test([costs], answer, () => solve(costs), verify);
        Check([[0,2,8],[6,0,3],[1,5,0]], 6);
        Check([[0,1],[-1,0]], -1);
        Check([[0]], 0);
        Check([[0,0],[0,0]], 0);
        Check([[0,int.MaxValue],[1,0]], 2147483648L);
    }
}
