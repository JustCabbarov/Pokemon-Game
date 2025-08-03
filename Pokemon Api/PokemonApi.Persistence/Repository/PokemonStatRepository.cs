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
    public class PokemonStatRepository : GenericRepository<PokemonStats>, IPokemonStatRepository
    {
        private readonly PokemonDbContext _context;
        public PokemonStatRepository(PokemonDbContext context) : base(context)
        {
            _context = context;
        }
        public Task<PokemonStats> GetPokemonStatsByPokemonIdAsync(int pokemonId)
        {
            var data = _context.PokemonStats
                .FirstOrDefaultAsync(x => x.PokemonId == pokemonId);
            return data;


        }
    }
}
