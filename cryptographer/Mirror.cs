using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cryptographer
{
    internal class Mirror
    {
        public static void Start()
        {
            Console.Clear();
            Console.WriteLine(" ЗЕРКАЛЬНЫЙ ШИФР ");
            Console.WriteLine("Введите 'stop' для возврата в меню");
            while (true)
            {
                Console.Write("\nТекст: ");
                string text = Console.ReadLine();
                if (text.ToLower() == "stop")
                    break;
                string result = "";
                for (int i = 0; i < text.Length; i += 2)
                {
                    if (i + 1 < text.Length)
                    {
                        result += text[i + 1];
                        result += text[i];
                    }
                    else
                    {
                        result += text[i];
                    }
                }
                Console.WriteLine("Результат: " + result);
                History.Add(text, result, "Зеркальный");
            }
        }
    }
}

