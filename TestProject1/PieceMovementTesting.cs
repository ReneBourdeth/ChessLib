using ChessLib;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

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

            // Tests valid movement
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
            IBoardLocation source = new ChessBoardLocation(4, 3, "d4");

            // Tests invalid movement
            Assert.IsFalse(myKing.CanMove(source, new ChessBoardLocation(2, 3, "d6"), false)); // 2 squares up
            Assert.IsFalse(myKing.CanMove(source, new ChessBoardLocation(6, 3, "d2"), false)); // 2 squares down
            Assert.IsFalse(myKing.CanMove(source, new ChessBoardLocation(4, 1, "b4"), false)); // 2 squares left
            Assert.IsFalse(myKing.CanMove(source, new ChessBoardLocation(4, 5, "f4"), false)); // 2 squares right
            Assert.IsFalse(myKing.CanMove(source, new ChessBoardLocation(2, 1, "b6"), false)); // 2 squares up left
            Assert.IsFalse(myKing.CanMove(source, new ChessBoardLocation(2, 5, "f6"), false)); // 2 squares up right
            Assert.IsFalse(myKing.CanMove(source, new ChessBoardLocation(6, 1, "b2"), false)); // 2 squares down left
            Assert.IsFalse(myKing.CanMove(source, new ChessBoardLocation(6, 5, "f2"), false)); // 2 squares down right

            // Creates location to test friendly piece interaction
            IBoardLocation friendSource = new ChessBoardLocation(5, 4, "e2");

            // Creates temporary board to test piece interaction
            var tempState = new ChessState(8, 8);

            // Tests movement if there is a piece in betweem destination and source
            tempState[source] = myKing;             // Added myKing to the chessboard
            tempState[friendSource] = friendPawn;   // Added friendPawn to the chessboard

            // King cant move if a friend piece is blocking its path
            Assert.IsFalse(myKing.CanMove(source, new ChessBoardLocation(6, 5, "f2"), tempState));

            // Case 2: Move would put king in check
            //var gameStateInCheck = new MockChessState();
            //gameStateInCheck.SetDoesMovePutKingInCheck(true);
            //Assert.IsFalse(myKing.CanMove(source, new ChessBoardLocation(3, 3, "d3"), gameStateInCheck));
        }

        [TestMethod]
        public void T02_rookCanMove()
        {
            // Creates testing piece
            IPiece myRook = new Rook(Color.White);

            // Create the source for myRook at d4 (row = 4, column = 3)
            IBoardLocation source = new ChessBoardLocation(4, 3, "d4");

            // Tests valid movement
            Assert.IsTrue(myRook.CanMove(source, new ChessBoardLocation(2, 3, "d6"), false)); // Rook can move vertically up
            Assert.IsTrue(myRook.CanMove(source, new ChessBoardLocation(6, 3, "d2"), false)); // Rook can move vertically down
            Assert.IsTrue(myRook.CanMove(source, new ChessBoardLocation(4, 1, "b4"), false)); // Rook can move horizontally left
            Assert.IsTrue(myRook.CanMove(source, new ChessBoardLocation(4, 5, "f4"), false)); // Rook can move horizontally right
        }

        [TestMethod]
        public void T03_rookCannotMove()
        {
            // Creates testing pieces 
            IPiece myRook = new Rook(Color.White);
            IPiece friendPawn = new Pawn(Color.White);

            // Create the source for myRook at a1 (row = 0, column = 0)
            IBoardLocation source = new ChessBoardLocation(0, 0, "a1");

            // Tests invalid movement
            Assert.IsFalse(myRook.CanMove(source, new ChessBoardLocation(2, 5, "f2"), false));

            // Creates locations to tests friendly piece interaction
            IBoardLocation friendSource = new ChessBoardLocation(2, 0, "a2");
            IBoardLocation destination1 = new ChessBoardLocation(6, 0, "a6");

            // Creates temporary board to test piece interaction
            var tempState = new ChessState(8, 8);

            // Tests movement if there is a piece in betweem destination and source
            tempState[source] = myRook;             // Added myRook to the chessboard
            tempState[friendSource] = friendPawn;   // Added friendPawn to the chessboard

            // Rook cant move if a friend piece is blocking its path
            Assert.IsFalse(myRook.CanMove(source, destination1, tempState));
        }

        [TestMethod]
        public void T04_pawnCanMove()
        {
            // Creates testing piece
            IPiece myPawn = new King(Color.White);

            // Create the source at d2 (row = 6, column = 3)
            IBoardLocation source = new ChessBoardLocation(6, 3, "d2");
            int sourceRow = 6, sourceColumn = 3;
            IBoardLocation source = new ChessBoardLocation(sourceRow, sourceColumn, "d2");
            tempState[source] = myPawn;

            // Test basic valid moves (using CanMove with isCapture)
            Assert.IsTrue(myPawn.CanMove(source, new ChessBoardLocation(5, 3, "d3"), tempState)); // Up 1 from start
            Assert.IsTrue(myPawn.CanMove(source, new ChessBoardLocation(4, 3, "d4"), tempState)); // Up 2 from start
                                                                                                  //Assert.IsTrue(myPawn.CanMove(source, destination1, false));


        }
        [TestMethod]
        public void T05_pawnCannotMove()
        {
            // Creates testing pieces 
            var tempState = new ChessState(8, 8);
            IPiece myPawn = new King(Color.White);
            IPiece friendKing = new King(Color.White);

            // Create the source at d2 (row = 6, column = 3)
            int sourceRow = 6, sourceColumn = 3;

            IBoardLocation source = new ChessBoardLocation(sourceRow, sourceColumn, "d2");
            tempState[source] = myPawn;

            // Diagonal move without capture (invalid)
            Assert.IsFalse(myPawn.CanMove(source, new ChessBoardLocation(5, 2, "c3"), tempState));

            // 2-square move NOT from start (invalid)
            IBoardLocation movedPawnSource = new ChessBoardLocation(5, 3, "d3");
            tempState[movedPawnSource] = myPawn;
            Assert.IsFalse(myPawn.CanMove(movedPawnSource, new ChessBoardLocation(3, 3, "d5"), tempState));

            // Blocked path
            IBoardLocation blockSquare = new ChessBoardLocation(5, 3, "d3");
            tempState[blockSquare] = friendPawn;
            Assert.IsFalse(myPawn.CanMove(source, blockSquare, tempState));

            //IBoardLocation friendDestination = new ChessBoardLocation(sourceRow + 1, sourceColumn, "e2");

            //// Test invalid moves
            //Assert.IsFalse(myPawn.CanMove(new ChessBoardLocation(4, 3, "d4"), new ChessBoardLocation(2, 3, "d6"), false)); // Up 2 not from start
            //Assert.IsFalse(myPawn.CanMove(source, new ChessBoardLocation(5, 2, "c3"), false)); // 1 up 1 left
            //Assert.IsFalse(myPawn.CanMove(source, new ChessBoardLocation(7, 3, "d1"), false)); // 1 down

            // Creates locations to tests friendly piece interaction
            IBoardLocation friendDestination = new ChessBoardLocation(7, 3, "e2");

            // Tests movement if there is a piece in betweem destination and source
            tempState[source] = myPawn;                 // Added myPawn to the chessboard
            tempState[friendDestination] = friendKing;  // Added friendPawn to the chessboard

            //// Pawn cant move if a friend piece is blocking its path
            //Assert.IsFalse(myPawn.CanMove(source, new ChessBoardLocation(4, 3, "d1"), tempState));
        }




        [TestMethod]
        public void T06_bishopCanMove()
        {
            // Creates testing piece
            IPiece myBishop = new Bishop(Color.White);

            // Create the source for myBishop at d4 (row = 4, column = 3)
            IBoardLocation source = new ChessBoardLocation(4, 3, "d4");

            // Tests valid movement
            Assert.IsTrue(myBishop.CanMove(source, new ChessBoardLocation(2, 1, "b6"), false)); // diagonally up left
            Assert.IsTrue(myBishop.CanMove(source, new ChessBoardLocation(2, 5, "f6"), false)); // diagonally up right
            Assert.IsTrue(myBishop.CanMove(source, new ChessBoardLocation(6, 1, "b2"), false)); // diagonally down left
            Assert.IsTrue(myBishop.CanMove(source, new ChessBoardLocation(6, 5, "f2"), false)); // diagonally down right
        }

        [TestMethod]
        public void T07_bishopCannotMove()
        {
            // Creates testing pieces
            IPiece myBishop = new Bishop(Color.White);
            IPiece friendPawn = new Pawn(Color.White);

            // Create the source for myBishop at d4 (row = 4, column = 3)
            IBoardLocation source = new ChessBoardLocation(4, 3, "d4");

            // Tests invalid movement
            Assert.IsFalse(myBishop.CanMove(source, new ChessBoardLocation(2, 3, "d6"), false)); // 2 squares up
            Assert.IsFalse(myBishop.CanMove(source, new ChessBoardLocation(6, 3, "d2"), false)); // 2 squares down
            Assert.IsFalse(myBishop.CanMove(source, new ChessBoardLocation(4, 1, "b4"), false)); // 2 squares left
            Assert.IsFalse(myBishop.CanMove(source, new ChessBoardLocation(4, 5, "f4"), false)); // 2 squares right

            // Creates locations to tests friendly piece interaction
            IBoardLocation friendDestination = new ChessBoardLocation(3, 1, "d2");

            // Creates temporary board to test piece interaction
            var tempState = new ChessState(8, 8);

            // Tests movement if there is a piece in betweem destination and source
            tempState[source] = myBishop;               // Added myBishop to the chessboard
            tempState[friendDestination] = friendPawn;  // Added friendPawn to the chessboard

            // Bishop cant move if a friend piece is blocking its path
            Assert.IsFalse(myBishop.CanMove(source, new ChessBoardLocation(4, 2, "e3"), tempState));
        }

        [TestMethod]
        public void T08_knightCanMove()
        {
            // Creates testing pieces
            IPiece myKnight = new Knight(Color.White);
            IPiece friendPawn = new Knight(Color.White);

            // Create the source for myBishop at d4 (row = 4, column = 3)
            IBoardLocation source = new ChessBoardLocation(4, 3, "d4");

            // Tests valid movement
            Assert.IsTrue(myKnight.CanMove(source, new ChessBoardLocation(2, 2, "c6"), false)); // left 1 up 2
            Assert.IsTrue(myKnight.CanMove(source, new ChessBoardLocation(3, 1, "b5"), false)); // left 2 up 1
            Assert.IsTrue(myKnight.CanMove(source, new ChessBoardLocation(6, 2, "c2"), false)); // left 1 down 2
            Assert.IsTrue(myKnight.CanMove(source, new ChessBoardLocation(5, 1, "b3"), false)); // left 2 down 1
            Assert.IsTrue(myKnight.CanMove(source, new ChessBoardLocation(2, 4, "e6"), false)); // right 1 up 2
            Assert.IsTrue(myKnight.CanMove(source, new ChessBoardLocation(3, 5, "f5"), false)); // right 2 up 1
            Assert.IsTrue(myKnight.CanMove(source, new ChessBoardLocation(6, 4, "e2"), false)); // right 1 down 2
            Assert.IsTrue(myKnight.CanMove(source, new ChessBoardLocation(5, 5, "f3"), false)); // right 2 down 1

            // Creates locations to tests friendly piece interaction
            IBoardLocation friendDestination = new ChessBoardLocation(3, 2, "c5");

            // Creates temporary board to test piece interaction
            var tempState = new ChessState(8, 8);

            // Tests movement if there is a piece in betweem destination and source
            tempState[source] = myKnight;      //Added myKnight to the chessboard
            tempState[friendDestination] = friendPawn;    //Added friendPawn to the chessboard

            //The Knight can jump pieces
            Assert.IsTrue(myKnight.CanMove(source, new ChessBoardLocation(2, 2, "c6"), tempState));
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
            IPiece myQueen = new Queen(Color.White);
            IPiece friendPawn = new Pawn(Color.White);

            // Create the source at d4 (row = 4, column = 3)
            int sourceRow = 4, sourceColumn = 3;

            IBoardLocation source = new ChessBoardLocation(sourceRow, sourceColumn, "d4");
            IBoardLocation friendDestination = new ChessBoardLocation(sourceRow + 1, sourceColumn + 1, "e3");

            // Test invalid moves
            Assert.IsFalse(myQueen.CanMove(source, new ChessBoardLocation(5, 1, "b3"), false)); // 2 squares left 1 square down
            Assert.IsFalse(myQueen.CanMove(source, new ChessBoardLocation(2, 4, "e6"), false)); // 2 squares up 1 square right

            // Creates temporary board to test piece interaction
            var tempState = new ChessState(8, 8);

            // Tests movement if there is a piece in betweem destination and source
            tempState[source] = myQueen;                // Added myQueen to the chessboard
            tempState[friendDestination] = friendPawn;  // Added friendPawn to the chessboard

            // Queen cant move if a friend piece is blocking its path
            Assert.IsFalse(myQueen.CanMove(source, new ChessBoardLocation(6, 5, "f2"), tempState));
        }
    }
}
