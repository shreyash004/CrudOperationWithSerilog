using CrudOperationWithSerilog.Modules;
using Microsoft.EntityFrameworkCore;

namespace CrudOperationWithSerilog.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<product> products { get; set; }
    }
}
