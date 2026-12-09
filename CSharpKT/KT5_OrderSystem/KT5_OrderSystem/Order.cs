using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace KT5_OrderSystem
{
    public enum OrderStatus { Draft, Confirmed, Shipped, Cancelled }

    // Заказ: список позиций, статус, ленивое Summary
    public class Order
    {
        public string Number { get; init; }

        public DateTime CreatedAt { get; init; } = DateTime.UtcNow;

        private OrderStatus _status = OrderStatus.Draft;

        // Снаружи только чтение: меняется только через Confirm / Ship / Cancel
        public OrderStatus Status => _status;

        private readonly List<OrderItem> _items = new List<OrderItem>();

        // Снаружи только чтение (IReadOnlyList), внутри — обычный List
        public IReadOnlyList<OrderItem> Items => _items;

        // Кэш для ленивого Summary; сбрасывается при любом изменении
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

            // Резерв товара: если не хватает — исключение и никаких изменений
            if (!item.Product.TryReserve(item.Quantity))
                throw new InvalidOperationException(string.Format(
                    CultureInfo.InvariantCulture,
                    "Недостаточно товара \"{0}\" на складе: запрошено {1}, доступно {2}",
                    item.Product.Name, item.Quantity, item.Product.Stock));

            _items.Add(item);
            _cachedSummary = null; // сброс кэша
        }

        // Draft -> Confirmed
        public void Confirm()
        {
            if (_status != OrderStatus.Draft)
                throw new InvalidOperationException(
                    "Подтвердить можно только заказ в статусе Draft");
            _status = OrderStatus.Confirmed;
            _cachedSummary = null;
        }

        // Confirmed -> Shipped
        public void Ship()
        {
            if (_status != OrderStatus.Confirmed)
                throw new InvalidOperationException(
                    "Отгрузить можно только заказ в статусе Confirmed");
            _status = OrderStatus.Shipped;
            _cachedSummary = null;
        }

        // Draft или Confirmed -> Cancelled
        public void Cancel()
        {
            if (_status != OrderStatus.Draft && _status != OrderStatus.Confirmed)
                throw new InvalidOperationException(
                    "Отменить можно только заказ в статусе Draft или Confirmed");
            _status = OrderStatus.Cancelled;
            _cachedSummary = null;
        }

        // Вычисляемое свойство
        public decimal Total => Items.Sum(i => i.Subtotal);

        // Ленивое свойство: строка строится при первом обращении и кэшируется
        // до изменения состава заказа или статуса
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
