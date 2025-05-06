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
            
        }
    }
}
