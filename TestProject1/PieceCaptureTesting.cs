// Use this to get the color class.
using System.Drawing;
using System.Net.NetworkInformation;
using ChessLib;

namespace TestProject1
{
    [TestClass]
    public sealed class PieceCaptureTesting
    { 
        [TestMethod]
        public void T00_kingCanCaptureEnemy()
        {
            var tempState = new ChessState(8, 8);
            IPiece myKing = new King(Color.White);
            IPiece enemyKing = new King(Color.Black);

            IBoardLocation source1 = new ChessBoardLocation(4, 3, "d4");
            IBoardLocation destination = new ChessBoardLocation(3, 4, "e5");

            //Added myKing to the chessboard
            tempState[source1] = myKing;
            //Added enemyKing to the chessboard
            tempState[destination] = enemyKing;

            //The king can capture an enemy king
            Assert.IsTrue(myKing.CanMove(source1, destination, tempState));
        }

        [TestMethod]
        public void T01_kingCannotCaptureAlly()
        {
            var tempState = new ChessState(8, 8);
            IPiece myKing = new King(Color.White);
            IPiece friendPawn = new Pawn(Color.White);

            IBoardLocation source1 = new ChessBoardLocation(4, 3, "d4");
            IBoardLocation source2 = new ChessBoardLocation(4, 2, "c4");

            //Added myKing to the chessboard
            tempState[source1] = myKing;
            //Added friendPawn to the chessBoard
            tempState[source2] = friendPawn;

            //The king cant capture a friend pawn
            Assert.IsFalse(myKing.CanMove(source1, source2, tempState));
        }
        
        [TestMethod]
        public void T02_rookCanCaptureEnemy()
        {
            var tempState = new ChessState(8,8);
            IPiece myRook = new Rook(Color.White);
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
        }

        [TestMethod]
        public void T03_rookCannotCaptureAlly()
        {
            var tempState = new ChessState(8, 8);
            IPiece myRook = new Rook(Color.White);
            IPiece friendRook = new Rook(Color.White);

            IBoardLocation source1 = new ChessBoardLocation(0, 0, "a1");
            IBoardLocation source2 = new ChessBoardLocation(4, 0, "a4");

            //Added myRook to the chessboard
            tempState[source1] = myRook;
            //Added friendRook to the chessBoard
            tempState[source2] = friendRook;

            //The rook cant capture a friend rook
            Assert.IsFalse(myRook.CanMove(source1, source2, tempState));
        }

        [TestMethod]
        public void T04_pawnCanCaptureEnemy()
        {
            var tempState = new ChessState(8, 8);
            IPiece myPawn = new Pawn(Color.White);
            IPiece enemyPawn = new King(Color.Black);

            IBoardLocation source1 = new ChessBoardLocation(6, 3, "d2");
            IBoardLocation destination = new ChessBoardLocation(4, 3, "d4");

            // Added myPawn to the chessboard
            tempState[source1] = myPawn;
            // Added enemyPawn to the chessboard
            tempState[destination] = enemyPawn;

            // The pawn can capture an enemy pawn
            Assert.IsTrue(myPawn.CanMove(source1, destination, tempState));
        }

        [TestMethod]
        public void T05_pawnCannotCaptureAlly()
        {
            var tempState = new ChessState(8, 8);
            IPiece myPawn = new Pawn(Color.White);
            IPiece friendPawn = new Pawn(Color.White);

            IBoardLocation source1 = new ChessBoardLocation(6, 3, "d2");
            IBoardLocation source2 = new ChessBoardLocation(5, 3, "d3");

            // Added myPawn to the chessboard
            tempState[source1] = myPawn;
            // Added friendPawn to the chessBoard
            tempState[source2] = friendPawn;

            // The pawn cant capture a friend pawn
            Assert.IsFalse(myPawn.CanMove(source1, source2, tempState));
        }
        
        [TestMethod]
        public void T06_bishopCanCaptureEnemy()
        {
            var tempState = new ChessState(8, 8);
            IPiece myBishop = new Bishop(Color.White);
            IPiece enemyBishop = new Bishop(Color.Black);

            IBoardLocation source1 = new ChessBoardLocation(2, 0, "c1");
            IBoardLocation destination = new ChessBoardLocation(3, 1, "d2");

            //Added myBishop to the chessboard
            tempState[source1] = myBishop;
            //Added enemyRook to the chessboard
            tempState[destination] = enemyBishop;

            //The Bishop can capture an enemy rook
            Assert.IsTrue(myBishop.CanMove(source1, destination, tempState));
        }

        [TestMethod]
        public void T07_bishopCannotCaptureAlly()
        {
            var tempState = new ChessState(8, 8);
            IPiece myBishop = new Bishop(Color.White);
            IPiece friendBishop = new Bishop(Color.White);

            IBoardLocation source1 = new ChessBoardLocation(2, 0, "c1");
            IBoardLocation source2 = new ChessBoardLocation(4, 2, "e3");

            //Added myBishop to the chessboard
            tempState[source1] = myBishop;
            //Added friendBishop to the chessBoard
            tempState[source2] = friendBishop;

            //The rook cant capture a friend rook
            Assert.IsFalse(myBishop.CanMove(source1, source2, tempState));
        }
        
        [TestMethod]
        public void T08_knightCanCaptureEnemy()
        {
            var tempState = new ChessState(8, 8);
            IPiece myKnight = new Knight(Color.White);
            IPiece enemyKnight = new Knight(Color.Black);

            IBoardLocation source1 = new ChessBoardLocation(1, 0, "b1");
            IBoardLocation destination = new ChessBoardLocation(2, 2, "c3");

            //Added myKnight to the chessboard
            tempState[source1] = myKnight;
            //Added enemyKnight to the chessboard
            tempState[destination] = enemyKnight;

            //The Knight can capture an enemy piece
            Assert.IsTrue(myKnight.CanMove(source1, destination, tempState));
        }

        [TestMethod]
        public void T09_knightCannotCaptureAlly()
        {
            var tempState = new ChessState(8, 8);
            IPiece myKnight = new Knight(Color.White);
            IPiece friendKnight = new Knight(Color.White);

            IBoardLocation source1 = new ChessBoardLocation(1, 0, "b1");
            IBoardLocation source2 = new ChessBoardLocation(3, 1, "d2");

            //Added myKnight to the chessboard
            tempState[source1] = myKnight;
            //Added friendPawn to the chessboard
            tempState[source2] = friendKnight;

            //The Knight cant capture an friend piece
            Assert.IsFalse(myKnight.CanMove(source1, source2, tempState));
        }

        [TestMethod]
        public void T10_queenCanCaptureEnemy()
        {
            var tempState = new ChessState(8, 8);
            IPiece myQueen = new Queen(Color.White);
            IPiece enemyQueen = new Queen(Color.Black);

            IBoardLocation source1 = new ChessBoardLocation(4, 3, "d4");
            IBoardLocation destination = new ChessBoardLocation(4, 0, "a4");

            // Added myQueen to the chessboard
            tempState[source1] = myQueen;
            // Added enemyQueen to the chessboard
            tempState[destination] = enemyQueen;

            // The queen can capture an enemy queen
            Assert.IsTrue(myQueen.CanMove(source1, destination, tempState));
        }

        [TestMethod]
        public void T11_queenCannotCaptureAlly()
        {
            var tempState = new ChessState(8, 8);
            IPiece myQueen = new Queen(Color.White);
            IPiece friendPawn = new Pawn(Color.White);

            IBoardLocation source1 = new ChessBoardLocation(4, 3, "d4");
            IBoardLocation source2 = new ChessBoardLocation(2, 5, "f6");

            // Added friendPawn to the chessBoard
            tempState[source2] = friendPawn;

            // The queen cant capture a friend pawn
            Assert.IsFalse(myQueen.CanMove(source1, source2, tempState));
        }
    }
}
