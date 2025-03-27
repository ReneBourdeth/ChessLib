using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessLib
{
    public class ChessBoard : IBoard
    {
        public ChessBoard(int nRows, int nColumns)
        {
            NRows = nRows;
            NColumns = nColumns;
            _squares = new ChessBoardLocation[nRows, nColumns];
            CreateSquares();
        }


        private void CreateSquares()
        {
            for (int row = 0; row < NRows; row++)
            {
                for (int column = 0; column < NColumns; column++)
                {
                    _squares[row, column] = new ChessBoardLocation(row, column,
                        String.Format("{0}{1}", (char)('a' + column), NRows - row));
                }
            }
        }

        public IBoardLocation this[int row, int column]
        {
            get
            {
                return _squares[row, column];
            }
        }

        public IBoardLocation this[string squareName]
        {
            get
            {
                int row = NRows - (squareName[1] - '0');
                int column = squareName[0] - 'a';
                return _squares[row, column];
            }
        }

        public int NRows
        {
            get;
        }
        public int NColumns
        {
            get;
        }

        private ChessBoardLocation[,] _squares;
    }
}
