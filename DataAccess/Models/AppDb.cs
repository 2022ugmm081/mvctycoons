using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Models
{
    public class AppDb : DbContext
    {
        public AppDb(DbContextOptions<AppDb> Options) : base(Options)
        {

        }


        public DbSet<Employee> Employees { get; set; }
    }

}
