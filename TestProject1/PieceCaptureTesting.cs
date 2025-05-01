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
            // Creates testing pieces
            IPiece myKing = new King(Color.White);
            IPiece enemyPawn = new Pawn(Color.Black);

            // Creates locations for tested pieces
            IBoardLocation source = new ChessBoardLocation(4, 3, "d4");
            IBoardLocation enemySource = new ChessBoardLocation(3, 4, "e5");

            // Creates temporary board to test piece interactions
            var tempState = new ChessState(8, 8);

            // Tests movement if there is a piece in betweem destination and source
            tempState[source] = myKing;         // Added myKing to the chessboard
            tempState[enemySource] = enemyPawn; // Added enemyPawn to the chessboard

            //The king can capture an enemy king
            Assert.IsTrue(myKing.CanMove(source, enemySource, tempState));
        }

        [TestMethod]
        public void T01_kingCannotCaptureAlly()
        {
            // Creates testing pieces
            IPiece myKing = new King(Color.White);
            IPiece friendPawn = new Pawn(Color.White);

            // Creates locations for tested pieces
            IBoardLocation source = new ChessBoardLocation(4, 3, "d4");
            IBoardLocation friendSource = new ChessBoardLocation(4, 2, "c4");

            // Creates temporary board to test piece interactions
            var tempState = new ChessState(8, 8);

            // Tests movement if there is a piece in betweem destination and source
            tempState[source] = myKing;           // Added myKing to the chessboard
            tempState[friendSource] = friendPawn; // Added friendPawn to the chessBoard

            //The king cant capture a friend pawn
            Assert.IsFalse(myKing.CanMove(source, friendSource, tempState));
        }
        
        [TestMethod]
        public void T02_rookCanCaptureEnemy()
        {
            // Creates testing pieces
            IPiece myRook = new Rook(Color.White);
            IPiece enemyPawn = new Pawn(Color.Black);

            // Creates locations for tested pieces
            IBoardLocation source = new ChessBoardLocation(0, 0, "a1");
            IBoardLocation enemySource = new ChessBoardLocation(4, 0, "a4");

            // Creates temporary board to test piece interactions
            var tempState = new ChessState(8, 8);

            // Tests movement if there is a piece in betweem destination and source
            tempState[source] = myRook;         // Added myRook to the chessboard
            tempState[enemySource] = enemyPawn; // Added enemyPawn to the chessBoard

            //The rook can capture an enemy rook
            Assert.IsTrue(myRook.CanMove(source, enemySource, tempState));
        }

        [TestMethod]
        public void T03_rookCannotCaptureAlly()
        {
            // Creates testing pieces
            IPiece myRook = new Rook(Color.White);
            IPiece friendRook = new Pawn(Color.White);

            // Creates locations for tested pieces
            IBoardLocation source = new ChessBoardLocation(0, 0, "a1");
            IBoardLocation friendSource = new ChessBoardLocation(4, 0, "a4");

            // Creates temporary board to test piece interactions
            var tempState = new ChessState(8, 8);

            // Tests movement if there is a piece in betweem destination and source
            tempState[source] = myRook;           // Added myRook to the chessboard
            tempState[friendSource] = friendRook; // Added friendRook to the chessBoard

            //The rook cant capture a friend rook
            Assert.IsFalse(myRook.CanMove(source, friendSource, tempState));
        }

        [TestMethod]
        public void T04_pawnCanCaptureEnemy()
        {
            // Creates testing pieces
            IPiece myPawn = new Pawn(Color.White);
            IPiece enemyPawn = new Pawn(Color.Black);

            // Creates locations for tested pieces
            IBoardLocation source = new ChessBoardLocation(6, 3, "d2");
            IBoardLocation enemySource = new ChessBoardLocation(4, 3, "d4");
            IBoardLocation source = new ChessBoardLocation(6, 3, "d2");
            IBoardLocation destination = new ChessBoardLocation(5, 4, "e3");  //it was 4,3, d4

            // Creates temporary board to test piece interactions
            var tempState = new ChessState(8, 8);
            // Added myPawn to the chessboard
            tempState[source] = myPawn;
            // Added enemyPawn to the chessboard
            tempState[destination] = enemyPawn;

            // Tests movement if there is a piece in betweem destination and source
            tempState[source] = myPawn;         // Added myPawn to the chessboard
            tempState[enemySource] = enemyPawn; // Added enemyPawn to the chessBoard

            // The pawn can capture an enemy pawn
            Assert.IsTrue(myPawn.CanMove(source, enemySource, tempState));
        }


        [TestMethod]
        public void T05_pawnCannotCaptureAlly()
        {
            // Creates testing pieces
            IPiece myPawn = new Pawn(Color.White);
            IPiece friendPawn = new Pawn(Color.White);

            // Creates locations for tested pieces
            IBoardLocation source = new ChessBoardLocation(6, 3, "d2");
            IBoardLocation friendSource = new ChessBoardLocation(5, 3, "d3");

            // Creates temporary board to test piece interactions
            var tempState = new ChessState(8, 8);

            // Tests movement if there is a piece in betweem destination and source
            tempState[source] = myPawn;           // Added myPawn to the chessboard
            tempState[friendSource] = friendPawn; // Added friendPawn to the chessBoard

            // The pawn cant capture a friend pawn
            Assert.IsFalse(myPawn.CanMove(source, friendSource, tempState));
        }
        
        [TestMethod]
        public void T06_bishopCanCaptureEnemy()
        {
            // Creates testing pieces
            IPiece myBishop = new Bishop(Color.White);
            IPiece enemyPawn = new Pawn(Color.Black);

            // Creates locations for tested pieces
            IBoardLocation source = new ChessBoardLocation(2, 0, "c1");
            IBoardLocation enemySource = new ChessBoardLocation(3, 1, "d2");

            // Creates temporary board to test piece interactions
            var tempState = new ChessState(8, 8);

            // Tests movement if there is a piece in betweem destination and source
            tempState[source] = myBishop;       // Added myBishop to the chessboard
            tempState[enemySource] = enemyPawn; // Added enemyPawn to the chessBoard

            //The Bishop can capture an enemy rook
            Assert.IsTrue(myBishop.CanMove(source, enemySource, tempState));
        }

        [TestMethod]
        public void T07_bishopCannotCaptureAlly()
        {
            // Creates testing pieces
            IPiece myBishop = new Bishop(Color.White);
            IPiece friendPawn = new Pawn(Color.White);

            // Creates locations for tested pieces
            IBoardLocation source = new ChessBoardLocation(2, 0, "c1");
            IBoardLocation friendSource = new ChessBoardLocation(4, 2, "e3");

            // Creates temporary board to test piece interactions
            var tempState = new ChessState(8, 8);

            // Tests movement if there is a piece in betweem destination and source
            tempState[source] = myBishop;         // Added myBishop to the chessboard
            tempState[friendSource] = friendPawn; // Added friendPawn to the chessBoard

            //The rook cant capture a friend rook
            Assert.IsFalse(myBishop.CanMove(source, friendSource, tempState));
        }
        
        [TestMethod]
        public void T08_knightCanCaptureEnemy()
        {
            // Creates testing pieces
            IPiece myKnight = new Knight(Color.White);
            IPiece enemyPawn = new Pawn(Color.Black);

            // Creates locations for tested pieces
            IBoardLocation source = new ChessBoardLocation(1, 0, "b1");
            IBoardLocation enemySource = new ChessBoardLocation(2, 2, "c3");

            // Creates temporary board to test piece interactions
            var tempState = new ChessState(8, 8);

            // Tests movement if there is a piece in betweem destination and source
            tempState[source] = myKnight;       // Added myKnight to the chessboard
            tempState[enemySource] = enemyPawn; // Added enemyPawn to the chessBoard

            //The Knight can capture an enemy piece
            Assert.IsTrue(myKnight.CanMove(source, enemySource, tempState));
        }

        [TestMethod]
        public void T09_knightCannotCaptureAlly()
        {
            // Creates testing pieces
            IPiece myKnight = new Knight(Color.White);
            IPiece friendPawn = new Pawn(Color.White);

            // Creates locations for tested pieces
            IBoardLocation source = new ChessBoardLocation(1, 0, "b1");
            IBoardLocation friendSource = new ChessBoardLocation(3, 1, "d2");

            // Creates temporary board to test piece interactions
            var tempState = new ChessState(8, 8);

            // Tests movement if there is a piece in betweem destination and source
            tempState[source] = myKnight;         // Added myKnight to the chessboard
            tempState[friendSource] = friendPawn; // Added friendPawn to the chessBoard

            //The Knight cant capture an friend piece
            Assert.IsFalse(myKnight.CanMove(source, friendSource, tempState));
        }

        [TestMethod]
        public void T10_queenCanCaptureEnemy()
        {
            // Creates testing pieces
            IPiece myQueen = new Queen(Color.White);
            IPiece enemyPawn = new Pawn(Color.Black);

            // Creates locations for tested pieces
            IBoardLocation source = new ChessBoardLocation(4, 3, "d4");
            IBoardLocation enemySource = new ChessBoardLocation(4, 0, "a4");

            // Creates temporary board to test piece interactions
            var tempState = new ChessState(8, 8);

            // Tests movement if there is a piece in betweem destination and source
            tempState[source] = myQueen;        // Added myQueen to the chessboard
            tempState[enemySource] = enemyPawn; // Added enemyPawn to the chessBoard

            // The queen can capture an enemy queen
            Assert.IsTrue(myQueen.CanMove(source, enemySource, tempState));
        }

        [TestMethod]
        public void T11_queenCannotCaptureAlly()
        {
            // Creates testing pieces
            IPiece myQueen = new Queen(Color.White);
            IPiece friendPawn = new Pawn(Color.White);

            // Creates locations for tested pieces
            IBoardLocation source = new ChessBoardLocation(4, 3, "d4");
            IBoardLocation friendSource = new ChessBoardLocation(2, 5, "f6");

            // Creates temporary board to test piece interactions
            var tempState = new ChessState(8, 8);

            // Tests movement if there is a piece in betweem destination and source
            tempState[source] = myQueen;          // Added myQueen to the chessboard
            tempState[friendSource] = friendPawn; // Added friendPawn to the chessBoard


            // The queen cant capture a friend pawn
            Assert.IsFalse(myQueen.CanMove(source, friendSource, tempState));
        }
    }
}
