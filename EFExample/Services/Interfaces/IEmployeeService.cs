using EFExample.Models;

namespace EFExample.Services.Interfaces
{
    internal interface IEmployeeService
    {
        Task<IEnumerable<Employee>> GetAllAsync();
        Task CreateAsync(Employee employee);
        Task<Employee> GetByIdAsync(int id);
        Task Edit(int id, Employee employee);
        Task AddPositionAsync(int employeeId, int positionId);
        Task RemovePositionAsync(int employeeId, int positionId);
        Task<bool> CheckPositionAsync(int employeeId, int positionId);
        Task<int> GetPositionCountAsync(int employeeId);
    }
}
