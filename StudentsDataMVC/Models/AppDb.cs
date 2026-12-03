using Microsoft.EntityFrameworkCore;

namespace StudentsDataMVC.Models
{
    public class AppDb : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=StudentsDataMVC;Trusted_Connection=True;");
        }
    

    //public class StudentDb : AppDb
    //{
    //    public DbSet<StudentModel> Students { get; set; }
    //}

    public DbSet<StudentModel> Students { get; set; }


    }
}
