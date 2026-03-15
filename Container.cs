using System;
using System.Collections.Generic;
using System.Text;

namespace Advacned_C___1
{
    // Q2 
    public class Container<T>
    {
   
        private T[] _items = new T[10];
        private int _count = 0;


        public void Add(T item)
        {
            if (_count < _items.Length)
            {
                _items[_count] = item;
                _count++;
            }
            else
            {
                Console.WriteLine("Container is full!");
            }
        }

      
        public T Get(int index)
        {
            if (index >= 0 && index < _count)
            {
                return _items[index];
            }
            throw new IndexOutOfRangeException("Invalid index.");
        }

       
        public int Count => _count;
    }
}
