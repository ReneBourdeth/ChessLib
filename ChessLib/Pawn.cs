using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

////namespace ChessLib
////{
////    public class Pawn : IPiece
////    {
////        public Pawn(Color pawnColor)
////        {
////            Color = pawnColor;
////            Abbreviation = (Color == Color.Black) ? "p" : "P";

////        }

////        public Color Color { get; }

////        public string Abbreviation { get; }


////        public bool CanMove(IBoardLocation source, IBoardLocation destination, bool isCapture)
////        {
////            //direction matters here, so we don't use absolute value. Pawn cannot move backwards, but can move left or right
////            //int rowDifference = destination.Row - source.Row;
////            //int columnDifference = destination.Column - source.Column;

////            //int moveDirection = (this.Color == Color.White) ? 1 : -1;
////            ////if the pawn is moving forward one square:
////            //if (columnDifference == 0 && rowDifference == moveDirection)
////            //{
////            //    return true;
////            //}
////            //if (isCapture && Math.Abs(columnDifference) == 1 && rowDifference == moveDirection)
////            //{
////            //    return true;
////            //}
////            return false;
////        }

////        public bool CanMove(IBoardLocation source, IBoardLocation destination, IChessState gameState)
////        {
////            //JF: Fixed multiple returns
////            bool result = false;

////            int START_ROW = this.Color == Color.White ?  6 : 1;
////            int MOV_DIR = (this.Color == Color.White) ? -1 : 1;


////            int VALID_ROW = source.Row + MOV_DIR;
////            int VALID_COL = source.Column;

////            //  1 -> forward move for White pawn
////            // -1 -> forward move for black pawn


////            //JF: Cleaned up logic for pawn movement
////            int ROW_DIF = (destination.Row - source.Row) * MOV_DIR;

////            //check to see if we're starting from beginning and tried to move 2 spaces
////            if (source.Row == START_ROW && ROW_DIF == 2 && VALID_COL == destination.Column)
////            {
////                result = true;
////            }
////            //we moved 1 space up
////            else
////            if (ROW_DIF == 1 && VALID_COL == destination.Column)
////            {
////                result = true;
////            }

////            return result;
////        }

////    }
////}
//namespace ChessLib
//{
//    public class Pawn : IPiece
//    {
//        public Pawn(Color pawnColor)
//        {
//            Color = pawnColor;
//            Abbreviation = (Color == Color.Black) ? "p" : "P";

//        }
//        public Color Color { get; }

//        public string Abbreviation { get; }


//        public bool CanMove(IBoardLocation source, IBoardLocation destination, bool isCapture)
//        {
//            //direction matters here, so we don't use absolute value. Pawn cannot move backwards, but can move left or right
//            int rowDifference = destination.Row - source.Row;
//            int columnDifference = destination.Column - source.Column;

//            int moveDirection = (this.Color == Color.White) ? 1 : -1;
//            bool returnValue = false;
//            //if the pawn is moving forward one square:
//            if (columnDifference == 0 && rowDifference == moveDirection)
//            {
//                returnValue = true;
//            }
//            if (isCapture && Math.Abs(columnDifference) == 1 && rowDifference == moveDirection)
//            {
//                returnValue = true;
//            }
//            return returnValue;
//        }

//        // Rules
//        // pawn CANNOT move backwards; it can ONLY move forward
//        // it can ONLY capture the enemy's piece
//        // it can ONLY capture diagonal
//        // it can ONLY move diagonal if it isCapture
//        // it can move two steps forward in its' first move, and one step afterwards
//        // they can not jump the pieces
//        public bool CanMove(IBoardLocation source, IBoardLocation destination, IChessState gameState)
//        {
//            int rowDiff = destination.Row - source.Row;
//            int colDiff = destination.Column - source.Column;

//            // 1 -> forward move for White pawn
//            // -1 -> forward move for black pawn
//            int moveDirection = (this.Color == Color.White) ? 1 : -1;

//            // Check if there is a piece at the destination
//            IPiece destinationPiece = gameState[destination.Row, destination.Column];

//            // Normal Move: Pawn moves forward by 1 square (only if the square is empty)
//            if (colDiff == 0 && rowDiff == moveDirection && destinationPiece == null)
//            {
//                return true;
//            }

//            // First Move: Pawn moves forward by 2 squares (only if both squares are empty)
//            if (colDiff == 0 && rowDiff == 2 * moveDirection &&
//                source.Row == ((this.Color == Color.White) ? 2 : 7) &&
//                destinationPiece == null &&
//                gameState[source.Row + moveDirection, source.Column] == null)   // prevent jump by checking square ahead
//            {
//                return true;
//            }

//            // Capture Move: Pawn moves diagonally by 1 square to capture an opponent's piece
//            if (Math.Abs(colDiff) == 1 && rowDiff == moveDirection && destinationPiece != null &&
//                destinationPiece.Color != this.Color)
//            {
//                return true;
//            }

//            // Invalid move
//            return false;
//        }

//    }
//}

using System.Drawing;
using ChessLib;

public class Pawn : IPiece
{
    public Color Color { get; }
    public string Abbreviation => Color == Color.White ? "P" : "p";

    public Pawn(Color color)
    {
        Color = color;
    }

    public bool CanMove(IBoardLocation from, IBoardLocation to, bool isCapture)
    {
        int direction = Color == Color.White ? -1 : 1;
        int startRow = Color == Color.White ? 6 : 1;

        int rowDiff = to.Row - from.Row;
        int colDiff = to.Column - from.Column;

        if (isCapture)
        {
            // Pawn captures diagonally by 1 square
            return rowDiff == direction && Math.Abs(colDiff) == 1;
        }
        else
        {
            // Move forward by 1
            if (rowDiff == direction && colDiff == 0)
                return true;

            // Move forward by 2 if on starting row
            if (from.Row == startRow && rowDiff == 2 * direction && colDiff == 0)
                return true;
        }

        return false;
    }

    public bool CanMove(IBoardLocation from, IBoardLocation to, IChessState state)
    {
        IPiece targetPiece = state[to];

        bool isCapture = targetPiece != null && targetPiece.Color != this.Color;

        // Can't capture your own piece
        if (targetPiece != null && targetPiece.Color == this.Color)
            return false;

        return CanMove(from, to, isCapture);
    }
}