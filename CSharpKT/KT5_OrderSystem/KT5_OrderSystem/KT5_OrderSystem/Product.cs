using System;

namespace KT5_OrderSystem
{
    public class Product
    {
        public Guid Id { get; init; }

        private string _name;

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

        public decimal Price { get; private set; }

        public void ChangePrice(decimal newPrice)
        {
            if (newPrice <= 0)
                throw new ArgumentException("Цена должна быть больше нуля");
            Price = newPrice;
        }

        
        public int Stock { get; private set; }

     
        public string Category { get; init; } = "General";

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

        public void AddStock(int qty)
        {
            if (qty <= 0)
                throw new ArgumentException("Количество должно быть положительным");
            Stock += qty;
        }

        
        public bool TryReserve(int qty)
        {
            if (qty <= 0 || qty > Stock)
                return false;
            Stock -= qty;
            return true;
        }
    }
}
