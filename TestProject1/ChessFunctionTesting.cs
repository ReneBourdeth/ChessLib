// Use this to get the color class.
using System.Drawing;
using ChessLib;

namespace TestProject1
{
    [TestClass]
    public sealed class ChessFunctionTesting
    {

        [TestMethod]
        public void T00_doesMovePutKingInCheck()
        {
            // creates/initializes a temporary board
            var game = new ChessState(8, 8);
            game.InitializeBoard();

            // puts white king and rook on board
            game[7, 4] = new King(Color.White); // White king at e1
            game[7, 7] = new Rook(Color.White); // White rook at h1

            // checks if king castling is working
            Assert.IsTrue(game.CanCastleKingSide[0]); // Should return true
        }

        [TestMethod]
        public void T01_doesGetPieceGetPiece()
        {
            // Creates testing piece and its location
            IPiece piece = new King(Color.White);
            IBoardLocation pieceDestination = new ChessBoardLocation(7, 4, "h4");

            // Creates temporary board and adds piece to it
            var tempState = new ChessState(8, 8);
            tempState[pieceDestination] = piece;

            // tests if returned piece matches created piece
            Assert.AreEqual(piece, tempState.GetPieceAt(pieceDestination));
        }

        [TestMethod]
        public void T02_doesTurnsWork()
        {
            // Creates testing piece
            IPiece whitePiece = new Pawn(Color.White);
            IPiece blackPiece = new Pawn(Color.Black);

            // Create the source at d2 (row = 6, column = 3) for the white piece and d7 (row = 1, column = 3) for the black piece
            IBoardLocation whiteSource = new ChessBoardLocation(6, 3, "d2");
            IBoardLocation blackSource = new ChessBoardLocation(1, 3, "d7");

            // Creates temporary board to test piece movement
            var tempState = new ChessState(8, 8);

            // Tests if the piece can move depending on the color turn (color turn starts on white and switches every assert)
            Assert.IsTrue(whitePiece.CanMove(whiteSource, new ChessBoardLocation(5, 3, "d3"), tempState));  // tests white piece while white piece turn
            Assert.IsTrue(blackPiece.CanMove(blackSource, new ChessBoardLocation(2, 3, "d6"), tempState));  // tests black piece while black piece turn
            Assert.IsFalse(blackPiece.CanMove(blackSource, new ChessBoardLocation(2, 3, "d6"), tempState)); // tests black piece while white piece turn

            tempState.colorTurn = 1; // Switches color turn to black (didn't switch after last assert because the assert was false)

            Assert.IsFalse(whitePiece.CanMove(whiteSource, new ChessBoardLocation(5, 3, "d4"), tempState)); // tests white piece while black piece turn

        }
    }
}
