using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PokemonApi.Contracts.DTOs;
using PokemonApi.Contracts.DTOs.TournamentBattle;
using PokemonApi.Domain.Entities;

namespace PokemonApi.Contracts.Services
{
    public interface ITournamentBattleSservice 
    {
        Task<List<TournamentBattleDTO>> GetBattleWIthTournamnetID(int tournamentId);
        Task<BattleResultDTO> SimulateTournamentBattleAsync(TournamentBattleCreateDTO  createDTO);
    }
}
