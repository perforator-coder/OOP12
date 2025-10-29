using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Counter12._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Count test = new Count();
            Count.GetCount();
            Count test2 = new Count();
            Count.GetCount();
            Console.ReadKey();
        }
    }
}
