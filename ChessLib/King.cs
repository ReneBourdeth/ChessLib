using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessLib
{
    public class King : IPiece
    {
        public bool HasMoved { get; set; }

        public King(Color kingColor)
        {
            Color = kingColor;
            HasMoved = false; 
            if (Color == Color.Black)
            {
                Abbreviation = "k";
            }
            else
            {
                Abbreviation = "K";
            }
        }

        public Color Color
        {
            get;

        }

        public string Abbreviation
        {
            get;
        }

        public bool CanMove(IBoardLocation source, IBoardLocation destination, bool isCapture)
        {
            return false;
        }

        public bool CanMove(IBoardLocation source, IBoardLocation destination, IChessState gameState)
        {
            //if (!CanMove(source, destination, false))
            //{
            //    return false;
            //}

            //IPiece pieceAtDestination = gameState.GetPieceAt(destination);
            //if (pieceAtDestination != null && pieceAtDestination.Color == this.Color)
            //{
            //    return false; //Cannot move to a square occupied by the same color piece.
            //}
            //return !gameState.DoesMovePutKingInCheck(this.Color, source, destination);

            int rowDifference = Math.Abs(source.Row - destination.Row);
            int columnDifference = Math.Abs(source.Column - destination.Column);

            return (rowDifference == 1 && columnDifference == 0) ||
                   (rowDifference == 0 && columnDifference == 1) ||
                   (rowDifference == 1 && columnDifference == 1);
        }
    }
}
