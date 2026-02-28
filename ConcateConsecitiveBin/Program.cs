using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConcateConsecitiveBin
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ConsecutiveBinary consecutiveBinary = new ConsecutiveBinary();
            consecutiveBinary.ConcatenatedBinary(3);
            Console.Read();
        }
    }
}
