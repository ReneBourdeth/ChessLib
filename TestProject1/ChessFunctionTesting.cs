// Use this to get the color class.
using System.Drawing;
using ChessLib;

namespace TestProject1
{
    [TestClass]
    public sealed class ChessFunctionTesting
    {

        [TestMethod]
        public void T00_DoesMovePutKingInCheck()
        {
            var game = new ChessState(8, 8);
            game.InitializeBoard();
            game[7, 4] = new King(Color.White); // White king at e1
            game[7, 7] = new Rook(Color.White); // White rook at h1
            bool canCastle = game.CanCastleKingSide[0]; // Should return true
        }

        [TestMethod]
        public void T01_doesGetPieceGetPiece()
        {
            IPiece piece = new King(Color.White);
            IBoardLocation destination1 = new ChessBoardLocation(7, 4, "h4");

            var game = new ChessState(8, 8);
            game[destination1] = piece;

            Assert.AreEqual(piece, game.GetPieceAt(destination1));
        }
    }
}
