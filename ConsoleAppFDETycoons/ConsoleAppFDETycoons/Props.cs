using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppFDETycoons
{
    class Props
    {
        private static int x;
        public static int x_
        {
            get {  return x; }
            set
            {
                if (value<0 || value > 100)
                {
                    throw new ArgumentException("Value must be between 0 and 100");
                }
                else
                {
                    x = value;
                }
            }

        }
        private static int y;
        public static int y_
        {
            get { return y; }
            set
            {
                if (value < 0 || value > 100)
                {
                    throw new ArgumentException("Value must be between 0 and 100");
                }
                else
                {
                    y = value;
                }
            }
        }
        public static void Add()
        {
            int z = x + y;
            Console.WriteLine($"The sum of x and y is: {z}");
        }
    }
}
