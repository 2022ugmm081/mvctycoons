using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppFDETycoons
{
    class Parent
    {
        public Parent()
        {
            Console.WriteLine("Parent Default Constr");
        }
        public Parent(int x) : this()
        {
            Console.WriteLine("Parent Constr int");
        }
        public Parent(float x) : this()
        {
            Console.WriteLine("Parent Constr int");
        }
        public Parent(string x) : this()
        {
            Console.WriteLine("Parent string Constr");
        }
        public int x, y, z;
        public void Add()
        {
            x = 54;
            y = 46;
            z = x + y;
            Console.WriteLine("Add:" + z);
        }
        public void Sub()
        {
            x = 54;
            y = 46;
            z = x - y;
            Console.WriteLine("Sub:" + z);
        }

    }
    class Child : Parent
    {
        public Child() : base("hi")
        {
            Console.WriteLine("Child Constr");
        }
        public void Mul()
        {
            x = 54;
            y = 46;
            z = x * y;
            Console.WriteLine("Mul:" + z);
        }
        public void div()
        {
            x = 54;
            y = 46;
            z = x / y;
            Console.WriteLine("Div:" + z);
        }
    }
}
