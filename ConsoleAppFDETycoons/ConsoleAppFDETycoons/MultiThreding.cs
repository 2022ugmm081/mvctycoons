using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppFDETycoons
{
    public class MultiThreding
    {
        public static void M1()
        {
            for (int i = 0; i < 10; i++)
            {
                if (i == 5)
                {
                    Thread.Sleep(3000);
                }
                Console.WriteLine("M1:"+i);
            }
        }
        public static void M2()
        {
            for(int i = 0;i < 10;i++)
            {
                Console.WriteLine("M2:" + i);
            }
        }
        public static void M3()
        {
            for (int i=0;i < 10; i++)
            {
                Console.WriteLine("M3:" + i);
            }
        }
    }
}
