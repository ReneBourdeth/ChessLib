using ChessLib;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace TestProject1
{
    [TestClass]
    public sealed class PieceMovementTesting
    {
        [TestMethod]
        public void T00_kingCanMove()
        {
            // Creates testing piece
            IPiece myKing = new King(Color.White);

            // Creates the source for myKing at d4 (row = 4, column = 3)
            IBoardLocation source = new ChessBoardLocation(4, 3, "d4");

            // Tests basic valid moves
            Assert.IsTrue(myKing.CanMove(source, new ChessBoardLocation(3, 3, "d5"), false)); // Up
            Assert.IsTrue(myKing.CanMove(source, new ChessBoardLocation(5, 3, "d3"), false)); // Down
            Assert.IsTrue(myKing.CanMove(source, new ChessBoardLocation(4, 2, "c4"), false)); // Left
            Assert.IsTrue(myKing.CanMove(source, new ChessBoardLocation(4, 4, "e4"), false)); // Right
            Assert.IsTrue(myKing.CanMove(source, new ChessBoardLocation(3, 2, "c5"), false)); // Up-Left
            Assert.IsTrue(myKing.CanMove(source, new ChessBoardLocation(3, 4, "e5"), false)); // Up-Right
            Assert.IsTrue(myKing.CanMove(source, new ChessBoardLocation(5, 2, "c3"), false)); // Down-Left
            Assert.IsTrue(myKing.CanMove(source, new ChessBoardLocation(5, 4, "e3"), false)); // Down-Right
        }

        [TestMethod]
        public void T01_kingCannotMove() // invalid movement testing
        {
            // Creates testing pieces 
            IPiece myKing = new King(Color.White);
            IPiece friendPawn = new Pawn(Color.White);

            // Create the source for myKing at d4 (row = 4, column = 3)
            int sourceRow = 4, sourceColumn = 3;
            IBoardLocation source = new ChessBoardLocation(sourceRow, sourceColumn, "d4");

            // Creates source to tests friendly piece interaction
            IBoardLocation friendSource = new ChessBoardLocation(sourceRow + 1, sourceColumn + 1, "e3");

            // Tests invalid moves
            Assert.IsFalse(myKing.CanMove(source, new ChessBoardLocation(2, 3, "d6"), false)); // 2 squares up
            Assert.IsFalse(myKing.CanMove(source, new ChessBoardLocation(4, 1, "b4"), false)); // 2 squares left

            // Creates temporary board to test piece interactions
            var tempState = new ChessState(8, 8);

            // Tests movement if there is a piece in betweem destination and source
            tempState[source] = myKing;             // Added myKing to the chessboard
            tempState[friendSource] = friendPawn;   //Added friendPawn to the chessboard

            // King cant move if a friend piece is blocking its path
            Assert.IsFalse(myKing.CanMove(source, new ChessBoardLocation(6, 5, "f2"), tempState));

            //// Case 2: Move would put king in check
            //var gameStateInCheck = new MockChessState();
            //gameStateInCheck.SetDoesMovePutKingInCheck(true);
            //Assert.IsFalse(myKing.CanMove(source, new ChessBoardLocation(3, 3, "d3"), gameStateInCheck));
        }

        [TestMethod]
        public void T02_rookCanMove()
        {
            // Creates testing piece
            IPiece myRook = new Rook(Color.White);

            // Create the source for myRook at a7 (row = 4, column = 3)
            IBoardLocation source = new ChessBoardLocation(0, 0, "a7");

            //Rook can move vertically
            Assert.IsTrue(myRook.CanMove(source, new ChessBoardLocation(6, 0, "a1"), false));
            //Rook can move horizontally
            Assert.IsTrue(myRook.CanMove(source, new ChessBoardLocation(0, 3, "d7"), false));
        }

        [TestMethod]
        public void T03_rookCannotMove()
        {
            // Creates testing pieces 
            var tempState = new ChessState(8, 8);
            IPiece myRook = new Rook(Color.White);
            IPiece friendPawn = new Pawn(Color.White);

            IBoardLocation source = new ChessBoardLocation(0, 0, "a1");
            IBoardLocation destination1 = new ChessBoardLocation(6, 0, "a6");
            IBoardLocation destination2 = new ChessBoardLocation(2, 0, "a2");
            IBoardLocation invalidDestination = new ChessBoardLocation(2, 5, "f2");

            //Rook cant move in this postion
            Assert.IsFalse(myRook.CanMove(source, invalidDestination, false));

            //Added myRook to the chessboard
            tempState[source] = myRook;
            //Added friendPawn to the chessboard
            tempState[destination2] = friendPawn;

            //Rook cant move if a friend piece is blocking its path
            Assert.IsFalse(myRook.CanMove(source, destination1, tempState));
        }

        [TestMethod]
        public void T04_pawnCanMove()
        {
            // Creates testing piece
            IPiece myPawn = new King(Color.White);

            // Create the source at d2 (row = 6, column = 3)
            int sourceRow = 6, sourceColumn = 3;

            IBoardLocation source = new ChessBoardLocation(sourceRow, sourceColumn, "d2");

            // Test basic valid moves (using CanMove with isCapture)
            Assert.IsTrue(myPawn.CanMove(source, new ChessBoardLocation(4, 3, "d5"), false)); // Up 2 from start
            Assert.IsTrue(myPawn.CanMove(source, new ChessBoardLocation(5, 3, "d5"), false)); // Up 1 from start
        }

        [TestMethod]
        public void T05_pawnCannotMove()
        {
            // Creates testing pieces 
            var tempState = new ChessState(8, 8);
            IPiece myPawn = new King(Color.White);
            IPiece friendPawn = new Pawn(Color.White);

            // Create the source at d2 (row = 6, column = 3)
            int sourceRow = 6, sourceColumn = 3;

            IBoardLocation source = new ChessBoardLocation(sourceRow, sourceColumn, "d2");
            IBoardLocation friendDestination = new ChessBoardLocation(sourceRow + 1, sourceColumn, "e2");

            // Test invalid moves
            Assert.IsFalse(myPawn.CanMove(new ChessBoardLocation(4, 3, "d4"), new ChessBoardLocation(2, 3, "d6"), false)); // Up 2 not from start
            Assert.IsFalse(myPawn.CanMove(source, new ChessBoardLocation(5, 2, "c3"), false)); // 1 up 1 left
            Assert.IsFalse(myPawn.CanMove(source, new ChessBoardLocation(7, 3, "d1"), false)); // 1 down

            // Added myPawn to the chessboard
            tempState[source] = myPawn;
            // Added friendPawn to the chessboard
            tempState[friendDestination] = friendPawn;

            // Pawn cant move if a friend piece is blocking its path
            Assert.IsFalse(myPawn.CanMove(source, new ChessBoardLocation(4, 3, "d1"), tempState));
        }

        [TestMethod]
        public void T06_bishopCanMove()
        {
            // Creates testing piece
            IPiece myBishop = new Bishop(Color.White);

            IBoardLocation source = new ChessBoardLocation(2, 0, "c1");
            IBoardLocation destination1 = new ChessBoardLocation(4, 2, "e3");

            //Bishop can move diagonally
            Assert.IsTrue(myBishop.CanMove(source, destination1, false));
        }

        [TestMethod]
        public void T07_bishopCannotMove()
        {
            // Creates testing pieces
            var tempState = new ChessState(8, 8);
            IPiece myBishop = new Bishop(Color.White);
            IPiece friendPawn = new Pawn(Color.White);

            IBoardLocation source = new ChessBoardLocation(2, 0, "c1");
            IBoardLocation destination1 = new ChessBoardLocation(4, 2, "e3");
            IBoardLocation destination2 = new ChessBoardLocation(3, 1, "d2");
            IBoardLocation invalidDestination = new ChessBoardLocation(5, 7, "h5");

            //Bishop cant move to this position
            Assert.IsFalse(myBishop.CanMove(source, invalidDestination, false));

            //Added myRook to the chessboard
            tempState[source] = myBishop;
            //Added friendPawn to the chessboard
            tempState[destination2] = friendPawn;

            //Bishop cant move if a friend piece is blocking its path
            Assert.IsFalse(myBishop.CanMove(source, destination1, tempState));
        }

        [TestMethod]
        public void T08_knightCanMove()
        {
            // Creates testing pieces
            var tempState = new ChessState(8, 8);
            IPiece myKnight = new Knight(Color.White);
            IPiece friendPawn = new Knight(Color.White);

            IBoardLocation source1 = new ChessBoardLocation(1, 0, "b1");
            IBoardLocation source2 = new ChessBoardLocation(1, 1, "b2");
            IBoardLocation destination = new ChessBoardLocation(2, 2, "c3");

            //Knight can move to this position
            Assert.IsTrue(myKnight.CanMove(source1, destination, false));

            //Added myKnight to the chessboard
            tempState[source1] = myKnight;
            //Added friendPawn to the chessboard
            tempState[source2] = friendPawn;

            //The Knight can jump pieces
            Assert.IsTrue(myKnight.CanMove(source1, destination, tempState));
        }

        [TestMethod]
        public void T09_knightCannotMove()
        {
            // Creates testing piece
            IPiece myKnight = new Knight(Color.White);

            IBoardLocation source = new ChessBoardLocation(1, 0, "b1");
            IBoardLocation invalidDestination = new ChessBoardLocation(2, 5, "f2");

            //Knight cant move to this position
            Assert.IsFalse(myKnight.CanMove(source, invalidDestination, false));
        }

        [TestMethod]
        public void T10_queenCanMove()
        {
            // Creates testing piece
            IPiece myQueen = new Queen(Color.White);

            // Create the source at d4 (row = 4, column = 3)
            int sourceRow = 4;
            int sourceColumn = 3;

            IBoardLocation source = new ChessBoardLocation(sourceRow, sourceColumn, "d4");

            // Test basic valid moves (using CanMove with isCapture)
            Assert.IsTrue(myQueen.CanMove(source, new ChessBoardLocation(0, 3, "d8"), false)); // Up
            Assert.IsTrue(myQueen.CanMove(source, new ChessBoardLocation(7, 3, "d1"), false)); // Down
            Assert.IsTrue(myQueen.CanMove(source, new ChessBoardLocation(4, 0, "a4"), false)); // Left
            Assert.IsTrue(myQueen.CanMove(source, new ChessBoardLocation(4, 7, "h4"), false)); // Right
            Assert.IsTrue(myQueen.CanMove(source, new ChessBoardLocation(1, 0, "a7"), false)); // Up-Left
            Assert.IsTrue(myQueen.CanMove(source, new ChessBoardLocation(0, 7, "h8"), false)); // Up-Right
            Assert.IsTrue(myQueen.CanMove(source, new ChessBoardLocation(7, 0, "a1"), false)); // Down-Left
            Assert.IsTrue(myQueen.CanMove(source, new ChessBoardLocation(7, 6, "g1"), false)); // Down-Right
        }

        [TestMethod]
        public void T11_queenCannotMove()
        {
            // Creates testing pieces
            var tempState = new ChessState(8, 8);
            IPiece myQueen = new Queen(Color.White);
            IPiece friendPawn = new Pawn(Color.White);

            // Create the source at d4 (row = 4, column = 3)
            int sourceRow = 4, sourceColumn = 3;

            IBoardLocation source = new ChessBoardLocation(sourceRow, sourceColumn, "d4");
            IBoardLocation friendDestination = new ChessBoardLocation(sourceRow + 1, sourceColumn + 1, "e3");

            // Test invalid moves
            Assert.IsFalse(myQueen.CanMove(source, new ChessBoardLocation(5, 1, "b3"), false)); // 2 squares left 1 square down
            Assert.IsFalse(myQueen.CanMove(source, new ChessBoardLocation(2, 4, "e6"), false)); // 2 squares up 1 square right

            // Test game-state logic (using CanMove with IChessState)
            // Case 1: Destination has same-color piece
            tempState[source] = myQueen; //Added myQueen to the chessboard
            tempState[friendDestination] = friendPawn; //Added friendPawn to the chessboard
            // Queen cant move if a friend piece is blocking its path
            Assert.IsFalse(myQueen.CanMove(source, new ChessBoardLocation(6, 5, "f2"), tempState));
        }
    }
}
