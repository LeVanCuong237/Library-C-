global using System.Text;
global using System.Text.Json;
global using LibraryCore;
using System.Reflection;

namespace Practice;

public sealed record Item(string Name, int Price, int Quantity)
{
    public long Value => (long)Price * Quantity;
}

public static partial class Student { }

internal record Exercise(string Title, string Signature, Action<Session> Run);

internal static partial class Bank
{
    private static int Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        if (args is ["game"]) { ThreeInARow.Play(); return 0; }
        if (args is ["list"])
        {
            foreach (var (id, task) in Tasks) Console.WriteLine($"{id:000} {task.Title}");
            return 0;
        }
        if (args.Length != 2 || args[0] is not ("new" or "check" or "sample"))
        {
            Console.WriteLine("list | new 031 | check 031 | sample 031 | sample all | game");
            return args.Length == 0 ? 0 : 2;
        }

        bool all = args[0] == "sample" && args[1] == "all";
        int.TryParse(args[1], out int number);
        if (!all && !Tasks.ContainsKey(number))
        {
            Console.Error.WriteLine($"Chọn mã bài 001 đến {Tasks.Keys.Max():000}.");
            return 2;
        }
        try
        {
            if (args[0] == "new")
            {
                string root = File.Exists("Practice.csproj") ? "." : "Practice";
                if (!File.Exists(Path.Combine(root, "Practice.csproj")))
                    throw new IOException("Chạy từ thư mục chứa Library.slnx hoặc Practice.csproj.");
                string folder = Path.Combine(root, "Work");
                Directory.CreateDirectory(folder);
                string path = Path.Combine(folder, $"B{number:000}.cs");
                if (File.Exists(path)) throw new IOException("Đã có bài làm. Mở " + path);
                var task = Tasks[number];
                using var writer = new StreamWriter(new FileStream(path, FileMode.CreateNew));
                writer.WriteLine("namespace Practice;\n\npublic static partial class Student\n{");
                writer.WriteLine("    // " + task.Title);
                writer.WriteLine("    public static " + task.Signature);
                writer.WriteLine("    {\n        throw new NotImplementedException();\n    }\n}");
                Console.WriteLine("Sửa " + path + " rồi chạy check " + number);
                return 0;
            }

            int count = 0, failed = 0;
            foreach (var (id, task) in Tasks)
            {
                if (!all && id != number) continue;
                var session = new Session(id, args[0] == "check");
                try
                {
                    task.Run(session);
                    Console.WriteLine($"PASS {id:000} • {session.Cases} ca");
                    count += session.Cases;
                }
                catch (Exception ex)
                {
                    failed++;
                    if (session.LastInput != null) Console.Error.WriteLine("Đầu vào " + session.LastInput);
                    Console.Error.WriteLine($"FAIL {id:000} • ca {session.Cases + 1} • {ex.Message}");
                }
            }
            Console.WriteLine($"{count} ca thuộc các bài đạt • {failed} bài lỗi");
            return failed == 0 ? 0 : 1;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine(ex.Message);
            return 1;
        }
    }
}

internal sealed class Session(int id, bool student)
{
    public string? LastInput { get; private set; }
    public int Cases { get; private set; }
    public T Pick<T>(T sample) where T : Delegate
    {
        if (!student) return sample;
        var method = typeof(Student).GetMethod($"B{id:000}", BindingFlags.Public | BindingFlags.Static);
        if (method == null) throw new InvalidOperationException($"Chưa có bài làm. Chạy new {id:000} trước.");
        return method.CreateDelegate<T>();
    }

    internal static string Show(object? value) => JsonSerializer.Serialize(value,
        new JsonSerializerOptions { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping });

    internal static void Equal(object? expected, object? actual)
    {
        if (Show(expected) != Show(actual))
            throw new InvalidOperationException($"Mong đợi {Show(expected)}, nhận {Show(actual)}");
    }

    internal void Test<T>(object?[] input, T expected, Func<T> run, Action? verify = null)
    {
        string before = Show(input);
        LastInput = before;
        T actual = run();
        if (Show(input) != before) throw new InvalidOperationException("Nội dung đầu vào bị thay đổi.");
        Equal(expected, actual);
        verify?.Invoke();
        Cases++;
        LastInput = null;
    }

    internal static void InTemp(Action<string> run)
    {
        var temp = Directory.CreateTempSubdirectory("CSharpPractice-");
        try { run(temp.FullName); }
        finally { temp.Delete(recursive: true); }
    }
}
