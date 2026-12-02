namespace Practice;

internal static partial class Bank
{
    private static void Test31(Session session)
    {
        var solve = session.Pick<Func<int, int[]>>(Solutions.B031);
        void Check(int n, int[] answer, Action? verify = null) =>
            session.Test([n], answer, () => solve(n), verify);
        Check(8, [0,8]);
        Check(0, [0,0]);
    }

    private static void Test32(Session session)
    {
        var solve = session.Pick<Func<List<int>, int?>>(Solutions.B032);
        void Check(List<int> values, int? answer, Action? verify = null) =>
            session.Test([values], answer, () => solve(values), verify);
        Check([7,4], 4);
        Check([], null);
    }

    private static void Test33(Session session)
    {
        var solve = session.Pick<Func<List<int>, int, int[], List<int>>>(Solutions.B033);
        void Check(List<int> values, int x, int[] more, List<int> answer, Action? verify = null) =>
            session.Test([values, x, more], answer, () => solve(values, x, more), verify);
        Check([1],2,[2,3], [1,2,2,3]);
        Check([],5,[], [5]);
    }

    private static void Test34(Session session)
    {
        var solve = session.Pick<Func<List<int>, int, int, List<int>>>(Solutions.B034);
        void Check(List<int> values, int i, int x, List<int> answer, Action? verify = null) =>
            session.Test([values, i, x], answer, () => solve(values, i, x), verify);
        Check([4,6],1,5, [4,5,6]);
        Check([4],1,5, [4,5]);
        Check([4],-1,5, [4]);
    }

    private static void Test35(Session session)
    {
        var solve = session.Pick<Func<List<int>, int, int, List<int>>>(Solutions.B035);
        void Check(List<int> values, int i, int x, List<int> answer, Action? verify = null) =>
            session.Test([values, i, x], answer, () => solve(values, i, x), verify);
        Check([4,6],1,5, [4,5]);
        Check([4],1,5, [4]);
    }

    private static void Test36(Session session)
    {
        var solve = session.Pick<Func<List<int>, int, List<int>>>(Solutions.B036);
        void Check(List<int> values, int x, List<int> answer, Action? verify = null) =>
            session.Test([values, x], answer, () => solve(values, x), verify);
        Check([9,1,9],9, [1,9]);
        Check([3],8, [3]);
    }

    private static void Test37(Session session)
    {
        var solve = session.Pick<Func<List<int>, int, List<int>>>(Solutions.B037);
        void Check(List<int> values, int i, List<int> answer, Action? verify = null) =>
            session.Test([values, i], answer, () => solve(values, i), verify);
        Check([9,1,9],2, [9,1]);
        Check([],0, []);
    }

    private static void Test38(Session session)
    {
        var solve = session.Pick<Func<List<int>, int, int[]>>(Solutions.B038);
        void Check(List<int> values, int x, int[] answer, Action? verify = null) =>
            session.Test([values, x], answer, () => solve(values, x), verify);
        Check([5,1,5],5, [0,2]);
        Check([],5, [-1,-1]);
    }

    private static void Test39(Session session)
    {
        var solve = session.Pick<Func<List<int>, int>>(Solutions.B039);
        void Check(List<int> values, int answer, Action? verify = null) =>
            session.Test([values], answer, () => solve(values), verify);
        Check([-2,-1,0,3], 2);
        Check([], 0);
    }

    private static void Test40(Session session)
    {
        var solve = session.Pick<Func<int, int[]>>(Solutions.B040);
        void Check(int n, int[] answer, Action? verify = null) =>
            session.Test([n], answer, () => solve(n), verify);
        Check(5, [0,5]);
        Check(0, [0,0]);
    }
}
