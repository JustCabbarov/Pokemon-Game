using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PokemonApi.Contracts.DTOs.Tournament;
using PokemonApi.Domain.Entities;

namespace PokemonApi.Contracts.Services
{
    public interface ITournamentService : IGenericService<TournamentCreateDTO, Tournament>
    {
        Task<TournamentShowDTO> CreateTournament(TournamentCreateDTO tournament);
        Task<TournamentShowDTO> GetTournamentById(int id);


    }
}
