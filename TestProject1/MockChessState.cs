// Use this to get the color class.
using ChessLib;
using System.Drawing;

namespace TestProject1
{
    internal class MockChessState : IChessState
    {
        public IPiece this[IBoardLocation location] { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public IPiece this[string squareName] { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public IPiece this[int row, int col] { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public bool[] CanCastleKingSide { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public bool[] CanCastleQueenSide { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public int DrawCount { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public IBoardLocation EnPassantSquare { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public int MoveNumber { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public int nColumns { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public int nRows { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public bool WhiteToMove { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public string GameStateString { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public bool CanMove(IBoardLocation source, IBoardLocation destination)
        {
            throw new NotImplementedException();
        }

        public bool CanMove(IBoardLocation source, IBoardLocation destination, IChessState state)
        {
            throw new NotImplementedException();
        }

        public object Clone()
        {
            throw new NotImplementedException();
        }

        public bool DoesMovePutKingInCheck(Color color, IBoardLocation source, IBoardLocation destination)
        {
            throw new NotImplementedException();
        }

        public IPiece GetPieceAt(IBoardLocation destination)
        {
            throw new NotImplementedException();
        }

        public bool MovementIsHorVerAndClear(IBoardLocation source, IBoardLocation destination, IChessState gameState)
        {
            throw new NotImplementedException();
        }

        public bool MovementIsDiagonalAndClear(IBoardLocation source, IBoardLocation destination, IChessState gameState)
        {
            throw new NotImplementedException();
        }

        public bool DestinationCheck(IBoardLocation source, IBoardLocation destination, IChessState gameState, bool pathIsClear, IPiece piece)
        {
            throw new NotImplementedException();
        }

        public bool MovementTurn(IPiece piece)
        {
            throw new NotImplementedException();
        }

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