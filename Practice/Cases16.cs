namespace Practice;

internal static partial class Bank
{
    private static void Test151(Session session)
    {
        var solve = session.Pick<Func<int[], int[]>>(Solutions.B151);
        void Check(int[] a, int[] answer, Action? verify = null) =>
            session.Test([a], answer, () => solve(a), verify);
        Check([10,-5,10,2], [2,0,2,1]);
        Check([], []);
        Check([3,3], [0,0]);
        Check([int.MaxValue,int.MinValue], [1,0]);
        Check([4,1,3,2], [3,0,2,1]);
    }

    private static void Test152(Session session)
    {
        var solve = session.Pick<Func<int[][], int[][], long[]>>(Solutions.B152);
        void Check(int[][] grid, int[][] queries, long[] answer, Action? verify = null) =>
            session.Test([grid, queries], answer, () => solve(grid, queries), verify);
        Check([[1,2],[3,4]],[[0,0,1,1],[1,1,1,1]], [10,4]);
        Check([[-1,3,4]],[[0,1,0,2]], [7]);
        Check([],[], []);
        Check([[int.MaxValue],[1]],[[0,0,1,0]], [2147483648L]);
        Check([[1,2,3],[4,5,6]],[[0,1,1,2]], [16]);
    }

    private static void Test153(Session session)
    {
        var solve = session.Pick<Func<int[], int[][], int[]>>(Solutions.B153);
        void Check(int[] a, int[][] queries, int[] answer, Action? verify = null) =>
            session.Test([a, queries], answer, () => solve(a, queries), verify);
        Check([4,2,5,1,3],[[0,2],[1,4],[4,4]], [2,1,3]);
        Check([],[], []);
        Check([-3],[[0,0]], [-3]);
        Check([2,2,2],[[0,2]], [2]);
        Check([0,8,7,6,5,4],[[1,5]], [4]);
    }

    private static void Test154(Session session)
    {
        var solve = session.Pick<Func<int[], int[][], long[]>>(Solutions.B154);
        void Check(int[] a, int[][] ops, long[] answer, Action? verify = null) =>
            session.Test([a, ops], answer, () => solve(a, ops), verify);
        Check([2,1,3,4],[[1,1,3],[0,2,5],[1,1,3]], [8,13]);
        Check([7],[[0,0,-8],[1,0,0]], [-1]);
        Check([],[], []);
        Check([int.MaxValue,1],[[1,0,1]], [2147483648L]);
        Check([0,0],[[0,1,3],[0,1,-3],[1,0,1]], [0]);
        foreach (int[] data in SmallCases.Arrays(-1).Where(x => x.Length > 0))
        {
            var (commands, answers) = QueryChecks.Ranges(data, 154);
            Check(data, commands, answers);
        }
    }

    private static void Test155(Session session)
    {
        var solve = session.Pick<Func<int, int[][], long[]>>(Solutions.B155);
        void Check(int n, int[][] ops, long[] answer, Action? verify = null) =>
            session.Test([n, ops], answer, () => solve(n, ops), verify);
        Check(4,[[0,0,2,3],[0,1,3,-2],[1,0],[1,2],[1,3]], [3,1,-2]);
        Check(1,[[1,0],[0,0,0,9],[1,0]], [0,9]);
        Check(0,[], []);
        Check(2,[[0,0,0,int.MinValue],[1,0],[1,1]], [int.MinValue,0]);
        Check(3,[[0,1,2,5],[0,1,2,-5],[1,1]], [0]);
    }

    private static void Test156(Session session)
    {
        var solve = session.Pick<Func<int[], long>>(Solutions.B156);
        void Check(int[] a, long answer, Action? verify = null) =>
            session.Test([a], answer, () => solve(a), verify);
        Check([3,1,2,1], 4);
        Check([2,2,2], 0);
        Check([], 0);
        Check([4,3,2,1], 6);
        Check([int.MaxValue,0,int.MinValue], 3);
    }

    private static void Test157(Session session)
    {
        var solve = session.Pick<Func<int[], int[][], int[]>>(Solutions.B157);
        void Check(int[] counts, int[][] ops, int[] answer, Action? verify = null) =>
            session.Test([counts, ops], answer, () => solve(counts, ops), verify);
        Check([0,2,0,3],[[1,2],[1,3],[0,1,-1],[1,2]], [1,3,3]);
        Check([0,0],[[1,1]], [-1]);
        Check([],[[1,1]], [-1]);
        Check([1],[[1,0],[1,1],[1,2]], [-1,0,-1]);
        Check([int.MaxValue,1],[[1,int.MaxValue]], [0]);
        foreach (int[] data in SmallCases.Arrays(0).Where(x => x.Length > 0))
        {
            var (commands, answers) = QueryChecks.Ranks(data);
            Check(data, commands, answers);
        }
    }

    private static void Test158(Session session)
    {
        var solve = session.Pick<Func<int[], int[][], int[]>>(Solutions.B158);
        void Check(int[] a, int[][] ops, int[] answer, Action? verify = null) =>
            session.Test([a, ops], answer, () => solve(a, ops), verify);
        Check([5,1,3],[[1,0,2],[0,1,9],[1,0,2]], [1,3]);
        Check([],[], []);
        Check([2],[[0,0,-5],[1,0,0]], [-5]);
        Check([4,3,2,1],[[1,1,2],[0,2,8],[1,1,2]], [2,3]);
        Check([int.MaxValue],[[1,0,0]], [int.MaxValue]);
        foreach (int[] data in SmallCases.Arrays(-1).Where(x => x.Length > 0))
        {
            var (commands, answers) = QueryChecks.Ranges(data, 158);
            Check(data, commands, answers.Select(x => (int)x).ToArray());
        }
    }

    private static void Test159(Session session)
    {
        var solve = session.Pick<Func<int[], int[][], long[]>>(Solutions.B159);
        void Check(int[] a, int[][] updates, long[] answer, Action? verify = null) =>
            session.Test([a, updates], answer, () => solve(a, updates), verify);
        Check([3,-5,4],[[1,-1],[0,-8]], [6,4]);
        Check([-3,-2],[[1,-9]], [-3]);
        Check([],[], []);
        Check([0],[[0,4],[0,-1]], [4,-1]);
        Check([int.MaxValue,0],[[1,1]], [2147483648L]);
        foreach (int[] data in SmallCases.Arrays(-1).Where(x => x.Length > 0))
        {
            var (commands, answers) = QueryChecks.BestSums(data);
            Check(data, commands, answers);
        }
    }

    private static void Test160(Session session)
    {
        var solve = session.Pick<Func<int[], int[][], long[]>>(Solutions.B160);
        void Check(int[] a, int[][] ops, long[] answer, Action? verify = null) =>
            session.Test([a, ops], answer, () => solve(a, ops), verify);
        Check([1,2,3,4],[[0,0,3,5],[0,1,2,-2],[1,0,3],[1,1,2]], [26,11]);
        Check([1],[[0,0,0,-1],[1,0,0]], [0]);
        Check([],[], []);
        Check([0,0,0],[[0,0,2,1],[0,0,2,2],[1,2,2]], [3]);
        Check([int.MaxValue,1],[[1,0,1]], [2147483648L]);
        foreach (int[] data in SmallCases.Arrays(-1).Where(x => x.Length > 0))
        {
            var (commands, answers) = QueryChecks.Ranges(data, 160);
            Check(data, commands, answers);
        }
    }
}
