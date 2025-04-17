using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessLib
{
    public interface IBoardLocation : IEquatable<IBoardLocation>
    {
        string Name { get; }
          int  Col  { get; }
          int  Row  { get; }
    }
}
