using EFExample.Data;
using EFExample.Models;
using EFExample.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFExample.Services
{
    internal class PositionService : IPositionService
    {
        private readonly AppDbContext _contex;

        public PositionService()
        {
            _contex = new AppDbContext();
        }
        public async Task<Position> GetByIdAsync(int id)
        {
            return await _contex.Positions.FindAsync(id);
        }
    }
}
