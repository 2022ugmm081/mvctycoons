using System.ComponentModel.DataAnnotations;

namespace WebMVCApp.Models
{
    public class DepartmentDto
    {
        [Key]
        public int DId { get; set; }
        public string DName { get; set; }
    }
}
