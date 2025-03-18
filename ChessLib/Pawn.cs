using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessLib
{
    public class Pawn:IPiece
    {
        public Pawn(Color pawnColor)
        {
            Color = pawnColor;
            Abbreviation = Color == Color.Black ? "p" : "P";
        }

        public Color Color { get; }
        public string Abbreviation { get; }

        Color IPiece.Color => throw new NotImplementedException();

        public bool CanMove(IBoardLocation source, IBoardLocation destination, bool isCapture)
        {
            int direction = Color == Color.White ? -1 : 1;
            int rowDifference = destination.Row - source.Row;
            int columnDifference = Math.Abs(destination.Column - source.Column);

            if (isCapture)
            {
                // Pawn captures diagonally
                return rowDifference == direction && columnDifference == 1;
            }
            else
            {
                // Pawn moves forward one step, or two steps from starting position
                bool firstMove = (Color == Color.White && source.Row == 6) || (Color == Color.Black && source.Row == 1);
                return (rowDifference == direction && columnDifference == 0) || (firstMove && rowDifference == 2 * direction && columnDifference == 0);
            }
        }

        public bool CanMove(IBoardLocation source, IBoardLocation destination, IChessState gameState)
        {
            throw new NotImplementedException();
        }
    }
}
