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
        int MoveNumber { get; set; }
        int DrawCount { get; set; }

        int nColumns { get; set; }
        int nRows { get; set; }

        bool WhiteToMove { get; set; }

        //Saving & Loading gameState from string 
        string GameStateString { get; set; }

        //----[ Special Rules ]----------------------------||
        IBoardLocation EnPassantSquare { get; set; }
        bool[] CanCastleKingSide { get; set; }
        bool[] CanCastleQueenSide { get; set; }
        bool DoesMovePutKingInCheck(Color color, IBoardLocation source, IBoardLocation destination);
        //-------------------------------------------------||

        //----[ Board Accessors ]--------------------------||
        IPiece GetPieceAt(IBoardLocation destination);
        IPiece this[IBoardLocation location] { get; set; }
        IPiece this[int row, int col] { get; set; }
        IPiece this[string squareName] { get; set; }
        //-------------------------------------------------||

        //----[ Move Checking ]----------------------------||
        bool CanMove(IBoardLocation source, IBoardLocation destination);
        bool CanMove(IBoardLocation source, IBoardLocation destination,
            IChessState state);
        //-------------------------------------------------||

        //----[ Move Utility ]-----------------------------||
        bool MovementIsHorVerAndClear(IBoardLocation source, IBoardLocation destination,
             IChessState gameState);
        bool MovementIsDiagonalAndClear(IBoardLocation source, IBoardLocation destination,
             IChessState gameState);
        bool DestinationCheck(IBoardLocation source, IBoardLocation destination,
            IChessState gameState, bool pathIsClear, IPiece piece);

        bool MovementTurn(IPiece piece);
    }
}
