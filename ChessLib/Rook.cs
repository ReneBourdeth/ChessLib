using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessLib
{
    public class Rook : IPiece
    {
        public bool HasMoved {  get; set; } 
        public Rook(Color rookColor)
        {
            Color = rookColor;
            HasMoved = false;
            Abbreviation = Color == Color.Black ? "r" : "R";
        }

        public Color Color { get; }

        public string Abbreviation { get; }

        public bool CanMove(IBoardLocation source, IBoardLocation destination, bool isCapture)
        {
            // A rook moves either horizontally or vertically
            return source.Row == destination.Row || source.Column == destination.Column;
        }

        public bool CanMove(IBoardLocation source, IBoardLocation destination, IChessState gameState)
        {
            bool isValid = false;

            //Basic move check
            if (CanMove(source, destination, false))
            {
                int rowStep = 0;
                int colStep = 0;

                //Horizontal Movement
                if (source.Row == destination.Row)
                {
                    colStep = destination.Column > source.Column ? 1 : -1;
                }
                //Vertival movement
                else if (source.Column == destination.Column)
                {
                    rowStep = destination.Row > source.Row ? 1 : -1;
                }

                int currentRow = source.Row + rowStep;
                int currentColumn = source.Column + colStep;

                bool pathIsClear = true;

                //Check for blocking pieces
                while (currentRow != destination.Row || currentColumn != destination.Column)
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
