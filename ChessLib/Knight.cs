using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessLib
{
    public class Knight : IPiece
    {
        public Knight(Color knightColor) {
            Color = knightColor;
            Abbreviation = Color == Color.Black ? "n" : "N";
        }

        public Color Color { get; }

        public string Abbreviation { get; }

        public bool CanMove(IBoardLocation source, IBoardLocation destination, bool isCapture)
        {
            int rowDifference = Math.Abs(destination.Row - source.Row);
            int columnDifference = Math.Abs(destination.Column - source.Column);

            return (rowDifference == 2 && columnDifference == 1)
                    || (rowDifference == 1 && columnDifference == 2);
        }

        public bool CanMove(IBoardLocation source, IBoardLocation destination, IChessState gameState)
        {
            bool isValid = false;

            //Basic move check
            if (CanMove(source, destination, false))
            {
                var destinationPiece = gameState.GetPieceAt(destination);

                if (destinationPiece == null)
                {
                    //Empty square
                    isValid = CanMove(source, destination, false);
                }
                else if(destinationPiece.Color != this.Color)
                {
                    //Capture enemy piece
                    isValid = CanMove(source, destination, false);
                }
            }
            return isValid;
        }
    }
}

