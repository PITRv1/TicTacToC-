using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace TicTacToe
{
    // Main menu and submenus
    static class ConfigScreen
    {
        public static GameConfig? Show() {
            UI.Header("GAME CONFIGURATION");

            int size = UI.ReadInt(
                $"  Board size (1–100): ", 1, 100);

            int chain = UI.ReadInt(
                $"  Chain length to win (1–{size}): ", 1, size);

            Console.WriteLine();
            UI.WriteLineColored("  Mode:", UI.Accent);
            int modeChoice = UI.Menu(new[] { "Singleplayer (vs AI)", "Multiplayer (local)" },
                                     showBack: true);
            if (modeChoice == -1) return null;

            return new GameConfig(size, chain, modeChoice == 1);
        }
    }

    static class SaveFilesScreen
    {
        public static void Show() {
            while (true) {
                UI.Header("SAVE FILES");
                var records = SaveManager.LoadAll();

                if (records.Count == 0) {
                    UI.WriteLineColored("  No save files found.", UI.Dim);
                    Console.WriteLine();
                    UI.Pause();
                    return;
                }

                var labels = records
                    .Select((r, i) => $"{r.PlayedOn:yyyy-MM-dd HH:mm:ss}  │  {r.FileName}")
                    .ToArray();

                int choice = UI.Menu(labels, showBack: true);
                if (choice == -1) return;

                ShowRecord(records[choice - 1]);
            }
        }

        static void ShowRecord(GameRecord rec) {
            UI.Header($"SAVE: {rec.FileName}");
            UI.WriteColored("  Played on : ", UI.Dim);
            UI.WriteLineColored(rec.PlayedOn.ToString("yyyy-MM-dd HH:mm:ss"), UI.Accent);
            UI.WriteColored("  Result    : ", UI.Dim);
            UI.WriteLineColored(rec.Result, UI.Good);
            Console.WriteLine();

            int size = rec.Board.GetLength(0);
            BoardRenderer.Draw(rec.Board, size);
            Console.WriteLine();
            UI.Pause();
        }
    }

    class Program
    {
        static void Main() {
            while (true) {
                UI.Header("TIC-TAC-TOE");

                int choice = UI.Menu(
                    new[] { "Play", "Save Files", "Exit" },
                    showBack: false);

                switch (choice) {
                    case 1: // Play
                        var cfg = ConfigScreen.Show();
                        if (cfg != null)
                            new Game(cfg).Run();
                        break;

                    case 2: // Save Files
                        SaveFilesScreen.Show();
                        break;

                    case 3: // Exit
                        UI.Header("GOODBYE");
                        UI.WriteLineColored("  Thanks for playing!", UI.Good);
                        Console.WriteLine();
                        return;
                }
            }
        }
    }
}