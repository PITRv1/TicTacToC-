using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToe
{
    // Used for to hold the data of cells, game and savefiles (records)
    enum CellState { Empty, X, O }

    record GameConfig(int Size, int ChainLength, bool IsSinglePlayer);

    class GameRecord
    {
        public string FileName { get; init; } = "";
        public DateTime PlayedOn { get; init; }
        public CellState[,] Board { get; init; } = new CellState[0, 0];
        public string Result { get; init; } = "";
    }
}
