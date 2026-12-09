using System;
using System.Collections.Generic;

namespace KT3
{
    public class Inventory
    {
        private List<GameItem> _items;

        public Inventory()
        {
            _items = new List<GameItem>();
        }

        public void AddItem(GameItem item)
        {
            if (item.Rarity == Rarity.Legendary)
            {
                for (int i = 0; i < _items.Count; i++)
                {
                    if (_items[i].Name == item.Name)
                    {
                        throw new DoubleLegendaryException("Легендарный предмет \"" + item.Name + "\" уже есть в инвентаре.");
                    }
                }
            }
            _items.Add(item);
        }

        public GameItem GetItem(string name)
        {
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Name == name)
                {
                    GameItem item = _items[i];
                    _items.RemoveAt(i);
                    return item;
                }
            }
            throw new InvalidArgumentException("Предмет \"" + name + "\" не найден в инвентаре.");
        }

        public List<GameItem> GetAllItems(string name)
        {
            List<GameItem> result = new List<GameItem>();
            List<GameItem> toRemove = new List<GameItem>();

            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Name == name)
                {
                    result.Add(_items[i]);
                    toRemove.Add(_items[i]);
                }
            }

            for (int i = 0; i < toRemove.Count; i++)
            {
                _items.Remove(toRemove[i]);
            }

            return result;
        }

        public int GetItemsCount(string name)
        {
            int count = 0;
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Name == name)
                {
                    count++;
                }
            }
            return count;
        }
    }
}
