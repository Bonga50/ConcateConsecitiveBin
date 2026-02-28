using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace ConcateConsecitiveBin
{
    public class ConsecutiveBinary
    {
        public int ConcatenatedBinary(int n)
        {
            int mod = 1000000007;
            BigInteger x = 0;

            for (int i = 0; i < n + 1; i++) {
                int length = Convert.ToString(i, 2).Length;
                x = ((x << length) + i) % 1000000007;
            }

            return (int)x;

        }

        public string convertToBin(int count, string x) {

            
            if (count<=0)
            {
                return x;
            }
            string tempx = Convert.ToString(count, 2);
            count--;
            x = tempx + x;
            x = convertToBin(count,x);
            return x;
        }

        
    }
}
