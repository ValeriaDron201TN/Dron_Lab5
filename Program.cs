using System;

namespace Dron_Lab5

{
    class Program
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = System.Text.Encoding.Unicode;
            Console.OutputEncoding = System.Text.Encoding.Unicode;

            Console.OutputEncoding = System.Text.Encoding.UTF8;

            
            Console.WriteLine("ЛАБОРАТОРНА РОБОТА №19 (Рядки)");
            Console.Write("Введіть текст: ");
            string input = Console.ReadLine();

            Console.Write("З якої позиції почати видалення? (індекс): ");
            int startPos = int.Parse(Console.ReadLine());

            Console.Write("Скільки символів видалити? (довжина): ");
            int length = int.Parse(Console.ReadLine());

            
            string result = "";

            for (int i = 0; i < input.Length; i++)
            {
         
                if (i < startPos || i >= startPos + length)
                {
                    result += input[i]; 
                }
            }

      
            Console.WriteLine("\nРЕЗУЛЬТАТ");
            Console.WriteLine($"Оригінал: {input}");
            Console.WriteLine($"Після видалення: {result}");

            Console.WriteLine("\nНатисніть Enter, щоб вийти...");
            Console.ReadLine();
        }
    }
}