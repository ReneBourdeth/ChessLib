using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessLib
{
    public class Rook : IPiece
    {
        public bool HasMoved {  get; set; } 
        public Rook(Color rookColor)
        {
            Color = rookColor;
            HasMoved = false;
            Abbreviation = Color == Color.Black ? "r" : "R";
        }

        public Color Color { get; }
        public string Abbreviation { get; }

        Color IPiece.Color => throw new NotImplementedException();

        public bool CanMove(IBoardLocation source, IBoardLocation destination, bool isCapture)
        {
            // A rook moves either horizontally or vertically
            return false; 
        }

        public bool CanMove(IBoardLocation source, IBoardLocation destination, IChessState gameState)
        {
            // A rook moves either horizontally or vertically
            return source.Row == destination.Row || source.Column == destination.Column;
        }
    }
}
