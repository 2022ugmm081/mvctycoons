using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace UserSession.Models
{
    public class EmpMVC
    {
        
        public int EmpId { get; set; }
  
        public string EmpFName { get; set; }
        
        public string EmpLName { get; set; }
       
        public string EmpEmail { get; set; }
        
        public string? EmpMob { get; set; }
        
        public string EmpPassword { get; set; }
        
        public string ConfirmPassword { get; set; }
        public DateOnly EmpDob { get; set; }
        public int? EmpAge { get; set; }
        public string? EmpGender { get; set; }
        public string EmpRole { get; set; }

    }
    public class LoginUI
    {
        
        public string EmpEmail { get; set; }
        
        public string EmpPassword { get; set; }
    }
}
