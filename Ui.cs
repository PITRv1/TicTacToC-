using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToe
{
    // To display data mostly, also to hold execution. Some stuff here is AI written pl: Header, color deffinitions and borders
    // Note the readonly keyword. Pretty useful if the setter is and should never be used
    static class UI
    {
        public const ConsoleColor Accent = ConsoleColor.Cyan;
        public const ConsoleColor Warn = ConsoleColor.Yellow;
        public const ConsoleColor Good = ConsoleColor.Green;
        public const ConsoleColor Bad = ConsoleColor.Red;
        public const ConsoleColor Dim = ConsoleColor.DarkGray;
        public const ConsoleColor XColor = ConsoleColor.Red;
        public const ConsoleColor OColor = ConsoleColor.Blue;

        static readonly string SaveDir = Path.Combine(
            AppContext.BaseDirectory, "saves");

        public static string GetSaveDir() {
            Directory.CreateDirectory(SaveDir);
            return SaveDir;
        }

        public static void WriteColored(string text, ConsoleColor color) {
            Console.ForegroundColor = color;
            Console.Write(text);
            Console.ResetColor();
        }

        public static void WriteLineColored(string text, ConsoleColor color) {
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ResetColor();
        }

        public static void Header(string title) {
            Console.Clear();
            string border = new('═', title.Length + 4);
            WriteLineColored($"╔{border}╗", Accent);
            WriteLineColored($"║  {title}  ║", Accent);
            WriteLineColored($"╚{border}╝", Accent);
            Console.WriteLine();
        }

        public static int Menu(string[] options, bool showBack = true) {
            var all = options.ToList();
            if (showBack) all.Add("← Back");

            for (int i = 0; i < all.Count; i++) {
                WriteColored($"  [{i + 1}] ", Accent);
                Console.WriteLine(all[i]);
            }
            Console.WriteLine();

            while (true) {
                WriteColored("Choice: ", Dim);
                string? raw = Console.ReadLine()?.Trim();
                if (int.TryParse(raw, out int choice) && choice >= 1 && choice <= all.Count) // <-------------------------- Exec order and out keyword
                    {
                    if (showBack && choice == all.Count) return -1;
                    return choice;
                }
                WriteLineColored("  Invalid choice, try again.", Warn);
            }
        }

        public static int ReadInt(string prompt, int min, int max) {
            while (true) {
                WriteColored(prompt, Dim);
                string? raw = Console.ReadLine()?.Trim();
                if (int.TryParse(raw, out int v) && v >= min && v <= max)
                    return v;
                WriteLineColored($"  Please enter a number between {min} and {max}.", Warn);
            }
        }

        public static void Popup(string message, ConsoleColor color = Good) {
            Console.WriteLine();
            string border = new('─', message.Length + 4);
            WriteLineColored($"  ┌{border}┐", color);
            WriteLineColored($"  │  {message}  │", color);
            WriteLineColored($"  └{border}┘", color);
            Console.WriteLine();
            WriteColored("  Press any key to continue...", Dim);
            Console.ReadKey(true);
            Console.WriteLine();
        }

        public static void Pause(string msg = "Press any key to continue...") {
            WriteColored($"  {msg}", Dim);
            Console.ReadKey(true);
            Console.WriteLine();
        }
    }

    // The board renderer .. . wait for it. . . renders the board
    // Cool shortcut when writing the numbers for the cols
    static class BoardRenderer
    {
        public static void Draw(CellState[,] board, int size) {

            Console.Write("     ");
            for (int i = 0; i < size; i++)
                UI.WriteColored($"{i + 1,3}", UI.Dim);
            Console.WriteLine();
            Console.Write("    ");

            UI.WriteLineColored(new string('─', size * 3 + 1), UI.Dim);

            for (int i = 0; i < size; i++) {
                UI.WriteColored($"{i + 1,3} │", UI.Dim);
                for (int j = 0; j < size; j++) {
                    Console.Write(' ');
                    switch (board[i, j]) {
                        case CellState.X:
                            UI.WriteColored("X", UI.XColor); break;
                        case CellState.O:
                            UI.WriteColored("O", UI.OColor); break;
                        default:
                            UI.WriteColored("·", UI.Dim); break;
                    }
                    Console.Write(' ');
                }
                UI.WriteColored("│", UI.Dim);
                Console.WriteLine();
            }
            Console.Write("    ");

            UI.WriteLineColored(new string('─', size * 3 + 1), UI.Dim);
        }
    }
}
