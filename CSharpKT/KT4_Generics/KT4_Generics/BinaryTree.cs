using System;
using System.Collections;
using System.Collections.Generic;

namespace KT4
{
    public class BinaryTree<T> : IEnumerable<T> where T : IComparable<T>
    {
        private class Node
        {
            public T Value;
            public Node Left;
            public Node Right;

            public Node(T value)
            {
                Value = value;
                Left = null;
                Right = null;
            }
        }

        private Node _root;
        private int _count;

        public BinaryTree()
        {
            _root = null;
            _count = 0;
        }

        public int Count()
        {
            return _count;
        }

        public void Add(T value)
        {
            if (_root == null)
            {
                _root = new Node(value);
                _count++;
                return;
            }

            Node current = _root;
            while (true)
            {
                int cmp = value.CompareTo(current.Value);
                if (cmp < 0)
                {
                    if (current.Left == null)
                    {
                        current.Left = new Node(value);
                        _count++;
                        return;
                    }
                    current = current.Left;
                }
                else if (cmp > 0)
                {
                    if (current.Right == null)
                    {
                        current.Right = new Node(value);
                        _count++;
                        return;
                    }
                    current = current.Right;
                }
                else
                {
                    // такой элемент уже есть, повторно не добавляем
                    return;
                }
            }
        }

        public bool Contains(T value)
        {
            Node current = _root;
            while (current != null)
            {
                int cmp = value.CompareTo(current.Value);
                if (cmp == 0)
                    return true;
                if (cmp < 0)
                    current = current.Left;
                else
                    current = current.Right;
            }
            return false;
        }

        // обход по возрастанию: левое поддерево, узел, правое поддерево
        public IEnumerator<T> GetEnumerator()
        {
            CustomList<T> sorted = new CustomList<T>();
            InOrder(_root, sorted);
            for (int i = 0; i < sorted.Count(); i++)
                yield return sorted[i];
        }

        private void InOrder(Node node, CustomList<T> result)
        {
            if (node == null)
                return;
            InOrder(node.Left, result);
            result.Add(node.Value);
            InOrder(node.Right, result);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
