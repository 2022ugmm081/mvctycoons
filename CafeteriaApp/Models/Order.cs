using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeteriaApp.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public string EmployeeName { get; set; }
        public List<MenuItem> Items { get; set; } = new List<MenuItem>();
        public double Total { get; set; }
        public DateTime dateTime { get; set; }

        public Order(int id, string employeeName)
        {
            OrderId = id;
            EmployeeName = employeeName ?? string.Empty;
            dateTime = DateTime.Now;
            if (Items == null)
            {
                Items = new List<MenuItem>();
            }   
        }
        public void CalculateTotal()
        {
            Total = Items.Sum(item => item.Price);
        }
        public override string ToString()
        {
            string itemlist = string.Join(", ", Items.Select(i => i.Name));
            return $"Order #{OrderId} | {EmployeeName} | {dateTime}| Items: {itemlist} | Total: ${Total:F2}";
        }
    }
}
