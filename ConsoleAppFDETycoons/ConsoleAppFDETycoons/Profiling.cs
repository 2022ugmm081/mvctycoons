using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppFDETycoons
{
    internal class Profiling
    {
        public void M1()
        {
            double result = 0;
            for (int i = 0; i < 10000000; i++)
            {
                result += Math.Sqrt(i);
            }
        }
        public void M2()
        {
            double result = 0;
            for (int i = 0; i < 20000000; i++)
            {
                result += Math.Sqrt(i);
            }
        }
        public void M3()
        {
            double result = 0;
            for (int i = 0; i < 30000000; i++)
            {
                result += Math.Sqrt(i);
            }
        }
    }

}
