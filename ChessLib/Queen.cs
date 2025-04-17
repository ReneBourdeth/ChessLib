using System.Drawing;

namespace ChessLib
{
    public class Queen : IPiece
    {
        public Color  _color { get; }
        public string _abrev { get; }

        public Queen(Color color)
        {
            _color = color;
            _abrev = _color == Color.Black ? "q" : "Q";
        }

        public bool CanMove(IBoardLocation source, IBoardLocation destination, bool isCapture)
        {
            int rowDifference = Math.Abs(source.Row - destination.Row);
            int columnDifference = Math.Abs(source.Col - destination.Col);


            return ((rowDifference > 0 && columnDifference > 0) && (rowDifference == columnDifference) ||             // Bishop movement
                    (source.Row == destination.Row || source.Col == destination.Col));                          // Rook movement
        }

        public bool CanMove(IBoardLocation source, IBoardLocation destination, IChessState gameState)
        {
            bool isValid = false;

            //Basic move check
            if (CanMove(source, destination, false))
            {
                int rowDifference = Math.Abs(source.Row - destination.Row);
                int columnDifference = Math.Abs(source.Col - destination.Col);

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
                    var destinationPiece = gameState[destination];

                    if (destinationPiece == null)
                    {
                        //Empty square
                        isValid = CanMove(source, destination, false);
                    }
                    else if (destinationPiece._color != this._color)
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
