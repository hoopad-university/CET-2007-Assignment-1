using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET_2007_Assignment_1
{
    /// <summary>
    /// The exception that is thrown when a player selects an invalid character choice.
    /// </summary>
    internal class InvalidPlayerException: Exception
    {
        private static String massage = "Not a valid choice to pick as a character. Please try one of the given options. ";
        /// <summary>
        /// Constructer which inherits from the exception class and passes the massage above through
        /// </summary>
        public InvalidPlayerException() : base(massage) { }
        
    }

}
