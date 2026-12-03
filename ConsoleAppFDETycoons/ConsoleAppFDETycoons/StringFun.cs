using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppFDETycoons
{
    internal class StringFun
    {
        public static void Ex()
        {
            string str = "Hello World!";
            Console.WriteLine(str);
            Console.WriteLine(str.Length);
            Console.WriteLine(str.ToUpper());

            object obj = 5;
            if (obj is string)
            {
                Console.WriteLine("obj is a string");
            }
            else
            {
                Console.WriteLine("obj is not a string");
            }

            object obj2 = "Hello";
            string ? text = obj2 as string;
            Console.WriteLine(text);
        }

    }
}
