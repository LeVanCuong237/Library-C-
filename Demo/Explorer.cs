using System.ComponentModel;
using System.Reflection;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace Demo;

public sealed partial class Lessons
{
    private void Explorer()
    {
        var page = new TabPage("5  Tra cứu API");
        _tabs.TabPages.Add(page);
        var types = typeof(Form).Assembly.GetExportedTypes()
            .Where(t => t.Namespace == "System.Windows.Forms" && t.IsClass && !t.IsNested)
            .Concat(new[] { typeof(List<string>), typeof(BindingList<string>), typeof(BindingSource),
                typeof(Dictionary<string,int>), typeof(HashSet<string>), typeof(Queue<string>),
                typeof(Stack<string>), typeof(LibraryCore.Part), typeof(LibraryCore.Inventory),
                typeof(LibraryCore.RoverGame), typeof(LibraryCore.RoverState), typeof(LibraryCore.IMove),
                typeof(LibraryCore.ForwardMove), typeof(LibraryCore.StepMove), typeof(LibraryCore.JumpMove),
                typeof(System.Drawing.Color), typeof(System.Drawing.Font), typeof(System.Drawing.Point),
                typeof(PointF), typeof(SizeF), typeof(Rectangle), typeof(RectangleF),
                typeof(Graphics), typeof(PaintEventArgs), typeof(MouseEventArgs), typeof(Pen), typeof(Pens),
                typeof(Brush), typeof(Brushes), typeof(SolidBrush), typeof(LinearGradientBrush),
                typeof(HatchBrush), typeof(TextureBrush), typeof(GraphicsPath), typeof(Region),
                typeof(Matrix), typeof(GraphicsState), typeof(SmoothingMode), typeof(DashStyle),
                typeof(LineCap), typeof(LineJoin), typeof(HatchStyle), typeof(FillMode),
                typeof(Image), typeof(Bitmap), typeof(Icon), typeof(SystemIcons), typeof(ImageFormat),
                typeof(StringFormat), typeof(TextRenderer), typeof(LibraryCore.Viewport),
                typeof(System.Drawing.Size), typeof(Padding), typeof(MessageBox), typeof(Task),
                typeof(CancellationTokenSource), typeof(System.Data.DataTable), typeof(Enumerable) })
            .Distinct().OrderBy(TypeName).ToArray();
        var type = new ComboBox { Width = 230, DropDownStyle = ComboBoxStyle.DropDownList,
            AutoCompleteMode = AutoCompleteMode.SuggestAppend, AutoCompleteSource = AutoCompleteSource.ListItems };
        type.Items.AddRange(types.Select(TypeName).ToArray());
        var query = new TextBox { Width = 180, PlaceholderText = "Tên, ví dụ Click" };
        var inherited = new CheckBox { AutoSize = true, Text = "Gồm kế thừa", Checked = true };
        var count = Caption("");
        var top = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Top, Padding = new Padding(8) };
        top.Controls.AddRange([Caption("Kiểu"), type, query, inherited, count]);
        var result = new TextBox { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true,
            WordWrap = false, ScrollBars = ScrollBars.Both, AccessibleName = "Thành viên public" };
        page.Controls.Add(result);
        page.Controls.Add(top);

        void ShowMembers()
        {
            if (type.SelectedIndex < 0) return;
            Type chosen = types[type.SelectedIndex];
            var flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static |
                (inherited.Checked ? BindingFlags.FlattenHierarchy : BindingFlags.DeclaredOnly);
            var rows = chosen.GetMembers(flags)
                .Where(m => (m is ConstructorInfo ? TypeName(chosen) : m.Name)
                    .Contains(query.Text.Trim(), StringComparison.OrdinalIgnoreCase))
                .Select(Describe).Where(s => s.Length > 0).OrderBy(s => s).ToArray();
            count.Text = $"{rows.Length} kết quả";
            result.Lines = rows;
        }
        type.SelectedIndexChanged += (_, _) => { query.Clear(); ShowMembers(); };
        query.TextChanged += (_, _) => ShowMembers();
        inherited.CheckedChanged += (_, _) => ShowMembers();
        type.SelectedItem = "Button";
    }

    private static string TypeName(Type t) => t.IsGenericType
        ? t.Name.Split('`')[0] + "<" + string.Join(", ", t.GetGenericArguments().Select(TypeName)) + ">"
        : t.Name;

    private static string Args(ParameterInfo[] ps) => string.Join(", ",
        ps.Select(p => TypeName(p.ParameterType) + " " + p.Name));

    private static string Describe(MemberInfo m)
    {
        string owner = TypeName(m.DeclaringType!);
        string suffix = "    [" + owner + "]";
        string prefix = m switch {
            FieldInfo f when f.IsStatic => "static ",
            MethodBase b when b.IsStatic => "static ",
            PropertyInfo p when (p.GetMethod ?? p.SetMethod)?.IsStatic == true => "static ",
            EventInfo e when e.AddMethod?.IsStatic == true => "static ",
            _ => ""
        };
        return m switch {
            FieldInfo f => $"Field   {prefix}{TypeName(f.FieldType)} {f.Name}" + suffix,
            ConstructorInfo c => $"Khởi tạo   {owner}({Args(c.GetParameters())})",
            PropertyInfo p => $"Property   {prefix}{TypeName(p.PropertyType)} {p.Name}"
                + (p.GetIndexParameters().Length > 0 ? "[" + Args(p.GetIndexParameters()) + "]" : "")
                + (p.GetMethod?.IsPublic == true ? "  get" : "")
                + (p.SetMethod?.IsPublic == true ? "  set" : "") + suffix,
            MethodInfo a when !a.IsSpecialName => $"Method   {prefix}{TypeName(a.ReturnType)} {a.Name}"
                + (a.IsGenericMethod ? "<" + string.Join(", ", a.GetGenericArguments().Select(TypeName)) + ">" : "")
                + $"({Args(a.GetParameters())})" + suffix,
            EventInfo e => $"Event   {prefix}{TypeName(e.EventHandlerType!)} {e.Name}" + suffix,
            _ => ""
        };
    }
}
