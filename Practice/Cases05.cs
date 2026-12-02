namespace Practice;

internal static partial class Bank
{
    private static void Test41(Session session)
    {
        var solve = session.Pick<Func<List<int>, int, int, List<int>>>(Solutions.B041);
        void Check(List<int> values, int start, int size, List<int> answer, Action? verify = null) =>
            session.Test([values, start, size], answer, () => solve(values, start, size), verify);
        Check([3,4,5],1,2, [4,5]);
        Check([3],1,1, []);
    }

    private static void Test42(Session session)
    {
        var solve = session.Pick<Func<List<int>, int, int>>(Solutions.B042);
        void Check(List<int> values, int limit, int answer, Action? verify = null) =>
            session.Test([values, limit], answer, () => solve(values, limit), verify);
        Check([4,8,9],7, 1);
        Check([0],0, -1);
    }

    private static void Test43(Session session)
    {
        var solve = session.Pick<Func<List<int>, List<int>>>(Solutions.B043);
        void Check(List<int> values, List<int> answer, Action? verify = null) =>
            session.Test([values], answer, () => solve(values), verify);
        Check([2,7,2], [7,2,2]);
        Check([int.MinValue,1], [1,int.MinValue]);
    }

    private static void Test44(Session session)
    {
        var solve = session.Pick<Func<List<int>, int, List<int>>>(Solutions.B044);
        void Check(List<int> values, int x, List<int> answer, Action? verify = null) =>
            session.Test([values, x], answer, () => solve(values, x), verify);
        Check([1,5],3, [1,3,5]);
        Check([2,2],2, [2,2,2]);
    }

    private static void Test45(Session session)
    {
        var solve = session.Pick<Func<List<string>, List<string>>>(Solutions.B045);
        void Check(List<string> names, List<string> answer, Action? verify = null) =>
            session.Test([names], answer, () => solve(names), verify);
        Check(["An","an","Bình"], ["An","Bình"]);
        Check([], []);
    }

    private static void Test46(Session session)
    {
        var solve = session.Pick<Func<int, int, long>>(Solutions.B046);
        void Check(int price, int quantity, long answer, Action? verify = null) =>
            session.Test([price, quantity], answer, () => solve(price, quantity), verify);
        Check(12,3, 36);
        Check(50000,50000, 2500000000L);
    }

    private static void Test47(Session session)
    {
        var solve = session.Pick<Func<List<Item>, string[]>>(Solutions.B047);
        void Check(List<Item> items, string[] answer, Action? verify = null) =>
            session.Test([items], answer, () => solve(items), verify);
        Check([new("B",5,0),new("A",2,1)], ["A"]);
        Check([], []);
    }

    private static void Test48(Session session)
    {
        var solve = session.Pick<Func<List<Item>, string>>(Solutions.B048);
        void Check(List<Item> items, string answer, Action? verify = null) =>
            session.Test([items], answer, () => solve(items), verify);
        Check([new("B",3,2),new("A",2,3)], "A");
        Check([], "");
    }

    private static void Test49(Session session)
    {
        var solve = session.Pick<Func<List<Item>, string, int, List<Item>>>(Solutions.B049);
        void Check(List<Item> items, string name, int quantity, List<Item> answer, Action? verify = null) =>
            session.Test([items, name, quantity], answer, () => solve(items, name, quantity), verify);
        Check([new("A",2,1)],"A",5, [new("A",2,5)]);
        Check([new("B",3,1)],"A",0, [new("B",3,1)]);
    }

    private static void Test50(Session session)
    {
        var solve = session.Pick<Func<List<Item>, string[]>>(Solutions.B050);
        void Check(List<Item> items, string[] answer, Action? verify = null) =>
            session.Test([items], answer, () => solve(items), verify);
        Check([new("B",1,2),new("A",2,1),new("B",3,4)], ["A=1","B=6"]);
        Check([], []);
    }
}
