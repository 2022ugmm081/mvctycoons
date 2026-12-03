using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppFDETycoons
{
    public abstract class ActualClass
    {
        public abstract void Mul();
    }
    public abstract class ActualClass2 : ActualClass
    {
        public abstract void Div();
    }
    interface Interface1
    {
        void Add();
    }

    interface Interface2
    {
        void Sub();
    }
    public class Cal: ActualClass, Interface1, Interface2
    {
        public void Add()
        {
            Console.WriteLine("Add");
        }
        public void Sub()
        {
            Console.WriteLine("Sub");
        }
        public override void Mul()
        {
            Console.WriteLine("Mul");
        }

    }
}