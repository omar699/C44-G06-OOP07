using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ass_7
{
    internal static class Maths
    {
        public static int operationCount = 0;
        public  static int Add(int a, int b)
        {
            operationCount++;
            return a + b;

        }
        public static int Subtract(int a, int b)
        {
            operationCount++;
            return a - b;
        }
        public static int Multiply(int a, int b)
        {
            operationCount++;
            return a * b;
        }
        public static int Divide(int a, int b)
        {
            operationCount++;
            if (b == 0)
            {
                return -1;
            }
            
            return a / b;
        }
        

        public static double Power(int a, int b)
        {
            operationCount++;
            return Math.Pow(a,b);
        }
        public static double Average(int[] arr )
        {
            operationCount++;
            return arr.Average();
        }
        public static int ShowOperationCount()
        {
            return operationCount;
        }
    }
}
