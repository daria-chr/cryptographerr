using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cryptographer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Добро пожаловать в программу шифрования!");
                Console.WriteLine("Выберите номер шифра или желаемого действия:");
                Console.WriteLine("1 - Цезарь");
                Console.WriteLine("2 - Атбаш");
                Console.WriteLine("3 - Переворот");
                Console.WriteLine("4 - Цифровой");
                Console.WriteLine("5 - Зеркальный");
                Console.WriteLine("6 - История");
                Console.WriteLine("7 - Очистить историю");
                Console.WriteLine("8 - Выход"); 
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        Caesar.Start();
                        break;
                    case "2":
                        Atbash.Start();
                        break;
                    case "3":
                        Reverse.Start();
                        break;
                    case "4":
                        Number.Start();
                        break;
                    case "5":
                        Mirror.Start();
                        break;
                    case "6":
                        History.Show();
                        break;
                    case "7":
                        History.Clear();
                        break;
                    case "8":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор! Выберите от 1 до 8");
                        Console.WriteLine("Нажмите любую клавишу чтобы попробовать снова");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}
