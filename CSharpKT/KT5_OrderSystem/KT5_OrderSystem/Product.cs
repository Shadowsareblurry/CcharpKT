using System;

namespace KT5_OrderSystem
{
    // Товар: Id задаётся только при создании (init), затем неизменяем.
    public class Product
    {
        public Guid Id { get; init; }

        private string _name;

        // set не принимает null / пустую строку / одни пробелы
        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Имя товара не может быть пустым");
                _name = value;
            }
        }

        // Снаружи только чтение, изменение — через ChangePrice
        public decimal Price { get; private set; }

        public void ChangePrice(decimal newPrice)
        {
            if (newPrice <= 0)
                throw new ArgumentException("Цена должна быть больше нуля");
            Price = newPrice;
        }

        // Снаружи только чтение, изменение — через AddStock и TryReserve
        public int Stock { get; private set; }

        // init: задаётся при создании, по умолчанию General
        public string Category { get; init; } = "General";

        // Вычисляемое свойство, без хранения
        public bool IsAvailable => Stock > 0;

        public Product(string name, decimal price, int stock, string category = null)
        {
            Id = Guid.NewGuid();
            Name = name; // через сеттер с валидацией

            if (price <= 0)
                throw new ArgumentException("Цена должна быть больше нуля");
            Price = price;

            if (stock < 0)
                throw new ArgumentException("Остаток не может быть отрицательным");
            Stock = stock;

            if (category != null)
                Category = category;
        }

        // Пополнение склада: отклоняет qty <= 0
        public void AddStock(int qty)
        {
            if (qty <= 0)
                throw new ArgumentException("Количество должно быть положительным");
            Stock += qty;
        }

        // true — если остатка хватает (тогда он уменьшается),
        // false — если не хватает (ничего не меняется)
        public bool TryReserve(int qty)
        {
            if (qty <= 0 || qty > Stock)
                return false;
            Stock -= qty;
            return true;
        }
    }
}
