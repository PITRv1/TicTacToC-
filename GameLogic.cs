using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToe
{
    // For holding all that belongs to a certain game. Great for organization :)
    // 
    class Game
    {
        readonly GameConfig _cfg;
        readonly CellState[,] _board;

        CellState _current = CellState.X;
        bool _over;
        string _result = "";

        public Game(GameConfig cfg) {
            _cfg = cfg;
            _board = new CellState[cfg.Size, cfg.Size];
        }

        public void Run() {
            while (!_over) {
                Render();

                if (_cfg.IsSinglePlayer && _current == CellState.O)
                    AiTurn();
                else
                    HumanTurn();
            }

            Render();
            UI.Popup(_result,
                _result.Contains("Draw") ? UI.Warn : UI.Good);

            string fileName = SaveManager.Save(
                _board, _cfg.Size, _cfg.ChainLength,
                _cfg.IsSinglePlayer, _result);

            UI.Popup($"Game saved → {fileName}", UI.Accent);
        }

        void Render() {
            UI.Header($"TIC-TAC-TOE  {_cfg.Size}×{_cfg.Size}  chain:{_cfg.ChainLength}  " +
                      $"{(_cfg.IsSinglePlayer ? "vs AI" : "2P")}");

            if (!_over) {
                // this code inline choosing stuff in genius buh Nel Nome Del Codice
                string whoStr = _current == CellState.X ? "X" : "O";
                ConsoleColor col = _current == CellState.X ? UI.XColor : UI.OColor;
                Console.Write("  Current turn: ");
                UI.WriteLineColored(whoStr, col);
                if (_cfg.IsSinglePlayer && _current == CellState.O)
                    UI.WriteLineColored("  (AI is thinking…)", UI.Dim);
                Console.WriteLine();
            }

            BoardRenderer.Draw(_board, _cfg.Size);
            Console.WriteLine();
        }

        void HumanTurn() {
            int size = _cfg.Size;
            while (true) {
                UI.WriteColored("  Enter row col (e.g. 2 3): ", UI.Dim);

                string? raw = Console.ReadLine()?.Trim();
                if (raw == null) continue;

                var parts = raw.Split(' ', StringSplitOptions.RemoveEmptyEntries); // <--------- Useful shorthand for removing empty entries and parsing numbers
                if (parts.Length == 2 &&
                    int.TryParse(parts[0], out int r) &&
                    int.TryParse(parts[1], out int c) &&
                    r >= 1 && r <= size && c >= 1 && c <= size) {
                    r--; c--;
                    if (_board[r, c] != CellState.Empty) {
                        UI.WriteLineColored("  Cell is already taken!", UI.Warn);
                        continue;
                    }
                    Place(r, c);
                    return;
                }
                UI.WriteLineColored($"  Invalid input. Use: row col (1–{size}).", UI.Warn);
            }
        }

        void AiTurn() {
            var (r, c) = AI.BestMove(_board, _cfg.Size, _cfg.ChainLength,
                                      CellState.O, CellState.X);
            Place(r, c);
        }

        void Place(int r, int c) {
            _board[r, c] = _current;

            if (WinChecker.HasWon(_board, _cfg.Size, r, c, _cfg.ChainLength)) {
                _result = _cfg.IsSinglePlayer && _current == CellState.O
                        ? "AI wins!"
                        : $"Player {_current} wins!";
                _over = true;
            } else if (WinChecker.IsFull(_board, _cfg.Size)) {
                _result = "It's a Draw!";
                _over = true;
            } else {
                _current = _current == CellState.X ? CellState.O : CellState.X;
            }
        }
    }
}
