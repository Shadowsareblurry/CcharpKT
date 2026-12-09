using System;
using System.Collections.Generic;

namespace KT6_Order
{
    public static class Program
    {
        public static void Main()
        {
            
            List<int> numbers = new List<int> { 5, 2, 8, 1, 9, 3, 3, 7 };
            PrintResult("Числа (возрастание)", SequenceSorter.Order(numbers, (a, b) => a.CompareTo(b)));

            
            List<string> words = new List<string> { "pear", "apple", "orange", "banana" };
            PrintResult("Строки (алфавит)   ",
                SequenceSorter.Order(words, (a, b) => string.Compare(a, b, StringComparison.Ordinal)));

            
            PrintResult("Числа (убывание)   ", SequenceSorter.Order(numbers, (a, b) => b.CompareTo(a)));

            
            PrintResult("Пустая последоват. ", SequenceSorter.Order(new int[0], (a, b) => a.CompareTo(b)));
            PrintResult("Один элемент       ", SequenceSorter.Order(new[] { 42 }, (a, b) => a.CompareTo(b)));

           
            IEnumerable<int> lazy = GenerateSquares(4);
            PrintResult("Генератор (yield)  ", SequenceSorter.Order(lazy, (a, b) => a.CompareTo(b)));

            // 6. Проверка аргументов
            try
            {
                SequenceSorter.Order<int>(null!, (a, b) => 0);
            }
            catch (ArgumentNullException)
            {
                Console.WriteLine("Order(null, comparer) -> ArgumentNullException");
            }

            try
            {
                SequenceSorter.Order(numbers, null!);
            }
            catch (ArgumentNullException)
            {
                Console.WriteLine("Order(numbers, null)  -> ArgumentNullException");
            }
        }

        private static IEnumerable<int> GenerateSquares(int count)
        {
            for (int i = count; i > 0; i--)
            {
                yield return i * i;
            }
        }

                private static void PrintResult<T>(string title, IEnumerable<T> sequence)
        {
            Console.Write($"{title}: [");
            IEnumerator<T> enumerator = sequence.GetEnumerator();
            bool first = true;
            while (enumerator.MoveNext())
            {
                if (!first) Console.Write(", ");
                Console.Write(enumerator.Current);
                first = false;
            }
            enumerator.Dispose();
            Console.WriteLine("]");
        }
    }
}
