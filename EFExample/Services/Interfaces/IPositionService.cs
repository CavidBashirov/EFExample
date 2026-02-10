using EFExample.Models;

namespace EFExample.Services.Interfaces
{
    internal interface IPositionService
    {
        Task<Position> GetByIdAsync(int id);
    }
}
