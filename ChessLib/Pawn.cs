using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ChessLib
{
    //rules for movement of pawn
    //can move either one step or two steps in it's first move
    //can only move one step afer first move
    //can only capture diagonl;ly
    //can't move backwards
    //can only move forward
    //can only move diagonal if it is isCapture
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
            //int rowDifference = destination.Row - source.Row;
            //int columnDifference = destination.Column - source.Column;

            //int moveDirection = (this.Color == Color.White) ? 1 : -1;
            ////if the pawn is moving forward one square:
            //if (columnDifference == 0 && rowDifference == moveDirection)
            //{
            //    return true;
            //}
            //if (isCapture && Math.Abs(columnDifference) == 1 && rowDifference == moveDirection)
            //{
            //    return true;
            //}
            return false;
        }

        public bool CanMove(IBoardLocation source, IBoardLocation destination, IChessState gameState)
        {
            //JF: Fixed multiple returns
            bool result = false;

            int START_ROW = this.Color == Color.White ?  6 : 1;
            int MOV_DIR = (this.Color == Color.White) ? -1 : 1;

           
            int VALID_ROW = source.Row + MOV_DIR;
            int VALID_COL = source.Column;

            //  1 -> forward move for White pawn
            // -1 -> forward move for black pawn


            //JF: Cleaned up logic for pawn movement
            int ROW_DIF = (destination.Row - source.Row) * MOV_DIR;

            //check to see if we're starting from beginning and tried to move 2 spaces
            if (source.Row == START_ROW && ROW_DIF == 2 && VALID_COL == destination.Column)
            {
                result = true;
            }
            //we moved 1 space up
            else
            if (ROW_DIF == 1 && VALID_COL == destination.Column)
            {
                result = true;
            }

            return result;
        }
    }
}
