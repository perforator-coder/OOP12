using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Book12._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book test_book = new Book(112322331);
            test_book.cetTitle = "test_title";
            test_book.cetDes = "Test_autor";
            test_book.InfoShow();
            Console.ReadKey();
        }
    }
}
