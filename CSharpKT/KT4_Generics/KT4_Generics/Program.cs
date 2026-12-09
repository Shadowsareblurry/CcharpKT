using System;

namespace KT4
{
    class Program
    {
        static void Main()
        {
            // CustomList
            CustomList<int> numbers = new CustomList<int>();
            numbers.Add(50);
            numbers.Add(10);
            numbers.Add(30);
            numbers.Add(10);

            Console.Write("CustomList<int>: ");
            foreach (int x in numbers)
                Console.Write(x + " ");
            Console.WriteLine();
            Console.WriteLine($"Count: {numbers.Count()}");
            Console.WriteLine($"IndexOf(30) = {numbers.IndexOf(30)}");
            Console.WriteLine($"IndexOf(777) = {numbers.IndexOf(777)}");

            numbers.Remove(10);
            Console.Write("После Remove(10): ");
            foreach (int x in numbers)
                Console.Write(x + " ");
            Console.WriteLine();

            CustomList<string> words = new CustomList<string>();
            words.Add("apple");
            words.Add("pear");
            Console.Write("CustomList<string>: ");
            foreach (string s in words)
                Console.Write(s + " ");
            Console.WriteLine();

            // BinaryTree
            BinaryTree<int> tree = new BinaryTree<int>();
            tree.Add(50);
            tree.Add(30);
            tree.Add(70);
            tree.Add(20);
            tree.Add(40);
            tree.Add(60);
            tree.Add(80);

            Console.Write("BinaryTree (по порядку): ");
            foreach (int x in tree)
                Console.Write(x + " ");
            Console.WriteLine();
            Console.WriteLine($"Contains(40): {tree.Contains(40)}");
            Console.WriteLine($"Contains(100): {tree.Contains(100)}");

            BinaryTree<string> names = new BinaryTree<string>();
            names.Add("masha");
            names.Add("petya");
            names.Add("anya");
            Console.Write("BinaryTree<string> (по порядку): ");
            foreach (string s in names)
                Console.Write(s + " ");
            Console.WriteLine();

            // Heap
            Heap<int> heap = new Heap<int>();
            heap.Add(15);
            heap.Add(42);
            heap.Add(7);
            heap.Add(23);
            heap.Add(9);

            Console.Write("Heap (по порядку): ");
            foreach (int x in heap)
                Console.Write(x + " ");
            Console.WriteLine();
            Console.WriteLine($"Peek: {heap.Peek()}");
            Console.WriteLine($"ExtractMax: {heap.ExtractMax()}");
            Console.Write("Heap после ExtractMax: ");
            foreach (int x in heap)
                Console.Write(x + " ");
            Console.WriteLine();
        }
    }
}
