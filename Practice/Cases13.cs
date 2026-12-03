namespace Practice;

internal static partial class Bank
{
    private static void Test121(Session session)
    {
        var solve = session.Pick<Func<int[], int, long>>(Solutions.B121);
        void Check(int[] a, int limit, long answer, Action? verify = null) =>
            session.Test([a, limit], answer, () => solve(a, limit), verify);
        Check([4,1,3,2],5, 4);
        Check([2,2,2],4, 3);
        Check([],0, 0);
        Check([int.MaxValue,1],int.MaxValue, 0);
        Check([-3,2,0],-1, 2);
        foreach (var a in SmallCases.Arrays(-1)) Check(a, 0, SmallCases.Pairs(a, 0));
    }

    private static void Test122(Session session)
    {
        var solve = session.Pick<Func<int[], int, int>>(Solutions.B122);
        void Check(int[] a, int target, int answer, Action? verify = null) =>
            session.Test([a, target], answer, () => solve(a, target), verify);
        Check([2,3,1,2,4,3],7, 2);
        Check([0,0,4],4, 1);
        Check([1,1],5, -1);
        Check([],1, -1);
        Check([1500000000,1500000000],2000000000, 2);
        foreach (var a in SmallCases.Arrays(0)) Check(a, 2, SmallCases.Shortest(a, 2));
    }

    private static void Test123(Session session)
    {
        var solve = session.Pick<Func<int[], int, long>>(Solutions.B123);
        void Check(int[] a, int target, long answer, Action? verify = null) =>
            session.Test([a, target], answer, () => solve(a, target), verify);
        Check([1,-1,1],1, 3);
        Check([0,0,0],0, 6);
        Check([],0, 0);
        Check([2,-3],-1, 1);
        Check([int.MaxValue,1],int.MinValue, 0);
        foreach (var a in SmallCases.Arrays(-1)) Check(a, 0, SmallCases.Exact(a, 0));
    }

    private static void Test124(Session session)
    {
        var solve = session.Pick<Func<int[], int[]>>(Solutions.B124);
        void Check(int[] a, int[] answer, Action? verify = null) =>
            session.Test([a], answer, () => solve(a), verify);
        Check([2,1,3,3], [2,2,-1,-1]);
        Check([5,4,3], [-1,-1,-1]);
        Check([], []);
        Check([1,1,2], [2,2,-1]);
        Check([-2,-1], [1,-1]);
    }

    private static void Test125(Session session)
    {
        var solve = session.Pick<Func<int[], int, int[]>>(Solutions.B125);
        void Check(int[] a, int k, int[] answer, Action? verify = null) =>
            session.Test([a, k], answer, () => solve(a, k), verify);
        Check([1,3,2,5,1],3, [3,5,5]);
        Check([2,2,1],2, [2,2]);
        Check([-1,-3],1, [-1,-3]);
        Check([],1, []);
        Check([3],0, []);
    }

    private static void Test126(Session session)
    {
        var solve = session.Pick<Func<int, int[][], long[]>>(Solutions.B126);
        void Check(int n, int[][] updates, long[] answer, Action? verify = null) =>
            session.Test([n, updates], answer, () => solve(n, updates), verify);
        Check(4,[[0,2,3],[1,3,-2]], [3,1,1,-2]);
        Check(0,[], []);
        Check(2,[], [0,0]);
        Check(1,[[0,0,int.MaxValue],[0,0,1]], [2147483648L]);
        Check(3,[[2,2,5]], [0,0,5]);
    }

    private static void Test127(Session session)
    {
        var solve = session.Pick<Func<int[], int, long>>(Solutions.B127);
        void Check(int[] weights, int days, long answer, Action? verify = null) =>
            session.Test([weights, days], answer, () => solve(weights, days), verify);
        Check([3,2,2,4,1,4],3, 6);
        Check([4,2],8, 4);
        Check([],1, 0);
        Check([int.MaxValue,1],1, 2147483648L);
        Check([1,2,3,1,1],4, 3);
    }

    private static void Test128(Session session)
    {
        var solve = session.Pick<Func<int[][], int>>(Solutions.B128);
        void Check(int[][] slots, int answer, Action? verify = null) =>
            session.Test([slots], answer, () => solve(slots), verify);
        Check([[0,9],[1,3],[3,4],[5,6]], 3);
        Check([], 0);
        Check([[0,2],[0,2]], 1);
        Check([[-3,0],[0,1]], 2);
        Check([[2,4],[1,4],[4,8]], 2);
    }

    private static void Test129(Session session)
    {
        var solve = session.Pick<Func<int[][], int>>(Solutions.B129);
        void Check(int[][] slots, int answer, Action? verify = null) =>
            session.Test([slots], answer, () => solve(slots), verify);
        Check([[0,9],[1,3],[3,5]], 2);
        Check([[2,5],[2,5],[2,5]], 3);
        Check([], 0);
        Check([[3,4],[1,3]], 1);
        Check([[0,2],[1,2],[3,5],[4,7]], 2);
    }

    private static void Test130(Session session)
    {
        var solve = session.Pick<Func<int[], int, int>>(Solutions.B130);
        void Check(int[] a, int target, int answer, Action? verify = null) =>
            session.Test([a, target], answer, () => solve(a, target), verify);
        Check([1,-1,5],5, 1);
        Check([2,-1,2],3, 3);
        Check([-1,0],1, -1);
        Check([],1, -1);
        Check([84,-37,32,40,95],167, 3);
        foreach (var a in SmallCases.Arrays(-1)) Check(a, 1, SmallCases.Shortest(a, 1));
    }
}
