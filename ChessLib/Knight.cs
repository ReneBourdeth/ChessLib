using System.Drawing;

namespace ChessLib
{
    public class Knight : IPiece
    {
        public Color  _color { get; }
        public string _abrev { get; }

        public Knight(Color color) 
        {
            _color = color;
            _abrev = _color == Color.Black ? "n" : "N";
        }

        public bool CanMove(IBoardLocation source, IBoardLocation destination, bool isCapture)
        {
            int rowDifference = Math.Abs(destination.Row - source.Row);
            int columnDifference = Math.Abs(destination.Col - source.Col);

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
                else if(destinationPiece._color != this._color)
                {
                    //Capture enemy piece
                    isValid = CanMove(source, destination, false);
                }
            }

            return isValid;
        }
    }
}

