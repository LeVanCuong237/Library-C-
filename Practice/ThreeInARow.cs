namespace Practice;

internal static class ThreeInARow
{
    internal static void Play()
    {
        string board = ".........";
        char player = 'X';
        Console.WriteLine("Cờ 3×3 • Hai người thay phiên • Gõ q để thoát");
        while (true)
        {
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    int i = row * 3 + col;
                    Console.Write(board[i] == '.' ? $" {i + 1} " : $" {board[i]} ");
                }
                Console.WriteLine();
            }

            char outcome = GameRules.Outcome(board);
            if (outcome != '.')
            {
                Console.WriteLine(outcome == '=' ? "Hòa" : $"{outcome} thắng");
                return;
            }
            Console.Write($"{player} chọn ô 1–9 > ");
            string? input = Console.ReadLine();
            if (input == null || input.Trim().Equals("q", StringComparison.OrdinalIgnoreCase)) return;
            if (!int.TryParse(input, out int cell))
            {
                Console.WriteLine("Hãy nhập số ô.");
                continue;
            }
            string next = GameRules.Place(board, cell, player);
            if (next == board)
            {
                Console.WriteLine("Ô không hợp lệ. Chọn lại.");
                continue;
            }
            board = next;
            player = GameRules.NextPlayer(player);
        }
    }
}
