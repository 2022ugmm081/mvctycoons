using System;
using System.Collections.Generic;
using System.Text;
using CafeteriaApp.Models;
using System.Linq;
using System.Threading.Tasks;

namespace CafeteriaApp.Services
{
    public class OrderManager
    {
        private Dictionary<int, MenuItem> menu = new Dictionary<int, MenuItem>();
        private List<Order> orders = new List<Order>();
        private int nextOrderId = 1;

        public OrderManager()
        {
            menu.Add(1, new MenuItem(1, "Coffee", 2.5));
            menu.Add(2, new MenuItem(2, "Sandwich", 4.5));
            menu.Add(3, new MenuItem(3, "Pasta", 1.50));
            menu.Add(4, new MenuItem(4, "Juice", 4.50));
            menu.Add(5, new MenuItem(5, "Salad", 8.99));
        }
        public List<MenuItem> ShowMenu()
        {
            return menu.Values.ToList();
        }
        public bool PlaceOrder(int itemId, string name)
        {
            if (string.IsNullOrWhiteSpace(name) || !menu.ContainsKey(itemId))
            {
                return false;
            }
            Order order = new Order(nextOrderId++, name);
            order.Items.Add(menu[itemId]);
            order.CalculateTotal();
            orders.Add(order);
            return true;

        }
        public Order SearchOrder(int id)
        {
            return orders.FirstOrDefault(o => o.OrderId == id);
        }

        public bool CancelOrder(int id)
        {
            var order = orders.FirstOrDefault(o => o.OrderId == id);
            if (order != null)
            {
                return orders.Remove(order);
            }
            return false;
        }


        public void AddOrderForTest(string name, List<int> itemIds)
        {
            Order order = new Order(nextOrderId++, name);
            if (itemIds != null)
            {
                foreach (var itemId in itemIds)
                {
                    if (menu.ContainsKey(itemId))
                    {
                        order.Items.Add(menu[itemId]);
                    }
                }
            }
            order.CalculateTotal();
            orders.Add(order);
        }
        public List<Order> GetOrders() => orders;
        
    } 
 
}
