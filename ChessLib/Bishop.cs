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
        public Bishop(Color bishopColor)
        {
            Color = bishopColor;
            Abbreviation = Color == Color.Black ? "b" : "B";
        }

        public Color Color { get; }

        public string Abbreviation{ get; }

        public bool CanMove(IBoardLocation source, IBoardLocation destination, bool isCapture)
        {
            int rowDifference = Math.Abs(source.Row - destination.Row);
            int columnDifference = Math.Abs(source.Column - destination.Column);

            return (rowDifference > 0 && columnDifference > 0) && (rowDifference == columnDifference);
        }

        public bool CanMove(IBoardLocation source, IBoardLocation destination, IChessState gameState)
        {
            bool isValid = false;

            //Basic diagonal move check
            if(CanMove(source, destination, false))
            {
                int rowStep = destination.Row > source.Row ? 1 : -1;
                int colStep = destination.Column > source.Column ? 1 : -1;

                int currentRow = source.Row + rowStep;
                int currentColumn = source.Column + colStep;

                bool pathIsClear = true;

                //Check for blocking pieces diagonaly
                while (currentRow != destination.Row && currentColumn != destination.Column)
                {
                    var temp = new ChessBoardLocation(currentRow, currentColumn, "");
                    if (gameState.GetPieceAt(temp) != null)
                    {
                        pathIsClear = false;
                        break;
                    }

                    currentRow += rowStep;
                    currentColumn += colStep;
                }

                if (pathIsClear)
                {
                    var destinationPiece = gameState.GetPieceAt(destination);

                    if (destinationPiece == null)
                    {
                        //Empty square
                        isValid = CanMove(source, destination, false);
                    }
                    else if (destinationPiece.Color != this.Color)
                    {

                        //Capture enemy piece
                        isValid = CanMove(source, destination, true);
                    }
                }
            }
            return isValid;
        }
    }
}
