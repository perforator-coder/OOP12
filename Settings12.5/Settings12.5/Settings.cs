using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Settings12._5
{
    internal class Settings
    {
        private static readonly string Path;
        private static readonly string Messege =  "Проверка на запись в файл\nАвтор: Лабубу";
        private static bool er_exist;
        private static bool er_access;
        private static bool er_Direct_not_exist;
        private static bool er_enter;

        static Settings()
        {
            Console.Write("Введите путь к настройкам:");
            string input = Console.ReadLine();
            if (String.IsNullOrWhiteSpace(input) == true)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ERROR: Путь не может быть пустым");
                Console.ResetColor(); 
                er_enter = true;
            }
            else 
            {
                if (File.Exists(input + "\\Setings.txt") == true)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("ERROR: Файл уже существует.");
                    Console.ResetColor();
                    er_exist = true;
                } else if (Directory.Exists(input) == false)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("ERROR: Не найдена дириктория.");
                    Console.ResetColor();
                    er_Direct_not_exist = true;
                }
                else
                {
                    try // код который выдает ошибку
                    {
                        Path = input + "\\Setings.txt";
                        File.Create(Path).Close();
                        Console.WriteLine($"Создан файл:{Path}");
                        File.WriteAllText(Path, Messege);
                    }
                    catch (UnauthorizedAccessException) // ловим и обрабатываем ошибку
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("ERROR: Отказано в доступе.");
                        Console.ResetColor();
                        er_access = true;
                    }
                }
            }       
        }



        public static void Info()
        {
            if (er_exist == true || er_access == true || er_Direct_not_exist == true|| er_enter == true)
            { return; }
            Console.WriteLine($"Путь до настроек:{Path}");
        }

    }
}
