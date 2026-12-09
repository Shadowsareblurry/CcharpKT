using System;
using System.Collections.Generic;

namespace KT6_Order
{
    /// <summary>
    /// Собственная сортировка последовательности без встроенных средств:
    /// перебор входа — только через IEnumerator (MoveNext / Current / Reset).
    /// </summary>
    public static class SequenceSorter
    {
        public static IEnumerable<T> Order<T>(IEnumerable<T> source, Func<T, T, int> comparer)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            if (comparer == null) throw new ArgumentNullException(nameof(comparer));

            
            int count = 0;
            IEnumerator<T> counter = source.GetEnumerator();
            try
            {
                while (counter.MoveNext()) count++;
            }
            finally
            {
                counter.Dispose();
            }

            
            T[] items = new T[count];
            if (count == 0) return items;

           
            IEnumerator<T> filler = source.GetEnumerator();
            try
            {
                if (!TryReset(filler))
                {
                    filler.Dispose();
                    filler = source.GetEnumerator();
                }

                int index = 0;
                while (filler.MoveNext())
                {
                    items[index++] = filler.Current;
                }
            }
            finally
            {
                filler.Dispose();
            }

            
            
            for (int i = 1; i < items.Length; i++)
            {
                T current = items[i];
                int j = i - 1;
                while (j >= 0 && comparer(items[j], current) > 0)
                {
                    items[j + 1] = items[j];
                    j--;
                }
                items[j + 1] = current;
            }

            return items;
        }

        private static bool TryReset<T>(IEnumerator<T> enumerator)
        {
            try
            {
                enumerator.Reset();
                return true;
            }
            catch (NotSupportedException)
            {
                return false;
            }
        }
    }
}
