using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessLib
{
    public class ChessBoardLocation : IBoardLocation
    {
        public ChessBoardLocation(int row, int column, string name)
        {
            Row = row;
            Column = column;
            Name = name;
        }

        public int Row
        {
            get;
        }
        public int Column
        {
            get;
        }
        public string Name
        {
            get;
        }

        public bool Equals(IBoardLocation? other)
        {
            return other != null && Row.Equals(other.Row) &&
                Column.Equals(other.Column);
        }
    }
}
