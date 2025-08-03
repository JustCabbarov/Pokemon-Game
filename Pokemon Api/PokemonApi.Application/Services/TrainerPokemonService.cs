using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PokemonApi.Contracts.Services;
using PokemonApi.Domain.Entities;
using PokemonApi.Domain.Repository;

namespace PokemonApi.Application.Services
{
    public class TrainerPokemonService : ITrainerPokemonService
    {
        private readonly IPokemonStatRepository _pokemonStatRepository;
        private readonly IGenericRepository<TrainerPokemons> _genericRepository;
        private readonly IUnityOfWork _unitOfWork;

        public TrainerPokemonService(IPokemonStatRepository pokemonStatRepository, IGenericRepository<TrainerPokemons> genericRepository, IUnityOfWork unitOfWork)
        {
            _pokemonStatRepository = pokemonStatRepository;
            _genericRepository = genericRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> AssignPokemon(int trainerId, int pokemonId)
        {
            var data = await _pokemonStatRepository.GetPokemonStatsByPokemonIdAsync(pokemonId);
            var tp = new TrainerPokemons
            {
                TrainerId = trainerId,
                PokemonId = pokemonId,
                CurrentStatsId = data.Id
            };
            await _genericRepository.AddAsync(tp);
            var result = await _unitOfWork.SaveChangesAsync();
            return true;



        }
    }
}
