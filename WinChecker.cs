using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToe
{
    // Similar to Laci's. The 4 needed directions Vertical, Horizontal, Diagonal from left top to bottom right, Diagonal from left bottom to right top


    static class WinChecker
    {
        static readonly (int dr, int dc)[] Dirs =
        {
            (0, 1), (1, 0), (1, 1), (1, -1)
        };

        public static bool HasWon(CellState[,] board, int size,
                                   int row, int col, int chain) {
            CellState who = board[row, col];
            if (who == CellState.Empty) return false;

            foreach (var (dr, dc) in Dirs) {
                int count = 1;
                count += Count(board, size, row, col, dr, dc, who);
                count += Count(board, size, row, col, -dr, -dc, who);
                if (count >= chain) return true;
            }
            return false;
        }

        static int Count(CellState[,] b, int size,
                         int r, int c, int dr, int dc, CellState who) {
            int cnt = 0;
            r += dr; c += dc;
            while (r >= 0 && r < size && c >= 0 && c < size && b[r, c] == who) {
                cnt++; r += dr; c += dc;
            }
            return cnt;
        }

        public static bool IsFull(CellState[,] board, int size) {
            for (int r = 0; r < size; r++)
                for (int c = 0; c < size; c++)
                    if (board[r, c] == CellState.Empty) return false;
            return true;
        }
    }
}
