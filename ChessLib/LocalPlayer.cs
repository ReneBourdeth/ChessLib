using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Versioning;
using System.Text;
using System.Threading.Tasks;

namespace ChessLib
{
    // LocalPlayer IMPLEMENTS IPlayer
    public class LocalPlayer : IPlayer
    {
        public LocalPlayer(string firstName,
            string lastName, int rating)
        {
            FirstName = firstName; 
            LastName = lastName;
            Rating = rating;
        }

        public string FirstName { get; set; } 
        public string LastName { get; set; }
        public int Rating { get; set; }
    }
}
