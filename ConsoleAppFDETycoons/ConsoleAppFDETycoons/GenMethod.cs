using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppFDETycoons
{
    public class GenMethod
    {
        public static void M1(int x ,int y)
        {
            Console.WriteLine(x);
            Console.WriteLine(y);
        }
        public static void M2<t1>(t1 x)
        {
            Console.WriteLine(x);
        }
        public static void M3<t1,t2>(t1 x, t2 y)
        {
            Console.WriteLine(x);
            Console.WriteLine(y);
        }
        public static T GetValue<T>(T value)
        {
            return value;
        }
    }
}
