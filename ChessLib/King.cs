using System.Drawing;

namespace ChessLib
{
    public class King : IPiece
    {
        public Color  _color { get; }
        public string _abrev { get; }
        public bool HasMoved { get; set; }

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

                //Checks if the path is clear
                isValid = gameState.DestinationCheck(source, destination,
                    gameState, pathIsClear, this);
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
