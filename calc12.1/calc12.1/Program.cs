using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace calc12._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int out_sum = Calculator.Sum(5, 5);
            Console.WriteLine($"Сумма:{out_sum}.");

            int out_min = Calculator.Min(5, 5);
            Console.WriteLine($"Разность:{out_min}.");

            int out_mul = Calculator.Mult(5, 5);
            Console.WriteLine($"Умножение:{out_mul}.");

            int out_dev = Calculator.Devis(5, 5);
            Console.WriteLine($"Деление:{out_dev}.");

            int out_er_dev = Calculator.Devis(5, 0);
            Console.WriteLine($"Деление:{out_er_dev}.");
            Console.ReadKey();



        }
    }
}
