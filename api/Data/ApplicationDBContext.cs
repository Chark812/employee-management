using Microsoft.EntityFrameworkCore;
using api.Models; 
namespace api.Data
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options)
            : base(options)
        {
            
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<DeletedEmployee> DeletedEmployees { get; set; }
    }
}