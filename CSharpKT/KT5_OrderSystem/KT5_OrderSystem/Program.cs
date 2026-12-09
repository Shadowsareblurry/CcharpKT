using System;
using System.Globalization;

namespace KT5_OrderSystem
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // --- 1. Товары с разными ценами и остатками ---
            Product laptop = new Product("Laptop", 1200.00m, 5, "Electronics");
            Product mouse = new Product("Mouse", 25.50m, 10, "Electronics");
            Product coffee = new Product("Coffee", 8.00m, 10); // категория по умолчанию

            Console.WriteLine("=== Товары ===");
            PrintProduct(laptop);
            PrintProduct(mouse);
            PrintProduct(coffee);

            // --- 2. Методы Product: ChangePrice, AddStock, TryReserve ---
            Console.WriteLine();
            Console.WriteLine("=== Методы Product ===");
            laptop.ChangePrice(1150.00m);
            Console.WriteLine("Laptop.ChangePrice(1150): новая цена " + Fmt(laptop.Price));
            mouse.AddStock(5);
            Console.WriteLine("Mouse.AddStock(5): остаток " + mouse.Stock);

            try
            {
                laptop.ChangePrice(0);
            }
            catch (ArgumentException)
            {
                Console.WriteLine("ChangePrice(0) отклонён (цена должна быть > 0)");
            }

            try
            {
                mouse.AddStock(-3);
            }
            catch (ArgumentException)
            {
                Console.WriteLine("AddStock(-3) отклонён (количество должно быть > 0)");
            }

            bool reserved = mouse.TryReserve(2);
            Console.WriteLine("Mouse.TryReserve(2): " + reserved + ", остаток " + mouse.Stock);
            bool reservedFail = mouse.TryReserve(999);
            Console.WriteLine("Mouse.TryReserve(999): " + reservedFail + ", остаток " + mouse.Stock + " (не изменился)");

            // --- 3. Заказ Draft и добавление позиций ---
            Console.WriteLine();
            Console.WriteLine("=== Заказ ===");
            Order order = new Order("ORD-001");
            Console.WriteLine("Создан заказ " + order.Number + ", статус " + order.Status +
                ", время " + order.CreatedAt.ToString("dd.MM.yyyy HH:mm:ss"));

            order.AddItem(new OrderItem(laptop, 2));
            order.AddItem(new OrderItem(mouse, 3));
            order.AddItem(new OrderItem(coffee, 5));

            Console.WriteLine("Total: " + Fmt(order.Total));
            Console.WriteLine("Summary: " + order.Summary);

            // --- 4. Позиция с количеством больше остатка ---
            Console.WriteLine();
            Console.WriteLine("=== Попытка зарезервировать слишком много ===");
            try
            {
                order.AddItem(new OrderItem(coffee, 15));
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("Исключение: " + ex.Message);
            }
            Console.WriteLine("Позиций в заказе: " + order.Items.Count +
                ", Total: " + Fmt(order.Total) + " (заказ не изменился)");
            Console.WriteLine("Остаток Coffee: " + coffee.Stock + " (резерв не списан)");

            // --- 5. Confirm, затем попытка добавить позицию ---
            Console.WriteLine();
            order.Confirm();
            Console.WriteLine("После Confirm: " + order.Summary);
            try
            {
                order.AddItem(new OrderItem(mouse, 1));
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("Исключение: " + ex.Message);
            }

            // --- 6. Ship, финальный Summary и остатки ---
            Console.WriteLine();
            order.Ship();
            Console.WriteLine("После Ship: " + order.Summary);
            try
            {
                order.Cancel();
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("Отмена после отгрузки невозможна: " + ex.Message);
            }

            Console.WriteLine();
            Console.WriteLine("=== Остатки после заказа ===");
            PrintProduct(laptop);
            PrintProduct(mouse);
            PrintProduct(coffee);

            // --- 7. init-свойства менять нельзя: строки ниже не компилируются ---
            // laptop.Id = Guid.NewGuid();                 // CS8852: init-only
            // order.Number = "ORD-002";                   // CS8852: init-only
            // order.CreatedAt = DateTime.Now;             // CS8852: init-only
            // order.Status = OrderStatus.Cancelled;       // CS0272: свойство только для чтения
            // order.Items.Add(new OrderItem(coffee, 1));  // CS1061: у IReadOnlyList нет Add
        }

        static string Fmt(decimal value)
        {
            return value.ToString("0.00", CultureInfo.InvariantCulture);
        }

        static void PrintProduct(Product p)
        {
            Console.WriteLine(p.Name + " [Id=" + p.Id + ", " + p.Category +
                "] цена " + Fmt(p.Price) + ", остаток " + p.Stock +
                ", доступен: " + p.IsAvailable);
        }
    }
}
