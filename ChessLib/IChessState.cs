using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessLib
{
    public interface IChessState : ICloneable
    {
        // IChessState chessGame = new ChessState();
        // IpieceAtSquare = chessGame[row, column];

        // instead of this: IPiece GetPiece(int row, int column);
        IPiece this[int row, int column] { get; set; }
        IPiece this[IBoardLocation location] { get; set; }
        IPiece this[string squareName] { get; set; }

        bool[] CanCastleKingSide { get; set; }
        bool[] CanCastleQueenSide { get; set; }
        string LastMove { get; set; }
        int DrawCount { get; set; }
        IBoardLocation EnPassantSquare {  get; set; }

        int MovedNumber { get; set; }
        int nColumns { get; set; }
        int nRows { get; set; }

        // returns a string that represents the game state
        string GameStateString { get; set; }

        bool WhiteToMove { get; set; }
        bool BlackToMove { get; set; }

    }
}
