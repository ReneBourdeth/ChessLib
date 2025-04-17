using System.Drawing;

namespace ChessLib
{
    public interface IPiece
    {
        public Color  _color { get; }
        public string _abrev { get; }

        public bool CanMove(IBoardLocation source, IBoardLocation destination, bool isCapture);
        public bool CanMove(IBoardLocation source, IBoardLocation destination, IChessState state);
    }
}
