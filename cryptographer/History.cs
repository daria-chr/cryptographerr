using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cryptographer
{
    internal class History
    {
        private static List<string> historyList = new List<string>();
        public static void Add(string original, string result, string cipherName)
        {
            string record = $"{original} -> {result} ({cipherName})";
            historyList.Add(record);
        }
        public static void Show()
        {
            Console.Clear();
            Console.WriteLine(" ИСТОРИЯ ШИФРОВАНИЯ ");
            if (historyList.Count == 0)
            {
                Console.WriteLine("История пуста");
            }
            else
            {
                for (int i = 0; i < historyList.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {historyList[i]}");
                }
            }
            Console.WriteLine();
            Console.WriteLine("Нажмите любую клавишу для выхода");
            Console.ReadKey();
        }
        public static void Clear()
        {
            historyList.Clear();
            Console.WriteLine();
            Console.WriteLine("История очищена");
            Console.WriteLine();
            Console.ReadKey();
        }
    }
}

