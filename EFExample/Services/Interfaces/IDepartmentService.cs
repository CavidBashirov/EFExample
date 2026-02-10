using EFExample.Models;

namespace EFExample.Services.Interfaces
{
    internal interface IDepartmentService
    {
        Task<IEnumerable<Department>> GetAllAsync();
        Task CreateAsync(Department department);
        Task<bool> ExistAsync(string name);
        Task<Department> GetByIdAsync(int id);
    }
}
