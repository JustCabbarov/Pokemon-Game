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
    public class PokemonRepository : GenericRepository<Pokemon>, IPokemonRepository
    {
        private readonly PokemonDbContext _context;

        public PokemonRepository(PokemonDbContext context) :base(context)
        {
            _context = context;
        }

        public async Task<Pokemon> GetPokemonInclides(int id)
        {
           var data=await _context.Pokemons.Include(x=> x.Ability).Include(x=>x.DefaultStats)
               
                .Include(x => x.Category)
                .Include(x => x.TrainerPokemons)
                    .ThenInclude(tp => tp.CurrentStats)
           
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
            return data;
        }
        public async Task<List<Pokemon>> GetAllWildPokemonInclides()
        {
           var data=await _context.Pokemons.Include(x=> x.Ability)
               
                .Include(x => x.Category)
                .Include(x => x.TrainerPokemons)
                    .ThenInclude(tp => tp.CurrentStats).Where(x=>x.IsWild == true && !x.IsDeleted)

                .AsNoTracking()
                .ToListAsync();
            return data;
        }

        public async Task<List<Pokemon>> GetPokemonWithTraineridAsync(int TrainerId)
        {
            var data = await _context.Pokemons
       .Include(x => x.Ability).Include(x=>x.DefaultStats)
       
       .Include(x => x.Category)
       .Include(x => x.TrainerPokemons)
           .ThenInclude(tp => tp.CurrentStats)
       .Include(x => x.TrainerPokemons)
           .ThenInclude(tp => tp.Trainer)
       .Where(x => x.TrainerPokemons.Any(tp => tp.TrainerId == TrainerId))
       .AsNoTracking()
       .ToListAsync();
            ;
            return data;
        }

       
    }
}
