using DAL.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebMVC.Models
{
    [Table("Employees")]
    public class EmployeeDto
    {
        [Key]
        public int EId { get; set; }
        public string FName { get; set; }
        public string LName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public int DId { get; set; }
        public decimal Salary { get; set; }
        public DateTime HireDate { get; set; }
       
    }
}
