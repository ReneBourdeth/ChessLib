using System.Drawing;

namespace ChessLib
{
    public class Bishop : IPiece
    {
        public Color  _color { get; }
        public string _abrev { get; }

        public Bishop(Color col)
        {
            _color = col;
            _abrev = _color == Color.Black ? "b" : "B";
        }

        public bool CanMove(IBoardLocation source, IBoardLocation destination, bool isCapture)
        {
            return false;
        }

        public bool CanMove(IBoardLocation source, IBoardLocation destination, IChessState gameState)
        {
            int rowDifference = Math.Abs(source.Row - destination.Row);
            int columnDifference = Math.Abs(source.Col - destination.Col);

            return (rowDifference > 0 && columnDifference > 0) && (rowDifference == columnDifference);
        }
    }
}
