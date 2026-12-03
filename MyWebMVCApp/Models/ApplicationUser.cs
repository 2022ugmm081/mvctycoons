using Microsoft.AspNetCore.Identity;

namespace MyWebMVCApp.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
    }
}