using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace KT5_OrderSystem
{
    public enum OrderStatus { Draft, Confirmed, Shipped, Cancelled }

    // Заказ: позиции, статус, Summary вкладышь 1
    public class Order
    {
        public string Number { get; init; }

        public DateTime CreatedAt { get; init; } = DateTime.UtcNow;

        private OrderStatus _status = OrderStatus.Draft;
        public OrderStatus Status => _status;

        private readonly List<OrderItem> _items = new List<OrderItem>();

                public IReadOnlyList<OrderItem> Items => _items;

        private string _cachedSummary;

        public Order(string number)
        {
            Number = number;
        }

        public void AddItem(OrderItem item)
        {
            if (_status != OrderStatus.Draft)
                throw new InvalidOperationException(
                    "Добавлять позиции можно только в заказе со статусом Draft");

            if (item == null)
                throw new ArgumentNullException(nameof(item));

            // Резерв товара: если не хватает — исключение и никаких изменений. вкладышь 2
            if (!item.Product.TryReserve(item.Quantity))
                throw new InvalidOperationException(string.Format(
                    CultureInfo.InvariantCulture,
                    "Недостаточно товара \"{0}\" на складе: запрошено {1}, доступно {2}",
                    item.Product.Name, item.Quantity, item.Product.Stock));

            _items.Add(item);
            _cachedSummary = null; 
        }
        public void Confirm()
        {
            if (_status != OrderStatus.Draft)
                throw new InvalidOperationException(
                    "Подтвердить можно только заказ в статусе Draft");
            _status = OrderStatus.Confirmed;
            _cachedSummary = null;
        }

        public void Ship()
        {
            if (_status != OrderStatus.Confirmed)
                throw new InvalidOperationException(
                    "Отгрузить можно только заказ в статусе Confirmed");
            _status = OrderStatus.Shipped;
            _cachedSummary = null;
        }

        public void Cancel()
        {
            if (_status != OrderStatus.Draft && _status != OrderStatus.Confirmed)
                throw new InvalidOperationException(
                    "Отменить можно только заказ в статусе Draft или Confirmed");
            _status = OrderStatus.Cancelled;
            _cachedSummary = null;
        }

        public decimal Total => Items.Sum(i => i.Subtotal);

        // свойство: строка строится при первом обращении и кэшируется
        // до изменения состава заказа или статуса. вкладышь 3
        public string Summary
        {
            get
            {
                if (_cachedSummary == null)
                {
                    _cachedSummary = string.Format(
                        CultureInfo.InvariantCulture,
                        "Order #{0}: {1} items, total {2:0.00}, status {3}",
                        Number, _items.Count, Total, _status);
                }
                return _cachedSummary;
            }
        }
    }
}
