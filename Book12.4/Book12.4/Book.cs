using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Book12._4
{
    internal class Book
    {
        private readonly int ID;
        private string Title;
        private bool er_title = true;
        private string Description;
        private bool er_Des = true;


        public Book(int input_ID)
        { 
            this.ID = input_ID;
        }

        public string cetTitle 
        {
            get { return Title; }
            set
            {
                if (String.IsNullOrWhiteSpace(value) == true)
                {
                    er_title = true;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("ERROR: название не может быть пустым.");
                    Console.ResetColor();
                }
                else 
                {
                    er_title = false;
                    Title = value;
                }
            }
        }

        public string cetDes
        {
            get { return Description; }
            set
            {
                if (String.IsNullOrWhiteSpace(value) == true)
                {
                    er_Des = true;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("ERROR: Автор не может быть пустым.");
                    Console.ResetColor();
                }
                else
                {
                    er_Des = false;
                    Description = value;
                }
            }
        }

        public void InfoShow()
        {
            if (er_Des == false && er_title == false)
            {
                Console.WriteLine($"Название книги:{Title}\nАвтор:{Description}\nID:{ID}");
            }
        }
    }
}
