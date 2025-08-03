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
    public class TournamentBattleRepository : ITournamentBattleRepository
    {
        private readonly PokemonDbContext _context;

        public TournamentBattleRepository(PokemonDbContext context)
        {
            _context = context;
        }

        public Task<List<TournamentBattle>> FindTurnamentBattle(int id)
        {
            var data= _context.TournamentBattles.Include(x=>x.EnemyTrainer).ThenInclude(x=>x.TrainerPokemons).ThenInclude(x=>x.Pokemon)
                .Include(x => x.Tournament)
                .Where(x => x.TournamentId == id).AsNoTracking().ToListAsync();


            return data;

        }
    }
}
