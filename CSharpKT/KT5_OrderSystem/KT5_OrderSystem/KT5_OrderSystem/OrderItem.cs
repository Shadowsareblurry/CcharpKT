using System;

namespace KT5_OrderSystem
{
    // товар + количество
    public class OrderItem
    {
        
        public Product Product { get; init; }

        private int _quantity;

    
        public int Quantity
        {
            get => _quantity;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Количество должно быть положительным");
                _quantity = value;
            }
        }

   
        public decimal Subtotal => Product.Price * Quantity;

        public OrderItem(Product product, int quantity)
        {
            Product = product;
            Quantity = quantity; // через сеттер с валидацией
        }
    }
}
