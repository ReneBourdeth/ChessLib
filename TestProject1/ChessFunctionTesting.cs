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
            // Creates testing pieces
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

        [TestMethod]
        public void T03_FenReaderTesting()
        {
            // Creates testing pieces
            IPiece rook = new Rook(Color.White);
            IPiece knight = new Knight(Color.White);
            IPiece bishop = new Bishop(Color.White);
            IPiece queen = new Queen(Color.Black);
            IPiece king = new King(Color.Black);
            IPiece pawn = new Pawn(Color.Black);

            // Creates source/location for each testing piece
            IBoardLocation rookSource = new ChessBoardLocation(7, 2, "d1");
            IBoardLocation queenSource = new ChessBoardLocation(7, 3, "d1"); // checks if begining and end nbs 
            IBoardLocation kingSource = new ChessBoardLocation(7, 4, "e1");
            IBoardLocation pawnSource = new ChessBoardLocation(7, 5, "f1");
            IBoardLocation knightSource = new ChessBoardLocation(6, 1, "b1"); // checks if begining, middle, and end nbs
            IBoardLocation bishopSource = new ChessBoardLocation(6, 5, "d1");

            // Creates temporary board to test piece movement
            var tempState = new ChessState(8, 8);

            // adds pieces to the temporary board
            tempState[rookSource] = rook;
            tempState[knightSource] = knight;
            tempState[bishopSource] = bishop;
            tempState[queenSource] = queen;
            tempState[kingSource] = king;
            tempState[pawnSource] = pawn;

            // The predicted and actual FEN strings for the current state of the temp board
            string predictedFenString = "8/8/8/8/8/8/1N3B2/2Rqkp2";
            string actualFenString = tempState.fenBuilder(tempState);

            // checks if the FEN string is correct
            Assert.IsTrue(predictedFenString.Equals(actualFenString));

            // shows the actual FEN string in the test output
            Console.WriteLine("" + actualFenString);
        }


        [TestMethod]
        public void T04_DoesMovePutKingInCheck_ReturnsFalse_WhenKingIsSafe()
        {
            // Arrange
            var state = new ChessState(8, 8);
            state.InitializeBoard();

            // Place white king at e1
            state[7, 4] = new King(Color.White);

            // Place white pawn at e2 (to move)
            state[6, 4] = new Pawn(Color.White);

            // Place black rook at a8 (not threatening king)
            state[0, 0] = new Rook(Color.Black);

            var source = new ChessBoardLocation(6, 4, "e2");
            var destination = new ChessBoardLocation(5, 4, "e3");

            // Act
            bool putsInCheck = state.DoesMovePutKingInCheck(Color.White, source, destination);

            // Assert
            Assert.IsFalse(putsInCheck);
        }


        //Currently not working
        [TestMethod]
        public void T05_DoesMovePutKingInCheck_ReturnsTrue_WhenKingIsInCheckAfterMove()
        {
            // Arrange
            var state = new ChessState(8, 8);
            state.InitializeBoard();

            // Place white king at e1
            state[7, 4] = new King(Color.White);

            // Place white pawn at f2 (to move and unblock check)
            state[6, 5] = new Pawn(Color.White);

            // Place black rook at h1 (will check the king if f2 pawn moves)
            state[7, 7] = new Rook(Color.Black);

            var source = new ChessBoardLocation(6, 5, "f2");
            var destination = new ChessBoardLocation(5, 5, "f3");

            // Act
            bool putsInCheck = state.DoesMovePutKingInCheck(Color.White, source, destination);

            // Assert
            Assert.IsTrue(putsInCheck);
        }
    }
}
