// Use this to get the color class.
using System.Drawing;
using ChessLib;

namespace TestProject1
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void T00_createKing()
        {
            IPiece myKing = new King(Color.White);

            Assert.AreEqual(Color.White, myKing.Color);
            Assert.AreEqual("K", myKing.Abbreviation);

            IPiece myOtherKing = new King(Color.Black);
            Assert.AreEqual(Color.Black, myOtherKing.Color);
            Assert.AreEqual("k", myOtherKing.Abbreviation);
        }

        [TestMethod]
        public void T01_kingCanMove()
        {
            IPiece myKing = new King(Color.White);

            // Create the source at d4 (row = 4, column = 3)
            int sourceRow = 4;
            int sourceColumn = 3;
            int destinationRow = 3;
            int destinationColumn = 3;

            IBoardLocation source = new ChessBoardLocation(sourceRow, sourceColumn, "d4");
            IBoardLocation destination = new ChessBoardLocation(destinationRow, destinationColumn, "d3");

            Assert.IsTrue(myKing.CanMove(source, destination, false));

            // Add some additional tests
        }



    }
}
