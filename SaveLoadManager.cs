using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToe
{
    static class SaveManager
    {
        static string Dir => UI.GetSaveDir();

        public static string Save(CellState[,] board, int size,
                                   int chain, bool singlePlayer, string result) {
            string ts = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string mode = singlePlayer ? "SP" : "MP";
            string fileName = $"game_{ts}_{size}x{size}_chain{chain}_{mode}.txt";
            string path = Path.Combine(Dir, fileName);

            var sb = new StringBuilder(); // <-------------------------------------------------- LOOkA Its a StringBuilder
            sb.AppendLine($"Date: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"Size: {size}x{size}");
            sb.AppendLine($"Chain: {chain}");
            sb.AppendLine($"Mode: {(singlePlayer ? "Singleplayer" : "Multiplayer")}");
            sb.AppendLine($"Result: {result}");
            sb.AppendLine();

            // Header row
            sb.Append("    ");
            for (int c = 0; c < size; c++)
                sb.Append($"{c + 1,3}");
            sb.AppendLine();
            sb.AppendLine("    " + new string('-', size * 3));

            for (int r = 0; r < size; r++) {
                sb.Append($"{r + 1,3}|"); // the comma thingy pads the number to the right. Ref ..1, .11, 111
                for (int c = 0; c < size; c++)
                    sb.Append(board[r, c] switch {
                        CellState.X => "  X",
                        CellState.O => "  O",
                        _ => "  ."
                    });
                sb.AppendLine();
            }

            File.WriteAllText(path, sb.ToString());
            return fileName;
        }

        public static List<GameRecord> LoadAll() {
            var records = new List<GameRecord>();

            foreach (string file in Directory.GetFiles(Dir, "*.txt").OrderByDescending(f => f)) {
                try {
                    var lines = File.ReadAllLines(file);
                    var dateLine = lines.FirstOrDefault(l => l.StartsWith("Date:"));
                    DateTime.TryParse(dateLine?.Replace("Date:", "").Trim(), out DateTime dt);

                    var resultLine = lines.FirstOrDefault(l => l.StartsWith("Result:"));
                    string result = resultLine?.Replace("Result:", "").Trim() ?? "";

                    // idk man
                    var sizeLine = lines.FirstOrDefault(l => l.StartsWith("Size:"));
                    int size = 3;
                    if (sizeLine != null) {
                        var part = sizeLine.Replace("Size:", "").Trim().Split('x');
                        if (part.Length == 2) int.TryParse(part[0], out size);
                    }

                    var board = new CellState[size, size];
                    int dataStart = Array.FindIndex(lines, l => l.TrimStart().StartsWith("-")); //   get where the board starts
                    if (dataStart >= 0) {
                        int row = 0;
                        for (int i = dataStart + 1; i < lines.Length && row < size; i++) {
                            string line = lines[i];
                            if (line.Length < 4) continue;
                            string cells = line[4..]; // basically like Substring(4) -> so takes of the front stuff so only the cell row remains
                            for (int c = 0; c < size && c * 3 + 2 < cells.Length; c++) {
                                char ch = cells[c * 3 + 2];
                                board[row, c] = ch == 'X' ? CellState.X
                                              : ch == 'O' ? CellState.O
                                              : CellState.Empty;
                            }
                            row++;
                        }
                    }

                    records.Add(new GameRecord {
                        FileName = Path.GetFileName(file),
                        PlayedOn = dt,
                        Board = board,
                        Result = result
                    });
                } catch { /*cause fuck you thats why*/ }
            }
            return records;
        }
    }
}
