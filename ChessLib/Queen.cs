using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessLib
{
    public class Queen : IPiece
    {
        public Queen(Color queenColor)
        {
            Color = queenColor;
            Abbreviation = Color == Color.Black ? "q" : "Q";
        }

        public Color Color{ get; }

        public string Abbreviation{ get;}

        public bool CanMove(IBoardLocation source, IBoardLocation destination, bool isCapture)
        {
            int rowDifference = Math.Abs(source.Row - destination.Row);
            int columnDifference = Math.Abs(source.Column - destination.Column);


            return ((rowDifference > 0 && columnDifference > 0) && (rowDifference == columnDifference) ||             // Bishop movement
                    (source.Row == destination.Row || source.Column == destination.Column));                          // Rook movement
        }

        public bool CanMove(IBoardLocation source, IBoardLocation destination, IChessState gameState)
        {
            bool isValid = false;

            //Basic move check
            if (CanMove(source, destination, false))
            {
                int rowDifference = Math.Abs(source.Row - destination.Row);
                int columnDifference = Math.Abs(source.Column - destination.Column);

                bool pathIsClear = true;

                int currentRow;
                int currentColumn;

                // Checks if movement is Bishop movement
                if ((rowDifference > 0 && columnDifference > 0) && (rowDifference == columnDifference)) 
                {
                    int rowStep = destination.Row > source.Row ? 1 : -1;
                    int colStep = destination.Column > source.Column ? 1 : -1;

                    currentRow = source.Row + rowStep;
                    currentColumn = source.Column + colStep;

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
                }

                // Checks if movement is Rook movement
                else if ((source.Row == destination.Row || source.Column == destination.Column)) 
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

                    currentRow = source.Row + rowStep;
                    currentColumn = source.Column + colStep;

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
