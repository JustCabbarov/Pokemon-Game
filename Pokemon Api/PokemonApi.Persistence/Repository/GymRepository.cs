using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PokemonApi.Domain.Entities;
using PokemonApi.Domain.Repository;
using PokemonApi.Persistence.Data;

namespace PokemonApi.Persistence.Repository
{
    public class GymRepository : GenericRepository<Gym>, IGymRepository
    {
        private readonly PokemonDbContext _context;

        public GymRepository(PokemonDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<Gym>> GetAllGymWithIncludes()
        {
           var data = await _context.Gyms.Include(x => x.GymTrainers)
                .ThenInclude(gt => gt.Trainer).Include(x => x.Badge)
                .AsNoTracking()
                .ToListAsync();
            return data;
        }

        public Task<Gym> GetByIdGymWithIncludes(int id)
        {
         var data = _context.Gyms.Include(x => x.GymTrainers)
                .ThenInclude(gt => gt.Trainer).Include(x => x.Badge)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
            return data;
        }
    }
}
