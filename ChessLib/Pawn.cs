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
            throw new NotImplementedException();
        }
    }
}
