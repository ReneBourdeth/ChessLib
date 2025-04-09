using System.Drawing;

namespace ChessLib
{
    public class King : IPiece
    {
        public Color  _color { get; }
        public string _abrev { get; }
        public bool HasMoved {  get; set; }

        public King(Color color)
        {
            _color = color;
            HasMoved = false;
            _abrev = _color == Color.Black ? "k" : "K";
        }

        public bool CanMove(IBoardLocation source, IBoardLocation destination, bool isCapture)
        {
            int rowDifference = Math.Abs(source.Row - destination.Row);
            int columnDifference = Math.Abs(source.Col - destination.Col);


            return ((rowDifference < 2 && rowDifference > -2) && (columnDifference < 2 && columnDifference > -2));
        }

        public bool CanMove(IBoardLocation source, IBoardLocation destination, IChessState gameState)
        {
            bool isValid = false;
            
            if (CanMove(source, destination, false))
            {

                int rowDifference = Math.Abs(source.Row - destination.Row);
                int columnDifference = Math.Abs(source.Col - destination.Col);

                bool pathIsClear = true;
                var destinationPiece = gameState.GetPieceAt(destination);


                // checks if new destination is empty or occupied by a piece of the color 
                if (gameState.GetPieceAt(destination) != null)
                {
                    if (gameState.GetPieceAt(destination)._color == this._color)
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
                    else if (destinationPiece._color != this._color)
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
