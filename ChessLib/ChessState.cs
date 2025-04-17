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

        public int MoveNumber { get; set; }
        public int DrawCount { get; set; }
        public int nColumns { get; set; }
        public int nRows { get; set; }

        //--------------------------------------------------------||
        //----[ Special Rules ]-----------------------------------||
        //--------------------------------------------------------||

        public IBoardLocation? EnPassantSquare { get; set; }
        public bool WhiteToMove { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public bool[] CanCastleKingSide { get; set; } = { false, false };
        public bool[] CanCastleQueenSide { get; set; } = { false, false };
        public bool DoesMovePutKingInCheck(Color color, IBoardLocation source, IBoardLocation destination)
        {
            throw new NotImplementedException();
        }

        //Working on CanCastleKingSide currently
        //public bool[] CanCastleKingSide
        //{
        //    get
        //    {
        //        return new bool[]
        //        {
        //    CanCastleKingSideForColor(Color.White),
        //    CanCastleKingSideForColor(Color.Black)
        //        };
        //    }
        //    set { }
        //}

        //private bool CanCastleKingSideForColor(Color color)
        //{
        //    int row = (color == Color.White) ? 7 : 0;  // White starts at row 7 (a1), Black at row 0 (a8)
        //    var king = _theBoard[row, 4] as King;      // King starts at column 4 (e1/e8)
        //    var rook = _theBoard[row, 7] as Rook;      // Kingside Rook at column 7 (h1/h8)

        //    // Check if king/rook exist, match color, and haven't moved
        //    if (king == null || rook == null || king.Color != color || rook.Color != color)
        //        return false;
        //    if (king.HasMoved || rook.HasMoved)
        //        return false;

        //    // Check if squares between king and rook are empty (columns 5 and 6)
        //    for (int col = 5; col <= 6; col++)
        //    {
        //        if (_theBoard[row, col] != null)
        //            return false;
        //    }

        //    // Add checks for king safety (not in check, path not attacked)
        //    return true;
        //}

        //--------------------------------------------------------||
        //----[ Constructors ]------------------------------------||
        //--------------------------------------------------------||

        //temporarily nullable - need to implement ConvertStateToString function
        public string? GameStateString { get; set; }

        public ChessState(int nRow, int nCol)
        {
            nRows = nRow;
            nColumns = nCol;
            _theBoard = new IPiece[nRow, nCol];
        }

        public void InitializeBoard()
        {
            for (int row = 0; row < nRows; row++)
                for (int col = 0; col < nColumns; col++)
                    _theBoard[row, col] = null;
        }

        //--------------------------------------------------------||
        //----[ Board Accessors ]---------------------------------||
        //--------------------------------------------------------||

        public IPiece GetPieceAt(IBoardLocation destination)
        {
            return _theBoard[destination.Row, destination.Col];
        }

        public IPiece this[int row, int col]
        {
            get { return _theBoard[row, col]; }
            set { _theBoard[row, col] = value; }
        }

        public IPiece this[IBoardLocation location]
        {
            get => _theBoard[location.Row, location.Col];
            set => _theBoard[location.Row, location.Col] = value;
        }

        public IPiece this[string squareName]
        {
            get
            {
                (int row, int col) coords = ConvertSquareNameToCoordinates(squareName);
                return _theBoard[coords.row, coords.col];
            }
            set
            {
                (int row, int col) coords = ConvertSquareNameToCoordinates(squareName);
                _theBoard[coords.row, coords.col] = value;
            }
        }

        //--------------------------------------------------------||
        //----[ Movement Checking ]-------------------------------||
        //--------------------------------------------------------||

        public bool CanMove(IBoardLocation source, IBoardLocation destination)
        {
            IPiece moved = this[source];
            return moved != null && moved.CanMove(source, destination, this);
        }
        //public bool CanMove(IBoardLocation source, IBoardLocation destination)
        //{
        //    bool canMove = false;
        //    if (this[source] != null)
        //    {
        //        canMove = this[source].CanMove(source, destination, this);
        //    }
        //    return canMove;
        //}
        public bool CanMove(IBoardLocation source, IBoardLocation destination, IChessState state)
        {
            throw new NotImplementedException();
        }


        //public bool DoesMovePutKingInCheck(Color color, IBoardLocation source, IBoardLocation destination)
        //{
        //    throw new NotImplementedException();
        //}

        // public bool WhiteToMove { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        //castling functions should be private, not public. Keeps the interface from being cluttered
        //we don't need to know HOW it does it, just that it does.

        //need a function that resolves after the client performs a move
        //check castling rules and sets values
        //en passant square will be set by pawn when it moves 2 places
        //at the end of every move, convert to a string and store in GameStateString

        //--------------------------------------------------------||
        //----[ Utility ]-----------------------------------------||
        //--------------------------------------------------------||

        //Added conversion from square name to coordinates
        private (int, int) ConvertSquareNameToCoordinates(string squareName)
        {
            if (squareName.Length < 2 || squareName.Length > 2)
                throw new ArgumentException("Invalid square name");

            char file = squareName[0];
            int rank = (int)squareName[1] - 1;

            int col = file - 'a';
            int row = nRows - rank - 1;

            if (row < 0 || row > nRows || col < 0 || col >= nColumns)
                throw new ArgumentException("Square name out of bounds");

            return (row, col);
        }

        public object Clone()
        {
            throw new NotImplementedException();
        }

        //--------------------------------------------------------||
        //----[ Move Utility ]------------------------------------||
        //--------------------------------------------------------||

        internal bool MovementIsDiagonalAndClear()
        {
            bool result = false;
            return result;
        }

        internal bool MovementIsHorizontalAndClear()
        {
            bool result = false;
            return result;
        }
    }
}
