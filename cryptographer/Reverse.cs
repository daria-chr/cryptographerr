using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cryptographer
{
    internal class Reverse
    {
        public static void Start()
        {
            Console.Clear();
            Console.WriteLine(" ПЕРЕВОРОТ ");
            Console.WriteLine("Введите 'stop' для возврата в меню");
            while (true)
            {
                Console.Write("\nТекст: ");
                string text = Console.ReadLine();
                if (text.ToLower() == "stop")
                    break;
                string result = "";
                for (int i = text.Length - 1; i >= 0; i--)
                {
                    result += text[i];
                }
                Console.WriteLine("Результат: " + result);
                History.Add(text, result, "Переворот");
            }
        }
    }
}

