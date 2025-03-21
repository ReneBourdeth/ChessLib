// Use this to get the color class.
using ChessLib;

namespace TestProject1
{
    internal class MockChessState : IChessState
    {
        internal void PlacePiece(King king, ChessBoardLocation chessBoardLocation)
        {
            throw new NotImplementedException();
        }

        internal void SetDoesMovePutKingInCheck(bool v)
        {
            throw new NotImplementedException();
        }
    }
}