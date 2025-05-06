using System.Drawing;

namespace ChessLib
{
    public class Rook : IPiece
    {
        public Color _color { get; }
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
                //Checks for blocking pieces horizontally and vetically and path is clear
                bool pathIsClear = gameState.MovementIsHorVerAndClear(source, destination, gameState);

                //Checks if the destination is clear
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
