using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppFDETycoons
{

    public class Std
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public bool? Status { get; set; }
    }
    internal class Coll
    {
        public static void Storedata()
        {
            List<Std> stds = new List<Std>() {
            new Std{ ID=1,Name="Raj",Age=34,Status=true},
            new Std{ ID=2,Name="xyz",Age=22,Status=false},
            new Std{ ID=3,Name="abc",Age=33,Status=null},
            new Std{ ID=4,Name="test",Age=23,Status=true},
            };

            foreach (var item in stds)
            {
                Console.WriteLine($"Id is {item.ID} Name is {item.Name} Age is {item.Age} Status is {item.Status}");
            }
        }
    }
}