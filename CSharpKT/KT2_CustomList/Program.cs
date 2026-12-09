using System;

namespace KT2
{
    class Program
    {
        static void Main()
        {
            CustomList<int> list = new CustomList<int>();

        list.Add(10);
         list.Add(20);
         list.Add(30);
         list.Add(40);
         list.Add(20);
         list.Add(50);

            Console.Write("Список: ");
            foreach (int x in list)
                Console.Write(x + " ");
            Console.WriteLine();
            Console.WriteLine($"Count: {list.Count()}");

            Console.WriteLine($"list[0] = {list[0]}");
            Console.WriteLine($"list[4] = {list[4]}");
            list[1] = 99;
            Console.WriteLine($"После list[1] = 99: list[1] = {list[1]}");

            Console.WriteLine($"IndexOf(30) = {list.IndexOf(30)}");
            Console.WriteLine($"LastIndexOf(20) = {list.LastIndexOf(20)}");
            Console.WriteLine($"IndexOf(777) = {list.IndexOf(777)}");

            Console.WriteLine($"Remove(99): {list.Remove(99)}");
            Console.WriteLine($"Remove(999): {list.Remove(999)}");

            Console.Write("После Remove(99): ");
foreach (int x in list)
    Console.Write(x + " ");
Console.WriteLine();


            list.RemoveAt(0);
            Console.Write("После удаления: ");
            foreach (int x in list)
                Console.Write(x + " ");
            Console.WriteLine();

            try
            {
                int x = list[100];
            }
            catch (ArgumentOutOfRangeException e)
            {
                Console.WriteLine($"Ошибка: {e.Message}");
            }

         CustomList<string> strings = new CustomList<string>();
         strings.Add("hello");
         strings.Add("world");
         Console.WriteLine($"IndexOf(\"world\") = {strings.IndexOf("world")}");
        }
    }
}
