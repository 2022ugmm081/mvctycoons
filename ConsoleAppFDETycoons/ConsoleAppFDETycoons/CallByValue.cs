using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppFDETycoons
{
    internal class CallByValue
    {
        public static void Test(ref int x)
        {
            Console.WriteLine("x before call:" + x);
            x += 10;
            Console.WriteLine("x after call:" + x);
        }
        public void Execute()
        {
            int a = 5;
            Console.WriteLine("a before call:" + a);
            Test(ref a);
            Console.WriteLine("a after call:" + a);
        }
        public void M1() { }
        public static int M2()
        {
            return 100;
        }
        public static (int, string) M3()
        {
            return (200, "Hello");
        }
        public static void Calculation(int x, int y, out int Add, out int Sub, out int Mul)
        {
            Add = x + y;
            Sub = x - y;
            Mul = x * y;


        }
        public static void Parse()
        {
            string? input = null;
            if (int.TryParse(input, out int number))
            {
                Console.WriteLine($"Parsed number: {number}");
            }
            else
            {
                Console.WriteLine("Invalid input. Could not parse to an integer.");
            }
        }
    }
}
