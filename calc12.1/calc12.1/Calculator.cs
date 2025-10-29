using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace calc12._1
{
    internal static class Calculator
    {
        public static int Sum(int input_a,int input_b)
        {
            return input_a + input_b;
        }

        public static int Min(int input_a,int input_b)
        { 
            return input_a - input_b;
        }

        public static int Mult(int input_a, int input_b)
        { 
            return input_a * input_b;
        }

        public static int Devis(int input_a,int input_b)
        {
            if (input_b == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ERROR: деление на ноль не возможно.");
                Console.ResetColor();
                return 0;
            }
            else 
            {
                return input_a / input_b;
            }
            
        }
    }
}
