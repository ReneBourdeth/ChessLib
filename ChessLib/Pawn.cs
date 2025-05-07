using System.Data;
using System.Drawing;

namespace ChessLib
{
    public class Pawn : IPiece
    {
        public Color  _color { get; }
        public string _abrev { get; }
        public bool HasMoved { get; set; }

        public Pawn(Color color)
        {
            _color = color;
            HasMoved = false;
            _abrev = _color == Color.Black ? "p" : "P";
        }

        public bool CanMove(IBoardLocation source, IBoardLocation destination, bool isCapture)
        {
            throw new NotImplementedException();
        }

        public bool CanMove(IBoardLocation source, IBoardLocation destination, IChessState state)
        {
            int moveDirection = 0; 
            int startRow = 0;

            if (this._color == Color.Black)
            {
                moveDirection = 1;
                startRow = 1;
            }
            else
            {
                moveDirection = -1;
                startRow = 6;
            }

            int RowDifference = destination.Row - source.Row;
            int ColDifference = destination.Col - source.Col;
            IPiece DestinationPiece = state[destination];

            bool result = false;
            //these are the rules for moving the pawn
     
            bool ColStaysTheSame = ColDifference == 0;
            bool MovedOne = RowDifference == (1 * moveDirection);
            bool MovedTwo = RowDifference == (2 * moveDirection);
            bool destinationIsEmpty = DestinationPiece == null;
            bool hasNotMoved = source.Row == startRow;
            bool diagonalMove = Math.Abs(ColDifference) == 1 && MovedOne;

            bool canMoveTwo = true;
          
            if (MovedTwo)
            {
                var jumpedSquare = new ChessBoardLocation(source.Row + moveDirection, source.Col, "");
                canMoveTwo = (state.GetPieceAt(jumpedSquare) == null);
            }

            //if the column stays the same 
            if (ColStaysTheSame)
            {
                if (destinationIsEmpty)
                {
                    // if the pawn has not moved from the starting position 
                    if (hasNotMoved && canMoveTwo)
                    {
                        if (MovedOne || MovedTwo) { result = true; }
                    }
                    else
                    {
                        if (MovedOne) { result = true; }
                    }
                     
                }
            }

            if (diagonalMove)
            {
                // Check if destination contains an opponent's piece
                if (DestinationPiece != null && DestinationPiece._color != this._color)
                {
                    result = true;  // The pawn can capture the opponent's piece
                }
            }

            // checks if the move is a valid turn
            if (result == true)
            {
                result = state.MovementTurn(this);
            }
            
            return result;
        }
    }
}
