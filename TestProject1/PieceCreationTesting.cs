using ChessLib;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject1
{
    [TestClass]
    public sealed class TesPieceCreationTestingt1
    {
        [TestMethod]
        public void T00_createKing()
        {
            // tests white piece and checks if the color and abbreviation is correct
            IPiece myKing = new King(Color.White);
            Assert.AreEqual(Color.White, myKing._color);
            Assert.AreEqual("K", myKing._abrev);

            // tests black piece and checks if the color and abbreviation is correct
            IPiece myOtherKing = new King(Color.Black);
            Assert.AreEqual(Color.Black, myOtherKing._color);
            Assert.AreEqual("k", myOtherKing._abrev);
        }

        [TestMethod]
        public void T01_createRook()
        {
            // tests white piece and checks if the color and abbreviation is correct
            IPiece myRook = new Rook(Color.White);
            Assert.AreEqual(Color.White, myRook._color);
            Assert.AreEqual("R", myRook._abrev);

            // tests black piece and checks if the color and abbreviation is correct
            IPiece myOtherRook = new Rook(Color.Black);
            Assert.AreEqual(Color.Black, myOtherRook._color);
            Assert.AreEqual("r", myOtherRook._abrev);
        }

        [TestMethod]
        public void T02_createPawn()
        {
            // tests white piece and checks if the color and abbreviation is correct
            IPiece myPawn = new Pawn(Color.White);
            Assert.AreEqual(Color.White, myPawn._color);
            Assert.AreEqual("P", myPawn._abrev);

            // tests black piece and checks if the color and abbreviation is correct
            IPiece myOtherPawn = new Pawn(Color.Black);
            Assert.AreEqual(Color.Black, myOtherPawn._color);
            Assert.AreEqual("p", myOtherPawn._abrev);
        }

        [TestMethod]
        public void T03_createBishop()
        {
            // tests white piece and checks if the color and abbreviation is correct
            IPiece myBishop = new Bishop(Color.White);
            Assert.AreEqual(Color.White, myBishop._color);
            Assert.AreEqual("B", myBishop._abrev);

            // tests black piece and checks if the color and abbreviation is correct
            IPiece myOtherBishop = new Bishop(Color.Black);
            Assert.AreEqual(Color.Black, myOtherBishop._color);
            Assert.AreEqual("b", myOtherBishop._abrev);
        }

        [TestMethod]
        public void T04_createKnight()
        {
            // tests white piece and checks if the color and abbreviation is correct
            IPiece myKnight = new Knight(Color.White);
            Assert.AreEqual(Color.White, myKnight._color);
            Assert.AreEqual("N", myKnight._abrev);

            // tests black piece and checks if the color and abbreviation is correct
            IPiece myOtherKnight = new Knight(Color.Black);
            Assert.AreEqual(Color.Black, myOtherKnight._color);
            Assert.AreEqual("n", myOtherKnight._abrev);
        }

        [TestMethod]
        public void T05_createQueen()
        {
            // tests white piece and checks if the color and abbreviation is correct
            IPiece myQueen = new Queen(Color.White);
            Assert.AreEqual(Color.White, myQueen._color);
            Assert.AreEqual("Q", myQueen._abrev);

            // tests black piece and checks if the color and abbreviation is correct
            IPiece myOtherQueen = new Queen(Color.Black);
            Assert.AreEqual(Color.Black, myOtherQueen._color);
            Assert.AreEqual("q", myOtherQueen._abrev);
        }
    }
}
