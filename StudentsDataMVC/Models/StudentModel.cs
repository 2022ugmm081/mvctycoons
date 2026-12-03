using System.ComponentModel.DataAnnotations;
namespace StudentsDataMVC.Models
{
    public class StudentModel
    {
        [Key]
        public int roll { get; set; }
        public string name { get; set; } 
        public string gender { get; set; }
        public string email { get; set; }
        

    }
}
