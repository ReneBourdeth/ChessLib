using ChessClubClient;
using ChessLib;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace ChessControl
{
    public partial class ChessBoardControl : UserControl
    {
        private const int nRows = 8;
        private const float fRows = nRows;

        private const int nColumns = 8;
        private const float fColumns = nColumns;

        public ChessBoardControl()
        {
            _chessState = new ChessState(nRows, nColumns);
            // _chessState.GameStateString = _initialPositionInFEN;
            _sq = new ChessBoard(nRows, nColumns);
            _movingPieceStatus = new MovingPieceStatus();

            InitializeComponent();
            CreateBitmaps();
            // SetupBoard();
            Paint += ChessBoard_Paint;
            MouseDown += ChessBoardControl_MouseDown;
            MouseUp += ChessBoardControl_MouseUp;
            MouseMove += ChessBoardControl_MouseMove;
            KeyDown += ChessBoardControl_KeyDown;

            ResizeRedraw = true;
            DoubleBuffered = true;
        }

        private void ChessBoardControl_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue != 'R')
            {
                OpenFileDialog dialog = new OpenFileDialog();
                dialog.Filter = "Chess FEN | *.fen";
                dialog.ShowDialog();
                if (dialog.FileName != null)
                {
                    FileInfo info = new FileInfo(dialog.FileName);

                    if (info.Exists)
                    {
                        StreamReader reader = new StreamReader(info.FullName);
                        _resetPosition = reader.ReadLine();
                        _chessState.GameStateString = _resetPosition;
                        Invalidate();
                    }
                }
            }
            else
            {
                _chessState.GameStateString = _resetPosition;
                _highlightedSquares.Clear();
                Invalidate();
            }
        }

        private bool IsOnBoard(int row, int column)
        {
            return (row >= 0 && row < nRows) && (column >= 0 && column < nColumns);
        }

        private void ChessBoardControl_MouseUp(object sender, MouseEventArgs e)
        {
            float movingStartRow;
            float movingStartColumn;
            GetMouseInWorldCoordinatesF(out movingStartRow, out movingStartColumn,
                _movingPieceStatus.DeviceStartLocation.X, _movingPieceStatus.DeviceStartLocation.Y);
            float rowRemainder = movingStartRow - ((int)movingStartRow);
            float columnRemainder = movingStartColumn - ((int)movingStartColumn);
            float rowCorrection = rowRemainder - .5f;
            float columnCorrection = columnRemainder - .5f;

            int destinationRow;
            int destinationColumn;
            GetMouseInWorldCoordinates(out destinationRow, out destinationColumn, e.X, e.Y,
                rowCorrection, columnCorrection);

            if (_movingPieceStatus.IsSelected)
            {
                // If the destination square is on the board and not where piece was selected
                // and the move is legal
                if (IsOnBoard(destinationRow, destinationColumn) &&
                     _movingPieceStatus.PieceHasChangedSquares(destinationRow, destinationColumn) &&
                     _chessState.CanMove(_sq[_movingPieceStatus.StartRow,
                                                _movingPieceStatus.StartColumn],
                                         _sq[destinationRow, destinationColumn])
                      )
                {
                    // Update the piece location
                    _chessState[destinationRow, destinationColumn] = _movingPieceStatus.ThePiece;
                    _chessState[_movingPieceStatus.StartRow, _movingPieceStatus.StartColumn] = null;

                    // Highlight the destination square
                    _highlightedSquares.Add(new Point(destinationColumn, destinationRow));
                }
                else
                {
                    // Put the piece back where it was.

                    _highlightedSquares.Clear();

                    _chessState[_movingPieceStatus.StartRow,
                        _movingPieceStatus.StartColumn]
                        = _movingPieceStatus.ThePiece;
                }

                _movingPieceStatus.DeselectPiece();
                Invalidate();
            }
        }

        private void ChessBoardControl_MouseMove(object sender, MouseEventArgs e)
        {
            if (_movingPieceStatus.IsSelected)
            {
                _movingPieceStatus.DraggedToLocation = new Point(e.X, e.Y);
                Invalidate();
            }
        }

        private void GetMouseInWorldCoordinatesF(out float row, out float column,
            int x, int y)
        {
            using (Graphics graphics = CreateGraphics())
            {
                SetWorldCoordinates(graphics);

                PointF[] coordinates = new PointF[1] { new Point(x, y) };
                graphics.TransformPoints(CoordinateSpace.World,
                    CoordinateSpace.Device, coordinates);
                row = coordinates[0].Y;
                column = coordinates[0].X;
            }
        }

        private void GetMouseInWorldCoordinates(out int row, out int column,
            int x, int y, float rowCorrection = 0.0f, float columnCorrection = 0.0f)
        {
            using (Graphics graphics = CreateGraphics())
            {
                SetWorldCoordinates(graphics);

                PointF[] coordinates = new PointF[1] { new Point(x, y) };
                graphics.TransformPoints(CoordinateSpace.World,
                    CoordinateSpace.Device, coordinates);
                row = (int)(coordinates[0].Y - rowCorrection);
                column = (int)(coordinates[0].X - columnCorrection);
            }
        }

        private void ChessBoardControl_MouseDown(object sender, MouseEventArgs e)
        {
            int row;
            int column;
            GetMouseInWorldCoordinates(out row, out column, e.X, e.Y);


            if ((row >= 0 && row < nRows) &&
                (column >= 0 && column < nColumns))
            {

                if (_chessState[row, column] != null)
                {
                    _highlightedSquares.Clear();
                    _clickedSquare = new Point(column, row);
                    _highlightedSquares.Add(new Point(column, row));

                    _movingPieceStatus.SelectPiece(row, column,
                        _chessState[row, column],
                        _pieceBitmaps[_chessState[row, column].Abbreviation],
                        new Point(e.X, e.Y));
                }
            }
        }



        private void CreateBitmaps()
        {
            _pieceBitmaps.Add("p", Resource1.blackPawn);
            _pieceBitmaps.Add("n", Resource1.blackKnight);
            _pieceBitmaps.Add("b", Resource1.blackBishop);
            _pieceBitmaps.Add("r", Resource1.blackRook);
            _pieceBitmaps.Add("q", Resource1.blackQueen);
            _pieceBitmaps.Add("k", Resource1.blackKing);

            _pieceBitmaps.Add("P", Resource1.whitePawn);
            _pieceBitmaps.Add("N", Resource1.whiteKnight);
            _pieceBitmaps.Add("B", Resource1.whiteBishop);
            _pieceBitmaps.Add("R", Resource1.whiteRook);
            _pieceBitmaps.Add("Q", Resource1.whiteQueen);
            _pieceBitmaps.Add("K", Resource1.whiteKing);

            foreach (string abbrev in _pieceBitmaps.Keys)
            {
                Bitmap map = _pieceBitmaps[abbrev];
                map.MakeTransparent(Color.LightGray);
            }
        }

        public void SetupBoard()
        {
            _chessState[_sq["a8"]] = new Rook(Color.Black);
            _chessState[_sq["h8"]] = new Rook(Color.Black);
            _chessState[_sq["a1"]] = new Rook(Color.White);
            _chessState[_sq["h1"]] = new Rook(Color.White);

            _chessState[_sq["b8"]] = new Knight(Color.Black);
            _chessState[_sq["g8"]] = new Knight(Color.Black);
            _chessState[_sq["b1"]] = new Knight(Color.White);
            _chessState[_sq["g1"]] = new Knight(Color.White);

            _chessState[_sq["c8"]] = new Bishop(Color.Black);
            _chessState[_sq["f8"]] = new Bishop(Color.Black);
            _chessState[_sq["c1"]] = new Bishop(Color.White);
            _chessState[_sq["f1"]] = new Bishop(Color.White);

            _chessState[_sq["d8"]] = new Queen(Color.Black);
            _chessState[_sq["e8"]] = new King(Color.Black);
            _chessState[_sq["d1"]] = new Queen(Color.White);
            _chessState[_sq["e1"]] = new King(Color.White);

            for (int i = 0; i < nColumns; i++)
            {
                _chessState[1, i] = new Pawn(Color.Black);
                _chessState[6, i] = new Pawn(Color.White);
            }

            Invalidate();
        }


        private void SetWorldCoordinates(Graphics graphics)
        {
            //float marginPercent = .075f;
            //float margin = Width * marginPercent;
            //graphics.TranslateTransform(margin / 2.0f, margin / 2.0f);
            // int width = Width - (int) margin;
            // int height = Height - (int) margin;
            graphics.ScaleTransform(Width / fColumns, Height / fColumns);
        }

        private Brush SwitchBrush(Brush currentBrush)
        {
            return (currentBrush == LightSquareBrush) ?
                 DarkSquareBrush : LightSquareBrush;
        }

        private void DrawLines(Graphics graphics)
        {
            float penWidth = .05f;
            Pen pen = new Pen(Brushes.Black, penWidth);

            // Draw lines between rows
            for (int row = 0; row <= nRows; ++row)
            {
                graphics.DrawLine(pen, 0, row, nColumns, row);
            }

            // Draw lines between columns
            for (int column = 0; column <= nColumns; ++column)
            {
                graphics.DrawLine(pen, column, 0, column, nRows);
            }

        }

        private void DrawPieces(Graphics graphics)
        {
            for (int row = 0; row < nRows; ++row)
            {
                for (int column = 0; column < nColumns; column++)
                {
                    if (_chessState[row, column] != null
                    && !_movingPieceStatus.IsMoving(row, column))
                    {
                        graphics.DrawImage(
                            _pieceBitmaps[_chessState[row, column].Abbreviation],
                            column, row, 1, 1);
                    }
                }
            }
        }

        private void DrawHighlightedSquares(Graphics graphics)
        {
            Pen pen = new Pen(Brushes.OrangeRed, .075f);
            foreach (Point square in _highlightedSquares)
            {
                graphics.DrawRectangle(pen, new Rectangle(square.X, square.Y, 1, 1));
            }
        }

        private void ChessBoard_Paint(object sender, PaintEventArgs e)
        {

            Graphics graphics = e.Graphics;
            SetWorldCoordinates(graphics);
            DrawSquares(graphics, LightSquareBrush);
            DrawLines(graphics);
            DrawPieces(graphics);
            DrawHighlightedSquares(graphics);
            DrawMovingPiece(graphics);
        }

        private void DrawMovingPiece(Graphics graphics)
        {
            if (_movingPieceStatus.IsSelected)
            {
                // Get current location in world coordinates
                float currentY;
                float currentX;
                GetMouseInWorldCoordinatesF(out currentY, out currentX, _movingPieceStatus.DraggedToLocation.X,
                    _movingPieceStatus.DraggedToLocation.Y);

                // get start location in world coordinates
                float startY;
                float startX;
                GetMouseInWorldCoordinatesF(out startY, out startX, _movingPieceStatus.DeviceStartLocation.X,
                    _movingPieceStatus.DeviceStartLocation.Y);

                // Compute the change
                float deltaX = currentX - startX;
                float deltaY = currentY - startY;

                // Draw the piece
                graphics.DrawImage(_movingPieceStatus.Bitmap,
                    _clickedSquare.X + deltaX, _clickedSquare.Y + deltaY, 1, 1);
            }
        }

        private void DrawSquares(Graphics graphics, Brush currentBrush)
        {
            for (int row = 0; row < nRows; ++row)
            {
                for (int column = 0; column < nColumns; column++)
                {
                    graphics.FillRectangle(currentBrush,
                        new RectangleF(column, row, 1, 1));
                    currentBrush = SwitchBrush(currentBrush);
                }
                currentBrush = SwitchBrush(currentBrush);
            }
        }

        readonly string _initialPositionInFEN =
            "rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq - 0 1";

        public string _resetPosition =
            "rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq - 0 1";

        private Point _clickedSquare;

        MovingPieceStatus _movingPieceStatus = new MovingPieceStatus();


        public IChessState _chessState;
        public Brush LightSquareBrush { get; set; } = new SolidBrush(Color.Bisque);
        public Brush DarkSquareBrush { get; set; } = new SolidBrush(Color.DarkGreen);
        private Dictionary<string, Bitmap> _pieceBitmaps = new Dictionary<string, Bitmap>();
        private List<Point> _highlightedSquares = new List<Point>();
        private ChessBoard _sq;
    }

}
