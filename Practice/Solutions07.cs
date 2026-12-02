namespace Practice;

public static partial class Solutions
{
    // B061 · Tạo thư mục con notes trong dir, gọi tạo hai lần. Trả true nếu thư mục tồn tại.
    public static bool B061(string dir)
    {
        string folder = Path.Combine(dir, "notes");
        Directory.CreateDirectory(folder);
        Directory.CreateDirectory(folder);
        return Directory.Exists(folder);
    }

    // B062 · Đọc input.txt bằng UTF-8, trả null nếu thiếu tệp. Tệp rỗng trả chuỗi rỗng.
    public static string? B062(string dir)
    {
        try
        {
            return File.ReadAllText(Path.Combine(dir, "input.txt"), Encoding.UTF8);
        }
        catch (FileNotFoundException) { return null; }
    }

    // B063 · Ghi đè out.txt bằng text theo UTF-8 rồi đọc lại và trả nội dung.
    public static string B063(string dir, string text)
    {
        string path = Path.Combine(dir, "out.txt");
        File.WriteAllText(path, text, Encoding.UTF8);
        return File.ReadAllText(path, Encoding.UTF8);
    }

    // B064 · Ghi mảng dòng vào out.txt rồi trả lại các dòng đọc được. Mỗi phần tử không chứa CR/LF.
    public static string[] B064(string dir, string[] lines)
    {
        string path = Path.Combine(dir, "out.txt");
        File.WriteAllLines(path, lines, Encoding.UTF8);
        return File.ReadAllLines(path, Encoding.UTF8);
    }

    // B065 · Nối một dòng vào log.txt, giữ các dòng cũ. Tệp cũ nếu có kết thúc bằng xuống dòng. Trả mọi dòng.
    public static string[] B065(string dir, string line)
    {
        string path = Path.Combine(dir, "log.txt");
        File.AppendAllText(path, line + Environment.NewLine, Encoding.UTF8);
        return File.ReadAllLines(path, Encoding.UTF8);
    }

    // B066 · Đếm dòng không trắng trong input.txt bằng đọc tuần tự.
    public static int B066(string dir)
    {
        return File.ReadLines(Path.Combine(dir, "input.txt")).Count(s => !string.IsNullOrWhiteSpace(s));
    }

    // B067 · Cộng các dòng chuyển được thành int của input.txt. Bỏ dòng lỗi.
    public static long B067(string dir)
    {
        long sum = 0;
        foreach (string line in File.ReadLines(Path.Combine(dir, "input.txt")))
        {
            if (int.TryParse(line, out int value)) sum += value;
        }
        return sum;
    }

    // B068 · Trả các số dòng có chứa key, đánh số từ 1, không phân biệt hoa thường theo OrdinalIgnoreCase.
    public static int[] B068(string dir, string key)
    {
        var matches = new List<int>();
        int number = 0;
        foreach (string line in File.ReadLines(Path.Combine(dir, "input.txt")))
        {
            number++;
            if (line.Contains(key, StringComparison.OrdinalIgnoreCase)) matches.Add(number);
        }
        return matches.ToArray();
    }

    // B069 · Liệt kê tên tệp .txt ở ngay trong dir, bỏ qua hoa thường của đuôi, sắp theo Ordinal.
    public static string[] B069(string dir)
    {
        return Directory.EnumerateFiles(dir)
            .Where(p => Path.GetExtension(p).Equals(".txt", StringComparison.OrdinalIgnoreCase))
            .Select(p => Path.GetFileName(p)).OrderBy(s => s, StringComparer.Ordinal).ToArray();
    }

    // B070 · Sao lưu input.txt sang backup.txt. Nếu đích đã tồn tại thì giữ nguyên. Trả nội dung đích.
    public static string B070(string dir)
    {
        string backup = Path.Combine(dir, "backup.txt");
        if (!File.Exists(backup)) File.Copy(Path.Combine(dir, "input.txt"), backup, overwrite: false);
        return File.ReadAllText(backup);
    }
}
