using System.Drawing;

namespace ChessLib
{
    public class Rook : IPiece
    {
        public Color  _color { get; }
        public string _abrev { get; }
        public bool HasMoved { get; set; }

        public Rook(Color color)
        {
            _color = color;
            HasMoved = false;
            _abrev = _color == Color.Black ? "r" : "R";
        }

        public bool CanMove(IBoardLocation source, IBoardLocation destination, bool isCapture)
        {
            // A rook moves either horizontally or vertically
            return source.Row == destination.Row || source.Col == destination.Col;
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
                    colStep = destination.Col > source.Col ? 1 : -1;
                }
                //Vertival movement
                else if (source.Col == destination.Col)
                {
                    rowStep = destination.Row > source.Row ? 1 : -1;
                }

                int currentRow = source.Row + rowStep;
                int currentColumn = source.Col + colStep;

                bool pathIsClear = true;

                //Check for blocking pieces
                while (currentRow != destination.Row || currentColumn != destination.Col)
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
