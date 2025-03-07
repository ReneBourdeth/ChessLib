using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessLib
{
    public class King : IPiece
    {
        public King(Color kingColor)
        {
            Color = kingColor;
            if (Color == Color.Black)
            {
                Abbreviation = "k";
            }
            else
            {
                Abbreviation = "K";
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
            int rowDifference = Math.Abs(source.Row - destination.Row);
            int columnDifference = Math.Abs(source.Column - destination.Column);
            
            return (rowDifference == 1 && columnDifference == 0) ||
                   (rowDifference == 0 && columnDifference == 1) ||
                   (rowDifference == 1 && columnDifference == 1);
        }
    }
}
