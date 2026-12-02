namespace Practice;

internal static partial class Bank
{
    private static void Test71(Session session)
    {
        var solve = session.Pick<Func<string, int, string[]>>(Solutions.B071);
        void Check(string dir, int n, string[] answer, Action? verify = null) =>
            session.Test([dir, n], answer, () => solve(dir, n), verify);
        Session.InTemp(dir =>
        {
            File.WriteAllText(Path.Combine(dir, "input.txt"), "A\n\nC");
            Check(dir,2, ["A",""]);
        });
        Session.InTemp(dir =>
        {
            File.WriteAllText(Path.Combine(dir, "input.txt"), "B");
            Check(dir,8, ["B"]);
        });
    }

    private static void Test72(Session session)
    {
        var solve = session.Pick<Func<string, int>>(Solutions.B072);
        void Check(string dir, int answer, Action? verify = null) =>
            session.Test([dir], answer, () => solve(dir), verify);
        Session.InTemp(dir =>
        {
            File.WriteAllText(Path.Combine(dir, "input.txt"), " A \n \n B ");
            Check(dir, 2, () => Session.Equal((string[])["A", "B"], File.ReadAllLines(Path.Combine(dir, "out.txt"))));
        });
        Session.InTemp(dir =>
        {
            File.WriteAllText(Path.Combine(dir, "input.txt"), "");
            Check(dir, 0, () => Session.Equal((string[])[], File.ReadAllLines(Path.Combine(dir, "out.txt"))));
        });
    }

    private static void Test73(Session session)
    {
        var solve = session.Pick<Func<string, int, string[]>>(Solutions.B073);
        void Check(string dir, int n, string[] answer, Action? verify = null) =>
            session.Test([dir, n], answer, () => solve(dir, n), verify);
        Session.InTemp(dir =>
        {
            File.WriteAllText(Path.Combine(dir, "input.txt"), "A\nB\nC");
            Check(dir,2, ["B","C"]);
        });
        Session.InTemp(dir =>
        {
            File.WriteAllText(Path.Combine(dir, "input.txt"), "D");
            Check(dir,0, []);
        });
    }

    private static void Test74(Session session)
    {
        var solve = session.Pick<Func<string, long>>(Solutions.B074);
        void Check(string dir, long answer, Action? verify = null) =>
            session.Test([dir], answer, () => solve(dir), verify);
        Session.InTemp(dir =>
        {
            File.WriteAllText(Path.Combine(dir, "input.txt"), "A\t2\nX\nB\t3\nC\t-8");
            Check(dir, 5);
        });
        Session.InTemp(dir =>
        {
            File.WriteAllText(Path.Combine(dir, "input.txt"), "\t4\nA\ta");
            Check(dir, 0);
        });
    }

    private static void Test75(Session session)
    {
        var solve = session.Pick<Func<string, List<string>, List<string>>>(Solutions.B075);
        void Check(string dir, List<string> names, List<string> answer, Action? verify = null) =>
            session.Test([dir, names], answer, () => solve(dir, names), verify);
        Session.InTemp(dir =>
        {
            Check(dir,["Hà","An"], ["Hà","An"], () => Session.Equal((List<string>)["Hà","An"], JsonSerializer.Deserialize<List<string>>(File.ReadAllText(Path.Combine(dir, "names.json")))));
        });
        Session.InTemp(dir =>
        {
            Check(dir,[], [], () => Session.Equal((List<string>)[], JsonSerializer.Deserialize<List<string>>(File.ReadAllText(Path.Combine(dir, "names.json")))));
        });
    }

    private static void Test76(Session session)
    {
        var solve = session.Pick<Func<string, long?>>(Solutions.B076);
        void Check(string dir, long? answer, Action? verify = null) =>
            session.Test([dir], answer, () => solve(dir), verify);
        Session.InTemp(dir =>
        {
            File.WriteAllText(Path.Combine(dir, "input.json"), "[1,2,3]");
            Check(dir, 6);
        });
        Session.InTemp(dir =>
        {
            File.WriteAllText(Path.Combine(dir, "input.json"), "null");
            Check(dir, null);
        });
        Session.InTemp(dir =>
        {
            File.WriteAllText(Path.Combine(dir, "input.json"), "{");
            Check(dir, null);
        });
        Session.InTemp(dir =>
        {
            File.WriteAllText(Path.Combine(dir, "input.json"), "[\"a\"]");
            Check(dir, null);
        });
    }

    private static void Test77(Session session)
    {
        var solve = session.Pick<Func<string, string[]>>(Solutions.B077);
        void Check(string dir, string[] answer, Action? verify = null) =>
            session.Test([dir], answer, () => solve(dir), verify);
        Session.InTemp(dir =>
        {
            File.WriteAllText(Path.Combine(dir, "input.txt"), "{\"Name\":\"A\"}\n{\n{\"Name\":\"B\",\"Price\":-1}\n{\"Name\":\"C\",\"Quantity\":1}");
            Check(dir, ["A","C"]);
        });
        Session.InTemp(dir =>
        {
            File.WriteAllText(Path.Combine(dir, "input.txt"), "null\n{}");
            Check(dir, []);
        });
    }

    private static void Test78(Session session)
    {
        var solve = session.Pick<Func<string, int[], int[]>>(Solutions.B078);
        void Check(string dir, int[] values, int[] answer, Action? verify = null) =>
            session.Test([dir, values], answer, () => solve(dir, values), verify);
        Session.InTemp(dir =>
        {
            Check(dir,[-1,256], [-1,256], () => Session.Equal((byte[])[255,255,255,255,0,1,0,0], File.ReadAllBytes(Path.Combine(dir, "data.bin"))));
        });
        Session.InTemp(dir =>
        {
            Check(dir,[], [], () => Session.Equal((byte[])[], File.ReadAllBytes(Path.Combine(dir, "data.bin"))));
        });
    }

    private static void Test79(Session session)
    {
        var solve = session.Pick<Func<string, long?>>(Solutions.B079);
        void Check(string dir, long? answer, Action? verify = null) =>
            session.Test([dir], answer, () => solve(dir), verify);
        Session.InTemp(dir =>
        {
            File.WriteAllBytes(Path.Combine(dir, "data.bin"), new byte[] { 255, 255, 255, 255, 0, 1, 0, 0 });
            Check(dir, 255);
        });
        Session.InTemp(dir =>
        {
            File.WriteAllBytes(Path.Combine(dir, "data.bin"), new byte[] { 1 });
            Check(dir, null);
        });
    }

    private static void Test80(Session session)
    {
        var solve = session.Pick<Func<string, bool>>(Solutions.B080);
        void Check(string dir, bool answer, Action? verify = null) =>
            session.Test([dir], answer, () => solve(dir), verify);
        Session.InTemp(dir =>
        {
            File.WriteAllText(Path.Combine(dir, "input.txt"), "01\n2");
            File.WriteAllText(Path.Combine(dir, "out.txt"), "gốc");
            Check(dir, true, () => Session.Equal((string[])["1", "2"], File.ReadAllLines(Path.Combine(dir, "out.txt"))));
        });
        Session.InTemp(dir =>
        {
            File.WriteAllText(Path.Combine(dir, "input.txt"), "01\nx");
            File.WriteAllText(Path.Combine(dir, "out.txt"), "gốc");
            Check(dir, false, () => Session.Equal((string[])["gốc"], File.ReadAllLines(Path.Combine(dir, "out.txt"))));
        });
    }
}
