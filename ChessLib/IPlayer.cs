using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessLib
{
    public interface IPlayer
    {
        string FirstName { get; }
        string LastName  { get; }
          int  Rating    { get; }
    }
}
