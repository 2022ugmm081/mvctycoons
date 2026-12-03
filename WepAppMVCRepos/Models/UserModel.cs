using System.ComponentModel.DataAnnotations.Schema;
namespace WepAppMVCRepos.Models
{
    public class UserModel
    {
        public int UserID { get; set; }
        public string ? Name { get; set; }
        public string ? Email { get; set; }
        public string ? Password { get; set; }
        public DateTime Dob {  get; set; }
        public int Age { get; set; }
        public string ? Gender { get; set; }
    }
    public class std
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
    }
}
