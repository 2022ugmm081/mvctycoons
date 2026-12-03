using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace ConsoleAppFDETycoons
{
    class ExceptionHandling
    {
        //Errors
        //compile time errors
        //Run time errors
        public static void Test()
        {
            Console.WriteLine("Enter x:");
            int x =  int.Parse(Console.ReadLine());
            Console.WriteLine(x);
            int y = int.Parse(Console.ReadLine());
            int z = x / y;//This will thow a DivideByZeroException
            Console.WriteLine("Result: " + z);
            Test1();
            Test2();

        }
        public static void Test1()

        {
        a:
            try
            {
                Console.WriteLine("Enter x:");
                int x = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter y:");
                int y = int.Parse(Console.ReadLine());
                int z = x / y;//This will thow a DivideByZeroException
                Console.WriteLine("Result: " + z);

            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                goto a;
            }
        }
        public static void Test2()
        {
        a:
            try
            {
                Console.WriteLine("Enter x:");
                int x = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter y:");
                int y = int.Parse(Console.ReadLine());
                int z = x / y;//This will thow a DivideByZeroException
                Console.WriteLine("Result: " + z);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            catch (FormatException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("Finally block executed.");
            }
        }
    }

}
