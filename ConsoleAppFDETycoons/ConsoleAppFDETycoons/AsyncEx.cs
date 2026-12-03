using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppFDETycoons
{
    internal class AsyncEx
    {
        public static async Task Main_()
        {
            Console.WriteLine("Fetching data...");
            string result = await FetchWebPageAsync("https://github.com");
            Console.WriteLine($"Downloaded {result.Length} characters.");
        }

        // Best practice: Suffix your async methods with "Async"
        public static async Task<string> FetchWebPageAsync(string url)
        {
            using var client = new HttpClient();

            // Control is yielded to the caller here while waiting for the network response
            string content = await client.GetStringAsync(url);

            return content;
        }
    }
}