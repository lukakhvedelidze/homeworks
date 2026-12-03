using System;
using System.Collections.Generic;

namespace homeworks
{
    public static class CollectionHelper
    {
        
        public static void PrintReverse<T>(IEnumerable<T> collection)
        {
            List<T> list = new List<T>(collection);
            Console.WriteLine("კოლექცია უკუღმა:");
            for (int i = list.Count - 1; i >= 0; i--)
            {
                Console.Write(list[i] + " ");
            }
            Console.WriteLine();
        }

        
        public static T GetFirstElement<T>(IEnumerable<T> collection)
        {
            foreach (var item in collection)
            {
                return item; 
            }
            throw new ArgumentException("კოლექცია ცარიელია.");
        }

      
        public static T GetLastElement<T>(IEnumerable<T> collection)
        {
            T last = default(T);
            bool hasItem = false;
            foreach (var item in collection)
            {
                last = item;
                hasItem = true;
            }
            if (!hasItem) throw new ArgumentException("კოლექცია ცარიელია.");
            return last;
        }

        
        public static bool ContainsElement<T>(IEnumerable<T> collection, T value)
        {
            foreach (var item in collection)
            {
                if (EqualityComparer<T>.Default.Equals(item, value))
                {
                    return true;
                }
            }
            return false;
        }

        
        public static int CountElements<T>(IEnumerable<T> collection)
        {
            int count = 0;
            foreach (var item in collection)
            {
                count++;
            }
            return count;
        }

        
        public static int FindIndex<T>(IEnumerable<T> collection, T value)
        {
            int index = 0;
            foreach (var item in collection)
            {
                if (EqualityComparer<T>.Default.Equals(item, value))
                {
                    return index;
                }
                index++;
            }
            return -1;
        }
    }
}