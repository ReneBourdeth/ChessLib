using System.Drawing;

namespace ChessLib
{
    public class Queen : IPiece
    {
        public Color _color { get; }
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

                // Checks if movement is Bishop movement
                if ((rowDifference > 0 && columnDifference > 0) && (rowDifference == columnDifference))
                {
                    //Checks for blocking pieces diagonally and path is clear
                    pathIsClear = gameState.MovementIsDiagonalAndClear(source, destination, gameState);
                }

                // Checks if movement is Rook movement
                else if ((source.Row == destination.Row || source.Col == destination.Col))
                {
                    //Checks for blocking pieces horizontally and vetically and path is clear
                    pathIsClear = gameState.MovementIsHorVerAndClear(source, destination, gameState);
                }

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