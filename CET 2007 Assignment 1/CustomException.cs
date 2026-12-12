using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET_2007_Assignment_1
{
    internal class InvalidPlayerException: Exception
    {
        private static String massage = "Not a valid choice to pick as a character. Please try one of the given options. ";
        public InvalidPlayerException() : base(massage) { }
    }
    internal class InvalidDecisionException : Exception
    {
        private static String massage = "The massage you have typed is not considered a valid option to pick. Please try one of the given options. ";
        public InvalidDecisionException() : base(massage) { }
    }
}
