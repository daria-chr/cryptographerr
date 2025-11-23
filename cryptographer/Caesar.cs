using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cryptographer
{
    internal class Caesar
    {
        public static void Start()
        {
            Console.Clear();
            Console.WriteLine(" ЦЕЗАРЬ ");
            Console.WriteLine("Введите 'stop' для возврата в меню");
            while (true)
            {
                Console.Write("\nТекст: ");
                string text = Console.ReadLine();
                if (text.ToLower() == "stop")
                    break;
                Console.Write("Сдвиг: ");
                int shift = int.Parse(Console.ReadLine());
                string result = "";
                foreach (char c in text)
                {
                    if (char.IsLetter(c))
                    {
                        if (IsEnglish(c))
                        {
                            char first;
                            if (char.IsUpper(c))
                            {
                                first = 'A';
                            }
                            else
                            {
                                first = 'a';
                            }
                            char newChar = (char)(((c - first + shift + 26) % 26) + first); 
                            result += newChar;
                        }
                        else if (IsRussian(c))
                        {
                            char first;
                            if (char.IsUpper(c))
                            {
                                first = 'А';
                            }
                            else
                            {
                                first = 'а';
                            }
                            char newChar = (char)(((c - first + shift + 32) % 32) + first);
                            result += newChar;
                        }
                        else
                        {
                            result += c;
                        }
                    }
                    else
                    {
                        result += c;
                    }
                }
                Console.WriteLine("Результат: " + result);
                History.Add(text, result, "Цезарь");
            }
        }
        private static bool IsEnglish(char c)
        {
            return (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z');
        }
        private static bool IsRussian(char c)
        {
            return (c >= 'А' && c <= 'Я') || (c >= 'а' && c <= 'я');
        }
    }
}

