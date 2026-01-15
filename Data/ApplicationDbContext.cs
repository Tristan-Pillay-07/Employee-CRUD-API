using Microsoft.EntityFrameworkCore;

namespace EmployeePortalCRUD.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Models.Entities.Employee> Employees {  get; set; }
    }
}
