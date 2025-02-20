using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessLib
{
    public interface IBoard
    {
        public interface IBoard
        {
            int NRows
            {
                get;
            }
            int NColumns
            {
                get;
            }
            IBoardLocation this[int row, int column] { get; }
            IBoardLocation this[string squareName] { get; }
        }
    }
}
