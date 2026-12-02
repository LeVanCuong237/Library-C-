namespace Practice;

public static partial class Solutions
{
    // B071 · Dùng StreamReader lấy tối đa n dòng đầu của input.txt. n ≥ 0.
    public static string[] B071(string dir, int n)
    {
        using var reader = new StreamReader(Path.Combine(dir, "input.txt"));
        var lines = new List<string>();
        while (lines.Count < n && reader.ReadLine() is string line) lines.Add(line);
        return lines.ToArray();
    }

    // B072 · Lọc dòng không trắng từ input.txt, Trim rồi ghi từng dòng vào out.txt. Trả số dòng đã ghi.
    public static int B072(string dir)
    {
        using var writer = new StreamWriter(Path.Combine(dir, "out.txt"), false, Encoding.UTF8);
        int count = 0;
        foreach (string line in File.ReadLines(Path.Combine(dir, "input.txt")))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            writer.WriteLine(line.Trim());
            count++;
        }
        return count;
    }

    // B073 · Trả n dòng cuối của input.txt theo thứ tự gốc, chỉ giữ tối đa n dòng trong bộ nhớ. n ≥ 0.
    public static string[] B073(string dir, int n)
    {
        if (n == 0) return [];
        var queue = new Queue<string>();
        foreach (string line in File.ReadLines(Path.Combine(dir, "input.txt")))
        {
            if (queue.Count == n) queue.Dequeue();
            queue.Enqueue(line);
        }
        return queue.ToArray();
    }

    // B074 · Đọc TSV trong input.txt gồm tên và số lượng nguyên không âm cách nhau bởi tab. Không có tiêu đề. Bỏ dòng sai hoặc tên trắng, trả tổng.
    public static long B074(string dir)
    {
        long sum = 0;
        foreach (string line in File.ReadLines(Path.Combine(dir, "input.txt")))
        {
            string[] fields = line.Split('\t');
            if (fields.Length != 2 || string.IsNullOrWhiteSpace(fields[0])) continue;
            if (int.TryParse(fields[1], out int q) && q >= 0) sum += q;
        }
        return sum;
    }

    // B075 · Lưu danh sách tên thành JSON trong names.json rồi đọc lại. Giữ dấu tiếng Việt và thứ tự.
    public static List<string> B075(string dir, List<string> names)
    {
        string path = Path.Combine(dir, "names.json");
        File.WriteAllText(path, JsonSerializer.Serialize(names));
        return JsonSerializer.Deserialize<List<string>>(File.ReadAllText(path))!;
    }

    // B076 · Đọc input.json thành mảng int, trả tổng kiểu long. JSON null, sai cú pháp hoặc sai kiểu trả null.
    public static long? B076(string dir)
    {
        try
        {
            string json = File.ReadAllText(Path.Combine(dir, "input.json"));
            return JsonSerializer.Deserialize<int[]>(json)?.Sum(x => (long)x);
        }
        catch (JsonException) { return null; }
    }

    // B077 · Đọc từng dòng JSON từ input.txt thành Item. Bỏ dòng sai, null, tên trắng, giá hoặc số lượng âm. Trả tên hợp lệ theo thứ tự. Giá hoặc số lượng thiếu mặc định 0.
    public static string[] B077(string dir)
    {
        var names = new List<string>();
        foreach (string line in File.ReadLines(Path.Combine(dir, "input.txt")))
        {
            Item? item;
            try { item = JsonSerializer.Deserialize<Item>(line); }
            catch (JsonException) { continue; }
            if (item != null && !string.IsNullOrWhiteSpace(item.Name) && item.Price >= 0 && item.Quantity >= 0) names.Add(item.Name);
        }
        return names.ToArray();
    }

    // B078 · Ghi các int liên tiếp bằng BinaryWriter vào data.bin, không tiêu đề. Đọc lại bằng BinaryReader.
    public static int[] B078(string dir, int[] values)
    {
        string path = Path.Combine(dir, "data.bin");
        using (var writer = new BinaryWriter(File.Create(path)))
        {
            foreach (int x in values) writer.Write(x);
        }
        using var reader = new BinaryReader(File.OpenRead(path));
        var result = new int[values.Length];
        for (int i = 0; i < result.Length; i++) result[i] = reader.ReadInt32();
        return result;
    }

    // B079 · Đọc data.bin theo định dạng bài 078, trả tổng. Tệp thiếu byte cuối của một số trả null.
    public static long? B079(string dir)
    {
        using var stream = File.OpenRead(Path.Combine(dir, "data.bin"));
        if (stream.Length % 4 != 0) return null;
        using var reader = new BinaryReader(stream);
        long sum = 0;
        while (stream.Position < stream.Length) sum += reader.ReadInt32();
        return sum;
    }

    // B080 · Chỉ thay out.txt nếu mọi dòng input.txt là int. Ghi mỗi số đã chuẩn hóa trên một dòng. Trả true khi thay, false khi dữ liệu sai.
    public static bool B080(string dir)
    {
        string temp = Path.Combine(dir, "stage.tmp");
        try
        {
            using (var writer = new StreamWriter(temp))
            {
                foreach (string line in File.ReadLines(Path.Combine(dir, "input.txt")))
                {
                    if (!int.TryParse(line, out int x)) return false;
                    writer.WriteLine(x);
                }
            }
            File.Move(temp, Path.Combine(dir, "out.txt"), overwrite: true);
            return true;
        }
        finally
        {
            File.Delete(temp);
        }
    }
}
