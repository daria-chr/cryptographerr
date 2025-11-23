using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cryptographer
{
    internal class Atbash
    {
        public static void Start()
        {
            Console.Clear();
            Console.WriteLine(" АТБАШ ");
            Console.WriteLine("Введите 'stop' для возврата в меню");
            while (true)
            {
                Console.Write("\nТекст: ");
                string text = Console.ReadLine();
                if (text.ToLower() == "stop")
                    break;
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
                            char newChar = (char)((25 - (c - first)) + first);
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
                            char newChar = (char)((32 - (c - first)) + first);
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
                History.Add(text, result, "Атбаш");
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

