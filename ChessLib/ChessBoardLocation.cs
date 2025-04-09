using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessLib
{
    public class ChessBoardLocation : IBoardLocation
    {
        public string Name { get; }
        public   int  Row  { get; }
        public   int  Col  { get; }

        public ChessBoardLocation(int row, int col, string name)
        {
            Row  = row;
            Col  = col;
            Name = name;
        }

        public bool Equals(IBoardLocation? other)
        {
            return (other != null) && (Row.Equals(other.Row) && Col.Equals(other.Col));
        }
    }
}
