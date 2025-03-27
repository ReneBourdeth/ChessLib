using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessLib
{
    public class ChessState : IChessState
    {
        private IPiece[,] _theBoard;

        //Implemented correct initialization of rows, columns, and the board array
        public ChessState (int nRow, int nCol)
        {
            nRows = nRow;
            nColumns = nCol;
            _theBoard = new IPiece[nRow, nCol];
        }

        //Implemented initialization of empty board
        public void InitializeBoard()
        {
            for (int row = 0; row < nRows; row++){
                for (int col = 0; col < nColumns; col++){
                    _theBoard[row, col] = null;
                }
            }
        }
        //Implemented IPiece method with location
        public IPiece this[IBoardLocation location] { get => _theBoard[location.Row, location.Column]; set => _theBoard[location.Row, location.Column] = value; }
        //Implemented IPiece method with squarename conversion
        public IPiece this[string squareName]
        {
            get
            {
                var (row, col) = ConvertSquareToCoordinates(squareName);
                return _theBoard[row, col];
            }
            set
            {
                var (row, col) = ConvertSquareToCoordinates(squareName);
                _theBoard[row, col] = value;
            }
        }
        //Implemented IPiece method with rows and columns
        public IPiece this[int row, int col]{ get => _theBoard[row, col]; set => _theBoard[row, col] = value; }
        // Working on CanCastleKingSide currently
        public bool[] CanCastleKingSide { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public bool[] CanCastleQueenSide { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public int DrawCount { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public IBoardLocation EnPassantSquare { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public int MoveNumber { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public int nColumns { get; set ; }
        public int nRows { get; set; }
        public bool WhiteToMove { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public string GameStateString { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public object Clone()
        {
            throw new NotImplementedException();
        }

        public bool CanMove(IBoardLocation source, IBoardLocation destination)
        {
            bool canMove = false;
            if (this[source] != null)
            {
                canMove = this[source].CanMove(source, destination, this);
            }
            return canMove;
        }

        public IPiece GetPieceAt(IBoardLocation destination)
        {
            throw new NotImplementedException();
        }

        public bool DoesMovePutKingInCheck(Color color, IBoardLocation source, IBoardLocation destination)
        {
            throw new NotImplementedException();
        }

        public bool CanMove(IBoardLocation source, IBoardLocation destination, IChessState state)
        {
            throw new NotImplementedException();
        }


        //Added conversion from square name to coordinates
        private (int, int) ConvertSquareToCoordinates(string squareName)
        {
            if (squareName.Length < 2 || squareName.Length > 3)
                throw new ArgumentException("Invalid square name");

            char file = squareName[0];
            int rank = int.Parse(squareName.Substring(1)) - 1;

            int col = file - 'a';
            int row = nRows - rank - 1;

            if (row < 0 || row > nRows || col < 0 || col >= nColumns)
                throw new ArgumentException("Square name out of bounds");

            return (row, col);
        }
    }
}
