using System;
using System.Collections;
using System.Collections.Generic;

namespace KT4
{
    // Max-куча: наверху всегда наибольший элемент
    public class Heap<T> : IEnumerable<T> where T : IComparable<T>
    {
        private T[] _items;
        private int _count;

        public Heap()
        {
            _items = new T[4];
            _count = 0;
        }

        public int Count()
        {
            return _count;
        }

        public void Add(T value)
        {
            if (_count == _items.Length)
                Array.Resize(ref _items, _items.Length * 2);
            _items[_count] = value;
            SiftUp(_count);
            _count++;
        }

        public T Peek()
        {
            if (_count == 0)
                throw new InvalidOperationException("Куча пуста.");
            return _items[0];
        }

        public T ExtractMax()
        {
            if (_count == 0)
                throw new InvalidOperationException("Куча пуста.");
            T max = _items[0];
            _count--;
            _items[0] = _items[_count];
            _items[_count] = default(T);
            SiftDown(0);
            return max;
        }

        private void SiftUp(int index)
        {
            while (index > 0)
            {
                int parent = (index - 1) / 2;
                if (_items[index].CompareTo(_items[parent]) > 0)
                {
                    Swap(index, parent);
                    index = parent;
                }
                else
                {
                    break;
                }
            }
        }

        private void SiftDown(int index)
        {
            while (true)
            {
                int left = 2 * index + 1;
                int right = 2 * index + 2;
                int largest = index;
                if (left < _count && _items[left].CompareTo(_items[largest]) > 0)
                    largest = left;
                if (right < _count && _items[right].CompareTo(_items[largest]) > 0)
                    largest = right;
                if (largest == index)
                    break;
                Swap(index, largest);
                index = largest;
            }
        }

        private void Swap(int a, int b)
        {
            T tmp = _items[a];
            _items[a] = _items[b];
            _items[b] = tmp;
        }

        // вывод по порядку: от большего к меньшему.
        // куча не меняется — работаем с копией массива
        public IEnumerator<T> GetEnumerator()
        {
            T[] copy = new T[_count];
            for (int i = 0; i < _count; i++)
                copy[i] = _items[i];
            int copyCount = _count;

            while (copyCount > 0)
            {
                yield return copy[0];
                copyCount--;
                copy[0] = copy[copyCount];
                copy[copyCount] = default(T);

                int index = 0;
                while (true)
                {
                    int left = 2 * index + 1;
                    int right = 2 * index + 2;
                    int largest = index;
                    if (left < copyCount && copy[left].CompareTo(copy[largest]) > 0)
                        largest = left;
                    if (right < copyCount && copy[right].CompareTo(copy[largest]) > 0)
                        largest = right;
                    if (largest == index)
                        break;
                    T tmp = copy[index];
                    copy[index] = copy[largest];
                    copy[largest] = tmp;
                    index = largest;
                }
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
