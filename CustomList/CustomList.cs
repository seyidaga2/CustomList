using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomList
{
    public class CustomList<T>
    {

        private T[] items;
        public int Count;
        public int Capacity = 4;

        public CustomList()
        {
            Count = 0;
            items = new T[Capacity];
        }


        public void Add(T item)
        {
            if (Count == Capacity)
            {
                Capacity *= 2;
                Array.Resize(ref items, Capacity);
            }

            items[Count++] = item;
            
        }

        public void AddRange(T[] item)
        {
            foreach (var i in item)
            {
                Add(i);
            }
        }


        public void RemoveAt(int index)
        {

            if (index < 0 || index >= Count)
            {
                throw new ArgumentOutOfRangeException("index");
            }

            for (int i = index; i < Count - 1; i++)
            {
                items[i] = items[i + 1];
            }
            Count--;
            items = items[..Count];
        }

        public void Remove(T item)
        {
            if (item == null) throw new ArgumentNullException("item");
            int index = -1;
            for (int i = 0; i < Count; i++)
            {
                if (items[i].Equals(item))
                {
                    index = i; break;
                }
            }

            if (index != -1)
                RemoveAt(index);
        }

        public void Clear()
        {
            Count = 0;
            items = new T[Capacity];
        }

        public void Insert(int index, T item)
        {
            if (index < 0 || index > Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            if (Count == Capacity)
            {
                Capacity *= 2;
                Array.Resize(ref items, Capacity);
            }

            for (int i = Count; i > index; i--)
            {
                items[i] = items[i - 1];
            }

            items[index] = item;
            Count++;
        }

        public void InsertRange(int index,T[] item)
        {
            foreach (var i in item)
            {
                Insert(index, i);
                index++;
            }
        }

        public void Print()
        {
            for (int i = 0; i < Count; i++)
            {
                Console.Write(items[i]+" ");
            }
        }
    }
}
