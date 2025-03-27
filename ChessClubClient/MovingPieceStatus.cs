using ChessLib;
using System.Drawing;

namespace ChessControl
{
    class MovingPieceStatus
    {
        public MovingPieceStatus()
        {
            IsSelected = false;
            DeviceStartLocation = new Point();
            WorldStartLocation = new Point();
            DraggedToLocation = new Point();
        }

        public void SelectPiece(int row, int column, IPiece piece, Bitmap bitmap,
            Point deviceLocation)
        {
            Bitmap = bitmap;
            WorldStartLocation = new Point(column, row);
            DeviceStartLocation = deviceLocation;
            ThePiece = piece;
            IsSelected = true;
        }

        public bool PieceHasChangedSquares(int row, int column)
        {
            return (row != WorldStartLocation.Y ||
                    column != WorldStartLocation.X);
        }

        public bool IsMoving(int row, int column)
        {
            return IsSelected &&
                row == StartRow && column == StartColumn;
        }

        public void DeselectPiece()
        {
            IsSelected = false;
        }

        public Bitmap Bitmap { get; set; }
        public char Abbreviation { get; set; }
        public bool IsSelected { get; set; }
        public Point DraggedToLocation { get; set; }
        public Point WorldStartLocation { private get; set; }
        public int StartRow { get { return WorldStartLocation.Y; } }
        public int StartColumn { get { return WorldStartLocation.X; } }
        public Point DeviceStartLocation { get; set; }
        public IPiece ThePiece { get; set; }
    }
}

