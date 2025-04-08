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

        public Color Color { get;}

        public string Abbreviation{ get;}

        public bool CanMove(IBoardLocation source, IBoardLocation destination, bool isCapture)
        {
            int rowDifference = Math.Abs(source.Row - destination.Row);
            int columnDifference = Math.Abs(source.Column - destination.Column);


            return ((rowDifference < 2 && rowDifference > -2) && (columnDifference < 2 && columnDifference > -2));
        }

        public bool CanMove(IBoardLocation source, IBoardLocation destination, IChessState gameState)
        {
            bool isValid = false;
            
            if (CanMove(source, destination, false))
            {

                int rowDifference = Math.Abs(source.Row - destination.Row);
                int columnDifference = Math.Abs(source.Column - destination.Column);

                bool pathIsClear = true;
                var destinationPiece = gameState.GetPieceAt(destination);


                // checks if new destination is empty or occupied by a piece of the color 
                if (gameState.GetPieceAt(destination) != null)
                {
                    if (gameState.GetPieceAt(destination).Color == this.Color)
                    {
                        pathIsClear = false;
                    }
                }

                if (pathIsClear)
                {
                    if (destinationPiece == null)
                    {
                        // Empty square
                        isValid = CanMove(source, destination, false);
                    }
                    else if (destinationPiece.Color != this.Color)
                    {
                        // Capture enemy piece
                        isValid = CanMove(source, destination, true);
                    }
                }

            
            }
            return isValid;
        }
    }
}
