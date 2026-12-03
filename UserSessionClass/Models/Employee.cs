using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserSessionClass.Models
{
    [Table("Employees")]
    public class Employee
    {
        [Key]
        [Required]
        public int EmpId { get; set; }

        [Required]
        [RegularExpression(@"^[a-zA-Z]+( [a-zA-Z]+)*$", ErrorMessage = "Name should only contain letters")]
        public string EmpFName { get; set; }

        [Required]
        [RegularExpression(@"^[a-zA-Z]+( [a-zA-Z]+)*$", ErrorMessage = "Name should only contain letters")]
        public string EmpLName { get; set; }

        [Required]
        [EmailAddress]
        public string EmpEmail { get; set; }

        [Phone]
        public string? EmpMob { get; set; }

        [Required]
        [RegularExpression(
            @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
            ErrorMessage = "Password must be at least 8 characters and contain uppercase, lowercase, number, and special character."
        )]
        public string EmpPassword { get; set; }

        [Required]
        [NotMapped]
        [Compare("EmpPassword")]
        public string ConfirmPassword { get; set; }

        public DateOnly EmpDob { get; set; }
        public int? EmpAge { get; set; }
        public string? EmpGender { get; set; }
        public string EmpRole { get; set; }
    }
    public class Login
    {
        [Required]
        [EmailAddress]
        public string EmpEmail { get; set; }
        [Required]
        public string EmpPassword { get; set; }
    }
}
