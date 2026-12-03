using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserSessionClass.Models
{
    public class CompanyDB:DbContext
    {
        public CompanyDB(DbContextOptions<CompanyDB> options) : base(options)
        {

        }
        public DbSet<Employee> Employees { get; set; }
        
    }
}
