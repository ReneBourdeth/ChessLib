using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessLib
{
    public class FakePlayer : IPlayer
    {
        public string FirstName
        {
            get
            {
                return "FakeFirst";
            }
        }
        public string LastName
        {
            get
            {
                return "FakeLast";
            }

        }
        public int Rating
        {
            get
            {
                int maxRating = 2800;
                Random rnd = new Random();
                return rnd.Next(maxRating);
            }
        }
    }
}
