using BeSimpleCompany.Models;
using Microsoft.EntityFrameworkCore;

namespace BeSimpleCompany.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        public DbSet<Branch> Branches { get; set; }
        public DbSet<Doc> Docs { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Position> Positions { get; set; }
    }
}
