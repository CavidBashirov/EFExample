using EFExample.Models;
using Microsoft.EntityFrameworkCore;

namespace EFExample.Data
{
    internal class AppDbContext : DbContext
    {
        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<EmployeePosition> EmployeePositions { get; set; }
        public DbSet<Position> Positions { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=MOON00\\SQLEXPRESS;Database=EFPA101Db;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
