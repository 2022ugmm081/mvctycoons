using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppFDETycoons
{
    public class AsyncAwait
    {
        public static int GetWords(string Filename)
        {
            int len = 0;
            using (StreamReader reader = new StreamReader(Filename))
            {
                string words = reader.ReadToEnd();
                len = words.Length;
                Task.Delay(4000).Wait();
            }
            return len;
        }
        public static void Exe()
        {
            string Filename = "C:\\Users\\m.a.khaja.moinuddin\\OneDrive - Accenture\\Desktop\\Myfile.txt";
            int words = GetWords(Filename);
            Console.WriteLine("Task1");// synchronous programming // taking time
            Console.WriteLine("task2"); // 
            Console.WriteLine("task3");
            Console.WriteLine("No of Words from the file:" + words);  // 4 seconds
            Console.WriteLine("task4");
            Console.WriteLine("task5");
            Console.WriteLine("task6");

        }
        public static async Task<int> GetWords1(string Filename)
        {
            int len = 0;
            using (StreamReader reader = new StreamReader(Filename))
            {
                string words = await reader.ReadToEndAsync();
                len = words.Length;
                Task.Delay(4000).Wait(); // getting delay on await
            }
            return len;
        }
        public static async void Exe1()
        {
            string Filename = "C:\\Users\\m.a.khaja.moinuddin\\OneDrive - Accenture\\Desktop\\Myfile.txt";
            Task<int> words = GetWords1(Filename);

            Console.WriteLine("Task1");// synchronous programming // taking time
            Console.WriteLine("task2"); // 
            Console.WriteLine("task3");
            int finalresult = await words;
            Console.WriteLine("No of Words from the file:" + finalresult);  // 4 seconds
            Console.WriteLine("task4");
            Console.WriteLine("task5");
            Console.WriteLine("task6");

        }

    }
}