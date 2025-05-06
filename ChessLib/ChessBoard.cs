using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/* Offical Chessboard Layout
 *     ___________________
 *  8  |  🏼  🏼  🏼  🏼|
 *  7  |🏼  🏼  🏼  🏼  |
 *  6  |  🏼  🏼  🏼  🏼|
 *  5  |🏼  🏼  🏼  🏼  |
 *  4  |  🏼  🏼  🏼  🏼|
 *  3  |🏼  🏼  🏼  🏼  |
 *  2  |  🏼  🏼  🏼  🏼|
 *  1  |🏼  🏼  🏼  🏼  |
 *     -------------------
 *       A B C D E F G H
 * Chessboard Array Nb Layout
 *     ___________________
 *  0  |  🏼  🏼  🏼  🏼|
 *  1  |🏼  🏼  🏼  🏼  |
 *  2  |  🏼  🏼  🏼  🏼|
 *  3  |🏼  🏼  🏼  🏼  |
 *  4  |  🏼  🏼  🏼  🏼|
 *  5  |🏼  🏼  🏼  🏼  |
 *  6  |  🏼  🏼  🏼  🏼|
 *  7  |🏼  🏼  🏼  🏼  |
 *     -------------------
 *       0 1 2 3 4 5 6 7
*/
namespace ChessLib
{
    public class ChessBoard : IBoard
    {
        public int  NRows   { get; }
        public int NColumns { get; }

        private ChessBoardLocation[,] _squares;

        public ChessBoard(int nRows, int nColumns)
        {
            NRows    = nRows;
            NColumns = nColumns;

            _squares = new ChessBoardLocation[nRows, nColumns];
                CreateSquares();
        }

        public IBoardLocation this[int row, int column]
        {
            get { return _squares[row, column]; }
        }

        public IBoardLocation this[string squareName]
        {
            get
            {
                //
                int row    = NRows - (squareName[1] - '0');
                int column =          squareName[0] - 'a';
                return _squares[row, column];
            }
        }

        private void CreateSquares()
        {
            //foreach location on 2D array, create a new square with its co-ordinates and identifier
            for (int row = 0; row < NRows; row++)
                for (int column = 0; column < NColumns; column++)
                    //-------------------------------------------//
                    _squares[row, column] =
                        new ChessBoardLocation(row, column,
                            String.Format("{0}{1}", (char)('a' + column), NRows - row));
                    //-------------------------------------------//
        }
    }
}
