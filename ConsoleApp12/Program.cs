using System;
using System.Collections;
using System.Collections.Generic;

namespace Adv01
{
    class Program
    {
        static void Main(string[] args)
        {
            Q1();
            Q2();
            Q3();
            Q4();
            Q5();
        }

        #region Q1
        static void Q1()
        {
            Range<int> range = new Range<int>(10, 20);
            Console.WriteLine("Q1: " + range.IsInRange(15));
            Console.WriteLine("Length: " + range.Length());
        }

        class Range<T> where T : IComparable<T>
        {
            private T min;
            private T max;

            public Range(T min, T max)
            {
                this.min = min;
                this.max = max;
            }

            public bool IsInRange(T value)
            {
                return value.CompareTo(min) >= 0 && value.CompareTo(max) <= 0;
            }

            public dynamic Length()
            {
                return (dynamic)max - (dynamic)min;
            }
        }
        #endregion

        #region Q2
        static void Q2()
        {
            ArrayList list = new ArrayList() { 1, 2, 3, 4, 5 };
            int left = 0, right = list.Count - 1;
            while (left < right)
            {
                object temp = list[left];
                list[left] = list[right];
                list[right] = temp;
                left++; right--;
            }
            Console.WriteLine("Q2: " + string.Join(", ", list.ToArray()));
        }
        #endregion

        #region Q3
        static void Q3()
        {
            List<int> numbers = new List<int>() { 1, 2, 3, 4, 5, 6 };
            List<int> even = new List<int>();
            foreach (int n in numbers)
                if (n % 2 == 0) even.Add(n);
            Console.WriteLine("Q3: " + string.Join(", ", even));
        }
        #endregion

        #region Q4
        static void Q4()
        {
            FixedSizeList<int> list = new FixedSizeList<int>(3);
            list.Add(10);
            list.Add(20);
            list.Add(30);
            Console.WriteLine("Q4: " + list.Get(1));
        }

        class FixedSizeList<T>
        {
            private T[] items;
            private int count = 0;

            public FixedSizeList(int capacity)
            {
                items = new T[capacity];
            }

            public void Add(T item)
            {
                if (count >= items.Length)
                    throw new Exception("List is full");
                items[count++] = item;
            }

            public T Get(int index)
            {
                if (index < 0 || index >= count)
                    throw new Exception("Invalid index");
                return items[index];
            }
        }
        #endregion

        #region Q5
        static void Q5()
        {
            string str = "swiss";
            Dictionary<char, int> dict = new Dictionary<char, int>();
            foreach (char c in str)
            {
                if (dict.ContainsKey(c)) dict[c]++;
                else dict[c] = 1;
            }
            for (int i = 0; i < str.Length; i++)
            {
                if (dict[str[i]] == 1)
                {
                    Console.WriteLine("Q5: " + i);
                    return;
                }
            }
            Console.WriteLine("Q5: -1");
        }
        #endregion
    }
}