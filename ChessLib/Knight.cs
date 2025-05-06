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
                //Checks if the path is clear
                isValid = gameState.DestinationCheck(source, destination,
                    gameState, true, this);
            }

            // checks if the move is a valid turn
            if (isValid == true)
            {
                isValid = gameState.MovementTurn(this);
            }

            return isValid;
        }
    }
}

