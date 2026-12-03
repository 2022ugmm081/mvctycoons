using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<WebMVC.Models.EmployeeDto> EmployeeDto { get; set; } = default!;
}
