using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToe
{
    // I did have to ask claude for some stuff in this part as well cause I'm not smart enough for this
    // Nutshell : The ai scores each tile that is next to an occupied cell and chooses the best one.
    // Best one -> 

    static class AI
    {
        // Weights: how valuable is a run of N in a line (open on at least one end)
        static int RunScore(int length, int chain) {
            if (length >= chain) return 1_000_000;
            return (int)Math.Pow(10, length);
        }

        static readonly (int dr, int dc)[] Dirs =
        {
            (0, 1), (1, 0), (1, 1), (1, -1)
        };

        static int ScoreCell(CellState[,] board, int size,
                              int row, int col, CellState who, int chain) {
            int total = 0;
            foreach (var (dr, dc) in Dirs) {
                int run = 1;
                int opens = 0;
                run += CountDir(board, size, row, col, dr, dc, who, ref opens);
                run += CountDir(board, size, row, col, -dr, -dc, who, ref opens);
                if (opens > 0)
                    total += RunScore(run, chain);
            }
            return total;
        }

        static int CountDir(CellState[,] b, int size,
                             int r, int c, int dr, int dc,
                             CellState who, ref int opens) {
            int cnt = 0;
            r += dr; c += dc;
            while (r >= 0 && r < size && c >= 0 && c < size && b[r, c] == who) {
                cnt++; r += dr; c += dc;
            }
            if (r >= 0 && r < size && c >= 0 && c < size && b[r, c] == CellState.Empty)
                opens++;
            return cnt;
        }

        public static (int row, int col) BestMove(CellState[,] board, int size,
                                                    int chain,
                                                    CellState aiSide,
                                                    CellState humanSide) {
            int bestScore = int.MinValue;
            int br = -1, bc = -1;

            // only get the cells nezt to existintg filled cells
            var candidates = GetCandidates(board, size);
            if (candidates.Count == 0) {
                // if there are no existing cells just pick center (shouldn't happen cause the player always has the first turn)
                return (size / 2, size / 2);
            }

            // Score both sides. Also DO NOT FORGET TO RESET THE CELL AFTER. Could have save a few hours on that

            foreach (var (r, c) in candidates) {
                board[r, c] = aiSide;
                int offence = ScoreCell(board, size, r, c, aiSide, chain);
                board[r, c] = humanSide;
                int defence = ScoreCell(board, size, r, c, humanSide, chain);
                board[r, c] = CellState.Empty;

                // First prio is winning -> Then if must defend defend -> in a normal situation defence score is halfed so the AI will build its own chain instead of defending
                int score = offence >= 1_000_000 ? offence * 2
                          : defence >= 1_000_000 ? offence + defence
                          : offence + defence / 2;

                if (score > bestScore) {
                    bestScore = score;
                    br = r; bc = c;
                }
            }
            return (br, bc);
        }

        static List<(int r, int c)> GetCandidates(CellState[,] board, int size) {
            var set = new HashSet<(int, int)>(); // <-------------------------HashSet mentioned -> Python Set (an element can only be inserted once)
            int[] delta = { -2, -1, 0, 1, 2 };
            for (int r = 0; r < size; r++)
                for (int c = 0; c < size; c++)
                    if (board[r, c] != CellState.Empty)
                        foreach (int dr in delta)
                            foreach (int dc in delta) {
                                int nr = r + dr, nc = c + dc;
                                if (nr >= 0 && nr < size &&
                                    nc >= 0 && nc < size &&
                                    board[nr, nc] == CellState.Empty)
                                    set.Add((nr, nc));
                            }
            return set.ToList();
        }
    }
}
