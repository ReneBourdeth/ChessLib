using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessLib
{
    public class ChessState : IChessState
    {
        private IPiece[,] _theBoard;

        public int MoveNumber { get; set; }
        public int DrawCount { get; set; }
        public int nColumns { get; set; }
        public int nRows { get; set; }

        private int _colorTurn = 0; // Default value is 0 (White)  
        public int colorTurn
        {
            get => _colorTurn;
            set => _colorTurn = value;
        }

        //--------------------------------------------------------||
        //----[ Special Rules ]-----------------------------------||
        //--------------------------------------------------------||

        public IBoardLocation? EnPassantSquare { get; set; }
        public bool WhiteToMove { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        //public bool[] CanCastleKingSide { get; set; } = { false, false };
        public bool[] CanCastleQueenSide { get; set; } = { false, false };
        public bool DoesMovePutKingInCheck(Color color, IBoardLocation source, IBoardLocation destination)
        {
            bool isInCheck = false;

            //Clones the game
            var clonedChessState = (ChessState)this.Clone();

            //Moves the piece on the cloned board
            IPiece pieceToMove = clonedChessState[source];
            clonedChessState[destination] = pieceToMove;
            clonedChessState[source] = null;

            //Finds king position
            IBoardLocation? kingLocation = null;
            for (int row = 0; row < clonedChessState.nRows; row++)
            {
                for (int col = 0; col < clonedChessState.nColumns; col++)
                {
                    IPiece piece = clonedChessState[row, col];
                    if (piece is King && piece._color == color)
                    {
                        kingLocation = new ChessBoardLocation(row, col, "");
                        break;
                    }
                }
                if (kingLocation != null)
                    break;
            }

            // If king not found (should never happen in valid games)
            if (kingLocation == null)
                isInCheck = true;

            // Check all opponent pieces to see if any can attack the king
            for (int row = 0; row < clonedChessState.nRows; row++)
            {
                for (int col = 0; col < clonedChessState.nColumns; col++)
                {
                    IPiece attacker = clonedChessState[row, col];
                    if (attacker != null && attacker._color != color)
                    {
                        var attackerLoc = new ChessBoardLocation(row, col, "");
                        if (attacker.CanMove(attackerLoc, kingLocation, clonedChessState))
                        {
                            isInCheck = true;
                            break;
                        }
                    }
                }
                if (isInCheck)
                    break;
            }

            return isInCheck;
        }

        //Working on CanCastleKingSide currently
        //All work by Namrata
        public bool[] CanCastleKingSide
        {
            get
            {
                return new bool[]
                {
            CanCastleKingSideForColor(Color.White),
            CanCastleKingSideForColor(Color.Black)
                };
            }
            set { }
        }

        //All work by Namrata
        private bool CanCastleKingSideForColor(Color color)
        {
            bool canCastle = true;

            int row = (color == Color.White) ? 7 : 0;  // White starts at row 7 (a1), Black at row 0 (a8)
            var king = _theBoard[row, 4] as King;      // King starts at column 4 (e1/e8)
            var rook = _theBoard[row, 7] as Rook;      // Kingside Rook at column 7 (h1/h8)

            // Check if king/rook exist, match color, and haven't moved
            if (king == null || rook == null || king._color != color || rook._color != color)
                canCastle = false;
            else if (king.HasMoved || rook.HasMoved)
                canCastle = false;
            else
            {
                // Check if squares between king and rook are empty (columns 5 and 6)
                for (int col = 5; col <= 6; col++)
                {
                    if (_theBoard[row, col] != null)
                    {
                        canCastle = false;
                        break;
                    }
                }
            }
            return canCastle;
        }

        //--------------------------------------------------------||
        //----[ Constructors ]------------------------------------||
        //--------------------------------------------------------||

        //temporarily nullable - need to implement ConvertStateToString function
        public string? GameStateString { get; set; }

        public ChessState(int nRow, int nCol)
        {
            nRows = nRow;
            nColumns = nCol;
            _theBoard = new IPiece[nRow, nCol];
        }

        public void InitializeBoard()
        {
            for (int row = 0; row < nRows; row++)
                for (int col = 0; col < nColumns; col++)
                    _theBoard[row, col] = null;
        }

        //--------------------------------------------------------||
        //----[ Board Accessors ]---------------------------------||
        //--------------------------------------------------------||

        public IPiece GetPieceAt(IBoardLocation destination)
        {
            return _theBoard[destination.Row, destination.Col];
        }

        public IPiece this[int row, int col]
        {
            get { return _theBoard[row, col]; }
            set { _theBoard[row, col] = value; }
        }

        public IPiece this[IBoardLocation location]
        {
            get => _theBoard[location.Row, location.Col];
            set => _theBoard[location.Row, location.Col] = value;
        }

        public IPiece this[string squareName]
        {
            get
            {
                (int row, int col) coords = ConvertSquareNameToCoordinates(squareName);
                return _theBoard[coords.row, coords.col];
            }
            set
            {
                (int row, int col) coords = ConvertSquareNameToCoordinates(squareName);
                _theBoard[coords.row, coords.col] = value;
            }
        }

        //--------------------------------------------------------||
        //----[ Movement Checking ]-------------------------------||
        //--------------------------------------------------------||

        public bool CanMove(IBoardLocation source, IBoardLocation destination)
        {
            IPiece moved = this[source];
            return moved != null && moved.CanMove(source, destination, this);
        }
        //public bool CanMove(IBoardLocation source, IBoardLocation destination)
        //{
        //    bool canMove = false;
        //    if (this[source] != null)
        //    {
        //        canMove = this[source].CanMove(source, destination, this);
        //    }
        //    return canMove;
        //}
        public bool CanMove(IBoardLocation source, IBoardLocation destination, IChessState state)
        {
            throw new NotImplementedException();
        }


        //public bool DoesMovePutKingInCheck(Color color, IBoardLocation source, IBoardLocation destination)
        //{
        //    throw new NotImplementedException();
        //}

        // public bool WhiteToMove { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        //castling functions should be private, not public. Keeps the interface from being cluttered
        //we don't need to know HOW it does it, just that it does.

        //need a function that resolves after the client performs a move
        //check castling rules and sets values
        //en passant square will be set by pawn when it moves 2 places
        //at the end of every move, convert to a string and store in GameStateString

        //--------------------------------------------------------||
        //----[ Utility ]-----------------------------------------||
        //--------------------------------------------------------||

        //Added conversion from square name to coordinates
        private (int, int) ConvertSquareNameToCoordinates(string squareName)
        {
            if (squareName.Length < 2 || squareName.Length > 2)
                throw new ArgumentException("Invalid square name");

            char file = squareName[0];
            int rank = (int)squareName[1] - 1;

            int col = file - 'a';
            int row = nRows - rank - 1;

            if (row < 0 || row > nRows || col < 0 || col >= nColumns)
                throw new ArgumentException("Square name out of bounds");

            return (row, col);
        }

        public string fenBuilder(IChessState gameState)
        {   
            int rowCt = 7;    // rows counted on a board
            int columnCt = 7; // columns counted on a board
            int emptySpaces = 0; // number of empty spaces in a row

            string fenString = ""; // FEN string to be returned

            for (int rowNb = 0; rowNb <= rowCt; rowNb++)
            {
                // checks every column in the row
                for (int i = 0; i <= columnCt; i++)
                {
                    if (gameState.GetPieceAt(new ChessBoardLocation(rowNb, i, "")) != null)
                    {
                        if (emptySpaces > 0)
                        {
                            // adds the number of empty spaces to the FEN string
                            fenString += emptySpaces.ToString();
                            emptySpaces = 0;
                        }

                        // adds the piece abbreviation to the FEN string
                        fenString += gameState.GetPieceAt(new ChessBoardLocation(rowNb, i, ""))._abrev;
                    }
                    else
                    {
                        emptySpaces += 1;
                    }
                }

                // if there are empty spaces at the end of the row
                if (emptySpaces > 0)
                {
                    // adds the number of empty spaces to the FEN string
                    fenString += emptySpaces.ToString();
                }

                if (rowNb != rowCt)
                {
                    fenString += "/"; // adds a slash between rows
                }
                
                emptySpaces = 0;
            }

            return fenString;
        }

        public object Clone()
        {
            var clone = new ChessState(nRows, nColumns);

            for(int row = 0; row < nRows; row++)
            {
                for (int col = 0; col < nColumns; col++)
                {
                    var piece = _theBoard[row, col];

                    if (piece is King k)
                        clone[row, col] = new King(k._color) { HasMoved = k.HasMoved };
                    else if (piece is Rook r)
                        clone[row, col] = new Rook(r._color) { HasMoved = r.HasMoved };
                    else if (piece is Pawn p)
                        clone[row, col] = new Pawn(p._color) { HasMoved = p.HasMoved };
                    else if (piece is Knight n)
                        clone[row, col] = new Knight(n._color);
                    else if (piece is Bishop b)
                        clone[row, col] = new Bishop(b._color);
                    else if (piece is Queen q)
                        clone[row, col] = new Queen(q._color);
                }
            }

            clone.MoveNumber = MoveNumber;
            clone.DrawCount = DrawCount;
            clone.colorTurn = colorTurn;
            clone.EnPassantSquare = EnPassantSquare;
            clone.GameStateString = GameStateString;

            return clone;
        }

        //--------------------------------------------------------||
        //----[ Move Utility ]------------------------------------||
        //--------------------------------------------------------||
   
        bool IChessState.MovementIsHorVerAndClear(IBoardLocation source, IBoardLocation destination, 
             IChessState gameState)
        {
            int rowStep = 0;
            int colStep = 0;

            //Horizontal Movement
            if (source.Row == destination.Row)
            {
                colStep = destination.Col > source.Col ? 1 : -1;
            }

            //Vertical movement
            else if (source.Col == destination.Col)
            {
                rowStep = destination.Row > source.Row ? 1 : -1;
            }

            int currentRow = source.Row + rowStep;
            int currentColumn = source.Col + colStep;

            bool pathIsClear = true;

            //Check for blocking pieces
            while (currentRow != destination.Row || currentColumn != destination.Col)
            {
                var temp = new ChessBoardLocation(currentRow, currentColumn, "");
                if (gameState.GetPieceAt(temp) != null)
                {
                    pathIsClear = false;
                    break;
                }

                currentRow += rowStep;
                currentColumn += colStep;
            }
            return pathIsClear;
        }

        bool IChessState.MovementIsDiagonalAndClear(IBoardLocation source, IBoardLocation destination, 
             IChessState gameState)
        {
            int rowStep = destination.Row > source.Row ? 1 : -1;
            int colStep = destination.Col > source.Col ? 1 : -1;

            int currentRow = source.Row + rowStep;
            int currentColumn = source.Col + colStep;

            bool pathIsClear = true;

            //Check for blocking pieces diagonaly
            while (currentRow != destination.Row && currentColumn != destination.Col)
            {
                var temp = new ChessBoardLocation(currentRow, currentColumn, "");
                if (gameState.GetPieceAt(temp) != null)
                {
                    pathIsClear = false;
                    break;
                }

                currentRow += rowStep;
                currentColumn += colStep;
            }
            return pathIsClear;
        }

        bool IChessState.DestinationCheck(IBoardLocation source, IBoardLocation destination, 
            IChessState gameState, bool pathIsClear, IPiece piece)
        {
            bool isValid = false;

            if (pathIsClear)
            {
                var destinationPiece = gameState.GetPieceAt(destination);

                if (destinationPiece == null)
                {
                    //Empty square
                    isValid = piece.CanMove(source, destination, false);
                }
                else if (destinationPiece._color != piece._color)
                {

                    //Capture enemy piece
                    isValid = piece.CanMove(source, destination, true);
                }
            }
            return isValid;
        }

        bool IChessState.MovementTurn(IPiece piece)
        {
            // if it's white side's turn
            if (colorTurn.Equals(0))
            {
                if (piece._color == Color.White)
                {
                    // sets next turn to black
                    colorTurn = 1;
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else // else its black side's turn
            {
                if (piece._color == Color.Black)
                {
                    // sets next turn to white
                    colorTurn = 0;
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
    }
}
