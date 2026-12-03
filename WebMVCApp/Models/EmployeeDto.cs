using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebMVCApp.Models
{
    public class EmployeeDto
    { 
        [Key]
        public int EId { get; set; }
        public string FName { get; set; }
        public string LName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; }
        public string Role { get; set; }
        public int DId { get; set; }
        public decimal Salary { get; set; }
        public DateTime HireDate { get; set; }
        
    }
    
}
