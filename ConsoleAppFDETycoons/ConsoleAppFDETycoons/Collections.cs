using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppFDETycoons
{
    internal class Collections
    {
        public static void ListEx()
        {
            List<int> ints = new List<int>();
            ints.Add(23);
            ints.Add(56);
            ints.Add(56);
            ints.Add(35);
            ints.Add(2);
            ints.Add(234);
            ints.Add(23);
            ints.Add(56);
            ints.Add(56);
            ints.Add(35);
            ints.Add(2);
            ints.Add(234);
            ints.Add(34);
            ints.Remove(34);  // value
            ints.RemoveAt(0);  // index
            ints.Insert(0, 100);
            foreach (var item in ints)  // iterate
            {
                Console.WriteLine(item);
            }
        }

        public static void Sortedset()
        {
            SortedSet<int> obj = new SortedSet<int>();
            obj.Add(23);
            obj.Add(567);
            obj.Add(57);
            obj.Add(5);
            obj.Add(5);
            obj.Add(456);
            obj.Add(54);
            obj.Add(23);
            obj.Add(567);
            obj.Add(57);
            obj.Add(5);
            obj.Add(5);
            obj.Add(456);
            obj.Add(54);
            foreach (var item in obj)
            {
                Console.WriteLine(item);
            }
        }

        public static void Hashset()
        {
            HashSet<int> obj = new HashSet<int>();
            obj.Add(23);
            obj.Add(567);
            obj.Add(57);
            obj.Add(5);
            obj.Add(5);
            obj.Add(456);
            obj.Add(54);
            obj.Add(23);
            obj.Add(567);
            obj.Add(57);
            obj.Add(5);
            obj.Add(5);
            obj.Add(456);
            obj.Add(54);
            foreach (var item in obj)
            {
                Console.WriteLine(item);
            }
        }
    }
}