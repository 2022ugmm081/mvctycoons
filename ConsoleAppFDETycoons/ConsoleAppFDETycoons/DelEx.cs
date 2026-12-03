using System;
using System.Collections.Generic;
using System.Text;

public delegate void Call1();
public delegate int Call2(int x, int y);

namespace ConsoleAppFDETycoons
{
    public class DelEx
    {
        public void Add()
        {
            int x= 45, y = 55;
            int z = x + y;
            Console.WriteLine("Add:" + z);
        }
        public void Sub()
        {
            int x = 45, y = 55;
            int z = x - y;
            Console.WriteLine("Sub:" + z);
        }
        public int Mul(int x ,int y)
        {
            
            int z = x * y;
            Console.WriteLine("Mul:" + z);
            return z;
        }
        public int Div(int x, int y)
        {
            int z;
            z = x / y;
            Console.WriteLine("Div:" + z);
            return z;
        }
    }
}
