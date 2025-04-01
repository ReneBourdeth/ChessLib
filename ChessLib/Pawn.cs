using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessLib
{
    public class Pawn : IPiece
    {
        public Pawn(Color pawnColor)
        {
            Color = pawnColor;
            Abbreviation = (Color == Color.Black) ? "p" : "P";

        }
        public Color Color { get; }

        public string Abbreviation { get; }


        public bool CanMove(IBoardLocation source, IBoardLocation destination, bool isCapture)
        {
            //direction matters here, so we don't use absolute value. Pawn cannot move backwards, but can move left or right
            int rowDifference = destination.Row - source.Row;
            int columnDifference = destination.Column - source.Column;

            int moveDirection = (this.Color == Color.White) ? 1 : -1;
            bool returnValue = false;
            //if the pawn is moving forward one square:
            if (columnDifference == 0 && rowDifference == moveDirection)
            {
                returnValue = true;
            }
            if (isCapture && Math.Abs(columnDifference) == 1 && rowDifference == moveDirection)
            {
                returnValue = true;
            }
            return returnValue;
        }

        // Rules
        // pawn CANNOT move backwards; it can ONLY move forward
        // it can ONLY capture the enemy's piece
        // it can ONLY capture diagonal
        // it can ONLY move diagonal if it isCapture
        // it can move two steps forward in its' first move, and one step afterwards
        // they can not jump the pieces
        public bool CanMove(IBoardLocation source, IBoardLocation destination, IChessState gameState)
        {
            int rowDiff = destination.Row - source.Row;
            int colDiff = destination.Column - source.Column;

            // 1 -> forward move for White pawn
            // -1 -> forward move for black pawn
            int moveDirection = (this.Color == Color.White) ? 1 : -1;

            // Check if there is a piece at the destination
            IPiece destinationPiece = gameState[destination.Row, destination.Column];

            // Normal Move: Pawn moves forward by 1 square (only if the square is empty)
            if (colDiff == 0 && rowDiff == moveDirection && destinationPiece == null)
            {
                return true;
            }

            // First Move: Pawn moves forward by 2 squares (only if both squares are empty)
            if (colDiff == 0 && rowDiff == 2 * moveDirection &&
                source.Row == ((this.Color == Color.White) ? 2 : 7) &&
                destinationPiece == null &&
                gameState[source.Row + moveDirection, source.Column] == null)   // prevent jump by checking square ahead
            {
                return true;
            }

            // Capture Move: Pawn moves diagonally by 1 square to capture an opponent's piece
            if (Math.Abs(colDiff) == 1 && rowDiff == moveDirection && destinationPiece != null &&
                destinationPiece.Color != this.Color)
            {
                return true;
            }

            // Invalid move
            return false;
        }

    }
}