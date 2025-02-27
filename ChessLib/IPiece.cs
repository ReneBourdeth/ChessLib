using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessLib
{
    public interface IPiece
    {
        // Would the move be legal on an empty board?
        bool CanMove(IBoardLocation source, IBoardLocation destination, bool isCapture);
        bool CanMove(IBoardLocation source, IBoardLocation destination, IChessState gameState);

        bool CanMove(IBoardLocation source, IBoardLocation destination, IChessState gameState);
        Color Color
        {
            get; 
        }

        // Standard abbreviation for the pieces in Chess are
        // p = black pawn, P = white pawn
        // r = black rook, R = white pawn
        // n = black knight, N = white knight
        // b = black bishop, B = white bishop
        // q = black queen, Q = white queen
        // k = black King, K = white King

        string Abbreviation
        {
            get;
        }

    }
}
