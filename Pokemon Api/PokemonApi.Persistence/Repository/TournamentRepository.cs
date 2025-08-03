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
    public class TournamentRepository : ITournamentRepository
    {
        private readonly PokemonDbContext _context;

        public TournamentRepository(PokemonDbContext context)
        {
            _context = context;
        }

        public Task<Tournament> GetTournamentByIdAsync(int id)
        {
           var data= _context.Tournaments.Include(x=>x.Reward)
                
                 
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
            return data;
        }
    }
}
