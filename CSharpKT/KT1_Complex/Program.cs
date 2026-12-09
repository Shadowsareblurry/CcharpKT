using System;

namespace KT1
{
    class Program
    {
        static void Main()
        {
            Complex a = new Complex(5, 7);
            Complex b = new Complex(2, -3);
            Complex c = new Complex(5, 7);

            Console.WriteLine($"a = {a}");
            Console.WriteLine($"b = {b}");
            Console.WriteLine($"a + b = {a + b}");
            Console.WriteLine($"a - b = {a - b}");
            Console.WriteLine($"a * b = {a * b}");
            Console.WriteLine($"a / b = {a / b}");
            Console.WriteLine($"-a    = {-a}");
            Console.WriteLine($"a == b : {a == b}");
            Console.WriteLine($"a != b : {a != b}");
            Console.WriteLine($"a == c : {a == c}");

            try
            {
                Complex zero = new Complex(0, 0);
                Console.WriteLine(a / zero);
            }
            catch (DivideByZeroException e)
            {
                Console.WriteLine($"Ошибка: {e.Message}");
            }
        }
    }
}
