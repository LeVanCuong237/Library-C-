namespace Practice;

internal static partial class Bank
{
    private static void Test141(Session session)
    {
        var solve = session.Pick<Func<string, string, bool>>(Solutions.B141);
        void Check(string a, string b, bool answer, Action? verify = null) =>
            session.Test([a, b], answer, () => solve(a, b), verify);
        Check("é","e\u0301", true);
        Check("ắ","a\u0306\u0301", true);
        Check("An","an", false);
        Check("a","á", false);
        Check("","", true);
    }

    private static void Test142(Session session)
    {
        var solve = session.Pick<Func<string, string>>(Solutions.B142);
        void Check(string text, string answer, Action? verify = null) =>
            session.Test([text], answer, () => solve(text), verify);
        Check("a\u0301b", "ba\u0301");
        Check("A😀B", "B😀A");
        Check("👩‍💻!", "!👩‍💻");
        Check("", "");
        Check("xyz", "zyx");
    }

    private static void Test143(Session session)
    {
        var solve = session.Pick<Func<string, int[]>>(Solutions.B143);
        void Check(string text, int[] answer, Action? verify = null) =>
            session.Test([text], answer, () => solve(text), verify);
        Check("ababaca", [0,0,1,2,3,0,1]);
        Check("aaaa", [0,1,2,3]);
        Check("", []);
        Check("a", [0]);
        Check("ababa", [0,0,1,2,3]);
    }

    private static void Test144(Session session)
    {
        var solve = session.Pick<Func<string, string, int[]>>(Solutions.B144);
        void Check(string text, string pattern, int[] answer, Action? verify = null) =>
            session.Test([text, pattern], answer, () => solve(text, pattern), verify);
        Check("ababa","aba", [0,2]);
        Check("aaaa","aa", [0,1,2]);
        Check("abc","", []);
        Check("","x", []);
        Check("abababaca","ababaca", [2]);
        foreach (string t in QueryChecks.Words(4))
            foreach (string p in QueryChecks.Words(2))
                Check(t, p, QueryChecks.Matches(t, p));
    }

    private static void Test145(Session session)
    {
        var solve = session.Pick<Func<string, int>>(Solutions.B145);
        void Check(string text, int answer, Action? verify = null) =>
            session.Test([text], answer, () => solve(text), verify);
        Check("abcabc", 3);
        Check("ababa", 5);
        Check("zzzz", 1);
        Check("a", 1);
        Check("", 0);
    }

    private static void Test146(Session session)
    {
        var solve = session.Pick<Func<string, int[]>>(Solutions.B146);
        void Check(string text, int[] answer, Action? verify = null) =>
            session.Test([text], answer, () => solve(text), verify);
        Check("ababa", [0,0,3,0,1]);
        Check("aaaa", [0,3,2,1]);
        Check("xyz", [0,0,0]);
        Check("", []);
        Check("a", [0]);
    }

    private static void Test147(Session session)
    {
        var solve = session.Pick<Func<string, string, int[]>>(Solutions.B147);
        void Check(string text, string pattern, int[] answer, Action? verify = null) =>
            session.Test([text, pattern], answer, () => solve(text, pattern), verify);
        Check("cbaebabacd","abc", [0,6]);
        Check("abab","ab", [0,1,2]);
        Check("aaaa","aa", [0,1,2]);
        Check("ab","abc", []);
        Check("xyz","", []);
    }

    private static void Test148(Session session)
    {
        var solve = session.Pick<Func<string, string>>(Solutions.B148);
        void Check(string text, string answer, Action? verify = null) =>
            session.Test([text], answer, () => solve(text), verify);
        Check("babad", "bab");
        Check("cbbd", "bb");
        Check("aaaa", "aaaa");
        Check("abc", "a");
        Check("", "");
    }

    private static void Test149(Session session)
    {
        var solve = session.Pick<Func<string[], string[], int[]>>(Solutions.B149);
        void Check(string[] words, string[] prefixes, int[] answer, Action? verify = null) =>
            session.Test([words, prefixes], answer, () => solve(words, prefixes), verify);
        Check(["an","anh","an"],["a","an","anh","b"], [3,3,1,0]);
        Check(["","a"],["","a"], [2,1]);
        Check([],[""], [0]);
        Check(["A"],["a"], [0]);
        Check(["abc"],[], []);
    }

    private static void Test150(Session session)
    {
        var solve = session.Pick<Func<string, string[], int>>(Solutions.B150);
        void Check(string text, string[] words, int answer, Action? verify = null) =>
            session.Test([text, words], answer, () => solve(text, words), verify);
        Check("abc",["ab","a","bc"], 2);
        Check("aaaa",["a","aa","aaa"], 2);
        Check("",[], 0);
        Check("ab",["","a"], -1);
        Check("abab",["ab"], 2);
    }
}
