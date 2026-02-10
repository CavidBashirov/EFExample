using EFExample.Data;
using EFExample.Models;
using EFExample.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EFExample.Services
{
    internal class EmployeeService : IEmployeeService
    {
        private readonly AppDbContext _context;
        public EmployeeService()
        {
            _context = new AppDbContext();
        }

        public async Task AddPositionAsync(int employeeId, int positionId)
        {
            await _context.EmployeePositions.AddAsync(new EmployeePosition
            {
                EmployeeId = employeeId,
                PositionId = positionId
            });
            await _context.SaveChangesAsync();
        }

        public async Task<bool> CheckPositionAsync(int employeeId, int positionId)
        {
            var empPosition = await _context.EmployeePositions.FirstOrDefaultAsync(m => m.PositionId == positionId && m.EmployeeId == employeeId);
            return empPosition is null ? false : true;
        }

        public async Task CreateAsync(Employee employee)
        {
            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();
        }

        public async Task Edit(int id, Employee employee)
        {
            var existEmployee = await _context.Employees.FindAsync(id);
            existEmployee.FullName = employee.FullName ?? existEmployee.FullName;
            existEmployee.Age = employee.Age ?? existEmployee.Age;
            existEmployee.Email = employee.Email ?? existEmployee.Email;
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Employee>> GetAllAsync()
        {
            return await _context.Employees.Include(m => m.City)
                                           .Include(m => m.Department)
                                           .ThenInclude(m => m.Company)
                                           .ToListAsync();
        }

        public async Task<Employee> GetByIdAsync(int id)
        {
            return await _context.Employees.FindAsync(id);
        }

        public async Task<int> GetPositionCountAsync(int employeeId)
        {
            return await _context.EmployeePositions.Where(m => m.EmployeeId == employeeId).CountAsync();
        }

        public async Task RemovePositionAsync(int employeeId, int positionId)
        {
            var position = await _context.EmployeePositions.FirstOrDefaultAsync(m => m.EmployeeId == employeeId && m.PositionId == positionId);
            _context.EmployeePositions.Remove(position);
            await _context.SaveChangesAsync();
        }
    }
}
