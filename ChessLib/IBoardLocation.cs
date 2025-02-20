using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessLib
{
    public interface IBoardLocation : IEquatable<IBoardLocation>
    {
        int Row
        {
            get;
        }
        int Column
        {
            get;
        }
        string Name
        {
            get;
        }
    }
}
