using System.Drawing;

// Standard abbreviation for the pieces in Chess are
// p = black pawn, P = white pawn
// r = black rook, R = white pawn
// n = black knight, N = white knight
// b = black bishop, B = white bishop
// q = black queen, Q = white queen
// k = black King, K = white King

namespace ChessLib
{
    public interface IPiece
    {
        public Color  _color { get; }
        public string _abrev { get; }

        public bool CanMove(IBoardLocation source, IBoardLocation destination, bool isCapture);
        public bool CanMove(IBoardLocation source, IBoardLocation destination, IChessState state);
    }
}
