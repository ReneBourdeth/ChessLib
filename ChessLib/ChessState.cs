using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessLib
{
    public class ChessState : IChessState
    {
        private IPiece[,] _theBoard;

        public ChessState (int nRow, int nCol)
        {
            _theBoard = IPiece[nRow, nCol];
        }
        //
        public IPiece this[IBoardLocation location] { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public IPiece this[string squareName] { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public IPiece this[int row, int col] { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public bool[] CanCastleKingSide { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public bool[] CanCastleQueenSide { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public int DrawCount { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public IBoardLocation EnPassantSquare { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public int MOveNumber { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public int nColumns { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public int nRows { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public bool WhiteToMove { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public string GameStateString { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public object Clone()
        {
            throw new NotImplementedException();
        }
    }
}
