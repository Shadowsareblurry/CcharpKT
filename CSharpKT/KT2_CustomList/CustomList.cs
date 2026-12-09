using System;
using System.Collections;
using System.Collections.Generic;

namespace KT2
{
    public class CustomList<T> : IEnumerable<T>
    {
        private T[] _items;
        private int _count;

        public CustomList()
        {
            _items = new T[4];
            _count = 0;
        }

        public CustomList(int capacity)
        {
            if (capacity < 0)
                throw new ArgumentOutOfRangeException(nameof(capacity));
            _items = new T[capacity];
            _count = 0;
        }

        public void Add(T element)
        {
            if (_count == _items.Length)
            {
                int newCapacity = _items.Length * 2;
                if (newCapacity == 0) newCapacity = 4;
                Array.Resize(ref _items, newCapacity);
            }
            _items[_count] = element;
            _count++;
        }

            public bool Remove(T element)
            {
                int index = IndexOf(element);
                if (index == -1)
                    return false;
                RemoveAt(index);
                return true;
            }

            public void RemoveAt(int index)
            {
                if (index < 0 || index >= _count)
                    throw new ArgumentOutOfRangeException(nameof(index));
                for (int i = index; i < _count - 1; i++)
                    _items[i] = _items[i + 1];
                _items[_count - 1] = default(T);
                _count--;
            }

            public int IndexOf(T element)
            {
                for (int i = 0; i < _count; i++)
                    if (Equals(_items[i], element))
                        return i;
                return -1;
            }

            public int LastIndexOf(T element)
            {
                for (int i = _count - 1; i >= 0; i--)
                    if (Equals(_items[i], element))
                        return i;
                return -1;
            }

        public int Count()
        {
            return _count;
        }

        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                    throw new ArgumentOutOfRangeException(nameof(index));
                return _items[index];
            }
            set
            {
                if (index < 0 || index >= _count)
                    throw new ArgumentOutOfRangeException(nameof(index));
                _items[index] = value;
            }
        }

            public IEnumerator<T> GetEnumerator()
            {
                for (int i = 0; i < _count; i++)
                    yield return _items[i];
            }

            IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        }
    }
