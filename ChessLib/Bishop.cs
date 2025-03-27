using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessLib
{
    public class Bishop : IPiece
    {
        public Bishop(Color bishopColor)
        {
            Color = bishopColor;
            if (Color == Color.Black)
            {
                Abbreviation = "b";
            }
            else
            {
                Abbreviation = "B";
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

            return (rowDifference > 0 && columnDifference > 0) && (rowDifference == columnDifference);
        }

        public bool CanMove(IBoardLocation source, IBoardLocation destination, IChessState gameState)
        {
            throw new NotImplementedException();
        }
    }
}
