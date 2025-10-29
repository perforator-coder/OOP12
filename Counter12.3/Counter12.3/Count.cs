using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Counter12._3
{
    internal class Count
    {
        private static int AllCount = 0;

        public Count()
        {
            AllCount++;
        }

        public static int GetCount()
        {
            Console.WriteLine($"Количество обектов:{AllCount}.");
            return AllCount;
        }
    }
}
