using CafeteriaApp.Models;
using CafeteriaApp.Services;
using System;

namespace CafeteriaApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            OrderManager manager = new OrderManager();
            int nextOrderId = 1;
            int choice;
            do
            {
                Console.WriteLine("\n=== Cafeteria Cafeteria System ===");
                Console.WriteLine("1. Show Menu");
                Console.WriteLine("2. Place Order");
                Console.WriteLine("3. View All Orders");
                Console.WriteLine("4. Search Order");
                Console.WriteLine("5. Cancel Order");
                Console.WriteLine("6. Exit");
                Console.WriteLine("Enter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice)) continue;
                switch (choice)
                {
                    case 1:
                        Console.WriteLine("\n---Cafeteria Menu---");
                        foreach(var item in manager.ShowMenu())
                        {
                            Console.WriteLine(item);
                            
                        }
                        break;
                    case 2:
                        Console.WriteLine("\nEnter Employee Name: ");
                        string name = Console.ReadLine();
                        Order order = new Order(nextOrderId++, name);

                        Console.WriteLine(("\n---CAFETERIA MENU---"));
                        foreach (var item in manager.ShowMenu())
                        {
                            Console.WriteLine(item);
                        }
                        while (true)
                        {
                            Console.WriteLine("Enter the ID to (or 0 to finish): ");
                            if (!int.TryParse(Console.ReadLine(), out int id) || id < 0)
                            {
                                Console.WriteLine("Invalid input. Please enter a valid item ID.");
                                continue;
                            }
                            if (id == 0) break;
                            if(manager.PlaceOrder(id, name))
                            {
                                continue;
                            }
                            else
                            {
                                Console.WriteLine("Item Not found.");
                                break;
                            }
                        }
                        break;
                    case 3:
                        foreach (var ord in manager.GetOrders())
                            Console.WriteLine(ord);
                        break;
                    case 4: 
                        Console.Write("\nEnter Order ID to search: ");
                        var result = manager.SearchOrder(int.Parse(Console.ReadLine()));
                        if (result != null)
                        {
                            Console.WriteLine(result);
                        }

                        else
                        {
                            Console.WriteLine("Order not found.");
                        }
                         
                        break;
                    case 5:
                        Console.Write("\nEnter Order ID to cancel: ");
                        if (manager.CancelOrder(int.Parse(Console.ReadLine())))
                            Console.WriteLine("Order canceled successfully.");
                        else
                            Console.WriteLine("Order not found.");
                        break;
                    case 0:
                        Console.WriteLine("Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;

                }
            }
            while (choice != 0);

        } 
    }
}
