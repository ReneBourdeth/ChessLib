using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ChessLib
{
    public class Bishop : IPiece
    {
        public Color _color { get; }
        public string _abrev { get; }

        public Bishop(Color col)
        {
            _color = col;
            _abrev = _color == Color.Black ? "b" : "B";
        }

        public bool CanMove(IBoardLocation source, IBoardLocation destination, bool isCapture)
        {
            int rowDifference = Math.Abs(source.Row - destination.Row);
            int columnDifference = Math.Abs(source.Col - destination.Col);

            return (rowDifference > 0 && columnDifference > 0) && (rowDifference == columnDifference);
        }

        public bool CanMove(IBoardLocation source, IBoardLocation destination, IChessState gameState)
        {
            bool isValid = false;

            //Basic diagonal move check
            if (CanMove(source, destination, false))
            {
                //Checks for blocking pieces diagonally and path is clear
                bool pathIsClear = gameState.MovementIsDiagonalAndClear(source, destination, gameState);

                //Checks if the destination is clear
                isValid = gameState.DestinationCheck(source, destination,
                    gameState, pathIsClear, this);
            }

            // checks if the move is a valid turn
            if (isValid == true)
            {
                isValid = gameState.MovementTurn(this);
            }

            return isValid;
        }
    }
}
