using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppFDETycoons
{
    internal class ClassConstr
    {
        //const and readonly
        //used with variables
        int result;
        const int Rollno = 1;
        readonly int marks;
        public ClassConstr()
        {
            result = 45;
            Console.WriteLine("This is the constructor");
            Console.WriteLine("The Rollno is " + Rollno);
            marks = 90;
            Console.WriteLine("The marks is " + marks);
        }
        public ClassConstr(int x)
        {
            result = x;
            Console.WriteLine("This is the constructor with parameter");
            Console.WriteLine("The Rollno is " + Rollno);
            marks = 90;
            Console.WriteLine("The marks is " + marks);
        }
        public ClassConstr(string x)
        {
            Console.WriteLine("This is the constructor with string parameter");

        }
        public void anyname()
        {
            Console.WriteLine("Instance member function");
        }
        public static void StaticMethod()
        {
            Console.WriteLine("Static member function");
        }
    }
}
