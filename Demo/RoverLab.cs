using LibraryCore;

namespace Demo;

public sealed partial class Lessons
{
    private void RoverLab()
    {
        var page = Page("9  Robot OOP");
        var game = new RoverGame();
        var cells = new Label[RoverGame.Goal + 1];
        var map = new FlowLayoutPanel { AutoSize = true, WrapContents = false };
        for (int i = 0; i < cells.Length; i++)
        {
            cells[i] = new Label {
                Size = new Size(48, 60), Margin = new Padding(1),
                TextAlign = ContentAlignment.MiddleCenter, BorderStyle = BorderStyle.FixedSingle
            };
            map.Controls.Add(cells[i]);
        }
        var step = ActionButton("Bước S");
        var jump = ActionButton("Nhảy J");
        var undo = ActionButton("Hoàn tác");
        var reset = ActionButton("Ván mới");
        var hint = ActionButton("Gợi ý");
        var status = Caption("");
        var feedback = Caption("");
        var actions = new FlowLayoutPanel { AutoSize = true, WrapContents = false };
        actions.Controls.AddRange([step, jump, undo, reset, hint]);
        var snapshot = new TextBox { Width = 260, Text = "\"\"", MaxLength = 1024, AccessibleName = "JSON hành trình" };
        var save = ActionButton("Chép ván vào ô");
        var load = ActionButton("Nạp từ ô");
        var jsonRow = new FlowLayoutPanel { AutoSize = true, WrapContents = false };
        jsonRow.Controls.AddRange([snapshot, save, load]);
        page.Controls.AddRange([
            Caption("ROBOT VỀ ĐÍCH  •  Đến ô 12 với 9 năng lượng ban đầu."),
            Caption("S đi 1 ô, tốn 1. J đi 3 ô, tốn 2. Được nhảy qua X nhưng không được đáp xuống X."),
            map, status, actions, Caption("JSON trong bộ nhớ • Thử nhập \"SJ\" gồm cả hai dấu nháy kép."),
            jsonRow, feedback
        ]);

        void Render()
        {
            RoverState state = game.Current;
            for (int i = 0; i < cells.Length; i++)
            {
                bool here = i == state.Position;
                bool wall = RoverGame.Blocked(i);
                string mark = here ? "R" : wall ? "X" : i == RoverGame.Goal ? "Đích" : "·";
                cells[i].Text = $"{i}\n{mark}";
                cells[i].BackColor = here ? Color.Teal : wall ? Color.MidnightBlue : Color.White;
                cells[i].ForeColor = here || wall ? Color.White : Color.Black;
            }
            step.Enabled = game.CanMove('S');
            jump.Enabled = game.CanMove('J');
            undo.Enabled = reset.Enabled = game.Count > 0;
            hint.Enabled = !state.Finished;
            string route = game.Count == 0 ? "chưa đi" : game.Route;
            string result = state.Finished ? "Đã về đích!" :
                !step.Enabled && !jump.Enabled ? "Bế tắc. Thử hoàn tác." : "Đang chơi";
            status.Text = $"Ô {state.Position} • Năng lượng {state.Energy} • {route} • {result}";
            feedback.Text = "";
        }
        game.Changed += (_, _) => Render();
        step.Click += (_, _) => game.TryMove('S');
        jump.Click += (_, _) => game.TryMove('J');
        undo.Click += (_, _) => game.Undo();
        reset.Click += (_, _) => game.Reset();
        hint.Click += (_, _) => {
            string? suffix = game.ShortestRoute();
            feedback.Text = suffix == null ? "Không còn đường đến đích. Hãy hoàn tác."
                : $"Thử {suffix[0]}. Đường ngắn nhất còn {suffix.Length} lượt.";
        };
        save.Click += (_, _) => { snapshot.Text = game.SaveJson(); feedback.Text = "Đã chép. Ô JSON giữ nguyên khi chơi tiếp."; };
        load.Click += (_, _) => {
            feedback.Text = game.TryLoadJson(snapshot.Text)
                ? "Đã nạp. Có thể hoàn tác từng lượt."
                : "JSON hoặc hành trình không hợp lệ. Ván cũ vẫn được giữ.";
        };
        Render();
    }
}
