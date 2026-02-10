using EFExample.Data;
using EFExample.Models;
using EFExample.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EFExample.Services
{
    internal class DepartmentService : IDepartmentService
    {
        private readonly AppDbContext _context;
        public DepartmentService()
        {
            _context = new AppDbContext();
        }

        public async Task CreateAsync(Department department)
        {
            await _context.Departments.AddAsync(department);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistAsync(string name)
        {
            var departments = await _context.Departments.ToListAsync();
            return departments.Any(m => m.Name.Trim().Equals(name.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        public async Task<IEnumerable<Department>> GetAllAsync()
        {
            return await _context.Departments.Include(m => m.Employees).ToListAsync();
        }

        public async Task<Department> GetByIdAsync(int id)
        {
            return await _context.Departments.FindAsync(id);
        }
    }
}
