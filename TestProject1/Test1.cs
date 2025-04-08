// Use this to get the color class.
using System.Drawing;
using System.Net.NetworkInformation;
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
            var tempState = new ChessState(8, 8);
            IPiece myKing = new King(Color.White);
            IPiece friendPawn = new Pawn(Color.White);

            // Create the source at d4 (row = 4, column = 3)
            int sourceRow = 4;
            int sourceColumn = 3;

            IBoardLocation source = new ChessBoardLocation(sourceRow, sourceColumn, "d4");
            IBoardLocation friendDestination = new ChessBoardLocation(sourceRow + 1, sourceColumn + 1, "e3");


            //Add additional tests
            // Test basic valid moves (using CanMove with isCapture)
            Assert.IsTrue(myKing.CanMove(source, new ChessBoardLocation(3, 3, "d5"), false)); // Up
            Assert.IsTrue(myKing.CanMove(source, new ChessBoardLocation(5, 3, "d3"), false)); // Down
            Assert.IsTrue(myKing.CanMove(source, new ChessBoardLocation(4, 2, "c4"), false)); // Left
            Assert.IsTrue(myKing.CanMove(source, new ChessBoardLocation(4, 4, "e4"), false)); // Right
            Assert.IsTrue(myKing.CanMove(source, new ChessBoardLocation(3, 2, "c5"), false)); // Up-Left
            Assert.IsTrue(myKing.CanMove(source, new ChessBoardLocation(3, 4, "e5"), false)); // Up-Right
            Assert.IsTrue(myKing.CanMove(source, new ChessBoardLocation(5, 2, "c3"), false)); // Down-Left
            Assert.IsTrue(myKing.CanMove(source, new ChessBoardLocation(5, 4, "e3"), false)); // Down-Right

            // Test invalid moves
            Assert.IsFalse(myKing.CanMove(source, new ChessBoardLocation(2, 3, "d6"), false)); // 2 squares up
            Assert.IsFalse(myKing.CanMove(source, new ChessBoardLocation(4, 1, "b4"), false)); // 2 squares left

            // Test game-state logic (using CanMove with IChessState)
            // Case 1: Destination has same-color piece
            tempState[source] = myKing; //Added myKing to the chessboard
            tempState[friendDestination] = friendPawn; //Added friendPawn to the chessboard
            // King cant move if a friend piece is blocking its path
            Assert.IsFalse(myKing.CanMove(source, friendDestination, tempState));

            //// Case 2: Move would put king in check
            //var gameStateInCheck = new MockChessState();
            //gameStateInCheck.SetDoesMovePutKingInCheck(true);
            //Assert.IsFalse(myKing.CanMove(source, new ChessBoardLocation(3, 3, "d3"), gameStateInCheck));
        }

        [TestMethod]
        public void T02_kingCanCapture()
        {
            var tempState = new ChessState(8, 8);
            IPiece myKing = new King(Color.White);
            IPiece friendPawn = new Pawn(Color.White);
            IPiece enemyKing = new King(Color.Black);

            IBoardLocation source1 = new ChessBoardLocation(4, 3, "d4");
            IBoardLocation source2 = new ChessBoardLocation(4, 2, "c4");
            IBoardLocation destination = new ChessBoardLocation(3, 4, "e5");

            //Added myKing to the chessboard
            tempState[source1] = myKing;
            //Added enemyKing to the chessboard
            tempState[destination] = enemyKing;

            //The king can capture an enemy king
            Assert.IsTrue(myKing.CanMove(source1, destination, tempState));

            //Added friendPawn to the chessBoard
            tempState[source2] = friendPawn;

            //The king cant capture a friend pawn
            Assert.IsFalse(myKing.CanMove(source1, source2, tempState));
        }

        [TestMethod]
        public void T03_createRook()
        {
            IPiece myRook = new Rook(Color.White);
            Assert.AreEqual(Color.White, myRook.Color);
            Assert.AreEqual("R", myRook.Abbreviation);

            IPiece myOtherRook = new Rook(Color.Black);
            Assert.AreEqual(Color.Black, myOtherRook.Color);
            Assert.AreEqual("r", myOtherRook.Abbreviation);
        }

        [TestMethod]
        public void T04_rookCanMove()
        {
            var tempState = new ChessState(8, 8);
            IPiece myRook = new Rook(Color.White);
            IPiece friendPawn = new Pawn(Color.White);

            IBoardLocation source = new ChessBoardLocation(0, 0, "a1");
            IBoardLocation destination1 = new ChessBoardLocation(6, 0, "a6");
            IBoardLocation destination2 = new ChessBoardLocation(0, 3, "d1");
            IBoardLocation destination3 = new ChessBoardLocation(2, 0, "a2");
            IBoardLocation invalidDestination = new ChessBoardLocation(2, 5, "f2");

            //Rook can move vertically
            Assert.IsTrue(myRook.CanMove(source, destination1, false));
            //Rook can move horizontally
            Assert.IsTrue(myRook.CanMove(source, destination2, false));
            //Rook cant move in this postion
            Assert.IsFalse(myRook.CanMove(source, invalidDestination, false));

            //Added myRook to the chessboard
            tempState[source] = myRook;
            //Added friendPawn to the chessboard
            tempState[destination3] = friendPawn;

            //Rook cant move if a friend piece is blocking its path
            Assert.IsFalse(myRook.CanMove(source, destination1, tempState));
        }

        [TestMethod]
        public void T05_rookCanCapture()
        {
            var tempState = new ChessState(8,8);
            IPiece myRook = new Rook(Color.White);
            IPiece friendRook = new Rook(Color.White);
            IPiece enemyRook = new Rook(Color.Black);

            IBoardLocation source1 = new ChessBoardLocation(0, 0, "a1");
            IBoardLocation source2 = new ChessBoardLocation(4, 0, "a4");
            IBoardLocation destination = new ChessBoardLocation(6, 0, "a6");

            //Added myRook to the chessboard
            tempState[source1] = myRook;
            //Added enemyRook to the chessboard
            tempState[destination] = enemyRook;

            //The rook can capture an enemy rook
            Assert.IsTrue(myRook.CanMove(source1, destination, tempState));

            //Added friendRook to the chessBoard
            tempState[source2] = friendRook;

            //The rook cant capture a friend rook
            Assert.IsFalse(myRook.CanMove(source1, source2, tempState));
        }

        [TestMethod]
        public void T06_createPawn()
        {
            IPiece myPawn = new Pawn(Color.White);
            Assert.AreEqual(Color.White, myPawn.Color);
            Assert.AreEqual("P", myPawn.Abbreviation);

            IPiece myOtherPawn = new Pawn(Color.Black);
            Assert.AreEqual(Color.Black, myOtherPawn.Color);
            Assert.AreEqual("p", myOtherPawn.Abbreviation);
        }

        [TestMethod]
        public void T07_pawnCanMove()
        {
            IPiece myPawn = new Pawn(Color.White);

            IBoardLocation source = new ChessBoardLocation(6, 3, "d2");
            IBoardLocation destination1 = new ChessBoardLocation(5, 3, "d3");
            IBoardLocation destination2 = new ChessBoardLocation(4, 3, "d4");
            IBoardLocation invalidDestination = new ChessBoardLocation(4, 4, "e4");

            Assert.IsTrue(myPawn.CanMove(source, destination1, false));
            Assert.IsTrue(myPawn.CanMove(source, destination2, false));
            Assert.IsFalse(myPawn.CanMove(source, invalidDestination, true));
        }

        [TestMethod]
        public void T08_createBishop()
        {
            IPiece myBishop = new Bishop(Color.White);
            Assert.AreEqual(Color.White, myBishop.Color);
            Assert.AreEqual("B", myBishop.Abbreviation);

            IPiece myOtherBishop = new Bishop(Color.Black);
            Assert.AreEqual(Color.Black, myOtherBishop.Color);
            Assert.AreEqual("b", myOtherBishop.Abbreviation);
        }

        [TestMethod]
        public void T09_bishopCanMove()
        {
            IPiece myBishop = new Bishop(Color.White);

            IBoardLocation source = new ChessBoardLocation(5, 3, "d5");
            IBoardLocation destination1 = new ChessBoardLocation(8, 6, "g8");
            IBoardLocation destination2 = new ChessBoardLocation(2, 0, "a2");
            IBoardLocation invalidDestination = new ChessBoardLocation(5, 7, "h5");

            Assert.IsTrue(myBishop.CanMove(source, destination1, false));
            Assert.IsTrue(myBishop.CanMove(source, destination2, false));
            Assert.IsFalse(myBishop.CanMove(source, invalidDestination, false));
        }

        [TestMethod]
        public void T10_createKnight()
        {
            IPiece myKnight = new Knight(Color.White);
            Assert.AreEqual(Color.White, myKnight.Color);
            Assert.AreEqual("N", myKnight.Abbreviation);

            IPiece myOtherKnight = new Knight(Color.Black);
            Assert.AreEqual(Color.Black, myOtherKnight.Color);
            Assert.AreEqual("n", myOtherKnight.Abbreviation);
        }

        [TestMethod]
        public void T11_knightCanMove()
        {
            IPiece myKnight = new Knight(Color.White);

            IBoardLocation source = new ChessBoardLocation(4, 3, "d4");
            IBoardLocation destination1 = new ChessBoardLocation(4, 7, "h4");
            IBoardLocation destination2 = new ChessBoardLocation(1, 3, "d1");
            IBoardLocation invalidDestination = new ChessBoardLocation(2, 5, "f2");

            Assert.IsTrue(myKnight.CanMove(source, destination1, false));
            Assert.IsTrue(myKnight.CanMove(source, destination2, false));
            Assert.IsFalse(myKnight.CanMove(source, invalidDestination, false));
        }

        [TestMethod]
        public void T12_createQueen()
        {
            IPiece myQueen = new Queen(Color.White);
            Assert.AreEqual(Color.White, myQueen.Color);
            Assert.AreEqual("Q", myQueen.Abbreviation);

            IPiece myOtherQueen = new Queen(Color.Black);
            Assert.AreEqual(Color.Black, myOtherQueen.Color);
            Assert.AreEqual("q", myOtherQueen.Abbreviation);
        }

        [TestMethod]
        public void T13_queenCanMove()
        {
            var tempState = new ChessState(8, 8);
            IPiece myQueen = new Queen(Color.White);
            IPiece friendPawn = new Pawn(Color.White);

            // Create the source at d4 (row = 4, column = 3)
            int sourceRow = 4;
            int sourceColumn = 3;

            IBoardLocation source = new ChessBoardLocation(sourceRow, sourceColumn, "d4");
            IBoardLocation friendDestination = new ChessBoardLocation(sourceRow + 1, sourceColumn + 1, "e3");

            //Add additional tests
            // Test basic valid moves (using CanMove with isCapture)
            Assert.IsTrue(myQueen.CanMove(source, new ChessBoardLocation(0, 3, "d8"), false)); // Up
            Assert.IsTrue(myQueen.CanMove(source, new ChessBoardLocation(7, 3, "d1"), false)); // Down
            Assert.IsTrue(myQueen.CanMove(source, new ChessBoardLocation(4, 0, "a4"), false)); // Left
            Assert.IsTrue(myQueen.CanMove(source, new ChessBoardLocation(4, 7, "h4"), false)); // Right
            Assert.IsTrue(myQueen.CanMove(source, new ChessBoardLocation(1, 0, "a7"), false)); // Up-Left
            Assert.IsTrue(myQueen.CanMove(source, new ChessBoardLocation(0, 7, "h8"), false)); // Up-Right
            Assert.IsTrue(myQueen.CanMove(source, new ChessBoardLocation(7, 0, "a1"), false)); // Down-Left
            Assert.IsTrue(myQueen.CanMove(source, new ChessBoardLocation(7, 6, "g1"), false)); // Down-Right

            // Test invalid moves
            Assert.IsFalse(myQueen.CanMove(source, new ChessBoardLocation(5, 2, "b3"), false)); // 2 squares left 1 square down
            Assert.IsFalse(myQueen.CanMove(source, new ChessBoardLocation(2, 4, "e6"), false)); // 2 squares up 1 square right

            // Test game-state logic (using CanMove with IChessState)
            // Case 1: Destination has same-color piece
            tempState[source] = myQueen; //Added myQueen to the chessboard
            tempState[friendDestination] = friendPawn; //Added friendPawn to the chessboard
            // Queen cant move if a friend piece is blocking its path
            Assert.IsFalse(myQueen.CanMove(source, friendDestination, tempState));
        }

        [TestMethod]
        public void T14_queenCanCapture()
        {
            var tempState = new ChessState(8, 8);
            IPiece myQueen = new King(Color.White);
            IPiece friendPawn = new Pawn(Color.White);
            IPiece enemyQueen = new King(Color.Black);

            IBoardLocation source1 = new ChessBoardLocation(4, 3, "d4");
            IBoardLocation source2 = new ChessBoardLocation(2, 5, "f6");
            IBoardLocation destination = new ChessBoardLocation(4, 0, "a4");

            // Added myQueen to the chessboard
            tempState[source1] = myQueen;
            // Added enemyQueen to the chessboard
            tempState[destination] = enemyQueen;

            // The queen can capture an enemy queen
            Assert.IsTrue(myQueen.CanMove(source1, destination, tempState));

            // Added friendPawn to the chessBoard
            tempState[source2] = friendPawn;

            // The queen cant capture a friend pawn
            Assert.IsFalse(myQueen.CanMove(source1, source2, tempState));
        }
        [TestMethod]
        public void T15_DoesMovePutKingInCheck()
        {
            var game = new ChessState(8, 8);
            game.InitializeBoard();
            game[7, 4] = new King(Color.White); // White king at e1
            game[7, 7] = new Rook(Color.White); // White rook at h1
            bool canCastle = game.CanCastleKingSide[0]; // Should return true
        }

        [TestMethod]
        public void T16_doesGetPieceGetPiece()
        {
            IPiece piece = new King(Color.White);
            IBoardLocation destination1 = new ChessBoardLocation(7, 4, "h4");

            var game = new ChessState(8, 8);
            game[destination1] = piece;

            Assert.AreEqual(piece, game.GetPieceAt(destination1));
        }
    }
}
