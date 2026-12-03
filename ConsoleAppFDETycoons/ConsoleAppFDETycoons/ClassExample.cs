using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppFDETycoons
{
    class ClassExample
    {
        //Methods 
        public void Add()
        {
            Console.WriteLine("Enter Number 1:");
            int x = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Number 2:");
            int y = Convert.ToInt32(Console.ReadLine());
            int z = x + y;
            Console.WriteLine("The sum is: " + z);
        }
        public void Sub()
        {
            Console.WriteLine("Enter Number 1:");
            int x = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Number 2:");
            int y = Convert.ToInt32(Console.ReadLine());
            int z = x - y;
            Console.WriteLine("The difference is: " + z);
        } public void Mul(int x, int y)
        {
            int z = x * y;
            Console.WriteLine($"The product is: {z}");
        }
        public void Div(int x = 12, int y = 1)
        {
            if (y != 0)
            {
                int z = x / y;
                Console.WriteLine($"The quotient is: {z}");
            }
            else
            {
                Console.WriteLine("Division by zero is not allowed.");
            }
        }
        public int Fact()
        {
            int fact = 100;
            Console.WriteLine($"The factorial is: {fact}");
            return fact;
        }
        public float Cir_area(float r)
        {
            float area = 3.14f * r * r;
            Console.WriteLine($"The area of the circle is: {area}");
            return area;
        }
        public string Greet(string name)
        {
            string greeting = $"Hello, {name}!";
            Console.WriteLine(greeting);
            return greeting;
        }
        public byte GetByteValue()
        {
            byte value = 255;
            Console.WriteLine($"The byte value is: {value}");
            return value;
        }
        public void M1(int x)
        {
            Console.WriteLine($"The value of x is: {x}");
        }
        public void M2(int x, int y)
        {
            Console.WriteLine($"The values are: x = {x}, y = {y}");
        }
        public void M3(int x, params int[] numbers)
        {
            Console.WriteLine($"The value of x is: {x}");
            Console.WriteLine("The additional numbers are: " + string.Join(", ", numbers));
        }
        public void Task()
        {
            Console.WriteLine("Task1: Implement a method to calculate the sum of an array of integers.");
        }
        public void Task(int x)
        {
            Console.WriteLine("Task2: Implement a method to find the maximum value in an array of integers.");
        }
        public void Task(double x)
        {
            Console.WriteLine("Task3: Implement a method to calculate the average of an array of doubles.");
        }
        public void Task(string x)
        {
            Console.WriteLine("Task4: Implement a method to reverse a string.");
        }
        public void Task(string x, string y)
        {
            Console.WriteLine("Task5: Implement a method to concatenate two strings.");
        }
        public void Task(int x, int y)
        {
            Console.WriteLine("Task6: Implement a method to swap two integers.");
        }
        public void Task(int x, string y)
        {
            Console.WriteLine("Task7: Implement a method to convert an integer to a string.");
        }
        public void Task(string x, int y)
        {
            Console.WriteLine("Task8: Implement a method to convert a string to an integer.");
        }
        public static void MyTask()
        {
            Console.WriteLine("Task9: Implement a static method to check if a number is prime.");
        }

    }
    static class Testing
    {
        static Testing()
        {
            Console.WriteLine("Static constructor called.");

        }
        public static void M1()
        {
            Console.WriteLine("Static method M1 called.");
        }
        public static void M2()
        {
            Console.WriteLine("Static method M2 called.");
        }

    }
    class Orders { }
    class Products { }
}
