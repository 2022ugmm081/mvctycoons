using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Models
{
    [Table("Employees")]
    [Index(nameof(EmpEmail),IsUnique =true)]
    public class Employee
    {
        [Key]

        public int EmpId { get; set; }
        [Required]
        public string EmpFirstName { get; set; }
        [Required]
        public string EmpLastName { get; set; }
        [Required]
        [EmailAddress]
        public string EmpEmail { get; set; }
        [Required]
        [DataType(DataType.Password)]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$")]
        public string Password { get; set; }
        [DataType(DataType.Password)]
        [Required]
        [NotMapped]
        public string ConfirmPassword { get; set; }
        public DateOnly EmpDob { get; set; }
        public int EmpAge { get; set; }
        public string ? EmpGender { get; set; }
        public string ? EmpAddress { get; set; }
        
    }
}
