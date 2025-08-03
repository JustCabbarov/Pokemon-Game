using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PokemonApi.Contracts.DTOs;
using PokemonApi.Contracts.DTOs.Pokemon;
using PokemonApi.Domain.Entities;

namespace PokemonApi.Contracts.Services
{
    public  interface IPokemonService : IGenericService<PokemonDTO, Pokemon>
    {
        public Task<PokemonDTO> CreatePokemon(PokemonDTO pokemon);
        public Task<bool> AssignPokemonToTrainer(AssignPokemonDTO pokemonDTO);
        public Task<PokemonShowDTO> CalculatePokemonStats(int trainerId,int pokemonId);
        Task<List<PokemonShowDTO>> GetPokemonByTrainerId(int trainerId);
        Task<PokemonStatsDTO> AssignStatToPokemon (PokemonStatsDTO pokemonStatsDTO);
        Task<List<PokemonShowDTO>> GetAllWildPokemonInclides();
        Task<PokemonShowDTO> GetPokemonInclides(int id);




    }
}
