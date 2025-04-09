using System.Drawing;

namespace ChessLib
{
    public class Rook : IPiece
    {
        public Color  _color { get; }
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
            return false; 
        }

        public bool CanMove(IBoardLocation source, IBoardLocation destination, IChessState gameState)
        {
            // A rook moves either horizontally or vertically
            return source.Row == destination.Row || source.Col == destination.Col;
        }

    }
}
