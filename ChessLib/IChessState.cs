using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessLib
{
    public interface IChessState : ICloneable
    {
        //IChessState chessGame=new ChessState();
        //chessGame
        //Ipece pieceAtSquare= chessGame[row, column];
        //instead of this : IPiece GetPiece(int row, int column);
        IPiece this[int row, int col] { get; set; }
        IPiece this[IBoardLocation location] { get; set; }
        IPiece this[string squareName] { get; set; }

        bool[] CanCastleKingSide { get; set; }
        bool[] CanCastleQueenSide { get; set; }
        int DrawCount { get; set; }
        IBoardLocation EnPassantSquare { get; set; }
        int MoveNumber {  get; set; }
        int nColumns {  get; set; }
        int nRows { get; set; }
        bool WhiteToMove {  get; set; }

        // added from teach code
        bool CanMove(IBoardLocation source, IBoardLocation destination);

        bool CanMove(IBoardLocation source,IBoardLocation destination,
            IChessState state);

        //return a string that represents gameState
        string GameStateString { get; set; }

        IPiece GetPieceAt(IBoardLocation destination);
        bool DoesMovePutKingInCheck(Color color, IBoardLocation source, IBoardLocation destination);

        // check here if King is in check
    }
}
