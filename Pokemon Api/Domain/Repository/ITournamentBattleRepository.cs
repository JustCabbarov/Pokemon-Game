using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PokemonApi.Domain.Entities;

namespace PokemonApi.Domain.Repository
{
    public interface ITournamentBattleRepository
    {
        Task<List<TournamentBattle>> FindTurnamentBattle(int id);
    }
}
