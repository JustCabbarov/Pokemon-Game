using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PokemonApi.Contracts.DTOs.TournamentIthem;

namespace PokemonApi.Contracts.Services
{
    public interface ITournamentIthemService
    {
        Task<TournamentIthemShowDTO> CreateTournamentIthem(TournamentIThemCreateDTO tournamentIthem);
    }
}
