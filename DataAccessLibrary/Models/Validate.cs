using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLibrary.Models
{
    [Table("TblValidate2")]
    [Index(nameof(Email),IsUnique =true)]
    public class Validate
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage ="Name is Required")]
        //[RegularExpression(@"^[a-zA-Z]+$", ErrorMessage = "Name should only contain letter")] no space alowed
        //[RegularExpression(@"^[a-zA-Z]+( [a - zA - Z]+)*$", ErrorMessage = "Name should only contain letter")] no space allowed
        [RegularExpression(@"^[A-Za-z]+ [A-Za-z]+$", ErrorMessage = "Name should only contain letter")] // one space allowed
        [Display(Name ="Employee Name")]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [RegularExpression(
            @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
            ErrorMessage = "Password must be at least 8 characters and contain uppercase, lowercase, number, and special character."
        )]
        public string Password { get; set; }
        [Required]
        [Compare("Password")]
        [NotMapped]
        public string ConfirmPassword { get; set; }
        
        public string ? Mobile { get; set; }
        public string ? Age { get; set; }
        public int ? Salary { get; set; }
        public string ? Gender { get; set; }
        public string ? Address { get; set; }
        public string ? Role { get; set; }

    }
}
