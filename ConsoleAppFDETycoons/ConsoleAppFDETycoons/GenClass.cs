using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppFDETycoons
{
    public class GenClass<t1 , t2>
    {
        public static void M1(t1 x , t2 y)
        {
            Console.WriteLine(x);
            Console.WriteLine(y);
        }
        public static void M2(t1 x , t2 y)
        {
            Console.WriteLine(x);
            Console.WriteLine(y);
        }
        public static void M3(t1 x, t2 y)
        {
            Console.WriteLine(x);
            Console.WriteLine(y) ;

        }
    }
    public class GenClass1<t1,t2>
    {
        public void M1(t1 x, t2 y)
        {
            Console.WriteLine(x);
            Console.WriteLine(y);

        }
        public void M2(t1 x, t2 y)
        {
            Console.WriteLine(x);
            Console.WriteLine(y);
        }
        public void M3(t1 x, t2 y)
        {
            Console.WriteLine(x);
            Console.WriteLine(y);
        }
    }
}
