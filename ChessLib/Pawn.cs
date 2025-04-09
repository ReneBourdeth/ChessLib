using System.Data;
using System.Drawing;

namespace ChessLib
{
    public class Pawn : IPiece
    {
        public Color  _color { get; }
        public string _abrev { get; }

        public Pawn(Color color)
        {
            _color = color;
            _abrev = _color == Color.Black ? "p" : "P";
        }

        public bool CanMove(IBoardLocation source, IBoardLocation destination, bool isCapture)
        {
            throw new NotImplementedException();
        }

        public bool CanMove(IBoardLocation source, IBoardLocation destination, IChessState state)
        {


            /*
               Difference = Source - Destination;

            Row Difference = Destination.Row - Source.Row

            Col Difference = Destination.Col - Source.Col


             */

            int RowDifference = destination.Row - source.Row;
            int ColDifference = destination.Col - destination.Col;
            IPiece DestinationPiece = state[destination];

            bool result = false;
            //these are the rules for moving the pawn
     
            bool ColStaysTheSame = ColDifference == 0;
            bool MovedOne = RowDifference == 1;
            bool MovedTwo = RowDifference == 2;
            bool destinationIsEmpty = DestinationPiece == null;
            bool hasNotMoved = source.Row == 1;

            //if the column stays the same 
            if (ColStaysTheSame)
            {
                if (destinationIsEmpty)
                {
                    // if the pawn has not moved from the starting position 
                    if (hasNotMoved)
                    {
                        if (MovedOne || MovedTwo) { result = true; }
                    }
                    else
                    {
                        if (MovedOne) { result = true; }
                    }
                }
            }

            return result;
        }
    }
}
