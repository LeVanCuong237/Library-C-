namespace Practice;

internal static partial class Bank
{
    private static void Test61(Session session)
    {
        var solve = session.Pick<Func<string, bool>>(Solutions.B061);
        void Check(string dir, bool answer, Action? verify = null) =>
            session.Test([dir], answer, () => solve(dir), verify);
        Session.InTemp(dir =>
        {
            Check(dir, true, () => Session.Equal((bool)true, Directory.Exists(Path.Combine(dir, "notes"))));
        });
        Session.InTemp(dir =>
        {
            Directory.CreateDirectory(Path.Combine(dir, "notes/"));
            Check(dir, true, () => Session.Equal((bool)true, Directory.Exists(Path.Combine(dir, "notes"))));
        });
    }

    private static void Test62(Session session)
    {
        var solve = session.Pick<Func<string, string?>>(Solutions.B062);
        void Check(string dir, string? answer, Action? verify = null) =>
            session.Test([dir], answer, () => solve(dir), verify);
        Session.InTemp(dir =>
        {
            File.WriteAllText(Path.Combine(dir, "input.txt"), "Đèn");
            Check(dir, "Đèn");
        });
        Session.InTemp(dir =>
        {
            Check(dir, null);
        });
        Session.InTemp(dir =>
        {
            File.WriteAllText(Path.Combine(dir, "input.txt"), "");
            Check(dir, "");
        });
    }

    private static void Test63(Session session)
    {
        var solve = session.Pick<Func<string, string, string>>(Solutions.B063);
        void Check(string dir, string text, string answer, Action? verify = null) =>
            session.Test([dir, text], answer, () => solve(dir, text), verify);
        Session.InTemp(dir =>
        {
            File.WriteAllText(Path.Combine(dir, "out.txt"), "cũ");
            Check(dir,"Hà Nội", "Hà Nội", () => Session.Equal((string)"Hà Nội", File.ReadAllText(Path.Combine(dir, "out.txt"))));
        });
        Session.InTemp(dir =>
        {
            File.WriteAllText(Path.Combine(dir, "out.txt"), "cũ");
            Check(dir,"", "", () => Session.Equal((string)"", File.ReadAllText(Path.Combine(dir, "out.txt"))));
        });
    }

    private static void Test64(Session session)
    {
        var solve = session.Pick<Func<string, string[], string[]>>(Solutions.B064);
        void Check(string dir, string[] lines, string[] answer, Action? verify = null) =>
            session.Test([dir, lines], answer, () => solve(dir, lines), verify);
        Session.InTemp(dir =>
        {
            Check(dir,["A","","B"], ["A","","B"], () => Session.Equal((string[])["A","","B"], File.ReadAllLines(Path.Combine(dir, "out.txt"))));
        });
        Session.InTemp(dir =>
        {
            Check(dir,[], [], () => Session.Equal((string[])[], File.ReadAllLines(Path.Combine(dir, "out.txt"))));
        });
    }

    private static void Test65(Session session)
    {
        var solve = session.Pick<Func<string, string, string[]>>(Solutions.B065);
        void Check(string dir, string line, string[] answer, Action? verify = null) =>
            session.Test([dir, line], answer, () => solve(dir, line), verify);
        Session.InTemp(dir =>
        {
            File.WriteAllText(Path.Combine(dir, "log.txt"), "cũ\n");
            Check(dir,"mới", ["cũ","mới"], () => Session.Equal((string[])["cũ","mới"], File.ReadAllLines(Path.Combine(dir, "log.txt"))));
        });
        Session.InTemp(dir =>
        {
            Check(dir,"đầu", ["đầu"], () => Session.Equal((string[])["đầu"], File.ReadAllLines(Path.Combine(dir, "log.txt"))));
        });
    }

    private static void Test66(Session session)
    {
        var solve = session.Pick<Func<string, int>>(Solutions.B066);
        void Check(string dir, int answer, Action? verify = null) =>
            session.Test([dir], answer, () => solve(dir), verify);
        Session.InTemp(dir =>
        {
            File.WriteAllText(Path.Combine(dir, "input.txt"), "A\n \nB");
            Check(dir, 2);
        });
        Session.InTemp(dir =>
        {
            File.WriteAllText(Path.Combine(dir, "input.txt"), "");
            Check(dir, 0);
        });
    }

    private static void Test67(Session session)
    {
        var solve = session.Pick<Func<string, long>>(Solutions.B067);
        void Check(string dir, long answer, Action? verify = null) =>
            session.Test([dir], answer, () => solve(dir), verify);
        Session.InTemp(dir =>
        {
            File.WriteAllText(Path.Combine(dir, "input.txt"), "7\nx\n-2");
            Check(dir, 5);
        });
        Session.InTemp(dir =>
        {
            File.WriteAllText(Path.Combine(dir, "input.txt"), "9999999999");
            Check(dir, 0);
        });
    }

    private static void Test68(Session session)
    {
        var solve = session.Pick<Func<string, string, int[]>>(Solutions.B068);
        void Check(string dir, string key, int[] answer, Action? verify = null) =>
            session.Test([dir, key], answer, () => solve(dir, key), verify);
        Session.InTemp(dir =>
        {
            File.WriteAllText(Path.Combine(dir, "input.txt"), "ERR\nok\nError");
            Check(dir,"err", [1,3]);
        });
        Session.InTemp(dir =>
        {
            File.WriteAllText(Path.Combine(dir, "input.txt"), "a");
            Check(dir,"z", []);
        });
    }

    private static void Test69(Session session)
    {
        var solve = session.Pick<Func<string, string[]>>(Solutions.B069);
        void Check(string dir, string[] answer, Action? verify = null) =>
            session.Test([dir], answer, () => solve(dir), verify);
        Session.InTemp(dir =>
        {
            File.WriteAllText(Path.Combine(dir, "A.TXT"), "");
            File.WriteAllText(Path.Combine(dir, "b.txt"), "");
            File.WriteAllText(Path.Combine(dir, "a.json"), "");
            Directory.CreateDirectory(Path.Combine(dir, "sub/"));
            File.WriteAllText(Path.Combine(dir, "sub/c.txt"), "");
            Check(dir, ["A.TXT","b.txt"]);
        });
        Session.InTemp(dir =>
        {
            Check(dir, []);
        });
    }

    private static void Test70(Session session)
    {
        var solve = session.Pick<Func<string, string>>(Solutions.B070);
        void Check(string dir, string answer, Action? verify = null) =>
            session.Test([dir], answer, () => solve(dir), verify);
        Session.InTemp(dir =>
        {
            File.WriteAllText(Path.Combine(dir, "input.txt"), "nguồn");
            Check(dir, "nguồn", () => Session.Equal((string)"nguồn", File.ReadAllText(Path.Combine(dir, "backup.txt"))));
        });
        Session.InTemp(dir =>
        {
            File.WriteAllText(Path.Combine(dir, "input.txt"), "nguồn");
            File.WriteAllText(Path.Combine(dir, "backup.txt"), "đã lưu");
            Check(dir, "đã lưu", () => Session.Equal((string)"đã lưu", File.ReadAllText(Path.Combine(dir, "backup.txt"))));
        });
    }
}
