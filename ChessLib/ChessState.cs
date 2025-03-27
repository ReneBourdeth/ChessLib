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

        // converting piece strings to a matching numbers
        //public int stringConversion(string pieceName)
        //{
        //    if (pieceName.Length > 2 || pieceName.Length < 2) throw new NotImplementedException("string_Too_Long");

            
        //    char firstChar = pieceName.ToCharArray()[0];
        //    char secondChar = pieceName.ToCharArray()[1];

        //    int pieceType = firstChar - '0'; // letters are col
        //    int piecePos = secondChar - '0'; // nbs are rows

            

        //    return;
        //}

        // interface between userInface and canMove - from class 3/27/25
        //public bool CanMove(IBoardLocation source, IBoardLocation destination)
        //{
        //    bool canMove = false;
        //    if (this[source] != null)
        //    {
        //        canMove = this[source].CanMove(source, destination, this);
        //    }
        //}


        //Implemented IPiece method with location
        public IPiece this[IBoardLocation location] { get => _theBoard[location.Row, location.Column]; set => _theBoard[location.Row, location.Column] = value; }
        //Method of conversion of string to number needs to be implemented
        public IPiece this[string squareName] { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        //Implemented IPiece method with rows and columns
        public IPiece this[int row, int col]{ get => _theBoard[row, col]; set => _theBoard[row, col] = value; }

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
            return true;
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
    }
}
