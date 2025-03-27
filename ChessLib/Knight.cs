using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessLib
{
    public class Knight : IPiece
    {
        public Knight(Color knightColor) {
            Color = knightColor;
            Abbreviation = Color == Color.Black ? "n" : "N";
        }
        public Color Color { get; }
        public string Abbreviation { get; }

        Color IPiece.Color => throw new NotImplementedException();

        public bool CanMove(IBoardLocation source, IBoardLocation destination, bool isCapture)
        {
        //    int rowDifference = Math.Abs(destination.Row - source.Row};
        //    int columnDifference = Math.Abs(destination.Column - source.Column);
            
        ////Needs to be fixed
        //    return (rowDifference == 2 && columnDifference == 1) ||
        //         (rowDifference == 1 && columnDifference == 2);
            return true;
        }

        public bool CanMove(IBoardLocation source, IBoardLocation destination, IChessState gameState)
        {
            throw new NotImplementedException();
        }
    }
}

