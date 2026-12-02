namespace Practice;

public static partial class Solutions
{
    // B031 · Tạo danh sách có sức chứa ban đầu n ≥ 0. Trả mảng gồm Count rồi Capacity ngay sau khởi tạo.
    public static int[] B031(int n)
    {
        var list = new List<int>(n);
        return [list.Count, list.Capacity];
    }

    // B032 · Lấy phần tử cuối bằng indexer, trả null khi danh sách rỗng.
    public static int? B032(List<int> values)
    {
        if (values.Count == 0) return null;
        return values[values.Count - 1];
    }

    // B033 · Thêm x rồi nối toàn bộ more sau danh sách đầu, giữ cả giá trị trùng.
    public static List<int> B033(List<int> values, int x, int[] more)
    {
        var copy = new List<int>(values);
        copy.Add(x);
        copy.AddRange(more);
        return copy;
    }

    // B034 · Chèn x vào chỉ số i. Sai chỉ số thì giữ nguyên nội dung.
    public static List<int> B034(List<int> values, int i, int x)
    {
        var copy = new List<int>(values);
        if (i >= 0 && i <= copy.Count) copy.Insert(i, x);
        return copy;
    }

    // B035 · Thay phần tử tại i bằng x trên bản sao. Sai chỉ số thì bỏ qua.
    public static List<int> B035(List<int> values, int i, int x)
    {
        var copy = new List<int>(values);
        if (i >= 0 && i < copy.Count) copy[i] = x;
        return copy;
    }

    // B036 · Xóa lần xuất hiện đầu của x theo giá trị.
    public static List<int> B036(List<int> values, int x)
    {
        var copy = new List<int>(values);
        copy.Remove(x);
        return copy;
    }

    // B037 · Xóa phần tử tại vị trí i nếu hợp lệ.
    public static List<int> B037(List<int> values, int i)
    {
        var copy = new List<int>(values);
        if (i >= 0 && i < copy.Count) copy.RemoveAt(i);
        return copy;
    }

    // B038 · Trả vị trí đầu và cuối của x, mỗi vị trí thiếu là -1.
    public static int[] B038(List<int> values, int x)
    {
        return [values.IndexOf(x), values.LastIndexOf(x)];
    }

    // B039 · Đếm số phần tử âm bị xóa bằng RemoveAll trên bản sao.
    public static int B039(List<int> values)
    {
        var copy = new List<int>(values);
        return copy.RemoveAll(x => x < 0);
    }

    // B040 · Dành sẵn n chỗ, thêm n số 0 rồi Clear. Trả Count và Capacity sau Clear, n ≥ 0.
    public static int[] B040(int n)
    {
        var list = new List<int>(n);
        for (int i = 0; i < n; i++) list.Add(0);
        list.Clear();
        return [list.Count, list.Capacity];
    }
}
