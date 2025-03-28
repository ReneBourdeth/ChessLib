using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessLib
{
    public class Queen : IPiece
    {
        public Queen(Color queenColor)
        {
            Color = queenColor;
            if (Color == Color.Black)
            {
                Abbreviation = "q";
            }
            else
            {
                Abbreviation = "Q";
            }
        }

        public Color Color
        {
            get;
        }

        public string Abbreviation
        {
            get;
        }

        public bool CanMove(IBoardLocation source, IBoardLocation destination, bool isCapture)
        {
            //We need to implement can move of which pieces can be captured
            return false;
        }

        public bool CanMove(IBoardLocation source, IBoardLocation destination, IChessState gameState)
        {
            int rowDifference = Math.Abs(source.Row - destination.Row);
            int columnDifference = Math.Abs(source.Column - destination.Column);

            return (rowDifference == 1 && columnDifference == 0) || // king movement 
                   (rowDifference == 0 && columnDifference == 1) ||
                   (rowDifference == 1 && columnDifference == 1) ||
                   source.Row == destination.Row || // rook movement
                   source.Column == destination.Column ||
                   (rowDifference > 0 && columnDifference > 0) && (rowDifference == columnDifference); // bishop movement
        }
    }
}
