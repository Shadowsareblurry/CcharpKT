using System;

namespace KT5_OrderSystem
{
    // Позиция заказа: товар + количество
    public class OrderItem
    {
        // После создания менять нельзя
        public Product Product { get; init; }

        private int _quantity;

        // set с валидацией: только положительное количество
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

        // Вычисляемое свойство
        public decimal Subtotal => Product.Price * Quantity;

        public OrderItem(Product product, int quantity)
        {
            Product = product;
            Quantity = quantity; // через сеттер с валидацией
        }
    }
}
