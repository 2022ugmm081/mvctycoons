using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using System.Text;

namespace ConsoleAppFDETycoons
{
    internal class Datatypes
    { public void ExonDatatypes()
        {
            Console.WriteLine("Datatypes ex here");
            //Datatypes in c#
            //Integer 
            //byte short int long
            //sbyte byte short ushort int uint long ulong 
            //1 2 3 4
            //1 byte = 255

            //signed , unsigned 
            byte b = 255;
            sbyte sb = -128;
            Console.WriteLine(b);
            Console.WriteLine(sb);

            //floating
            //float double decimal
            float f = 0.55453453f;
            Console.WriteLine(f);
            double d = 24235.564;
            Console.WriteLine(d);
            decimal dm = 32525235.53532m;
            Console.WriteLine(dm);

            char c = 'a';
            Console.WriteLine(c);

            string s = "Hi Vishal is this side who are you ?";
            Console.WriteLine(s);
            bool status = false;
            Console.WriteLine(status);




        }
    public void Readline()
        {
            Console.WriteLine("Enter your name:");
            string Uname = Console.ReadLine();
            Console.WriteLine($"You have Entered:{Uname}");
            Console.WriteLine("Enter your Age:");
            byte age = Convert.ToByte(Console.ReadLine());
            Console.WriteLine($"Your Age is {age}");
        }
    public void LearningDataTypes()
        {
            Console.WriteLine("Learning DataTypes");
            int x = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(x);
            float f = Convert.ToSingle(Console.ReadLine());
            Console.WriteLine(f);
            int b = Convert.ToByte(Console.ReadLine());
            Console.WriteLine(b);
        }

    public void Parse()
        {
            string str = null;
            int res = Convert.ToInt32(str);
            //int res1 = int.Parse(str);
            Console.WriteLine(res);
            //Console.WriteLine(res1); // It gives Error


        }
    public void OtherDatatypes()
        {
            //boxing and unboxing
            //Value type
            //reference type 
            //other categiroes --> var dynamic & object
            var v = 32;
            v = 345;
            v = 5;
            v = 46;
            var v1 = "hello";
            var v2 = true;
            var v3 = 34.456;
            var v4 = 34;

            dynamic d1 = 234;
            d1 = "test";
            d1 =  true;
            dynamic d2 = "hello";
            dynamic d3 = true;
            dynamic d4 = 34;
            dynamic d5 = 234.35;
            dynamic result = d1 + d4;

            //ref Type 
            object o1 = 34;
            o1 = "test";
            o1 = 34.45;
            o1 = true;
            object o2 = "hello";
            object o3 = 3;
            object o4 = true;
            object o5 = 34.45;
            object res = (int)o1 + (int)o3; 

        }

    }
}
