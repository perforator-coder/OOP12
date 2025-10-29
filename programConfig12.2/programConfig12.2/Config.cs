using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace programConfig12._2
{
    internal class Config
    {
        private const string info_programer = "Иван Богатырев";
        private const string Version = "v2.1";

        public static void ShowInfo()
        {
            Console.WriteLine($"Программа написана:{info_programer}.\nВерсия:{Version}.");
        }
    }
}
