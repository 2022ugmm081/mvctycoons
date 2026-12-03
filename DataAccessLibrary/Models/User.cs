using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace DataAccessLibrary.Models
{
    [Table("Employees")]
    public class User
    {

        public int UserID { get; set; }
        [Required]
        public string ? Name { get; set; }
        [Required]
        public string ? Email { get; set; }
        [Required]
        public string ? Password { get; set; }
        public int Age { get; set; }
        public string ? Gender { get; set; }
        public DateTime Dob {  get; set; }
    }
    public class Login
    {
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
    }
    
}
